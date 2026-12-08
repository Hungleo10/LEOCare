using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace QLPhongKham.DAL
{
    public partial class TaiKhoanDAL
    {
        public TaiKhoanDTO LayTheoTenDangNhap(string tenDangNhap)
        {
            string sql = @"
                SELECT MaTaiKhoan, TenDangNhap,
                       MatKhau, Salt, VaiTro, TrangThai, PhienBanPhien
                FROM TaiKhoan
                WHERE TenDangNhap = @TenDangNhap
                  AND TrangThai = 1 AND DaXoa = 0";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        TaiKhoanDTO tk = new TaiKhoanDTO();

                        tk.MaTaiKhoan = Convert.ToInt32(reader["MaTaiKhoan"]);
                        tk.TenDangNhap = reader["TenDangNhap"].ToString();
                        tk.MatKhauHash = reader["MatKhau"].ToString();

                        tk.Salt = reader["Salt"] == DBNull.Value
                            ? null
                            : reader["Salt"].ToString();

                        tk.VaiTro = reader["VaiTro"].ToString();
                        tk.TrangThai = Convert.ToBoolean(reader["TrangThai"]);
                        tk.PhienBanPhien = Convert.ToInt64(reader["PhienBanPhien"]);

                        return tk;
                    }
                }
            }

            return null;
        }

        public bool TonTaiTenDangNhap(string tenDangNhap)
        {
            const string sql = @"
                SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                conn.Open();
                return cmd.ExecuteScalar() != null;
            }
        }

        public bool EmailDaDuocXacMinhBoiTaiKhoanKhac(
            string email, int maTaiKhoan)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                return EmailDaDuocXacMinhBoiTaiKhoanKhac(
                    conn, null, email, maTaiKhoan);
            }
        }

        internal static bool EmailDaDuocXacMinhBoiTaiKhoanKhac(
            SqlConnection conn, SqlTransaction tran, string email, int maTaiKhoan)
        {
            string emailChuan = (email ?? "").Trim();

            if (emailChuan.Length == 0)
                return false;

            const string sql = @"
                SELECT COUNT_BIG(*)
                FROM (
                    SELECT MaTaiKhoan
                    FROM dbo.BenhNhan
                    WHERE EmailDaXacMinh IS NOT NULL
                      AND LOWER(LTRIM(RTRIM(EmailDaXacMinh))) =
                          LOWER(LTRIM(RTRIM(@Email)))
                    UNION ALL
                    SELECT MaTaiKhoan
                    FROM dbo.BacSi
                    WHERE EmailDaXacMinh IS NOT NULL
                      AND LOWER(LTRIM(RTRIM(EmailDaXacMinh))) =
                          LOWER(LTRIM(RTRIM(@Email)))
                ) AS HoSo
                INNER JOIN dbo.TaiKhoan tk
                    ON tk.MaTaiKhoan = HoSo.MaTaiKhoan
                WHERE tk.MaTaiKhoan <> @MaTaiKhoan
                  AND tk.DaXoa = 0
                  AND tk.VaiTro IN (N'BenhNhan', N'BacSi');";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                    .Value = emailChuan;
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        internal static bool KhoaEmailXacMinh(
            SqlConnection conn, SqlTransaction tran, string email)
        {
            if (conn == null)
                return false;

            string emailChuan = (email ?? "").Trim().ToLowerInvariant();

            if (emailChuan.Length == 0)
                return false;

            // Kiểm tra trước/không transaction không cần khóa.
            if (tran == null)
                return true;

            string resource = "LEOCare.EmailXacMinh." + emailChuan;

            if (resource.Length > 255)
                resource = resource.Substring(0, 255);

            using (SqlCommand cmd = new SqlCommand(@"
                DECLARE @KetQua int;
                EXEC @KetQua = sys.sp_getapplock
                    @Resource = @Resource, @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 5000;
                SELECT @KetQua;", conn, tran))
            {
                cmd.Parameters.Add("@Resource", SqlDbType.NVarChar, 255)
                    .Value = resource;

                object ketQua = cmd.ExecuteScalar();
                return ketQua != null &&
                    ketQua != DBNull.Value &&
                    Convert.ToInt32(ketQua) >= 0;
            }
        }

        // 2. Lấy danh sách tài khoản
        public List<TaiKhoanDTO> LayDanhSach()
        {
            List<TaiKhoanDTO> danhSach = new List<TaiKhoanDTO>();

            string sql = @"
                SELECT MaTaiKhoan, TenDangNhap, VaiTro, TrangThai
                FROM TaiKhoan
                ORDER BY MaTaiKhoan DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TaiKhoanDTO tk = new TaiKhoanDTO();

                        tk.MaTaiKhoan = Convert.ToInt32(reader["MaTaiKhoan"]);
                        tk.TenDangNhap = reader["TenDangNhap"].ToString();
                        tk.VaiTro = reader["VaiTro"].ToString();
                        tk.TrangThai = Convert.ToBoolean(reader["TrangThai"]);

                        danhSach.Add(tk);
                    }
                }
            }

            return danhSach;
        }

        // 3. Tìm kiếm tài khoản theo tên đăng nhập
        public List<TaiKhoanDTO> TimKiem(string tuKhoa)
        {
            List<TaiKhoanDTO> danhSach = new List<TaiKhoanDTO>();

            string sql = @"
                SELECT MaTaiKhoan, TenDangNhap, VaiTro, TrangThai
                FROM TaiKhoan
                WHERE TenDangNhap LIKE @TuKhoa
                ORDER BY MaTaiKhoan DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@TuKhoa", "%" + tuKhoa + "%");

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TaiKhoanDTO tk = new TaiKhoanDTO();

                        tk.MaTaiKhoan = Convert.ToInt32(reader["MaTaiKhoan"]);
                        tk.TenDangNhap = reader["TenDangNhap"].ToString();
                        tk.VaiTro = reader["VaiTro"].ToString();
                        tk.TrangThai = Convert.ToBoolean(reader["TrangThai"]);

                        danhSach.Add(tk);
                    }
                }
            }

            return danhSach;
        }

        // 4. Thêm tài khoản
        public bool ThemTaiKhoan(TaiKhoanDTO tk)
        {
            return ThemTaiKhoan(tk, null);
        }

        public bool ThemTaiKhoanChoAdmin(int maAdmin, TaiKhoanDTO tk)
        {
            if (tk == null || tk.VaiTro != "BacSi")
                return false;

            return ThemTaiKhoan(tk, maAdmin);
        }

        private bool ThemTaiKhoan(TaiKhoanDTO tk, int? maAdmin)
        {
            if (tk == null || string.Equals(tk.VaiTro?.Trim(), "BenhNhan", StringComparison.OrdinalIgnoreCase))
                return false;

            string sql = @"
                INSERT INTO TaiKhoan
                    (TenDangNhap, MatKhau, Salt, VaiTro, TrangThai, DaXoa)";
            sql += maAdmin.HasValue
                ? @"
                SELECT @TenDangNhap, @MatKhau, @Salt, @VaiTro, @TrangThai, 0
                WHERE NOT EXISTS (
                    SELECT 1 FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenDangNhap = @TenDangNhap
                )"
                : " VALUES (@TenDangNhap, @MatKhau, @Salt, @VaiTro, @TrangThai, 0)";

            return GhiTaiKhoan(maAdmin, (conn, tran) =>
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhau", tk.MatKhauHash);
                    cmd.Parameters.AddWithValue("@Salt", tk.Salt);
                    cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro);
                    cmd.Parameters.AddWithValue("@TrangThai", tk.TrangThai);
                    return cmd.ExecuteNonQuery() > 0;
                }
            });
        }

        // 5. Cập nhật vai trò tài khoản
        public bool CapNhatVaiTro(int maTaiKhoan, string vaiTro)
        {
            string sql = @"
                UPDATE TaiKhoan
                SET VaiTro = @VaiTro
                WHERE MaTaiKhoan = @MaTaiKhoan";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@VaiTro", vaiTro);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);

                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        tran.Rollback();
                        return false;
                    }

                    OTPDAL.HuyOTPTheoTaiKhoan(
                        conn, tran, maTaiKhoan, null);
                    tran.Commit();
                    return true;
                }
            }
        }

        // 6. Khóa hoặc mở khóa tài khoản
        public bool CapNhatTrangThai(int maTaiKhoan, bool trangThai)
        {
            string sql = @"
                UPDATE TaiKhoan
                SET PhienBanPhien = PhienBanPhien +
                        CASE WHEN @TrangThai = 0 THEN 1 ELSE 0 END,
                    TrangThai = @TrangThai
                WHERE MaTaiKhoan = @MaTaiKhoan";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);

                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        tran.Rollback();
                        return false;
                    }

                    OTPDAL.HuyOTPTheoTaiKhoan(
                        conn, tran, maTaiKhoan, null);
                    tran.Commit();
                    return true;
                }
            }
        }

        public bool CapNhatTrangThaiChoAdmin(int maAdmin, int maTaiKhoan, bool trangThai)
        {
            return GhiTaiKhoan(maAdmin, (conn, tran) =>
            {
                OTPDAL.BatSetOptions(conn, tran);

                const string sql = @"
                    UPDATE TaiKhoan
                    SET PhienBanPhien = PhienBanPhien +
                            CASE WHEN @TrangThai = 0 THEN 1 ELSE 0 END,
                        TrangThai = @TrangThai
                    WHERE MaTaiKhoan = @MaTaiKhoan
                      AND ISNULL(VaiTro, N'') <> N'Admin'
                      AND (@TrangThai = 1 OR MaTaiKhoan <> @MaAdmin)";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                    cmd.Parameters.Add("@MaAdmin", SqlDbType.Int).Value = maAdmin;
                    cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = trangThai;

                    if (cmd.ExecuteNonQuery() != 1)
                        return false;

                    OTPDAL.HuyOTPTheoTaiKhoan(
                        conn, tran, maTaiKhoan, null);
                    return true;
                }
            });
        }

        // Giữ khóa đọc trên tài khoản Admin đến khi kết thúc giao dịch; nhiều Admin
        // hợp lệ có thể đọc đồng thời. Mọi đường quản lý đều kiểm tra trước khi khóa đích.
        private static void XacMinhAdminDangHoatDong(
            SqlConnection conn, SqlTransaction tran, int maAdmin)
        {
            if (maAdmin <= 0)
                throw new UnauthorizedAccessException();

            const string sql = @"
                SELECT VaiTro
                FROM TaiKhoan WITH (HOLDLOCK)
                WHERE MaTaiKhoan = @MaAdmin AND TrangThai = 1 AND DaXoa = 0 AND VaiTro = N'Admin'";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaAdmin", SqlDbType.Int).Value = maAdmin;
                if (!string.Equals(cmd.ExecuteScalar() as string, "Admin", StringComparison.Ordinal))
                    throw new UnauthorizedAccessException();
            }
        }

        private static bool GhiTaiKhoan(
            int? maAdmin, Func<SqlConnection, SqlTransaction, bool> ghi)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                if (!maAdmin.HasValue)
                    return ghi(conn, null);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    XacMinhAdminDangHoatDong(conn, tran, maAdmin.Value);
                    if (!ghi(conn, tran))
                        return false;

                    tran.Commit();
                    return true;
                }
            }
        }

        // 7. Đổi mật khẩu
        public bool DoiMatKhau(
            int maTaiKhoan,
            string matKhauHash,
            string salt)
        {
            string sql = @"
                UPDATE TaiKhoan
                SET MatKhau = @MatKhau,
                    Salt = @Salt,
                    PhienBanPhien = PhienBanPhien + 1
                WHERE MaTaiKhoan = @MaTaiKhoan AND DaXoa = 0";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MatKhau", matKhauHash);
                    cmd.Parameters.AddWithValue("@Salt", salt);
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);

                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        tran.Rollback();
                        return false;
                    }

                    OTPDAL.HuyOTPTheoTaiKhoan(
                        conn, tran, maTaiKhoan, null);
                    tran.Commit();
                    return true;
                }
            }
        }


        // 8. Đăng ký tài khoản và hồ sơ bệnh nhân
        public bool ThemTaiKhoanVaHoSoBenhNhan(
            TaiKhoanDTO tk,
            BenhNhanDTO bn)
        {
            if (tk == null || tk.VaiTro != "BenhNhan" || bn == null)
                return false;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (!KhoaEmailXacMinh(conn, tran, bn.Email) ||
                            EmailDaDuocXacMinhBoiTaiKhoanKhac(
                                conn, tran, bn.Email, 0))
                        {
                            tran.Rollback();
                            return false;
                        }

                        int? maTaiKhoan = ThemTaiKhoanBenhNhan(conn, tran, tk);
                        if (!maTaiKhoan.HasValue)
                            return false;

                        // 2. Thêm hồ sơ bệnh nhân
                        string sqlBenhNhan = @"
                            INSERT INTO BenhNhan
                            (
                                MaTaiKhoan, HoTen, NgaySinh,
                                GioiTinh, SoDienThoai, Email, DiaChi
                            )
                            VALUES
                            (
                                @MaTaiKhoan, @HoTen, @NgaySinh,
                                @GioiTinh, @SoDienThoai, @Email, @DiaChi
                            );
                            SET @SoDongGhi = @@ROWCOUNT;";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlBenhNhan, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@MaTaiKhoan", maTaiKhoan.Value);

                            cmd.Parameters.AddWithValue(
                                "@HoTen", bn.HoTen);

                            cmd.Parameters.AddWithValue(
                                "@NgaySinh",
                                bn.NgaySinh.HasValue
                                    ? (object)bn.NgaySinh.Value
                                    : DBNull.Value);

                            cmd.Parameters.AddWithValue(
                                "@GioiTinh",
                                string.IsNullOrWhiteSpace(bn.GioiTinh)
                                    ? (object)DBNull.Value
                                    : bn.GioiTinh);

                            cmd.Parameters.AddWithValue(
                                "@SoDienThoai",
                                string.IsNullOrWhiteSpace(bn.SoDienThoai)
                                    ? (object)DBNull.Value
                                    : bn.SoDienThoai);

                            cmd.Parameters.AddWithValue(
                                "@Email",
                                string.IsNullOrWhiteSpace(bn.Email)
                                    ? (object)DBNull.Value
                                    : bn.Email);

                            cmd.Parameters.AddWithValue(
                                "@DiaChi",
                                string.IsNullOrWhiteSpace(bn.DiaChi)
                                    ? (object)DBNull.Value
                                    : bn.DiaChi);

                            var soDongGhi = cmd.Parameters.Add("@SoDongGhi", SqlDbType.Int);
                            soDongGhi.Direction = ParameterDirection.Output;
                            cmd.ExecuteNonQuery();
                            if ((int)soDongGhi.Value != 1)
                                return false;
                        }

                        // 3. Hoàn tất giao dịch
                        tran.Commit();

                        return true;
                    }
                    catch
                    {
                        // Nếu có lỗi, hoàn tác toàn bộ giao dịch
                        tran.Rollback();

                        throw;
                    }
                }
            }
        }

        public bool CapTaiKhoanChoBacSi(
            int maBacSi,
            TaiKhoanDTO taiKhoan)
        {
            return CapTaiKhoanChoBacSi(maBacSi, taiKhoan, null);
        }

        public bool CapTaiKhoanBenhNhanChoAdmin(int maAdmin, int maBenhNhan, TaiKhoanDTO tk)
        {
            if (maBenhNhan <= 0 || tk == null || tk.VaiTro != "BenhNhan" ||
                string.IsNullOrWhiteSpace(tk.TenDangNhap) ||
                string.IsNullOrWhiteSpace(tk.MatKhauHash) || string.IsNullOrWhiteSpace(tk.Salt))
                return false;

            return GhiTaiKhoan(maAdmin, (conn, tran) =>
            {
                OTPDAL.BatSetOptions(conn, tran);

                const string sqlHoSo = @"
                    SELECT 1 FROM BenhNhan WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaBenhNhan = @MaBenhNhan AND MaTaiKhoan IS NULL";
                using (var cmd = new SqlCommand(sqlHoSo, conn, tran))
                {
                    cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;
                    if (cmd.ExecuteScalar() == null)
                        return false;
                }

                int? maTaiKhoan = ThemTaiKhoanBenhNhan(conn, tran, tk);
                if (!maTaiKhoan.HasValue)
                    return false;

                const string sqlGan = @"
                    UPDATE BenhNhan SET MaTaiKhoan = @MaTaiKhoan
                    WHERE MaBenhNhan = @MaBenhNhan AND MaTaiKhoan IS NULL;
                    SET @SoDongGhi = @@ROWCOUNT;";
                using (var cmd = new SqlCommand(sqlGan, conn, tran))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan.Value;
                    cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;
                    var soDongGhi = cmd.Parameters.Add("@SoDongGhi", SqlDbType.Int);
                    soDongGhi.Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();

                    if ((int)soDongGhi.Value != 1)
                        return false;

                    OTPDAL.DatLaiXacMinhEmailTheoBenhNhan(
                        conn, tran, maBenhNhan);
                    OTPDAL.HuyOTPTheoTaiKhoan(
                        conn, tran, maTaiKhoan.Value, null);

                    return true;
                }
            });
        }

        private static int? ThemTaiKhoanBenhNhan(SqlConnection conn, SqlTransaction tran, TaiKhoanDTO tk)
        {
            const string sql = @"
                INSERT INTO TaiKhoan (TenDangNhap, MatKhau, Salt, VaiTro, TrangThai, DaXoa)
                SELECT @TenDangNhap, @MatKhau, @Salt, N'BenhNhan', @TrangThai, 0
                WHERE NOT EXISTS (
                    SELECT 1 FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenDangNhap = @TenDangNhap
                );
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (var cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@TenDangNhap", tk.TenDangNhap);
                cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar, 64).Value = tk.MatKhauHash;
                cmd.Parameters.Add("@Salt", SqlDbType.VarChar, 64).Value = tk.Salt;
                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = tk.TrangThai;
                int? maTaiKhoan = cmd.ExecuteScalar() as int?;
                return maTaiKhoan > 0 ? maTaiKhoan : null;
            }
        }

        public bool CapTaiKhoanBacSiChoAdmin(int maAdmin, int maBacSi, TaiKhoanDTO taiKhoan)
        {
            return CapTaiKhoanChoBacSi(maBacSi, taiKhoan, maAdmin);
        }

        private bool CapTaiKhoanChoBacSi(
            int maBacSi, TaiKhoanDTO taiKhoan, int? maAdmin)
        {
            if (maBacSi <= 0 || taiKhoan == null ||
                string.IsNullOrWhiteSpace(taiKhoan.TenDangNhap) ||
                string.IsNullOrWhiteSpace(taiKhoan.MatKhauHash) ||
                string.IsNullOrWhiteSpace(taiKhoan.Salt))
            {
                return false;
            }

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (maAdmin.HasValue)
                            XacMinhAdminDangHoatDong(conn, tran, maAdmin.Value);

                        // Khóa hồ sơ bác sĩ trong giao dịch
                        string sqlKiemTra = @"
                    SELECT MaTaiKhoan
                    FROM BacSi WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaBacSi = @MaBacSi";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlKiemTra, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@MaBacSi", maBacSi);

                            object ketQua = cmd.ExecuteScalar();

                            // Không tồn tại hoặc đã có tài khoản
                            if (ketQua == null ||
                                ketQua != DBNull.Value)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        // Kiểm tra tên đăng nhập trùng
                        string sqlTrung = @"
                    SELECT COUNT(*)
                    FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                    WHERE TenDangNhap = @TenDangNhap";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlTrung, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@TenDangNhap",
                                taiKhoan.TenDangNhap);

                            if (Convert.ToInt32(
                                cmd.ExecuteScalar()) > 0)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        // Tạo tài khoản bác sĩ
                        string sqlThem = @"
                    INSERT INTO TaiKhoan
                            (TenDangNhap, MatKhau, Salt,
                             VaiTro, TrangThai, DaXoa)
                        VALUES
                            (@TenDangNhap, @MatKhau, @Salt,
                             'BacSi', 1, 0);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int maTaiKhoan;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlThem, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@TenDangNhap",
                                taiKhoan.TenDangNhap);

                            cmd.Parameters.AddWithValue(
                                "@MatKhau",
                                taiKhoan.MatKhauHash);

                            cmd.Parameters.AddWithValue(
                                "@Salt",
                                taiKhoan.Salt);

                            maTaiKhoan = Convert.ToInt32(
                                cmd.ExecuteScalar());
                        }

                        // Liên kết tài khoản với bác sĩ
                        string sqlCapNhat = @"
                    UPDATE BacSi
                    SET MaTaiKhoan = @MaTaiKhoan
                    WHERE MaBacSi = @MaBacSi
                      AND MaTaiKhoan IS NULL";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlCapNhat, conn, tran))
                        {
                            cmd.Parameters.AddWithValue(
                                "@MaTaiKhoan", maTaiKhoan);

                            cmd.Parameters.AddWithValue(
                                "@MaBacSi", maBacSi);

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        tran.Commit();
                        return true;
                    }
                    catch when (!maAdmin.HasValue)
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool XoaTaiKhoan(int maTaiKhoan)
        {
            return XoaTaiKhoan(maTaiKhoan, null);
        }

        public bool XoaTaiKhoanChoAdmin(int maAdmin, int maTaiKhoan)
        {
            return XoaTaiKhoan(maTaiKhoan, maAdmin);
        }

        private bool XoaTaiKhoan(int maTaiKhoan, int? maAdmin)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        if (maAdmin.HasValue)
                            XacMinhAdminDangHoatDong(conn, tran, maAdmin.Value);

                        // Thứ tự khóa: hồ sơ → tài khoản → OTP.
                        OTPDAL.DatLaiXacMinhEmail(
                            conn, tran, maTaiKhoan);

                        using (SqlCommand cmdKhoaTaiKhoan = new SqlCommand(@"
                            SELECT 1
                            FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
                        {
                            cmdKhoaTaiKhoan.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;
                            cmdKhoaTaiKhoan.ExecuteScalar();
                        }

                        OTPDAL.HuyOTPTheoTaiKhoan(
                            conn, tran, maTaiKhoan, null);

                        // Gỡ liên kết tài khoản với bác sĩ
                        string sqlBacSi = @"
                    UPDATE BacSi
                    SET MaTaiKhoan = NULL
                    WHERE MaTaiKhoan = @MaTaiKhoan";

                        using (SqlCommand cmd = new SqlCommand(sqlBacSi, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                            cmd.ExecuteNonQuery();
                        }

                        // Gỡ liên kết tài khoản với bệnh nhân
                        string sqlBenhNhan = @"
                    UPDATE BenhNhan
                    SET MaTaiKhoan = NULL
                    WHERE MaTaiKhoan = @MaTaiKhoan";

                        using (SqlCommand cmd = new SqlCommand(sqlBenhNhan, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                            cmd.ExecuteNonQuery();
                        }

                        // Xóa tài khoản, không cho xóa Admin
                        string sqlXoa = @"
                    DELETE FROM TaiKhoan
                    WHERE MaTaiKhoan = @MaTaiKhoan
                      AND VaiTro IN ('BacSi', 'BenhNhan')";

                        int soDongXoa;

                        using (SqlCommand cmd = new SqlCommand(sqlXoa, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                            soDongXoa = cmd.ExecuteNonQuery();
                        }

                        if (soDongXoa != 1)
                        {
                            tran.Rollback();
                            return false;
                        }

                        tran.Commit();
                        return true;
                    }
                    catch (SqlException) when (!maAdmin.HasValue)
                    {
                        tran.Rollback();
                        return false;
                    }
                }
            }
        }

        public bool CapNhatThongTinTaiKhoan(
            int maTaiKhoan,
            string tenDangNhap,
            string matKhauHash,
            string salt)
        {
            return CapNhatThongTinTaiKhoan(maTaiKhoan, tenDangNhap, matKhauHash, salt, null);
        }

        public bool CapNhatThongTinTaiKhoanChoAdmin(
            int maAdmin, int maTaiKhoan, string tenDangNhap, string matKhauHash, string salt)
        {
            return CapNhatThongTinTaiKhoan(maTaiKhoan, tenDangNhap, matKhauHash, salt, maAdmin);
        }

        private bool CapNhatThongTinTaiKhoan(
            int maTaiKhoan, string tenDangNhap, string matKhauHash, string salt, int? maAdmin)
        {
            // Giữ khóa trên tên cần kiểm tra đến khi giao dịch quản lý kết thúc.
            string khoaTen = maAdmin.HasValue ? " WITH (UPDLOCK, HOLDLOCK)" : "";
            string sql = @"
                UPDATE TaiKhoan
                SET TenDangNhap = @TenDangNhap,
                    MatKhau = CASE
                        WHEN @MatKhau IS NULL THEN MatKhau
                        ELSE @MatKhau
                    END,
                    Salt = CASE
                        WHEN @MatKhau IS NULL THEN Salt
                        ELSE @Salt
                    END,
                    PhienBanPhien = PhienBanPhien +
                        CASE
                            WHEN @MatKhau IS NULL
                             AND TenDangNhap = @TenDangNhap
                            THEN 0
                            ELSE 1
                        END
                WHERE MaTaiKhoan = @MaTaiKhoan
                   AND DaXoa = 0
                   AND VaiTro IN ('BacSi', 'BenhNhan')
                   AND NOT EXISTS (
                       SELECT 1 FROM TaiKhoan" + khoaTen + @"
                      WHERE TenDangNhap = @TenDangNhap
                        AND MaTaiKhoan <> @MaTaiKhoan
                  )";

            return GhiTaiKhoan(maAdmin, (conn, tran) =>
            {
                OTPDAL.BatSetOptions(conn, tran);

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                    cmd.Parameters.Add("@MatKhau", SqlDbType.VarChar).Value =
                        (object)matKhauHash ?? DBNull.Value;
                    cmd.Parameters.Add("@Salt", SqlDbType.VarChar).Value =
                        (object)salt ?? DBNull.Value;

                    if (cmd.ExecuteNonQuery() != 1)
                        return false;

                    if (tran != null)
                        OTPDAL.HuyOTPTheoTaiKhoan(
                            conn, tran, maTaiKhoan, null);
                    else
                        new OTPDAL().HuyOTPTheoTaiKhoan(
                            maTaiKhoan, null);

                    return true;
                }
            });
        }
        public TaiKhoanDTO LayThongTinTaiKhoan(int maTaiKhoan)
        {
            return DocTheoMaTaiKhoan(maTaiKhoan, layMatKhau: false);
        }

        public TaiKhoanDTO LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            return DocTheoMaTaiKhoan(maTaiKhoan, layMatKhau: true);
        }

        private static TaiKhoanDTO DocTheoMaTaiKhoan(int maTaiKhoan, bool layMatKhau)
        {
            if (maTaiKhoan <= 0)
            {
                return null;
            }

            string sql = "SELECT MaTaiKhoan, TenDangNhap, VaiTro, TrangThai, PhienBanPhien"
                + (layMatKhau ? ", MatKhau, Salt" : "")
                + " FROM TaiKhoan WHERE MaTaiKhoan = @MaTaiKhoan AND DaXoa = 0";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var tk = new TaiKhoanDTO
                        {
                            MaTaiKhoan = Convert.ToInt32(
                                reader["MaTaiKhoan"]),

                            TenDangNhap =
                                reader["TenDangNhap"].ToString(),

                            VaiTro =
                                reader["VaiTro"].ToString(),

                            TrangThai = Convert.ToBoolean(reader["TrangThai"]),
                            PhienBanPhien = Convert.ToInt64(reader["PhienBanPhien"])
                        };
                        if (layMatKhau)
                        {
                            tk.MatKhauHash = reader["MatKhau"].ToString();
                            tk.Salt = reader["Salt"] as string;
                        }
                        return tk;
                    }
                }
            }

            return null;
        }
        // Salt dùng Base64url phân biệt hoa/thường; đối chiếu byte và độ dài khi ghi có điều kiện.
        private const string KiemTraMatKhauCu = @"
            AND DATALENGTH(MatKhau) = DATALENGTH(@MatKhauCu)
            AND CONVERT(varbinary(255), MatKhau) = CONVERT(varbinary(255), @MatKhauCu)
            AND DATALENGTH(Salt) = DATALENGTH(@SaltCu)
            AND CONVERT(varbinary(64), Salt) = CONVERT(varbinary(64), @SaltCu)";

        public bool NangCapMatKhau(TaiKhoanDTO taiKhoanCu, string matKhauHashMoi, string saltMoi)
        {
            const string sql = @"
                UPDATE TaiKhoan
                SET MatKhau = @MatKhauMoi, Salt = @SaltMoi
                WHERE MaTaiKhoan = @MaTaiKhoan
                  AND TenDangNhap = @TenDangNhap AND VaiTro = @VaiTro
                  AND PhienBanPhien = @PhienBanPhien
                  AND TrangThai = 1 AND DaXoa = 0" + KiemTraMatKhauCu + @";
                SET @SoDongGhi = @@ROWCOUNT;";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = taiKhoanCu.MaTaiKhoan;
                cmd.Parameters.AddWithValue("@TenDangNhap", taiKhoanCu.TenDangNhap);
                cmd.Parameters.AddWithValue("@VaiTro", taiKhoanCu.VaiTro);
                cmd.Parameters.Add("@PhienBanPhien", SqlDbType.BigInt).Value = taiKhoanCu.PhienBanPhien;
                cmd.Parameters.Add("@MatKhauCu", SqlDbType.VarChar, 255).Value = taiKhoanCu.MatKhauHash;
                cmd.Parameters.Add("@SaltCu", SqlDbType.VarChar, 64).Value = taiKhoanCu.Salt;
                cmd.Parameters.Add("@MatKhauMoi", SqlDbType.VarChar, 64).Value = matKhauHashMoi;
                cmd.Parameters.Add("@SaltMoi", SqlDbType.VarChar, 64).Value = saltMoi;
                var soDongGhi = cmd.Parameters.Add("@SoDongGhi", SqlDbType.Int);
                soDongGhi.Direction = ParameterDirection.Output;

                conn.Open();
                cmd.ExecuteNonQuery();
                return (int)soDongGhi.Value == 1;
            }
        }

        public bool DoiMatKhauChoBacSi(
    int maTaiKhoan,
    string matKhauHashCu,
    string saltCu,
    string matKhauHashMoi,
    string saltMoi)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (maTaiKhoan <= 0 ||
                string.IsNullOrWhiteSpace(matKhauHashCu) ||
                string.IsNullOrWhiteSpace(saltCu) ||
                string.IsNullOrWhiteSpace(matKhauHashMoi) ||
                string.IsNullOrWhiteSpace(saltMoi))
            {
                return false;
            }

            // 2. Câu lệnh cập nhật mật khẩu
            string sql = @"
                UPDATE TaiKhoan
                SET MatKhau = @MatKhauMoi,
                    Salt = @SaltMoi,
                    PhienBanPhien = PhienBanPhien + 1
                WHERE MaTaiKhoan = @MaTaiKhoan
                    AND VaiTro = N'BacSi'
                    AND TrangThai = 1 AND DaXoa = 0" + KiemTraMatKhauCu + @"
                    AND EXISTS (
                        SELECT 1
                        FROM BacSi bs
                        WHERE bs.MaTaiKhoan = @MaTaiKhoan
                    )";

            // 3. Kết nối SQL Server
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                cmd.Parameters.Add(
                    "@MatKhauCu", SqlDbType.VarChar, 255)
                    .Value = matKhauHashCu;

                cmd.Parameters.Add(
                    "@SaltCu", SqlDbType.VarChar, 64)
                    .Value = saltCu;

                cmd.Parameters.Add(
                    "@MatKhauMoi", SqlDbType.VarChar, 64)
                    .Value = matKhauHashMoi;

                cmd.Parameters.Add(
                    "@SaltMoi", SqlDbType.VarChar, 64)
                    .Value = saltMoi;

                conn.Open();

                // Chỉ thành công khi cập nhật đúng một tài khoản
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool DoiMatKhauTuXacNhan(
            int maTaiKhoan,
            string vaiTro,
            long phienBanPhien,
            string matKhauHashCu,
            string saltCu,
            string matKhauHashMoi,
            string saltMoi)
        {
            if (maTaiKhoan <= 0 ||
                phienBanPhien < 0 ||
                (vaiTro != "Admin" && vaiTro != "BacSi" && vaiTro != "BenhNhan") ||
                string.IsNullOrWhiteSpace(matKhauHashCu) ||
                string.IsNullOrWhiteSpace(saltCu) ||
                string.IsNullOrWhiteSpace(matKhauHashMoi) ||
                string.IsNullOrWhiteSpace(saltMoi))
            {
                return false;
            }

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Giữ thứ tự khóa hiện có: hồ sơ trước, tài khoản sau.
                        if ((vaiTro == "BacSi" || vaiTro == "BenhNhan") &&
                            !KiemTraDuyNhatHoSo(conn, tran, maTaiKhoan, vaiTro))
                        {
                            tran.Rollback();
                            return false;
                        }

                        const string sql = @"
                            UPDATE TaiKhoan
                            SET MatKhau = @MatKhauMoi,
                                Salt = @SaltMoi,
                                PhienBanPhien = PhienBanPhien + 1
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND VaiTro = @VaiTro
                              AND TrangThai = 1 AND DaXoa = 0
                              AND PhienBanPhien = @PhienBanPhien" + KiemTraMatKhauCu;

                        using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;
                            cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20)
                                .Value = vaiTro;
                            cmd.Parameters.Add("@PhienBanPhien", SqlDbType.BigInt)
                                .Value = phienBanPhien;
                            cmd.Parameters.Add("@MatKhauCu", SqlDbType.VarChar, 255)
                                .Value = matKhauHashCu;
                            cmd.Parameters.Add("@SaltCu", SqlDbType.VarChar, 64)
                                .Value = saltCu;
                            cmd.Parameters.Add("@MatKhauMoi", SqlDbType.VarChar, 64)
                                .Value = matKhauHashMoi;
                            cmd.Parameters.Add("@SaltMoi", SqlDbType.VarChar, 64)
                                .Value = saltMoi;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        OTPDAL.HuyOTPTheoTaiKhoan(
                            conn, tran, maTaiKhoan, null);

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
        }

        public bool DatLaiMatKhauBangOTP(
            Guid maYeuCau,
            int maTaiKhoan,
            int maBenhNhan,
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
                maBenhNhan <= 0 ||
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
                        int maHoSo = 0;
                        string email = null;
                        string emailDaXacMinh = null;

                        // Thứ tự khóa: hồ sơ → tài khoản → OTP.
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
                                    maLoi = "RESET_PROFILE_NOT_FOUND";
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

                                if (maHoSo != maBenhNhan ||
                                    reader.Read() ||
                                    !string.Equals(
                                        email,
                                        emailNhan,
                                        StringComparison.OrdinalIgnoreCase) ||
                                    !string.Equals(
                                        emailDaXacMinh,
                                        emailNhan,
                                        StringComparison.OrdinalIgnoreCase))
                                {
                                    maLoi = "RESET_PROFILE_OR_EMAIL_INVALID";
                                    tran.Rollback();
                                    return false;
                                }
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
                                    !string.Equals(
                                        reader.GetString(0),
                                        "BenhNhan",
                                        StringComparison.Ordinal) ||
                                    !reader.GetBoolean(1) ||
                                    reader.GetBoolean(2) ||
                                    reader.GetInt64(3) != phienBanPhien)
                                {
                                    maLoi = "RESET_ACCOUNT_INVALID";
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT MaTaiKhoan, MaBenhNhan, EmailNhan, PhienBanTaiKhoan,
                                   DaXacThuc, DaSuDung, DaHuy, HetHanLuc, SoLanNhapSai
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
                                if (!reader.Read() ||
                                    reader.GetInt32(0) != maTaiKhoan ||
                                    reader.GetInt32(1) != maBenhNhan ||
                                    !string.Equals(
                                        reader.GetString(2),
                                        emailNhan,
                                        StringComparison.OrdinalIgnoreCase) ||
                                    reader.GetInt64(3) != phienBanPhien ||
                                    !reader.GetBoolean(4) ||
                                    reader.GetBoolean(5) ||
                                    reader.GetBoolean(6) ||
                                    reader.GetDateTime(7) <= nowUtc ||
                                    Convert.ToInt32(reader[8]) >= 5)
                                {
                                    maLoi = "RESET_GRANT_INVALID";
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        int soDongTaiKhoan;

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE TaiKhoan
                            SET MatKhau = @MatKhau,
                                Salt = @Salt,
                                PhienBanPhien = PhienBanPhien + 1
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND VaiTro = N'BenhNhan'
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
                            cmd.Parameters.Add("@PhienBanPhien", SqlDbType.BigInt)
                                .Value = phienBanPhien;

                            soDongTaiKhoan = cmd.ExecuteNonQuery();
                        }

                        if (soDongTaiKhoan != 1)
                        {
                            maLoi = "RESET_CONCURRENT";
                            tran.Rollback();
                            return false;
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
                            "LEOCare ResetPassword: DatLaiMatKhauBangOTP=false; " +
                            "MaLoi=RESET_SQL_EXCEPTION; {0}",
                            chiTiet);

                        maLoi = "RESET_SQL_EXCEPTION";
                        return false;
                    }
                }
            }
        }

        private static bool KiemTraDuyNhatHoSo(
            SqlConnection conn,
            SqlTransaction tran,
            int maTaiKhoan,
            string vaiTro)
        {
            string sql = vaiTro == "BacSi"
                ? "SELECT TOP (2) MaBacSi FROM BacSi WITH (UPDLOCK, HOLDLOCK) WHERE MaTaiKhoan = @MaTaiKhoan"
                : "SELECT TOP (2) MaBenhNhan FROM BenhNhan WITH (UPDLOCK, HOLDLOCK) WHERE MaTaiKhoan = @MaTaiKhoan";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    int maHoSo = reader.GetInt32(0);
                    return maHoSo > 0 && !reader.Read();
                }
            }
        }

        // Chỉ dùng cho công cụ LEOCare.AdminRecovery.
        // Cập nhật một lần, có điều kiện; không tự retry.
        public bool DatLaiMatKhauAdmin(
            int maTaiKhoan,
            string tenDangNhap,
            long phienBanPhien,
            string matKhauHashCu,
            string saltCu,
            string matKhauHashMoi,
            string saltMoi)
        {
            if (maTaiKhoan <= 0 ||
                string.IsNullOrWhiteSpace(tenDangNhap) ||
                phienBanPhien < 0 ||
                string.IsNullOrWhiteSpace(matKhauHashCu) ||
                string.IsNullOrWhiteSpace(saltCu) ||
                string.IsNullOrWhiteSpace(matKhauHashMoi) ||
                string.IsNullOrWhiteSpace(saltMoi))
            {
                return false;
            }

            const string sql = @"
                UPDATE TaiKhoan
                SET MatKhau = @MatKhauMoi,
                    Salt = @SaltMoi,
                    PhienBanPhien = PhienBanPhien + 1
                WHERE MaTaiKhoan = @MaTaiKhoan
                  AND TenDangNhap = @TenDangNhap
                  AND VaiTro = N'Admin'
                  AND TrangThai = 1
                  AND DaXoa = 0
                  AND PhienBanPhien = @PhienBanPhien" + KiemTraMatKhauCu;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50)
                    .Value = tenDangNhap;
                cmd.Parameters.Add("@PhienBanPhien", SqlDbType.BigInt)
                    .Value = phienBanPhien;
                cmd.Parameters.Add("@MatKhauCu", SqlDbType.VarChar, 255)
                    .Value = matKhauHashCu;
                cmd.Parameters.Add("@SaltCu", SqlDbType.VarChar, 64)
                    .Value = saltCu;
                cmd.Parameters.Add("@MatKhauMoi", SqlDbType.VarChar, 64)
                    .Value = matKhauHashMoi;
                cmd.Parameters.Add("@SaltMoi", SqlDbType.VarChar, 64)
                    .Value = saltMoi;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }

}
