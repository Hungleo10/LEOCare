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
    public sealed class BuoiKhamDaThayDoiException : InvalidOperationException
    {
        public BuoiKhamDaThayDoiException()
            : base("Thông tin lịch hẹn đã thay đổi. Vui lòng mở lại buổi khám.")
        {
        }
    }

    public class PhieuKhamDAL
    {
        public List<PhieuKhamDTO> LayDanhSach()
        {
            List<PhieuKhamDTO> danhSach = new List<PhieuKhamDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
            SELECT 
                pk.MaPhieuKham,
                pk.MaLichHen,
                bn.HoTen AS TenBenhNhan,
                bs.HoTen AS TenBacSi,
                pk.TrieuChung,
                pk.ChanDoan,
                pk.GhiChu,
                pk.NgayKham
            FROM PhieuKham pk
            INNER JOIN LichHen lh 
                ON pk.MaLichHen = lh.MaLichHen
            INNER JOIN BenhNhan bn 
                ON lh.MaBenhNhan = bn.MaBenhNhan
            INNER JOIN BacSi bs 
                ON lh.MaBacSi = bs.MaBacSi
            ORDER BY pk.NgayKham DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PhieuKhamDTO phieu = new PhieuKhamDTO
                            {
                                MaPhieuKham = Convert.ToInt32(reader["MaPhieuKham"]),
                                MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                                TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                TenBacSi = reader["TenBacSi"].ToString(),
                                TrieuChung = reader["TrieuChung"].ToString(),
                                ChanDoan = reader["ChanDoan"].ToString(),
                                GhiChu = reader["GhiChu"].ToString(),
                                NgayKham = Convert.ToDateTime(reader["NgayKham"])
                            };

                            danhSach.Add(phieu);
                        }
                    }
                }
            }

            return danhSach;
        }
        public bool Them(PhieuKhamDTO phieu)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    INSERT INTO PhieuKham
                    (MaLichHen, TrieuChung, ChanDoan, GhiChu, NgayKham)
                    VALUES
                    (@MaLichHen, @TrieuChung, @ChanDoan, @GhiChu, @NgayKham)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = phieu.MaLichHen;

                    cmd.Parameters.Add("@TrieuChung", SqlDbType.NVarChar).Value =
                        string.IsNullOrWhiteSpace(phieu.TrieuChung)
                            ? (object)DBNull.Value : phieu.TrieuChung.Trim();

                    cmd.Parameters.Add("@ChanDoan", SqlDbType.NVarChar).Value =
                        string.IsNullOrWhiteSpace(phieu.ChanDoan)
                            ? (object)DBNull.Value : phieu.ChanDoan.Trim();

                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar).Value =
                        string.IsNullOrWhiteSpace(phieu.GhiChu)
                            ? (object)DBNull.Value : phieu.GhiChu.Trim();

                    cmd.Parameters.Add("@NgayKham", SqlDbType.DateTime).Value = phieu.NgayKham;

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool CapNhat(PhieuKhamDTO phieu)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    UPDATE PhieuKham
                    SET MaLichHen = @MaLichHen,
                        TrieuChung = @TrieuChung,
                        ChanDoan = @ChanDoan,
                        GhiChu = @GhiChu,
                        NgayKham = @NgayKham
                    WHERE MaPhieuKham = @MaPhieuKham";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = phieu.MaPhieuKham;
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = phieu.MaLichHen;

                    cmd.Parameters.Add("@TrieuChung", SqlDbType.NVarChar).Value =
                        string.IsNullOrWhiteSpace(phieu.TrieuChung)
                            ? (object)DBNull.Value : phieu.TrieuChung.Trim();

                    cmd.Parameters.Add("@ChanDoan", SqlDbType.NVarChar).Value =
                        string.IsNullOrWhiteSpace(phieu.ChanDoan)
                            ? (object)DBNull.Value : phieu.ChanDoan.Trim();

                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar).Value =
                        string.IsNullOrWhiteSpace(phieu.GhiChu)
                            ? (object)DBNull.Value : phieu.GhiChu.Trim();

                    cmd.Parameters.Add("@NgayKham", SqlDbType.DateTime).Value = phieu.NgayKham;

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool Xoa(int maPhieuKham)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    DELETE FROM PhieuKham
                    WHERE MaPhieuKham = @MaPhieuKham";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool KiemTraPhieuKham(int maLichHen)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT COUNT(*)
                    FROM PhieuKham
                    WHERE MaLichHen = @MaLichHen";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;

                    conn.Open();

                    int ketQua = Convert.ToInt32(cmd.ExecuteScalar());

                    return ketQua > 0;
                }
            }
        }
        public PhieuKhamDTO LayTheoMaLichHen(int maLichHen)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT MaPhieuKham, MaLichHen,
                           TrieuChung, ChanDoan, GhiChu, NgayKham
                    FROM PhieuKham
                    WHERE MaLichHen = @MaLichHen";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new PhieuKhamDTO
                            {
                                MaPhieuKham = Convert.ToInt32(reader["MaPhieuKham"]),
                                MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                                TrieuChung = reader["TrieuChung"].ToString(),
                                ChanDoan = reader["ChanDoan"].ToString(),
                                GhiChu = reader["GhiChu"].ToString(),
                                NgayKham = Convert.ToDateTime(reader["NgayKham"])
                            };
                        }
                    }
                }
            }

            return null;
        }


        public PhieuKhamDTO LayKetQuaKhamCuaBacSi(
            int maLichHen,
            int maTaiKhoan)
        {
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return null;
            }

            return BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                DocKetQuaKhamCuaBacSi(conn, tran, maLichHen, maBacSi));
        }

        public List<LichHenDTO> LayTrangBuoiKhamChoBacSi(
            int maTaiKhoan, int? maLichXemKetQua, out PhieuKhamDTO ketQua)
        {
            PhieuKhamDTO phieu = null;
            var danhSach = BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
            {
                var lich = LichHenDAL.DocLichBuoiKhamChoBacSi(conn, tran, maBacSi);
                if (maLichXemKetQua.HasValue)
                {
                    phieu = DocKetQuaKhamCuaBacSi(conn, tran, maLichXemKetQua.Value, maBacSi);
                    if (phieu == null)
                        throw new UnauthorizedAccessException();
                }
                return lich;
            });
            ketQua = phieu;
            return danhSach;
        }

        private static PhieuKhamDTO DocKetQuaKhamCuaBacSi(
            SqlConnection conn, SqlTransaction tran, int maLichHen, int maBacSi)
        {
            string sql = @"
                SELECT
                    pk.MaPhieuKham,
                    pk.MaLichHen,
                    pk.TrieuChung,
                    pk.ChanDoan,
                    pk.GhiChu,
                    pk.NgayKham,
                    bn.HoTen AS TenBenhNhan,
                    bs.HoTen AS TenBacSi
                FROM PhieuKham pk
                INNER JOIN LichHen lh
                    ON pk.MaLichHen = lh.MaLichHen
                INNER JOIN BacSi bs
                    ON lh.MaBacSi = bs.MaBacSi
                INNER JOIN BenhNhan bn
                    ON lh.MaBenhNhan = bn.MaBenhNhan
                WHERE pk.MaLichHen = @MaLichHen
                  AND lh.MaBacSi = @MaBacSi
                  AND lh.TrangThai = N'Đã hoàn thành'";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaLichHen", SqlDbType.Int)
                    .Value = maLichHen;

                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new PhieuKhamDTO
                        {
                            MaPhieuKham = Convert.ToInt32(
                                reader["MaPhieuKham"]),

                            MaLichHen = Convert.ToInt32(
                                reader["MaLichHen"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            TrieuChung =
                                reader["TrieuChung"] == DBNull.Value
                                    ? ""
                                    : reader["TrieuChung"].ToString(),

                            ChanDoan =
                                reader["ChanDoan"] == DBNull.Value
                                    ? ""
                                    : reader["ChanDoan"].ToString(),

                            GhiChu =
                                reader["GhiChu"] == DBNull.Value
                                    ? ""
                                    : reader["GhiChu"].ToString(),

                            NgayKham = Convert.ToDateTime(
                                reader["NgayKham"])
                        };
                    }
                }
            }

            return null;
        }


        public List<PhieuKhamDTO> TimKiem(string tuKhoa)
        {
            List<PhieuKhamDTO> danhSach = new List<PhieuKhamDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
            SELECT 
                pk.MaPhieuKham,
                pk.MaLichHen,
                bn.HoTen AS TenBenhNhan,
                bs.HoTen AS TenBacSi,
                pk.TrieuChung,
                pk.ChanDoan,
                pk.GhiChu,
                pk.NgayKham
            FROM PhieuKham pk
            INNER JOIN LichHen lh
                ON pk.MaLichHen = lh.MaLichHen
            INNER JOIN BenhNhan bn
                ON lh.MaBenhNhan = bn.MaBenhNhan
            INNER JOIN BacSi bs
                ON lh.MaBacSi = bs.MaBacSi
            WHERE 
                bn.HoTen LIKE @TuKhoa
                OR bs.HoTen LIKE @TuKhoa
            ORDER BY pk.NgayKham DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 200)
                        .Value = "%" + (tuKhoa ?? "").Trim() + "%";

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            PhieuKhamDTO phieu = new PhieuKhamDTO
                            {
                                MaPhieuKham = Convert.ToInt32(reader["MaPhieuKham"]),
                                MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                                TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                TenBacSi = reader["TenBacSi"].ToString(),
                                TrieuChung = reader["TrieuChung"].ToString(),
                                ChanDoan = reader["ChanDoan"].ToString(),
                                GhiChu = reader["GhiChu"].ToString(),
                                NgayKham = Convert.ToDateTime(reader["NgayKham"])
                            };

                            danhSach.Add(phieu);
                        }
                    }
                }
            }

            return danhSach;
        }


        public List<PhieuKhamDTO> LayLichSuTheoTaiKhoan(int maTaiKhoan)
        {
            List<PhieuKhamDTO> danhSach = new List<PhieuKhamDTO>();

            string sql = @"
                SELECT
                    pk.MaPhieuKham,
                    pk.MaLichHen,
                    bn.HoTen AS TenBenhNhan,
                    bs.HoTen AS TenBacSi,
                    pk.TrieuChung,
                    pk.ChanDoan,
                    pk.GhiChu,
                    pk.NgayKham
                FROM PhieuKham pk
                INNER JOIN LichHen lh
                    ON pk.MaLichHen = lh.MaLichHen
                INNER JOIN BenhNhan bn
                    ON lh.MaBenhNhan = bn.MaBenhNhan
                INNER JOIN BacSi bs
                    ON lh.MaBacSi = bs.MaBacSi
                WHERE lh.MaBenhNhan = @MaBenhNhan
                ORDER BY pk.NgayKham DESC, pk.MaPhieuKham DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    int maBenhNhan = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BenhNhan");
                    cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSach.Add(new PhieuKhamDTO
                            {
                                MaPhieuKham = Convert.ToInt32(reader["MaPhieuKham"]),
                                MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                                TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                TenBacSi = reader["TenBacSi"].ToString(),
                                TrieuChung = reader["TrieuChung"].ToString(),
                                ChanDoan = reader["ChanDoan"].ToString(),
                                GhiChu = reader["GhiChu"].ToString(),
                                NgayKham = Convert.ToDateTime(reader["NgayKham"])
                            });
                        }
                    }

                    tran.Commit();
                }
            }

            return danhSach;
        }


        public bool HoanThanhBuoiKhamCuaBacSi(
            int maTaiKhoan,
            LichHenDTO lichDaHienThi,
            string trieuChung,
            string chanDoan,
            string ghiChu)
        {
            if (maTaiKhoan <= 0 || lichDaHienThi == null || lichDaHienThi.MaLichHen <= 0)
                return false;

            int maLichHen = lichDaHienThi.MaLichHen;
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Khóa theo thứ tự hồ sơ bác sĩ → tài khoản → lịch → phiếu.
                        int maBacSi = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BacSi");
                        LichHenDAL.KhoaLichHen(conn, tran, maLichHen, "BacSi", maBacSi);

                        var lichHienTai = LichHenDAL.DocChiTietLichCuaBacSi(conn, tran, maBacSi, maLichHen);
                        if (!lichDaHienThi.TrungThongTinBuoiKham(lichHienTai))
                            throw new BuoiKhamDaThayDoiException();

                        // 1. Kiểm tra lịch đã xác nhận, tới giờ và chưa có phiếu khám.
                        string sqlKiemTra = @"
                            DECLARE @BayGio datetime = GETDATE();
                            SELECT COUNT(*)
                            FROM LichHen lh
                            WHERE lh.MaLichHen = @MaLichHen
                                AND lh.TrangThai = N'Đã xác nhận'
                                AND (lh.NgayKham < CAST(@BayGio AS date)
                                     OR (lh.NgayKham = CAST(@BayGio AS date)
                                         AND lh.GioKham <= CAST(@BayGio AS time)))
                                AND NOT EXISTS (
                                  SELECT 1
                                  FROM PhieuKham pk
                                  WHERE pk.MaLichHen = lh.MaLichHen
                              )";

                        using (SqlCommand cmd =
                            new SqlCommand(sqlKiemTra, conn, tran))
                        {
                            cmd.Parameters.Add("@MaLichHen", SqlDbType.Int)
                                .Value = maLichHen;

                            int soLuong =
                                Convert.ToInt32(cmd.ExecuteScalar());

                            if (soLuong == 0)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        // 2. Tạo phiếu khám
                        string sqlThem = @"
                            INSERT INTO PhieuKham
                            (
                                MaLichHen,
                                TrieuChung,
                                ChanDoan,
                                GhiChu,
                                NgayKham
                            )
                            VALUES
                            (
                                @MaLichHen,
                                @TrieuChung,
                                @ChanDoan,
                                @GhiChu,
                                GETDATE()
                            )";

                        using (SqlCommand cmd =
                            new SqlCommand(sqlThem, conn, tran))
                        {
                            cmd.Parameters.Add("@MaLichHen", SqlDbType.Int)
                                .Value = maLichHen;

                            cmd.Parameters.Add("@TrieuChung", SqlDbType.NVarChar, -1)
                                .Value = string.IsNullOrWhiteSpace(trieuChung)
                                    ? (object)DBNull.Value
                                    : trieuChung.Trim();

                            cmd.Parameters.Add("@ChanDoan", SqlDbType.NVarChar, -1)
                                .Value = string.IsNullOrWhiteSpace(chanDoan)
                                    ? (object)DBNull.Value
                                    : chanDoan.Trim();

                            cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, -1)
                                .Value = string.IsNullOrWhiteSpace(ghiChu)
                                    ? (object)DBNull.Value
                                    : ghiChu.Trim();

                            int ketQua = cmd.ExecuteNonQuery();

                            if (ketQua <= 0)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        // 3. Cập nhật trạng thái lịch hẹn
                        string sqlCapNhat = @"
                            UPDATE LichHen
                            SET TrangThai = N'Đã hoàn thành'
                            WHERE MaLichHen = @MaLichHen
                              AND TrangThai = N'Đã xác nhận'";

                        using (SqlCommand cmd =
                            new SqlCommand(sqlCapNhat, conn, tran))
                        {
                            cmd.Parameters.Add("@MaLichHen", SqlDbType.Int)
                                .Value = maLichHen;

                            int ketQua = cmd.ExecuteNonQuery();

                            if (ketQua != 1)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        // 4. Hoàn tất giao dịch
                        tran.Commit();
                        return true;
                    }
                    catch when (tran.Connection != null)
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        public List<PhieuKhamDTO> LayDanhSachChoAdmin(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                return new List<PhieuKhamDTO>();

            return DocPhieuKhamChoAdmin(maTaiKhoan, DocDanhSachPhieuKham);
        }

        public List<PhieuKhamDTO> LayTrangPhieuKhamChoAdmin(int maTaiKhoan,
            int? maPhieuKham, out PhieuKhamDTO chiTiet)
        {
            PhieuKhamDTO phieu = null;
            var danhSach = DocPhieuKhamChoAdmin(maTaiKhoan, (conn, tran) =>
            {
                var ds = DocDanhSachPhieuKham(conn, tran);
                if (maPhieuKham.HasValue)
                    phieu = DocChiTietPhieuKham(conn, tran, maPhieuKham.Value);
                return ds;
            });
            chiTiet = phieu;
            return danhSach;
        }

        private static T DocPhieuKhamChoAdmin<T>(int maTaiKhoan,
            Func<SqlConnection, SqlTransaction, T> doc)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "Admin");
                    T ketQua = doc(conn, tran);
                    tran.Commit();
                    return ketQua;
                }
            }
        }

        private static List<PhieuKhamDTO> DocDanhSachPhieuKham(SqlConnection conn, SqlTransaction tran)
        {
            var danhSach = new List<PhieuKhamDTO>();
            string sql = @"
        SELECT
            pk.MaPhieuKham,
            pk.MaLichHen,
            lh.MaBacSi,
            bn.HoTen AS TenBenhNhan,
            bs.HoTen AS TenBacSi,
            pk.NgayKham

        FROM PhieuKham pk

        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen

        INNER JOIN BenhNhan bn
            ON lh.MaBenhNhan = bn.MaBenhNhan

        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi

        ORDER BY pk.NgayKham DESC,
                 pk.MaPhieuKham DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PhieuKhamDTO phieu = new PhieuKhamDTO
                        {
                            MaPhieuKham = Convert.ToInt32(
                                reader["MaPhieuKham"]),

                            MaLichHen = Convert.ToInt32(
                                reader["MaLichHen"]),

                            MaBacSi = Convert.ToInt32(reader["MaBacSi"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            NgayKham = Convert.ToDateTime(
                                reader["NgayKham"])
                        };

                        danhSach.Add(phieu);
                    }
                }
            }

            return danhSach;
        }
        public PhieuKhamDTO LayChiTietChoAdmin(int maPhieuKham, int maTaiKhoan)
        {
            if (maPhieuKham <= 0 || maTaiKhoan <= 0)
                return null;

            return DocPhieuKhamChoAdmin(maTaiKhoan, (conn, tran) =>
                DocChiTietPhieuKham(conn, tran, maPhieuKham));
        }

        private static PhieuKhamDTO DocChiTietPhieuKham(
            SqlConnection conn, SqlTransaction tran, int maPhieuKham)
        {
            string sql = @"
        SELECT
            pk.MaPhieuKham,
            pk.MaLichHen,
            bn.HoTen AS TenBenhNhan,
            bs.HoTen AS TenBacSi,
            pk.TrieuChung,
            pk.ChanDoan,
            pk.GhiChu,
            pk.NgayKham

        FROM PhieuKham pk

        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen

        INNER JOIN BenhNhan bn
            ON lh.MaBenhNhan = bn.MaBenhNhan

        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi

        WHERE pk.MaPhieuKham = @MaPhieuKham";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add(
                    "@MaPhieuKham",
                    SqlDbType.Int
                ).Value = maPhieuKham;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new PhieuKhamDTO
                        {
                            MaPhieuKham = Convert.ToInt32(
                                reader["MaPhieuKham"]),

                            MaLichHen = Convert.ToInt32(
                                reader["MaLichHen"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            TrieuChung =
                                reader["TrieuChung"].ToString(),

                            ChanDoan =
                                reader["ChanDoan"].ToString(),

                            GhiChu =
                                reader["GhiChu"].ToString(),

                            NgayKham = Convert.ToDateTime(
                                reader["NgayKham"])
                        };
                    }
                }
            }

            return null;
        }
        public List<PhieuKhamDTO> LayLichSuKhamBenhNhanChoBacSi(int maBenhNhan, int maTaiKhoan)
        {
            if (maBenhNhan <= 0 || maTaiKhoan <= 0)
                return new List<PhieuKhamDTO>();

            return BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                DocLichSuKhamChoBacSi(conn, tran, maBenhNhan, maBacSi));
        }

        internal static List<PhieuKhamDTO> DocLichSuKhamChoBacSi(
            SqlConnection conn, SqlTransaction tran, int maBenhNhan, int maBacSi)
        {
            var danhSach = new List<PhieuKhamDTO>();
            string sql = @"
        SELECT
            pk.MaPhieuKham,
            pk.MaLichHen,
            bn.HoTen AS TenBenhNhan,
            bs.HoTen AS TenBacSi,
            pk.TrieuChung,
            pk.ChanDoan,
            pk.GhiChu,
            pk.NgayKham

        FROM PhieuKham pk

        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen

        INNER JOIN BenhNhan bn
            ON lh.MaBenhNhan = bn.MaBenhNhan

        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi

        WHERE lh.MaBenhNhan = @MaBenhNhan
          AND lh.MaBacSi = @MaBacSi
          AND lh.TrangThai = N'Đã hoàn thành'

        ORDER BY pk.NgayKham DESC,
                 pk.MaPhieuKham DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        PhieuKhamDTO phieu = new PhieuKhamDTO
                        {
                            MaPhieuKham = Convert.ToInt32(
                                reader["MaPhieuKham"]),

                            MaLichHen = Convert.ToInt32(
                                reader["MaLichHen"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            TrieuChung =
                                reader["TrieuChung"].ToString(),

                            ChanDoan =
                                reader["ChanDoan"].ToString(),

                            GhiChu =
                                reader["GhiChu"].ToString(),

                            NgayKham = Convert.ToDateTime(
                                reader["NgayKham"])
                        };

                        danhSach.Add(phieu);
                    }
                }
            }

            return danhSach;
        }
    }
}
