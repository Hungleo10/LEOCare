using QLPhongKham.BLL;
using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Web;
using System.Web.UI;

namespace QLPhongKham.Security
{
    internal static class BaoVeTruyCap
    {
        private const string ThuMucAdmin = "~/Admin/";
        private const string ThuMucBacSi = "~/BacSi/";
        private const string TrangDangNhap = "~/Login.aspx";
        private static readonly string[] TrangBiChan =
        {
            "~/TaoTaiKhoanMau",
            "~/AdminAccount",
            "~/KiemTraKetNoi",
            "~/Client/TestGemini"
        };
        private static readonly object KhoaHoSo = new object();
        private static readonly HashSet<string> TrangBenhNhanRiengTu =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "~/Client/DatLichKham",
                "~/Client/HoSoCaNhan",
                "~/Client/LichHenCuaToi",
                "~/Client/LichSuKhamBenh"
            };

        internal static string XacDinhVaiTroYeuCau(HttpContext context)
        {
            if (context.Handler is TrangYeuCauDangNhap trangRiengTu)
                return trangRiengTu.VaiTroYeuCau;

            Page trang = context.Handler as Page;
            string vaiTro = VaiTroTheoDuongDan(trang?.AppRelativeVirtualPath, laTrang: true);
            return vaiTro ?? VaiTroTheoDuongDan(
                context.Request.AppRelativeCurrentExecutionFilePath, laTrang: trang != null);
        }

        private static string VaiTroTheoDuongDan(string duongDan, bool laTrang)
        {
            if (string.IsNullOrEmpty(duongDan))
                return null;

            bool laAspx = duongDan.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase);
            if (duongDan.StartsWith(ThuMucAdmin, StringComparison.OrdinalIgnoreCase) &&
                (laTrang || laAspx ||
                 duongDan.EndsWith(".ashx", StringComparison.OrdinalIgnoreCase) ||
                 duongDan.EndsWith(".asmx", StringComparison.OrdinalIgnoreCase) ||
                 duongDan.EndsWith(".svc", StringComparison.OrdinalIgnoreCase)))
            {
                return PhienDangNhap.Admin;
            }

            if ((laTrang || laAspx) && duongDan.StartsWith(ThuMucBacSi, StringComparison.OrdinalIgnoreCase))
                return PhienDangNhap.BacSi;

