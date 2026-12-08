
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using QLPhongKham.BLL;
using QLPhongKham.Models;

namespace QLPhongKham.Services
{
    public static class ThongTinLienHePhongKham
    {
        public const string DiaChi = "LEOCare Demo";
        public const string DienThoai = "0000000000";
        public const string Email = "clinic@example.com";
        public const string GioLam = "7h - 20h | T2 - CN";
        public const string GhiChu = "Thông tin liên hệ giả lập dành cho bản demo.";
    }

    public class LEOCareKnowledgeService
    {
        private readonly BacSiBLL bacSiBLL = new BacSiBLL();

        private const int GioiHanKienThuc = 4500;

        internal string KienThucTinhChoChat()
        {
            // Trang chủ, Giới thiệu, Dịch vụ và menu Client.Master.
            return "LEOCare là website hỗ trợ tìm bác sĩ, chuyên khoa, đặt lịch và theo dõi lịch hẹn. " +
                "Trang Dịch vụ giới thiệu khám tổng quát, khám theo chuyên khoa, tư vấn AI và đặt lịch trực tuyến. " +
                "Danh bạ, chuyên khoa, ca làm công khai và tin đã xuất bản phải lấy qua công cụ khi cần dữ liệu mới.\n" +
                TaoFactsLienHe() + " " + ThongTinLienHePhongKham.GhiChu + "\n" +
                "Đăng ký bệnh nhân: tên đăng nhập, mật khẩu ít nhất 8 ký tự và xác nhận, họ tên, email. " +
                "Tài khoản mới cần nhập OTP email để kích hoạt trước khi đăng nhập. " +
                "Đăng nhập bằng tên đăng nhập và mật khẩu. Tài khoản cũ chưa xác minh email vẫn có thể đăng nhập; " +
                "mở Hồ sơ cá nhân → Email khôi phục hoặc nút Xác minh ngay. Đổi email yêu cầu mật khẩu hiện tại và xác minh email mới.\n" +
                "Khôi phục: trang Quên thông tin đăng nhập có Quên tên đăng nhập (email đã xác minh) và Quên mật khẩu " +
                "(tên đăng nhập cùng email đã xác minh). Quên cả hai thì lấy tên trước; đặt mật khẩu mới từ 8–128 ký tự " +
                "cần OTP mới. OTP email có 6 chữ số, hiệu lực 5 phút, gửi lại sau 60 giây. Khi không nhận mã, " +
                "kiểm tra hộp thư/spam; nếu không thể tự khôi phục hoặc chưa xác minh và không đăng nhập được thì dùng Liên hệ. " +
                "Chỉ nhập thông tin tài khoản/OTP ở trang chức năng, không nhập vào chat.\n" +
                TaoFactsDatLich() + " Sau khi đăng nhập, menu tài khoản có Hồ sơ cá nhân, Lịch hẹn của tôi và Lịch sử khám bệnh. " +
                "Trang Liên hệ có biểu mẫu gửi câu hỏi hoặc góp ý; trợ lý không gửi thay.";
        }

        internal sealed class DuLieuTraCuuChat
        {
            internal string Facts { get; set; }
            internal BacSiChat[] BacSi { get; set; } = new BacSiChat[0];
            internal string[] ChuyenKhoa { get; set; } = new string[0];
        }

        internal sealed class BacSiChat
        {
            public string DoctorRef { get; set; }
            public string FullName { get; set; }
            public string Specialty { get; set; }
            public string Degree { get; set; }
            public bool NeedsClarification { get; set; }
        }

        private static BacSiChat TaoBacSiChat(BacSiDTO bacSi, ChuyenKhoaDTO khoa, bool moHo = false)
        {
            return new BacSiChat
            {
                DoctorRef = Guid.NewGuid().ToString("N").Substring(0, 12),
                FullName = ChuanHoaNhanBacSi(LamSach(bacSi.HoTen)),
                Specialty = ChuanHoaNhanBacSi(LamSach(khoa?.TenChuyenKhoa ?? "")),
                Degree = ChuanHoaNhanBacSi(LamSach(bacSi.HocVi ?? "")),
                NeedsClarification = moHo
            };
        }

        internal static string ChuanHoaNhanBacSi(string text)
        {
            return Regex.Replace((text ?? "").Normalize(NormalizationForm.FormC), @"\s+", " ").Trim();
        }

