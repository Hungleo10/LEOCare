using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;

namespace QLPhongKham.DAL
{
    public partial class OTPDAL
    {
        /// <summary>
        /// Tạo OTP cho chủ thể tổng quát (Bệnh nhân hoặc Bác sĩ).
        /// Không dùng ID giả hoặc ID = 0.
        /// </summary>
        public bool TaoYeuCauOTPKhoiPhuc(
            OTPDTO otp,
            TimeSpan thoiHan,
            TimeSpan thoiGianGuiLai,
            long? phienBanPhien,
            out string thongBao)
        {
            return TaoYeuCauOTPKhoiPhucInternal(
                otp,
                thoiHan,
                thoiGianGuiLai,
                phienBanPhien,
                false,
                false,
                out thongBao);
        }

        /// <summary>
        /// Tạo OTP xác minh email cho tài khoản Bệnh nhân vừa đăng ký
        /// nhưng chưa kích hoạt.
        /// </summary>
        public bool TaoYeuCauOTPDangKy(
            OTPDTO otp,
            TimeSpan thoiHan,
            TimeSpan thoiGianGuiLai,
            out string thongBao)
        {
            return TaoYeuCauOTPDangKy(
                otp, thoiHan, thoiGianGuiLai, false, out thongBao);
        }

        /// <summary>
        /// Tạo OTP tiếp tục đăng ký cho tài khoản chưa kích hoạt.
        /// Yêu cầu phải còn grant đăng ký chưa bị hủy để tránh kích hoạt
        /// nhầm tài khoản đã bị Admin khóa.
        /// </summary>
        public bool TaoYeuCauOTPDangKyTiepTuc(
            OTPDTO otp,
            TimeSpan thoiHan,
            TimeSpan thoiGianGuiLai,
            out string thongBao)
        {
            return TaoYeuCauOTPDangKy(
                otp, thoiHan, thoiGianGuiLai, true, out thongBao);
        }

        private bool TaoYeuCauOTPDangKy(
            OTPDTO otp,
            TimeSpan thoiHan,
            TimeSpan thoiGianGuiLai,
            bool tiepTucDangKy,
            out string thongBao)
        {
            if (otp == null ||
                otp.MucDich != MucDichXacMinhEmail ||
                otp.VaiTro != "BenhNhan")
            {
                thongBao = "Không thể tạo mã xác minh. Vui lòng thử lại sau.";
                return false;
            }

            return TaoYeuCauOTPKhoiPhucInternal(
                otp,
                thoiHan,
                thoiGianGuiLai,
                0,
                true,
                tiepTucDangKy,
                out thongBao);
        }

