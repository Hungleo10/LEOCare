using Newtonsoft.Json;
using QLPhongKham.Services;
using System;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.SessionState;

namespace QLPhongKham.Client
{
    public class GeminiStream : HttpTaskAsyncHandler, IReadOnlySessionState
    {
        public override async Task ProcessRequestAsync(HttpContext context)
        {
            ChanDoanAI chanDoan = ChanDoanAI.BatDau();
            try
            {
                await XuLyYeuCauAsync(context, chanDoan);
            }
            finally
            {
                chanDoan?.GhiLog();
            }
        }

        private static async Task XuLyYeuCauAsync(HttpContext context, ChanDoanAI chanDoan)
        {
            HttpResponse response = context.Response;
            response.Cache.SetNoStore();
            response.TrySkipIisCustomErrors = true;
            response.Headers.Set("X-Content-Type-Options", "nosniff");

            if (context.Request.HttpMethod != "POST")
            {
                response.AppendHeader("Allow", "POST");
                TraLoiLoi(response, 405, "Chỉ hỗ trợ gửi tin nhắn qua POST.", chanDoan);
                return;
            }
            if (context.Request.ContentLength > 96 * 1024)
            {
                TraLoiLoi(response, 413, "Dữ liệu tin nhắn quá lớn.", chanDoan);
                return;
            }
            string contentType = context.Request.ContentType ?? string.Empty;
            bool dungContentType =
                string.Equals(
                    contentType,
                    "application/x-www-form-urlencoded",
                    StringComparison.OrdinalIgnoreCase) ||
                contentType.StartsWith(
                    "application/x-www-form-urlencoded;",
                    StringComparison.OrdinalIgnoreCase);

            if (!dungContentType)
            {
                TraLoiLoi(response, 415, "Định dạng gửi tin nhắn không được hỗ trợ.", chanDoan);
                return;
            }

            KetQuaTraLoiAI ketQua;
            string maHoiThoai;
            try
            {
                var form = context.Request.Unvalidated.Form;
                if (form["chatVersion"] != "3")
                {
                    if (chanDoan != null)
                        chanDoan.Loi = "widget_protocol_mismatch";
                    TraLoiLoi(response, 409, "Phiên bản trợ lý đã thay đổi. Bạn hãy tải lại trang để tiếp tục.", chanDoan);
                    return;
                }
                maHoiThoai = form["conversationId"];
                ketQua = await new AIService(chanDoan).TraLoiCoGioiHanAsync(context,
                    form["tinNhan"], form["widgetSession"], maHoiThoai, form["resetConversation"],
                    form["dongY"] == "1", CancellationToken.None);
            }
            catch (LoiTroChuyenAI ex)
            {
                if (chanDoan != null)
                {
                    chanDoan.Nguon = null;
                    if (ex.LyDo != LyDoAI.None)
                        chanDoan.Loi = ex.LyDo.ToString();
                }
                if (response.IsClientConnected)
                    TraLoiLoi(response, ex.MaHttp, ex.Message, chanDoan);
                return;
            }
            catch (OperationCanceledException) when (!response.IsClientConnected ||
                AIService.TokenNgatKetNoi(response).IsCancellationRequested)
            {
                if (chanDoan != null)
                    chanDoan.Loi = "client_disconnected";
                return;
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi LEOCare AI: {0}", ex.GetType().Name);
                if (chanDoan != null)
                {
                    chanDoan.Nguon = null;
                    if (chanDoan.Loi == null)
                        chanDoan.Loi = "request_error";
                }
                if (response.IsClientConnected)
                    TraLoiLoi(response, 502, "Dịch vụ AI tạm thời không khả dụng.", chanDoan);
                return;
            }

            if (!response.IsClientConnected)
            {
                if (chanDoan != null)
                    chanDoan.Loi = "client_disconnected";
                return;
            }

            response.ContentType = "text/event-stream";
            response.ContentEncoding = Encoding.UTF8;
            response.BufferOutput = false;
            response.Cache.AppendCacheExtension("no-transform");
            response.Headers.Set("X-Accel-Buffering", "no");
            try
            {
                response.Write("data: " + JsonConvert.SerializeObject(new
                {
                    text = ketQua.NoiDung,
                    emergency = ketQua.KhanCap,
                    topic = ketQua.Topic,
                    doctorName = ketQua.DoctorName,
                    specialty = ketQua.Specialty,
                    date = ketQua.Date,
                    links = (ketQua.MaLienKet ?? new string[0])
                        .Where(AIService.LienKetChat.All.ContainsKey)
                        .Select(ma => AIService.LienKetChat.All[ma])
                        .Select(link => new { label = link.Label, href = VirtualPathUtility.ToAbsolute(link.Path) })
                        .ToArray()
                }, Formatting.None) + "\n\nevent: done\ndata: " + JsonConvert.SerializeObject(new
                {
                    conversationId = maHoiThoai
                }, Formatting.None) + "\n\n");
                response.Flush();
                if (chanDoan != null)
                {
                    chanDoan.MaHttp = response.StatusCode;
                    chanDoan.PhatNguCanh = chanDoan.GhiNguCanh == "server_saved";
                }
            }
            catch (HttpException) when (!response.IsClientConnected)
            {
                if (chanDoan != null)
                    chanDoan.Loi = "client_disconnected";
            }
        }

        private static void TraLoiLoi(HttpResponse response, int maHttp, string message, ChanDoanAI chanDoan)
        {
            if (chanDoan != null)
                chanDoan.MaHttp = maHttp;
            response.StatusCode = maHttp;
            if (maHttp == 429)
                response.AppendHeader("Retry-After", "60");
            response.ContentType = "application/json";
            response.ContentEncoding = Encoding.UTF8;
            response.Write(JsonConvert.SerializeObject(new { message }));
        }

        public override bool IsReusable => false;
    }
}