            string duongDanTrang = laAspx ? duongDan.Substring(0, duongDan.Length - ".aspx".Length) : duongDan;
            return TrangBenhNhanRiengTu.Contains(duongDanTrang) ? PhienDangNhap.BenhNhan : null;
        }

        internal static bool LaTrangBiChan(HttpContext context)
        {
            HttpRequest request = context.Request;
            IHttpHandler handler = context.Handler;
            return LaDuongDanTrangBiChan(VirtualPathUtility.ToAppRelative(request.Path)) ||
                LaDuongDanTrangBiChan(request.AppRelativeCurrentExecutionFilePath) ||
                LaDuongDanTrangBiChan((handler as Page)?.AppRelativeVirtualPath);
        }

        private static bool LaDuongDanTrangBiChan(string duongDan)
        {
            if (string.IsNullOrEmpty(duongDan))
                return false;

            foreach (string trang in TrangBiChan)
            {
                if (!duongDan.StartsWith(trang, StringComparison.OrdinalIgnoreCase))
                    continue;

                // Chỉ khớp đúng tên trang hoặc đường dẫn có PathInfo sau tên đó.
                if (duongDan.Length == trang.Length || duongDan[trang.Length] == '/' ||
                    duongDan.Equals(trang + ".aspx", StringComparison.OrdinalIgnoreCase) ||
                    duongDan.StartsWith(trang + ".aspx/", StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        internal static bool LaYeuCauPageMethod(HttpRequest request)
        {
            string loaiNoiDung = request.ContentType ?? string.Empty;
            return !string.IsNullOrEmpty(request.PathInfo) &&
                (loaiNoiDung.Equals("application/json", StringComparison.OrdinalIgnoreCase) ||
                 loaiNoiDung.StartsWith("application/json;", StringComparison.OrdinalIgnoreCase));
        }

        internal static void PhanHoiKhongTimThay(HttpContext context)
        {
            HttpResponse response = context.Response;
            response.Clear();
            response.Cache.SetNoStore();
            response.TrySkipIisCustomErrors = true;
            response.StatusCode = 404;
            response.ContentType = "text/plain";
            response.Write("Không tìm thấy chức năng yêu cầu.");
        }

        // Khi từ chối, bên gọi phải kết thúc request và không chạy Page Handler.
        internal static bool ChoPhep(HttpContext context, string vaiTroYeuCau,
            out TaiKhoanPhien taiKhoan, out HoSoDaXacMinh hoSo)
        {
            hoSo = null;
            context.Response.Cache.SetNoStore();

            KetQuaXacThucPhien ketQua = PhienDangNhap.KiemTra(context, out taiKhoan);

            switch (ketQua)
            {
                case KetQuaXacThucPhien.HopLe:
                    if (taiKhoan.VaiTro != vaiTroYeuCau)
                    {
                        string khuVuc = vaiTroYeuCau == PhienDangNhap.Admin ? "Admin" :
                            vaiTroYeuCau == PhienDangNhap.BacSi ? "bác sĩ" : "bệnh nhân";
                        PhanHoiTuChoi(context, vaiTroYeuCau, 403,
                            "Bạn không có quyền truy cập khu vực " + khuVuc + ".");
                        break;
                    }

                    if (vaiTroYeuCau == PhienDangNhap.Admin)
                        return true;

                    hoSo = XacMinhHoSo(context, taiKhoan);
                    switch (hoSo.KetQua)
                    {
                        case KetQuaHoSo.HopLe:
                            return true;
                        case KetQuaHoSo.LoiTruyVan:
                            PhanHoiTuChoi(context, vaiTroYeuCau, 503,
                                "Chưa thể xác minh hồ sơ. Vui lòng thử lại sau.");
                            break;
                        case KetQuaHoSo.TrungLienKet:
                            PhanHoiTuChoi(context, vaiTroYeuCau, 403,
                                "Không thể xác định hồ sơ liên kết với tài khoản. Vui lòng liên hệ quản trị viên.");
                            break;
                        default:
                            PhanHoiTuChoi(context, vaiTroYeuCau, 403,
                                "Tài khoản chưa có hồ sơ liên kết hợp lệ. Vui lòng liên hệ quản trị viên.");
                            break;
                    }
                    break;
                case KetQuaXacThucPhien.LoiTruyVan:
                    PhanHoiTuChoi(context, vaiTroYeuCau, 503,
                        "Chưa thể xác minh quyền truy cập. Vui lòng thử lại sau.");
                    break;
                case KetQuaXacThucPhien.TaiKhoanKhongTonTai:
                case KetQuaXacThucPhien.TaiKhoanBiKhoa:
                case KetQuaXacThucPhien.VaiTroKhongKhop:
                    PhienDangNhap.Xoa(context);
                    PhanHoiTuChoi(context, vaiTroYeuCau, 401,
                        "Phiên đăng nhập không còn hiệu lực. Vui lòng đăng nhập lại.");
                    break;
                default:
                    PhanHoiTuChoi(context, vaiTroYeuCau, 401, "Vui lòng đăng nhập để tiếp tục.");
                    break;
            }

            taiKhoan = null;
            hoSo = null;
            return false;
        }

        private static HoSoDaXacMinh XacMinhHoSo(HttpContext context, TaiKhoanPhien taiKhoan)
        {
            var daTraCuu = context.Items[KhoaHoSo] as HoSoDaXacMinh;
            if (daTraCuu != null && ReferenceEquals(daTraCuu.TaiKhoan, taiKhoan))
                return daTraCuu;

            BacSiDTO bacSi = null;
            BenhNhanDTO benhNhan = null;
            KetQuaHoSo ketQua;

            try
            {
                bool trungLienKet;
                if (taiKhoan.VaiTro == PhienDangNhap.BacSi)
                    bacSi = new BacSiBLL().TraCuuHoSoBaoMat(taiKhoan.MaTaiKhoan, out trungLienKet);
                else
                    benhNhan = new BenhNhanBLL().TraCuuHoSoBaoMat(taiKhoan.MaTaiKhoan, out trungLienKet);

                bool dungLienKet =
                    (bacSi != null && bacSi.MaBacSi > 0 && bacSi.MaTaiKhoan == taiKhoan.MaTaiKhoan) ||
                    (benhNhan != null && benhNhan.MaBenhNhan > 0 && benhNhan.MaTaiKhoan == taiKhoan.MaTaiKhoan);
                ketQua = trungLienKet ? KetQuaHoSo.TrungLienKet :
                    dungLienKet ? KetQuaHoSo.HopLe : KetQuaHoSo.KhongHopLe;
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi xác minh hồ sơ. Loại lỗi: {0}", ex.GetType().Name);
                ketQua = KetQuaHoSo.LoiTruyVan;
            }

            var ketQuaTraCuu = new HoSoDaXacMinh(taiKhoan, ketQua, bacSi, benhNhan);
            context.Items[KhoaHoSo] = ketQuaTraCuu;
            return ketQuaTraCuu;
        }

        private static void PhanHoiTuChoi(HttpContext context, string vaiTroYeuCau, int maHttp, string thongBao)
        {
            HttpRequest request = context.Request;
            HttpResponse response = context.Response;
            bool laAjax = LaPostbackBatDongBo(request);

            response.Clear();
            response.TrySkipIisCustomErrors = true;
            response.SuppressFormsAuthenticationRedirect = true;

            if (maHttp == 401)
            {
                string urlDangNhap = VirtualPathUtility.ToAbsolute(TrangDangNhap);
                string path = (context.Handler as Page)?.AppRelativeVirtualPath
                    ?? request.AppRelativeCurrentExecutionFilePath;
                if (vaiTroYeuCau == PhienDangNhap.BenhNhan &&
                    (string.Equals(path, "~/Client/DatLichKham.aspx", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(path, "~/Client/DatLichKham", StringComparison.OrdinalIgnoreCase)))
                {
                    urlDangNhap += "?datLich=1";
                    if (int.TryParse(request.QueryString["MaBacSi"], NumberStyles.None,
                            CultureInfo.InvariantCulture, out int maBacSi) && maBacSi > 0)
                        urlDangNhap += "&MaBacSi=" + maBacSi.ToString(CultureInfo.InvariantCulture);
                }
                if (!laAjax)
                {
                    response.StatusCode = request.HttpMethod == "GET" || request.HttpMethod == "HEAD"
                        ? 302
                        : 303;
                    response.RedirectLocation = urlDangNhap;
                    return;
                }

                response.AppendHeader("X-LEOCare-Login", urlDangNhap);
            }

            if (laAjax)
            {
                string tenHeader = vaiTroYeuCau == PhienDangNhap.Admin
                    ? "X-LEOCare-Admin-Denied"
                    : "X-LEOCare-Access-Denied";
                response.AppendHeader(tenHeader, "1");
            }

            response.StatusCode = maHttp;
            response.ContentType = "text/plain";
            response.Write(thongBao);
        }

        private static bool LaPostbackBatDongBo(HttpRequest request)
        {
            string dauHieuAjax = request.Headers["X-MicrosoftAjax"];
            if (!string.IsNullOrEmpty(dauHieuAjax))
            {
                foreach (string giaTri in dauHieuAjax.Split(',', ';'))
                {
                    if (giaTri.Trim().Equals("Delta=true", StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }

            string loaiNoiDung = request.ContentType ?? string.Empty;
            return request.HttpMethod == "POST" &&
                loaiNoiDung.StartsWith("application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(request.Unvalidated.Form["__ASYNCPOST"], "true", StringComparison.OrdinalIgnoreCase);
        }

        internal enum KetQuaHoSo
        {
            KhongHopLe,
            TrungLienKet,
            LoiTruyVan,
            HopLe
        }

        internal sealed class HoSoDaXacMinh
        {
            internal HoSoDaXacMinh(TaiKhoanPhien taiKhoan, KetQuaHoSo ketQua,
                BacSiDTO bacSi, BenhNhanDTO benhNhan)
            {
                TaiKhoan = taiKhoan;
                KetQua = ketQua;
                if (ketQua == KetQuaHoSo.HopLe)
                {
                    BacSi = bacSi;
                    BenhNhan = benhNhan;
                }
            }

            internal TaiKhoanPhien TaiKhoan { get; }
            internal KetQuaHoSo KetQua { get; }
            internal BacSiDTO BacSi { get; }
            internal BenhNhanDTO BenhNhan { get; }
        }
    }
}
