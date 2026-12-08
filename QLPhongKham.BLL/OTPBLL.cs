using QLPhongKham.DAL;
using QLPhongKham.Models;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web.Hosting;

namespace QLPhongKham.BLL
{
    public class OTPBLL
    {
        private readonly OTPDAL otpDAL = new OTPDAL();
        private readonly EmailBLL emailBLL = new EmailBLL();
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();
        private readonly BacSiDAL bacSiDAL = new BacSiDAL();

        public const string MucDichXacMinhEmail = OTPDAL.MucDichXacMinhEmail;
        public const string MucDichDatLaiMatKhau = OTPDAL.MucDichDatLaiMatKhau;
        public const string MucDichKhoiPhucTenDangNhap = OTPDAL.MucDichKhoiPhucTenDangNhap;

        private static readonly TimeSpan ThoiHanOTP = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan ThoiGianGuiLai = TimeSpan.FromSeconds(60);

        private const int UsernamePerHour = 5;
        private const int UsernamePerDay = 10;
        private const int EmailPerHour = 5;
        private const int EmailPerDay = 10;
        private const int IpPerHour = 10;
        private const int IpPerDay = 30;

        public bool GuiOTPXacMinhEmail(
            int maTaiKhoan,
            int maBenhNhan,
            string tenDangNhap,
            string email,
            string diaChiIP,
            long phienBanPhienPhien,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Không thể gửi mã xác minh. Vui lòng thử lại sau.";

            tenDangNhap = (tenDangNhap ?? "").Trim();
            email = (email ?? "").Trim();

            if (maTaiKhoan <= 0 ||
                maBenhNhan <= 0 ||
                tenDangNhap.Length == 0 ||
                !HopLeEmail(email))
            {
                thongBao = "Không thể gửi mã xác minh. Vui lòng tải lại trang và thử lại.";
                return false;
            }

            if (taiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                email, maTaiKhoan))
            {
                thongBao = "Email này không khả dụng. Vui lòng chọn email khác hoặc liên hệ hỗ trợ.";
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                thongBao = "Hệ thống chưa sẵn sàng gửi mã xác minh. Vui lòng liên hệ hỗ trợ.";
                return false;
            }

            TryDonDepHetHan();

            if (!KiemTraRateLimit(
                khoaHmac,
                tenDangNhap,
                email,
                diaChiIP,
                out bool allowed,
                out _))
            {
                thongBao = "Không thể gửi mã xác minh lúc này. Vui lòng thử lại sau.";
                return false;
            }

            if (!allowed)
            {
                thongBao = "Bạn đã yêu cầu gửi mã quá nhiều lần. Vui lòng thử lại sau.";
                return false;
            }

            string maOTP = TaoOTP();
            byte[] salt = TaoSalt();
            byte[] maBamOTP = TaoHashOTP(khoaHmac, salt, maOTP);

            OTPDTO moi = new OTPDTO
            {
                MaYeuCau = Guid.NewGuid(),
                MaTaiKhoan = maTaiKhoan,
                MaBenhNhan = maBenhNhan,
                MucDich = MucDichXacMinhEmail,
                EmailNhan = email,
                MaBamOTP = maBamOTP,
                SaltOTP = salt
            };

            if (!otpDAL.TaoYeuCauOTP(
                moi,
                ThoiHanOTP,
                ThoiGianGuiLai,
                phienBanPhienPhien,
                out string thongBaoTaoOtp))
            {
                Trace.TraceWarning(
                    "LEOCare OTP: TaoYeuCauOTP=false; ThongBao={0}",
                    thongBaoTaoOtp);

                thongBao = string.IsNullOrWhiteSpace(thongBaoTaoOtp)
                    ? "Không thể tạo mã xác minh lúc này. Vui lòng thử lại sau."
                    : thongBaoTaoOtp;
                return false;
            }

            string thongBaoGui;
            string loiGuiEmail;

