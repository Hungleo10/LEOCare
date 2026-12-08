using QLPhongKham.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace QLPhongKham.DAL
{
    public partial class TaiKhoanDAL
    {
        /// <summary>
        /// Tìm chủ thể khôi phục theo username + email đã xác minh.
        /// Chỉ trả về khi đúng một tài khoản, đúng một hồ sơ, không liên kết chéo vai trò.
        /// </summary>
        public KhoiPhucChuTheDTO TimChuTheKhoiPhucTheoTenDangNhapVaEmail(
            string tenDangNhap,
            string email)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            email = (email ?? "").Trim();

            if (tenDangNhap.Length == 0 || email.Length == 0)
                return null;

            const string sql = @"
                SELECT TOP (2)
                    tk.MaTaiKhoan,
                    tk.TenDangNhap,
                    tk.VaiTro,
                    CASE
                        WHEN tk.VaiTro = N'BenhNhan' THEN bn.MaBenhNhan
                        ELSE bs.MaBacSi
                    END AS MaHoSo
                FROM TaiKhoan tk
                LEFT JOIN BenhNhan bn
                    ON tk.VaiTro = N'BenhNhan'
                   AND bn.MaTaiKhoan = tk.MaTaiKhoan
                LEFT JOIN BacSi bs
                    ON tk.VaiTro = N'BacSi'
                   AND bs.MaTaiKhoan = tk.MaTaiKhoan
                WHERE tk.TenDangNhap = @TenDangNhap
                  AND tk.TrangThai = 1
                  AND tk.DaXoa = 0
                  AND tk.VaiTro IN (N'BenhNhan', N'BacSi')
                  AND (
                        (tk.VaiTro = N'BenhNhan'
                         AND bn.Email = @Email
                         AND bn.EmailDaXacMinh = @Email)
                        OR
                        (tk.VaiTro = N'BacSi'
                         AND bs.Email = @Email
                         AND bs.EmailDaXacMinh = @Email)
                      )
                  AND NOT EXISTS (
                      SELECT 1 FROM BacSi x
                      WHERE tk.VaiTro = N'BenhNhan'
                        AND x.MaTaiKhoan = tk.MaTaiKhoan)
                  AND NOT EXISTS (
                      SELECT 1 FROM BenhNhan y
                      WHERE tk.VaiTro = N'BacSi'
                        AND y.MaTaiKhoan = tk.MaTaiKhoan);";

            try
            {
                using (SqlConnection conn = KetNoi.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50)
                        .Value = tenDangNhap;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                        .Value = email;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        KhoiPhucChuTheDTO chuThe = DocChuThe(reader, email);

                        // Nhiều hồ sơ hoặc nhiều tài khoản cùng khớp => không duy nhất.
                        if (reader.Read())
                            return null;

                        return chuThe;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi tìm chủ thể khôi phục theo username. Loại lỗi: {0}",
                    ex.GetType().Name);
                return null;
            }
        }

        /// <summary>
        /// Tìm chủ thể khôi phục theo email duy nhất.
        /// Dùng cho khôi phục tên đăng nhập; nhiều kết quả => không tự động khôi phục.
        /// </summary>
        public KhoiPhucChuTheDTO TimChuTheKhoiPhucTheoEmailDuyNhat(string email)
        {
            email = (email ?? "").Trim();

            if (email.Length == 0)
                return null;

            const string sql = @"
                SELECT TOP (2)
                    tk.MaTaiKhoan,
                    tk.TenDangNhap,
                    tk.VaiTro,
                    CASE
                        WHEN tk.VaiTro = N'BenhNhan' THEN bn.MaBenhNhan
                        ELSE bs.MaBacSi
                    END AS MaHoSo
                FROM TaiKhoan tk
                LEFT JOIN BenhNhan bn
                    ON tk.VaiTro = N'BenhNhan'
                   AND bn.MaTaiKhoan = tk.MaTaiKhoan
                LEFT JOIN BacSi bs
                    ON tk.VaiTro = N'BacSi'
                   AND bs.MaTaiKhoan = tk.MaTaiKhoan
                WHERE tk.TrangThai = 1
                  AND tk.DaXoa = 0
                  AND tk.VaiTro IN (N'BenhNhan', N'BacSi')
                  AND (
                        (tk.VaiTro = N'BenhNhan'
                         AND bn.Email = @Email
                         AND bn.EmailDaXacMinh = @Email)
                        OR
                        (tk.VaiTro = N'BacSi'
                         AND bs.Email = @Email
                         AND bs.EmailDaXacMinh = @Email)
                      )
                  AND NOT EXISTS (
                      SELECT 1 FROM BacSi x
                      WHERE tk.VaiTro = N'BenhNhan'
                        AND x.MaTaiKhoan = tk.MaTaiKhoan)
                  AND NOT EXISTS (
                      SELECT 1 FROM BenhNhan y
                      WHERE tk.VaiTro = N'BacSi'
                        AND y.MaTaiKhoan = tk.MaTaiKhoan);";

            try
            {
                using (SqlConnection conn = KetNoi.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                        .Value = email;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        KhoiPhucChuTheDTO chuThe = DocChuThe(reader, email);

                        if (reader.Read())
                            return null;

                        return chuThe;
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi tìm chủ thể khôi phục theo email. Loại lỗi: {0}",
                    ex.GetType().Name);
                return null;
            }
        }

        private static KhoiPhucChuTheDTO DocChuThe(SqlDataReader reader, string email)
        {
            if (reader.IsDBNull(0) || reader.IsDBNull(1) ||
                reader.IsDBNull(2) || reader.IsDBNull(3))
            {
                return null;
            }

            KhoiPhucChuTheDTO chuThe = new KhoiPhucChuTheDTO
            {
                MaTaiKhoan = reader.GetInt32(0),
                TenDangNhap = reader.GetString(1),
                VaiTro = reader.GetString(2),
                MaHoSo = reader.GetInt32(3),
                EmailDaXacMinh = email
            };

            return chuThe.HopLe ? chuThe : null;
        }

        /// <summary>
        /// Đặt lại mật khẩu bằng grant OTP đã xác thực, hỗ trợ Bệnh nhân và Bác sĩ.
        /// Thứ tự khóa: hồ sơ → tài khoản → OTP.
        /// </summary>
        public bool DatLaiMatKhauBangOTPKhoiPhuc(
            Guid maYeuCau,
            int maTaiKhoan,
            string vaiTro,
            int maHoSo,
            string emailNhan,
            long phienBanPhien,
            string matKhauHashMoi,
            string saltMoi,
            out string maLoi)
        {
            maLoi = "";
            emailNhan = (emailNhan ?? "").Trim();

            if (maYeuCau == Guid.Empty ||
                maTaiKhoan <= 0 ||
                (vaiTro != "BenhNhan" && vaiTro != "BacSi") ||
                maHoSo <= 0 ||
                string.IsNullOrWhiteSpace(emailNhan) ||
                phienBanPhien < 0 ||
                string.IsNullOrWhiteSpace(matKhauHashMoi) ||
                string.IsNullOrWhiteSpace(saltMoi))
            {
                maLoi = "RESET_ARG_INVALID";
                return false;
            }

            DateTime nowUtc = DateTime.UtcNow;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (!KiemTraHoSoDatLai(
                            conn, tran, maTaiKhoan, vaiTro, maHoSo, emailNhan, out maLoi))
                        {
                            tran.Rollback();
                            return false;
                        }

                        if (!KiemTraTaiKhoanDatLai(
                            conn, tran, maTaiKhoan, vaiTro, phienBanPhien, out maLoi))
                        {
                            tran.Rollback();
                            return false;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT
                                MaTaiKhoan, MaBenhNhan, MaBacSi, VaiTro, EmailNhan,
                                PhienBanTaiKhoan, DaXacThuc, DaSuDung, DaHuy,
                                HetHanLuc, SoLanNhapSai
                            FROM YeuCauOTP WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaYeuCau = @MaYeuCau
                              AND MucDich = @MucDich;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = maYeuCau;
                            cmd.Parameters.Add("@MucDich", SqlDbType.VarChar, 20)
                                .Value = OTPDAL.MucDichDatLaiMatKhau;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    maLoi = "RESET_GRANT_NOT_FOUND";
                                    tran.Rollback();
                                    return false;
                                }

                                int maTaiKhoanGrant = reader.GetInt32(0);
                                int? maBenhNhanGrant = reader.IsDBNull(1)
                                    ? (int?)null
                                    : reader.GetInt32(1);
                                int? maBacSiGrant = reader.IsDBNull(2)
                                    ? (int?)null
                                    : reader.GetInt32(2);

                                string vaiTroGrant = reader.GetString(3);
                                string emailGrant = reader.GetString(4);
                                long phienBanGrant = reader.GetInt64(5);
                                bool daXacThuc = reader.GetBoolean(6);
                                bool daSuDung = reader.GetBoolean(7);
                                bool daHuy = reader.GetBoolean(8);
                                DateTime hetHanLuc = reader.GetDateTime(9);
                                int soLanNhapSai = Convert.ToInt32(reader[10]);

                                int? maHoSoGrant = vaiTroGrant == "BacSi"
                                    ? maBacSiGrant
                                    : maBenhNhanGrant;

                                if (maTaiKhoanGrant != maTaiKhoan ||
                                    !string.Equals(vaiTroGrant, vaiTro, StringComparison.Ordinal) ||
                                    !maHoSoGrant.HasValue ||
                                    maHoSoGrant.Value != maHoSo ||
                                    !string.Equals(
                                        emailGrant,
                                        emailNhan,
                                        StringComparison.OrdinalIgnoreCase) ||
                                    phienBanGrant != phienBanPhien ||
                                    !daXacThuc ||
                                    daSuDung ||
                                    daHuy ||
                                    hetHanLuc <= nowUtc ||
                                    soLanNhapSai >= 5)
                                {
                                    maLoi = "RESET_GRANT_INVALID";
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE TaiKhoan
                            SET MatKhau = @MatKhau,
                                Salt = @Salt,
                                PhienBanPhien = PhienBanPhien + 1
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND VaiTro = @VaiTro
                              AND TrangThai = 1
                              AND DaXoa = 0
                              AND PhienBanPhien = @PhienBanPhien;", conn, tran))
                        {
                            cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar, 255)
                                .Value = matKhauHashMoi;
                            cmd.Parameters.Add("@Salt", SqlDbType.VarChar, 255)
                                .Value = saltMoi;
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20)
                                .Value = vaiTro;
                            cmd.Parameters.Add("@PhienBanPhien", SqlDbType.BigInt)
                                .Value = phienBanPhien;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                maLoi = "RESET_CONCURRENT";
                                tran.Rollback();
                                return false;
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE YeuCauOTP
                            SET DaSuDung = 1
                            WHERE MaYeuCau = @MaYeuCau
                              AND DaXacThuc = 1
                              AND DaSuDung = 0
                              AND DaHuy = 0
                              AND HetHanLuc > @BayGio;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaYeuCau", SqlDbType.UniqueIdentifier)
                                .Value = maYeuCau;
                            cmd.Parameters.Add("@BayGio", SqlDbType.DateTime2)
                                .Value = nowUtc;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                maLoi = "RESET_GRANT_USED";
                                tran.Rollback();
                                return false;
                            }
                        }

                        OTPDAL.HuyOTPTheoTaiKhoan(
                            conn, tran, maTaiKhoan, null);

                        tran.Commit();
                        maLoi = "RESET_OK";
                        return true;
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            if (tran.Connection != null)
                                tran.Rollback();
                        }
                        catch
                        {
                        }

                        SqlException sqlEx = ex as SqlException
                            ?? ex.InnerException as SqlException;

                        string chiTiet = "ExceptionType=" + ex.GetType().Name;

                        if (sqlEx != null)
                            chiTiet += "; SqlNumber=" + sqlEx.Number.ToString();

                        Trace.TraceError(
                            "LEOCare ResetPassword: DatLaiMatKhauBangOTPKhoiPhuc=false; " +
                            "MaLoi=RESET_SQL_EXCEPTION; {0}",
                            chiTiet);

                        maLoi = "RESET_SQL_EXCEPTION";
                        return false;
                    }
                }
            }
        }

        private static bool KiemTraHoSoDatLai(
            SqlConnection conn,
            SqlTransaction tran,
            int maTaiKhoan,
            string vaiTro,
            int maHoSo,
            string emailNhan,
            out string maLoi)
        {
            maLoi = "";

            string sql = vaiTro == "BenhNhan"
                ? @"SELECT TOP (2) MaBenhNhan, Email, EmailDaXacMinh
                    FROM BenhNhan WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaTaiKhoan = @MaTaiKhoan;"
                : @"SELECT TOP (2) MaBacSi, Email, EmailDaXacMinh
                    FROM BacSi WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaTaiKhoan = @MaTaiKhoan;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        maLoi = "RESET_PROFILE_NOT_FOUND";
                        return false;
                    }

                    int maHoSoDb = reader.GetInt32(0);
                    string email = reader.IsDBNull(1) ? null : reader.GetString(1);
                    string emailDaXacMinh = reader.IsDBNull(2) ? null : reader.GetString(2);

                    if (maHoSoDb != maHoSo || reader.Read())
                    {
                        maLoi = "RESET_PROFILE_NOT_UNIQUE";
                        return false;
                    }

                    if (!string.Equals(
                            (email ?? "").Trim(),
                            emailNhan,
                            StringComparison.OrdinalIgnoreCase) ||
                        string.IsNullOrWhiteSpace(emailDaXacMinh) ||
                        !string.Equals(
                            emailDaXacMinh.Trim(),
                            emailNhan,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        maLoi = "RESET_PROFILE_OR_EMAIL_INVALID";
                        return false;
                    }

                    return true;
                }
            }
        }

        private static bool KiemTraTaiKhoanDatLai(
            SqlConnection conn,
            SqlTransaction tran,
            int maTaiKhoan,
            string vaiTro,
            long phienBanPhien,
            out string maLoi)
        {
            maLoi = "";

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
                    .Value = maTaiKhoan;
                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20)
                    .Value = vaiTro;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        maLoi = "RESET_ACCOUNT_NOT_FOUND";
                        return false;
                    }

                    string vaiTroDb = reader.GetString(0);
                    bool trangThai = reader.GetBoolean(1);
                    bool daXoa = reader.GetBoolean(2);
                    long phienBanDb = reader.GetInt64(3);

                    if (!string.Equals(vaiTroDb, vaiTro, StringComparison.Ordinal) ||
                        !trangThai || daXoa ||
                        phienBanDb != phienBanPhien)
                    {
                        maLoi = "RESET_ACCOUNT_INVALID";
                        return false;
                    }

                    return true;
                }
            }
        }
    }
}
