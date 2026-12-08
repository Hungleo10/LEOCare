using QLPhongKham.BLL;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Web;
using System.Web.Configuration;
using System.Web.SessionState;

namespace QLPhongKham.Security
{
    public enum KetQuaXacThucPhien
    {
        PhienKhongHopLe,
        TaiKhoanKhongTonTai,
        TaiKhoanBiKhoa,
        VaiTroKhongKhop,
        LoiTruyVan,
        HopLe
    }

    public static class PhienDangNhap
    {
        public const string Admin = "Admin";
        public const string BacSi = "BacSi";
        public const string BenhNhan = "BenhNhan";

        private const string KhoaMaTaiKhoan = "MaTaiKhoan";
        private const string KhoaTenDangNhap = "TenDangNhap";
        private const string KhoaVaiTro = "VaiTro";
        private const string KhoaPhienBanPhien = "PhienBanPhien";
        private const string KhoaViewState = "LEOCare.ViewStateUserKey";
        private const string TenCookieChuyenTiep = "LEOCare.LoginHandoff";
        private const int SoMaChoToiDa = 256;
        private const int SoGiayHieuLuc = 60;
        private static readonly object KhoaCache = new object();
        private static readonly object KhoaChuyenTiep = new object();
        private static readonly Dictionary<string, LuotChuyenTiep> CacLuotCho =
            new Dictionary<string, LuotChuyenTiep>(StringComparer.Ordinal);

        internal static bool BatDauChuyenPhien(HttpContext context, TaiKhoanPhien taiKhoan, out string maLan)
        {
            maLan = null;
            if (!LayCauHinhPhienHoTro(context, out var cauHinh) || taiKhoan == null ||
                taiKhoan.MaTaiKhoan <= 0 || !VaiTroHopLe(taiKhoan.VaiTro))
                return false;

            var session = context.Session;
            string idCu = session.SessionID;
            bool coCookiePhien = DocCookieGuiKem(context.Request, cauHinh.CookieName, out string idGuiKem);
            // Cookie sai hoặc trùng tên không được dùng để bắt đầu một lượt chuyển phiên.
            if (string.IsNullOrEmpty(idCu) || (coCookiePhien && !string.Equals(idGuiKem, idCu, StringComparison.Ordinal)))
            {
                HetHanCookiePhien(context, cauHinh.CookieName);
                return false;
            }

            string maBiMat = SinhGiaTriBiMat();
            // Mã lượt trên URL chỉ để đối chiếu redirect giữa các tab; cookie giữ bí mật cấp phiên.
            var luot = new LuotChuyenTiep(Guid.NewGuid().ToString("N"), idCu,
                taiKhoan.MaTaiKhoan, taiKhoan.VaiTro, taiKhoan.PhienBanPhien);

            lock (KhoaChuyenTiep)
            {
                DonLuotCho(idCu);
                if (CacLuotCho.Count >= SoMaChoToiDa)
                    return false;

                CacLuotCho.Add(maBiMat, luot);
            }

            try
            {
                Xoa(context);
                session.Abandon();
                HetHanCookiePhien(context, cauHinh.CookieName);

                var cookie = TaoCookieChuyenTiep(context.Request, maBiMat);
                cookie.Expires = DateTime.UtcNow.AddSeconds(SoGiayHieuLuc);
                context.Response.SetCookie(cookie);
                maLan = luot.MaLan;
                return true;
            }
            catch
            {
                lock (KhoaChuyenTiep)
                    CacLuotCho.Remove(maBiMat);
                throw;
            }
        }

