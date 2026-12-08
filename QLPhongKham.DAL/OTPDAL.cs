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
        public const string MucDichXacMinhEmail = "XacMinhEmail";
        public const string MucDichDatLaiMatKhau = "DatLaiMatKhau";
        public const string MucDichKhoiPhucTenDangNhap = "KhoiPhucTenDangNhap";

        private const int LockTimeoutMs = 5000;
        private const int MaxNewRateLimitKeysPerWindow = 10000;

        private sealed class KhoaRateLimit
        {
            public string Loai;
            public byte[] Hash;
            public string CuaSo;
            public DateTime BatDauLuc;
            public DateTime HetHanLuc;
            public int GioiHan;
            public int SoLan;
        }

        internal static void BatSetOptions(SqlConnection conn)
        {
            BatSetOptions(conn, null);
        }

        internal static void BatSetOptions(SqlConnection conn, SqlTransaction tran)
        {
            if (conn == null)
                throw new ArgumentNullException(nameof(conn));

            // Bắt buộc cho bảng có filtered index.
            using (SqlCommand cmd = new SqlCommand(@"
                SET ANSI_NULLS ON;
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_PADDING ON;
                SET ANSI_WARNINGS ON;
                SET ARITHABORT ON;
                SET CONCAT_NULL_YIELDS_NULL ON;
                SET NUMERIC_ROUNDABORT OFF;", conn, tran))
            {
                cmd.ExecuteNonQuery();
            }
        }

        private static SqlConnection MoKetNoi()
        {
            SqlConnection conn = KetNoi.TaoKetNoi();

            try
            {
                conn.Open();
                BatSetOptions(conn);
                return conn;
            }
            catch
            {
                conn.Dispose();
                throw;
            }
        }

        public bool TaoYeuCauOTP(
            OTPDTO otp,
            TimeSpan thoiHan,
            TimeSpan thoiGianGuiLai,
            long? phienBanPhienPhien,
            out string thongBao)
        {
            thongBao = "Không thể tạo mã xác minh. Vui lòng thử lại sau.";

            if (otp == null ||
                otp.MaYeuCau == Guid.Empty ||
                otp.MaTaiKhoan <= 0 ||
                !otp.MaBenhNhan.HasValue ||
                otp.MaBenhNhan.Value <= 0 ||
                !LaMucDich(otp.MucDich) ||
                string.IsNullOrWhiteSpace(otp.EmailNhan) ||
                otp.MaBamOTP == null || otp.MaBamOTP.Length != 32 ||
                otp.SaltOTP == null || otp.SaltOTP.Length != 16 ||
                thoiHan <= TimeSpan.Zero ||
                thoiGianGuiLai < TimeSpan.Zero)
            {
                GhiLogTaoOtp("OTP_ARG_INVALID");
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

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int maBenhNhan = 0;
                        string email = null;
                        string emailDaXacMinh = null;

                        // Thứ tự khóa: hồ sơ trước, tài khoản sau.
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
                                    thongBao = "Không tìm thấy hồ sơ liên kết. Vui lòng tải lại trang hoặc liên hệ hỗ trợ.";
                                    GhiLogTaoOtp("OTP_PROFILE_NOT_FOUND");
                                    tran.Rollback();
                                    return false;
                                }

                                maBenhNhan = reader.GetInt32(0);
                                email = reader.IsDBNull(1)
                                    ? null
                                    : reader.GetString(1);
                                emailDaXacMinh = reader.IsDBNull(2)
                                    ? null
                                    : reader.GetString(2);

                                if (maBenhNhan != otp.MaBenhNhan || reader.Read())
                                {
                                    thongBao = "Hồ sơ liên kết đã thay đổi. Vui lòng tải lại trang.";
                                    GhiLogTaoOtp("OTP_PROFILE_MISMATCH");
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        if (otp.MucDich == MucDichXacMinhEmail)
                        {
                            if (!string.Equals(email, otp.EmailNhan, StringComparison.OrdinalIgnoreCase))
                            {
                                thongBao = "Email đã thay đổi. Vui lòng tải lại trang và thử lại.";
                                GhiLogTaoOtp("OTP_EMAIL_MISMATCH");
                                tran.Rollback();
                                return false;
                            }
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(emailDaXacMinh) ||
                                !string.Equals(emailDaXacMinh, otp.EmailNhan, StringComparison.OrdinalIgnoreCase))
                            {
                                thongBao = "Email đã thay đổi. Vui lòng tải lại trang và thử lại.";
                                GhiLogTaoOtp("OTP_VERIFIED_EMAIL_MISMATCH");
                                tran.Rollback();
                                return false;
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT VaiTro, TrangThai, DaXoa, PhienBanPhien
                            FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = otp.MaTaiKhoan;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read() ||
                                    !string.Equals(reader.GetString(0), "BenhNhan", StringComparison.Ordinal) ||
                                    !reader.GetBoolean(1) ||
                                    reader.GetBoolean(2))
                                {
                                    thongBao = "Tài khoản không còn đủ điều kiện nhận mã xác minh.";
                                    GhiLogTaoOtp("OTP_ACCOUNT_INVALID");
                                    tran.Rollback();
                                    return false;
                                }

                                otp.PhienBanTaiKhoan = reader.GetInt64(3);

                                if (phienBanPhienPhien.HasValue &&
                                    otp.PhienBanTaiKhoan != phienBanPhienPhien.Value)
                                {
                                    thongBao = "Phiên đăng nhập đã thay đổi. Vui lòng đăng nhập lại.";
                                    GhiLogTaoOtp("OTP_SESSION_VERSION_MISMATCH");
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        DateTime? lanGuiCuoi = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT TOP (1) LanGuiCuoi
                            FROM YeuCauOTP
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND MucDich = @MucDich
                            ORDER BY LanGuiCuoi DESC, NgayTao DESC;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = otp.MaTaiKhoan;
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
                                "OTP_COOLDOWN",
                                "ConLaiGiay=" + giayConLai.ToString());
                            tran.Rollback();
                            return false;
                        }

                        // Hủy OTP cũ, kể cả đã hết hạn, trước khi tạo mới.
                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE YeuCauOTP
                            SET DaHuy = 1
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND MucDich = @MucDich
                              AND DaSuDung = 0
                              AND DaHuy = 0;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = otp.MaTaiKhoan;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = otp.MucDich;
                            cmd.ExecuteNonQuery();
                        }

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
                                @MaYeuCau, @MaTaiKhoan, @MaBenhNhan, NULL, N'BenhNhan',
                                @MucDich, @EmailNhan,
                                @MaBamOTP, @SaltOTP, @PhienBanTaiKhoan, @SoLanNhapSai,
                                @LanGuiCuoi, @HetHanLuc, @DaXacThuc, @DaSuDung, @DaHuy, @NgayTao
                            );", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = otp.MaYeuCau;
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = otp.MaTaiKhoan;
                            cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                                .Value = otp.MaBenhNhan.Value;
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
                                    "OTP_INSERT_FAILED",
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
                GhiLogTaoOtp("OTP_EXCEPTION", chiTiet);
                return false;
            }
        }

        private static void GhiLogTaoOtp(string maLoi)
        {
            GhiLogTaoOtp(maLoi, null);
        }

        private static void GhiLogTaoOtp(string maLoi, string chiTiet)
        {
            if (string.IsNullOrWhiteSpace(chiTiet))
            {
                Trace.TraceWarning(
                    "LEOCare OTP: TaoYeuCauOTP=false; MaLoi={0}",
                    maLoi);
                return;
            }

            Trace.TraceWarning(
                "LEOCare OTP: TaoYeuCauOTP=false; MaLoi={0}; {1}",
                maLoi,
                chiTiet);
        }

        public bool TimTaiKhoanBenhNhanTheoEmail(
            string tenDangNhap,
            string email,
            out int maTaiKhoan,
            out int maBenhNhan)
        {
            maTaiKhoan = 0;
            maBenhNhan = 0;

            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP (2) tk.MaTaiKhoan, bn.MaBenhNhan
                    FROM TaiKhoan tk
                    INNER JOIN BenhNhan bn
                        ON bn.MaTaiKhoan = tk.MaTaiKhoan
                    WHERE tk.TenDangNhap = @TenDangNhap
                      AND tk.VaiTro = N'BenhNhan'
                      AND tk.TrangThai = 1
                      AND tk.DaXoa = 0
                      AND bn.EmailDaXacMinh = @EmailDaXacMinh
                      AND bn.Email = @EmailDaXacMinh;", conn))
                {
                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50)
                        .Value = tenDangNhap.Trim();
                    cmd.Parameters.Add("@EmailDaXacMinh", SqlDbType.NVarChar, 100)
                        .Value = email.Trim();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        maTaiKhoan = reader.GetInt32(0);
                        maBenhNhan = reader.GetInt32(1);

                        if (reader.Read())
                        {
                            maTaiKhoan = 0;
                            maBenhNhan = 0;
                            return false;
                        }

                        return maTaiKhoan > 0 && maBenhNhan > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi tìm tài khoản OTP. Loại lỗi: {0}", ex.GetType().Name);
                return false;
            }
        }

        public OTPDTO LayYeuCauOTP(Guid maYeuCau, string mucDich)
        {
            if (maYeuCau == Guid.Empty || !LaMucDich(mucDich))
                return null;

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        MaYeuCau, MaTaiKhoan, MaBenhNhan, MucDich, EmailNhan,
                        MaBamOTP, SaltOTP, PhienBanTaiKhoan, SoLanNhapSai,
                        LanGuiCuoi, HetHanLuc, DaXacThuc, DaSuDung, DaHuy, NgayTao
                    FROM YeuCauOTP
                    WHERE MaYeuCau = @MaYeuCau
                      AND MucDich = @MucDich
                      AND VaiTro = N'BenhNhan'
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
                            return DocOTP(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi đọc OTP. Loại lỗi: {0}", ex.GetType().Name);
            }

            return null;
        }

        public bool XacThucOTP(
            Guid maYeuCau,
            string mucDich,
            byte[] maBamOTPDaTinh,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            if (maYeuCau == Guid.Empty ||
                !LaMucDich(mucDich) ||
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
                        int maTaiKhoan = 0;
                        int maBenhNhan = 0;
                        string emailNhan = null;
                        long phienBanSnapshot = 0;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT TOP (1)
                                MaTaiKhoan, MaBenhNhan, EmailNhan, PhienBanTaiKhoan
                            FROM YeuCauOTP
                            WHERE MaYeuCau = @MaYeuCau
                              AND MucDich = @MucDich
                              AND VaiTro = N'BenhNhan';", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = maYeuCau;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = mucDich;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    tran.Rollback();
                                    return false;
                                }

                                maTaiKhoan = reader.GetInt32(0);
                                maBenhNhan = reader.GetInt32(1);
                                emailNhan = reader.GetString(2);
                                phienBanSnapshot = reader.GetInt64(3);
                            }
                        }

                        int maHoSo = 0;
                        string email = null;
                        string emailDaXacMinh = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT TOP (2) MaBenhNhan, Email, EmailDaXacMinh
                            FROM BenhNhan WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    tran.Rollback();
                                    return false;
                                }

                                maHoSo = reader.GetInt32(0);
                                email = reader.IsDBNull(1)
                                    ? null
                                    : reader.GetString(1);
                                emailDaXacMinh = reader.IsDBNull(2)
                                    ? null
                                    : reader.GetString(2);

                                if (maHoSo != maBenhNhan || reader.Read())
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        if (mucDich == MucDichXacMinhEmail)
                        {
                            if (!string.Equals(email, emailNhan, StringComparison.OrdinalIgnoreCase))
                            {
                                tran.Rollback();
                                return false;
                            }
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(emailDaXacMinh) ||
                                !string.Equals(emailDaXacMinh, emailNhan, StringComparison.OrdinalIgnoreCase))
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT VaiTro, TrangThai, DaXoa, PhienBanPhien
                            FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read() ||
                                    !string.Equals(reader.GetString(0), "BenhNhan", StringComparison.Ordinal) ||
                                    !reader.GetBoolean(1) ||
                                    reader.GetBoolean(2) ||
                                    reader.GetInt64(3) != phienBanSnapshot)
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        OTPDTO otpDangKhoa = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT
                                MaYeuCau, MaTaiKhoan, MaBenhNhan, MucDich, EmailNhan,
                                MaBamOTP, SaltOTP, PhienBanTaiKhoan, SoLanNhapSai,
                                LanGuiCuoi, HetHanLuc, DaXacThuc, DaSuDung, DaHuy, NgayTao
                            FROM YeuCauOTP WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaYeuCau = @MaYeuCau
                              AND MucDich = @MucDich
                              AND VaiTro = N'BenhNhan'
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

                                otpDangKhoa = DocOTP(reader);
                            }
                        }

                        if (otpDangKhoa == null)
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
                                    conn, tran, emailNhan) ||
                                TaiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                                    conn, tran, emailNhan, maTaiKhoan))
                            {
                                thongBao = "Không thể hoàn tất xác minh email lúc này. " +
                                    "Vui lòng liên hệ hỗ trợ.";
                                tran.Rollback();
                                return false;
                            }

                            using (SqlCommand cmd = new SqlCommand(@"
                                UPDATE BenhNhan
                                SET EmailDaXacMinh = @EmailNhan,
                                    EmailXacMinhLuc = @BayGio
                                WHERE MaBenhNhan = @MaBenhNhan
                                  AND MaTaiKhoan = @MaTaiKhoan
                                  AND Email = @EmailNhan;", conn, tran))
                            {
                                cmd.Parameters.Add("@EmailNhan", SqlDbType.NVarChar, 100)
                                    .Value = emailNhan;
                                cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                                    .Value = nowUtc;
                                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                                    .Value = maBenhNhan;
                                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                    .Value = maTaiKhoan;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    tran.Rollback();
                                    return false;
                                }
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
                        }
                        else
                        {
                            // Chỉ gia hạn một lần; replay không được gia hạn lại.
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
                Trace.TraceError("Lỗi xác thực OTP. Loại lỗi: {0}", ex.GetType().Name);
                otp = null;
                return false;
            }
        }

        public bool XacThucOTP(
            Guid maYeuCau,
            string mucDich,
            int maTaiKhoan,
            int maBenhNhan,
            string emailNhan,
            byte[] maBamOTPDaTinh,
            out OTPDTO otp,
            out string thongBao)
        {
            otp = null;
            thongBao = "Mã OTP không hợp lệ hoặc đã hết hiệu lực.";

            OTPDTO hienTai = LayYeuCauOTP(maYeuCau, mucDich);

            if (hienTai == null ||
                hienTai.MaTaiKhoan != maTaiKhoan ||
                hienTai.MaBenhNhan != maBenhNhan ||
                !string.Equals(
                    hienTai.EmailNhan,
                    (emailNhan ?? "").Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return XacThucOTP(
                maYeuCau,
                mucDich,
                maBamOTPDaTinh,
                out otp,
                out thongBao);
        }

        public bool HuyYeuCauOTP(Guid maYeuCau)
        {
            if (maYeuCau == Guid.Empty)
                return false;

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlCommand cmd = new SqlCommand(@"
                    UPDATE YeuCauOTP
                    SET DaHuy = 1
                    WHERE MaYeuCau = @MaYeuCau
                      AND DaSuDung = 0;", conn))
                {
                    cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                        .Value = maYeuCau;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi hủy OTP. Loại lỗi: {0}", ex.GetType().Name);
                return false;
            }
        }

        public bool HuyOTPTheoTaiKhoan(int maTaiKhoan, string mucDich)
        {
            if (maTaiKhoan <= 0)
                return false;

            string sql = @"
                UPDATE YeuCauOTP
                SET DaHuy = 1
                WHERE MaTaiKhoan = @MaTaiKhoan
                  AND DaSuDung = 0
                  AND DaHuy = 0";

            if (!string.IsNullOrWhiteSpace(mucDich))
                sql += " AND MucDich = @MucDich";

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                        .Value = maTaiKhoan;

                    if (!string.IsNullOrWhiteSpace(mucDich))
                        cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                            .Value = mucDich;

                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi hủy OTP theo tài khoản. Loại lỗi: {0}", ex.GetType().Name);
                return false;
            }
        }

        internal static void HuyOTPTheoTaiKhoan(
            SqlConnection conn,
            SqlTransaction tran,
            int maTaiKhoan,
            string mucDich)
        {
            if (conn == null || tran == null || maTaiKhoan <= 0)
                return;

            BatSetOptions(conn, tran);

            string sql = @"
                UPDATE YeuCauOTP
                SET DaHuy = 1
                WHERE MaTaiKhoan = @MaTaiKhoan
                  AND DaSuDung = 0
                  AND DaHuy = 0";

            if (!string.IsNullOrWhiteSpace(mucDich))
                sql += " AND MucDich = @MucDich";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                if (!string.IsNullOrWhiteSpace(mucDich))
                    cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                        .Value = mucDich;

                cmd.ExecuteNonQuery();
            }
        }

        internal static void DatLaiXacMinhEmail(
            SqlConnection conn,
            SqlTransaction tran,
            int maTaiKhoan)
        {
            if (conn == null || tran == null || maTaiKhoan <= 0)
                return;

            BatSetOptions(conn, tran);

            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE BenhNhan
                SET EmailDaXacMinh = NULL,
                    EmailXacMinhLuc = NULL
                WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;
                cmd.ExecuteNonQuery();
            }
        }

        internal static void DatLaiXacMinhEmailTheoBenhNhan(
            SqlConnection conn,
            SqlTransaction tran,
            int maBenhNhan)
        {
            if (conn == null || tran == null || maBenhNhan <= 0)
                return;

            BatSetOptions(conn, tran);

            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE BenhNhan
                SET EmailDaXacMinh = NULL,
                    EmailXacMinhLuc = NULL
                WHERE MaBenhNhan = @MaBenhNhan;", conn, tran))
            {
                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                    .Value = maBenhNhan;
                cmd.ExecuteNonQuery();
            }
        }

        public bool LayTrangThaiEmail(
            int maTaiKhoan,
            out string email,
            out string emailDaXacMinh,
            out DateTime? emailXacMinhLuc)
        {
            email = null;
            emailDaXacMinh = null;
            emailXacMinhLuc = null;

            if (maTaiKhoan <= 0)
                return false;

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP (2) Email, EmailDaXacMinh, EmailXacMinhLuc
                    FROM BenhNhan
                    WHERE MaTaiKhoan = @MaTaiKhoan;", conn))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                        .Value = maTaiKhoan;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        email = reader.IsDBNull(0) ? null : reader.GetString(0);
                        emailDaXacMinh = reader.IsDBNull(1) ? null : reader.GetString(1);
                        emailXacMinhLuc = reader.IsDBNull(2)
                            ? (DateTime?)null
                            : reader.GetDateTime(2);

                        return !reader.Read();
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi đọc trạng thái email. Loại lỗi: {0}", ex.GetType().Name);
                return false;
            }
        }

        public bool KiemTraVaTangRateLimit(
            byte[] usernameHash,
            byte[] emailHash,
            byte[] ipHash,
            DateTime nowUtc,
            int usernamePerHour,
            int usernamePerDay,
            int emailPerHour,
            int emailPerDay,
            int ipPerHour,
            int ipPerDay,
            out bool allowed,
            out string thongBao)
        {
            allowed = false;
            thongBao = "Yêu cầu quá nhiều. Vui lòng thử lại sau.";

            if (!HopLeHash(usernameHash) ||
                !HopLeHash(emailHash) ||
                !HopLeHash(ipHash))
            {
                return false;
            }

            List<KhoaRateLimit> danhSach = new List<KhoaRateLimit>();

            ThemKhoa(danhSach, "Username", usernameHash, "Hour", nowUtc, usernamePerHour);
            ThemKhoa(danhSach, "Username", usernameHash, "Day", nowUtc, usernamePerDay);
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
                Trace.TraceError("Lỗi rate limit OTP. Loại lỗi: {0}", ex.GetType().Name);
                allowed = false;
                return false;
            }
        }

        public bool DonDepHetHan(DateTime nowUtc, int batchSize)
        {
            if (batchSize <= 0)
                return false;

            try
            {
                using (SqlConnection conn = MoKetNoi())
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
                            DELETE TOP (@BatchSize)
                            FROM dbo.YeuCauOTP
                            WHERE HetHanLuc < @BayGio;", conn, tran))
                        {
                            cmd.Parameters.Add("@BatchSize", SqlDbType.Int)
                                .Value = batchSize;
                            cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                                .Value = nowUtc;
                            cmd.ExecuteNonQuery();
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            DELETE TOP (@BatchSize)
                            FROM dbo.OTPRateLimit
                            WHERE HetHanLuc < @BayGio;", conn, tran))
                        {
                            cmd.Parameters.Add("@BatchSize", SqlDbType.Int)
                                .Value = batchSize;
                            cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                                .Value = nowUtc;
                            cmd.ExecuteNonQuery();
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
                Trace.TraceError("Lỗi dọn OTP hết hạn. Loại lỗi: {0}", ex.GetType().Name);
                return false;
            }
        }

        private static void ThemKhoa(
            List<KhoaRateLimit> danhSach,
            string loai,
            byte[] hash,
            string cuaSo,
            DateTime nowUtc,
            int gioiHan)
        {
            DateTime batDauLuc = string.Equals(cuaSo, "Hour", StringComparison.Ordinal)
                ? new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, nowUtc.Hour, 0, 0, DateTimeKind.Utc)
                : new DateTime(nowUtc.Year, nowUtc.Month, nowUtc.Day, 0, 0, 0, DateTimeKind.Utc);

            DateTime hetHanLuc = string.Equals(cuaSo, "Hour", StringComparison.Ordinal)
                ? batDauLuc.AddHours(1).AddDays(1)
                : batDauLuc.AddDays(2);

            danhSach.Add(new KhoaRateLimit
            {
                Loai = loai,
                Hash = hash,
                CuaSo = cuaSo,
                BatDauLuc = batDauLuc,
                HetHanLuc = hetHanLuc,
                GioiHan = gioiHan
            });
        }

        private static bool LayAppLock(
            SqlConnection conn,
            SqlTransaction tran,
            string resource)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                DECLARE @KetQua int;
                EXEC @KetQua = sys.sp_getapplock
                    @Resource = @Resource,
                    @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction',
                    @LockTimeout = @LockTimeout;
                SELECT @KetQua;", conn, tran))
            {
                cmd.Parameters.Add("@Resource", SqlDbType.NVarChar, 255)
                    .Value = resource;
                cmd.Parameters.Add("@LockTimeout", SqlDbType.Int)
                    .Value = LockTimeoutMs;

                object ketQua = cmd.ExecuteScalar();
                return ketQua != null &&
                    ketQua != DBNull.Value &&
                    Convert.ToInt32(ketQua) >= 0;
            }
        }

        private static int? TangBoDem(
            SqlConnection conn,
            SqlTransaction tran,
            KhoaRateLimit khoa)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE dbo.OTPRateLimit
                SET SoLan = SoLan + 1
                OUTPUT inserted.SoLan
                WHERE KhoaLoai = @KhoaLoai
                  AND KhoaHash = @KhoaHash
                  AND CuaSo = @CuaSo
                  AND BatDauLuc = @BatDauLuc;", conn, tran))
            {
                cmd.Parameters.Add("@KhoaLoai", SqlDbType.VarChar, 20)
                    .Value = khoa.Loai;
                cmd.Parameters.Add("@KhoaHash", SqlDbType.VarBinary, 32)
                    .Value = khoa.Hash;
                cmd.Parameters.Add("@CuaSo", SqlDbType.VarChar, 10)
                    .Value = khoa.CuaSo;
                cmd.Parameters.Add("@BatDauLuc", SqlDbType.DateTime2)
                    .Value = khoa.BatDauLuc;

                object ketQua = cmd.ExecuteScalar();
                return ketQua == null || ketQua == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(ketQua);
            }
        }

        private static void ChenBoDem(
            SqlConnection conn,
            SqlTransaction tran,
            KhoaRateLimit khoa)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                INSERT INTO dbo.OTPRateLimit
                (KhoaLoai, KhoaHash, CuaSo, BatDauLuc, SoLan, HetHanLuc)
                VALUES
                (@KhoaLoai, @KhoaHash, @CuaSo, @BatDauLuc, 1, @HetHanLuc);", conn, tran))
            {
                cmd.Parameters.Add("@KhoaLoai", SqlDbType.VarChar, 20)
                    .Value = khoa.Loai;
                cmd.Parameters.Add("@KhoaHash", SqlDbType.VarBinary, 32)
                    .Value = khoa.Hash;
                cmd.Parameters.Add("@CuaSo", SqlDbType.VarChar, 10)
                    .Value = khoa.CuaSo;
                cmd.Parameters.Add("@BatDauLuc", SqlDbType.DateTime2)
                    .Value = khoa.BatDauLuc;
                cmd.Parameters.Add("@HetHanLuc", SqlDbType.DateTime2)
                    .Value = khoa.HetHanLuc;

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Không thể tạo bộ đếm rate limit.");
            }
        }

        private static long DemKhoaTrongCuaSo(
            SqlConnection conn,
            SqlTransaction tran,
            string cuaSo,
            DateTime batDauLuc)
        {
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT COUNT_BIG(*)
                FROM dbo.OTPRateLimit
                WHERE CuaSo = @CuaSo
                  AND BatDauLuc = @BatDauLuc;", conn, tran))
            {
                cmd.Parameters.Add("@CuaSo", SqlDbType.VarChar, 10)
                    .Value = cuaSo;
                cmd.Parameters.Add("@BatDauLuc", SqlDbType.DateTime2)
                    .Value = batDauLuc;

                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static OTPDTO DocOTP(SqlDataReader reader)
        {
            return new OTPDTO
            {
                MaYeuCau = reader.GetGuid(0),
                MaTaiKhoan = reader.GetInt32(1),
                MaBenhNhan = reader.GetInt32(2),
                MucDich = reader.GetString(3),
                EmailNhan = reader.GetString(4),
                MaBamOTP = (byte[])reader[5],
                SaltOTP = (byte[])reader[6],
                PhienBanTaiKhoan = reader.GetInt64(7),
                SoLanNhapSai = Convert.ToInt32(reader[8]),
                LanGuiCuoi = reader.GetDateTime(9),
                HetHanLuc = reader.GetDateTime(10),
                DaXacThuc = reader.GetBoolean(11),
                DaSuDung = reader.GetBoolean(12),
                DaHuy = reader.GetBoolean(13),
                NgayTao = reader.GetDateTime(14)
            };
        }

        private static bool SoSanhConstantTime(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int khacNhau = 0;

            for (int i = 0; i < a.Length; i++)
                khacNhau |= a[i] ^ b[i];

            return khacNhau == 0;
        }

        private static bool HopLeHash(byte[] hash)
        {
            return hash != null && hash.Length == 32;
        }

        private static bool LaMucDich(string mucDich)
        {
            return mucDich == MucDichXacMinhEmail ||
                mucDich == MucDichDatLaiMatKhau;
        }
    }
}
