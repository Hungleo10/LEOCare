using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Hosting;

namespace QLPhongKham.Services
{
    internal enum LyDoAI
    {
        None,
        ConsentRequired,
        InvalidInput,
        RateLimited,
        ConversationBusy,
        ConversationSessionChanged,
        RequestTimeout,
        LookupError,
        ConfigurationMissing,
        InvalidUpstreamRequest,
        UpstreamUnavailable,
        UpstreamTimeout,
        UpstreamHttpError,
        InvalidUpstreamMedia,
        InvalidUpstreamJson,
        UpstreamTransportError,
        UpstreamResponseTooLarge,
        UpstreamBlocked,
        UpstreamIncomplete,
        InvalidChatReply
    }

    internal sealed class ChanDoanAI
    {
        // Công tắc tạm thời của Pha 0, không phụ thuộc Web.config.
        private const bool BatGhiLog = true;
        private const long GioiHanTep = 2L * 1024 * 1024;
        private const long GioiHanTong = 20L * 1024 * 1024;
        private const int SoTepMoiNgay = 4;
        private readonly Stopwatch dongHo = Stopwatch.StartNew();
        private readonly List<LuotGoi> cacLuot = new List<LuotGoi>(2);

        internal string Nguon { get; set; }
        internal string LyDoFallback { get; set; }
        internal string Loi { get; set; }
        internal string JsonNguCanh { get; set; } = "not_read";
        internal int? MaHttp { get; set; }
        internal int SoCongCu { get; set; }
        internal string GhiNguCanh { get; set; }
        internal bool? PhatNguCanh { get; set; }
        internal string CauHoiDangCho { get; set; }

        internal sealed class LuotGoi
        {
            public string stage { get; set; }
            public bool httpDispatched { get; set; }
            public int? upstreamStatus { get; set; }
            public string finishReason { get; private set; }
            public long? apiElapsedMs { get; set; }
            public string apiOutcome { get; set; }
            public string jsonOutcome { get; set; }
            public string validator { get; set; }
            public string protocol { get; set; }
            public string upstreamMedia { get; set; }
            public long? headersElapsedMs { get; set; }
            public string bodyOutcome { get; set; }
            public string completion { get; set; }
            public bool contextInPrompt { get; set; }

            internal void GhiFinishReason(string giaTri)
            {
                if (string.IsNullOrEmpty(giaTri))
                    return;

                switch (giaTri)
                {
                    case "FINISH_REASON_UNSPECIFIED":
                    case "STOP":
                    case "MAX_TOKENS":
                    case "SAFETY":
                    case "RECITATION":
                    case "LANGUAGE":
                    case "OTHER":
                    case "BLOCKLIST":
                    case "PROHIBITED_CONTENT":
                    case "SPII":
                    case "MALFORMED_FUNCTION_CALL":
                    case "UNEXPECTED_TOOL_CALL":
                    case "TOO_MANY_TOOL_CALLS":
                    case "MISSING_THOUGHT_SIGNATURE":
                    case "IMAGE_SAFETY":
                    case "IMAGE_PROHIBITED_CONTENT":
                    case "IMAGE_OTHER":
                    case "IMAGE_RECITATION":
                    case "NO_IMAGE":
                    case "MALFORMED_RESPONSE":
                    case "ESCALATION":
                    case "PUP_LIMITED_DISABLED":
                    case "CONTINUATION":
                        finishReason = giaTri;
                        break;
                    default:
                        finishReason = "UNRECOGNIZED";
                        break;
                }
            }
        }

        internal static ChanDoanAI BatDau()
        {
            try
            {
                return BatGhiLog ? new ChanDoanAI() : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        internal LuotGoi DuDinhGoi(string buoc)
        {
            var luot = new LuotGoi { stage = buoc };
            cacLuot.Add(luot);
            return luot;
        }

        internal void GhiLog()
        {
            try
            {
                DateTime utc = DateTime.UtcNow;
                string thuMuc = HostingEnvironment.MapPath("~/App_Data/leocare-ai-logs");
                if (thuMuc == null)
                    return;

                // Chỉ ghi mã cố định, số và finishReason đã qua danh sách cho phép.
                var banGhi = new
                {
                    utc,
                    elapsedMs = dongHo.ElapsedMilliseconds,
                    httpStatus = MaHttp,
                    error = Loi,
                    contextJson = JsonNguCanh,
                    contextWrite = GhiNguCanh,
                    contextSseFlushed = PhatNguCanh,
                    pendingQuestion = CauHoiDangCho,
                    toolCalls = SoCongCu,
                    answerSource = Nguon,
                    fallbackReason = LyDoFallback,
                    llmPlanned = cacLuot.Count,
                    httpDispatched = cacLuot.Count(luot => luot.httpDispatched),
                    calls = cacLuot
                };
                byte[] dong;
                using (var text = new StringWriter(CultureInfo.InvariantCulture))
                {
                    // Không dùng JsonConvert.DefaultSettings của ứng dụng cho log.
                    JsonSerializer.Create().Serialize(text, banGhi);
                    dong = Encoding.UTF8.GetBytes(text.ToString() + "\n");
                }

                Directory.CreateDirectory(thuMuc);
                // Giữ tệp khóa cố định; khóa dùng chung cả khi IIS recycle worker.
                // Không chờ khóa khi worker khác đang ghi.
                using (new FileStream(Path.Combine(thuMuc, ".writer.lock"),
                    FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
                {
                    GhiXoayVong(thuMuc, DateTime.UtcNow.Date, dong);
                }
            }
            catch (Exception)
            {
                // Chẩn đoán là best effort, kể cả khi thư mục không ghi được.
            }
        }

        private static void GhiXoayVong(string thuMuc, DateTime ngay, byte[] dong)
        {
            string tienTo = ngay.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "-";
            DateTime hetHan = ngay.AddDays(-6);
            var tepCu = new List<FileInfo>();
            long tong = 0;
            foreach (FileInfo tep in new DirectoryInfo(thuMuc).GetFiles("*.jsonl"))
            {
                if (tep.Name.Length < 9 || tep.Name[8] != '-' ||
                    !DateTime.TryParseExact(tep.Name.Substring(0, 8), "yyyyMMdd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ngayTep))
                {
                    tong += tep.Length;
                    continue;
                }

                if (ngayTep < hetHan)
                {
                    tep.Delete();
                    continue;
                }

                tong += tep.Length;
                if (ngayTep < ngay)
                    tepCu.Add(tep);
            }

            string tepGhi = null;
            for (int so = 1; so <= SoTepMoiNgay; so++)
            {
                var tep = new FileInfo(Path.Combine(thuMuc,
                    tienTo + so.ToString(CultureInfo.InvariantCulture) + ".jsonl"));
                if (!tep.Exists || tep.Length + dong.Length <= GioiHanTep)
                {
                    tepGhi = tep.FullName;
                    break;
                }
            }

            if (tepGhi == null || dong.Length > GioiHanTep)
                return;

            foreach (FileInfo tep in tepCu.OrderBy(t => t.Name, StringComparer.Ordinal))
            {
                if (tong + dong.Length <= GioiHanTong)
                    break;
                long kichThuoc = tep.Length;
                tep.Delete();
                tong -= kichThuoc;
            }

            if (tong + dong.Length <= GioiHanTong)
            {
                using (var stream = new FileStream(tepGhi, FileMode.Append, FileAccess.Write, FileShare.Read))
                    stream.Write(dong, 0, dong.Length);
            }
        }
    }
}