            if (!emailBLL.GuiOTP(
                email,
                maOTP,
                MucDichXacMinhEmail,
                out thongBaoGui,
                out loiGuiEmail))
            {
                bool daHuy = otpDAL.HuyYeuCauOTP(moi.MaYeuCau);

                if (daHuy)
                {
                    Trace.TraceWarning(
                        "LEOCare OTP: gui email xac minh that bai, da huy OTP. " +
                        "MaLoi={0}; ThongBao={1}",
                        loiGuiEmail,
                        thongBaoGui);
                }
                else
                {
                    Trace.TraceError(
                        "LEOCare OTP: gui email xac minh that bai, KHONG huy duoc OTP. " +
                        "MaLoi={0}; ThongBao={1}",
                        loiGuiEmail,
                        thongBaoGui);
                }

                thongBao = ThongBaoGuiEmailThatBai(loiGuiEmail);
                return false;
            }

            AnHashSalt(moi);
            otp = moi;
            thongBao = "Mã xác minh đã được gửi tới email hiện tại.";
            return true;
        }

        public bool GuiOTPXacMinhEmailDangKy(
            int maTaiKhoan,
            int maBenhNhan,
            string tenDangNhap,
            string email,
            string diaChiIP,
            out OTPDTO otp,
            out string thongBao,
            bool tiepTucDangKy = false)
        {
            otp = null;
            thongBao = "Không thể gửi mã xác minh. Vui lòng thử lại sau.";

            tenDangNhap = (tenDangNhap ?? "").Trim();
            email = (email ?? "").Trim();

            if (maTaiKhoan <= 0 ||
                maBenhNhan <= 0 ||
                tenDangNhap.Length == 0 ||
                !HopLeEmail(email))
            {
                thongBao = "Không thể gửi mã xác minh. Vui lòng tải lại trang và thử lại.";
                return false;
            }

            if (taiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                email, maTaiKhoan))
            {
                thongBao = "Email này không khả dụng. Vui lòng chọn email khác hoặc liên hệ hỗ trợ.";
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                thongBao = "Hệ thống chưa sẵn sàng gửi mã xác minh. Vui lòng liên hệ hỗ trợ.";
                return false;
            }

            // Với luồng tiếp tục đăng ký, không dọn OTP trước khi kiểm tra
            // grant đăng ký cũ: grant hết hạn vẫn là bằng chứng tài khoản
            // đang chờ kích hoạt và chưa bị Admin can thiệp.
            if (!tiepTucDangKy)
                TryDonDepHetHan();

            if (!KiemTraRateLimit(
                khoaHmac,
                tenDangNhap,
                email,
                diaChiIP,
                out bool allowed,
                out _))
            {
                thongBao = "Không thể gửi mã xác minh lúc này. Vui lòng thử lại sau.";
                return false;
            }

            if (!allowed)
            {
                thongBao = "Bạn đã yêu cầu gửi mã quá nhiều lần. Vui lòng thử lại sau.";
                return false;
            }

            string maOTP = TaoOTP();
            byte[] salt = TaoSalt();
            byte[] maBamOTP = TaoHashOTP(khoaHmac, salt, maOTP);

            OTPDTO moi = new OTPDTO
            {
                MaYeuCau = Guid.NewGuid(),
                MaTaiKhoan = maTaiKhoan,
                VaiTro = "BenhNhan",
                MaBenhNhan = maBenhNhan,
                MaHoSo = maBenhNhan,
                MucDich = MucDichXacMinhEmail,
                TenDangNhap = tenDangNhap,
                EmailNhan = email,
                MaBamOTP = maBamOTP,
                SaltOTP = salt
            };

            string thongBaoTaoOtp;
            bool taoOtp = tiepTucDangKy
                ? otpDAL.TaoYeuCauOTPDangKyTiepTuc(
                    moi, ThoiHanOTP, ThoiGianGuiLai,
                    out thongBaoTaoOtp)
                : otpDAL.TaoYeuCauOTPDangKy(
                    moi, ThoiHanOTP, ThoiGianGuiLai,
                    out thongBaoTaoOtp);

            if (!taoOtp)
            {
                Trace.TraceWarning(
                    "LEOCare OTP: TaoYeuCauOTPDangKy=false; TiepTuc={0}; ThongBao={1}",
                    tiepTucDangKy,
                    thongBaoTaoOtp);

                thongBao = string.IsNullOrWhiteSpace(thongBaoTaoOtp)
                    ? "Không thể tạo mã xác minh lúc này. Vui lòng thử lại sau."
                    : thongBaoTaoOtp;
                return false;
            }