        private static string BoDanhXungBacSi(string ten)
        {
            return Regex.Replace(ChuanHoaNhanBacSi(ten), @"^(?:bác sĩ|bs\.?)\s+",
                "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        internal async Task<DuLieuTraCuuChat> DocDanhBaChoChatAsync(
            string tenBacSi, string tenChuyenKhoa, CancellationToken token)
        {
            var danhBa = await bacSiBLL.DocDanhBaCongKhaiAsync(token).ConfigureAwait(false);
            var khoa = danhBa.Item1 ?? new List<ChuyenKhoaDTO>();
            var bacSi = danhBa.Item2 ?? new List<BacSiDTO>();
            if (tenChuyenKhoa != null)
            {
                string tenChuan = ChuanHoaTen(tenChuyenKhoa).Trim();
                khoa = khoa.Where(ck => ChuanHoaTen(ck.TenChuyenKhoa).Contains(tenChuan)).ToList();
                var maKhoa = new HashSet<int>(khoa.Select(ck => ck.MaChuyenKhoa));
                bacSi = bacSi.Where(bs => maKhoa.Contains(bs.MaChuyenKhoa)).ToList();
            }

            bool chiKhopMotPhan = false;
            if (tenBacSi != null)
            {
                tenBacSi = BoDanhXungBacSi(tenBacSi);
                var khopChinhXac = bacSi.Where(bs => string.Equals(ChuanHoaNhanBacSi(bs.HoTen),
                    tenBacSi, StringComparison.OrdinalIgnoreCase)).ToList();
                chiKhopMotPhan = khopChinhXac.Count == 0;
                bacSi = chiKhopMotPhan ? TimBacSiTheoTen(bacSi, TachTokenTen(tenBacSi)) : khopChinhXac;
            }

            int tongBacSi = bacSi.Count;
            var trungTen = new HashSet<string>(bacSi.GroupBy(bs => ChuanHoaNhanBacSi(bs.HoTen),
                StringComparer.OrdinalIgnoreCase).Where(nhom => nhom.Count() > 1).Select(nhom => nhom.Key),
                StringComparer.OrdinalIgnoreCase);
            bacSi = bacSi.Take(6).ToList();
            string[] tenKhoa = khoa.Take(15).Select(ck => LamSach(ck.TenChuyenKhoa)).ToArray();
            return new DuLieuTraCuuChat
            {
                BacSi = bacSi.Select(bs => TaoBacSiChat(bs,
                    khoa.FirstOrDefault(ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa),
                    chiKhopMotPhan || trungTen.Contains(ChuanHoaNhanBacSi(bs.HoTen)) ||
                    (tenBacSi != null && tongBacSi > 1))).ToArray(),
                ChuyenKhoa = tenKhoa,
                Facts = (tenBacSi == null ? "Chuyên khoa công khai (" + tenKhoa.Length + "/" + khoa.Count + "): " +
                    string.Join(", ", tenKhoa) + "\n" : "") +
                    (tongBacSi == 0 ? "Không tìm được bác sĩ công khai khớp." :
                        "Bác sĩ phù hợp với từ khóa (" + bacSi.Count + "/" + tongBacSi + "):\n") +
                    string.Join("\n", bacSi.Select(bs => MoTaBacSi(bs,
                        khoa.FirstOrDefault(ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa),
                        tenBacSi != null && tongBacSi == 1)))
            };
        }

        internal async Task<DuLieuTraCuuChat> DocLichChoChatAsync(
            string tenBacSi, string tenChuyenKhoa, DateTime? ngay, CancellationToken token)
        {
            var danhBa = await bacSiBLL.DocDanhBaCongKhaiAsync(token).ConfigureAwait(false);
            token.ThrowIfCancellationRequested();
            var khoa = danhBa.Item1 ?? new List<ChuyenKhoaDTO>();
            var bacSi = danhBa.Item2 ?? new List<BacSiDTO>();
            if (tenChuyenKhoa != null)
            {
                string tenChuan = ChuanHoaTen(tenChuyenKhoa).Trim();
                khoa = khoa.Where(ck => ChuanHoaTen(ck.TenChuyenKhoa).Contains(tenChuan)).ToList();
                var maKhoa = new HashSet<int>(khoa.Select(ck => ck.MaChuyenKhoa));
                bacSi = bacSi.Where(bs => maKhoa.Contains(bs.MaChuyenKhoa)).ToList();
            }

            bool chiKhopMotPhan = false;
            if (tenBacSi != null)
            {
                string ten = BoDanhXungBacSi(tenBacSi);
                var khop = bacSi.Where(bs => string.Equals(ChuanHoaNhanBacSi(bs.HoTen), ten,
                    StringComparison.OrdinalIgnoreCase)).ToList();
                chiKhopMotPhan = khop.Count == 0;
                bacSi = chiKhopMotPhan ? TimBacSiTheoTen(bacSi, TachTokenTen(ten)) : khop;
            }

            bool daXacDinh = bacSi.Count == 1 && !chiKhopMotPhan;
            var maKhoaKhop = new HashSet<int>(bacSi.Select(bs => bs.MaChuyenKhoa));
            var ketQua = new DuLieuTraCuuChat
            {
                BacSi = bacSi.Take(6).Select(bs => TaoBacSiChat(bs,
                    khoa.FirstOrDefault(ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa), moHo: !daXacDinh)).ToArray(),
                ChuyenKhoa = khoa.Where(ck => maKhoaKhop.Contains(ck.MaChuyenKhoa))
                    .Take(12).Select(ck => LamSach(ck.TenChuyenKhoa)).ToArray(),
                Facts = bacSi.Count == 0 ? "Không tìm được bác sĩ công khai khớp." :
                    "Chưa tra ca làm vì chưa xác định duy nhất bác sĩ; dùng danh sách ứng viên để hỏi làm rõ."
            };
            if (daXacDinh)
            {
                token.ThrowIfCancellationRequested();
                ketQua.Facts = ngay.HasValue ? TaoFactsLichLamViec(bacSi[0], ngay.Value, nemLoi: true)
                    : TaoFactsLichSapToi(bacSi[0], 14, nemLoi: true);
            }
            return ketQua;
        }

        public async Task<string> TraLoiDanhBaAsync(string cauHoi, string lichSu, CancellationToken token)
        {
            KetQuaTraCuuBacSi ketQua = await TraCuuBacSiAsync(cauHoi, lichSu, token)
                .ConfigureAwait(false);

            return ketQua == null ? null : ketQua.CauTraLoiLocal;
        }

        public sealed class KetQuaTraCuuBacSi
        {
            public BacSiDTO BacSi { get; set; }
            public ChuyenKhoaDTO ChuyenKhoa { get; set; }
            public List<BacSiDTO> UngVien { get; set; } = new List<BacSiDTO>();
            public bool MoHo { get; set; }
            public string CauTraLoiLocal { get; set; }
        }

        private static readonly HashSet<string> TuKhongPhaiTen =
            new HashSet<string>(StringComparer.Ordinal)
            {
                "bac", "si", "sy", "bs", "kham", "chuyen", "nao", "ten",
                "khong", "co", "vay", "a", "oi",
                "gi", "la", "ai", "cua", "va", "cho", "toi", "ban", "muon",
                "hoi", "thong", "tin", "ve", "vi", "nguoi", "nay", "ay", "duoc", "giup",
                "phai", "trong", "mot", "cac", "nhung", "vua", "nhac"
            };

        private static readonly HashSet<string> TuKhongPhaiTenChuyenKhoa =
            new HashSet<string>(StringComparer.Ordinal)
            {
                "chuyen", "khoa", "nao", "gi", "la", "cua", "va", "cho",
                "toi", "ban", "muon", "hoi", "ve", "nay", "do", "duoc",
                "giup", "the", "phai", "trong", "mot", "cac", "nhung"
            };

        public async Task<KetQuaTraCuuBacSi> TraCuuBacSiAsync(
            string cauHoi, string lichSu, CancellationToken token)
        {
            string hoi = ChuanHoaTen(cauHoi);

            bool hoiBacSi = hoi.Contains(" bac si ") ||
                hoi.Contains(" bac sy ") || hoi.Contains(" bs ");
            bool hoiKhoa = hoi.Contains(" chuyen khoa ") ||
                hoi.Contains(" khoa ");
            bool hoiTiep = hoi.Contains(" nguoi do ") ||
                hoi.Contains(" bac si ay ") || hoi.Contains(" bac si do ") ||
                hoi.Contains(" bac si nay ") || hoi.Contains(" bac si vua nhac ") ||
                hoi.Contains(" nguoi vua nhac ") || hoi.Contains(" vi do ");

            // "Đỗ" là họ hợp lệ, không phải đại từ "đó".
            if (Regex.IsMatch(cauHoi ?? "", @"(?i)\bđỗ\b"))
                hoiTiep = false;

            if (!hoiBacSi && !hoiKhoa && !hoiTiep)
                return null;

            var danhBa = await bacSiBLL.DocDanhBaCongKhaiAsync(token)
                .ConfigureAwait(false);

            List<ChuyenKhoaDTO> danhSachChuyenKhoa =
                danhBa.Item1 ?? new List<ChuyenKhoaDTO>();
            List<BacSiDTO> danhSachBacSi =
                danhBa.Item2 ?? new List<BacSiDTO>();

            List<string> tenCanTim = TrichXuatTenCanTim(hoi);

            if (hoiTiep && tenCanTim.Count == 1 &&
                (tenCanTim[0] == "do" || tenCanTim[0] == "ay" ||
                 tenCanTim[0] == "nay"))
            {
                tenCanTim = new List<string>();
            }

            if (tenCanTim.Count == 1 && tenCanTim[0] == "khoa" &&
                hoi.Contains(" chuyen khoa "))
            {
                tenCanTim = new List<string>();
            }

            // Tránh biến tên chuyên khoa thành tên bác sĩ.
            bool tenTrungChuyenKhoa = tenCanTim.Count > 0 &&
                danhSachChuyenKhoa.Any(ck =>
                    KhopTokenTen(ck.TenChuyenKhoa, tenCanTim));

            List<BacSiDTO> ungVien = tenCanTim.Count == 0 || tenTrungChuyenKhoa
                ? new List<BacSiDTO>()
                : TimBacSiTheoTen(danhSachBacSi, tenCanTim);

            if (ungVien.Count > 0)
                return TaoKetQuaBacSi(ungVien, danhSachChuyenKhoa);

            if (tenTrungChuyenKhoa && (hoiBacSi || hoiKhoa))
            {
                List<ChuyenKhoaDTO> khoaKhop = danhSachChuyenKhoa
                    .Where(ck => KhopTokenTen(ck.TenChuyenKhoa, tenCanTim))
                    .ToList();

                if (hoiBacSi)
                {
                    List<BacSiDTO> bacSiTheoKhoa = danhSachBacSi
                        .Where(bs => khoaKhop.Any(ck =>
                            ck.MaChuyenKhoa == bs.MaChuyenKhoa))
                        .ToList();

                    return bacSiTheoKhoa.Count == 1
                        ? TaoKetQuaBacSi(bacSiTheoKhoa, danhSachChuyenKhoa)
                        : new KetQuaTraCuuBacSi
                        {
                            CauTraLoiLocal = LietKeBacSi(
                                bacSiTheoKhoa, danhSachChuyenKhoa)
                        };
                }

                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal = LietKeChuyenKhoa(khoaKhop)
                };
            }

            if (hoiTiep)
            {
                List<BacSiDTO> trongNguCanh =
                    TimBacSiTrongNguCanh(lichSu, danhSachBacSi);

                if (trongNguCanh.Count > 0)
                    return TaoKetQuaBacSi(trongNguCanh, danhSachChuyenKhoa);

                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal =
                        "Mình chưa xác định được bác sĩ bạn đang nhắc đến. " +
                        "Bạn vui lòng gửi lại họ tên bác sĩ hoặc chọn bác sĩ trong danh bạ."
                };
            }

            if (tenCanTim.Count > 0 && !tenTrungChuyenKhoa)
            {
                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal =
                        "Mình chưa tìm thấy bác sĩ phù hợp với tên bạn hỏi " +
                        "trong danh bạ công khai. Bạn kiểm tra lại họ tên " +
                        "hoặc xem trang Đội ngũ bác sĩ để tra cứu."
                };
            }

