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
    public class LichHenDAL
    {
        public List<LichHenDTO> LayDanhSach()
        {
            List<LichHenDTO> danhSach = new List<LichHenDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT MaLichHen, MaBenhNhan, MaBacSi,
                           NgayKham, GioKham, LyDoKham, TrangThai
                    FROM LichHen
                    ORDER BY NgayKham DESC, GioKham DESC";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LichHenDTO lich = new LichHenDTO
                            {
                                MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                                MaBenhNhan = Convert.ToInt32(reader["MaBenhNhan"]),
                                MaBacSi = Convert.ToInt32(reader["MaBacSi"]),
                                NgayKham = Convert.ToDateTime(reader["NgayKham"]),
                                GioKham = (TimeSpan)reader["GioKham"],
                                LyDoKham = reader["LyDoKham"].ToString(),
                                TrangThai = reader["TrangThai"].ToString()
                            };
                            danhSach.Add(lich);
                        }
                    }
                }
            }
            return danhSach;
        }

        public bool Them(LichHenDTO lich)
        {
            return ThemTrongGiaoDich(lich, 0, null);
        }

        public bool DatLichKhamChoBenhNhan(LichHenDTO lich, int maTaiKhoan)
        {
            if (lich == null)
                return false;

            return ThemTrongGiaoDich(lich, maTaiKhoan, "BenhNhan");
        }

        private bool ThemTrongGiaoDich(LichHenDTO lich, int maTaiKhoan, string vaiTro)
        {
            if (lich == null)
                return false;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int maBenhNhan = lich.MaBenhNhan;
                        if (vaiTro != null)
                        {
                            int maHoSo = XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, vaiTro);
                            if (vaiTro == "BenhNhan")
                                maBenhNhan = maHoSo;
                        }

                        LichLamViecDAL.KhoaGhiLich(conn, tran);
                        BacSiDAL.KiemTraBacSiNhanLich(conn, tran, lich.MaBacSi);
                        KiemTraDatLich(conn, tran, lich, maBenhNhan, 0);

                        // Thêm lịch hẹn nếu không bị trùng
                        string sqlThem = @"
                            DECLARE @BayGio datetime = GETDATE();
                            INSERT INTO LichHen
                            (MaBenhNhan, MaBacSi, NgayKham,
                             GioKham, LyDoKham, TrangThai)
                            SELECT @MaBenhNhan, @MaBacSi, @NgayKham,
                                   @GioKham, @LyDoKham, @TrangThai
                            WHERE @NgayKham > CAST(@BayGio AS date)
                               OR (@NgayKham = CAST(@BayGio AS date)
                                   AND @GioKham > CAST(@BayGio AS time))";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlThem, conn, tran))
                        {
                            cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                                .Value = maBenhNhan;

                            cmd.Parameters.Add("@MaBacSi", SqlDbType.Int)
                                .Value = lich.MaBacSi;

                            cmd.Parameters.Add("@NgayKham", SqlDbType.Date)
                                .Value = lich.NgayKham.Date;

                            cmd.Parameters.Add("@GioKham", SqlDbType.Time)
                                .Value = lich.GioKham;

                            cmd.Parameters.Add("@LyDoKham", SqlDbType.NVarChar)
                                .Value = string.IsNullOrWhiteSpace(lich.LyDoKham)
                                    ? (object)DBNull.Value
                                    : lich.LyDoKham.Trim();

                            cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar)
                                .Value = vaiTro == null ? lich.TrangThai : "Chờ xác nhận";

                            if (cmd.ExecuteNonQuery() != 1)
                                return false;

                            tran.Commit();

                            return true;
                        }
                    }
                    catch (LoiNghiepVuHoSoAdmin) when (vaiTro == null)
                    {
                        return false;
                    }
                    catch when (vaiTro == null && tran.Connection != null)
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }



        public bool CapNhat(LichHenDTO lich, int maTaiKhoanAdmin = 0)
        {
            if (lich == null || lich.MaLichHen <= 0)
                return false;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction tran =
                    conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        if (maTaiKhoanAdmin > 0)
                            XacMinhNguoiThaoTac(conn, tran, maTaiKhoanAdmin, "Admin");

                        LichLamViecDAL.KhoaGhiLich(conn, tran);
                        KiemTraDatLich(conn, tran, lich, lich.MaBenhNhan, lich.MaLichHen);
                        using (var cmd = new SqlCommand(
                            "SELECT MaBacSi FROM LichHen WITH (UPDLOCK, HOLDLOCK) WHERE MaLichHen = @Ma",
                            conn, tran))
                        {
                            cmd.Parameters.Add("@Ma", SqlDbType.Int).Value = lich.MaLichHen;
                            object maBacSiCu = cmd.ExecuteScalar();
                            if (maBacSiCu == null)
                                return false;
                            if ((int)maBacSiCu != lich.MaBacSi)
                                BacSiDAL.KiemTraBacSiNhanLich(conn, tran, lich.MaBacSi);
                        }

                        // 2. Cập nhật lịch hẹn
                        string sqlCapNhat = @"
                            UPDATE LichHen
                            SET MaBenhNhan = @MaBenhNhan,
                                MaBacSi = @MaBacSi,
                                NgayKham = @NgayKham,
                                GioKham = @GioKham,
                                LyDoKham = @LyDoKham,
                                TrangThai = @TrangThai
                            WHERE MaLichHen = @MaLichHen";
                        if (maTaiKhoanAdmin > 0)
                        {
                            if (!KhoaLichHen(conn, tran, lich.MaLichHen, "Admin", 0))
                                return false;

                            sqlCapNhat = @"
                                UPDATE lh
                                SET lh.MaBenhNhan = @MaBenhNhan,
                                    lh.MaBacSi = @MaBacSi,
                                    lh.NgayKham = @NgayKham,
                                    lh.GioKham = @GioKham,
                                    lh.LyDoKham = @LyDoKham,

                                    lh.TrangThai = CASE
                                        WHEN lh.MaBenhNhan <> @MaBenhNhan
                                          OR lh.MaBacSi <> @MaBacSi
                                          OR lh.NgayKham <> @NgayKham
                                          OR lh.GioKham <> @GioKham
                                        THEN N'Chờ xác nhận'
                                        ELSE lh.TrangThai
                                    END

                                FROM LichHen lh
                                WHERE lh.MaLichHen = @MaLichHen

                                  AND lh.TrangThai IN
                                  (
                                      N'Chờ xác nhận',
                                      N'Đã xác nhận'
                                  )

                                  AND
                                  (
                                      lh.NgayKham > CAST(GETDATE() AS DATE)
                                      OR
                                      (
                                          lh.NgayKham = CAST(GETDATE() AS DATE)
                                          AND lh.GioKham > CAST(GETDATE() AS TIME)
                                      )
                                  )

                                  AND
                                  (
                                      @NgayKham > CAST(GETDATE() AS DATE)
                                      OR
                                      (
                                          @NgayKham = CAST(GETDATE() AS DATE)
                                          AND @GioKham > CAST(GETDATE() AS TIME)
                                      )
                                  )

                                  AND NOT EXISTS
                                  (
                                      SELECT 1
                                      FROM PhieuKham pk
                                      WHERE pk.MaLichHen = lh.MaLichHen
                                  )";
                        }
                        using (SqlCommand cmd = new SqlCommand(
                            sqlCapNhat, conn, tran))
                        {
                            cmd.Parameters.Add("@MaLichHen", SqlDbType.Int)
                                .Value = lich.MaLichHen;

                            cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                                .Value = lich.MaBenhNhan;

                            cmd.Parameters.Add("@MaBacSi", SqlDbType.Int)
                                .Value = lich.MaBacSi;

                            cmd.Parameters.Add("@NgayKham", SqlDbType.Date)
                                .Value = lich.NgayKham.Date;

                            cmd.Parameters.Add("@GioKham", SqlDbType.Time)
                                .Value = lich.GioKham;

                            cmd.Parameters.Add("@LyDoKham", SqlDbType.NVarChar)
                                .Value = string.IsNullOrWhiteSpace(lich.LyDoKham)
                                    ? (object)DBNull.Value
                                    : lich.LyDoKham.Trim();

                            if (maTaiKhoanAdmin <= 0)
                            {
                                cmd.Parameters.Add(
                                    "@TrangThai",
                                    SqlDbType.NVarChar
                                ).Value = lich.TrangThai;
                            }

                            int ketQua = cmd.ExecuteNonQuery();

                            tran.Commit();

                            return ketQua > 0;
                        }
                    }
                    catch (LoiNghiepVuHoSoAdmin) when (maTaiKhoanAdmin <= 0)
                    {
                        return false;
                    }
                    catch when (maTaiKhoanAdmin <= 0 && tran.Connection != null)
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }
        public bool CapNhatLichHenChoAdmin(
                LichHenDTO lich,
                int maTaiKhoan)
        {
            if (lich == null ||
                lich.MaLichHen <= 0 ||
                maTaiKhoan <= 0)
            {
                return false;
            }

            return CapNhat(lich, maTaiKhoan);
        }
        public bool Xoa(int maLichHen)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    DELETE FROM LichHen
                    WHERE MaLichHen = @MaLichHen";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;

                    conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }

            }
        }

        public bool HuyLichHenCuaBenhNhan(int maLichHen, int maTaiKhoan)
        {
            const string sql = @"
                    UPDATE lh
                    SET lh.TrangThai = N'Đã hủy'
                    FROM LichHen lh
                    WHERE lh.MaLichHen = @MaLichHen
                      AND lh.TrangThai IN
                          (N'Chờ xác nhận', N'Đã xác nhận')
                      AND (
                          lh.NgayKham > CAST(GETDATE() AS DATE)
                          OR (
                              lh.NgayKham = CAST(GETDATE() AS DATE)
                              AND lh.GioKham > CAST(GETDATE() AS TIME)
                          )
                      )
                      AND NOT EXISTS (
                          SELECT 1
                          FROM PhieuKham pk
                          WHERE pk.MaLichHen = lh.MaLichHen
                      );";

            return ChuyenTrangThaiLichHen(maLichHen, maTaiKhoan, "BenhNhan", sql);
        }

        public bool KiemTraTrungLich(
            int maBacSi,
            DateTime ngayKham,
            TimeSpan gioKham,
            int maLichHen = 0)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT COUNT(*)
                    FROM LichHen
                    WHERE MaBacSi = @MaBacSi
                      AND NgayKham = @NgayKham
                      AND GioKham = @GioKham
                      AND TrangThai <> N'Đã hủy'
                      AND MaLichHen <> @MaLichHen";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                    cmd.Parameters.Add("@NgayKham", SqlDbType.Date).Value = ngayKham.Date;
                    cmd.Parameters.Add("@GioKham", SqlDbType.Time).Value = gioKham;
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;

                    conn.Open();

                    int ketQua = Convert.ToInt32(cmd.ExecuteScalar());

                    return ketQua > 0;
                }
            }
        }



        private static void KiemTraDatLich(SqlConnection conn, SqlTransaction tran,
            LichHenDTO lich, int maBenhNhan, int maLichBoQua)
        {
            if (lich.MaBacSi <= 0 || maBenhNhan <= 0 ||
                !GioKhamTrongNgay(lich.GioKham) ||
                !LichLamViecDAL.DocTheoBacSiVaNgay(conn, tran, lich.MaBacSi, lich.NgayKham)
                    .Any(ca => LichLamViecDAL.LaSlotHopLe(ca, lich.GioKham)))
                throw new LoiNghiepVuHoSoAdmin("Giờ khám phải là một khung 30 phút hợp lệ trong ca làm việc.");

            using (var cmd = new SqlCommand("SELECT GETDATE();", conn, tran))
            {
                if (lich.NgayKham.Date.Add(lich.GioKham) <= (DateTime)cmd.ExecuteScalar())
                    throw new LoiNghiepVuHoSoAdmin("Giờ khám phải ở trong tương lai.");
            }

            int xungDot = DocXungDotGioKham(conn, tran, lich.MaBacSi, maBenhNhan,
                lich.NgayKham, lich.GioKham, maLichBoQua);
            if (xungDot == 2)
                throw new LoiNghiepVuHoSoAdmin(
                    "Không thể đặt lại đúng giờ này vì lịch hẹn đã hủy vẫn giữ khung giờ trong cơ sở dữ liệu.");
            if (xungDot == 1)
                throw new LoiNghiepVuHoSoAdmin("Giờ khám chồng lấn với lịch của bác sĩ hoặc bệnh nhân.");
        }

        private static bool GioKhamTrongNgay(TimeSpan gioKham)
        {
            return gioKham >= TimeSpan.Zero &&
                gioKham < TimeSpan.FromDays(1) - LichLamViecDAL.ThoiLuongKham;
        }

        public bool KiemTraChongLanGioKham(int maBacSi, DateTime ngayKham, TimeSpan gioKham,
            int maLichHen = 0, int maBenhNhan = 0)
        {
            if (maBacSi <= 0 || !GioKhamTrongNgay(gioKham))
                return true;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                return DocXungDotGioKham(conn, null, maBacSi, maBenhNhan,
                    ngayKham, gioKham, maLichHen) != 0;
            }
        }

        private static int DocXungDotGioKham(SqlConnection conn, SqlTransaction tran,
            int maBacSi, int maBenhNhan, DateTime ngayKham, TimeSpan gioKham, int maLichBoQua)
        {
            string khoa = tran == null ? "" : " WITH (UPDLOCK, HOLDLOCK)";
            string sql = @"
                SELECT COALESCE(MAX(CASE WHEN TrangThai = N'Đã hủy' THEN 2 ELSE 1 END), 0)
                FROM LichHen" + khoa + @"
                WHERE NgayKham = @NgayKham AND MaLichHen <> @MaLichHen
                  AND (
                      (TrangThai = N'Đã hủy' AND MaBacSi = @MaBacSi AND GioKham = @GioBatDau)
                      OR
                      (TrangThai <> N'Đã hủy'
                       AND (MaBacSi = @MaBacSi OR (@MaBenhNhan > 0 AND MaBenhNhan = @MaBenhNhan))
                       AND GioKham < @GioKetThuc
                       AND DATEADD(MINUTE, @SoPhut, CAST(GioKham AS datetime2)) >
                           CAST(@GioBatDau AS datetime2))
                  );";

            using (var cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = maBenhNhan;
                cmd.Parameters.Add("@NgayKham", SqlDbType.Date).Value = ngayKham.Date;
                cmd.Parameters.Add("@GioBatDau", SqlDbType.Time).Value = gioKham;
                cmd.Parameters.Add("@GioKetThuc", SqlDbType.Time).Value = gioKham + LichLamViecDAL.ThoiLuongKham;
                cmd.Parameters.Add("@SoPhut", SqlDbType.Int).Value = (int)LichLamViecDAL.ThoiLuongKham.TotalMinutes;
                cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichBoQua;
                return (int)cmd.ExecuteScalar();
            }
        }



        public LichHenDTO LayThongTinLichHen(int maLichHen)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT
                        lh.MaLichHen,
                        lh.MaBenhNhan,
                        bn.HoTen AS TenBenhNhan,
                        lh.MaBacSi,
                        bs.HoTen AS TenBacSi,
                        lh.NgayKham,
                        lh.GioKham,
                        lh.LyDoKham,
                        lh.TrangThai
                    FROM LichHen lh
                    INNER JOIN BenhNhan bn
                        ON lh.MaBenhNhan = bn.MaBenhNhan
                    INNER JOIN BacSi bs
                        ON lh.MaBacSi = bs.MaBacSi
                    WHERE lh.MaLichHen = @MaLichHen";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new LichHenDTO
                            {
                                MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                                MaBenhNhan = Convert.ToInt32(reader["MaBenhNhan"]),
                                TenBenhNhan = reader["TenBenhNhan"].ToString(),

                                MaBacSi = Convert.ToInt32(reader["MaBacSi"]),
                                TenBacSi = reader["TenBacSi"].ToString(),

                                NgayKham = Convert.ToDateTime(reader["NgayKham"]),
                                GioKham = (TimeSpan)reader["GioKham"],

                                LyDoKham = reader["LyDoKham"] == DBNull.Value
                                        ? null : reader["LyDoKham"].ToString(),

                                TrangThai = reader["TrangThai"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }


        public List<LichHenDTO> LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            List<LichHenDTO> danhSach = new List<LichHenDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT
                        lh.MaLichHen,
                        lh.MaBenhNhan,
                        bn.HoTen AS TenBenhNhan,
                        lh.MaBacSi,
                        bs.HoTen AS TenBacSi,
                        lh.NgayKham,
                        lh.GioKham,
                        lh.LyDoKham,
                        lh.TrangThai
                    FROM LichHen lh
                    INNER JOIN BenhNhan bn
                        ON lh.MaBenhNhan = bn.MaBenhNhan
                    INNER JOIN BacSi bs
                        ON lh.MaBacSi = bs.MaBacSi
                    WHERE bn.MaTaiKhoan = @MaTaiKhoan
                    ORDER BY lh.NgayKham DESC, lh.GioKham DESC;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value =
                        maTaiKhoan;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LichHenDTO lich = new LichHenDTO
                            {
                                MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                                MaBenhNhan = Convert.ToInt32(reader["MaBenhNhan"]),
                                TenBenhNhan = reader["TenBenhNhan"].ToString(),

                                MaBacSi = Convert.ToInt32(reader["MaBacSi"]),
                                TenBacSi = reader["TenBacSi"].ToString(),

                                NgayKham = Convert.ToDateTime(reader["NgayKham"]),
                                GioKham = (TimeSpan)reader["GioKham"],

                                LyDoKham = reader["LyDoKham"] == DBNull.Value
                                    ? ""
                                    : reader["LyDoKham"].ToString(),

                                TrangThai = reader["TrangThai"].ToString()
                            };

                            danhSach.Add(lich);
                        }
                    }
                }
            }

            return danhSach;
        }


        public LichHenDTO LayChiTietCuaBenhNhan(
            int maLichHen,
            int maTaiKhoan)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT
                        lh.MaLichHen,
                        lh.MaBenhNhan,
                        bn.HoTen AS TenBenhNhan,
                        lh.MaBacSi,
                        bs.HoTen AS TenBacSi,
                        lh.NgayKham,
                        lh.GioKham,
                        lh.LyDoKham,
                        lh.TrangThai
                    FROM LichHen lh
                    INNER JOIN BenhNhan bn
                        ON lh.MaBenhNhan = bn.MaBenhNhan
                    INNER JOIN BacSi bs
                        ON lh.MaBacSi = bs.MaBacSi
                    WHERE lh.MaLichHen = @MaLichHen
                      AND bn.MaTaiKhoan = @MaTaiKhoan;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaLichHen", SqlDbType.Int)
                        .Value = maLichHen;

                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                        .Value = maTaiKhoan;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new LichHenDTO
                            {
                                MaLichHen = Convert.ToInt32(
                                    reader["MaLichHen"]),

                                MaBenhNhan = Convert.ToInt32(
                                    reader["MaBenhNhan"]),

                                TenBenhNhan =
                                    reader["TenBenhNhan"].ToString(),

                                MaBacSi = Convert.ToInt32(
                                    reader["MaBacSi"]),

                                TenBacSi =
                                    reader["TenBacSi"].ToString(),

                                NgayKham = Convert.ToDateTime(
                                    reader["NgayKham"]),

                                GioKham = (TimeSpan)reader["GioKham"],

                                LyDoKham =
                                    reader["LyDoKham"] == DBNull.Value
                                        ? ""
                                        : reader["LyDoKham"].ToString(),

                                TrangThai =
                                    reader["TrangThai"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }
        public int DemSoLuong()
        {
            string sql = @"
        SELECT COUNT(*)
        FROM LichHen
        WHERE TrangThai <> N'Đã hủy'";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        public List<LichHenDTO> LayLichHenCuaBacSi(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                return new List<LichHenDTO>();

            return BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                DocLichCuaBacSi(conn, tran, maBacSi));
        }

        public List<LichHenDTO> LayTrangLichHenChoBacSi(int maTaiKhoan,
            int? maLichHen, out LichHenDTO chiTiet)
        {
            LichHenDTO lich = null;
            var danhSach = BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
            {
                var ds = DocLichCuaBacSi(conn, tran, maBacSi);
                if (maLichHen.HasValue)
                {
                    lich = DocChiTietLichCuaBacSi(conn, tran, maBacSi, maLichHen.Value);
                    if (lich == null)
                        throw new UnauthorizedAccessException();
                }
                return ds;
            });
            chiTiet = lich;
            return danhSach;
        }

        internal static List<LichHenDTO> DocLichBuoiKhamChoBacSi(
            SqlConnection conn, SqlTransaction tran, int maBacSi)
        {
            return DocLichCuaBacSi(conn, tran, maBacSi, chiBuoiKham: true);
        }

        private static List<LichHenDTO> DocLichCuaBacSi(
            SqlConnection conn, SqlTransaction tran, int maBacSi, bool chiBuoiKham = false)
        {
            var danhSach = new List<LichHenDTO>();
            string dieuKienBuoiKham = chiBuoiKham
                ? " AND lh.TrangThai IN (N'Đã xác nhận', N'Đã hoàn thành')"
                : "";
            string sql = @"
        SELECT
            lh.MaLichHen,
            lh.MaBenhNhan,
            bn.HoTen AS TenBenhNhan,
            lh.MaBacSi,
            bs.HoTen AS TenBacSi,
            lh.NgayKham,
            lh.GioKham,
            lh.LyDoKham,
            lh.TrangThai
        FROM LichHen lh
        INNER JOIN BenhNhan bn
            ON lh.MaBenhNhan = bn.MaBenhNhan
        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi
        WHERE lh.MaBacSi = @MaBacSi" + dieuKienBuoiKham + @"
        ORDER BY lh.NgayKham DESC, lh.GioKham DESC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LichHenDTO lich = new LichHenDTO
                        {
                            MaLichHen = Convert.ToInt32(reader["MaLichHen"]),
                            MaBenhNhan = Convert.ToInt32(reader["MaBenhNhan"]),
                            TenBenhNhan = reader["TenBenhNhan"].ToString(),
                            MaBacSi = Convert.ToInt32(reader["MaBacSi"]),
                            TenBacSi = reader["TenBacSi"].ToString(),
                            NgayKham = Convert.ToDateTime(reader["NgayKham"]),
                            GioKham = (TimeSpan)reader["GioKham"],
                            LyDoKham = reader["LyDoKham"] == DBNull.Value
                                ? ""
                                : reader["LyDoKham"].ToString(),
                            TrangThai = reader["TrangThai"].ToString()
                        };

                        danhSach.Add(lich);
                    }
                }
            }

            return danhSach;
        }

        public LichHenDTO LayChiTietCuaBacSi(
            int maLichHen,
            int maTaiKhoan)
        {
            if (maLichHen <= 0 || maTaiKhoan <= 0)
                return null;

            return BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                DocChiTietLichCuaBacSi(conn, tran, maBacSi, maLichHen));
        }

        internal static LichHenDTO DocChiTietLichCuaBacSi(
            SqlConnection conn, SqlTransaction tran, int maBacSi, int maLichHen)
        {
            string sql = @"
        SELECT
            lh.MaLichHen,
            lh.MaBenhNhan,
            bn.HoTen AS TenBenhNhan,
            lh.MaBacSi,
            bs.HoTen AS TenBacSi,
            lh.NgayKham,
            lh.GioKham,
            lh.LyDoKham,
            lh.TrangThai
        FROM LichHen lh
        INNER JOIN BenhNhan bn
            ON lh.MaBenhNhan = bn.MaBenhNhan
        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi
        WHERE lh.MaLichHen = @MaLichHen
          AND lh.MaBacSi = @MaBacSi";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaLichHen", SqlDbType.Int)
                    .Value = maLichHen;

                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new LichHenDTO
                        {
                            MaLichHen = Convert.ToInt32(
                                reader["MaLichHen"]),

                            MaBenhNhan = Convert.ToInt32(
                                reader["MaBenhNhan"]),

                            TenBenhNhan =
                                reader["TenBenhNhan"].ToString(),

                            MaBacSi = Convert.ToInt32(
                                reader["MaBacSi"]),

                            TenBacSi =
                                reader["TenBacSi"].ToString(),

                            NgayKham = Convert.ToDateTime(
                                reader["NgayKham"]),

                            GioKham = (TimeSpan)reader["GioKham"],

                            LyDoKham =
                                reader["LyDoKham"] == DBNull.Value
                                    ? ""
                                    : reader["LyDoKham"].ToString(),

                            TrangThai =
                                reader["TrangThai"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public bool XacNhanLichHenCuaBacSi(
            int maLichHen,
            int maTaiKhoan)
        {
            if (maLichHen <= 0 || maTaiKhoan <= 0)
                return false;

            const string sql = @"
                UPDATE lh
                SET lh.TrangThai = N'Đã xác nhận'
                FROM LichHen lh
                WHERE lh.MaLichHen = @MaLichHen
                  AND lh.TrangThai = N'Chờ xác nhận'
                  AND (
                      lh.NgayKham > CAST(GETDATE() AS DATE)
                      OR (
                          lh.NgayKham = CAST(GETDATE() AS DATE)
                          AND lh.GioKham > CAST(GETDATE() AS TIME)
                      )
                  )";

            return ChuyenTrangThaiLichHen(maLichHen, maTaiKhoan, "BacSi", sql);
        }
        public bool XacNhanLichHenChoAdmin(
    int maLichHen,
    int maTaiKhoan)
        {
            if (maLichHen <= 0 || maTaiKhoan <= 0)
                return false;

            const string sql = @"
        UPDATE lh
        SET lh.TrangThai = N'Đã xác nhận'
        FROM LichHen lh
        WHERE lh.MaLichHen = @MaLichHen

          AND lh.TrangThai = N'Chờ xác nhận'

          AND
          (
              lh.NgayKham > CAST(GETDATE() AS DATE)
              OR
              (
                  lh.NgayKham = CAST(GETDATE() AS DATE)
                  AND lh.GioKham > CAST(GETDATE() AS TIME)
              )
          )

          AND NOT EXISTS
          (
              SELECT 1
              FROM PhieuKham pk
              WHERE pk.MaLichHen = lh.MaLichHen
          )";

            return ChuyenTrangThaiLichHen(maLichHen, maTaiKhoan, "Admin", sql);
        }
        public bool HuyLichHenChoAdmin(
    int maLichHen,
    int maTaiKhoan)
        {
            if (maLichHen <= 0 || maTaiKhoan <= 0)
                return false;

            const string sql = @"
        UPDATE lh
        SET lh.TrangThai = N'Đã hủy'
        FROM LichHen lh
        WHERE lh.MaLichHen = @MaLichHen

          AND lh.TrangThai IN
          (
              N'Chờ xác nhận',
              N'Đã xác nhận'
          )

          AND
          (
              lh.NgayKham > CAST(GETDATE() AS DATE)
              OR
              (
                  lh.NgayKham = CAST(GETDATE() AS DATE)
                  AND lh.GioKham > CAST(GETDATE() AS TIME)
              )
          )

          AND NOT EXISTS
          (
              SELECT 1
              FROM PhieuKham pk
              WHERE pk.MaLichHen = lh.MaLichHen
          )";

            return ChuyenTrangThaiLichHen(maLichHen, maTaiKhoan, "Admin", sql);
        }

        private static bool ChuyenTrangThaiLichHen(
            int maLichHen, int maTaiKhoan, string vaiTro, string sql)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    int maHoSo = XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, vaiTro);
                    if (!KhoaLichHen(conn, tran, maLichHen, vaiTro, maHoSo))
                        return false;

                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;
                        if (cmd.ExecuteNonQuery() != 1)
                            return false;
                    }

                    tran.Commit();
                    return true;
                }
            }
        }

        internal static int XacMinhNguoiThaoTac(
            SqlConnection conn, SqlTransaction tran, int maTaiKhoan, string vaiTro)
        {
            if (maTaiKhoan <= 0 || (vaiTro != "Admin" && vaiTro != "BacSi" && vaiTro != "BenhNhan"))
                throw new UnauthorizedAccessException();

            // Bước 2.4a gỡ liên kết hồ sơ trước khi xóa tài khoản đích.
            // Với bác sĩ/bệnh nhân, lấy khóa theo cùng thứ tự để tránh đảo khóa với luồng xóa.
            int maHoSo = vaiTro == "Admin"
                ? 0
                : XacMinhLienKetHoSo(conn, tran, maTaiKhoan, vaiTro);

            const string sqlTaiKhoan = @"
                SELECT VaiTro
                FROM TaiKhoan WITH (HOLDLOCK)
                WHERE MaTaiKhoan = @MaTaiKhoan AND TrangThai = 1 AND VaiTro = @VaiTro";

            using (SqlCommand cmd = new SqlCommand(sqlTaiKhoan, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTro;
                if (!string.Equals(cmd.ExecuteScalar() as string, vaiTro, StringComparison.Ordinal))
                    throw new UnauthorizedAccessException();
            }

            return maHoSo;
        }

        private static int XacMinhLienKetHoSo(
            SqlConnection conn, SqlTransaction tran, int maTaiKhoan, string vaiTro)
        {
            // HOLDLOCK giữ cả bản ghi và phạm vi tìm liên kết đến hết giao dịch.
            string sqlHoSo = vaiTro == "BacSi"
                ? "SELECT TOP (2) MaBacSi FROM BacSi WITH (HOLDLOCK) WHERE MaTaiKhoan = @MaTaiKhoan"
                : "SELECT TOP (2) MaBenhNhan FROM BenhNhan WITH (HOLDLOCK) WHERE MaTaiKhoan = @MaTaiKhoan";

            using (SqlCommand cmd = new SqlCommand(sqlHoSo, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new UnauthorizedAccessException();

                    int maHoSo = reader.GetInt32(0);
                    if (maHoSo <= 0 || reader.Read())
                        throw new UnauthorizedAccessException();

                    return maHoSo;
                }
            }
        }

        // Khóa lịch trước khi xét trạng thái hoặc đọc PhieuKham; việc đổi chủ lịch
        // không thể chen giữa kiểm tra sở hữu và thao tác ghi.
        internal static bool KhoaLichHen(
            SqlConnection conn, SqlTransaction tran, int maLichHen, string vaiTro, int maHoSo)
        {
            const string sql = @"
                SELECT MaBacSi, MaBenhNhan
                FROM LichHen WITH (UPDLOCK, HOLDLOCK)
                WHERE MaLichHen = @MaLichHen";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaLichHen", SqlDbType.Int).Value = maLichHen;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    bool coLichHen = reader.Read();
                    if (vaiTro == "Admin")
                        return coLichHen;

                    int cotChuLich = vaiTro == "BacSi" ? 0 : 1;
                    if (!coLichHen || reader.IsDBNull(cotChuLich) || reader.GetInt32(cotChuLich) != maHoSo)
                        throw new UnauthorizedAccessException();

                    return true;
                }
            }
        }

        public bool ThemLichHenChoAdmin(
    LichHenDTO lich,
    int maTaiKhoan)
        {
            if (lich == null || maTaiKhoan <= 0)
                return false;

            // Bắt buộc trạng thái ban đầu
            lich.TrangThai = "Chờ xác nhận";

            return ThemTrongGiaoDich(lich, maTaiKhoan, "Admin");
        }
    }
}