            if (!GuiEmailNen(moi, maOTP))
            {
                otpDAL.HuyYeuCauOTP(moi.MaYeuCau);
                thongBao = "Không thể gửi email xác minh. Vui lòng thử lại sau.";
                return false;
            }

            AnHashSalt(moi);
            otp = moi;
            thongBao = "Mã xác minh đã được gửi tới email đăng ký.";
            return true;
        }

        /// <summary>
        /// Tiếp tục đăng ký khi mất Session: chỉ tìm tài khoản chờ kích hoạt
        /// còn grant OTP đăng ký chưa bị hủy, sau đó gửi lại OTP qua đúng email.
        /// </summary>
        public bool TiepTucDangKyBenhNhan(
            string tenDangNhap,
            string email,
            string diaChiIP,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Nếu thông tin hợp lệ, mã xác minh đã được gửi tới email đăng ký.";

            tenDangNhap = (tenDangNhap ?? "").Trim();
            email = (email ?? "").Trim();

            if (tenDangNhap.Length == 0 || !HopLeEmail(email))
                return false;

            int maTaiKhoan;
            int maBenhNhan;

            if (!taiKhoanDAL.TimDangKyChuaHoanTat(
                tenDangNhap, email, out maTaiKhoan, out maBenhNhan))
            {
                return false;
            }

            return GuiOTPXacMinhEmailDangKy(
                maTaiKhoan,
                maBenhNhan,
                tenDangNhap,
                email,
                diaChiIP,
                out otp,
                out thongBao,
                true);
        }

        public bool XacNhanOTPDangKy(
            Guid maYeuCau,
            string maOTP,
            int maTaiKhoan,
            int maBenhNhan,
            string emailNhan,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            if (maYeuCau == Guid.Empty ||
                maTaiKhoan <= 0 ||
                maBenhNhan <= 0 ||
                string.IsNullOrWhiteSpace(emailNhan))
            {
                return false;
            }

            maOTP = (maOTP ?? "").Trim();
            emailNhan = emailNhan.Trim();

            if (maOTP.Length != 6 ||
                !maOTP.All(c => c >= '0' && c <= '9'))
            {
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                return false;
            }

            OTPDTO hienTai = otpDAL.LayYeuCauOTPKhoiPhuc(
                maYeuCau,
                MucDichXacMinhEmail);

            if (hienTai == null ||
                hienTai.SaltOTP == null ||
                hienTai.SaltOTP.Length != 16 ||
                hienTai.VaiTro != "BenhNhan" ||
                hienTai.MaTaiKhoan != maTaiKhoan ||
                hienTai.MaHoSo != maBenhNhan ||
                !string.Equals(
                    hienTai.EmailNhan,
                    emailNhan,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            byte[] maBamOTPDaTinh = TaoHashOTP(
                khoaHmac,
                hienTai.SaltOTP,
                maOTP);

            bool ketQua = otpDAL.XacThucOTPDangKy(
                maYeuCau,
                MucDichXacMinhEmail,
                maBamOTPDaTinh,
                out otp,
                out thongBao);

            if (ketQua && otp != null)
                AnHashSalt(otp);

            return ketQua;
        }

        public bool GuiOTPDatLaiMatKhau(
            string tenDangNhap,
            string email,
            string diaChiIP,
            out OTPDTO otp,
            out string thongBao)
        {
            // Giữ API cũ nhưng chuyển sang luồng tổng quát BenhNhan/BacSi.
            return GuiOTPKhoiPhucMatKhau(
                tenDangNhap, email, diaChiIP, out otp, out thongBao);
        }

        public bool GuiOTPKhoiPhucMatKhau(
            string tenDangNhap,
            string email,
            string diaChiIP,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Nếu thông tin hợp lệ, mã xác minh đã được gửi.";

            tenDangNhap = (tenDangNhap ?? "").Trim();
            email = (email ?? "").Trim();

            if (tenDangNhap.Length == 0 || !HopLeEmail(email))
                return false;

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                return false;
            }

            TryDonDepHetHan();

            if (!KiemTraRateLimit(
                khoaHmac,
                tenDangNhap,
                email,
                diaChiIP,
                out bool allowed,
                out _))
            {
                return false;
            }

            if (!allowed)
                return false;

            KhoiPhucChuTheDTO chuThe =
                taiKhoanDAL.TimChuTheKhoiPhucTheoTenDangNhapVaEmail(
                    tenDangNhap, email);

            if (chuThe == null || !chuThe.HopLe)
            {
                // Dummy HMAC để giảm lệch thời gian với nhánh hợp lệ.
                TaoHashOTP(khoaHmac, TaoSalt(), "000000");
                return false;
            }

            if (taiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                chuThe.EmailDaXacMinh, chuThe.MaTaiKhoan))
            {
                TaoHashOTP(khoaHmac, TaoSalt(), "000000");
                return false;
            }

            return GuiOTPChoTaiKhoan(
                chuThe,
                MucDichDatLaiMatKhau,
                khoaHmac,
                out otp,
                out thongBao);
        }

        public bool GuiOTPKhoiPhucTenDangNhap(
            string email,
            string diaChiIP,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Nếu thông tin hợp lệ, mã xác minh đã được gửi.";

            email = (email ?? "").Trim();

            if (!HopLeEmail(email))
                return false;

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                return false;
            }

            TryDonDepHetHan();

            if (!KiemTraRateLimitTheoEmailVaIP(
                khoaHmac,
                email,
                diaChiIP,
                out bool allowed,
                out _))
            {
                return false;
            }

            if (!allowed)
                return false;

            KhoiPhucChuTheDTO chuThe =
                taiKhoanDAL.TimChuTheKhoiPhucTheoEmailDuyNhat(email);

            if (chuThe == null || !chuThe.HopLe)
            {
                TaoHashOTP(khoaHmac, TaoSalt(), "000000");
                return false;
            }

            if (taiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                chuThe.EmailDaXacMinh, chuThe.MaTaiKhoan))
            {
                TaoHashOTP(khoaHmac, TaoSalt(), "000000");
                return false;
            }

            return GuiOTPChoTaiKhoan(
                chuThe,
                MucDichKhoiPhucTenDangNhap,
                khoaHmac,
                out otp,
                out thongBao);
        }

        public bool GuiOTPXacMinhEmailBacSi(
            int maTaiKhoan,
            int maBacSi,
            string tenDangNhap,
            string email,
            string diaChiIP,
            long phienBanPhien,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Không thể gửi mã xác minh. Vui lòng thử lại sau.";

            tenDangNhap = (tenDangNhap ?? "").Trim();
            email = (email ?? "").Trim();

            if (maTaiKhoan <= 0 ||
                maBacSi <= 0 ||
                tenDangNhap.Length == 0 ||
                !HopLeEmail(email))
            {
                thongBao = "Không thể gửi mã xác minh. Vui lòng tải lại trang và thử lại.";
                return false;
            }

            if (taiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                email, maTaiKhoan))
            {
                thongBao = "Email này không khả dụng. Vui lòng chọn email khác hoặc liên hệ hỗ trợ.";
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                thongBao = "Hệ thống chưa sẵn sàng gửi mã xác minh. Vui lòng liên hệ hỗ trợ.";
                return false;
            }

            TryDonDepHetHan();

            if (!KiemTraRateLimit(
                khoaHmac,
                tenDangNhap,
                email,
                diaChiIP,
                out bool allowed,
                out _))
            {
                thongBao = "Không thể gửi mã xác minh lúc này. Vui lòng thử lại sau.";
                return false;
            }

            if (!allowed)
            {
                thongBao = "Bạn đã yêu cầu gửi mã quá nhiều lần. Vui lòng thử lại sau.";
                return false;
            }

            string maOTP = TaoOTP();
            byte[] salt = TaoSalt();
            byte[] maBamOTP = TaoHashOTP(khoaHmac, salt, maOTP);

            OTPDTO moi = new OTPDTO
            {
                MaYeuCau = Guid.NewGuid(),
                MaTaiKhoan = maTaiKhoan,
                VaiTro = "BacSi",
                MaBacSi = maBacSi,
                MaHoSo = maBacSi,
                MucDich = MucDichXacMinhEmail,
                TenDangNhap = tenDangNhap,
                EmailNhan = email,
                MaBamOTP = maBamOTP,
                SaltOTP = salt
            };

            if (!otpDAL.TaoYeuCauOTPKhoiPhuc(
                moi,
                ThoiHanOTP,
                ThoiGianGuiLai,
                phienBanPhien,
                out string thongBaoTaoOtp))
            {
                Trace.TraceWarning(
                    "LEOCare OTP: TaoYeuCauOTPKhoiPhuc=false (xac minh email bac si); ThongBao={0}",
                    thongBaoTaoOtp);

                thongBao = string.IsNullOrWhiteSpace(thongBaoTaoOtp)
                    ? "Không thể tạo mã xác minh lúc này. Vui lòng thử lại sau."
                    : thongBaoTaoOtp;
                return false;
            }

            if (!GuiEmailNen(moi, maOTP))
            {
                otpDAL.HuyYeuCauOTP(moi.MaYeuCau);
                thongBao = "Không thể gửi email xác minh. Vui lòng thử lại sau.";
                return false;
            }

            AnHashSalt(moi);
            otp = moi;
            thongBao = "Mã xác minh đã được gửi tới email hiện tại.";
            return true;
        }

        private bool GuiOTPChoTaiKhoan(
            KhoiPhucChuTheDTO chuThe,
            string mucDich,
            byte[] khoaHmac,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Nếu thông tin hợp lệ, mã xác minh đã được gửi.";

            string maOTP = TaoOTP();
            byte[] salt = TaoSalt();
            byte[] maBamOTP = TaoHashOTP(khoaHmac, salt, maOTP);

            OTPDTO moi = new OTPDTO
            {
                MaYeuCau = Guid.NewGuid(),
                MaTaiKhoan = chuThe.MaTaiKhoan,
                VaiTro = chuThe.VaiTro,
                MaHoSo = chuThe.MaHoSo,
                MaBenhNhan = chuThe.VaiTro == "BenhNhan"
                    ? (int?)chuThe.MaHoSo
                    : null,
                MaBacSi = chuThe.VaiTro == "BacSi"
                    ? (int?)chuThe.MaHoSo
                    : null,
                MucDich = mucDich,
                TenDangNhap = chuThe.TenDangNhap,
                EmailNhan = chuThe.EmailDaXacMinh,
                MaBamOTP = maBamOTP,
                SaltOTP = salt
            };

            if (!otpDAL.TaoYeuCauOTPKhoiPhuc(
                moi,
                ThoiHanOTP,
                ThoiGianGuiLai,
                null,
                out string thongBaoTaoOtp))
            {
                Trace.TraceWarning(
                    "LEOCare OTP: TaoYeuCauOTPKhoiPhuc=false; MucDich={0}; ThongBao={1}",
                    mucDich,
                    thongBaoTaoOtp);
                return false;
            }

            if (!GuiEmailNen(moi, maOTP))
            {
                otpDAL.HuyYeuCauOTP(moi.MaYeuCau);
                return false;
            }

            AnHashSalt(moi);
            otp = moi;
            return true;
        }

        private bool GuiEmailNen(OTPDTO otp, string maOTP)
        {
            if (otp == null || string.IsNullOrWhiteSpace(maOTP))
                return false;

            string email = otp.EmailNhan;
            string mucDich = otp.MucDich;
            Guid maYeuCau = otp.MaYeuCau;

            try
            {
                HostingEnvironment.QueueBackgroundWorkItem(_ =>
                {
                    try
                    {
                        string thongBaoGui;
                        string loiGuiEmail;

                        if (!emailBLL.GuiOTP(
                            email,
                            maOTP,
                            mucDich,
                            out thongBaoGui,
                            out loiGuiEmail))
                        {
                            bool daHuy = otpDAL.HuyYeuCauOTP(maYeuCau);

                            if (daHuy)
                            {
                                Trace.TraceWarning(
                                    "LEOCare OTP: gui email nen that bai, da huy OTP. " +
                                    "MaLoi={0}; ThongBao={1}",
                                    loiGuiEmail,
                                    thongBaoGui);
                            }
                            else
                            {
                                Trace.TraceError(
                                    "LEOCare OTP: gui email nen that bai, KHONG huy duoc OTP. " +
                                    "MaLoi={0}; ThongBao={1}",
                                    loiGuiEmail,
                                    thongBaoGui);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        otpDAL.HuyYeuCauOTP(maYeuCau);
                        Trace.TraceError(
                            "LEOCare OTP: loi gui email nen. Loai loi: {0}",
                            ex.GetType().Name);
                    }
                });

                return true;
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "LEOCare OTP: khong xep hang duoc email nen. Loai loi: {0}",
                    ex.GetType().Name);
                return false;
            }
        }

        public bool XacNhanOTPKhoiPhuc(
            Guid maYeuCau,
            string maOTP,
            string mucDich,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            if (maYeuCau == Guid.Empty || !LaMucDichKhoiPhuc(mucDich))
                return false;

            maOTP = (maOTP ?? "").Trim();

            if (maOTP.Length != 6 ||
                !maOTP.All(c => c >= '0' && c <= '9'))
            {
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                return false;
            }

            OTPDTO hienTai = otpDAL.LayYeuCauOTPKhoiPhuc(maYeuCau, mucDich);
            if (hienTai == null ||
                hienTai.SaltOTP == null ||
                hienTai.SaltOTP.Length != 16)
            {
                return false;
            }

            byte[] maBamOTPDaTinh = TaoHashOTP(
                khoaHmac,
                hienTai.SaltOTP,
                maOTP);

            bool ketQua = otpDAL.XacThucOTPKhoiPhuc(
                maYeuCau,
                mucDich,
                maBamOTPDaTinh,
                out otp,
                out thongBao);

            if (ketQua && otp != null)
                AnHashSalt(otp);

            return ketQua;
        }

        public bool XacNhanOTPChoBacSi(
            Guid maYeuCau,
            string maOTP,
            int maTaiKhoan,
            int maBacSi,
            string emailNhan,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            if (maYeuCau == Guid.Empty ||
                maTaiKhoan <= 0 ||
                maBacSi <= 0 ||
                string.IsNullOrWhiteSpace(emailNhan))
            {
                return false;
            }

            maOTP = (maOTP ?? "").Trim();
            emailNhan = emailNhan.Trim();

            if (maOTP.Length != 6 ||
                !maOTP.All(c => c >= '0' && c <= '9'))
            {
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                return false;
            }

            OTPDTO hienTai = otpDAL.LayYeuCauOTPKhoiPhuc(
                maYeuCau,
                MucDichXacMinhEmail);

            if (hienTai == null ||
                hienTai.SaltOTP == null ||
                hienTai.SaltOTP.Length != 16 ||
                hienTai.VaiTro != "BacSi" ||
                hienTai.MaTaiKhoan != maTaiKhoan ||
                hienTai.MaHoSo != maBacSi ||
                !string.Equals(
                    hienTai.EmailNhan,
                    emailNhan,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            byte[] maBamOTPDaTinh = TaoHashOTP(
                khoaHmac,
                hienTai.SaltOTP,
                maOTP);

            bool ketQua = otpDAL.XacThucOTPKhoiPhuc(
                maYeuCau,
                MucDichXacMinhEmail,
                maBamOTPDaTinh,
                out otp,
                out thongBao);

            if (ketQua && otp != null)
                AnHashSalt(otp);

            return ketQua;
        }

        public bool LayTrangThaiEmailBacSi(
            int maTaiKhoan,
            out string email,
            out string emailDaXacMinh,
            out DateTime? emailXacMinhLuc)
        {
            return bacSiDAL.LayTrangThaiEmail(
                maTaiKhoan,
                out email,
                out emailDaXacMinh,
                out emailXacMinhLuc);
        }

        private bool KiemTraRateLimitTheoEmailVaIP(
            byte[] khoaHmac,
            string email,
            string diaChiIP,
            out bool allowed,
            out string thongBao)
        {
            byte[] emailHash = TaoHashKhoa(khoaHmac, "Email", email);
            byte[] ipHash = TaoHashKhoa(
                khoaHmac,
                "IP",
                string.IsNullOrWhiteSpace(diaChiIP) ? "unknown" : diaChiIP);

            return otpDAL.KiemTraVaTangRateLimitTheoEmailVaIP(
                emailHash,
                ipHash,
                DateTime.UtcNow,
                EmailPerHour,
                EmailPerDay,
                IpPerHour,
                IpPerDay,
                out allowed,
                out thongBao);
        }

        public bool XacNhanOTP(
            Guid maYeuCau,
            string maOTP,
            string mucDich,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            if (maYeuCau == Guid.Empty || !LaMucDich(mucDich))
                return false;

            maOTP = (maOTP ?? "").Trim();

            if (maOTP.Length != 6 ||
                !maOTP.All(c => c >= '0' && c <= '9'))
            {
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                return false;
            }

            OTPDTO hienTai = otpDAL.LayYeuCauOTP(maYeuCau, mucDich);
            if (hienTai == null ||
                hienTai.SaltOTP == null ||
                hienTai.SaltOTP.Length != 16)
            {
                return false;
            }

            byte[] maBamOTPDaTinh = TaoHashOTP(
                khoaHmac,
                hienTai.SaltOTP,
                maOTP);

            bool ketQua = otpDAL.XacThucOTP(
                maYeuCau,
                mucDich,
                maBamOTPDaTinh,
                out otp,
                out thongBao);

            if (ketQua && otp != null)
                AnHashSalt(otp);

            return ketQua;
        }

        public bool XacNhanOTPChoBenhNhan(
            Guid maYeuCau,
            string maOTP,
            int maTaiKhoan,
            int maBenhNhan,
            string emailNhan,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            if (maYeuCau == Guid.Empty ||
                maTaiKhoan <= 0 ||
                maBenhNhan <= 0 ||
                string.IsNullOrWhiteSpace(emailNhan))
            {
                return false;
            }

            maOTP = (maOTP ?? "").Trim();
            emailNhan = emailNhan.Trim();

            if (maOTP.Length != 6 ||
                !maOTP.All(c => c >= '0' && c <= '9'))
            {
                return false;
            }

            byte[] khoaHmac = LayKhoaHmac(out string loiCauHinh);
            if (khoaHmac == null)
            {
                Trace.TraceError("Cấu hình OTP chưa hợp lệ: {0}", loiCauHinh);
                return false;
            }

            OTPDTO hienTai = otpDAL.LayYeuCauOTP(
                maYeuCau,
                MucDichXacMinhEmail);

            if (hienTai == null ||
                hienTai.SaltOTP == null ||
                hienTai.SaltOTP.Length != 16 ||
                hienTai.MaTaiKhoan != maTaiKhoan ||
                hienTai.MaBenhNhan != maBenhNhan ||
                !string.Equals(
                    hienTai.EmailNhan,
                    emailNhan,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            byte[] maBamOTPDaTinh = TaoHashOTP(
                khoaHmac,
                hienTai.SaltOTP,
                maOTP);

            bool ketQua = otpDAL.XacThucOTP(
                maYeuCau,
                MucDichXacMinhEmail,
                maTaiKhoan,
                maBenhNhan,
                emailNhan,
                maBamOTPDaTinh,
                out otp,
                out thongBao);

            if (ketQua && otp != null)
                AnHashSalt(otp);

            return ketQua;
        }

        public bool LayTrangThaiEmail(
            int maTaiKhoan,
            out string email,
            out string emailDaXacMinh,
            out DateTime? emailXacMinhLuc)
        {
            return otpDAL.LayTrangThaiEmail(
                maTaiKhoan,
                out email,
                out emailDaXacMinh,
                out emailXacMinhLuc);
        }

        public bool HuyOTPTheoTaiKhoan(int maTaiKhoan, string mucDich)
        {
            return otpDAL.HuyOTPTheoTaiKhoan(maTaiKhoan, mucDich);
        }

        private static string ThongBaoGuiEmailThatBai(string maLoi)
        {
            switch (maLoi)
            {
                case "SMTP_CONFIG_MISSING":
                case "SMTP_CONFIG_PORT":
                case "SMTP_CONFIG_SSL":
                case "SMTP_GMAIL_PORT":
                case "SMTP_GMAIL_STARTTLS":
                case "SMTP_FROM_INVALID":
                case "SMTP_RECIPIENT_INVALID":
                case "SMTP_AUTH_FAILED":
                case "SMTP_TLS_FAILED":
                case "SMTP_STARTTLS_REQUIRED":
                    return "Hệ thống chưa gửi được email xác minh. Vui lòng liên hệ hỗ trợ.";

                case "SMTP_NETWORK_FAILED":
                case "SMTP_TIMEOUT":
                default:
                    return "Không gửi được email xác minh. Vui lòng thử lại sau.";
            }
        }

        private bool KiemTraRateLimit(
            byte[] khoaHmac,
            string tenDangNhap,
            string email,
            string diaChiIP,
            out bool allowed,
            out string thongBao)
        {
            byte[] usernameHash = TaoHashKhoa(khoaHmac, "Username", tenDangNhap);
            byte[] emailHash = TaoHashKhoa(khoaHmac, "Email", email);
            byte[] ipHash = TaoHashKhoa(
                khoaHmac,
                "IP",
                string.IsNullOrWhiteSpace(diaChiIP) ? "unknown" : diaChiIP);

            return otpDAL.KiemTraVaTangRateLimit(
                usernameHash,
                emailHash,
                ipHash,
                DateTime.UtcNow,
                UsernamePerHour,
                UsernamePerDay,
                EmailPerHour,
                EmailPerDay,
                IpPerHour,
                IpPerDay,
                out allowed,
                out thongBao);
        }

        private void TryDonDepHetHan()
        {
            try
            {
                otpDAL.DonDepHetHan(DateTime.UtcNow, 500);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi dọn OTP hết hạn: {0}", ex.GetType().Name);
            }
        }

        private static byte[] LayKhoaHmac(out string thongBao)
        {
            thongBao = "";

            string giaTri = ConfigurationManager.AppSettings["OtpHmacKey"];

            if (string.IsNullOrWhiteSpace(giaTri))
            {
                thongBao = "Chưa cấu hình khóa HMAC OTP.";
                return null;
            }

            try
            {
                byte[] khoa = Convert.FromBase64String(giaTri.Trim());

                if (khoa.Length < 32)
                {
                    thongBao = "Khóa HMAC OTP phải có ít nhất 32 byte.";
                    return null;
                }

                return khoa;
            }
            catch (FormatException)
            {
                thongBao = "Khóa HMAC OTP không phải Base64 hợp lệ.";
                return null;
            }
            catch (Exception ex)
            {
                thongBao = "Không đọc được khóa HMAC OTP.";
                Trace.TraceError("Lỗi đọc khóa HMAC OTP: {0}", ex.GetType().Name);
                return null;
            }
        }

        private static string TaoOTP()
        {
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                byte[] duLieu = new byte[4];
                int gioiHan = int.MaxValue - (int.MaxValue % 1000000);
                int giaTri;

                do
                {
                    rng.GetBytes(duLieu);
                    giaTri = BitConverter.ToInt32(duLieu, 0) & 0x7FFFFFFF;
                }
                while (giaTri >= gioiHan);

                return (giaTri % 1000000).ToString("D6", CultureInfo.InvariantCulture);
            }
        }

        private static byte[] TaoSalt()
        {
            byte[] salt = new byte[16];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            return salt;
        }

        private static byte[] TaoHashOTP(byte[] khoaHmac, byte[] salt, string maOTP)
        {
            byte[] otpBytes = Encoding.UTF8.GetBytes(maOTP ?? "");
            byte[] duLieu = new byte[salt.Length + otpBytes.Length];

            Buffer.BlockCopy(salt, 0, duLieu, 0, salt.Length);
            Buffer.BlockCopy(otpBytes, 0, duLieu, salt.Length, otpBytes.Length);

            using (HMACSHA256 hmac = new HMACSHA256(khoaHmac))
                return hmac.ComputeHash(duLieu);
        }

        private static byte[] TaoHashKhoa(byte[] khoaHmac, string loai, string giaTri)
        {
            string chuanHoa = (giaTri ?? "").Trim().ToLowerInvariant();

            using (HMACSHA256 hmac = new HMACSHA256(khoaHmac))
            {
                return hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(loai + ":" + chuanHoa));
            }
        }

        private static bool HopLeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 100)
                return false;

            try
            {
                MailAddress diaChi = new MailAddress(email);
                return string.Equals(
                    diaChi.Address,
                    email,
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        private static bool LaMucDich(string mucDich)
        {
            return mucDich == MucDichXacMinhEmail ||
                mucDich == MucDichDatLaiMatKhau;
        }

        private static bool LaMucDichKhoiPhuc(string mucDich)
        {
            return mucDich == MucDichXacMinhEmail ||
                mucDich == MucDichDatLaiMatKhau ||
                mucDich == MucDichKhoiPhucTenDangNhap;
        }

        private static void AnHashSalt(OTPDTO otp)
        {
            if (otp == null)
                return;

            otp.MaBamOTP = null;
            otp.SaltOTP = null;
        }
    }
}
