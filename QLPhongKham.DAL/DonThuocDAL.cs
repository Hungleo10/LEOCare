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
    public sealed class LoiNghiepVuDonThuoc : InvalidOperationException
    {
        public LoiNghiepVuDonThuoc(string thongBao) : base(thongBao)
        {
        }
    }

    public class DonThuocDAL
    {
        public List<DonThuocDTO> LayDanhSach()
        {
            List<DonThuocDTO> danhSach = new List<DonThuocDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {

                string sql = @"SELECT MaDonThuoc, MaPhieuKham,
                                  NgayKeDon, GhiChu, TrangThai
                           FROM DonThuoc
                           ORDER BY MaDonThuoc DESC";


                SqlCommand cmd = new SqlCommand(sql, conn);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DonThuocDTO donThuoc = new DonThuocDTO
                        {
                            MaDonThuoc = Convert.ToInt32(reader["MaDonThuoc"]),
                            MaPhieuKham = Convert.ToInt32(reader["MaPhieuKham"]),
                            NgayKeDon = Convert.ToDateTime(reader["NgayKeDon"]),

                            GhiChu = reader["GhiChu"] == DBNull.Value
                                ? null
                                : reader["GhiChu"].ToString(),

                            TrangThai = reader["TrangThai"].ToString()

                        };

                        danhSach.Add(donThuoc);
                    }
                }
            }

            return danhSach;
        }



        public DonThuocDTO LayTheoMaPhieuKham(
            int maPhieuKham, int maTaiKhoan)
        {
            return LayDonThuocChoBenhNhan(maPhieuKham, maTaiKhoan, false, out _);
        }

        public DonThuocDTO LayDonThuocVaChiTietChoBenhNhan(
            int maPhieuKham, int maTaiKhoan, out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            return LayDonThuocChoBenhNhan(maPhieuKham, maTaiKhoan, true, out chiTiet);
        }

        private DonThuocDTO LayDonThuocChoBenhNhan(
            int maPhieuKham, int maTaiKhoan, bool layChiTiet,
            out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            chiTiet = new List<ChiTietDonThuocHienThiDTO>();
            string sql = @"
        SELECT
            dt.MaDonThuoc,
            dt.MaPhieuKham,
            dt.NgayKeDon,
            dt.GhiChu,
            dt.TrangThai
        FROM PhieuKham pk
        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen
        LEFT JOIN DonThuoc dt
            ON dt.MaPhieuKham = pk.MaPhieuKham
           AND dt.TrangThai = N'HoanTat'
        WHERE pk.MaPhieuKham = @MaPhieuKham
          AND lh.MaBenhNhan = @MaBenhNhan";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    int maBenhNhan = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BenhNhan");
                    cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                    cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;

                    DonThuocDTO donThuoc = null;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            if (layChiTiet)
                                throw new UnauthorizedAccessException();
                        }
                        else if (reader["MaDonThuoc"] != DBNull.Value)
                        {
                            donThuoc = new DonThuocDTO
                            {
                                MaDonThuoc = Convert.ToInt32(reader["MaDonThuoc"]),
                                MaPhieuKham = maPhieuKham,
                                NgayKeDon = Convert.ToDateTime(reader["NgayKeDon"]),
                                GhiChu = reader["GhiChu"] == DBNull.Value ? null : reader["GhiChu"].ToString(),
                                TrangThai = reader["TrangThai"].ToString()
                            };
                        }
                    }

                    // SERIALIZABLE giữ đầu đơn ở trạng thái đã đọc tới khi đọc xong các dòng.
                    if (layChiTiet && donThuoc != null)
                        chiTiet = ChiTietDonThuocDAL.LayChiTietDonDaHoanTat(
                            conn, tran, donThuoc.MaDonThuoc, maBenhNhan);

                    tran.Commit();
                    return donThuoc;
                }
            }
        }


        // Thêm đơn thuốc
        public bool Them(DonThuocDTO donThuoc)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"INSERT INTO DonThuoc
                               (MaPhieuKham, NgayKeDon, GhiChu)
                               VALUES (@MaPhieuKham, @NgayKeDon, @GhiChu)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int)
                    .Value = donThuoc.MaPhieuKham;

                cmd.Parameters.Add("@NgayKeDon", SqlDbType.DateTime)
                    .Value = donThuoc.NgayKeDon;

                cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500)
                    .Value = string.IsNullOrWhiteSpace(donThuoc.GhiChu)
                        ? (object)DBNull.Value
                        : donThuoc.GhiChu;

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Cập nhật đơn thuốc

        public bool CapNhat(DonThuocDTO donThuoc)
        {
            if (donThuoc == null || donThuoc.MaDonThuoc <= 0)
                return false;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
            UPDATE DonThuoc
            SET GhiChu = @GhiChu
            WHERE MaDonThuoc = @MaDonThuoc
              AND MaPhieuKham = @MaPhieuKham
              AND TrangThai = N'BanNhap'";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int)
                        .Value = donThuoc.MaDonThuoc;

                    cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int)
                        .Value = donThuoc.MaPhieuKham;

                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500)
                        .Value = string.IsNullOrWhiteSpace(donThuoc.GhiChu)
                            ? (object)DBNull.Value
                            : donThuoc.GhiChu;

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }


        // Xóa đơn thuốc
        public bool Xoa(int maDonThuoc)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"DELETE FROM DonThuoc
                               WHERE MaDonThuoc = @MaDonThuoc";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int)
                    .Value = maDonThuoc;

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public List<PhieuKhamDonThuocDTO> LayDanhSachPhieuKhamChuaKeDon()
        {
            List<PhieuKhamDonThuocDTO> danhSach = new List<PhieuKhamDonThuocDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT 
                        pk.MaPhieuKham,
                        bn.HoTen AS TenBenhNhan,
                        bs.HoTen AS TenBacSi,
                        pk.NgayKham
                    FROM PhieuKham pk
                    INNER JOIN LichHen lh ON pk.MaLichHen = lh.MaLichHen
                    INNER JOIN BenhNhan bn ON lh.MaBenhNhan = bn.MaBenhNhan
                    INNER JOIN BacSi bs ON lh.MaBacSi = bs.MaBacSi
                    LEFT JOIN DonThuoc dt ON pk.MaPhieuKham = dt.MaPhieuKham
                    WHERE dt.MaDonThuoc IS NULL
                    ORDER BY pk.NgayKham DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSach.Add(new PhieuKhamDonThuocDTO
                            {
                                MaPhieuKham = Convert.ToInt32(reader["MaPhieuKham"]),
                                TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                TenBacSi = reader["TenBacSi"].ToString(),
                                NgayKham = Convert.ToDateTime(reader["NgayKham"])
                            });
                        }
                    }
                }
            }

            return danhSach;
        }

        public bool KiemTraQuyenKeDonCuaBacSi(
            int maPhieuKham,
            int maTaiKhoan)
        {
            if (maPhieuKham <= 0 || maTaiKhoan <= 0)
                return false;

            string sql = @"
                SELECT COUNT(1)
                FROM PhieuKham pk
                INNER JOIN LichHen lh
                    ON pk.MaLichHen = lh.MaLichHen
                INNER JOIN BacSi bs
                    ON lh.MaBacSi = bs.MaBacSi
                INNER JOIN TaiKhoan tk
                    ON bs.MaTaiKhoan = tk.MaTaiKhoan
                WHERE pk.MaPhieuKham = @MaPhieuKham
                  AND bs.MaTaiKhoan = @MaTaiKhoan
                  AND tk.VaiTro = N'BacSi'
                  AND lh.TrangThai = N'Đã hoàn thành'
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM DonThuoc dt
                      WHERE dt.MaPhieuKham = pk.MaPhieuKham
                  )";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int)
                    .Value = maPhieuKham;

                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool TaoDonThuocChoBacSi(
            DonThuocDTO donThuoc,
            int maTaiKhoan)
        {
            if (donThuoc == null ||
                donThuoc.MaPhieuKham <= 0 ||
                maTaiKhoan <= 0)
            {
                return false;
            }

            string sql = @"
                INSERT INTO DonThuoc
                (
                    MaPhieuKham,
                    NgayKeDon,
                    GhiChu
                )
                SELECT
                    pk.MaPhieuKham,
                    @NgayKeDon,
                    @GhiChu
                FROM PhieuKham pk
                WHERE pk.MaPhieuKham = @MaPhieuKham
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM DonThuoc dt WITH (UPDLOCK, HOLDLOCK)
                      WHERE dt.MaPhieuKham = pk.MaPhieuKham
                  )";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    int maBacSi = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BacSi");
                    KhoaPhieuKhamCuaBacSi(conn, tran, donThuoc.MaPhieuKham, maBacSi);
                    cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = donThuoc.MaPhieuKham;
                    cmd.Parameters.Add("@NgayKeDon", SqlDbType.DateTime).Value = donThuoc.NgayKeDon;
                    cmd.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 500)
                        .Value = string.IsNullOrWhiteSpace(donThuoc.GhiChu)
                            ? (object)DBNull.Value
                            : donThuoc.GhiChu;

                    if (cmd.ExecuteNonQuery() != 1)
                        return false;

                    tran.Commit();
                    return true;
                }
            }
        }

        public List<PhieuKhamDonThuocDTO> LayPhieuKhamChuaKeDonCuaBacSi(
            int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                return new List<PhieuKhamDonThuocDTO>();

            return BenhNhanDAL.DocChoBacSi(maTaiKhoan, DocPhieuKhamChuaKeDonCuaBacSi);
        }

        private static List<PhieuKhamDonThuocDTO> DocPhieuKhamChuaKeDonCuaBacSi(
            SqlConnection conn, SqlTransaction tran, int maBacSi)
        {
            List<PhieuKhamDonThuocDTO> danhSach =
                new List<PhieuKhamDonThuocDTO>();

            string sql = @"
        SELECT
            pk.MaPhieuKham,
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
        WHERE lh.MaBacSi = @MaBacSi
          AND lh.TrangThai = N'Đã hoàn thành'
          AND NOT EXISTS
          (
              SELECT 1
              FROM DonThuoc dt
              WHERE dt.MaPhieuKham = pk.MaPhieuKham
          )
        ORDER BY pk.NgayKham DESC,
                 pk.MaPhieuKham DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new PhieuKhamDonThuocDTO
                        {
                            MaPhieuKham =
                                Convert.ToInt32(reader["MaPhieuKham"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            NgayKham =
                                Convert.ToDateTime(reader["NgayKham"])
                        });
                    }
                }
            }

            return danhSach;
        }

        public List<DonThuocDTO> LayDanhSachDonThuocCuaBacSi(
            int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                return new List<DonThuocDTO>();

            return BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                DocDanhSachDonThuocCuaBacSi(conn, tran, maBacSi));
        }

        public List<DonThuocDTO> LayTrangKeDonChoBacSi(int maTaiKhoan, int? maDonThuoc,
            out List<PhieuKhamDonThuocDTO> phieuKham, out DonThuocDTO donDangChon,
            out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            List<PhieuKhamDonThuocDTO> danhSachPhieu = null;
            List<ChiTietDonThuocHienThiDTO> danhSachChiTiet = null;
            DonThuocDTO don = null;
            var danhSach = BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
            {
                danhSachPhieu = DocPhieuKhamChuaKeDonCuaBacSi(conn, tran, maBacSi);
                var ds = DocDanhSachDonThuocCuaBacSi(conn, tran, maBacSi);
                if (maDonThuoc.HasValue)
                {
                    don = ds.Find(x => x.MaDonThuoc == maDonThuoc.Value);
                    if (don == null)
                        throw new UnauthorizedAccessException();

                    danhSachChiTiet = ChiTietDonThuocDAL.DocChiTietChoBacSi(
                        conn, tran, maBacSi, maDonThuoc: don.MaDonThuoc);
                }
                return ds;
            });
            phieuKham = danhSachPhieu;
            donDangChon = don;
            chiTiet = danhSachChiTiet;
            return danhSach;
        }

        public DonThuocDTO LayDonVaChiTietChoBacSi(int maTaiKhoan, int maDonThuoc,
            out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            List<ChiTietDonThuocHienThiDTO> danhSachChiTiet = null;
            var don = BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
            {
                var ketQua = DocDanhSachDonThuocCuaBacSi(conn, tran, maBacSi, maDonThuoc)
                    .SingleOrDefault();
                if (ketQua == null)
                    throw new UnauthorizedAccessException();

                danhSachChiTiet = ChiTietDonThuocDAL.DocChiTietChoBacSi(
                    conn, tran, maBacSi, maDonThuoc: maDonThuoc);
                return ketQua;
            });
            chiTiet = danhSachChiTiet;
            return don;
        }

        private static List<DonThuocDTO> DocDanhSachDonThuocCuaBacSi(
            SqlConnection conn, SqlTransaction tran, int maBacSi, int? maDonThuoc = null)
        {
            var danhSach = new List<DonThuocDTO>();
            string sql = @"
                SELECT
                    dt.MaDonThuoc,
                    dt.MaPhieuKham,
                    bn.HoTen AS TenBenhNhan,
                    dt.NgayKeDon,
                    dt.GhiChu,
                    dt.TrangThai
                FROM DonThuoc dt
                INNER JOIN PhieuKham pk
                    ON dt.MaPhieuKham = pk.MaPhieuKham
                INNER JOIN LichHen lh
                    ON pk.MaLichHen = lh.MaLichHen
                INNER JOIN BenhNhan bn
                    ON lh.MaBenhNhan = bn.MaBenhNhan
                WHERE lh.MaBacSi = @MaBacSi
                    AND (@MaDonThuoc IS NULL OR dt.MaDonThuoc = @MaDonThuoc)
                    AND lh.TrangThai = N'Đã hoàn thành'
                ORDER BY dt.NgayKeDon DESC,
                            dt.MaDonThuoc DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = (object)maDonThuoc ?? DBNull.Value;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new DonThuocDTO
                        {
                            MaDonThuoc = Convert.ToInt32(
                                reader["MaDonThuoc"]),

                            MaPhieuKham = Convert.ToInt32(
                                reader["MaPhieuKham"]),

                            TenBenhNhan = reader["TenBenhNhan"].ToString(),

                            NgayKeDon = Convert.ToDateTime(
                                reader["NgayKeDon"]),

                            GhiChu = reader["GhiChu"] == DBNull.Value
                                ? null
                                : reader["GhiChu"].ToString(),

                            TrangThai = reader["TrangThai"].ToString()
                        });
                    }
                }
            }

            return danhSach;
        }


        public bool XacNhanDonThuocChoBacSi(
            int maDonThuoc,
            int maTaiKhoan)
        {
            if (maDonThuoc <= 0 || maTaiKhoan <= 0)
            {
                throw new ArgumentException(
                    "Thông tin xác nhận đơn thuốc không hợp lệ.");
            }

            const string sql = @"
                    UPDATE dt
                    SET dt.TrangThai = N'HoanTat'
                    FROM DonThuoc dt
                    WHERE dt.MaDonThuoc = @MaDonThuoc
                      AND dt.TrangThai = N'BanNhap'
                      AND EXISTS
                      (
                          SELECT 1
                          FROM ChiTietDonThuoc ct
                          WHERE ct.MaDonThuoc = dt.MaDonThuoc
                      )";

            return ChuyenTrangThaiDonThuoc(maDonThuoc, maTaiKhoan, sql);
        }
        public bool MoLaiDonThuocChoBacSi(
    int maDonThuoc,
    int maTaiKhoan)
        {
            if (maDonThuoc <= 0 || maTaiKhoan <= 0)
            {
                throw new ArgumentException(
                    "Thông tin chỉnh sửa đơn thuốc không hợp lệ.");
            }

            const string sql = @"
                UPDATE DonThuoc
                SET TrangThai = N'BanNhap'
                WHERE MaDonThuoc = @MaDonThuoc AND TrangThai = N'HoanTat'";

            return ChuyenTrangThaiDonThuoc(maDonThuoc, maTaiKhoan, sql);
        }

        private static bool ChuyenTrangThaiDonThuoc(int maDonThuoc, int maTaiKhoan, string sql)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    KhoaDonThuocCuaBacSi(conn, tran, maDonThuoc, maTaiKhoan);
                    cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                    if (cmd.ExecuteNonQuery() != 1)
                        return false;

                    tran.Commit();
                    return true;
                }
            }
        }

        internal static void KhoaDonThuocBanNhap(
            SqlConnection conn, SqlTransaction tran, int maDonThuoc, int maTaiKhoan)
        {
            if (!KhoaDonThuocCuaBacSi(conn, tran, maDonThuoc, maTaiKhoan))
                throw new LoiNghiepVuDonThuoc("Chỉ được sửa chi tiết của đơn thuốc bản nháp.");
        }

        private static bool KhoaDonThuocCuaBacSi(
            SqlConnection conn, SqlTransaction tran, int maDonThuoc, int maTaiKhoan)
        {
            int maBacSi = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BacSi");
            int maPhieuKham = TimMaCha(conn, tran, maDonThuoc,
                "SELECT MaPhieuKham FROM DonThuoc WITH (READCOMMITTED) WHERE MaDonThuoc = @Ma");
            KhoaPhieuKhamCuaBacSi(conn, tran, maPhieuKham, maBacSi);

            const string sql = @"
                SELECT CASE WHEN TrangThai = N'BanNhap' THEN 1 ELSE 0 END
                FROM DonThuoc WITH (UPDLOCK, HOLDLOCK)
                WHERE MaDonThuoc = @MaDonThuoc AND MaPhieuKham = @MaPhieuKham";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                object laBanNhap = cmd.ExecuteScalar();
                if (laBanNhap == null)
                    throw new UnauthorizedAccessException();

                return Convert.ToInt32(laBanNhap) == 1;
            }
        }

        private static void KhoaPhieuKhamCuaBacSi(
            SqlConnection conn, SqlTransaction tran, int maPhieuKham, int maBacSi)
        {
            int maLichHen = TimMaCha(conn, tran, maPhieuKham,
                "SELECT MaLichHen FROM PhieuKham WITH (READCOMMITTED) WHERE MaPhieuKham = @Ma");
            LichHenDAL.KhoaLichHen(conn, tran, maLichHen, "BacSi", maBacSi);

            const string sql = @"
                SELECT CASE WHEN lh.TrangThai = N'Đã hoàn thành' THEN 1 ELSE 0 END
                FROM PhieuKham pk WITH (HOLDLOCK)
                INNER JOIN LichHen lh ON pk.MaLichHen = lh.MaLichHen
                WHERE pk.MaPhieuKham = @MaPhieuKham AND pk.MaLichHen = @MaLichHen";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaPhieuKham", SqlDbType.Int).Value = maPhieuKham;
                cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;
                object daHoanThanh = cmd.ExecuteScalar();
                if (daHoanThanh == null)
                    throw new UnauthorizedAccessException();
                if (Convert.ToInt32(daHoanThanh) != 1)
                    throw new LoiNghiepVuDonThuoc("Chỉ được kê đơn cho buổi khám đã hoàn thành.");
            }
        }

        // Lần đọc tìm mã cha không dùng để cấp quyền. Sau đó khóa từ lịch tới đơn
        // và kiểm tra lại toàn bộ quan hệ trước khi ghi.
        private static int TimMaCha(SqlConnection conn, SqlTransaction tran, int ma, string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = ma;
                object giaTri = cmd.ExecuteScalar();
                if (giaTri == null || giaTri == DBNull.Value)
                    throw new UnauthorizedAccessException();

                return Convert.ToInt32(giaTri);
            }
        }
        public List<DonThuocDTO> LayDanhSachChoAdmin(
    int maTaiKhoan)
        {
            List<DonThuocDTO> danhSach =
                new List<DonThuocDTO>();

            if (maTaiKhoan <= 0)
                return danhSach;

            string sql = @"
        SELECT
            dt.MaDonThuoc,
            dt.MaPhieuKham,
            lh.MaBacSi,
            bn.HoTen AS TenBenhNhan,
            bs.HoTen AS TenBacSi,
            dt.NgayKeDon,
            dt.GhiChu,
            dt.TrangThai
        FROM DonThuoc dt
        INNER JOIN PhieuKham pk
            ON dt.MaPhieuKham = pk.MaPhieuKham
        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen
        INNER JOIN BenhNhan bn
            ON lh.MaBenhNhan = bn.MaBenhNhan
        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi
        WHERE EXISTS
        (
            SELECT 1
            FROM TaiKhoan tk
            WHERE tk.MaTaiKhoan = @MaTaiKhoan
              AND tk.VaiTro = N'Admin'
        )
        ORDER BY dt.NgayKeDon DESC,
                 dt.MaDonThuoc DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new DonThuocDTO
                        {
                            MaDonThuoc = Convert.ToInt32(
                                reader["MaDonThuoc"]),

                            MaPhieuKham = Convert.ToInt32(
                                reader["MaPhieuKham"]),

                            MaBacSi = Convert.ToInt32(
                                reader["MaBacSi"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            NgayKeDon = Convert.ToDateTime(
                                reader["NgayKeDon"]),

                            GhiChu = reader["GhiChu"] == DBNull.Value
                                ? null
                                : reader["GhiChu"].ToString(),

                            TrangThai =
                                reader["TrangThai"].ToString()
                        });
                    }
                }
            }

            return danhSach;
        }
        public List<DonThuocDTO> LayDanhSachDonThuocBenhNhanChoBacSi(int maBenhNhan, int maTaiKhoan)
        {
            if (maBenhNhan <= 0 || maTaiKhoan <= 0)
                return new List<DonThuocDTO>();

            return BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                DocDanhSachDonChoBacSi(conn, tran, maBenhNhan, maBacSi));
        }

        internal static List<DonThuocDTO> DocDanhSachDonChoBacSi(
            SqlConnection conn, SqlTransaction tran, int maBenhNhan, int maBacSi)
        {
            var danhSach = new List<DonThuocDTO>();
            string sql = @"
        SELECT
            dt.MaDonThuoc,
            dt.MaPhieuKham,
            bn.HoTen AS TenBenhNhan,
            bs.HoTen AS TenBacSi,
            dt.NgayKeDon,
            dt.GhiChu,
            dt.TrangThai

        FROM DonThuoc dt

        INNER JOIN PhieuKham pk
            ON dt.MaPhieuKham = pk.MaPhieuKham

        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen

        INNER JOIN BenhNhan bn
            ON lh.MaBenhNhan = bn.MaBenhNhan

        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi

        WHERE lh.MaBenhNhan = @MaBenhNhan
          AND lh.MaBacSi = @MaBacSi
          AND lh.TrangThai = N'Đã hoàn thành'

        ORDER BY dt.NgayKeDon DESC,
                 dt.MaDonThuoc DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new DonThuocDTO
                        {
                            MaDonThuoc = Convert.ToInt32(
                                reader["MaDonThuoc"]),

                            MaPhieuKham = Convert.ToInt32(
                                reader["MaPhieuKham"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            NgayKeDon = Convert.ToDateTime(
                                reader["NgayKeDon"]),

                            GhiChu = reader["GhiChu"] == DBNull.Value
                                ? null
                                : reader["GhiChu"].ToString(),

                            TrangThai =
                                reader["TrangThai"].ToString()
                        });
                    }
                }
            }

            return danhSach;
        }
    }
}