        internal static bool HoanTatChuyenPhien(HttpContext context, string maLan, out TaiKhoanPhien taiKhoan)
        {
            taiKhoan = null;
            DocCookieGuiKem(context.Request, TenCookieChuyenTiep, out string maBiMat);
            XoaCookieChuyenTiep(context);

            var luot = TieuThuLuotCho(maBiMat, maLan);
            if (luot == null || !LayCauHinhPhienHoTro(context, out var cauHinh) ||
                DocCookieGuiKem(context.Request, cauHinh.CookieName, out _))
                return false;

            var session = context.Session;
            if (!session.IsNewSession)
                return false;

            string idMoi = session.SessionID;
            if (string.IsNullOrEmpty(idMoi) || string.Equals(idMoi, luot.IdPhienCu, StringComparison.Ordinal) ||
                !CoCookiePhienMoi(context.Response, cauHinh.CookieName, idMoi))
                return false;

            var ketQua = new TaiKhoanBLL().TraCuuTaiKhoanPhien(luot.MaTaiKhoan, out var taiKhoanHienTai);
            if (ketQua != KetQuaTraCuuTaiKhoan.DangHoatDong || taiKhoanHienTai == null ||
                taiKhoanHienTai.MaTaiKhoan != luot.MaTaiKhoan ||
                taiKhoanHienTai.PhienBanPhien != luot.PhienBanPhien ||
                !string.Equals(taiKhoanHienTai.VaiTro, luot.VaiTro, StringComparison.Ordinal))
                return false;

            string khoaViewState = SinhGiaTriBiMat();
            Xoa(context);
            try
            {
                session[KhoaMaTaiKhoan] = taiKhoanHienTai.MaTaiKhoan;
                session[KhoaTenDangNhap] = taiKhoanHienTai.TenDangNhap;
                session[KhoaVaiTro] = taiKhoanHienTai.VaiTro;
                session[KhoaPhienBanPhien] = luot.PhienBanPhien;
                session[KhoaViewState] = khoaViewState;
            }
            catch
            {
                Xoa(context);
                session.Abandon();
                throw;
            }

            taiKhoan = taiKhoanHienTai;
            return true;
        }

        private static bool LayCauHinhPhienHoTro(HttpContext context, out SessionStateSection cauHinh)
        {
            cauHinh = WebConfigurationManager.GetSection(
                "system.web/sessionState", context.Request.ApplicationPath) as SessionStateSection;
            var session = context.Session;
            return cauHinh != null && cauHinh.Mode == SessionStateMode.InProc &&
                cauHinh.Cookieless == HttpCookieMode.UseCookies &&
                string.IsNullOrEmpty(cauHinh.SessionIDManagerType) &&
                !string.IsNullOrWhiteSpace(cauHinh.CookieName) &&
                !string.Equals(cauHinh.CookieName, TenCookieChuyenTiep, StringComparison.OrdinalIgnoreCase) &&
                session != null && !session.IsReadOnly && session.Mode == SessionStateMode.InProc &&
                session.CookieMode == HttpCookieMode.UseCookies && !session.IsCookieless;
        }