        private bool TaoYeuCauOTPKhoiPhucInternal(
            OTPDTO otp,
            TimeSpan thoiHan,
            TimeSpan thoiGianGuiLai,
            long? phienBanPhien,
            bool choPhepTaiKhoanChuaKichHoat,
            bool yeuCauDangKyDangHoatDong,
            out string thongBao)
        {
            thongBao = "Không thể tạo mã xác minh. Vui lòng thử lại sau.";

            if (otp == null ||
                otp.MaYeuCau == Guid.Empty ||
                otp.MaTaiKhoan <= 0 ||
                !LaVaiTroKhoiPhuc(otp.VaiTro) ||
                otp.MaHoSo <= 0 ||
                !LaMucDichKhoiPhuc(otp.MucDich) ||
                string.IsNullOrWhiteSpace(otp.EmailNhan) ||
                otp.MaBamOTP == null || otp.MaBamOTP.Length != 32 ||
                otp.SaltOTP == null || otp.SaltOTP.Length != 16 ||
                thoiHan <= TimeSpan.Zero ||
                thoiGianGuiLai < TimeSpan.Zero)
            {
                GhiLogTaoOtp("OTP_KHOI_PHUC_ARG_INVALID");
                return false;
            }

            if (otp.VaiTro == "BenhNhan" &&
                (!otp.MaBenhNhan.HasValue || otp.MaBenhNhan.Value != otp.MaHoSo))
            {
                GhiLogTaoOtp("OTP_KHOI_PHUC_BENHNHAN_SUBJECT_INVALID");
                return false;
            }

            if (otp.VaiTro == "BacSi" &&
                (!otp.MaBacSi.HasValue || otp.MaBacSi.Value != otp.MaHoSo))
            {
                GhiLogTaoOtp("OTP_KHOI_PHUC_BACSI_SUBJECT_INVALID");
                return false;
            }

            DateTime nowUtc = DateTime.UtcNow;
            otp.NgayTao = nowUtc;
            otp.LanGuiCuoi = nowUtc;
            otp.HetHanLuc = nowUtc.Add(thoiHan);
            otp.SoLanNhapSai = 0;
            otp.DaXacThuc = false;
            otp.DaSuDung = false;
            otp.DaHuy = false;
            otp.EmailNhan = otp.EmailNhan.Trim();

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (!KiemTraHoSoKhoiPhuc(conn, tran, otp, out string loiHoSo))
                        {
                            thongBao = "Tài khoản không còn đủ điều kiện nhận mã xác minh.";
                            GhiLogTaoOtp("OTP_KHOI_PHUC_PROFILE_INVALID", loiHoSo);
                            tran.Rollback();
                            return false;
                        }

                        if (!KiemTraTaiKhoanKhoiPhuc(
                            conn, tran, otp, phienBanPhien,
                            choPhepTaiKhoanChuaKichHoat,
                            out string loiTaiKhoan))
                        {
                            thongBao = "Tài khoản không còn đủ điều kiện nhận mã xác minh.";
                            GhiLogTaoOtp("OTP_KHOI_PHUC_ACCOUNT_INVALID", loiTaiKhoan);
                            tran.Rollback();
                            return false;
                        }

                        if (yeuCauDangKyDangHoatDong &&
                            !KiemTraDangKyChuaHoanTat(
                                conn, tran, otp, out string loiDangKy))
                        {
                            thongBao = "Tài khoản không còn đủ điều kiện nhận mã xác minh.";
                            GhiLogTaoOtp("OTP_DANG_KY_RESUME_INVALID", loiDangKy);
                            tran.Rollback();
                            return false;
                        }

                        DateTime? lanGuiCuoi = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT TOP (1) LanGuiCuoi
                            FROM YeuCauOTP
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND VaiTro = @VaiTro
                              AND MucDich = @MucDich
                            ORDER BY LanGuiCuoi DESC, NgayTao DESC;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = otp.MaTaiKhoan;
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20)
                                .Value = otp.VaiTro;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = otp.MucDich;

                            object giaTri = cmd.ExecuteScalar();
                            if (giaTri != null && giaTri != DBNull.Value)
                                lanGuiCuoi = Convert.ToDateTime(giaTri);
                        }

                        if (lanGuiCuoi.HasValue &&
                            nowUtc - lanGuiCuoi.Value < thoiGianGuiLai)
                        {
                            int giayConLai = (int)Math.Ceiling(
                                (thoiGianGuiLai - (nowUtc - lanGuiCuoi.Value)).TotalSeconds);

                            if (giayConLai < 1)
                                giayConLai = 1;

                            thongBao = "Vui lòng thử lại sau " + giayConLai.ToString() + " giây.";
                            GhiLogTaoOtp(
                                "OTP_KHOI_PHUC_COOLDOWN",
                                "ConLaiGiay=" + giayConLai.ToString());
                            tran.Rollback();
                            return false;
                        }

