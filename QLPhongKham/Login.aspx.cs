using QLPhongKham.BLL;
using QLPhongKham.Security;
using System;
using System.Globalization;
using System.Web;

namespace QLPhongKham
{
    public partial class Login : System.Web.UI.Page
    {
        private const string KhoaCsrf = "Login.Csrf";

        protected void Page_Init(object sender, EventArgs e)
        {
            // Không chạm Session trước bước hoàn tất handoff đăng nhập.
            if (Request.HttpMethod == "GET" &&
                Request.QueryString["hoanTat"] != null)
            {
                return;
            }

            if (Session[KhoaCsrf] == null)
                Session[KhoaCsrf] = Guid.NewGuid().ToString("N");

            ViewStateUserKey = (string)Session[KhoaCsrf];
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            string maLan = Request.QueryString["hoanTat"];
            if (Request.HttpMethod == "GET" && maLan != null)
            {
                HoanTatDangNhap(maLan);
                return;
            }

            if (Request.QueryString["dangky"] == "thanhcong")
            {
                lblThongBao.Text =
                    "Đăng ký và xác minh email thành công! Vui lòng đăng nhập.";

                lblThongBao.CssClass = "msg-success";
            }

            if (Request.QueryString["reset"] == "thanhcong")
            {
                lblThongBao.Text =
                    "Đặt lại mật khẩu thành công! Vui lòng đăng nhập bằng mật khẩu mới.";

                lblThongBao.CssClass = "msg-success";
            }
        }

        protected void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (Request.HttpMethod != "POST")
                return;

            try
            {
                var taiKhoan = new TaiKhoanBLL().DangNhapChoPhien(
                    txtTenDangNhap.Text.Trim(), txtMatKhau.Text, Request.UserHostAddress);
                if (taiKhoan == null)
                {
                    PhienDangNhap.XoaCookieChuyenTiep(Context);
                    HienThiLoi("Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.");
                    return;
                }

                if (!PhienDangNhap.BatDauChuyenPhien(Context, taiKhoan, out string maLan))
                {
                    PhienDangNhap.XoaCookieChuyenTiep(Context);
                    HienThiLoi("Không thể thiết lập phiên đăng nhập. Vui lòng thử lại.");
                    return;
                }

                // Chuyển POST sang GET sau khi ASP.NET kết thúc phiên cũ.
                Response.StatusCode = 303;
                Response.RedirectLocation = ResolveUrl("~/Login.aspx?hoanTat=" + maLan)
                    + (taiKhoan.VaiTro == PhienDangNhap.BenhNhan && Request.QueryString["datLich"] == "1"
                        ? "&datLich=1" + ThamSoBacSi("&") : "");
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                PhienDangNhap.XoaCookieChuyenTiep(Context);
                System.Diagnostics.Trace.TraceError(
                    "Lỗi xác thực đăng nhập. Loại lỗi: {0}", ex.GetType().Name);
                HienThiLoi("Không thể xác thực lúc này. Vui lòng thử lại sau.");
            }
        }

        private void HoanTatDangNhap(string maLan)
        {
            bool daCapPhien = false;
            try
            {
                daCapPhien = PhienDangNhap.HoanTatChuyenPhien(Context, maLan, out var taiKhoan);
                if (!daCapPhien)
                {
                    HienThiLoi("Không thể hoàn tất phiên đăng nhập. Vui lòng đăng nhập lại.");
                    return;
                }

                string trangDich;
                switch (taiKhoan.VaiTro)
                {
                    case PhienDangNhap.Admin:
                        trangDich = "~/Admin/TrangChuAdmin.aspx";
                        break;
                    case PhienDangNhap.BenhNhan:
                        trangDich = Request.QueryString["datLich"] == "1"
                            ? "~/Client/DatLichKham.aspx" + ThamSoBacSi("?")
                            : "~/Client/TrangChuBenhNhan.aspx";
                        break;
                    case PhienDangNhap.BacSi:
                        trangDich = "~/BacSi/TrangChuBacSi.aspx";
                        break;
                    default:
                        throw new InvalidOperationException();
                }

                Response.Redirect(ResolveUrl(trangDich), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                if (daCapPhien)
                {
                    PhienDangNhap.Xoa(Context);
                    Session.Abandon();
                }
                System.Diagnostics.Trace.TraceError(
                    "Lỗi hoàn tất phiên đăng nhập. Loại lỗi: {0}", ex.GetType().Name);
                HienThiLoi("Không thể hoàn tất phiên đăng nhập. Vui lòng đăng nhập lại.");
            }
        }

        private string ThamSoBacSi(string dauPhanCach)
        {
            return int.TryParse(Request.QueryString["MaBacSi"], NumberStyles.None,
                CultureInfo.InvariantCulture, out int maBacSi) && maBacSi > 0
                ? dauPhanCach + "MaBacSi=" + maBacSi.ToString(CultureInfo.InvariantCulture) : "";
        }

        private void HienThiLoi(string thongBao)
        {
            lblThongBao.Text = thongBao;
            lblThongBao.CssClass = "msg-error";
        }
    }
}
