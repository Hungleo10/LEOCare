using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;

namespace QLPhongKham.Client
{
    public partial class HoSoCaNhan : TrangBenhNhan
    {
        private BenhNhanBLL benhNhanBLL = new BenhNhanBLL();
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        private readonly OTPBLL otpBLL = new OTPBLL();

        private const string KhoaPhienOTPEmail = "OTPEmail_MaYeuCau";
        private const int SoLanThuMatKhauToiDa = 5;
        private static readonly object KhoaThuMatKhauDoiEmail = new object();

        protected void Page_Load(object sender, EventArgs e)
        {
            lblTenDangNhapBaoMat.Text =
                HttpUtility.HtmlEncode(TaiKhoanDaXacMinh.TenDangNhap ?? "");

            if (!IsPostBack)
            {
                AnThongBaoBaoMat();
                AnThongBaoEmail();
                XoaMatKhauBaoMat();
                XoaMatKhauDoiEmail();
                XoaOTPEmail();
                HienThiHoSo(HoSoBenhNhan);
                TaiTrangThaiEmail();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            pnlBaoMatTaiKhoan.Visible = pnlHoSo.Visible;

            // Không để mật khẩu/OTP đã post lên bị render lại trong HTML.
            XoaMatKhauBaoMat();
            XoaMatKhauDoiEmail();
            XoaOTPEmail();
        }
        private bool HienThiHoSo(BenhNhanDTO bn)
        {
            if (bn == null || bn.MaBenhNhan != HoSoBenhNhan.MaBenhNhan)
            {
                pnlHoSo.Visible = false;
                pnlThongBao.Visible = true;
                lblThongBao.Text =
                    "Không tìm thấy hồ sơ bệnh nhân của tài khoản này.";
                return false;
            }

            pnlThongBao.Visible = false;
            pnlHoSo.Visible = true;

            lblMaBenhNhan.Text = bn.MaBenhNhan.ToString();

            lblTenBenhNhan.Text =
                HttpUtility.HtmlEncode(bn.HoTen);

            lblHoTen.Text =
                HttpUtility.HtmlEncode(bn.HoTen);

            lblNgaySinh.Text = bn.NgaySinh.HasValue
                ? bn.NgaySinh.Value.ToString("dd/MM/yyyy")
                : "Chưa cập nhật";

            lblGioiTinh.Text = HienThiGiaTri(bn.GioiTinh);

            lblSoDienThoai.Text = HienThiGiaTri(bn.SoDienThoai);

            lblEmail.Text = HienThiGiaTri(bn.Email);

            lblDiaChi.Text = HienThiGiaTri(bn.DiaChi);


            // Đổ thông tin bệnh nhân vào form chỉnh sửa
            txtHoTen.Text = bn.HoTen;

            txtNgaySinh.Text = bn.NgaySinh.HasValue
                ? bn.NgaySinh.Value.ToString("yyyy-MM-dd")
                : "";

            string gioiTinh = bn.GioiTinh ?? "";

            if (ddlGioiTinh.Items.FindByValue(gioiTinh) != null)
            {
                ddlGioiTinh.SelectedValue = gioiTinh;
            }
            else
            {
                ddlGioiTinh.SelectedValue = "";
            }

            txtSoDienThoai.Text = bn.SoDienThoai ?? "";

            txtEmail.Text = bn.Email ?? "";

            txtDiaChi.Text = bn.DiaChi ?? "";
            return true;
        }

        private string HienThiGiaTri(string giaTri)
        {
            return string.IsNullOrWhiteSpace(giaTri)
                ? "Chưa cập nhật"
                : HttpUtility.HtmlEncode(giaTri);
        }

        protected void btnLuuHoSo_Click(object sender, EventArgs e)
        {
            int maTaiKhoan = TaiKhoanDaXacMinh.MaTaiKhoan;

            // Kiểm tra họ tên
            string hoTen = txtHoTen.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                HienThiThongBao("Vui lòng nhập họ và tên.", false);
                MoLaiFormChinhSua();
                return;
            }

            // Kiểm tra ngày sinh
            DateTime ngaySinh;
            DateTime? ngaySinhHopLe = null;

            if (!string.IsNullOrWhiteSpace(txtNgaySinh.Text))
            {
                if (!DateTime.TryParseExact(
                    txtNgaySinh.Text,
                    "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out ngaySinh))
                {
                    HienThiThongBao("Ngày sinh không hợp lệ.", false);
                    MoLaiFormChinhSua();
                    return;
                }

                ngaySinhHopLe = ngaySinh;
            }

            // Tạo đối tượng bệnh nhân
            BenhNhanDTO bn = new BenhNhanDTO
            {
                HoTen = hoTen,
                NgaySinh = ngaySinhHopLe,
                GioiTinh = ddlGioiTinh.SelectedValue,
                SoDienThoai = txtSoDienThoai.Text.Trim(),
                Email = HoSoBenhNhan.Email ?? "",
                DiaChi = txtDiaChi.Text.Trim()
            };

            bool daLuuHoSo = false;
            try
            {
                // Gọi BLL để kiểm tra và cập nhật
                daLuuHoSo = benhNhanBLL.CapNhatHoSoCaNhan(
                    maTaiKhoan, HoSoBenhNhan.MaBenhNhan, bn);

                if (daLuuHoSo)
                {
                    // Tải lại thông tin mới từ SQL Server
                    BenhNhanDTO hoSoMoi = benhNhanBLL.TraCuuHoSoBaoMat(maTaiKhoan, out _);
                    if (HienThiHoSo(hoSoMoi))
                    {
                        HienThiThongBao("Cập nhật hồ sơ cá nhân thành công!", true);
                    }
                    else
                    {
                        HienThiThongBao("Đã lưu hồ sơ nhưng chưa thể tải lại dữ liệu.", false);
                    }
                }
                else
                {
                    HienThiThongBao(
                        "Cập nhật thất bại. Vui lòng kiểm tra lại thông tin.",
                        false
                    );

                    MoLaiFormChinhSua();
                }
            }
            catch (UnauthorizedAccessException) when (!daLuuHoSo)
            {
                pnlHoSo.Visible = false;
                HienThiThongBao("Bạn không còn quyền cập nhật hồ sơ này.", false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi cập nhật hồ sơ bệnh nhân: {0}", ex.GetType().Name);
                if (daLuuHoSo)
                {
                    pnlHoSo.Visible = false;
                    HienThiThongBao("Đã lưu hồ sơ nhưng chưa thể tải lại dữ liệu.", false);
                    return;
                }

                HienThiThongBao(
                    "Không thể xác nhận kết quả cập nhật. Vui lòng tải lại hồ sơ để kiểm tra.",
                    false
                );
            }
        }


        protected void btnDoiMatKhauBaoMat_Click(object sender, EventArgs e)
        {
            AnThongBaoBaoMat();

            try
            {
                // PhienBanPhien lấy từ phiên đã xác thực; BLL đối chiếu lại với DB.
                bool ketQua = taiKhoanBLL.DoiMatKhauTuXacNhan(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    PhienDangNhap.BenhNhan,
                    TaiKhoanDaXacMinh.PhienBanPhien,
                    txtMatKhauCuBaoMat.Text,
                    txtMatKhauMoiBaoMat.Text,
                    txtXacNhanMatKhauBaoMat.Text,
                    out string thongBao);

                XoaMatKhauBaoMat();

                if (!ketQua)
                {
                    HienThiThongBaoBaoMat(thongBao, false);
                    MoLaiFormDoiMatKhau();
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
                    "DoiMatKhauBenhNhanThanhCong",
                    script,
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi đổi mật khẩu bệnh nhân: {0}",
                    ex.GetType().Name);

                XoaMatKhauBaoMat();

                HienThiThongBaoBaoMat(
                    "Không thể hoàn tất yêu cầu. " +
                    "Vui lòng thử lại hoặc đăng nhập lại.",
                    false);

                MoLaiFormDoiMatKhau();
            }
        }

        private void HienThiThongBaoBaoMat(string noiDung, bool thanhCong)
        {
            pnlThongBaoBaoMat.Visible = true;
            lblThongBaoBaoMat.Text = HttpUtility.HtmlEncode(noiDung);
            pnlThongBaoBaoMat.CssClass = thanhCong
                ? "security-alert security-alert-success"
                : "security-alert security-alert-error";
        }

        private void AnThongBaoBaoMat()
        {
            pnlThongBaoBaoMat.Visible = false;
            lblThongBaoBaoMat.Text = "";
        }

        private void XoaMatKhauBaoMat()
        {
            txtMatKhauCuBaoMat.Text = "";
            txtMatKhauMoiBaoMat.Text = "";
            txtXacNhanMatKhauBaoMat.Text = "";
        }

        private void MoLaiFormDoiMatKhau()
        {
            ScriptManager.RegisterStartupScript(
                updDoiMatKhau,
                updDoiMatKhau.GetType(),
                "MoFormDoiMatKhau",
                "moFormDoiMatKhau();",
                true);
        }

        private void TaiTrangThaiEmail()
        {
            try
            {
                if (!otpBLL.LayTrangThaiEmail(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    out string email,
                    out string emailDaXacMinh,
                    out DateTime? thoiDiemXacMinh))
                {
                    lblEmailHienTai.Text = "Không tải được";
                    lblEmailTrangThai.Text = "Chưa xác minh";
                    lblEmailTrangThai.CssClass =
                        "email-status-badge email-status-unverified";
                    lblEmailXacMinhLuc.Text = "Chưa xác minh";
                    btnGuiOTPEmail.Visible = false;
                    return;
                }

                bool coEmail = !string.IsNullOrWhiteSpace(email);
                bool daXacMinh = coEmail &&
                    !string.IsNullOrWhiteSpace(emailDaXacMinh) &&
                    string.Equals(
                        emailDaXacMinh,
                        email,
                        StringComparison.OrdinalIgnoreCase);

                lblEmailHienTai.Text = coEmail
                    ? HttpUtility.HtmlEncode(email)
                    : "Chưa cập nhật";

                lblEmailTrangThai.Text = !coEmail
                    ? "Chưa có email"
                    : daXacMinh ? "Đã xác minh" : "Chưa xác minh";

                lblEmailTrangThai.CssClass = daXacMinh
                    ? "email-status-badge email-status-verified"
                    : "email-status-badge email-status-unverified";

                lblEmailXacMinhLuc.Text = daXacMinh && thoiDiemXacMinh.HasValue
                    ? thoiDiemXacMinh.Value.ToString("dd/MM/yyyy HH:mm")
                    : "Chưa xác minh";

                btnGuiOTPEmail.Visible = coEmail && !daXacMinh;

                if (daXacMinh || !coEmail)
                    pnlOTPEmail.Visible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi tải trạng thái email: {0}", ex.GetType().Name);

                lblEmailHienTai.Text = "Không tải được";
                lblEmailTrangThai.Text = "Chưa xác minh";
                lblEmailTrangThai.CssClass =
                    "email-status-badge email-status-unverified";
                lblEmailXacMinhLuc.Text = "Chưa xác minh";
                btnGuiOTPEmail.Visible = false;
            }
        }

        private void GuiOTPEmail()
        {
            AnThongBaoEmail();

            try
            {
                if (!otpBLL.LayTrangThaiEmail(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    out string email,
                    out string emailDaXacMinh,
                    out _))
                {
                    HienThiThongBaoEmail(
                        "Không thể gửi mã lúc này. Vui lòng thử lại sau.",
                        false);
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    HienThiThongBaoEmail(
                        "Vui lòng cập nhật email trước khi xác minh.",
                        false);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(emailDaXacMinh) &&
                    string.Equals(
                        emailDaXacMinh,
                        email,
                        StringComparison.OrdinalIgnoreCase))
                {
                    TaiTrangThaiEmail();
                    HienThiThongBaoEmail(
                        "Email này đã được xác minh.",
                        true);
                    return;
                }

                OTPDTO otp;
                string thongBao;

                bool ketQua = otpBLL.GuiOTPXacMinhEmail(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    HoSoBenhNhan.MaBenhNhan,
                    TaiKhoanDaXacMinh.TenDangNhap,
                    email,
                    Request.UserHostAddress,
                    TaiKhoanDaXacMinh.PhienBanPhien,
                    out otp,
                    out thongBao);

                if (!ketQua || otp == null)
                {
                    HienThiThongBaoEmail(
                        string.IsNullOrWhiteSpace(thongBao)
                            ? "Không gửi được email xác minh. Vui lòng thử lại sau."
                            : thongBao,
                        false);
                    return;
                }

                Session[KhoaPhienOTPEmail] = otp.MaYeuCau.ToString("N");

                pnlDoiEmail.Visible = false;
                TaiTrangThaiEmail();
                pnlOTPEmail.Visible = true;

                HienThiThongBaoEmail(
                    "Mã xác minh đã được gửi tới email hiện tại.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi gửi OTP xác minh email: {0}", ex.GetType().Name);

                XoaOTPEmail();
                HienThiThongBaoEmail(
                    "Không thể xác nhận kết quả gửi mã. Vui lòng thử lại sau.",
                    false);
            }
        }

        protected void btnGuiOTPEmail_Click(object sender, EventArgs e)
        {
            GuiOTPEmail();
        }

        protected void btnGuiLaiOTPEmail_Click(object sender, EventArgs e)
        {
            GuiOTPEmail();
        }

        protected void btnXacNhanOTPEmail_Click(object sender, EventArgs e)
        {
            AnThongBaoEmail();

            if (!Page.IsValid)
                return;

            try
            {
                if (!(Session[KhoaPhienOTPEmail] is string maLan) ||
                    !Guid.TryParse(maLan, out Guid maYeuCau))
                {
                    HienThiThongBaoEmail(
                        "Phiên xác minh không còn hiệu lực. Vui lòng gửi lại mã.",
                        false);
                    return;
                }

                if (!otpBLL.LayTrangThaiEmail(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    out string email,
                    out _,
                    out _))
                {
                    HienThiThongBaoEmail(
                        "Không thể xác minh email lúc này. Vui lòng thử lại sau.",
                        false);
                    return;
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    HienThiThongBaoEmail(
                        "Không tìm thấy email cần xác minh.",
                        false);
                    return;
                }

                OTPDTO otp;

                bool ketQua = otpBLL.XacNhanOTPChoBenhNhan(
                    maYeuCau,
                    txtOTPEmail.Text,
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    HoSoBenhNhan.MaBenhNhan,
                    email,
                    out otp,
                    out string thongBao);

                XoaOTPEmail();

                if (!ketQua)
                {
                    HienThiThongBaoEmail(
                        string.IsNullOrWhiteSpace(thongBao)
                            ? "Mã OTP không hợp lệ hoặc đã hết hiệu lực."
                            : thongBao,
                        false);
                    return;
                }

                Session.Remove(KhoaPhienOTPEmail);
                pnlOTPEmail.Visible = false;
                TaiTrangThaiEmail();

                HienThiThongBaoEmail(
                    "Email đã được xác minh thành công.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi xác nhận OTP email: {0}", ex.GetType().Name);

                XoaOTPEmail();
                HienThiThongBaoEmail(
                    "Không thể xác nhận kết quả xác minh. Vui lòng thử lại sau.",
                    false);
            }
        }

        protected void btnMoDoiEmail_Click(object sender, EventArgs e)
        {
            AnThongBaoEmail();
            pnlDoiEmail.Visible = true;
            txtEmailMoi.Text = "";
            XoaMatKhauDoiEmail();
        }

        protected void btnHuyDoiEmail_Click(object sender, EventArgs e)
        {
            AnThongBaoEmail();
            pnlDoiEmail.Visible = false;
            txtEmailMoi.Text = "";
            XoaMatKhauDoiEmail();
        }

        protected void btnCapNhatEmail_Click(object sender, EventArgs e)
        {
            AnThongBaoEmail();

            if (!Page.IsValid)
                return;

            int maTaiKhoan = TaiKhoanDaXacMinh.MaTaiKhoan;

            if (DangBiKhoaDoiEmail(maTaiKhoan))
            {
                HienThiThongBaoEmail(
                    "Bạn đã nhập sai mật khẩu quá nhiều lần. " +
                    "Vui lòng thử lại sau 15 phút.",
                    false);
                return;
            }

            try
            {
                if (!otpBLL.LayTrangThaiEmail(
                    maTaiKhoan,
                    out string emailCu,
                    out _,
                    out _))
                {
                    HienThiThongBaoEmail(
                        "Không thể tải email hiện tại. Vui lòng thử lại.",
                        false);
                    return;
                }

                string thongBao;

                bool ketQua = benhNhanBLL.DoiEmailCaNhan(
                    maTaiKhoan,
                    HoSoBenhNhan.MaBenhNhan,
                    emailCu,
                    txtEmailMoi.Text.Trim(),
                    txtMatKhauDoiEmail.Text,
                    TaiKhoanDaXacMinh.PhienBanPhien,
                    out thongBao);

                XoaMatKhauDoiEmail();

                if (!ketQua)
                {
                    // Chỉ đếm khi sai mật khẩu hiện tại; lỗi dữ liệu khác
                    // không được làm khóa thao tác đổi email.
                    if (string.Equals(
                        thongBao,
                        "Mật khẩu hiện tại không chính xác.",
                        StringComparison.Ordinal))
                    {
                        GhiNhanSaiMatKhauDoiEmail(maTaiKhoan);
                    }

                    HienThiThongBaoEmail(
                        string.IsNullOrWhiteSpace(thongBao)
                            ? "Không thể đổi email. Vui lòng kiểm tra lại thông tin."
                            : thongBao,
                        false);
                    return;
                }

                XoaDemSaiMatKhauDoiEmail(maTaiKhoan);
                Session.Remove(KhoaPhienOTPEmail);

                pnlOTPEmail.Visible = false;
                pnlDoiEmail.Visible = false;
                txtEmailMoi.Text = "";

                BenhNhanDTO hoSoMoi = benhNhanBLL.TraCuuHoSoBaoMat(
                    maTaiKhoan,
                    out _);

                if (hoSoMoi != null)
                    HienThiHoSo(hoSoMoi);

                updHoSo.Update();
                TaiTrangThaiEmail();

                HienThiThongBaoEmail(
                    "Đổi email thành công. Vui lòng gửi mã xác minh cho email mới.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi đổi email bệnh nhân: {0}", ex.GetType().Name);

                XoaMatKhauDoiEmail();

                HienThiThongBaoEmail(
                    "Không thể xác nhận kết quả đổi email. Vui lòng thử lại sau " +
                    "hoặc liên hệ hỗ trợ.",
                    false);
            }
        }

        private bool DangBiKhoaDoiEmail(int maTaiKhoan)
        {
            lock (KhoaThuMatKhauDoiEmail)
            {
                object giaTri = HttpRuntime.Cache[TaoKhoaThuMatKhau(maTaiKhoan)];
                int soLan = giaTri is int ? (int)giaTri : 0;

                return soLan >= SoLanThuMatKhauToiDa;
            }
        }

        private void GhiNhanSaiMatKhauDoiEmail(int maTaiKhoan)
        {
            lock (KhoaThuMatKhauDoiEmail)
            {
                string khoa = TaoKhoaThuMatKhau(maTaiKhoan);
                object giaTri = HttpRuntime.Cache[khoa];
                int soLan = giaTri is int ? (int)giaTri + 1 : 1;

                HttpRuntime.Cache.Insert(
                    khoa,
                    soLan,
                    null,
                    DateTime.UtcNow.AddMinutes(15),
                    System.Web.Caching.Cache.NoSlidingExpiration);
            }
        }

        private void XoaDemSaiMatKhauDoiEmail(int maTaiKhoan)
        {
            lock (KhoaThuMatKhauDoiEmail)
            {
                HttpRuntime.Cache.Remove(TaoKhoaThuMatKhau(maTaiKhoan));
            }
        }

        private static string TaoKhoaThuMatKhau(int maTaiKhoan)
        {
            return "LEOCare.DoiEmail.PwdFail." + maTaiKhoan.ToString();
        }

        private void HienThiThongBaoEmail(string noiDung, bool thanhCong)
        {
            pnlThongBaoEmail.Visible = true;
            lblThongBaoEmail.Text = HttpUtility.HtmlEncode(noiDung);
            pnlThongBaoEmail.CssClass = thanhCong
                ? "email-recovery-alert email-recovery-alert-success"
                : "email-recovery-alert";
        }

        private void AnThongBaoEmail()
        {
            pnlThongBaoEmail.Visible = false;
            lblThongBaoEmail.Text = "";
        }

        private void XoaOTPEmail()
        {
            txtOTPEmail.Text = "";
        }

        private void XoaMatKhauDoiEmail()
        {
            txtMatKhauDoiEmail.Text = "";
        }

        private void HienThiThongBao(string noiDung, bool thanhCong)
        {
            pnlThongBao.Visible = true;
            lblThongBao.Text = HttpUtility.HtmlEncode(noiDung);

            pnlThongBao.CssClass = thanhCong
                ? "profile-alert profile-alert-success"
                : "profile-alert";
        }

        private void MoLaiFormChinhSua()
        {
            ScriptManager.RegisterStartupScript(
                updHoSo,
                updHoSo.GetType(),
                "MoFormChinhSua",
                "moFormChinhSua();",
                true
            );
        }

    }
}