                        HuyOTPTheoTaiKhoan(
                            conn, tran, otp.MaTaiKhoan, otp.MucDich);

                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO YeuCauOTP
                            (
                                MaYeuCau, MaTaiKhoan, MaBenhNhan, MaBacSi, VaiTro,
                                MucDich, EmailNhan,
                                MaBamOTP, SaltOTP, PhienBanTaiKhoan, SoLanNhapSai,
                                LanGuiCuoi, HetHanLuc, DaXacThuc, DaSuDung, DaHuy, NgayTao
                            )
                            VALUES
                            (
                                @MaYeuCau, @MaTaiKhoan, @MaBenhNhan, @MaBacSi, @VaiTro,
                                @MucDich, @EmailNhan,
                                @MaBamOTP, @SaltOTP, @PhienBanTaiKhoan, @SoLanNhapSai,
                                @LanGuiCuoi, @HetHanLuc, @DaXacThuc, @DaSuDung, @DaHuy, @NgayTao
                            );", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = otp.MaYeuCau;
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = otp.MaTaiKhoan;
                            cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value =
                                otp.VaiTro == "BenhNhan"
                                    ? (object)otp.MaHoSo
                                    : DBNull.Value;
                            cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value =
                                otp.VaiTro == "BacSi"
                                    ? (object)otp.MaHoSo
                                    : DBNull.Value;
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20)
                                .Value = otp.VaiTro;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = otp.MucDich;
                            cmd.Parameters.Add("@EmailNhan", SqlDbType.NVarChar, 100)
                                .Value = otp.EmailNhan;
                            cmd.Parameters.Add("@MaBamOTP", SqlDbType.VarBinary, 32)
                                .Value = otp.MaBamOTP;
                            cmd.Parameters.Add("@SaltOTP", SqlDbType.VarBinary, 16)
                                .Value = otp.SaltOTP;
                            cmd.Parameters.Add("@PhienBanTaiKhoan", SqlDbType.BigInt)
                                .Value = otp.PhienBanTaiKhoan;
                            cmd.Parameters.Add("@SoLanNhapSai", SqlDbType.TinyInt)
                                .Value = 0;
                            cmd.Parameters.Add("@LanGuiCuoi", SqlDbType.DateTime2)
                                .Value = otp.LanGuiCuoi;
                            cmd.Parameters.Add("@HetHanLuc", SqlDbType.DateTime2)
                                .Value = otp.HetHanLuc;
                            cmd.Parameters.Add("@DaXacThuc", SqlDbType.Bit)
                                .Value = false;
                            cmd.Parameters.Add("@DaSuDung", SqlDbType.Bit)
                                .Value = false;
                            cmd.Parameters.Add("@DaHuy", SqlDbType.Bit)
                                .Value = false;
                            cmd.Parameters.Add("@NgayTao", SqlDbType.DateTime2)
                                .Value = otp.NgayTao;

                            int soDongGhi = cmd.ExecuteNonQuery();

                            if (soDongGhi != 1)
                            {
                                thongBao = "Không thể tạo mã xác minh lúc này. Vui lòng thử lại sau.";
                                GhiLogTaoOtp(
                                    "OTP_KHOI_PHUC_INSERT_FAILED",
                                    "RowsAffected=" + soDongGhi.ToString());
                                tran.Rollback();
                                return false;
                            }
                        }

                        thongBao = "Đã tạo mã xác minh.";
                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        if (tran.Connection != null)
                            tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                SqlException sqlEx = ex as SqlException
                    ?? ex.InnerException as SqlException;

                string chiTiet = "ExceptionType=" + ex.GetType().Name;

                if (sqlEx != null)
                    chiTiet += "; SqlNumber=" + sqlEx.Number.ToString();

                thongBao = "Không thể tạo mã xác minh lúc này. Vui lòng thử lại sau.";
                GhiLogTaoOtp("OTP_KHOI_PHUC_EXCEPTION", chiTiet);
                return false;
            }
        }

        /// <summary>
        /// Đọc grant còn hiệu lực để BLL tính HMAC từ salt.
        /// </summary>
        public OTPDTO LayYeuCauOTPKhoiPhuc(Guid maYeuCau, string mucDich)
        {
            if (maYeuCau == Guid.Empty || !LaMucDichKhoiPhuc(mucDich))
                return null;

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        MaYeuCau, MaTaiKhoan, MaBenhNhan, MaBacSi, VaiTro,
                        MucDich, EmailNhan,
                        MaBamOTP, SaltOTP, PhienBanTaiKhoan, SoLanNhapSai,
                        LanGuiCuoi, HetHanLuc, DaXacThuc, DaSuDung, DaHuy, NgayTao
                    FROM YeuCauOTP
                    WHERE MaYeuCau = @MaYeuCau
                      AND MucDich = @MucDich
                      AND DaSuDung = 0
                      AND DaHuy = 0
                      AND DaXacThuc = 0
                      AND HetHanLuc > SYSUTCDATETIME()
                      AND SoLanNhapSai < 5;", conn))
                {
                    cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                        .Value = maYeuCau;
                    cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                        .Value = mucDich;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                            return DocOTPKhoiPhuc(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi đọc OTP khôi phục. Loại lỗi: {0}", ex.GetType().Name);
            }

            return null;
        }

        /// <summary>
        /// Xác thực OTP cho Bệnh nhân hoặc Bác sĩ.
        /// Với KhoiPhucTenDangNhap, grant bị tiêu thụ (DaSuDung=1) ngay trong transaction.
        /// </summary>
        public bool XacThucOTPKhoiPhuc(
            Guid maYeuCau,
            string mucDich,
            byte[] maBamOTPDaTinh,
            out OTPDTO otp,
            out string thongBao)
        {
            return XacThucOTPKhoiPhucInternal(
                maYeuCau,
                mucDich,
                maBamOTPDaTinh,
                false,
                false,
                out otp,
                out thongBao);
        }

        /// <summary>
        /// Xác thực OTP đăng ký Bệnh nhân và kích hoạt tài khoản
        /// trong cùng transaction.
        /// </summary>
        public bool XacThucOTPDangKy(
            Guid maYeuCau,
            string mucDich,
            byte[] maBamOTPDaTinh,
            out OTPDTO otp,
            out string thongBao)
        {
            if (mucDich != MucDichXacMinhEmail)
            {
                otp = null;
                thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";
                return false;
            }

            return XacThucOTPKhoiPhucInternal(
                maYeuCau,
                mucDich,
                maBamOTPDaTinh,
                true,
                true,
                out otp,
                out thongBao);
        }

        private bool XacThucOTPKhoiPhucInternal(
            Guid maYeuCau,
            string mucDich,
            byte[] maBamOTPDaTinh,
            bool choPhepTaiKhoanChuaKichHoat,
            bool kichHoatTaiKhoan,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            if (maYeuCau == Guid.Empty ||
                !LaMucDichKhoiPhuc(mucDich) ||
                maBamOTPDaTinh == null ||
                maBamOTPDaTinh.Length != 32)
            {
                return false;
            }

            DateTime nowUtc = DateTime.UtcNow;

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        OTPDTO snapshot = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT
                                MaYeuCau, MaTaiKhoan, MaBenhNhan, MaBacSi, VaiTro,
                                MucDich, EmailNhan,
                                MaBamOTP, SaltOTP, PhienBanTaiKhoan, SoLanNhapSai,
                                LanGuiCuoi, HetHanLuc, DaXacThuc, DaSuDung, DaHuy, NgayTao
                            FROM YeuCauOTP
                            WHERE MaYeuCau = @MaYeuCau
                              AND MucDich = @MucDich;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = maYeuCau;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = mucDich;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                    snapshot = DocOTPKhoiPhuc(reader);
                            }
                        }

                        if (snapshot == null || !LaVaiTroKhoiPhuc(snapshot.VaiTro))
                        {
                            tran.Rollback();
                            return false;
                        }

                        // Thứ tự khóa: hồ sơ → tài khoản → OTP.
                        if (!KiemTraHoSoKhoiPhuc(conn, tran, snapshot, out string loiHoSo))
                        {
                            GhiLogTaoOtp("OTP_KHOI_PHUC_VERIFY_PROFILE_INVALID", loiHoSo);
                            tran.Rollback();
                            return false;
                        }

                        if (!KiemTraTaiKhoanKhoiPhuc(
                            conn, tran, snapshot, snapshot.PhienBanTaiKhoan,
                            choPhepTaiKhoanChuaKichHoat,
                            out string loiTaiKhoan))
                        {
                            GhiLogTaoOtp("OTP_KHOI_PHUC_VERIFY_ACCOUNT_INVALID", loiTaiKhoan);
                            tran.Rollback();
                            return false;
                        }

                        OTPDTO otpDangKhoa = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT
                                MaYeuCau, MaTaiKhoan, MaBenhNhan, MaBacSi, VaiTro,
                                MucDich, EmailNhan,
                                MaBamOTP, SaltOTP, PhienBanTaiKhoan, SoLanNhapSai,
                                LanGuiCuoi, HetHanLuc, DaXacThuc, DaSuDung, DaHuy, NgayTao
                            FROM YeuCauOTP WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaYeuCau = @MaYeuCau
                              AND MucDich = @MucDich
                              AND DaSuDung = 0
                              AND DaHuy = 0
                              AND DaXacThuc = 0
                              AND HetHanLuc > @BayGio
                              AND SoLanNhapSai < 5;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = maYeuCau;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = mucDich;
                            cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                                .Value = nowUtc;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    tran.Rollback();
                                    return false;
                                }

                                otpDangKhoa = DocOTPKhoiPhuc(reader);
                            }
                        }

                        if (otpDangKhoa == null ||
                            otpDangKhoa.MaTaiKhoan != snapshot.MaTaiKhoan ||
                            !string.Equals(otpDangKhoa.VaiTro, snapshot.VaiTro, StringComparison.Ordinal) ||
                            otpDangKhoa.MaHoSo != snapshot.MaHoSo ||
                            !string.Equals(
                                otpDangKhoa.EmailNhan,
                                snapshot.EmailNhan,
                                StringComparison.OrdinalIgnoreCase) ||
                            otpDangKhoa.PhienBanTaiKhoan != snapshot.PhienBanTaiKhoan)
                        {
                            tran.Rollback();
                            return false;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE YeuCauOTP
                            SET SoLanNhapSai = SoLanNhapSai + 1
                            WHERE MaYeuCau = @MaYeuCau
                              AND MucDich = @MucDich
                              AND DaSuDung = 0
                              AND DaHuy = 0
                              AND DaXacThuc = 0
                              AND HetHanLuc > @BayGio
                              AND SoLanNhapSai < 5;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = maYeuCau;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = mucDich;
                            cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                                .Value = nowUtc;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        int soLanNhapSai = otpDangKhoa.SoLanNhapSai + 1;

                        if (!SoSanhConstantTime(otpDangKhoa.MaBamOTP, maBamOTPDaTinh))
                        {
                            if (soLanNhapSai >= 5)
                            {
                                using (SqlCommand cmd = new SqlCommand(@"
                                    UPDATE YeuCauOTP
                                    SET DaHuy = 1
                                    WHERE MaYeuCau = @MaYeuCau;", conn, tran))
                                {
                                    cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                        .Value = maYeuCau;
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            tran.Commit();
                            return false;
                        }

                        if (mucDich == MucDichXacMinhEmail)
                        {
                            if (!TaiKhoanDAL.KhoaEmailXacMinh(
                                    conn, tran, otpDangKhoa.EmailNhan) ||
                                TaiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                                    conn, tran, otpDangKhoa.EmailNhan,
                                    otpDangKhoa.MaTaiKhoan))
                            {
                                // Không xác nhận email đã thuộc tài khoản khác.
                                // Phản hồi trung lập và hướng người dùng tới hỗ trợ.
                                thongBao = "Không thể hoàn tất xác minh email lúc này. " +
                                    "Vui lòng liên hệ hỗ trợ.";
                                tran.Rollback();
                                return false;
                            }

                            if (!CapNhatXacMinhEmailKhoiPhuc(
                                conn, tran, otpDangKhoa, nowUtc, out string loiXacMinh))
                            {
                                GhiLogTaoOtp("OTP_KHOI_PHUC_VERIFY_EMAIL_UPDATE_FAILED", loiXacMinh);
                                tran.Rollback();
                                return false;
                            }

                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE YeuCauOTP
                                SET DaXacThuc = 1,
                                    DaSuDung = 1,
                                    SoLanNhapSai = 0
                                WHERE MaYeuCau = @MaYeuCau
                                  AND DaXacThuc = 0
                                  AND DaSuDung = 0
                                  AND DaHuy = 0;", conn, tran))
                            {
                                cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                    .Value = maYeuCau;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }

                            otpDangKhoa.DaXacThuc = true;
                            otpDangKhoa.DaSuDung = true;
                            otpDangKhoa.SoLanNhapSai = 0;

                            if (kichHoatTaiKhoan &&
                                !KichHoatTaiKhoanDangKy(
                                    conn, tran, otpDangKhoa, out string loiKichHoat))
                            {
                                GhiLogTaoOtp("OTP_DANG_KY_ACTIVATE_FAILED", loiKichHoat);
                                tran.Rollback();
                                return false;
                            }
                        }
                        else if (mucDich == MucDichKhoiPhucTenDangNhap)
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE YeuCauOTP
                                SET DaXacThuc = 1,
                                    DaSuDung = 1,
                                    SoLanNhapSai = 0
                                WHERE MaYeuCau = @MaYeuCau
                                  AND DaXacThuc = 0
                                  AND DaSuDung = 0
                                  AND DaHuy = 0;", conn, tran))
                            {
                                cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                    .Value = maYeuCau;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }

                            otpDangKhoa.DaXacThuc = true;
                            otpDangKhoa.DaSuDung = true;
                            otpDangKhoa.SoLanNhapSai = 0;
                        }
                        else
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE YeuCauOTP
                                SET DaXacThuc = 1,
                                    HetHanLuc = DATEADD(MINUTE, 5, @BayGio),
                                    SoLanNhapSai = 0
                                WHERE MaYeuCau = @MaYeuCau
                                  AND DaXacThuc = 0
                                  AND DaSuDung = 0
                                  AND DaHuy = 0;", conn, tran))
                            {
                                cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                                    .Value = nowUtc;
                                cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                    .Value = maYeuCau;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }

                            otpDangKhoa.DaXacThuc = true;
                            otpDangKhoa.HetHanLuc = nowUtc.AddMinutes(5);
                            otpDangKhoa.SoLanNhapSai = 0;
                        }

                        tran.Commit();
                        otp = otpDangKhoa;
                        thongBao = "Mã OTP hợp lệ.";
                        return true;
                    }
                    catch
                    {
                        if (tran.Connection != null)
                            tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi xác thực OTP khôi phục. Loại lỗi: {0}", ex.GetType().Name);
                otp = null;
                return false;
            }
        }

        private static bool KiemTraHoSoKhoiPhuc(
            SqlConnection conn,
            SqlTransaction tran,
            OTPDTO otp,
            out string loi)
        {
            loi = "";

            if (conn == null || tran == null || otp == null ||
                !LaVaiTroKhoiPhuc(otp.VaiTro) ||
                otp.MaHoSo <= 0 ||
                otp.MaTaiKhoan <= 0)
            {
                loi = "OTP_SUBJECT_INVALID";
                return false;
            }

            bool yeuCauEmailHienTai = otp.MucDich == MucDichXacMinhEmail;
            string emailNhan = (otp.EmailNhan ?? "").Trim();

            if (otp.VaiTro == "BenhNhan")
            {
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP (2) MaBenhNhan, Email, EmailDaXacMinh
                    FROM BenhNhan WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                        .Value = otp.MaTaiKhoan;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            loi = "PROFILE_NOT_FOUND";
                            return false;
                        }

                        int maHoSo = reader.GetInt32(0);
                        string email = reader.IsDBNull(1) ? null : reader.GetString(1);
                        string emailDaXacMinh = reader.IsDBNull(2) ? null : reader.GetString(2);

                        if (maHoSo != otp.MaHoSo || reader.Read())
                        {
                            loi = "PROFILE_NOT_UNIQUE";
                            return false;
                        }

                        if (!string.Equals(
                            (email ?? "").Trim(),
                            emailNhan,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            loi = yeuCauEmailHienTai
                                ? "PROFILE_CURRENT_EMAIL_MISMATCH"
                                : "PROFILE_EMAIL_MISMATCH";
                            return false;
                        }

                        if (!yeuCauEmailHienTai &&
                            (string.IsNullOrWhiteSpace(emailDaXacMinh) ||
                             !string.Equals(
                                 emailDaXacMinh.Trim(),
                                 emailNhan,
                                 StringComparison.OrdinalIgnoreCase)))
                        {
                            loi = "PROFILE_VERIFIED_EMAIL_MISMATCH";
                            return false;
                        }

                        return true;
                    }
                }
            }

            using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP (2) MaBacSi, Email, EmailDaXacMinh
                FROM BacSi WITH (UPDLOCK, HOLDLOCK)
                WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = otp.MaTaiKhoan;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        loi = "PROFILE_NOT_FOUND";
                        return false;
                    }

                    int maHoSo = reader.GetInt32(0);
                    string email = reader.IsDBNull(1) ? null : reader.GetString(1);
                    string emailDaXacMinh = reader.IsDBNull(2) ? null : reader.GetString(2);

                    if (maHoSo != otp.MaHoSo || reader.Read())
                    {
                        loi = "PROFILE_NOT_UNIQUE";
                        return false;
                    }

                    if (!string.Equals(
                        (email ?? "").Trim(),
                        emailNhan,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        loi = yeuCauEmailHienTai
                            ? "PROFILE_CURRENT_EMAIL_MISMATCH"
                            : "PROFILE_EMAIL_MISMATCH";
                        return false;
                    }

                    if (!yeuCauEmailHienTai &&
                        (string.IsNullOrWhiteSpace(emailDaXacMinh) ||
                         !string.Equals(
                             emailDaXacMinh.Trim(),
                             emailNhan,
                             StringComparison.OrdinalIgnoreCase)))
                    {
                        loi = "PROFILE_VERIFIED_EMAIL_MISMATCH";
                        return false;
                    }

                    return true;
                }
            }
        }

        private static bool KiemTraTaiKhoanKhoiPhuc(
            SqlConnection conn,
            SqlTransaction tran,
            OTPDTO otp,
            long? phienBanMongDoi,
            bool choPhepTaiKhoanChuaKichHoat,
            out string loi)
        {
            loi = "";

            using (SqlCommand cmd = new SqlCommand(@"
                SELECT VaiTro, TrangThai, DaXoa, PhienBanPhien
                FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                WHERE MaTaiKhoan = @MaTaiKhoan
                  AND NOT EXISTS (
                      SELECT 1 FROM BacSi x
                      WHERE @VaiTro = N'BenhNhan'
                        AND x.MaTaiKhoan = @MaTaiKhoan)
                  AND NOT EXISTS (
                      SELECT 1 FROM BenhNhan y
                      WHERE @VaiTro = N'BacSi'
                        AND y.MaTaiKhoan = @MaTaiKhoan);", conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = otp.MaTaiKhoan;
                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20)
                    .Value = otp.VaiTro;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        loi = "ACCOUNT_NOT_FOUND_OR_CROSS_ROLE";
                        return false;
                    }

                    string vaiTro = reader.GetString(0);
                    bool trangThai = reader.GetBoolean(1);
                    bool daXoa = reader.GetBoolean(2);
                    long phienBan = reader.GetInt64(3);

                    if (!string.Equals(vaiTro, otp.VaiTro, StringComparison.Ordinal) ||
                        (!trangThai && !choPhepTaiKhoanChuaKichHoat) ||
                        daXoa)
                    {
                        loi = "ACCOUNT_INVALID";
                        return false;
                    }

                    if (phienBanMongDoi.HasValue && phienBan != phienBanMongDoi.Value)
                    {
                        loi = "ACCOUNT_SESSION_VERSION_MISMATCH";
                        return false;
                    }

                    otp.PhienBanTaiKhoan = phienBan;
                    return true;
                }
            }
        }

        private static bool KiemTraDangKyChuaHoanTat(
            SqlConnection conn, SqlTransaction tran, OTPDTO otp, out string loi)
        {
            loi = "";

            const string sql = @"
                SELECT CASE WHEN EXISTS
                (
                    SELECT 1
                    FROM TaiKhoan tk
                    INNER JOIN BenhNhan bn
                        ON bn.MaTaiKhoan = tk.MaTaiKhoan
                    INNER JOIN YeuCauOTP y
                        ON y.MaTaiKhoan = tk.MaTaiKhoan
                       AND y.MaBenhNhan = bn.MaBenhNhan
                    WHERE tk.MaTaiKhoan = @MaTaiKhoan
                      AND tk.VaiTro = N'BenhNhan'
                      AND tk.TrangThai = 0
                      AND tk.DaXoa = 0
                      AND tk.PhienBanPhien = 0
                      AND bn.MaBenhNhan = @MaBenhNhan
                      AND bn.Email = @EmailNhan
                      AND bn.EmailDaXacMinh IS NULL
                      AND y.MucDich = @MucDich
                      AND y.VaiTro = N'BenhNhan'
                      AND y.EmailNhan = @EmailNhan
                      AND y.DaHuy = 0
                      AND y.DaSuDung = 0
                ) THEN 1 ELSE 0 END;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = otp.MaTaiKhoan;
                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                    .Value = otp.MaHoSo;
                cmd.Parameters.Add("@EmailNhan", SqlDbType.NVarChar, 100)
                    .Value = otp.EmailNhan;
                cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                    .Value = otp.MucDich;

                if (Convert.ToInt32(cmd.ExecuteScalar()) != 1)
                {
                    loi = "RESUME_NOT_PENDING";
                    return false;
                }
            }

            return true;
        }

        private static bool KichHoatTaiKhoanDangKy(
            SqlConnection conn,
            SqlTransaction tran,
            OTPDTO otp,
            out string loi)
        {
            loi = "";

            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE TaiKhoan
                SET TrangThai = 1,
                    PhienBanPhien = PhienBanPhien + 1
                WHERE MaTaiKhoan = @MaTaiKhoan
                  AND VaiTro = N'BenhNhan'
                  AND TrangThai = 0
                  AND PhienBanPhien = 0
                  AND DaXoa = 0;", conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = otp.MaTaiKhoan;

                if (cmd.ExecuteNonQuery() != 1)
                {
                    loi = "ACTIVATE_ACCOUNT_FAILED";
                    return false;
                }
            }

            return true;
        }

        private static bool CapNhatXacMinhEmailKhoiPhuc(
            SqlConnection conn,
            SqlTransaction tran,
            OTPDTO otp,
            DateTime nowUtc,
            out string loi)
        {
            loi = "";

            string sql = otp.VaiTro == "BenhNhan"
                ? @"
                    UPDATE BenhNhan
                    SET EmailDaXacMinh = @EmailNhan,
                        EmailXacMinhLuc = @BayGio
                    WHERE MaBenhNhan = @MaHoSo
                      AND MaTaiKhoan = @MaTaiKhoan
                      AND Email = @EmailNhan;"
                : @"
                    UPDATE BacSi
                    SET EmailDaXacMinh = @EmailNhan,
                        EmailXacMinhLuc = @BayGio
                    WHERE MaBacSi = @MaHoSo
                      AND MaTaiKhoan = @MaTaiKhoan
                      AND Email = @EmailNhan;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@EmailNhan", SqlDbType.NVarChar, 100)
                    .Value = otp.EmailNhan;
                cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                    .Value = nowUtc;
                cmd.Parameters.Add("@MaHoSo", SqlDbType.Int)
                    .Value = otp.MaHoSo;
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = otp.MaTaiKhoan;

                if (cmd.ExecuteNonQuery() != 1)
                {
                    loi = "EMAIL_UPDATE_FAILED";
                    return false;
                }
            }

            return true;
        }

        private static OTPDTO DocOTPKhoiPhuc(SqlDataReader reader)
        {
            OTPDTO otp = new OTPDTO
            {
                MaYeuCau = reader.GetGuid(0),
                MaTaiKhoan = reader.GetInt32(1),
                MaBenhNhan = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                MaBacSi = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                VaiTro = reader.GetString(4),
                MucDich = reader.GetString(5),
                EmailNhan = reader.GetString(6),
                MaBamOTP = (byte[])reader[7],
                SaltOTP = (byte[])reader[8],
                PhienBanTaiKhoan = reader.GetInt64(9),
                SoLanNhapSai = Convert.ToInt32(reader[10]),
                LanGuiCuoi = reader.GetDateTime(11),
                HetHanLuc = reader.GetDateTime(12),
                DaXacThuc = reader.GetBoolean(13),
                DaSuDung = reader.GetBoolean(14),
                DaHuy = reader.GetBoolean(15),
                NgayTao = reader.GetDateTime(16)
            };

            otp.MaHoSo = otp.VaiTro == "BacSi"
                ? (otp.MaBacSi ?? 0)
                : (otp.MaBenhNhan ?? 0);

            return otp;
        }

        private static bool LaVaiTroKhoiPhuc(string vaiTro)
        {
            return vaiTro == "BenhNhan" || vaiTro == "BacSi";
        }

        private static bool LaMucDichKhoiPhuc(string mucDich)
        {
            return mucDich == MucDichXacMinhEmail ||
                mucDich == MucDichDatLaiMatKhau ||
                mucDich == MucDichKhoiPhucTenDangNhap;
        }

        /// <summary>
        /// Rate limit cho chế độ chỉ nhập email (khôi phục tên đăng nhập).
        /// Không dùng khóa username rỗng để tránh chặn toàn hệ thống.
        /// </summary>
        public bool KiemTraVaTangRateLimitTheoEmailVaIP(
            byte[] emailHash,
            byte[] ipHash,
            DateTime nowUtc,
            int emailPerHour,
            int emailPerDay,
            int ipPerHour,
            int ipPerDay,
            out bool allowed,
            out string thongBao)
        {
            allowed = false;
            thongBao = "Yêu cầu quá nhiều. Vui lòng thử lại sau.";

            if (!HopLeHash(emailHash) || !HopLeHash(ipHash))
                return false;

            List<KhoaRateLimit> danhSach = new List<KhoaRateLimit>();

            ThemKhoa(danhSach, "Email", emailHash, "Hour", nowUtc, emailPerHour);
            ThemKhoa(danhSach, "Email", emailHash, "Day", nowUtc, emailPerDay);
            ThemKhoa(danhSach, "IP", ipHash, "Hour", nowUtc, ipPerHour);
            ThemKhoa(danhSach, "IP", ipHash, "Day", nowUtc, ipPerDay);

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (!LayAppLock(conn, tran, "LEOCare.OTP.RL.Global"))
                        {
                            tran.Rollback();
                            return false;
                        }

                        allowed = true;

                        foreach (KhoaRateLimit khoa in danhSach
                            .OrderBy(x => x.Loai, StringComparer.Ordinal)
                            .ThenBy(x => x.CuaSo, StringComparer.Ordinal)
                            .ThenBy(x => Convert.ToBase64String(x.Hash), StringComparer.Ordinal))
                        {
                            int? soLan = TangBoDem(conn, tran, khoa);

                            if (!soLan.HasValue)
                            {
                                long soKhoaHienCo = DemKhoaTrongCuaSo(
                                    conn, tran, khoa.CuaSo, khoa.BatDauLuc);

                                if (soKhoaHienCo >= MaxNewRateLimitKeysPerWindow)
                                {
                                    allowed = false;
                                    continue;
                                }

                                ChenBoDem(conn, tran, khoa);
                                khoa.SoLan = 1;
                            }
                            else
                            {
                                khoa.SoLan = soLan.Value;
                            }

                            if (khoa.SoLan > khoa.GioiHan)
                                allowed = false;
                        }

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        if (tran.Connection != null)
                            tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi rate limit OTP khôi phục. Loại lỗi: {0}", ex.GetType().Name);
                allowed = false;
                return false;
            }
        }
    }
}
