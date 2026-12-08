using QLPhongKham.BLL;
using QLPhongKham.Security;
using System;
using System.Diagnostics;
using System.Web;
using System.Web.UI;

namespace QLPhongKham.BacSi
{
    public partial class DoiMatKhau : TrangBacSi
    {
        private readonly TaiKhoanBLL taiKhoanBLL =
            new TaiKhoanBLL();

        // ==========================================
        // PAGE LOAD
        // ==========================================

        protected void Page_Load(object sender, EventArgs e)
        {
            // Không lưu cache trang đổi mật khẩu
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                AnThongBao();
                XoaNoiDungMatKhau();
            }
        }

        // ==========================================
        // XỬ LÝ ĐỔI MẬT KHẨU
        // ==========================================

        protected void btnDoiMatKhau_Click(
            object sender, EventArgs e)
        {
            AnThongBao();

            try
            {
                // 1. Lấy dữ liệu từ giao diện
                string matKhauCu = txtMatKhauCu.Text;

                string matKhauMoi = txtMatKhauMoi.Text;

                string xacNhanMatKhau =
                    txtXacNhanMatKhau.Text;

                // 2. Gọi tầng BLL
                string thongBao;

                bool ketQua =
                    taiKhoanBLL.DoiMatKhauChoBacSi(
                        TaiKhoanDaXacMinh.MaTaiKhoan,
                        matKhauCu,
                        matKhauMoi,
                        xacNhanMatKhau,
                        out thongBao);

                // 3. Xóa nội dung mật khẩu trên form
                XoaNoiDungMatKhau();

                // 4. Kiểm tra kết quả
                if (!ketQua)
                {
                    HienThiThongBao(thongBao, false);
                    return;
                }

                // 5. Hủy phiên đăng nhập hiện tại
                PhienDangNhap.Xoa(Context);
                Session.Abandon();

                // 6. Thông báo thành công
                HienThiThongBao(
                    "Đổi mật khẩu thành công! " +
                    "Vui lòng đăng nhập lại.",
                    true);

                btnDoiMatKhau.Enabled = false;

                // 7. Thông báo và chuyển về trang đăng nhập
                string url = HttpUtility.JavaScriptStringEncode(
                    ResolveUrl("~/Login.aspx"));

                string script =
                    "alert('Đổi mật khẩu thành công! " +
                    "Vui lòng đăng nhập lại.');" +
                    "window.location.replace('" + url + "');";

                ScriptManager.RegisterStartupScript(
                    this,
                    GetType(),
                    "DoiMatKhauThanhCong",
                    script,
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi đổi mật khẩu bác sĩ. Loại lỗi: {0}",
                    ex.GetType().Name);

                XoaNoiDungMatKhau();

                HienThiThongBao(
                    "Không thể hoàn tất yêu cầu. " +
                    "Vui lòng thử lại hoặc đăng nhập lại.",
                    false);
            }
        }

        // ==========================================
        // HIỂN THỊ THÔNG BÁO
        // ==========================================

        private void HienThiThongBao(
            string noiDung,
            bool thanhCong)
        {
            lblThongBao.Visible = true;

            lblThongBao.Text =
                HttpUtility.HtmlEncode(noiDung);

            lblThongBao.CssClass = thanhCong
                ? "password-message password-message-success"
                : "password-message password-message-error";
        }

        // ==========================================
        // ẨN THÔNG BÁO
        // ==========================================

        private void AnThongBao()
        {
            lblThongBao.Visible = false;
            lblThongBao.Text = "";
        }

        // ==========================================
        // XÓA DỮ LIỆU MẬT KHẨU
        // ==========================================

        private void XoaNoiDungMatKhau()
        {
            txtMatKhauCu.Text = "";
            txtMatKhauMoi.Text = "";
            txtXacNhanMatKhau.Text = "";
        }

    }
}
