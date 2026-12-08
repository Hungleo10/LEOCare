using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.DAL
{
    public class BenhNhanDAL
    {
        public List<BenhNhanDTO> LayDanhSach()
        {
            List<BenhNhanDTO> danhSach = new List<BenhNhanDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                string sql = @"
                    SELECT MaBenhNhan, MaTaiKhoan, HoTen,
                           NgaySinh, GioiTinh, SoDienThoai,
                           Email, DiaChi
                    FROM BenhNhan
                    ORDER BY MaBenhNhan;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BenhNhanDTO bn = new BenhNhanDTO();

                        bn.MaBenhNhan =
                            Convert.ToInt32(reader["MaBenhNhan"]);

                        if (reader["MaTaiKhoan"] != DBNull.Value)
                        {
                            bn.MaTaiKhoan =
                                Convert.ToInt32(reader["MaTaiKhoan"]);
                        }

                        bn.HoTen = reader["HoTen"].ToString();

                        if (reader["NgaySinh"] != DBNull.Value)
                        {
                            bn.NgaySinh =
                                Convert.ToDateTime(reader["NgaySinh"]);
                        }

                        bn.GioiTinh =
                           reader["GioiTinh"] == DBNull.Value
                           ? ""
                           : reader["GioiTinh"].ToString();

                        bn.SoDienThoai =
                            reader["SoDienThoai"] == DBNull.Value
                            ? ""
                            : reader["SoDienThoai"].ToString();

                        bn.Email =
                            reader["Email"] == DBNull.Value
                            ? ""
                            : reader["Email"].ToString();

                        bn.DiaChi =
                            reader["DiaChi"] == DBNull.Value
                            ? ""
                            : reader["DiaChi"].ToString();

                        danhSach.Add(bn);


                    }
                }
            }
            return danhSach;
        }
        public bool Them(BenhNhanDTO bn)
        {
            return Them(bn, null);
        }

        public bool ThemBenhNhanChoAdmin(int maAdmin, BenhNhanDTO bn)
        {
            return Them(bn, maAdmin);
        }

        private bool Them(BenhNhanDTO bn, int? maAdmin)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                OTPDAL.BatSetOptions(conn, tran);

                string sql = @"
                    INSERT INTO BenhNhan
                    (
                        MaTaiKhoan, HoTen, NgaySinh,
                        GioiTinh, SoDienThoai, Email, DiaChi
                    )
                    VALUES
                    (
                        @MaTaiKhoan, @HoTen, @NgaySinh,
                        @GioiTinh, @SoDienThoai, @Email, @DiaChi
                    );";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaTaiKhoan",
                        !maAdmin.HasValue && bn.MaTaiKhoan.HasValue
                            ? (object)bn.MaTaiKhoan.Value
                            : DBNull.Value
                    );

                    cmd.Parameters.AddWithValue("@HoTen", bn.HoTen);

                    cmd.Parameters.AddWithValue(
                        "@NgaySinh",
                        bn.NgaySinh.HasValue
                            ? (object)bn.NgaySinh.Value
                            : DBNull.Value
                    );

                    cmd.Parameters.AddWithValue(
                       "@GioiTinh",
                       string.IsNullOrWhiteSpace(bn.GioiTinh)
                           ? (object)DBNull.Value
                           : bn.GioiTinh
                   );

                    cmd.Parameters.AddWithValue(
                        "@SoDienThoai",
                        string.IsNullOrWhiteSpace(bn.SoDienThoai)
                            ? (object)DBNull.Value
                            : bn.SoDienThoai
                    );

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        string.IsNullOrWhiteSpace(bn.Email)
                            ? (object)DBNull.Value
                            : bn.Email
                    );

                    cmd.Parameters.AddWithValue(
                        "@DiaChi",
                        string.IsNullOrWhiteSpace(bn.DiaChi)
                            ? (object)DBNull.Value
                            : bn.DiaChi
                    );

                    return cmd.ExecuteNonQuery() > 0;
                }
            }, out _);
        }
        public bool CapNhat(BenhNhanDTO bn)
        {
            return CapNhat(bn, null);
        }

        public bool CapNhatBenhNhanChoAdmin(int maAdmin, BenhNhanDTO bn)
        {
            return CapNhat(bn, maAdmin);
        }

        private bool CapNhat(BenhNhanDTO bn, int? maAdmin)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                OTPDAL.BatSetOptions(conn, tran);

                int? maTaiKhoanCu = null;
                string emailCu = null;

                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT MaTaiKhoan, Email
                    FROM BenhNhan WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaBenhNhan = @MaBenhNhan;", conn, tran))
                {
                    cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                        .Value = bn.MaBenhNhan;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        maTaiKhoanCu = reader.IsDBNull(0)
                            ? (int?)null
                            : reader.GetInt32(0);
                        emailCu = reader.IsDBNull(1)
                            ? null
                            : reader.GetString(1);
                    }
                }

                int? maTaiKhoanMoi = maAdmin.HasValue
                    ? maTaiKhoanCu
                    : bn.MaTaiKhoan;

                string sql = "UPDATE BenhNhan SET " +
                    (maAdmin.HasValue ? "" : "MaTaiKhoan = @MaTaiKhoanMoi, ") + @"
                         HoTen = @HoTen,
                        NgaySinh = @NgaySinh,
                        GioiTinh = @GioiTinh,
                        SoDienThoai = @SoDienThoai,
                        Email = @Email,
                        DiaChi = @DiaChi,
                        EmailDaXacMinh = CASE
                            WHEN ISNULL(Email, N'') <> ISNULL(@Email, N'')
                              OR ISNULL(MaTaiKhoan, -1) <> ISNULL(@MaTaiKhoanMoi, -1)
                            THEN NULL
                            ELSE EmailDaXacMinh
                        END,
                        EmailXacMinhLuc = CASE
                            WHEN ISNULL(Email, N'') <> ISNULL(@Email, N'')
                              OR ISNULL(MaTaiKhoan, -1) <> ISNULL(@MaTaiKhoanMoi, -1)
                            THEN NULL
                            ELSE EmailXacMinhLuc
                        END
                    WHERE MaBenhNhan = @MaBenhNhan;";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaBenhNhan", bn.MaBenhNhan
                    );

                    cmd.Parameters.Add("@MaTaiKhoanMoi", SqlDbType.Int).Value =
                        (object)maTaiKhoanMoi ?? DBNull.Value;

                    cmd.Parameters.AddWithValue("@HoTen", bn.HoTen);

                    cmd.Parameters.AddWithValue(
                        "@NgaySinh",
                        bn.NgaySinh.HasValue
                            ? (object)bn.NgaySinh.Value
                            : DBNull.Value
                    );

                    cmd.Parameters.AddWithValue(
                        "@GioiTinh",
                        string.IsNullOrWhiteSpace(bn.GioiTinh)
                            ? (object)DBNull.Value
                            : bn.GioiTinh
                    );

                    cmd.Parameters.AddWithValue(
                        "@SoDienThoai",
                        string.IsNullOrWhiteSpace(bn.SoDienThoai)
                            ? (object)DBNull.Value
                            : bn.SoDienThoai
                    );

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        string.IsNullOrWhiteSpace(bn.Email)
                            ? (object)DBNull.Value
                            : bn.Email
                    );

                    cmd.Parameters.AddWithValue(
                        "@DiaChi",
                        string.IsNullOrWhiteSpace(bn.DiaChi)
                            ? (object)DBNull.Value
                            : bn.DiaChi
                    );

                    if (cmd.ExecuteNonQuery() != 1)
                        return false;

                    bool doiEmail = !string.Equals(
                        emailCu ?? "",
                        bn.Email ?? "",
                        StringComparison.OrdinalIgnoreCase);
                    bool doiTaiKhoan = maTaiKhoanCu != maTaiKhoanMoi;

                    if (doiEmail || doiTaiKhoan)
                    {
                        if (tran != null)
                        {
                            OTPDAL.DatLaiXacMinhEmailTheoBenhNhan(
                                conn, tran, bn.MaBenhNhan);

                            if (maTaiKhoanCu.HasValue)
                                OTPDAL.HuyOTPTheoTaiKhoan(
                                    conn, tran, maTaiKhoanCu.Value, null);

                            if (maTaiKhoanMoi.HasValue)
                                OTPDAL.HuyOTPTheoTaiKhoan(
                                    conn, tran, maTaiKhoanMoi.Value, null);
                        }
                        else
                        {
                            if (maTaiKhoanCu.HasValue)
                                new OTPDAL().HuyOTPTheoTaiKhoan(
                                    maTaiKhoanCu.Value, null);

                            if (maTaiKhoanMoi.HasValue)
                                new OTPDAL().HuyOTPTheoTaiKhoan(
                                    maTaiKhoanMoi.Value, null);
                        }
                    }

                    return true;
                }
            }, out _);
        }
        public bool Xoa(int maBenhNhan)
        {
            return Xoa(maBenhNhan, null);
        }

        public bool XoaBenhNhanChoAdmin(int maAdmin, int maBenhNhan)
        {
            return Xoa(maBenhNhan, maAdmin);
        }

        private bool Xoa(int maBenhNhan, int? maAdmin)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                OTPDAL.BatSetOptions(conn, tran);

                string sql = @"
                     DELETE FROM BenhNhan
                     WHERE MaBenhNhan = @MaBenhNhan AND MaTaiKhoan IS NULL;
                     IF @@ROWCOUNT = 0 AND EXISTS (
                         SELECT 1 FROM BenhNhan WHERE MaBenhNhan = @MaBenhNhan AND MaTaiKhoan IS NOT NULL)
                         THROW 50001, N'Hồ sơ bệnh nhân còn liên kết tài khoản.', 1;";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaBenhNhan", maBenhNhan
                    );

                    return cmd.ExecuteNonQuery() > 0;
                }

            }, out _);
        }


        public BenhNhanDTO LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            bool trungLienKet;
            return LayTheoMaTaiKhoan(maTaiKhoan, false, out trungLienKet);
        }

        public BenhNhanDTO TraCuuHoSoBaoMat(int maTaiKhoan, out bool trungLienKet)
        {
            return LayTheoMaTaiKhoan(maTaiKhoan, true, out trungLienKet);
        }

        private BenhNhanDTO LayTheoMaTaiKhoan(
            int maTaiKhoan, bool kiemTraTrung, out bool trungLienKet)
        {
            trungLienKet = false;
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string cotVaNguon = @"
                           MaBenhNhan, MaTaiKhoan, HoTen,
                           NgaySinh, GioiTinh, SoDienThoai,
                           Email, DiaChi
                     FROM BenhNhan
                     WHERE MaTaiKhoan = @MaTaiKhoan";

                // Kiểm tra số bản ghi trước khi đọc dữ liệu của một hồ sơ cụ thể.
                string sql = kiemTraTrung
                    ? "SELECT HoSo.*, COUNT(*) OVER () AS SoLienKet FROM (SELECT TOP (2)" + cotVaNguon + ") AS HoSo"
                    : "SELECT" + cotVaNguon;

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (kiemTraTrung && reader.GetInt32(reader.GetOrdinal("SoLienKet")) > 1)
                            {
                                trungLienKet = true;
                                return null;
                            }

                            BenhNhanDTO bn = new BenhNhanDTO();

                            bn.MaBenhNhan =
                                Convert.ToInt32(reader["MaBenhNhan"]);

                            bn.MaTaiKhoan =
                                Convert.ToInt32(reader["MaTaiKhoan"]);

                            bn.HoTen = reader["HoTen"].ToString();

                            if (reader["NgaySinh"] != DBNull.Value)
                            {
                                bn.NgaySinh =
                                    Convert.ToDateTime(reader["NgaySinh"]);
                            }

                            bn.GioiTinh =
                                reader["GioiTinh"] == DBNull.Value
                                ? ""
                                : reader["GioiTinh"].ToString();

                            bn.SoDienThoai =
                                reader["SoDienThoai"] == DBNull.Value
                                ? ""
                                : reader["SoDienThoai"].ToString();

                            bn.Email =
                                reader["Email"] == DBNull.Value
                                ? ""
                                : reader["Email"].ToString();

                            bn.DiaChi =
                                reader["DiaChi"] == DBNull.Value
                                ? ""
                                : reader["DiaChi"].ToString();

                            return bn;
                        }
                    }
                }
            }

            return null;
        }


        public bool CapNhatHoSoCaNhan(int maTaiKhoan, BenhNhanDTO bn)
        {
            return CapNhatHoSoCaNhan(maTaiKhoan, null, bn);
        }

        public bool CapNhatHoSoCaNhan(int maTaiKhoan, int? maBenhNhanDaXacMinh, BenhNhanDTO bn)
        {
            if (bn == null)
                return false;

            string sql = @"
            UPDATE BenhNhan
            SET HoTen = @HoTen,
                NgaySinh = @NgaySinh,
                GioiTinh = @GioiTinh,
                SoDienThoai = @SoDienThoai,
                DiaChi = @DiaChi
             WHERE MaBenhNhan = @MaHoSo AND MaTaiKhoan = @MaTaiKhoan;";

            return BacSiDAL.GhiHoSoCaNhan(maTaiKhoan, maBenhNhanDaXacMinh, "BenhNhan", sql, cmd =>
            {
                OTPDAL.BatSetOptions(cmd.Connection, cmd.Transaction);

                cmd.Parameters.AddWithValue("@HoTen", bn.HoTen.Trim());

                cmd.Parameters.AddWithValue(
                    "@NgaySinh",
                    bn.NgaySinh.HasValue ? (object)bn.NgaySinh.Value : DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@GioiTinh",
                    string.IsNullOrWhiteSpace(bn.GioiTinh) ? (object)DBNull.Value : bn.GioiTinh.Trim());

                cmd.Parameters.AddWithValue(
                    "@SoDienThoai",
                    string.IsNullOrWhiteSpace(bn.SoDienThoai) ? (object)DBNull.Value : bn.SoDienThoai.Trim());

                cmd.Parameters.AddWithValue(
                    "@DiaChi",
                    string.IsNullOrWhiteSpace(bn.DiaChi) ? (object)DBNull.Value : bn.DiaChi.Trim());
            }, out _);
        }
        public bool DoiEmailCaNhan(
            int maTaiKhoan,
            int maBenhNhan,
            string emailCu,
            string emailMoi,
            long phienBanPhien,
            string matKhauHashCu,
            string saltCu)
        {
            if (maTaiKhoan <= 0 ||
                maBenhNhan <= 0 ||
                string.IsNullOrWhiteSpace(emailMoi) ||
                string.IsNullOrWhiteSpace(matKhauHashCu) ||
                string.IsNullOrWhiteSpace(saltCu))
            {
                return false;
            }

            emailCu = (emailCu ?? "").Trim();
            emailMoi = emailMoi.Trim();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        int maHoSo = 0;
                        string emailHienTai = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT TOP (2) MaBenhNhan, Email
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
                                emailHienTai = reader.IsDBNull(1)
                                    ? ""
                                    : reader.GetString(1);

                                if (maHoSo != maBenhNhan || reader.Read())
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        if (!string.Equals(
                            emailHienTai,
                            emailCu,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            tran.Rollback();
                            return false;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT VaiTro, TrangThai, DaXoa, PhienBanPhien, MatKhau, Salt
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
                                    reader.GetInt64(3) != phienBanPhien ||
                                    reader.IsDBNull(4) ||
                                    reader.IsDBNull(5) ||
                                    !string.Equals(reader.GetString(4), matKhauHashCu, StringComparison.Ordinal) ||
                                    !string.Equals(reader.GetString(5), saltCu, StringComparison.Ordinal))
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        if (!TaiKhoanDAL.KhoaEmailXacMinh(
                                conn, tran, emailMoi) ||
                            TaiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                                conn, tran, emailMoi, maTaiKhoan))
                        {
                            tran.Rollback();
                            return false;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE BenhNhan
                            SET Email = @EmailMoi,
                                EmailDaXacMinh = NULL,
                                EmailXacMinhLuc = NULL
                            WHERE MaBenhNhan = @MaBenhNhan
                              AND MaTaiKhoan = @MaTaiKhoan
                              AND ISNULL(Email, N'') = @EmailCu;", conn, tran))
                        {
                            cmd.Parameters.Add("@EmailMoi", SqlDbType.NVarChar, 100)
                                .Value = emailMoi;
                            cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                                .Value = maBenhNhan;
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;
                            cmd.Parameters.Add("@EmailCu", SqlDbType.NVarChar, 100)
                                .Value = emailCu;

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

        public int DemSoLuong()
        {
            string sql = "SELECT COUNT(*) FROM BenhNhan";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public List<BenhNhanBacSiDTO> LayDanhSachChoBacSi(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                return new List<BenhNhanBacSiDTO>();

            return DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                DocDanhSachChoBacSi(conn, tran, maBacSi));
        }

        public List<BenhNhanBacSiDTO> LayTrangQuanLyChoBacSi(int maTaiKhoan,
            int? maBenhNhan, string tab, out BenhNhanBacSiDTO hoSo,
            out List<PhieuKhamDTO> lichSu, out List<DonThuocDTO> donThuoc,
            out Dictionary<int, List<ChiTietDonThuocHienThiDTO>> chiTietTheoDon)
        {
            hoSo = null;
            lichSu = null;
            donThuoc = null;
            chiTietTheoDon = null;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    int maBacSi = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BacSi");
                    var danhSach = DocDanhSachChoBacSi(conn, tran, maBacSi);
                    if (maBenhNhan.HasValue)
                    {
                        hoSo = danhSach.Find(bn => bn.MaBenhNhan == maBenhNhan.Value);
                        if (hoSo == null)
                            throw new UnauthorizedAccessException();

                        if (tab == "history")
                            lichSu = PhieuKhamDAL.DocLichSuKhamChoBacSi(conn, tran, maBenhNhan.Value, maBacSi);
                        else if (tab == "rx")
                        {
                            donThuoc = DonThuocDAL.DocDanhSachDonChoBacSi(conn, tran, maBenhNhan.Value, maBacSi);
                            chiTietTheoDon = ChiTietDonThuocDAL.DocChiTietChoBacSi(
                                conn, tran, maBacSi, maBenhNhan: maBenhNhan.Value)
                                .GroupBy(ct => ct.MaDonThuoc)
                                .ToDictionary(nhom => nhom.Key, nhom => nhom.ToList());
                        }
                    }

                    tran.Commit();
                    return danhSach;
                }
            }
        }

        internal static T DocChoBacSi<T>(int maTaiKhoan, Func<SqlConnection, SqlTransaction, int, T> doc)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    int maBacSi = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BacSi");
                    T ketQua = doc(conn, tran, maBacSi);
                    tran.Commit();
                    return ketQua;
                }
            }
        }

        private static List<BenhNhanBacSiDTO> DocDanhSachChoBacSi(
            SqlConnection conn, SqlTransaction tran, int maBacSi)
        {
            var danhSach = new List<BenhNhanBacSiDTO>();
            string sql = @"
        SELECT
            bn.MaBenhNhan,
            bn.HoTen,
            bn.NgaySinh,
            bn.GioiTinh,
            bn.SoDienThoai,

            COUNT(DISTINCT pk.MaPhieuKham) AS SoLuotKham,

            COUNT(DISTINCT CASE
                WHEN MONTH(pk.NgayKham) = MONTH(GETDATE())
                 AND YEAR(pk.NgayKham) = YEAR(GETDATE())
                THEN pk.MaPhieuKham
            END) AS SoLuotKhamThangNay,

            MAX(pk.NgayKham) AS NgayKhamGanNhat

        FROM BenhNhan bn

        INNER JOIN LichHen lh
            ON bn.MaBenhNhan = lh.MaBenhNhan

        INNER JOIN PhieuKham pk
            ON lh.MaLichHen = pk.MaLichHen

        WHERE lh.MaBacSi = @MaBacSi
          AND lh.TrangThai = N'Đã hoàn thành'

        GROUP BY
            bn.MaBenhNhan,
            bn.HoTen,
            bn.NgaySinh,
            bn.GioiTinh,
            bn.SoDienThoai

        ORDER BY NgayKhamGanNhat DESC,
                 bn.MaBenhNhan DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BenhNhanBacSiDTO bn =
                            new BenhNhanBacSiDTO();

                        bn.MaBenhNhan =
                            Convert.ToInt32(reader["MaBenhNhan"]);

                        bn.HoTen =
                            reader["HoTen"].ToString();

                        bn.NgaySinh =
                            reader["NgaySinh"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["NgaySinh"]);

                        bn.GioiTinh =
                            reader["GioiTinh"].ToString();

                        bn.SoDienThoai =
                            reader["SoDienThoai"].ToString();

                        bn.SoLuotKham =
                            Convert.ToInt32(reader["SoLuotKham"]);

                        bn.SoLuotKhamThangNay =
                            Convert.ToInt32(
                                reader["SoLuotKhamThangNay"]);

                        bn.NgayKhamGanNhat =
                            reader["NgayKhamGanNhat"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(
                                reader["NgayKhamGanNhat"]);

                        danhSach.Add(bn);
                    }
                }
            }

            return danhSach;
        }
    }
}
