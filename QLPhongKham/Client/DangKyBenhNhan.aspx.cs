using QLPhongKham.BLL;
using QLPhongKham.Models;
using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace QLPhongKham.Client
{
    public partial class DangKyBenhNhan : System.Web.UI.Page
    {
        private const string KhoaMaTaiKhoan = "DangKy.MaTaiKhoan";
        private const string KhoaMaBenhNhan = "DangKy.MaBenhNhan";
        private const string KhoaTenDangNhap = "DangKy.TenDangNhap";
        private const string KhoaEmail = "DangKy.Email";
        private const string KhoaMaYeuCau = "DangKy.MaYeuCau";

        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        private readonly OTPBLL otpBLL = new OTPBLL();

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["DangKyCsrf"] == null)
                Session["DangKyCsrf"] = Guid.NewGuid().ToString("N");

            ViewStateUserKey = (string)Session["DangKyCsrf"];
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiTrangThaiTuPhien();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            txtOTPDangKy.Text = "";
        }

        protected void btnDangKy_Click(object sender, EventArgs e)
        {
            // Kiểm tra các trường bắt buộc
            if (!Page.IsValid)
                return;

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                HienThiThongBao("Vui lòng nhập email.", false);
                return;
            }

            // Kiểm tra xác nhận mật khẩu
            if (txtMatKhau.Text != txtXacNhanMatKhau.Text)
            {
                HienThiThongBao("Mật khẩu xác nhận không khớp.", false);
                return;
            }

            // Kiểm tra độ dài mật khẩu
            if (txtMatKhau.Text.Length < 8)
            {
                HienThiThongBao("Mật khẩu phải có ít nhất 8 ký tự.", false);
                return;
            }

            // Lấy ngày sinh nếu người dùng có nhập
            DateTime? ngaySinh = null;

            if (!string.IsNullOrWhiteSpace(txtNgaySinh.Text))
            {
                DateTime ngay;

                if (!DateTime.TryParse(txtNgaySinh.Text, out ngay))
                {
                    HienThiThongBao("Ngày sinh không hợp lệ.", false);
                    return;
                }

                if (ngay.Date > DateTime.Today)
                {
                    HienThiThongBao("Ngày sinh không được lớn hơn ngày hiện tại.", false);
                    return;
                }

                ngaySinh = ngay;
            }

            // Tạo đối tượng hồ sơ bệnh nhân
            BenhNhanDTO bn = new BenhNhanDTO
            {
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = ngaySinh,
                GioiTinh = string.IsNullOrWhiteSpace(ddlGioiTinh.SelectedValue)
                    ? null : ddlGioiTinh.SelectedValue,
                SoDienThoai = string.IsNullOrWhiteSpace(txtSoDienThoai.Text)
                    ? null : txtSoDienThoai.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text)
                    ? null : txtEmail.Text.Trim(),
                DiaChi = string.IsNullOrWhiteSpace(txtDiaChi.Text)
                    ? null : txtDiaChi.Text.Trim()
            };

            try
            {
                bool ketQua = taiKhoanBLL.DangKyBenhNhanChoXacMinh(
                    txtTenDangNhap.Text.Trim(),
                    txtMatKhau.Text,
                    txtXacNhanMatKhau.Text,
                    bn,
                    out int maTaiKhoan,
                    out int maBenhNhan);

                if (ketQua)
                {
                    LuuPhienChoXacMinh(
                        maTaiKhoan,
                        maBenhNhan,
                        txtTenDangNhap.Text.Trim(),
                        txtEmail.Text.Trim());

                    HienThiFormDangKy(false);
                    GuiOTPDangKy();
                }
                else
                {
                    HienThiThongBao(
                        "Đăng ký không thành công. Tên đăng nhập có thể đã tồn tại hoặc thông tin chưa hợp lệ.",
                        false);
                }
            }
            catch (SqlException ex)
            {
                // 2601 và 2627: lỗi trùng dữ liệu có ràng buộc UNIQUE
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    HienThiThongBao("Tên đăng nhập đã tồn tại.", false);
                }
                else
                {
                    HienThiThongBao("Có lỗi xảy ra khi lưu dữ liệu. Vui lòng thử lại.", false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi đăng ký bệnh nhân: {0}", ex.GetType().Name);
                HienThiThongBao("Đã xảy ra lỗi. Vui lòng thử lại sau.", false);
            }
        }

        protected void btnTiepTucDangKy_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(email))
            {
                HienThiThongBao(
                    "Vui lòng nhập tên đăng nhập và email đã đăng ký.",
                    false);
                return;
            }

            try
            {
                OTPDTO otp;
                string thongBao;

                bool ketQua = otpBLL.TiepTucDangKyBenhNhan(
                    tenDangNhap,
                    email,
                    Request.UserHostAddress,
                    out otp,
                    out thongBao);

                if (!ketQua || otp == null)
                {
                    // Phản hồi trung lập, không xác nhận tài khoản có tồn tại.
                    HienThiThongBao(
                        "Nếu thông tin hợp lệ, mã xác minh đã được gửi tới email đăng ký. " +
                        "Nếu không nhận được mã, vui lòng thử lại sau hoặc liên hệ hỗ trợ.",
                        true);
                    return;
                }

                LuuPhienChoXacMinh(
                    otp.MaTaiKhoan,
                    otp.MaBenhNhan ?? 0,
                    otp.TenDangNhap ?? tenDangNhap,
                    otp.EmailNhan ?? email);

                Session[KhoaMaYeuCau] = otp.MaYeuCau.ToString("N");

                HienThiFormDangKy(false);
                HienThiThongBaoOTP(
                    "Nếu thông tin hợp lệ, mã xác minh đã được gửi tới email đăng ký. " +
                    "Vui lòng kiểm tra hộp thư.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi tiếp tục đăng ký bệnh nhân: {0}",
                    ex.GetType().Name);
                HienThiThongBao(
                    "Nếu thông tin hợp lệ, mã xác minh đã được gửi tới email đăng ký. " +
                    "Nếu không nhận được mã, vui lòng thử lại sau hoặc liên hệ hỗ trợ.",
                    true);
            }
        }

        protected void btnXacNhanOTP_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            if (!CoPhienDangKy())
            {
                HienThiTrangThaiTuPhien();
                return;
            }

            if (LayMaYeuCau() == Guid.Empty)
            {
                HienThiFormDangKy(false);
                HienThiThongBaoOTP(
                    "Vui lòng gửi lại mã xác minh trước khi kích hoạt tài khoản.",
                    false);
                return;
            }

            int maTaiKhoan = LaySoNguyen(KhoaMaTaiKhoan);
            int maBenhNhan = LaySoNguyen(KhoaMaBenhNhan);
            string email = Convert.ToString(Session[KhoaEmail]);

            OTPDTO otp;

            bool ketQua = otpBLL.XacNhanOTPDangKy(
                LayMaYeuCau(),
                txtOTPDangKy.Text,
                maTaiKhoan,
                maBenhNhan,
                email,
                out otp,
                out string thongBao);

            if (!ketQua)
            {
                HienThiThongBaoOTP(
                    string.IsNullOrWhiteSpace(thongBao)
                        ? "Mã OTP không hợp lệ hoặc đã hết hiệu lực."
                        : thongBao,
                    false);
                return;
            }

            XoaPhienChoXacMinh();
            Response.Redirect(ResolveUrl("~/Login.aspx?dangky=thanhcong"), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnGuiLaiOTP_Click(object sender, EventArgs e)
        {
            if (!CoPhienDangKy())
            {
                HienThiTrangThaiTuPhien();
                return;
            }

            GuiOTPDangKy();
        }

        private void GuiOTPDangKy()
        {
            if (!CoPhienDangKy())
            {
                HienThiTrangThaiTuPhien();
                return;
            }

            int maTaiKhoan = LaySoNguyen(KhoaMaTaiKhoan);
            int maBenhNhan = LaySoNguyen(KhoaMaBenhNhan);
            string tenDangNhap = Convert.ToString(Session[KhoaTenDangNhap]);
            string email = Convert.ToString(Session[KhoaEmail]);

            OTPDTO otp;

            bool ketQua = otpBLL.GuiOTPXacMinhEmailDangKy(
                maTaiKhoan,
                maBenhNhan,
                tenDangNhap,
                email,
                Request.UserHostAddress,
                out otp,
                out string thongBao);

            if (ketQua && otp != null)
            {
                Session[KhoaMaYeuCau] = otp.MaYeuCau.ToString("N");
                HienThiFormDangKy(false);
                HienThiThongBaoOTP(
                    "Mã xác minh đã được gửi tới email đăng ký. Vui lòng kiểm tra hộp thư.",
                    true);
            }
            else
            {
                HienThiFormDangKy(false);
                HienThiThongBaoOTP(
                    string.IsNullOrWhiteSpace(thongBao)
                        ? "Không gửi được mã xác minh. Vui lòng thử lại hoặc liên hệ hỗ trợ."
                        : thongBao,
                    false);
            }
        }

        private void HienThiTrangThaiTuPhien()
        {
            if (CoPhienDangKy())
            {
                bool coMaYeuCau = LayMaYeuCau() != Guid.Empty;

                HienThiFormDangKy(false);
                HienThiThongBaoOTP(
                    coMaYeuCau
                        ? "Tài khoản đang chờ xác minh email. Vui lòng nhập mã OTP hoặc gửi lại mã."
                        : "Vui lòng gửi lại mã xác minh để kích hoạt tài khoản.",
                    coMaYeuCau);
            }
            else
            {
                HienThiFormDangKy(true);
                AnThongBaoOTP();
            }
        }

        private void HienThiFormDangKy(bool hienThiForm)
        {
            pnlDangKyForm.Visible = hienThiForm;
            pnlOTP.Visible = !hienThiForm;
        }

        private bool CoPhienDangKy()
        {
            return LaySoNguyen(KhoaMaTaiKhoan) > 0 &&
                LaySoNguyen(KhoaMaBenhNhan) > 0 &&
                !string.IsNullOrWhiteSpace(Convert.ToString(Session[KhoaEmail]));
        }

        private void LuuPhienChoXacMinh(
            int maTaiKhoan,
            int maBenhNhan,
            string tenDangNhap,
            string email)
        {
            Session[KhoaMaTaiKhoan] = maTaiKhoan;
            Session[KhoaMaBenhNhan] = maBenhNhan;
            Session[KhoaTenDangNhap] = tenDangNhap;
            Session[KhoaEmail] = email;
            Session.Remove(KhoaMaYeuCau);
        }

        private void XoaPhienChoXacMinh()
        {
            Session.Remove(KhoaMaTaiKhoan);
            Session.Remove(KhoaMaBenhNhan);
            Session.Remove(KhoaTenDangNhap);
            Session.Remove(KhoaEmail);
            Session.Remove(KhoaMaYeuCau);
        }

        private int LaySoNguyen(string khoa)
        {
            object giaTri = Session[khoa];
            return giaTri == null ? 0 : Convert.ToInt32(giaTri);
        }

        private Guid LayMaYeuCau()
        {
            return Guid.TryParse(
                Convert.ToString(Session[KhoaMaYeuCau]),
                out Guid maYeuCau)
                ? maYeuCau
                : Guid.Empty;
        }

        private void HienThiThongBao(string noiDung, bool thanhCong)
        {
            lblThongBao.Text = HttpUtility.HtmlEncode(noiDung);
            lblThongBao.CssClass = thanhCong
                ? "register-message success"
                : "register-message error";
        }

        private void HienThiThongBaoOTP(string noiDung, bool thanhCong)
        {
            lblThongBaoOTP.Text = HttpUtility.HtmlEncode(noiDung);
            lblThongBaoOTP.CssClass = thanhCong
                ? "register-message success"
                : "register-message error";
        }

        private void AnThongBaoOTP()
        {
            lblThongBaoOTP.Text = "";
            lblThongBaoOTP.CssClass = "";
        }
    }
}