            if (hoiKhoa && !hoiBacSi)
                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal = LietKeChuyenKhoa(danhSachChuyenKhoa)
                };

            if (hoiBacSi)
                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal = LietKeBacSi(
                        danhSachBacSi, danhSachChuyenKhoa)
                };

            return null;
        }

        private static KetQuaTraCuuBacSi TaoKetQuaBacSi(
            List<BacSiDTO> ungVien, List<ChuyenKhoaDTO> danhSachChuyenKhoa)
        {
            if (ungVien.Count > 1)
            {
                return new KetQuaTraCuuBacSi
                {
                    MoHo = true,
                    UngVien = ungVien,
                    CauTraLoiLocal = TaoCauHoiPhanBiet(
                        ungVien, danhSachChuyenKhoa)
                };
            }

            BacSiDTO bacSi = ungVien[0];
            ChuyenKhoaDTO chuyenKhoa = danhSachChuyenKhoa
                .FirstOrDefault(ck => ck.MaChuyenKhoa == bacSi.MaChuyenKhoa);

            return new KetQuaTraCuuBacSi
            {
                BacSi = bacSi,
                ChuyenKhoa = chuyenKhoa,
                UngVien = new List<BacSiDTO> { bacSi },
                CauTraLoiLocal = MoTaBacSi(bacSi, chuyenKhoa, true)
            };
        }

        private static List<BacSiDTO> TimBacSiTheoTen(
            List<BacSiDTO> danhSachBacSi, List<string> tenCanTim)
        {
            if (tenCanTim.Count == 0)
                return new List<BacSiDTO>();

            var diemTheoBacSi = new List<KeyValuePair<BacSiDTO, int>>();

            foreach (BacSiDTO bs in danhSachBacSi)
            {
                List<string> tokenTen = TachTokenTen(bs.HoTen);
                if (tokenTen.Count == 0)
                    continue;

                bool khopDayDu = tokenTen.All(t => tenCanTim.Contains(t));
                int diem = khopDayDu ? 100 + tokenTen.Count : 0;

                if (!khopDayDu)
                {
                    if (tenCanTim.Contains(tokenTen[tokenTen.Count - 1]))
                        diem += 60;

                    for (int i = 0; i < tokenTen.Count - 1; i++)
                    {
                        if (tenCanTim.Contains(tokenTen[i]))
                            diem += 15;
                    }
                }

                if (diem > 0)
                    diemTheoBacSi.Add(
                        new KeyValuePair<BacSiDTO, int>(bs, diem));
            }

            if (diemTheoBacSi.Count == 0)
                return new List<BacSiDTO>();

            int diemCaoNhat = diemTheoBacSi.Max(x => x.Value);
            return diemTheoBacSi
                .Where(x => x.Value == diemCaoNhat)
                .Select(x => x.Key)
                .ToList();
        }

        private static List<string> TrichXuatTenCanTim(string hoi)
        {
            string hoiTen = hoi
                .Replace(" chuyen khoa ", " ")
                .Replace(" khoa gi ", " ")
                .Replace(" khoa nao ", " ")
                .Replace(" the nao ", " ");

            string doan = hoiTen;
            int viTriTen = hoiTen.LastIndexOf(" ten ", StringComparison.Ordinal);

            if (viTriTen >= 0)
            {
                doan = hoiTen.Substring(viTriTen + 5);
            }
            else
            {
                int viTriBacSi = hoiTen.IndexOf(" bac si ", StringComparison.Ordinal);
                int doDaiNhan = 8;

                if (viTriBacSi < 0)
                {
                    viTriBacSi = hoiTen.IndexOf(" bac sy ", StringComparison.Ordinal);
                }

                if (viTriBacSi < 0)
                {
                    viTriBacSi = hoiTen.IndexOf(" bs ", StringComparison.Ordinal);
                    doDaiNhan = 4;
                }

                if (viTriBacSi >= 0)
                    doan = hoiTen.Substring(viTriBacSi + doDaiNhan);
            }

            return doan.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 2 && !TuKhongPhaiTen.Contains(t))
                .Distinct(StringComparer.Ordinal)
                .ToList();
        }

        private static List<string> TachTokenTen(string ten)
        {
            return ChuanHoaTen(ten)
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= 2)
                .ToList();
        }

        private static bool KhopTokenTen(string ten, List<string> tokenCanTim)
        {
            List<string> token = TachTokenTen(ten)
                .Where(t => !TuKhongPhaiTenChuyenKhoa.Contains(t))
                .ToList();

            return token.Count > 0 && token.All(t => tokenCanTim.Contains(t));
        }

        private static List<BacSiDTO> TimBacSiTrongNguCanh(
            string lichSu, List<BacSiDTO> danhSachBacSi)
        {
            string doanTroLy = LayDoanTheoNhan(
                lichSu, "Trợ lý:", "Người dùng:");
            List<BacSiDTO> khopTroLy =
                TimBacSiTrongDoan(doanTroLy, danhSachBacSi);

            if (khopTroLy.Count > 0)
                return khopTroLy;

            string doanNguoiDung = LayDoanTheoNhan(
                lichSu, "Người dùng:", "Trợ lý:");

            if (!CoDauHieuHoiBacSi(doanNguoiDung))
                return new List<BacSiDTO>();

            bool coTenDo = Regex.IsMatch(
                doanNguoiDung ?? "", @"(?i)\bđỗ\b");
            List<string> tenCanTim = TrichXuatTenCanTim(
                ChuanHoaTen(doanNguoiDung));

            if (!coTenDo && tenCanTim.Count == 1 &&
                (tenCanTim[0] == "do" || tenCanTim[0] == "ay" ||
                 tenCanTim[0] == "nay"))
            {
                return new List<BacSiDTO>();
            }

            return TimBacSiTheoTen(danhSachBacSi, tenCanTim);
        }

        private static bool CoDauHieuHoiBacSi(string noiDung)
        {
            string chuan = ChuanHoaTen(noiDung);
            return chuan.Contains(" bac si ") ||
                chuan.Contains(" bac sy ") ||
                chuan.Contains(" bs ") ||
                chuan.Contains(" ten ");
        }

        private static List<BacSiDTO> TimBacSiTrongDoan(
            string doan, List<BacSiDTO> danhSachBacSi)
        {
            string doanChuan = ChuanHoaTen(doan);
            var ketQua = new List<BacSiDTO>();

            foreach (BacSiDTO bs in danhSachBacSi)
            {
                string tenChuan = ChuanHoaTen(bs.HoTen);
                if (tenChuan.Length > 2 && doanChuan.Contains(tenChuan) &&
                    !ketQua.Any(x => x.MaBacSi == bs.MaBacSi))
                {
                    ketQua.Add(bs);
                }
            }

            return ketQua;
        }

        private static string LayDoanTheoNhan(
            string lichSu, string nhan, string nhanKetThuc)
        {
            if (string.IsNullOrWhiteSpace(lichSu))
                return "";

            int viTri = lichSu.LastIndexOf(
                nhan, StringComparison.OrdinalIgnoreCase);
            if (viTri < 0)
                return "";

            string doan = lichSu.Substring(viTri + nhan.Length);
            int viTriKetThuc = doan.IndexOf(
                nhanKetThuc, StringComparison.OrdinalIgnoreCase);

            if (viTriKetThuc >= 0)
                doan = doan.Substring(0, viTriKetThuc);

            return doan;
        }

        private static string MoTaBacSi(
            BacSiDTO bs, ChuyenKhoaDTO chuyenKhoa, bool kemGioiThieu)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Bác sĩ ").Append(LamSach(bs.HoTen));
            sb.Append(" - Chuyên khoa: ")
                .Append(chuyenKhoa == null ? "chưa cập nhật" :
                    LamSach(chuyenKhoa.TenChuyenKhoa));

            if (!string.IsNullOrWhiteSpace(bs.HocVi))
                sb.Append("; Học vị: ").Append(LamSach(bs.HocVi));

            if (bs.SoNamKinhNghiem.HasValue)
                sb.Append("; Kinh nghiệm: ")
                    .Append(bs.SoNamKinhNghiem.Value)
                    .Append(" năm");

            if (kemGioiThieu && !string.IsNullOrWhiteSpace(bs.GioiThieu))
                sb.Append("\nGiới thiệu: ").Append(RutGon(bs.GioiThieu, 500));

            if (kemGioiThieu && !string.IsNullOrWhiteSpace(bs.QuaTrinhCongTac))
                sb.Append("\nQuá trình công tác: ")
                    .Append(RutGon(bs.QuaTrinhCongTac, 500));

            return sb.ToString();
        }

        private static string MoTaBacSiNgan(
            BacSiDTO bs, ChuyenKhoaDTO chuyenKhoa)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(LamSach(bs.HoTen));
            sb.Append(" - ")
                .Append(chuyenKhoa == null ? "Chưa rõ chuyên khoa" :
                    LamSach(chuyenKhoa.TenChuyenKhoa));

            if (!string.IsNullOrWhiteSpace(bs.HocVi))
                sb.Append("; ").Append(LamSach(bs.HocVi));

            if (bs.SoNamKinhNghiem.HasValue)
                sb.Append("; ").Append(bs.SoNamKinhNghiem.Value)
                    .Append(" năm kinh nghiệm");

            return sb.ToString();
        }

        private static string TaoCauHoiPhanBiet(
            List<BacSiDTO> ungVien, List<ChuyenKhoaDTO> danhSachChuyenKhoa)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Mình tìm thấy nhiều bác sĩ khớp với tên bạn hỏi:");
            sb.AppendLine(string.Join("\n", ungVien.Take(8).Select(bs =>
                "- " + MoTaBacSiNgan(bs,
                    danhSachChuyenKhoa.FirstOrDefault(
                        ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa)))));
            sb.Append("Vui lòng cho mình họ tên đầy đủ hoặc chuyên khoa để phân biệt.");
            return sb.ToString();
        }

        private static string LietKeBacSi(
            List<BacSiDTO> danhSachBacSi, List<ChuyenKhoaDTO> danhSachChuyenKhoa)
        {
            if (danhSachBacSi.Count == 0)
                return "Hiện chưa có dữ liệu bác sĩ trong danh bạ công khai.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Danh bạ công khai hiện có các bác sĩ:");
            sb.AppendLine(string.Join("\n", danhSachBacSi.Take(8).Select(bs =>
                "- " + MoTaBacSiNgan(bs,
                    danhSachChuyenKhoa.FirstOrDefault(
                        ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa)))));
            sb.Append("Bạn có thể hỏi tên bác sĩ cụ thể hoặc chuyên khoa.");
            return sb.ToString();
        }

        private static string LietKeChuyenKhoa(
            List<ChuyenKhoaDTO> danhSachChuyenKhoa)
        {
            return danhSachChuyenKhoa.Count == 0
                ? "Hiện chưa có dữ liệu chuyên khoa trong danh bạ công khai."
                : "Các chuyên khoa trong danh bạ công khai: " +
                  string.Join(", ", danhSachChuyenKhoa
                    .Take(12).Select(ck => LamSach(ck.TenChuyenKhoa))) +
                  ". Bạn có thể hỏi tên bác sĩ hoặc chuyên khoa cụ thể.";
        }

        public string TaoFactsBacSi(
            BacSiDTO bacSi, ChuyenKhoaDTO chuyenKhoa)
        {
            return MoTaBacSi(bacSi, chuyenKhoa, true);
        }

        public string TaoNguCanhBacSi(
            BacSiDTO bacSi, ChuyenKhoaDTO chuyenKhoa)
        {
            return "Người dùng đang hỏi về bác sĩ " +
                LamSach(bacSi.HoTen) +
                (chuyenKhoa == null
                    ? "."
                    : " thuộc chuyên khoa " +
                      LamSach(chuyenKhoa.TenChuyenKhoa) + ".");
        }

        public string TaoFactsDatLich()
        {
            return "Đặt lịch khám tại LEOCare: cần đăng nhập tài khoản bệnh nhân; " +
                "mở trang Đặt lịch khám; chọn chuyên khoa, bác sĩ, ngày và khung giờ phù hợp; " +
                "nhập lý do khám nếu cần; xác nhận và chờ phòng khám xác nhận. " +
                "Trợ lý không kiểm tra/xác nhận giờ trống, không xem hoặc hủy lịch cá nhân.";
        }

        public string TaoFactsLienHe()
        {
            return "Phòng khám LEOCare. Địa chỉ: " +
                ThongTinLienHePhongKham.DiaChi +
                ". Điện thoại: " + ThongTinLienHePhongKham.DienThoai +
                ". Email: " + ThongTinLienHePhongKham.Email +
                ". Giờ làm việc: " + ThongTinLienHePhongKham.GioLam +
                ". Có thể gửi lời nhắn qua trang Liên hệ.";
        }

        public string TaoFactsGioiThieuPhongKham()
        {
            return "LEOCare là hệ thống website quản lý và đặt lịch khám của phòng khám LEOCare. " +
                "Hệ thống hỗ trợ tìm hiểu chuyên khoa, xem hồ sơ bác sĩ, đăng ký lịch khám " +
                "và theo dõi lịch hẹn của người dùng. " +
                "Định hướng của LEOCare là trải nghiệm đơn giản, rõ ràng, thuận tiện trên " +
                "máy tính, máy tính bảng và điện thoại; lấy người bệnh làm trung tâm. " +
                "Các giá trị được giới thiệu trên website: Tận tâm, Tin cậy, Thuận tiện. " +
                "Địa chỉ: " + ThongTinLienHePhongKham.DiaChi +
                ". Giờ làm việc: " + ThongTinLienHePhongKham.GioLam + ".";
        }

        public string TaoFactsDichVu()
        {
            return "Các nhóm dịch vụ LEOCare giới thiệu trên website:\n" +
                "1. Khám sức khỏe tổng quát: bác sĩ đánh giá tình trạng sức khỏe, tư vấn và hướng dẫn chăm sóc.\n" +
                "2. Khám theo chuyên khoa: xem danh sách chuyên khoa và đội ngũ bác sĩ để lựa chọn.\n" +
                "3. Hỗ trợ tư vấn sức khỏe qua LEOCare AI: nội dung chỉ mang tính tham khảo, không thay thế bác sĩ.\n" +
                "4. Đặt lịch khám trực tuyến: chọn chuyên khoa, bác sĩ, ngày và khung giờ để gửi yêu cầu.\n" +
                "Quy trình gồm 4 bước: đăng nhập, chọn bác sĩ, chọn lịch khám, xác nhận.";
        }

        public string TaoFactsDangKyDangNhap()
        {
            return "ĐĂNG KÝ TÀI KHOẢN BỆNH NHÂN:\n" +
                "- Mở trang Đăng ký: /Client/DangKyBenhNhan.aspx.\n" +
                "- Cần tên đăng nhập, mật khẩu ít nhất 8 ký tự, xác nhận mật khẩu, họ tên và email.\n" +
                "- Sau khi gửi form, tài khoản ở trạng thái chờ kích hoạt; hệ thống gửi OTP 6 chữ số tới email đăng ký.\n" +
                "- Nhập đúng OTP để kích hoạt tài khoản. OTP có hiệu lực 5 phút; có thể gửi lại sau 60 giây.\n" +
                "- Chỉ sau khi kích hoạt thành công mới đăng nhập được tại /Login.aspx.\n" +
                "- Nếu không nhận được OTP, kiểm tra hộp thư/spam, thử gửi lại sau 60 giây hoặc liên hệ hỗ trợ tại /Client/LienHe.aspx.\n" +
                "ĐĂNG NHẬP:\n" +
                "- Mở /Login.aspx, nhập tên đăng nhập và mật khẩu.\n" +
                "- Tài khoản đăng ký mới chưa kích hoạt email sẽ chưa đăng nhập được.\n" +
                "TÀI KHOẢN ĐANG DÙNG:\n" +
                "- Tài khoản đã tạo trước đây nhưng chưa xác minh email vẫn có thể đăng nhập.\n" +
                "- Sau khi đăng nhập có thể hiện nhắc nhở với nút Xác minh ngay hoặc Để sau.\n" +
                "- Chọn Xác minh ngay để mở mục Email khôi phục trong Hồ sơ cá nhân.\n" +
                "- Không gửi mật khẩu hoặc OTP cho trợ lý chat.";
        }

        public string TaoFactsXacMinhEmail()
        {
            return "XÁC MINH EMAIL LEOCARE:\n" +
                "- Tài khoản đăng ký mới cần OTP gửi tới email để kích hoạt trước khi đăng nhập.\n" +
                "- Email đã xác minh dùng để bảo vệ tài khoản và là kênh nhận OTP khi khôi phục tên đăng nhập/mật khẩu.\n" +
                "- Bệnh nhân: mở Hồ sơ cá nhân tại /Client/HoSoCaNhan.aspx, tìm mục Email khôi phục.\n" +
                "- Bác sĩ: mở Hồ sơ cá nhân tại /BacSi/HoSoCaNhan.aspx, tìm mục Email khôi phục.\n" +
                "- Nhấn Gửi mã xác minh; hệ thống gửi OTP 6 chữ số tới email hiện tại.\n" +
                "- Nhập OTP và nhấn Xác nhận email. OTP có hiệu lực 5 phút; gửi lại sau 60 giây.\n" +
                "- Nếu chưa xác minh, sau khi đăng nhập có thể hiện nhắc nhở; chọn Xác minh ngay hoặc Để sau.\n" +
                "- Đổi email cần nhập mật khẩu hiện tại; sau khi đổi, trạng thái xác minh được đặt lại và phải xác minh email mới.\n" +
                "- Nếu không nhận được OTP: kiểm tra hộp thư/spam, chờ 60 giây gửi lại; nếu vẫn lỗi, liên hệ hỗ trợ tại /Client/LienHe.aspx.\n" +
                "- Chỉ chủ tài khoản tự thực hiện; không hỗ trợ thao tác trên tài khoản của người khác.\n" +
                "- Không gửi mật khẩu hoặc OTP cho trợ lý chat.";
        }

        public string TaoFactsKhoiPhucTaiKhoan()
        {
            return "KHÔI PHỤC TÀI KHOẢN LEOCARE:\n" +
                "- Trang chức năng: /QuenMatKhau.aspx. Dùng chung cho Bệnh nhân và Bác sĩ; không cần chọn vai trò.\n" +
                "- Có 2 lựa chọn: Quên mật khẩu và Quên tên đăng nhập.\n" +
                "QUÊN MẬT KHẨU:\n" +
                "1. Chọn Quên mật khẩu.\n" +
                "2. Nhập tên đăng nhập và email đã xác minh.\n" +
                "3. Nhận OTP 6 chữ số qua email, nhập OTP.\n" +
                "4. Đặt mật khẩu mới từ 8 đến 128 ký tự.\n" +
                "5. Đăng nhập lại tại /Login.aspx.\n" +
                "QUÊN TÊN ĐĂNG NHẬP:\n" +
                "1. Chọn Quên tên đăng nhập.\n" +
                "2. Nhập email đã xác minh.\n" +
                "3. Nhận và nhập OTP 6 chữ số.\n" +
                "4. Hệ thống hiển thị tên đăng nhập sau khi xác minh.\n" +
                "5. Có thể chọn Tôi cũng quên mật khẩu để chuyển sang đặt lại mật khẩu; cần nhận OTP mới.\n" +
                "QUÊN CẢ HAI:\n" +
                "- Nếu không nhớ tên đăng nhập, chọn Quên tên đăng nhập trước để nhận lại tên, sau đó đặt lại mật khẩu.\n" +
                "- Nếu còn nhớ tên đăng nhập, chọn Quên mật khẩu và nhập tên đăng nhập + email đã xác minh.\n" +
                "LƯU Ý BẢO MẬT:\n" +
                "- Chỉ tài khoản có email đã xác minh mới khôi phục trực tuyến được.\n" +
                "- Hệ thống không hiển thị tên đăng nhập, vai trò hay trạng thái tài khoản trước khi xác minh OTP.\n" +
                "- OTP có hiệu lực 5 phút, dùng một lần, giới hạn số lần nhập sai và gửi lại sau 60 giây.\n" +
                "- Nếu email chưa xác minh, không nhận được OTP, email dùng chung cho nhiều tài khoản hoặc không thể khôi phục: liên hệ hỗ trợ tại /Client/LienHe.aspx.\n" +
                "- Nếu vẫn đăng nhập được nhưng email chưa xác minh, hãy xác minh trong Hồ sơ cá nhân trước khi dùng chức năng khôi phục.\n" +
                "- Nếu tài khoản bị khóa hoặc không đăng nhập được sau khi đã làm đúng quy trình, liên hệ hỗ trợ để được kiểm tra.\n" +
                "- Không cung cấp mật khẩu hoặc OTP cho trợ lý chat; trợ lý không tra cứu hay xác nhận trạng thái tài khoản cụ thể.\n" +
                "- Chỉ chủ tài khoản tự thực hiện; trợ lý không hỗ trợ chiếm hoặc khôi phục tài khoản của người khác.";
        }

        public string TaoTraLoiNganGioiThieu()
        {
            return "LEOCare là hệ thống quản lý và đặt lịch khám của phòng khám LEOCare. " +
                "Bạn có thể xem đội ngũ bác sĩ, chuyên khoa, dịch vụ hoặc đặt lịch trực tuyến. " +
                "Bạn muốn tìm hiểu phần nào?";
        }

        public string TaoTraLoiNganDichVu()
        {
            return "LEOCare có khám tổng quát, khám theo chuyên khoa, tư vấn sức khỏe qua AI " +
                "và đặt lịch trực tuyến. Bạn muốn xem dịch vụ nào?";
        }

        public string TaoTraLoiNganDangKy()
        {
            return "Bạn mở trang Đăng ký, nhập tên đăng nhập, mật khẩu, họ tên và email. " +
                "Sau khi gửi, nhập OTP 6 chữ số gửi tới email để kích hoạt tài khoản rồi đăng nhập. " +
                "Nếu chưa nhận được mã, bạn có thể gửi lại sau 60 giây hoặc liên hệ hỗ trợ.";
        }

        public string TaoTraLoiNganXacMinhEmail(string boiCanh = "")
        {
            string hoi = ChuanHoaTen(boiCanh);

            bool khongDangNhap = hoi.Contains(" khong dang nhap duoc ") ||
                hoi.Contains(" dang nhap khong duoc ") ||
                hoi.Contains(" khong vao duoc tai khoan ");
            bool dangKyMoi = hoi.Contains(" dang ky moi ") ||
                hoi.Contains(" vua dang ky ") ||
                hoi.Contains(" kich hoat tai khoan ") ||
                hoi.Contains(" otp dang ky ");

            // Chưa đăng nhập được thì không hướng dẫn vào Hồ sơ cá nhân.
            if (khongDangNhap || dangKyMoi)
            {
                return "Bạn chưa đăng nhập được nên không thể vào Hồ sơ cá nhân. " +
                    "Nếu tài khoản vừa đăng ký, hãy nhập OTP 6 chữ số đã gửi tới email " +
                    "để kích hoạt tài khoản rồi đăng nhập. Nếu là tài khoản cũ, " +
                    "vui lòng liên hệ hỗ trợ qua trang Liên hệ để được kiểm tra.";
            }

            return "Bạn vào Hồ sơ cá nhân, mục Email khôi phục, nhấn Gửi mã xác minh " +
                "rồi nhập OTP 6 chữ số gửi tới email. Nếu chưa nhận được mã, " +
                "chờ 60 giây để gửi lại hoặc kiểm tra hộp thư/spam. " +
                "Nếu chưa đăng nhập được, hãy dùng OTP đăng ký để kích hoạt hoặc liên hệ hỗ trợ.";
        }

        public string TaoTraLoiNganKhoiPhucTaiKhoan(string boiCanh = "")
        {
            string hoi = ChuanHoaTen(boiCanh);

            bool chuaXacMinh = hoi.Contains(" chua xac minh ") ||
                hoi.Contains(" chua duoc xac minh ") ||
                hoi.Contains(" khong xac minh duoc ");
            bool khongNhanMa = hoi.Contains(" khong nhan duoc ma ") ||
                hoi.Contains(" khong nhan ma ") ||
                hoi.Contains(" khong thay ma ") ||
                hoi.Contains(" khong nhan duoc otp ") ||
                hoi.Contains(" khong nhan otp ");
            bool khongDangNhap = hoi.Contains(" khong dang nhap duoc ") ||
                hoi.Contains(" dang nhap khong duoc ") ||
                hoi.Contains(" khong vao duoc tai khoan ");
            bool quenCaHai = hoi.Contains(" quen ca hai ") ||
                hoi.Contains(" quen het ") ||
                (hoi.Contains(" quen ca ten dang nhap ") && hoi.Contains(" mat khau "));

            // Email chưa xác minh hoặc không nhận được OTP là điều kiện chặn khôi phục trực tuyến.
            if (chuaXacMinh)
            {
                if (khongDangNhap)
                {
                    return "Trường hợp email chưa xác minh và bạn không đăng nhập được, " +
                        "hệ thống chưa thể gửi OTP khôi phục. Bạn vui lòng liên hệ hỗ trợ " +
                        "qua trang Liên hệ để được kiểm tra tài khoản.";
                }

                return "Email chưa xác minh nên chức năng khôi phục trực tuyến chưa dùng được. " +
                    "Nếu bạn vẫn đăng nhập được, hãy xác minh email trong Hồ sơ cá nhân trước; " +
                    "nếu không đăng nhập được, vui lòng liên hệ hỗ trợ qua trang Liên hệ.";
            }

            if (khongNhanMa)
            {
                return "Nếu không nhận được mã khôi phục, bạn kiểm tra hộp thư/spam và " +
                    "chờ 60 giây để gửi lại; nếu vẫn không nhận được, hãy liên hệ hỗ trợ " +
                    "qua trang Liên hệ. Chức năng khôi phục chỉ dùng được với email đã xác minh.";
            }

            if (quenCaHai)
            {
                return "Bạn mở liên kết Quên thông tin đăng nhập ở trang Đăng nhập, " +
                    "chọn Quên tên đăng nhập trước để nhận lại tên, rồi chọn đặt lại mật khẩu. " +
                    "Hệ thống gửi OTP tới email đã xác minh; nếu không nhận được mã, " +
                    "bạn có thể gửi lại sau 60 giây hoặc liên hệ hỗ trợ.";
            }

            return "Bạn mở liên kết Quên thông tin đăng nhập ở trang Đăng nhập, " +
                "rồi chọn Quên mật khẩu hoặc Quên tên đăng nhập. " +
                "Hệ thống gửi OTP tới email đã xác minh; sau khi nhập OTP, " +
                "bạn đặt mật khẩu mới hoặc xem tên đăng nhập. " +
                "Nếu email chưa xác minh hoặc không nhận được mã, vui lòng liên hệ hỗ trợ.";
        }

        public string TaoTraLoiNganSuDungWebsite()
        {
            return "Bạn có thể dùng menu chính để mở Trang chủ, Đội ngũ bác sĩ, Chuyên khoa, " +
                "Dịch vụ, Tin tức hoặc Liên hệ. Sau khi đăng nhập, mục tài khoản có " +
                "Hồ sơ cá nhân, Lịch hẹn của tôi và Lịch sử khám bệnh.";
        }

        public string TaoTraLoiNganLienHe()
        {
            return "Bạn có thể liên hệ LEOCare qua điện thoại " +
                ThongTinLienHePhongKham.DienThoai + ", email " +
                ThongTinLienHePhongKham.Email + ", địa chỉ " +
                ThongTinLienHePhongKham.DiaChi + ". Giờ làm việc: " +
                ThongTinLienHePhongKham.GioLam +
                ". Bạn cũng có thể gửi lời nhắn qua trang Liên hệ.";
        }

        public string TaoFactsSuDungWebsite()
        {
            return "Các khu vực chính trên website LEOCare: Trang chủ, Giới thiệu, Đội ngũ bác sĩ, " +
                "Chuyên khoa, Dịch vụ y tế, Tin tức, Liên hệ. " +
                "Người bệnh đã đăng nhập có thể mở Hồ sơ cá nhân, Lịch hẹn của tôi và Lịch sử khám bệnh. " +
                "Mục Email khôi phục trong Hồ sơ cá nhân dùng để xác minh email và đổi email nhận OTP. " +
                "Trang Quên mật khẩu/Quên tên đăng nhập dùng để khôi phục tài khoản khi còn email đã xác minh. " +
                "Để đặt lịch: đăng nhập, mở Đặt lịch khám, chọn chuyên khoa, bác sĩ, ngày, khung giờ, " +
                "nhập lý do nếu cần rồi xác nhận. " +
                "Trợ lý không tự xem, xác nhận hoặc hủy lịch hẹn cá nhân thay người dùng.";
        }

        public string TaoFactsKhaNangAI()
        {
            return "LEOCare AI hỗ trợ thông tin công khai về phòng khám, bác sĩ, chuyên khoa, dịch vụ, " +
                "lịch làm việc công khai, tin tức đã xuất bản, quy trình đặt lịch, đăng ký, đăng nhập, " +
                "xác minh email, khôi phục tên đăng nhập/mật khẩu và hướng dẫn sử dụng website. " +
                "AI không xem hồ sơ bệnh án, tài khoản, lịch hẹn cá nhân hoặc dữ liệu quản trị; " +
                "không chẩn đoán, không kê đơn, không xác nhận lịch trống và không thay thế bác sĩ. " +
                "AI không tra cứu trạng thái xác minh email của một tài khoản cụ thể.";
        }

        public string TaoFactsLichLamViec(BacSiDTO bacSi, DateTime ngay)
        {
            return TaoFactsLichLamViec(bacSi, ngay, nemLoi: false);
        }

        private string TaoFactsLichLamViec(BacSiDTO bacSi, DateTime ngay, bool nemLoi)
        {
            if (bacSi == null || ngay == DateTime.MinValue)
                return "";

            List<LichLamViecDTO> danhSach;

            try
            {
                danhSach = new LichLamViecBLL()
                    .LayTheoBacSiVaNgay(bacSi.MaBacSi, ngay)
                    ?? new List<LichLamViecDTO>();
            }
            catch (Exception) when (!nemLoi)
            {
                return "Hiện chưa thể tra cứu lịch làm việc công khai. " +
                    "Bạn vui lòng thử lại sau hoặc xem trang Đội ngũ bác sĩ.";
            }

            if (danhSach.Count == 0)
            {
                return "Bác sĩ " + LamSach(bacSi.HoTen) +
                    " không có ca làm việc công khai vào ngày " +
                    ngay.ToString("dd/MM/yyyy") +
                    ". Đây là lịch ca làm việc công khai, không phải tình trạng chỗ trống; " +
                    "trợ lý không xác nhận việc đặt chỗ.";
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("Bác sĩ ").Append(LamSach(bacSi.HoTen))
                .Append(" có ca làm việc công khai ngày ")
                .Append(ngay.ToString("dd/MM/yyyy")).Append(": ");

            sb.Append(string.Join(", ", danhSach
                .OrderBy(ca => ca.GioBatDau)
                .Select(ca => ca.GioBatDau.ToString(@"hh\:mm") +
                    " - " + ca.GioKetThuc.ToString(@"hh\:mm"))));

            sb.Append(". Đây là ca làm việc công khai, không phải tình trạng chỗ trống; " +
                "trợ lý không xác nhận việc đặt chỗ.");
            return sb.ToString();
        }

        public string TaoFactsLichSapToi(BacSiDTO bacSi, int soNgay)
        {
            return TaoFactsLichSapToi(bacSi, soNgay, nemLoi: false);
        }

        private string TaoFactsLichSapToi(BacSiDTO bacSi, int soNgay, bool nemLoi)
        {
            if (bacSi == null)
                return "";

            int soNgayXem = Math.Max(1, Math.Min(soNgay <= 0 ? 14 : soNgay, 30));
            DateTime tuNgay = DateTime.Today;
            DateTime denNgay = tuNgay.AddDays(soNgayXem);
            List<LichLamViecDTO> danhSach;

            try
            {
                danhSach = new LichLamViecBLL()
                    .LayTheoBacSi(bacSi.MaBacSi) ?? new List<LichLamViecDTO>();
            }
            catch (Exception) when (!nemLoi)
            {
                return "Hiện chưa thể tra cứu lịch làm việc công khai. " +
                    "Bạn vui lòng thử lại sau hoặc xem trang Đội ngũ bác sĩ.";
            }

            List<LichLamViecDTO> sapToi = danhSach
                .Where(ca => ca.NgayLam.Date >= tuNgay &&
                    ca.NgayLam.Date <= denNgay)
                .OrderBy(ca => ca.NgayLam)
                .ThenBy(ca => ca.GioBatDau)
                .ToList();

            if (sapToi.Count == 0)
            {
                return "Bác sĩ " + LamSach(bacSi.HoTen) +
                    " chưa có ca làm việc công khai trong " + soNgayXem +
                    " ngày tới. Đây là lịch ca làm việc công khai, " +
                    "không phải tình trạng chỗ trống; trợ lý không xác nhận việc đặt chỗ.";
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("Ca làm việc công khai sắp tới của bác sĩ ")
                .Append(LamSach(bacSi.HoTen)).Append(":\n");

            foreach (var nhom in sapToi.GroupBy(ca => ca.NgayLam.Date))
            {
                sb.Append("- ").Append(nhom.Key.ToString("dd/MM/yyyy"))
                    .Append(": ")
                    .Append(string.Join(", ", nhom.Select(ca =>
                        ca.GioBatDau.ToString(@"hh\:mm") + " - " +
                        ca.GioKetThuc.ToString(@"hh\:mm"))))
                    .AppendLine();
            }

            sb.Append("Đây là ca làm việc công khai, không phải tình trạng chỗ trống; " +
                "trợ lý không xác nhận việc đặt chỗ.");
            return sb.ToString();
        }

        public string TaoFactsTinTuc(string tuKhoa, int soLuong)
        {
            return TaoFactsTinTuc(tuKhoa, soLuong, nemLoi: false);
        }

        internal string TaoFactsTinTuc(string tuKhoa, int soLuong, bool nemLoi)
        {
            List<TinTucDTO> danhSach;

            try
            {
                danhSach = new TinTucBLL()
                    .LayDanhSachDaXuatBan() ?? new List<TinTucDTO>();
            }
            catch (Exception) when (!nemLoi)
            {
                return "Hiện chưa thể tải tin tức đã xuất bản. " +
                    "Bạn vui lòng thử lại sau hoặc mở trang Tin tức.";
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string khoa = tuKhoa.Trim();
                danhSach = danhSach
                    .Where(t =>
                        (t.TieuDe ?? "").IndexOf(khoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (t.TomTat ?? "").IndexOf(khoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (t.DanhMuc ?? "").IndexOf(khoa, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            if (danhSach.Count == 0)
                return "Hiện chưa có bài viết đã xuất bản phù hợp trên trang Tin tức.";

            int gioiHan = soLuong <= 0 ? 3 : Math.Min(soLuong, 5);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Tin tức đã xuất bản trên website LEOCare:");
            foreach (TinTucDTO tin in danhSach.Take(gioiHan))
            {
                sb.Append("- ").Append(LamSach(tin.TieuDe))
                    .Append(" (").Append(tin.NgayDang.ToString("dd/MM/yyyy")).Append(")");
                if (!string.IsNullOrWhiteSpace(tin.DanhMuc))
                    sb.Append(" - ").Append(LamSach(tin.DanhMuc));
                if (!string.IsNullOrWhiteSpace(tin.TomTat))
                    sb.Append(": ").Append(RutGon(tin.TomTat, 250));
                sb.AppendLine();
            }

            sb.Append("Bạn có thể mở trang Tin tức để đọc đầy đủ.");
            return sb.ToString();
        }

        public string TaoFactsChuyenKhoa()
        {
            List<ChuyenKhoaDTO> danhSach;

            try
            {
                danhSach = bacSiBLL
                    .LayDanhSachChuyenKhoa() ?? new List<ChuyenKhoaDTO>();
            }
            catch (Exception)
            {
                return "";
            }

            if (danhSach.Count == 0)
                return "";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("DANH SÁCH CHUYÊN KHOA CÔNG KHAI:");
            foreach (ChuyenKhoaDTO ck in danhSach.Take(20))
            {
                sb.Append("- ").Append(LamSach(ck.TenChuyenKhoa));
                if (!string.IsNullOrWhiteSpace(ck.MoTa))
                    sb.Append(": ").Append(RutGon(ck.MoTa, 180));
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public string TimTenChuyenKhoaPhuHop(string tenChuyenKhoa)
        {
            if (string.IsNullOrWhiteSpace(tenChuyenKhoa))
                return null;

            List<ChuyenKhoaDTO> danhSach;

            try
            {
                danhSach = bacSiBLL
                    .LayDanhSachChuyenKhoa() ?? new List<ChuyenKhoaDTO>();
            }
            catch (Exception)
            {
                return null;
            }

            List<string> token = TachTokenTen(ChuanHoaTen(tenChuyenKhoa));

            if (token.Count == 0)
                return null;

            List<ChuyenKhoaDTO> khop = danhSach
                .Where(ck => KhopTokenTen(ck.TenChuyenKhoa, token))
                .ToList();

            return khop.Count == 1 ? LamSach(khop[0].TenChuyenKhoa) : null;
        }

        public async Task<string> TaoNguCanhNganAsync(
            string lichSu, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(lichSu))
                return "";

            var danhBa = await bacSiBLL.DocDanhBaCongKhaiAsync(token)
                .ConfigureAwait(false);
            List<BacSiDTO> danhSachBacSi =
                danhBa.Item2 ?? new List<BacSiDTO>();
            List<ChuyenKhoaDTO> danhSachChuyenKhoa =
                danhBa.Item1 ?? new List<ChuyenKhoaDTO>();

            List<BacSiDTO> trongNguCanh =
                TimBacSiTrongNguCanh(lichSu, danhSachBacSi);

            if (trongNguCanh.Count == 1)
            {
                BacSiDTO bs = trongNguCanh[0];
                ChuyenKhoaDTO ck = danhSachChuyenKhoa.FirstOrDefault(
                    x => x.MaChuyenKhoa == bs.MaChuyenKhoa);

                return "Bác sĩ vừa nhắc: " + LamSach(bs.HoTen) +
                    (ck == null ? "." : " - " + LamSach(ck.TenChuyenKhoa) + ".");
            }

            if (trongNguCanh.Count > 1)
                return "Lịch sử vừa nhắc nhiều bác sĩ; nếu dùng đại từ cần hỏi lại.";

            return "";
        }

        public async Task<KetQuaTraCuuBacSi> TraCuuBacSiTheoTenAsync(
            string tenBacSi, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(tenBacSi))
                return null;

            var danhBa = await bacSiBLL.DocDanhBaCongKhaiAsync(token)
                .ConfigureAwait(false);
            List<BacSiDTO> danhSachBacSi =
                danhBa.Item2 ?? new List<BacSiDTO>();
            List<ChuyenKhoaDTO> danhSachChuyenKhoa =
                danhBa.Item1 ?? new List<ChuyenKhoaDTO>();

            List<string> tokenTenBacSi = TachTokenTen(ChuanHoaTen(tenBacSi))
                .Where(t => !TuKhongPhaiTen.Contains(t))
                .ToList();

            List<BacSiDTO> ungVien = TimBacSiTheoTen(danhSachBacSi, tokenTenBacSi);

            if (ungVien.Count == 0)
            {
                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal =
                        "Mình chưa tìm thấy bác sĩ phù hợp với tên bạn hỏi " +
                        "trong danh bạ công khai. Bạn kiểm tra lại họ tên " +
                        "hoặc xem trang Đội ngũ bác sĩ để tra cứu."
                };
            }

            return TaoKetQuaBacSi(ungVien, danhSachChuyenKhoa);
        }

        public async Task<KetQuaTraCuuBacSi> TraCuuBacSiTuNguCanhAsync(
            string lichSu, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(lichSu))
            {
                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal =
                        "Mình chưa xác định được bác sĩ bạn đang nhắc đến. " +
                        "Bạn vui lòng gửi lại họ tên bác sĩ hoặc chọn bác sĩ trong danh bạ."
                };
            }

            var danhBa = await bacSiBLL.DocDanhBaCongKhaiAsync(token)
                .ConfigureAwait(false);
            List<BacSiDTO> danhSachBacSi =
                danhBa.Item2 ?? new List<BacSiDTO>();
            List<ChuyenKhoaDTO> danhSachChuyenKhoa =
                danhBa.Item1 ?? new List<ChuyenKhoaDTO>();

            List<BacSiDTO> trongNguCanh =
                TimBacSiTrongNguCanh(lichSu, danhSachBacSi);

            if (trongNguCanh.Count == 0)
            {
                return new KetQuaTraCuuBacSi
                {
                    CauTraLoiLocal =
                        "Mình chưa xác định được bác sĩ bạn đang nhắc đến. " +
                        "Bạn vui lòng gửi lại họ tên bác sĩ hoặc chọn bác sĩ trong danh bạ."
                };
            }

            return TaoKetQuaBacSi(trongNguCanh, danhSachChuyenKhoa);
        }

        private static string TomTatBacSi(BacSiDTO bs, List<ChuyenKhoaDTO> chuyenKhoa)
        {
            return bs.HoTen + " (#" + bs.MaBacSi + ") — " +
                (chuyenKhoa.Find(ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa)?.TenChuyenKhoa ?? "Chưa rõ chuyên khoa") +
                (string.IsNullOrWhiteSpace(bs.HocVi) ? "" : " · " + bs.HocVi) +
                (bs.SoNamKinhNghiem.HasValue ? " · " + bs.SoNamKinhNghiem + " năm kinh nghiệm" : "");
        }

        private static bool CoTen(string noiDung, string ten)
        {
            string tenChuan = ChuanHoaTen(ten);
            return tenChuan.Length > 2 && noiDung.Contains(tenChuan);
        }

        internal static string ChuanHoaTen(string noiDung)
        {
            string phanRa = (noiDung ?? "").ToLowerInvariant().Replace('đ', 'd').Normalize(NormalizationForm.FormD);
            string boDau = string.Concat(phanRa.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
            return " " + Regex.Replace(boDau, @"[^\p{L}\p{Nd}]+", " ").Trim() + " ";
        }

        // Trả lời các câu giao tiếp cơ bản bằng dữ liệu nội bộ, không truy vấn DB/Gemini.
        public string TraLoiCauHoiChung(string cauHoi, bool daCoHoiThoai = false)
        {
            string hoi = ChuanHoaTen(cauHoi);

            if (string.IsNullOrWhiteSpace(hoi))
                return null;

            if (CoCum(hoi,
                " ban la ai ", " ban ten gi ", " ten ban la gi ",
                " gioi thieu ve ban ", " gioi thieu ban than ",
                " leocare ai la gi ", " ban la tro ly gi "))
            {
                return "Mình là LEOCare AI, trợ lý ảo của phòng khám LEOCare. " +
                    "Mình hỗ trợ thông tin công khai về phòng khám, bác sĩ, chuyên khoa, " +
                    "dịch vụ, lịch làm việc, tin tức, cách đặt lịch, đăng ký, đăng nhập, " +
                    "xác minh email, khôi phục tên đăng nhập/mật khẩu và liên hệ. " +
                    "Mình không thay thế bác sĩ, không chẩn đoán bệnh " +
                    "và không xem được hồ sơ hay lịch hẹn cá nhân.";
            }

            if (CoCum(hoi,
                " ban co the lam gi ", " ban co the lam duoc gi ",
                " ban lam duoc gi ", " ban giup duoc gi ",
                " ban co the giup gi ", " ban ho tro gi ", " ban co the ho tro gi ",
                " chuc nang cua ban ", " ban biet gi ve leocare ",
                " ban biet gi ve phong kham ", " co the hoi gi ",
                " hoi duoc gi ", " huong dan su dung "))
            {
                return "Mình hỗ trợ thông tin về phòng khám, bác sĩ, chuyên khoa, dịch vụ, " +
                    "lịch làm việc, tin tức và cách đặt lịch khám. " +
                    "Mình cũng hướng dẫn đăng ký, đăng nhập, xác minh email, " +
                    "quên tên đăng nhập/mật khẩu và liên hệ phòng khám. " +
                    "Mình không chẩn đoán, kê đơn, không xem hồ sơ/lịch hẹn cá nhân " +
                    "và không tra cứu trạng thái tài khoản.";
            }

            if (CoCum(hoi, " cam on ", " thank ", " thanks "))
            {
                return "Rất vui được hỗ trợ bạn. Nếu cần thêm thông tin về phòng khám, " +
                    "bác sĩ, chuyên khoa hoặc đặt lịch, bạn cứ hỏi mình nhé.";
            }

            if (CoCum(hoi, " tam biet ", " bye ", " chao nhe "))
            {
                return "Chào bạn, hẹn gặp lại. Khi cần hỗ trợ thêm, " +
                    "bạn có thể mở lại LEOCare AI bất cứ lúc nào.";
            }

            // Chào hỏi chỉ khớp khi câu gần như chỉ gồm lời chào,
            // tránh nuốt mất câu hỏi nghiệp vụ hoặc mô tả triệu chứng.
            string[] cauChao =
            {
                " xin chao ",
                " chao ",
                " chao ban ",
                " hello ",
                " hi ",
                " alo ",
                " ban khoe khong ",
                " chao ban khoe khong "
            };

            if (Array.IndexOf(cauChao, hoi) >= 0)
            {
                if (daCoHoiThoai)
                {
                    return "Mình đây, bạn muốn hỏi tiếp phần nào?";
                }

                return "Xin chào! Mình là LEOCare AI. Bạn có thể hỏi mình về phòng khám, " +
                    "bác sĩ, chuyên khoa, dịch vụ, lịch làm việc, tin tức, " +
                    "cách đặt lịch, đăng ký, đăng nhập, xác minh email, khôi phục tài khoản " +
                    "hoặc thông tin liên hệ. " +
                    "Vui lòng không nhập thông tin cá nhân hoặc hồ sơ bệnh án.";
            }

            return null;
        }

        private static bool CoCum(string noiDung, params string[] cumTu)
        {
            foreach (string cum in cumTu)
            {
                if (noiDung.Contains(cum))
                    return true;
            }

            return false;
        }

        public string LayKienThucBacSiChuyenKhoa()
        {
            return LayKienThucBacSiChuyenKhoa(
                "Danh sách bác sĩ và chuyên khoa");
        }


        public string LayKienThucBacSiChuyenKhoa(
            string cauHoi,
            string lichSuHoiThoai = "")
        {
            cauHoi = (cauHoi ?? "").Trim();
            lichSuHoiThoai = lichSuHoiThoai ?? "";

            string cauHoiThuong = cauHoi.ToLowerInvariant();
            string lichSuThuong = lichSuHoiThoai.ToLowerInvariant();

            bool hoiBacSi =
                cauHoiThuong.Contains("bác sĩ") ||
                cauHoiThuong.Contains("bác sỹ") ||
                cauHoiThuong.Contains("bs ") ||
                cauHoiThuong.Contains("tiến sĩ") ||
                cauHoiThuong.Contains("thạc sĩ");

            bool hoiChuyenKhoa =
                cauHoiThuong.Contains("chuyên khoa") ||
                cauHoiThuong.Contains("khoa ") ||
                cauHoiThuong.Contains("khám gì") ||
                cauHoiThuong.Contains("khám những gì");

            bool hoiTiepNoi =
                cauHoiThuong.Contains("bác sĩ ấy") ||
                cauHoiThuong.Contains("bác sĩ đó") ||
                cauHoiThuong.Contains("bác sĩ này") ||
                cauHoiThuong.Contains("người đó") ||
                cauHoiThuong.Contains("người ấy") ||
                cauHoiThuong.Contains("vị bác sĩ") ||
                cauHoiThuong.Contains("bác sĩ vừa nhắc");

            if (!hoiBacSi && !hoiChuyenKhoa && !hoiTiepNoi)
                return "";

            List<ChuyenKhoaDTO> dsChuyenKhoa =
                bacSiBLL.LayDanhSachChuyenKhoa()
                ?? new List<ChuyenKhoaDTO>();

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("DỮ LIỆU CÔNG KHAI TỪ SQL SERVER:");

            // Lấy danh sách bác sĩ khi câu hỏi liên quan.
            List<BacSiDTO> dsBacSi = new List<BacSiDTO>();

            if (hoiBacSi || hoiTiepNoi)
            {
                dsBacSi = bacSiBLL.LayDanhSach()
                    ?? new List<BacSiDTO>();
            }

            // Ưu tiên bác sĩ được gọi tên trong câu hỏi mới.
            BacSiDTO bacSiDuocChon = null;

            int viTriGanNhat = -1;

            foreach (BacSiDTO bs in dsBacSi)
            {
                string ten =
                    LamSach(bs.HoTen).ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(ten))
                    continue;

                if (cauHoiThuong.Contains(ten))
                {
                    bacSiDuocChon = bs;
                    break;
                }
            }

            // Nếu câu hỏi nhắc "bác sĩ ấy",
            // tìm bác sĩ xuất hiện gần nhất trong lịch sử.
            if (bacSiDuocChon == null && hoiTiepNoi)
            {
                foreach (BacSiDTO bs in dsBacSi)
                {
                    string ten =
                        LamSach(bs.HoTen).ToLowerInvariant();

                    if (string.IsNullOrWhiteSpace(ten))
                        continue;

                    int viTri =
                        lichSuThuong.LastIndexOf(
                            ten, StringComparison.Ordinal);

                    if (viTri > viTriGanNhat)
                    {
                        viTriGanNhat = viTri;
                        bacSiDuocChon = bs;
                    }
                }
            }

            // Nếu đã xác định bác sĩ cụ thể,
            // chỉ lấy thông tin của bác sĩ đó.
            if (bacSiDuocChon != null)
            {
                ChuyenKhoaDTO ck =
                    dsChuyenKhoa.FirstOrDefault(
                        x => x.MaChuyenKhoa ==
                             bacSiDuocChon.MaChuyenKhoa);

                string tenKhoa = ck == null
                    ? "Chưa rõ chuyên khoa"
                    : LamSach(ck.TenChuyenKhoa);

                sb.AppendLine("BÁC SĨ ĐANG ĐƯỢC NHẮC ĐẾN:");

                sb.AppendLine(
                    "Mã bác sĩ: " + bacSiDuocChon.MaBacSi);

                sb.AppendLine(
                    "Họ tên: " + LamSach(bacSiDuocChon.HoTen));

                sb.AppendLine(
                    "Chuyên khoa: " + tenKhoa);

                if (!string.IsNullOrWhiteSpace(
                    bacSiDuocChon.HocVi))
                {
                    sb.AppendLine(
                        "Học vị: " +
                        LamSach(bacSiDuocChon.HocVi));
                }

                if (bacSiDuocChon.SoNamKinhNghiem.HasValue)
                {
                    sb.AppendLine(
                        "Kinh nghiệm: " +
                        bacSiDuocChon.SoNamKinhNghiem.Value +
                        " năm");
                }

                if (!string.IsNullOrWhiteSpace(
                    bacSiDuocChon.GioiThieu))
                {
                    ThemDong(
                        sb,
                        "Giới thiệu: " +
                        RutGon(bacSiDuocChon.GioiThieu, 500));
                }

                if (!string.IsNullOrWhiteSpace(
                    bacSiDuocChon.QuaTrinhCongTac))
                {
                    ThemDong(
                        sb,
                        "Quá trình công tác: " +
                        RutGon(bacSiDuocChon.QuaTrinhCongTac, 500));
                }

                return sb.ToString();
            }

            // Nếu hỏi danh sách chuyên khoa,
            // cung cấp các chuyên khoa hiện có.
            if (hoiChuyenKhoa || hoiBacSi)
            {
                sb.AppendLine("DANH SÁCH CHUYÊN KHOA:");

                foreach (ChuyenKhoaDTO ck in dsChuyenKhoa)
                {
                    ThemDong(
                        sb,
                        "- " + LamSach(ck.TenChuyenKhoa));
                }
            }

            // Nếu hỏi chung về bác sĩ,
            // trả về danh sách rút gọn.
            if (hoiBacSi)
            {
                sb.AppendLine("DANH SÁCH BÁC SĨ:");

                foreach (BacSiDTO bs in dsBacSi)
                {
                    ChuyenKhoaDTO ck =
                        dsChuyenKhoa.FirstOrDefault(
                            x => x.MaChuyenKhoa ==
                                 bs.MaChuyenKhoa);

                    string tenKhoa = ck == null
                        ? "Chưa rõ chuyên khoa"
                        : LamSach(ck.TenChuyenKhoa);

                    string dong =
                        "- Mã bác sĩ: " + bs.MaBacSi +
                        "; Họ tên: " + LamSach(bs.HoTen) +
                        "; Chuyên khoa: " + tenKhoa;

                    if (!string.IsNullOrWhiteSpace(bs.HocVi))
                    {
                        dong +=
                            "; Học vị: " + LamSach(bs.HocVi);
                    }

                    if (bs.SoNamKinhNghiem.HasValue)
                    {
                        dong +=
                            "; Kinh nghiệm: " +
                            bs.SoNamKinhNghiem.Value +
                            " năm";
                    }

                    ThemDong(sb, dong);
                }
            }

            if (hoiTiepNoi && bacSiDuocChon == null)
            {
                sb.AppendLine(
                    "Không xác định được bác sĩ từ lịch sử. " +
                    "Hãy hỏi người dùng tên bác sĩ.");
            }

            return sb.ToString();
        }


        private void ThemDong(
            StringBuilder sb,
            string dong)
        {
            if (sb.Length + dong.Length + 2 >
                GioiHanKienThuc)
            {
                if (!sb.ToString().Contains(
                    "[Dữ liệu đã được giới hạn]"))
                {
                    sb.AppendLine(
                        "[Dữ liệu đã được giới hạn]");
                }

                return;
            }

            sb.AppendLine(dong);
        }

        private static string RutGon(
            string giaTri,
            int gioiHan)
        {
            string ketQua = LamSach(giaTri);

            if (ketQua.Length <= gioiHan)
                return ketQua;

            return ketQua.Substring(0, gioiHan) + "...";
        }

        private static string LamSach(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
                return "";

            return giaTri.Trim()
                .Replace("\r", " ")
                .Replace("\n", " ");
        }


        public string LayKienThucLienHe(string cauHoi)
        {
            cauHoi = (cauHoi ?? "").Trim().ToLowerInvariant();

            bool hoiLienHe =
                cauHoi.Contains("địa chỉ") ||
                cauHoi.Contains("ở đâu") ||
                cauHoi.Contains("vị trí") ||
                cauHoi.Contains("đường đi") ||
                cauHoi.Contains("liên hệ") ||
                cauHoi.Contains("số điện thoại") ||
                cauHoi.Contains("hotline") ||
                cauHoi.Contains("email") ||
                cauHoi.Contains("gmail") ||
                cauHoi.Contains("giờ làm việc") ||
                cauHoi.Contains("lịch làm việc") ||
                cauHoi.Contains("thời gian làm việc") ||
                cauHoi.Contains("mấy giờ") ||
                cauHoi.Contains("mở cửa") ||
                cauHoi.Contains("đóng cửa") ||
                cauHoi.Contains("chủ nhật") ||
                cauHoi.Contains("thứ 7") ||
                cauHoi.Contains("thứ bảy") ||
                cauHoi.Contains("t2") ||
                cauHoi.Contains("t3") ||
                cauHoi.Contains("t4") ||
                cauHoi.Contains("t5") ||
                cauHoi.Contains("t6") ||
                cauHoi.Contains("t7") ||
                cauHoi == "cn" ||
                cauHoi.Contains(" cn ") ||
                cauHoi.EndsWith(" cn") ||
                cauHoi.Contains(" cn?") ||
                cauHoi.Contains("cuối tuần") ||
                cauHoi.Contains("ngày nghỉ") ||
                cauHoi.Contains("hôm nào nghỉ") ||
                cauHoi.Contains("gửi lời nhắn") ||
                cauHoi.Contains("gửi tin nhắn") ||
                cauHoi.Contains("gửi phản hồi") ||
                cauHoi.Contains("góp ý") ||
                cauHoi.Contains("biểu mẫu") ||
                cauHoi.Contains("form liên hệ");

            if (!hoiLienHe)
                return "";

                 return ThongTinLienHePhongKham.GhiChu + @"
                    THÔNG TIN LIÊN HỆ CHÍNH XÁC TRÊN WEBSITE LEOCARE:

                    Tên phòng khám: LEOCare.

                     Địa chỉ: " + ThongTinLienHePhongKham.DiaChi + @".

                     Số điện thoại: " + ThongTinLienHePhongKham.DienThoai + @".

                     Email: " + ThongTinLienHePhongKham.Email + @".

                    LỊCH LÀM VIỆC:
                     - " + ThongTinLienHePhongKham.GioLam + @".
                    - Theo thông tin trên website, phòng khám làm việc
                      tất cả các ngày trong tuần, kể cả Chủ nhật.
                    - Đây là lịch hiển thị trên website, không phải
                      xác nhận tình trạng mở cửa theo thời gian thực.

                    HƯỚNG DẪN GỬI LỜI NHẮN:
                    - Truy cập trang Liên hệ tại /Client/LienHe.aspx.
                    - Tìm mục Gửi lời nhắn cho chúng tôi.
                    - Nhập họ và tên.
                    - Nhập địa chỉ email.
                    - Có thể nhập số điện thoại.
                    - Nhập chủ đề liên hệ.
                    - Nhập nội dung cần gửi.
                    - Nhấn nút Gửi lời nhắn.
                    - Website có biểu mẫu tiếp nhận thông tin liên hệ.

                    BẢN ĐỒ:
                    - Trang liên hệ có Google Maps hiển thị khu vực
                      Bắc Yên, Sơn La.
                    - Không tự tạo địa chỉ số nhà hoặc tên đường.

                    QUY TẮC:
                    - CN nghĩa là Chủ nhật.
                    - T2 nghĩa là Thứ 2, T7 nghĩa là Thứ 7.
                    - Khi hỏi có làm việc vào CN không, trả lời CÓ,
                      theo lịch làm việc đang hiển thị trên website.
                    - Khi hỏi cách gửi lời nhắn, ưu tiên hướng dẫn
                      sử dụng biểu mẫu Liên hệ trên website.
                    - Không tự tạo thông tin ngoài dữ liệu được cung cấp.
                    ";
        }

        public string LayKienThucDatLich(string cauHoi)
        {
            cauHoi = (cauHoi ?? "").Trim().ToLowerInvariant();

            bool hoiDatLich =
                cauHoi.Contains("đặt lịch") ||
                cauHoi.Contains("đặt khám") ||
                cauHoi.Contains("đặt hẹn") ||
                cauHoi.Contains("lịch hẹn") ||
                cauHoi.Contains("hẹn khám") ||
                cauHoi.Contains("đăng ký khám") ||
                cauHoi.Contains("đặt chỗ khám") ||
                cauHoi.Contains("chọn giờ khám") ||
                cauHoi.Contains("giờ khám còn trống") ||
                cauHoi.Contains("chọn ngày khám") ||
                cauHoi.Contains("khám với bác sĩ") ||
                cauHoi.Contains("khám bác sĩ nào") ||
                cauHoi.Contains("xác nhận lịch") ||
                cauHoi.Contains("chờ xác nhận") ||
                cauHoi.Contains("cần đăng nhập") ||
                cauHoi.Contains("phải đăng nhập");

            if (!hoiDatLich)
                return "";

            return @"
                THÔNG TIN CHỨC NĂNG ĐẶT LỊCH KHÁM LEOCARE:

                TRANG ĐẶT LỊCH:
                - Đường dẫn: /Client/DatLichKham.aspx.
                - Chỉ tài khoản đã đăng nhập với vai trò bệnh nhân
                  mới được truy cập trang đặt lịch.
                - Nếu chưa đăng nhập, hệ thống chuyển đến /Login.aspx.

                QUY TRÌNH ĐẶT LỊCH:
                1. Đăng nhập tài khoản bệnh nhân.
                2. Truy cập trang Đặt lịch khám.
                3. Chọn chuyên khoa muốn khám.
                4. Chọn bác sĩ thuộc chuyên khoa.
                5. Chọn ngày khám.
                6. Chọn một giờ khám còn trống.
                7. Nhập lý do khám hoặc triệu chứng nếu cần.
                8. Nhấn nút Xác nhận đặt lịch.
                9. Nếu hệ thống báo thành công,
                   bệnh nhân chờ phòng khám xác nhận lịch hẹn.

                CÁCH CHỌN BÁC SĨ:
                - Khi chọn chuyên khoa, website tải danh sách
                  bác sĩ thuộc chuyên khoa đó.
                - Có thể truy cập trang đặt lịch với tham số
                  MaBacSi để tự động chọn bác sĩ.
                - Ví dụ cấu trúc URL:
                  /Client/DatLichKham.aspx?MaBacSi=MA_BAC_SI
                - Chỉ sử dụng mã bác sĩ có thật trong SQL Server.

                NGÀY VÀ GIỜ KHÁM:
                - Người dùng chọn ngày khám trên biểu mẫu.
                - Sau khi chọn bác sĩ và ngày khám,
                  website lấy danh sách giờ còn trống
                  từ lịch làm việc của bác sĩ.
                - Nếu không có giờ còn trống,
                  website hiển thị thông báo tương ứng.
                - Không tự suy đoán giờ khám còn trống.
                - Không khẳng định bác sĩ còn lịch khi
                  chưa có dữ liệu kiểm tra thực tế.

                XÁC NHẬN ĐẶT LỊCH:
                - Nút gửi có tên Xác nhận đặt lịch.
                - Nếu đặt lịch thành công, website thông báo:
                  Đặt lịch khám thành công! Vui lòng chờ xác nhận.
                - Đặt lịch thành công không đồng nghĩa
                  lịch hẹn đã được phòng khám xác nhận.
                - Nếu giờ khám đã được đặt hoặc thông tin
                  không hợp lệ, hệ thống có thể từ chối yêu cầu.

                GIỚI HẠN CỦA CHATBOT:
                - LEOCare AI hiện chỉ hướng dẫn đặt lịch.
                - Không tự nhận đã đặt lịch cho bệnh nhân.
                - Không tự nhận đã xác nhận lịch hẹn.
                - Không tự tạo ngày, giờ khám hoặc giá khám.
                - Không yêu cầu người dùng gửi mật khẩu.
                - Hướng dẫn người dùng thao tác trên website.


                CÁCH HƯỚNG DẪN THÂN THIỆN:
                - Hãy hướng dẫn người dùng thao tác trực tiếp trên website.
                - Gọi các chức năng bằng tên hiển thị trên giao diện.
                - Ví dụ: ""Bạn hãy nhấn vào nút Đặt lịch khám"".
                - Nếu chưa đăng nhập, giải thích rằng website
                  sẽ chuyển đến trang đăng nhập.
                - Nếu chưa có tài khoản, hướng dẫn người dùng
                  đăng ký tài khoản bệnh nhân.
                - Không đọc tên file .aspx hoặc đường dẫn nội bộ
                  trong câu trả lời cho bệnh nhân.
                - Không khẳng định vị trí chính xác của nút
                  nếu chưa được cung cấp thông tin giao diện.

                ";
        }



    }
}
