using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace QLPhongKham.BacSi
{
    public partial class HoSoCaNhan : TrangBacSi
    {
        private BacSiBLL bacSiBLL = new BacSiBLL();
        private readonly OTPBLL otpBLL = new OTPBLL();

        private const string KhoaOTPEmailBacSi = "OTPEmailBacSi_MaYeuCau";

        private const int SoLanThuMatKhauToiDa = 5;
        private static readonly object KhoaThuMatKhauDoiEmail = new object();

        private const string AnhMacDinh =
            "~/img/Doctor_Pic/default-doctor.png";

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                TaiHoSoCaNhan();
                TaiTrangThaiEmail();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            txtOTPEmail.Text = "";
            txtMatKhauDoiEmail.Text = "";
        }

        // ==========================================
        // TẢI HỒ SƠ CÁ NHÂN
        // ==========================================

        private bool TaiHoSoCaNhan(bool taiLaiSauKhiLuu = false)
        {
            if (taiLaiSauKhiLuu)
            {
                // Không render lại giá trị cũ từ ViewState nếu không đọc được hồ sơ mới.
                txtSoDienThoai.Text = "";
                txtEmail.Text = "";
                txtGioiThieu.Text = "";
                imgAnhDaiDien.ImageUrl = AnhMacDinh;
            }

            try
            {
                BacSiDTO bs = taiLaiSauKhiLuu
                    ? bacSiBLL.TraCuuHoSoBaoMat(TaiKhoanDaXacMinh.MaTaiKhoan, out _)
                    : HoSoBacSi;

                if (bs == null || bs.MaBacSi != HoSoBacSi.MaBacSi)
                {
                    HienThiThongBao(
                        "Không tìm thấy hồ sơ bác sĩ.", false);

                    btnLuuThayDoi.Enabled = false;

                    return false;
                }

                // Lấy tên chuyên khoa

                var chuyenKhoa = bacSiBLL
                    .LayDanhSachChuyenKhoa()
                    .FirstOrDefault(
                        ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa);

                string tenChuyenKhoa = chuyenKhoa != null
                    ? chuyenKhoa.TenChuyenKhoa
                    : "Chưa cập nhật";

                // ==================================
                // THÔNG TIN NHẬN DIỆN
                // ==================================

                lblTenBacSi.Text =
                    HienThiNoiDung(bs.HoTen);

                lblTenChuyenKhoa.Text =
                    HienThiNoiDung(tenChuyenKhoa);

                lblHocViTomTat.Text =
                    HienThiNoiDung(bs.HocVi);

                lblKinhNghiemTomTat.Text =
                    bs.SoNamKinhNghiem.HasValue
                    ? bs.SoNamKinhNghiem.Value + " năm kinh nghiệm"
                    : "Chưa cập nhật kinh nghiệm";

                imgAnhDaiDien.ImageUrl =
                    LayDuongDanAnh(bs.AnhDaiDien);

                // ==================================
                // THÔNG TIN CÁ NHÂN
                // ==================================

                lblMaBacSi.Text =
                    bs.MaBacSi.ToString();

                lblHoTen.Text =
                    HienThiNoiDung(bs.HoTen);

                lblNgaySinh.Text =
                    bs.NgaySinh.HasValue
                    ? bs.NgaySinh.Value.ToString("dd/MM/yyyy")
                    : "Chưa cập nhật";

                lblGioiTinh.Text =
                    HienThiNoiDung(bs.GioiTinh);

                txtSoDienThoai.Text =
                    bs.SoDienThoai ?? "";

                txtEmail.Text =
                    bs.Email ?? "";

                // ==================================
                // THÔNG TIN CHUYÊN MÔN
                // ==================================

                lblChuyenKhoa.Text =
                    HienThiNoiDung(tenChuyenKhoa);

                lblHocVi.Text =
                    HienThiNoiDung(bs.HocVi);

                lblSoNamKinhNghiem.Text =
                    bs.SoNamKinhNghiem.HasValue
                    ? bs.SoNamKinhNghiem.Value + " năm"
                    : "Chưa cập nhật";

                lblQuaTrinhCongTac.Text =
                    HienThiNoiDung(bs.QuaTrinhCongTac);

                txtGioiThieu.Text =
                    bs.GioiThieu ?? "";

                btnLuuThayDoi.Enabled = true;

                return true;
            }
            catch (Exception)
            {
                btnLuuThayDoi.Enabled = false;

                HienThiThongBao(
                    "Không thể tải hồ sơ cá nhân. Vui lòng thử lại.",
                    false);

                return false;
            }
        }

        // ==========================================
        // XỬ LÝ NỘI DUNG HIỂN THỊ
        // ==========================================

        private string HienThiNoiDung(string noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                return "Chưa cập nhật";
            }

            return HttpUtility.HtmlEncode(noiDung.Trim());
        }

        // ==========================================
        // XỬ LÝ ĐƯỜNG DẪN ẢNH ĐẠI DIỆN
        // ==========================================

        private string LayDuongDanAnh(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan))
            {
                return AnhMacDinh;
            }

            duongDan = duongDan.Trim();

            // Chuẩn hóa đường dẫn tương đối

            if (duongDan.StartsWith("img/",
                StringComparison.OrdinalIgnoreCase))
            {
                duongDan = "~/" + duongDan;
            }
            else if (duongDan.StartsWith("/img/",
                StringComparison.OrdinalIgnoreCase))
            {
                duongDan = "~" + duongDan;
            }

            // Chỉ sử dụng ảnh trong thư mục bác sĩ

            if ((!duongDan.StartsWith(
                "~/img/Doctor_Pic/",
                StringComparison.OrdinalIgnoreCase) &&
                !duongDan.StartsWith(
                    "~/img/Doctor_Picture/",
                    StringComparison.OrdinalIgnoreCase)) ||
                duongDan.Contains("..") ||
                duongDan.Contains("\\") ||
                duongDan.Contains("%") ||
                duongDan.Contains("?") ||
                duongDan.Contains("#"))
            {
                return AnhMacDinh;
            }

            try
            {
                string duongDanVatLy =
                    Server.MapPath(duongDan);

                if (System.IO.File.Exists(duongDanVatLy))
                {
                    return duongDan;
                }
            }
            catch (Exception)
            {
                return AnhMacDinh;
            }

            return AnhMacDinh;
        }

        // ==========================================
        // LƯU THAY ĐỔI HỒ SƠ
        // ==========================================

        protected void btnLuuThayDoi_Click(
            object sender, EventArgs e)
        {
            AnThongBao();

            if (!Page.IsValid)
            {
                return;
            }

            BacSiDTO bs = new BacSiDTO
            {
                SoDienThoai =
                    txtSoDienThoai.Text.Trim(),

                // Email được đổi qua luồng "Email khôi phục" có mật khẩu.
                Email = "",

                GioiThieu =
                    txtGioiThieu.Text.Trim()
            };

            try
            {
                bool ketQua =
                    bacSiBLL.CapNhatHoSoCaNhan(
                        TaiKhoanDaXacMinh.MaTaiKhoan, HoSoBacSi.MaBacSi, bs);

                if (!ketQua)
                {
                    HienThiThongBao(
                        "Không thể cập nhật hồ sơ. " +
                        "Vui lòng kiểm tra số điện thoại " +
                        "và nội dung giới thiệu.",
                        false);

                    return;
                }

                if (TaiHoSoCaNhan(taiLaiSauKhiLuu: true))
                {
                    HienThiThongBao(
                        "Cập nhật hồ sơ cá nhân thành công!",
                        true);
                }
                else
                {
                    HienThiThongBao(
                        "Đã lưu hồ sơ nhưng chưa thể tải lại dữ liệu.",
                        false);
                }
            }
            catch (UnauthorizedAccessException)
            {
                btnLuuThayDoi.Enabled = false;
                btnCapNhatAnh.Enabled = false;
                HienThiThongBao("Bạn không còn quyền cập nhật hồ sơ này.", false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi cập nhật hồ sơ bác sĩ: {0}", ex.GetType().Name);
                HienThiThongBao(
                    "Không thể xác nhận kết quả cập nhật. Vui lòng tải lại hồ sơ để kiểm tra.",
                    false);
            }
        }

        // ==========================================
        // EMAIL KHÔI PHỤC / XÁC MINH
        // ==========================================

        private void TaiTrangThaiEmail()
        {
            try
            {
                if (!otpBLL.LayTrangThaiEmailBacSi(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    out string email,
                    out string emailDaXacMinh,
                    out DateTime? thoiDiemXacMinh))
                {
                    lblEmailHienTai.Text = "Không tải được";
                    lblEmailTrangThai.Text = "Chưa xác minh";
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

                txtEmail.Text = email ?? "";
                lblEmailHienTai.Text = coEmail
                    ? HttpUtility.HtmlEncode(email)
                    : "Chưa cập nhật";

                lblEmailTrangThai.Text = !coEmail
                    ? "Chưa có email"
                    : daXacMinh ? "Đã xác minh" : "Chưa xác minh";

                lblEmailTrangThai.Style["background"] = daXacMinh
                    ? "#eaf8f1"
                    : "#fff7ed";
                lblEmailTrangThai.Style["color"] = daXacMinh
                    ? "#16734d"
                    : "#b45309";

                lblEmailXacMinhLuc.Text = daXacMinh && thoiDiemXacMinh.HasValue
                    ? thoiDiemXacMinh.Value.ToString("dd/MM/yyyy HH:mm")
                    : "Chưa xác minh";

                btnGuiOTPEmail.Visible = coEmail && !daXacMinh;

                if (daXacMinh || !coEmail)
                    pnlOTPEmail.Visible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi tải trạng thái email bác sĩ: {0}", ex.GetType().Name);

                lblEmailHienTai.Text = "Không tải được";
                lblEmailTrangThai.Text = "Chưa xác minh";
                lblEmailXacMinhLuc.Text = "Chưa xác minh";
                btnGuiOTPEmail.Visible = false;
            }
        }

        private void GuiOTPEmail()
        {
            AnThongBaoEmail();

            try
            {
                if (!otpBLL.LayTrangThaiEmailBacSi(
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
                    HienThiThongBaoEmail("Email này đã được xác minh.", true);
                    return;
                }

                OTPDTO otp;

                bool ketQua = otpBLL.GuiOTPXacMinhEmailBacSi(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    HoSoBacSi.MaBacSi,
                    TaiKhoanDaXacMinh.TenDangNhap,
                    email,
                    Request.UserHostAddress,
                    TaiKhoanDaXacMinh.PhienBanPhien,
                    out otp,
                    out string thongBao);

                if (!ketQua || otp == null)
                {
                    HienThiThongBaoEmail(
                        string.IsNullOrWhiteSpace(thongBao)
                            ? "Không gửi được email xác minh. Vui lòng thử lại sau."
                            : thongBao,
                        false);
                    return;
                }

                Session[KhoaOTPEmailBacSi] = otp.MaYeuCau.ToString("N");

                pnlDoiEmail.Visible = false;
                TaiTrangThaiEmail();
                pnlOTPEmail.Visible = true;

                HienThiThongBaoEmail(
                    "Mã xác minh đã được gửi tới email hiện tại.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi gửi OTP xác minh email bác sĩ: {0}", ex.GetType().Name);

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
                if (!(Session[KhoaOTPEmailBacSi] is string maLan) ||
                    !Guid.TryParse(maLan, out Guid maYeuCau))
                {
                    HienThiThongBaoEmail(
                        "Phiên xác minh không còn hiệu lực. Vui lòng gửi lại mã.",
                        false);
                    return;
                }

                if (!otpBLL.LayTrangThaiEmailBacSi(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    out string email,
                    out _,
                    out _) ||
                    string.IsNullOrWhiteSpace(email))
                {
                    HienThiThongBaoEmail(
                        "Không tìm thấy email cần xác minh.",
                        false);
                    return;
                }

                bool ketQua = otpBLL.XacNhanOTPChoBacSi(
                    maYeuCau,
                    txtOTPEmail.Text,
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    HoSoBacSi.MaBacSi,
                    email,
                    out _,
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

                Session.Remove(KhoaOTPEmailBacSi);
                pnlOTPEmail.Visible = false;
                TaiTrangThaiEmail();

                HienThiThongBaoEmail("Email đã được xác minh thành công.", true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi xác nhận OTP email bác sĩ: {0}", ex.GetType().Name);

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

            int maTaiKhoanHienTai = TaiKhoanDaXacMinh.MaTaiKhoan;

            if (DangBiKhoaDoiEmail(maTaiKhoanHienTai))
            {
                HienThiThongBaoEmail(
                    "Bạn đã nhập sai mật khẩu quá nhiều lần. " +
                    "Vui lòng thử lại sau 15 phút.",
                    false);
                return;
            }

            try
            {
                if (!otpBLL.LayTrangThaiEmailBacSi(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    out string emailCu,
                    out _,
                    out _))
                {
                    HienThiThongBaoEmail(
                        "Không thể tải email hiện tại. Vui lòng thử lại.",
                        false);
                    return;
                }

                bool ketQua = bacSiBLL.DoiEmailCaNhan(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    HoSoBacSi.MaBacSi,
                    emailCu,
                    txtEmailMoi.Text.Trim(),
                    txtMatKhauDoiEmail.Text,
                    TaiKhoanDaXacMinh.PhienBanPhien,
                    out string thongBao);

                XoaMatKhauDoiEmail();

                if (!ketQua)
                {
                    if (string.Equals(
                        thongBao,
                        "Mật khẩu hiện tại không chính xác.",
                        StringComparison.Ordinal))
                    {
                        GhiNhanSaiMatKhauDoiEmail(maTaiKhoanHienTai);
                    }

                    HienThiThongBaoEmail(
                        string.IsNullOrWhiteSpace(thongBao)
                            ? "Không thể đổi email. Vui lòng kiểm tra lại thông tin."
                            : thongBao,
                        false);
                    return;
                }

                XoaDemSaiMatKhauDoiEmail(maTaiKhoanHienTai);
                Session.Remove(KhoaOTPEmailBacSi);
                pnlOTPEmail.Visible = false;
                pnlDoiEmail.Visible = false;
                txtEmailMoi.Text = "";

                TaiHoSoCaNhan(taiLaiSauKhiLuu: true);
                TaiTrangThaiEmail();

                HienThiThongBaoEmail(
                    "Đổi email thành công. Vui lòng gửi mã xác minh cho email mới.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi đổi email bác sĩ: {0}", ex.GetType().Name);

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
                object giaTri = HttpRuntime.Cache[TaoKhoaThuMatKhauDoiEmail(maTaiKhoan)];
                int soLan = giaTri is int ? (int)giaTri : 0;
                return soLan >= SoLanThuMatKhauToiDa;
            }
        }

        private void GhiNhanSaiMatKhauDoiEmail(int maTaiKhoan)
        {
            lock (KhoaThuMatKhauDoiEmail)
            {
                string khoa = TaoKhoaThuMatKhauDoiEmail(maTaiKhoan);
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
                HttpRuntime.Cache.Remove(TaoKhoaThuMatKhauDoiEmail(maTaiKhoan));
            }
        }

        private static string TaoKhoaThuMatKhauDoiEmail(int maTaiKhoan)
        {
            return "LEOCare.DoiEmailBacSi.PwdFail." +
                maTaiKhoan.ToString();
        }

        private void HienThiThongBaoEmail(string noiDung, bool thanhCong)
        {
            pnlThongBaoEmail.Visible = true;
            lblThongBaoEmail.Text = HttpUtility.HtmlEncode(noiDung);
            pnlThongBaoEmail.CssClass = thanhCong
                ? "profile-message profile-message-success"
                : "profile-message profile-message-error";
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

        // ==========================================
        // HỦY THAY ĐỔI
        // ==========================================

        protected void btnHuyThayDoi_Click(
            object sender, EventArgs e)
        {
            AnThongBao();

            if (TaiHoSoCaNhan())
            {
                HienThiThongBao(
                    "Đã khôi phục thông tin hồ sơ đã lưu.",
                    true);
            }
        }

        // ==========================================
        // HIỂN THỊ THÔNG BÁO
        // ==========================================

        private void HienThiThongBao(
            string noiDung, bool thanhCong)
        {
            lblThongBao.Visible = true;

            lblThongBao.Text =
                HttpUtility.HtmlEncode(noiDung);

            lblThongBao.CssClass = thanhCong
                ? "profile-message profile-message-success"
                : "profile-message profile-message-error";
        }

        private void AnThongBao()
        {
            lblThongBao.Visible = false;
            lblThongBao.Text = "";
            lblThongBao.CssClass = "";
        }
        protected void btnCapNhatAnh_Click(
    object sender, EventArgs e)
        {
            AnThongBao();

            // Kiểm tra đã chọn ảnh chưa
            if (!fuAnhDaiDien.HasFile)
            {
                HienThiThongBao(
                    "Vui lòng chọn ảnh đại diện.", false);

                return;
            }

            // Kiểm tra dung lượng tối đa 2 MB
            int dungLuongToiDa = 2 * 1024 * 1024;

            if (fuAnhDaiDien.PostedFile.ContentLength <= 0 ||
                fuAnhDaiDien.PostedFile.ContentLength > dungLuongToiDa)
            {
                HienThiThongBao(
                    "Ảnh đại diện phải có dung lượng tối đa 2 MB.",
                    false);

                return;
            }

            // Kiểm tra phần mở rộng
            string tenTaiLen = fuAnhDaiDien.PostedFile.FileName ?? "";
            bool tenPng = tenTaiLen.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
            if (!tenPng &&
                !tenTaiLen.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
                !tenTaiLen.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                HienThiThongBao(
                    "Chỉ chấp nhận ảnh JPG, JPEG hoặc PNG.",
                    false);

                return;
            }

            string duongDanVatLy = null;
            bool daTaoFileMoi = false;
            bool daBatDauCommit = false;

            try
            {
                // Kiểm tra và đọc nội dung ảnh thực tế
                System.Drawing.Image anhGoc;
                try
                {
                    anhGoc = System.Drawing.Image.FromStream(
                        fuAnhDaiDien.PostedFile.InputStream, false, true);
                }
                catch (ArgumentException)
                {
                    HienThiThongBao("Nội dung file ảnh không hợp lệ.", false);
                    return;
                }

                string duongDanSQL;
                int maBacSi = HoSoBacSi.MaBacSi;
                using (anhGoc)
                {
                    bool laJpeg =
                        anhGoc.RawFormat.Guid ==
                        ImageFormat.Jpeg.Guid;

                    bool laPng =
                        anhGoc.RawFormat.Guid ==
                        ImageFormat.Png.Guid;

                    if (tenPng ? !laPng : !laJpeg)
                    {
                        HienThiThongBao(
                            "Nội dung file ảnh không đúng định dạng.",
                            false);

                        return;
                    }

                    // Giới hạn kích thước ảnh gốc
                    if (anhGoc.Width <= 0 ||
                        anhGoc.Height <= 0 ||
                        anhGoc.Width > 4096 ||
                        anhGoc.Height > 4096)
                    {
                        HienThiThongBao(
                            "Kích thước ảnh không được vượt quá 4096 x 4096 pixel.",
                            false);

                        return;
                    }

                    // Tạo thư mục lưu ảnh nếu chưa tồn tại
                    string thuMuc = Server.MapPath(
                        "~/img/Doctor_Pic/");

                    Directory.CreateDirectory(thuMuc);

                    // Tạo tên file duy nhất
                    string tenFile =
                        "doctor_" +
                        maBacSi.ToString(System.Globalization.CultureInfo.InvariantCulture) + "_" +
                        Guid.NewGuid().ToString("N") +
                        ".jpg";

                    duongDanVatLy = Path.Combine(
                        thuMuc, tenFile);

                    duongDanSQL = "~/img/Doctor_Pic/" + tenFile;

                    // Thu nhỏ ảnh, giữ nguyên tỷ lệ
                    int kichThuocToiDa = 800;

                    double tyLe = Math.Min(
                        1.0,
                        Math.Min(
                            (double)kichThuocToiDa / anhGoc.Width,
                            (double)kichThuocToiDa / anhGoc.Height));

                    int chieuRong = Math.Max(
                        1, (int)(anhGoc.Width * tyLe));

                    int chieuCao = Math.Max(
                        1, (int)(anhGoc.Height * tyLe));

                    // Mã hóa lại ảnh thành JPEG
                    using (Bitmap anhMoi =
                        new Bitmap(chieuRong, chieuCao))
                    {
                        using (Graphics graphics =
                            Graphics.FromImage(anhMoi))
                        {
                            graphics.Clear(Color.White);

                            graphics.InterpolationMode =
                                System.Drawing.Drawing2D
                                .InterpolationMode.HighQualityBicubic;

                            graphics.DrawImage(
                                anhGoc,
                                0,
                                0,
                                chieuRong,
                                chieuCao);
                        }

                        // Không ghi đè file đã tồn tại
                        using (FileStream file = new FileStream(
                            duongDanVatLy,
                            FileMode.CreateNew,
                            FileAccess.Write))
                        {
                            daTaoFileMoi = true;
                            anhMoi.Save(file, ImageFormat.Jpeg);
                        }
                    }
                }

                // Tách lỗi quyền hồ sơ khỏi lỗi quyền ghi file trên máy chủ.
                try
                {
                    if (!bacSiBLL.CapNhatAnhDaiDien(
                        TaiKhoanDaXacMinh.MaTaiKhoan, maBacSi, duongDanSQL, out daBatDauCommit))
                    {
                        HienThiThongBao(
                            "Không lưu được ảnh đại diện cho hồ sơ này.",
                            false);

                        return;
                    }
                }
                catch (UnauthorizedAccessException) when (!daBatDauCommit)
                {
                    btnLuuThayDoi.Enabled = false;
                    btnCapNhatAnh.Enabled = false;
                    HienThiThongBao("Bạn không còn quyền cập nhật ảnh đại diện của hồ sơ này.", false);
                    return;
                }

                // Tải lại hồ sơ sau khi cập nhật
                if (TaiHoSoCaNhan(taiLaiSauKhiLuu: true))
                {
                    HienThiThongBao(
                        "Cập nhật ảnh đại diện thành công!",
                        true);
                }
                else
                {
                    HienThiThongBao(
                        "Đã lưu ảnh nhưng chưa thể tải lại hồ sơ.",
                        false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi cập nhật ảnh bác sĩ: {0}", ex.GetType().Name);

                HienThiThongBao(
                    daBatDauCommit
                        ? "Không thể xác nhận kết quả lưu ảnh. Vui lòng tải lại hồ sơ để kiểm tra."
                        : "Có lỗi khi xử lý hoặc lưu ảnh đại diện.",
                    false);
            }
            finally
            {
                // Chỉ dọn file chính request đã tạo và SQL chưa bắt đầu commit.
                if (daTaoFileMoi && !daBatDauCommit)
                {
                    try
                    {
                        File.Delete(duongDanVatLy);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError(
                            "Lỗi dọn file ảnh: {0}", ex.GetType().Name);
                    }
                }
            }
        }
    }
}
