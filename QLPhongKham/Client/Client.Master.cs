using QLPhongKham.BLL;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public static class AnhBacSi
    {
        public static string LayDuongDan(HttpServerUtility server, string duongDan)
        {
            const string anhMacDinh = "~/img/Images/BacSi.jpg";
            string path = (duongDan ?? "").Trim();
            if (path.StartsWith("~/", StringComparison.Ordinal))
                path = path.Substring(2);
            path = path.TrimStart('/');
            if ((!path.StartsWith("img/Doctor_Pic/", StringComparison.OrdinalIgnoreCase) &&
                 !path.StartsWith("img/Doctor_Picture/", StringComparison.OrdinalIgnoreCase)) ||
                path.IndexOfAny(new[] { '\\', ':', '%', '?', '#' }) >= 0 || path.Contains(".."))
                return anhMacDinh;

            string pathAo = "~/" + path;
            try { return System.IO.File.Exists(server.MapPath(pathAo)) ? pathAo : anhMacDinh; }
            catch (HttpException) { return anhMacDinh; }
            catch (ArgumentException) { return anhMacDinh; }
        }
    }

    public partial class Client : System.Web.UI.MasterPage
    {
        private const string KhoaAnNhacXacMinh = "NhacXacMinhEmail.An";
        private readonly OTPBLL otpBLL = new OTPBLL();

        protected bool LaTrangBenhNhanRiengTu => Page is TrangBenhNhan;

        // Chỉ một mã ngẫu nhiên được đưa xuống client; không lộ SessionID hay tài khoản.
        protected string KhoaWidgetAI
        {
            get
            {
                string taiKhoanHienTai =
                    Convert.ToString(Session["MaTaiKhoan"]) + "|" +
                    Convert.ToString(Session["VaiTro"]);

                string taiKhoanDaLuu =
                    Convert.ToString(Session["LeoCareAIWidgetAccount"]);

                string khoa =
                    Convert.ToString(Session["LeoCareAIWidgetKey"]);

                if (string.IsNullOrEmpty(khoa) ||
                    !string.Equals(taiKhoanHienTai, taiKhoanDaLuu, StringComparison.Ordinal))
                {
                    khoa = Guid.NewGuid().ToString("N");
                    Session["LeoCareAIWidgetKey"] = khoa;
                    Session["LeoCareAIWidgetAccount"] = taiKhoanHienTai;
                }

                return khoa;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var trang = Page as TrangBenhNhan;
            var taiKhoan = trang?.TaiKhoanDaXacMinh;
            // Trên trang công khai, Session chỉ điều khiển hiển thị menu.
            bool daDangNhap = trang != null ? taiKhoan != null : CoPhienBenhNhan();
            bool coTaiKhoanTrongPhien =
                !string.IsNullOrEmpty(Convert.ToString(Session["MaTaiKhoan"]));

            // Trang công khai có menu/tên đăng nhập hoặc widget theo Session không được cache.
            if (daDangNhap || coTaiKhoanTrongPhien)
            {
                Response.Cache.SetCacheability(HttpCacheability.NoCache);
                Response.Cache.SetNoStore();
                Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            }

            phChuaDangNhap.Visible = !daDangNhap;
            phDaDangNhap.Visible = daDangNhap;
            phMobileChuaDangNhap.Visible = !daDangNhap;
            phMobileDaDangNhap.Visible = daDangNhap;

            if (daDangNhap)
            {
                string tenDangNhap = taiKhoan != null
                    ? taiKhoan.TenDangNhap
                    : Convert.ToString(Session["TenDangNhap"]);
                string tenDaMaHoa = Server.HtmlEncode(tenDangNhap);
                lblTenDangNhap.Text = tenDaMaHoa;
                lblMobileTenDangNhap.Text = tenDaMaHoa;
                ScriptManager1.RegisterPostBackControl(btnDangXuat);
                ScriptManager1.RegisterPostBackControl(btnMobileDangXuat);
            }

            CapNhatNhacXacMinhEmail(taiKhoan);
        }

        private void CapNhatNhacXacMinhEmail(TaiKhoanPhien taiKhoan)
        {
            if (taiKhoan == null ||
                !otpBLL.LayTrangThaiEmail(
                    taiKhoan.MaTaiKhoan,
                    out string email,
                    out string emailDaXacMinh,
                    out _))
            {
                pnlNhacXacMinhEmail.Visible = false;
                return;
            }

            bool daXacMinh =
                !string.IsNullOrWhiteSpace(emailDaXacMinh) &&
                string.Equals(
                    emailDaXacMinh,
                    email,
                    StringComparison.OrdinalIgnoreCase);

            if (daXacMinh)
            {
                Session.Remove(KhoaAnNhacXacMinh);
                pnlNhacXacMinhEmail.Visible = false;
                return;
            }

            string token = TaoTokenNhacXacMinh(taiKhoan.MaTaiKhoan, email);

            if (string.Equals(
                Convert.ToString(Session[KhoaAnNhacXacMinh]),
                token,
                StringComparison.Ordinal))
            {
                pnlNhacXacMinhEmail.Visible = false;
                return;
            }

            lnkXacMinhNgay.NavigateUrl =
                ResolveUrl("~/Client/HoSoCaNhan.aspx?xacMinhEmail=1#email-khoi-phuc");

            pnlNhacXacMinhEmail.Visible = true;
        }

        private static string TaoTokenNhacXacMinh(int maTaiKhoan, string email)
        {
            return maTaiKhoan.ToString()
                + "|"
                + (email ?? "").Trim().ToLowerInvariant();
        }

        protected void btnDeSau_Click(object sender, EventArgs e)
        {
            var trang = Page as TrangBenhNhan;
            var taiKhoan = trang?.TaiKhoanDaXacMinh;

            if (taiKhoan != null &&
                otpBLL.LayTrangThaiEmail(
                    taiKhoan.MaTaiKhoan,
                    out string email,
                    out _,
                    out _))
            {
                Session[KhoaAnNhacXacMinh] =
                    TaoTokenNhacXacMinh(taiKhoan.MaTaiKhoan, email);
            }

            pnlNhacXacMinhEmail.Visible = false;
        }

        private bool CoPhienBenhNhan()
        {
            return Session["MaTaiKhoan"] != null &&
                Convert.ToString(Session["VaiTro"]) == PhienDangNhap.BenhNhan;
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            // Một tab Client cũ không được xóa phiên của vai trò khác.
            if (CoPhienBenhNhan())
            {
                PhienDangNhap.Xoa(Context);
                Session.Abandon();
            }

            // Quay về trang chủ
            Response.Redirect(
                ResolveUrl("~/Client/TrangChuBenhNhan.aspx"),
                false
            );

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
