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
    public class ThongKeBacSiDAL
    {
        public ThongKeBacSiDTO LayThongKeTongQuan(
            int maTaiKhoan,
            DateTime tuNgay,
            DateTime denNgay)
        {
            ThongKeBacSiDTO thongKe =
                new ThongKeBacSiDTO();

            if (maTaiKhoan <= 0 ||
                tuNgay.Date > denNgay.Date)
            {
                return thongKe;
            }

            string sql = @"
                ;WITH LichHenBacSi AS
                (
                    SELECT lh.*
                    FROM LichHen lh

                    INNER JOIN BacSi bs
                        ON lh.MaBacSi = bs.MaBacSi

                    INNER JOIN TaiKhoan tk
                        ON bs.MaTaiKhoan = tk.MaTaiKhoan

                    WHERE bs.MaTaiKhoan = @MaTaiKhoan
                      AND tk.VaiTro = N'BacSi'
                ),
                PhieuKhamBacSi AS
                (
                    SELECT
                        pk.MaPhieuKham,
                        pk.NgayKham,
                        lh.MaBenhNhan

                    FROM PhieuKham pk

                    INNER JOIN LichHenBacSi lh
                        ON pk.MaLichHen = lh.MaLichHen

                    WHERE lh.TrangThai = N'Đã hoàn thành'
                )

                SELECT

                -- 1. Tổng lịch hẹn hôm nay
                (
                    SELECT COUNT(*)
                    FROM LichHenBacSi
                    WHERE NgayKham >= @HomNay
                      AND NgayKham < @NgayMai
                ) AS TongLichHenHomNay,

                -- 2. Lịch hẹn chờ xác nhận hôm nay
                (
                    SELECT COUNT(*)
                    FROM LichHenBacSi
                    WHERE NgayKham >= @HomNay
                      AND NgayKham < @NgayMai
                      AND TrangThai = N'Chờ xác nhận'
                ) AS LichHenChoXacNhanHomNay,

                -- 3. Lịch hẹn hoàn thành hôm nay
                (
                    SELECT COUNT(*)
                    FROM LichHenBacSi
                    WHERE NgayKham >= @HomNay
                      AND NgayKham < @NgayMai
                      AND TrangThai = N'Đã hoàn thành'
                ) AS LichHenHoanThanhHomNay,

                -- 4. Phiếu khám chưa có đơn thuốc
                (
                    SELECT COUNT(*)
                    FROM PhieuKhamBacSi pk
                    WHERE NOT EXISTS
                    (
                        SELECT 1
                        FROM DonThuoc dt
                        WHERE dt.MaPhieuKham =
                              pk.MaPhieuKham
                    )
                ) AS PhieuKhamChuaKeDon,

                -- 5. Tổng lịch hẹn theo thời gian
                (
                    SELECT COUNT(*)
                    FROM LichHenBacSi
                    WHERE NgayKham >= @TuNgay
                      AND NgayKham < @DenNgay
                ) AS TongLichHen,

                -- 6. Tổng lượt khám
                (
                    SELECT COUNT(*)
                    FROM PhieuKhamBacSi
                    WHERE NgayKham >= @TuNgay
                      AND NgayKham < @DenNgay
                ) AS TongLuotKham,

                -- 7. Tổng bệnh nhân không trùng lặp
                (
                    SELECT COUNT(DISTINCT MaBenhNhan)
                    FROM PhieuKhamBacSi
                    WHERE NgayKham >= @TuNgay
                      AND NgayKham < @DenNgay
                ) AS TongBenhNhan,

                -- 8. Tổng đơn thuốc hoàn tất
                (
                    SELECT COUNT(*)
                    FROM DonThuoc dt

                    INNER JOIN PhieuKhamBacSi pk
                        ON dt.MaPhieuKham =
                           pk.MaPhieuKham

                    WHERE dt.TrangThai = N'HoanTat'
                      AND dt.NgayKeDon >= @TuNgay
                      AND dt.NgayKeDon < @DenNgay
                ) AS TongDonThuocHoanTat,

                -- 9. Tổng lịch hẹn hoàn thành
                (
                    SELECT COUNT(*)
                    FROM LichHenBacSi
                    WHERE NgayKham >= @TuNgay
                      AND NgayKham < @DenNgay
                      AND TrangThai = N'Đã hoàn thành'
                ) AS TongLichHenHoanThanh";

            using (SqlConnection conn =
                KetNoi.TaoKetNoi())
            using (SqlCommand cmd =
                new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaTaiKhoan",
                    SqlDbType.Int
                ).Value = maTaiKhoan;

                cmd.Parameters.Add(
                    "@HomNay",
                    SqlDbType.Date
                ).Value = DateTime.Today;

                cmd.Parameters.Add(
                    "@NgayMai",
                    SqlDbType.Date
                ).Value = DateTime.Today.AddDays(1);

                cmd.Parameters.Add(
                    "@TuNgay",
                    SqlDbType.Date
                ).Value = tuNgay.Date;

                cmd.Parameters.Add(
                    "@DenNgay",
                    SqlDbType.Date
                ).Value = denNgay.Date.AddDays(1);

                conn.Open();

                using (SqlDataReader reader =
                    cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        thongKe.TongLichHenHomNay =
                            Convert.ToInt32(
                                reader["TongLichHenHomNay"]);

                        thongKe.LichHenChoXacNhanHomNay =
                            Convert.ToInt32(
                                reader["LichHenChoXacNhanHomNay"]);

                        thongKe.LichHenHoanThanhHomNay =
                            Convert.ToInt32(
                                reader["LichHenHoanThanhHomNay"]);

                        thongKe.PhieuKhamChuaKeDon =
                            Convert.ToInt32(
                                reader["PhieuKhamChuaKeDon"]);

                        thongKe.TongLichHen =
                            Convert.ToInt32(
                                reader["TongLichHen"]);

                        thongKe.TongLuotKham =
                            Convert.ToInt32(
                                reader["TongLuotKham"]);

                        thongKe.TongBenhNhan =
                            Convert.ToInt32(
                                reader["TongBenhNhan"]);

                        thongKe.TongDonThuocHoanTat =
                            Convert.ToInt32(
                                reader["TongDonThuocHoanTat"]);

                        thongKe.TongLichHenHoanThanh =
                            Convert.ToInt32(
                                reader["TongLichHenHoanThanh"]);
                    }
                }
            }

            return thongKe;
        }
        public List<ThongKeLuotKhamDTO> LayThongKeLuotKham(
    int maTaiKhoan,
    DateTime tuNgay,
    DateTime denNgay,
    bool theoThang)
        {
            List<ThongKeLuotKhamDTO> danhSach =
                new List<ThongKeLuotKhamDTO>();

            if (maTaiKhoan <= 0 ||
                tuNgay.Date > denNgay.Date ||
                denNgay.Date == DateTime.MaxValue.Date)
            {
                return danhSach;
            }

            string cotThoiGian = theoThang
                ? "DATEFROMPARTS(YEAR(pk.NgayKham), MONTH(pk.NgayKham), 1)"
                : "CAST(pk.NgayKham AS DATE)";

            string sql = $@"
        SELECT
            {cotThoiGian} AS MocThoiGian,
            COUNT(*) AS SoLuotKham

        FROM PhieuKham pk

        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen

        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi

        INNER JOIN TaiKhoan tk
            ON bs.MaTaiKhoan = tk.MaTaiKhoan

        WHERE bs.MaTaiKhoan = @MaTaiKhoan
          AND tk.VaiTro = N'BacSi'
          AND lh.TrangThai = N'Đã hoàn thành'
          AND pk.NgayKham >= @TuNgay
          AND pk.NgayKham < @DenNgay

        GROUP BY {cotThoiGian}

        ORDER BY MocThoiGian ASC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaTaiKhoan",
                    SqlDbType.Int
                ).Value = maTaiKhoan;

                cmd.Parameters.Add(
                    "@TuNgay",
                    SqlDbType.Date
                ).Value = tuNgay.Date;

                cmd.Parameters.Add(
                    "@DenNgay",
                    SqlDbType.Date
                ).Value = denNgay.Date.AddDays(1);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime mocThoiGian =
                            Convert.ToDateTime(reader["MocThoiGian"]);

                        danhSach.Add(new ThongKeLuotKhamDTO
                        {
                            MocThoiGian = mocThoiGian,

                            Nhan = theoThang
                                ? mocThoiGian.ToString("MM/yyyy")
                                : mocThoiGian.ToString("dd/MM"),

                            SoLuotKham = Convert.ToInt32(
                                reader["SoLuotKham"])
                        });
                    }
                }
            }

            return danhSach;
        }
        public List<ThongKeTrangThaiLichHenDTO>
    LayThongKeTrangThaiLichHen(
        int maTaiKhoan,
        DateTime tuNgay,
        DateTime denNgay)
        {
            List<ThongKeTrangThaiLichHenDTO> danhSach =
                new List<ThongKeTrangThaiLichHenDTO>();

            if (maTaiKhoan <= 0 ||
                tuNgay.Date > denNgay.Date ||
                denNgay.Date == DateTime.MaxValue.Date)
            {
                return danhSach;
            }

            string sql = @"
        SELECT
            lh.TrangThai,
            COUNT(*) AS SoLuong

        FROM LichHen lh

        INNER JOIN BacSi bs
            ON lh.MaBacSi = bs.MaBacSi

        INNER JOIN TaiKhoan tk
            ON bs.MaTaiKhoan = tk.MaTaiKhoan

        WHERE bs.MaTaiKhoan = @MaTaiKhoan
          AND tk.VaiTro = N'BacSi'
          AND lh.NgayKham >= @TuNgay
          AND lh.NgayKham < @DenNgay

        GROUP BY lh.TrangThai

        ORDER BY SoLuong DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaTaiKhoan",
                    SqlDbType.Int
                ).Value = maTaiKhoan;

                cmd.Parameters.Add(
                    "@TuNgay",
                    SqlDbType.Date
                ).Value = tuNgay.Date;

                cmd.Parameters.Add(
                    "@DenNgay",
                    SqlDbType.Date
                ).Value = denNgay.Date.AddDays(1);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(
                            new ThongKeTrangThaiLichHenDTO
                            {
                                TrangThai =
                                    reader["TrangThai"].ToString(),

                                SoLuong = Convert.ToInt32(
                                    reader["SoLuong"])
                            });
                    }
                }
            }

            return danhSach;
        }
    }
}
