
using QLPhongKham.BLL;
using QLPhongKham.Security;
using System;
using System.Web;
using System.Web.UI;

namespace QLPhongKham.BacSi
{
    public partial class BacSi : MasterPage
    {
        private const string KhoaAnNhacXacMinh = "NhacXacMinhEmail.An";
        private readonly OTPBLL otpBLL = new OTPBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            var trang = Page as TrangBacSi;
            if (trang == null)
            {
                throw new HttpException(403, "Bạn không có quyền truy cập khu vực bác sĩ.");
            }

            ScriptManager1.RegisterPostBackControl(btnDangXuat);
            lblTenBacSi.Text = HttpUtility.HtmlEncode(trang.HoSoBacSi.HoTen);

            CapNhatNhacXacMinhEmail(trang.TaiKhoanDaXacMinh);
        }

        private void CapNhatNhacXacMinhEmail(TaiKhoanPhien taiKhoan)
        {
            if (taiKhoan == null ||
                !otpBLL.LayTrangThaiEmailBacSi(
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
                ResolveUrl("~/BacSi/HoSoCaNhan.aspx?xacMinhEmail=1#email-khoi-phuc");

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
            var trang = Page as TrangBacSi;
            var taiKhoan = trang?.TaiKhoanDaXacMinh;

            if (taiKhoan != null &&
                otpBLL.LayTrangThaiEmailBacSi(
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

        protected void btnDangXuat_Click(
            object sender, EventArgs e)
        {
            PhienDangNhap.Xoa(Context);
            Session.Abandon();

            Response.Redirect(
                ResolveUrl("~/Login.aspx"), false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
