using QLPhongKham.BLL;
using QLPhongKham.Security;
using System;
using System.Web;
using System.Web.UI;

namespace QLPhongKham.Admin
{
    public partial class DoiMatKhau : TrangYeuCauDangNhap
    {
        private readonly TaiKhoanBLL taiKhoanBLL =
            new TaiKhoanBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            lblTenDangNhap.Text = HttpUtility.HtmlEncode(
                TaiKhoanAdmin.TenDangNhap ?? "");

            if (!IsPostBack)
            {
                AnThongBao();
                XoaMatKhau();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Không để mật khẩu đã post lên bị render lại trong HTML.
            XoaMatKhau();
        }

        protected void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            AnThongBao();

            try
            {
                string matKhauCu = txtMatKhauCu.Text;
                string matKhauMoi = txtMatKhauMoi.Text;
                string xacNhanMatKhau = txtXacNhanMatKhau.Text;

                // PhienBanPhien lấy từ phiên đã xác thực; BLL đối chiếu lại với DB.
                bool ketQua = taiKhoanBLL.DoiMatKhauTuXacNhan(
                    TaiKhoanAdmin.MaTaiKhoan,
                    PhienDangNhap.Admin,
                    TaiKhoanAdmin.PhienBanPhien,
                    matKhauCu,
                    matKhauMoi,
                    xacNhanMatKhau,
                    out string thongBao);

                XoaMatKhau();

                if (!ketQua)
                {
                    HienThiThongBao(thongBao, false);
                    return;
                }

                PhienDangNhap.Xoa(Context);
                Session.Abandon();

                string url = ResolveUrl("~/Login.aspx");
                string script =
                    "alert('Đổi mật khẩu thành công! Vui lòng đăng nhập lại.');" +
                    "window.location.replace('" +
                    HttpUtility.JavaScriptStringEncode(url) + "');";

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "DoiMatKhauAdminThanhCong",
                    script,
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi đổi mật khẩu Admin. Loại lỗi: {0}",
                    ex.GetType().Name);

                XoaMatKhau();

                HienThiThongBao(
                    "Không thể hoàn tất yêu cầu. " +
                    "Vui lòng thử lại hoặc đăng nhập lại.",
                    false);
            }
        }

        private void HienThiThongBao(string noiDung, bool thanhCong)
        {
            pnlThongBao.Visible = true;
            lblThongBao.Text = HttpUtility.HtmlEncode(noiDung);
            pnlThongBao.CssClass = thanhCong
                ? "admin-password-alert admin-password-alert-border-success"
                : "admin-password-alert";
        }

        private void AnThongBao()
        {
            pnlThongBao.Visible = false;
            lblThongBao.Text = "";
        }

        private void XoaMatKhau()
        {
            txtMatKhauCu.Text = "";
            txtMatKhauMoi.Text = "";
            txtXacNhanMatKhau.Text = "";
        }
    }
}