        private static bool DocCookieGuiKem(HttpRequest request, string tenCookie, out string giaTri)
        {
            giaTri = null;
            // Request.Cookies có thể đã chứa cookie mới do SessionStateModule thêm vào phản hồi.
            string header = request.Headers["Cookie"];
            if (string.IsNullOrEmpty(header))
                return false;

            bool timThay = false;
            foreach (string muc in header.Split(';', ','))
            {
                int viTri = muc.IndexOf('=');
                string ten = viTri < 0 ? muc.Trim() : muc.Substring(0, viTri).Trim();
                if (!string.Equals(ten, tenCookie, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (timThay || viTri < 0)
                {
                    giaTri = null;
                    return true;
                }

                timThay = true;
                giaTri = muc.Substring(viTri + 1).Trim();
            }
            return timThay;
        }

        private static bool CoCookiePhienMoi(HttpResponse response, string tenCookie, string idMoi)
        {
            for (int i = 0; i < response.Cookies.Count; i++)
            {
                var cookie = response.Cookies.Get(i);
                if (string.Equals(cookie.Name, tenCookie, StringComparison.OrdinalIgnoreCase))
                    return cookie.Path == "/" && cookie.HttpOnly && cookie.Expires == DateTime.MinValue &&
                        string.Equals(cookie.Value, idMoi, StringComparison.Ordinal);
            }
            return false;
        }

        private static void HetHanCookiePhien(HttpContext context, string tenCookie)
        {
            // SessionIDManager mặc định dùng Path=/ và Domain mặc định của HttpCookie.
            var cookie = new HttpCookie(tenCookie, "")
            {
                Path = "/",
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(-1)
            };
            cookie.Secure |= context.Request.IsSecureConnection;
            context.Response.SetCookie(cookie);
        }

        private static HttpCookie TaoCookieChuyenTiep(HttpRequest request, string giaTri)
        {
            var cookie = new HttpCookie(TenCookieChuyenTiep, giaTri)
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Domain = null,
                Path = VirtualPathUtility.ToAbsolute("~/")
            };
            cookie.Secure |= request.IsSecureConnection;
            return cookie;
        }

        internal static void XoaCookieChuyenTiep(HttpContext context)
        {
            var cookie = TaoCookieChuyenTiep(context.Request, "");
            cookie.Expires = DateTime.UtcNow.AddDays(-1);
            context.Response.SetCookie(cookie);
        }

        private static string SinhGiaTriBiMat()
        {
            var duLieu = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(duLieu);
            return BitConverter.ToString(duLieu).Replace("-", "");
        }

        private static LuotChuyenTiep TieuThuLuotCho(string maBiMat, string maLan)
        {
            lock (KhoaChuyenTiep)
            {
                DonLuotCho();
                if (maBiMat == null || maBiMat.Length != 64 ||
                    !CacLuotCho.TryGetValue(maBiMat, out var luot) ||
                    !string.Equals(maLan, luot.MaLan, StringComparison.Ordinal))
                    return null;

                CacLuotCho.Remove(maBiMat);
                return luot;
            }
        }

        // Gọi trong khóa. Dọn mã hết hạn khi có yêu cầu và thay lượt cũ của cùng Session.
        private static void DonLuotCho(string idPhienCanThay = null)
        {
            long hienTai = Stopwatch.GetTimestamp();
            var danhSachXoa = new List<string>();
            foreach (var muc in CacLuotCho)
            {
                if (hienTai >= muc.Value.HetHan ||
                    string.Equals(idPhienCanThay, muc.Value.IdPhienCu, StringComparison.Ordinal))
                    danhSachXoa.Add(muc.Key);
            }
            foreach (string ma in danhSachXoa)
                CacLuotCho.Remove(ma);
        }

        // Kiểm tra sau khi ASP.NET đã nạp Session. Chỉ trả tài khoản khi phiên hợp lệ.
        public static KetQuaXacThucPhien KiemTra(
            HttpContext context, out TaiKhoanPhien taiKhoan)
        {
            taiKhoan = null;
            int maTaiKhoan;
            string vaiTro;
            if (!Doc(context, out maTaiKhoan, out vaiTro))
                return KetQuaXacThucPhien.PhienKhongHopLe;
            if (LayKhoaViewState(context) == null ||
                !(context.Session[KhoaPhienBanPhien] is long phienBanPhien))
            {
                Xoa(context);
                return KetQuaXacThucPhien.PhienKhongHopLe;
            }

            KetQuaTrongRequest daKiemTra = context.Items[KhoaCache] as KetQuaTrongRequest;
            if (daKiemTra != null &&
                daKiemTra.MaTaiKhoan == maTaiKhoan && daKiemTra.VaiTro == vaiTro &&
                daKiemTra.PhienBanPhien == phienBanPhien)
            {
                taiKhoan = daKiemTra.TaiKhoan;
                return daKiemTra.KetQua;
            }

            TaiKhoanPhien taiKhoanHienTai;
            KetQuaTraCuuTaiKhoan traCuu = new TaiKhoanBLL()
                .TraCuuTaiKhoanPhien(maTaiKhoan, out taiKhoanHienTai);
            KetQuaXacThucPhien ketQua;

            switch (traCuu)
            {
                case KetQuaTraCuuTaiKhoan.DangHoatDong:
                    if (taiKhoanHienTai.PhienBanPhien != phienBanPhien)
                    {
                        Xoa(context);
                        return KetQuaXacThucPhien.PhienKhongHopLe;
                    }

                    if (taiKhoanHienTai.VaiTro == vaiTro)
                    {
                        taiKhoan = taiKhoanHienTai;
                        ketQua = KetQuaXacThucPhien.HopLe;
                    }
                    else
                    {
                        ketQua = KetQuaXacThucPhien.VaiTroKhongKhop;
                    }
                    break;
                case KetQuaTraCuuTaiKhoan.KhongTonTai:
                    ketQua = KetQuaXacThucPhien.TaiKhoanKhongTonTai;
                    break;
                case KetQuaTraCuuTaiKhoan.BiKhoa:
                    ketQua = KetQuaXacThucPhien.TaiKhoanBiKhoa;
                    break;
                default:
                    ketQua = KetQuaXacThucPhien.LoiTruyVan;
                    break;
            }

            context.Items[KhoaCache] = new KetQuaTrongRequest(maTaiKhoan, vaiTro, phienBanPhien, ketQua, taiKhoan);
            return ketQua;
        }

        // Xóa dữ liệu phiên hiện tại mà không hủy hoặc cấp lại Session ID.
        public static void Xoa(HttpContext context)
        {
            if (context == null)
                return;

            context.Items.Remove(KhoaCache);
            HttpSessionState session = context.Session;
            if (session != null && !session.IsReadOnly)
                session.Clear();
        }

        internal static string LayKhoaViewState(HttpContext context)
        {
            string khoa = context?.Session?[KhoaViewState] as string;
            return khoa != null && khoa.Length == 64 ? khoa : null;
        }

        private static bool Doc(HttpContext context, out int maTaiKhoan, out string vaiTro)
        {
            maTaiKhoan = 0;
            vaiTro = null;
            HttpSessionState session = context == null ? null : context.Session;
            if (session == null)
                return false;

            object maDaLuu = session[KhoaMaTaiKhoan];
            if (maDaLuu is int)
                maTaiKhoan = (int)maDaLuu;
            else if (!int.TryParse(maDaLuu as string, out maTaiKhoan))
                return false;

            vaiTro = session[KhoaVaiTro] as string;
            return maTaiKhoan > 0 && VaiTroHopLe(vaiTro);
        }

        private static bool VaiTroHopLe(string vaiTro)
        {
            return vaiTro == Admin || vaiTro == BacSi || vaiTro == BenhNhan;
        }

        private sealed class LuotChuyenTiep
        {
            public readonly string MaLan;
            public readonly string IdPhienCu;
            public readonly int MaTaiKhoan;
            public readonly string VaiTro;
            public readonly long PhienBanPhien;
            public readonly long HetHan;

            public LuotChuyenTiep(string maLan, string idPhienCu, int maTaiKhoan, string vaiTro, long phienBanPhien)
            {
                MaLan = maLan;
                IdPhienCu = idPhienCu;
                MaTaiKhoan = maTaiKhoan;
                VaiTro = vaiTro;
                PhienBanPhien = phienBanPhien;
                HetHan = Stopwatch.GetTimestamp() + SoGiayHieuLuc * Stopwatch.Frequency;
            }
        }

        private sealed class KetQuaTrongRequest
        {
            public readonly int MaTaiKhoan;
            public readonly string VaiTro;
            public readonly long PhienBanPhien;
            public readonly KetQuaXacThucPhien KetQua;
            public readonly TaiKhoanPhien TaiKhoan;

            public KetQuaTrongRequest(int maTaiKhoan, string vaiTro, long phienBanPhien,
                KetQuaXacThucPhien ketQua, TaiKhoanPhien taiKhoan)
            {
                MaTaiKhoan = maTaiKhoan;
                VaiTro = vaiTro;
                PhienBanPhien = phienBanPhien;
                KetQua = ketQua;
                TaiKhoan = taiKhoan;
            }
        }
    }
}
