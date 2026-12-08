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
    public class LichLamViecDAL
    {
        public static readonly TimeSpan ThoiLuongKham = TimeSpan.FromMinutes(30);

        public static bool LaSlotHopLe(LichLamViecDTO ca, TimeSpan gio)
        {
            return gio >= ca.GioBatDau && gio <= ca.GioKetThuc - ThoiLuongKham &&
                (gio - ca.GioBatDau).Ticks % ThoiLuongKham.Ticks == 0;
        }

        private static bool GioCaHopLe(LichLamViecDTO ca)
        {
            return ca.GioBatDau >= TimeSpan.Zero && ca.GioKetThuc < TimeSpan.FromDays(1) &&
                ca.GioBatDau < ca.GioKetThuc;
        }

        internal static void KhoaGhiLich(SqlConnection conn, SqlTransaction tran)
        {
            // Cả ghi ca và đặt/đổi lịch lấy khóa này trước khi đọc hai bảng lịch.
            // Khóa theo giao dịch, dùng chung giữa các tiến trình của ứng dụng.
            const string sql = @"
                DECLARE @KetQua int;
                EXEC @KetQua = sys.sp_getapplock
                    @Resource = N'LEOCare.GhiLichKham', @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 10000;
                SELECT @KetQua;";
            using (var cmd = new SqlCommand(sql, conn, tran))
            {
                if ((int)cmd.ExecuteScalar() < 0)
                    throw new LoiNghiepVuHoSoAdmin("Lịch đang được cập nhật. Vui lòng thử lại.");
            }
        }

        public List<LichLamViecDTO> LayDanhSach()
        {
            List<LichLamViecDTO> danhSach = new List<LichLamViecDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                string sql = @"
                    SELECT MaLichLamViec, MaBacSi, NgayLam,
                           GioBatDau, GioKetThuc
                    FROM LichLamViec
                    ORDER BY NgayLam, GioBatDau";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LichLamViecDTO lich = new LichLamViecDTO();

                        lich.MaLichLamViec =
                            Convert.ToInt32(reader["MaLichLamViec"]);

                        lich.MaBacSi =
                            Convert.ToInt32(reader["MaBacSi"]);

                        lich.NgayLam =
                            Convert.ToDateTime(reader["NgayLam"]);

                        lich.GioBatDau =
                            (TimeSpan)reader["GioBatDau"];

                        lich.GioKetThuc =
                            (TimeSpan)reader["GioKetThuc"];

                        danhSach.Add(lich);
                    }
                }
            }

            return danhSach;
        }
        public bool Them(LichLamViecDTO lich)
        {
            return Them(lich, null, out _);
        }

        public bool ThemLichLamViecChoAdmin(int maAdmin, LichLamViecDTO lich, out bool daBatDauCommit)
        {
            return Them(lich, maAdmin, out daBatDauCommit);
        }

        private bool Them(LichLamViecDTO lich, int? maAdmin, out bool daBatDauCommit)
        {
            return GhiCa(maAdmin, (conn, tran) =>
            {
                KiemTraCaChongLan(conn, tran, lich, 0);
                string sql = @"
                    INSERT INTO LichLamViec
                    (MaBacSi, NgayLam, GioBatDau, GioKetThuc)
                    VALUES
                    (@MaBacSi, @NgayLam, @GioBatDau, @GioKetThuc)";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    GanCaLamViec(cmd, lich);

                    return ThucThiGhi(cmd);
                }
            }, out daBatDauCommit);
        }

        public bool CapNhat(LichLamViecDTO lich)
        {
            return CapNhat(lich, null, out _);
        }

        public bool CapNhatLichLamViecChoAdmin(int maAdmin, LichLamViecDTO lich, out bool daBatDauCommit)
        {
            return CapNhat(lich, maAdmin, out daBatDauCommit);
        }

        private bool CapNhat(LichLamViecDTO lich, int? maAdmin, out bool daBatDauCommit)
        {
            return GhiCa(maAdmin, (conn, tran) =>
            {
                KiemTraCaChongLan(conn, tran, lich, lich.MaLichLamViec);
                KiemTraLichHenCuaCa(conn, tran, lich.MaLichLamViec, lich);
                string sql = @"
                    UPDATE LichLamViec
                    SET MaBacSi = @MaBacSi,
                        NgayLam = @NgayLam,
                        GioBatDau = @GioBatDau,
                        GioKetThuc = @GioKetThuc
                    WHERE MaLichLamViec = @MaLichLamViec";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaLichLamViec", lich.MaLichLamViec);
                    GanCaLamViec(cmd, lich);

                    return ThucThiGhi(cmd);
                }
            }, out daBatDauCommit);
        }
        public bool Xoa(int maLichLamViec)
        {
            return Xoa(maLichLamViec, null, out _);
        }

        public bool XoaLichLamViecChoAdmin(int maAdmin, int maLichLamViec, out bool daBatDauCommit)
        {
            return Xoa(maLichLamViec, maAdmin, out daBatDauCommit);
        }

        private bool Xoa(int maLichLamViec, int? maAdmin, out bool daBatDauCommit)
        {
            return GhiCa(maAdmin, (conn, tran) =>
            {
                KiemTraLichHenCuaCa(conn, tran, maLichLamViec, null);
                string sql = @"
                    DELETE FROM LichLamViec
                    WHERE MaLichLamViec = @MaLichLamViec";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaLichLamViec", maLichLamViec);

                    return ThucThiGhi(cmd);
                }
            }, out daBatDauCommit);
        }

        private static bool ThucThiGhi(SqlCommand cmd)
        {
            cmd.CommandText += "; SET @SoDongGhi = @@ROWCOUNT;";
            SqlParameter soDongGhi = cmd.Parameters.Add("@SoDongGhi", SqlDbType.Int);
            soDongGhi.Direction = ParameterDirection.Output;
            cmd.ExecuteNonQuery();
            return (int)soDongGhi.Value > 0;
        }

        private static bool GhiCa(int? maAdmin, Func<SqlConnection, SqlTransaction, bool> ghi,
            out bool daBatDauCommit)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                if (tran != null)
                {
                    KhoaGhiLich(conn, tran);
                    return ghi(conn, tran);
                }

                using (var tranCa = conn.BeginTransaction())
                {
                    KhoaGhiLich(conn, tranCa);
                    if (!ghi(conn, tranCa))
                        return false;

                    tranCa.Commit();
                    return true;
                }
            }, out daBatDauCommit);
        }

        private static void GanCaLamViec(SqlCommand cmd, LichLamViecDTO ca)
        {
            cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = ca.MaBacSi;
            cmd.Parameters.Add("@NgayLam", SqlDbType.Date).Value = ca.NgayLam.Date;
            cmd.Parameters.Add("@GioBatDau", SqlDbType.Time).Value = ca.GioBatDau;
            cmd.Parameters.Add("@GioKetThuc", SqlDbType.Time).Value = ca.GioKetThuc;
        }

        private static void KiemTraCaChongLan(SqlConnection conn, SqlTransaction tran,
            LichLamViecDTO ca, int maCaBoQua)
        {
            if (ca == null || !GioCaHopLe(ca))
                throw new LoiNghiepVuHoSoAdmin("Giờ ca làm việc không hợp lệ.");

            var danhSach = DocTheoBacSiVaNgay(conn, tran, ca.MaBacSi, ca.NgayLam);
            if (danhSach.Any(x => x.MaLichLamViec != maCaBoQua &&
                    x.GioBatDau < ca.GioKetThuc && x.GioKetThuc > ca.GioBatDau))
                throw new LoiNghiepVuHoSoAdmin("Ca làm việc chồng lấn với ca khác của bác sĩ.");
        }

        private static void KiemTraLichHenCuaCa(SqlConnection conn, SqlTransaction tran,
            int maCa, LichLamViecDTO caThayThe)
        {
            const string sqlCa = @"
                SELECT MaBacSi, NgayLam FROM LichLamViec WHERE MaLichLamViec = @MaCa";
            int maBacSi;
            DateTime ngayLam;
            using (var cmd = new SqlCommand(sqlCa, conn, tran))
            {
                cmd.Parameters.Add("@MaCa", SqlDbType.Int).Value = maCa;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return;
                    maBacSi = reader.GetInt32(0);
                    ngayLam = reader.GetDateTime(1);
                }
            }

            var cacCa = DocTheoBacSiVaNgay(conn, tran, maBacSi, ngayLam);
            var caCu = cacCa.Find(x => x.MaLichLamViec == maCa);
            if (caCu == null)
                return;

            cacCa.Remove(caCu);
            if (caThayThe != null && caThayThe.MaBacSi == maBacSi &&
                caThayThe.NgayLam.Date == ngayLam.Date)
                cacCa.Add(caThayThe);

            const string sqlHen = @"
                DECLARE @BayGio datetime = GETDATE();
                SELECT GioKham FROM LichHen
                WHERE MaBacSi = @MaBacSi AND NgayKham = @NgayLam
                  AND TrangThai IN (N'Chờ xác nhận', N'Đã xác nhận')
                  AND (NgayKham > CAST(@BayGio AS date)
                       OR (NgayKham = CAST(@BayGio AS date) AND GioKham > CAST(@BayGio AS time)))";
            using (var cmd = new SqlCommand(sqlHen, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                cmd.Parameters.Add("@NgayLam", SqlDbType.Date).Value = ngayLam.Date;
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var gio = reader.GetTimeSpan(0);
                        if (gio < caCu.GioBatDau || gio >= caCu.GioKetThuc)
                            continue;

                        // Lịch từ trước có thể lệch lưới hoặc thiếu thời lượng.
                        // Không để thao tác sửa/xóa ca làm giảm mức bao phủ hiện có.
                        var gioKetThucKham = gio + ThoiLuongKham;
                        bool conCa = LaSlotHopLe(caCu, gio)
                            ? cacCa.Any(ca => LaSlotHopLe(ca, gio))
                            : cacCa.Any(ca => gio >= ca.GioBatDau && gioKetThucKham <= ca.GioKetThuc);
                        if (!conCa)
                            throw new LoiNghiepVuHoSoAdmin("Không thể thay đổi ca vì có lịch hẹn còn hiệu lực sẽ mất khung giờ.");
                    }
                }
            }
        }

        public bool KiemTraLichLamViec(int maBacSi, DateTime ngayKham, TimeSpan gioKham)
        {
            return LayTheoBacSiVaNgay(maBacSi, ngayKham).Any(ca => LaSlotHopLe(ca, gioKham));
        }

        public List<LichLamViecDTO> LayTheoBacSiVaNgay(
            int maBacSi,
            DateTime ngayKham)
        {
            using (var conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                return DocTheoBacSiVaNgay(conn, null, maBacSi, ngayKham);
            }
        }

        internal static List<LichLamViecDTO> DocTheoBacSiVaNgay(SqlConnection conn,
            SqlTransaction tran, int maBacSi, DateTime ngayKham)
        {
            List<LichLamViecDTO> danhSach =
                new List<LichLamViecDTO>();

            string sql = @"
        SELECT MaLichLamViec, MaBacSi,
               NgayLam, GioBatDau, GioKetThuc
        FROM LichLamViec
        WHERE MaBacSi = @MaBacSi
          AND NgayLam = @NgayKham
        ORDER BY GioBatDau;";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int)
                    .Value = maBacSi;

                cmd.Parameters.Add("@NgayKham", SqlDbType.Date)
                    .Value = ngayKham.Date;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LichLamViecDTO lich = new LichLamViecDTO();

                        lich.MaLichLamViec =
                            Convert.ToInt32(reader["MaLichLamViec"]);

                        lich.MaBacSi =
                            Convert.ToInt32(reader["MaBacSi"]);

                        lich.NgayLam =
                            Convert.ToDateTime(reader["NgayLam"]);

                        lich.GioBatDau =
                            (TimeSpan)reader["GioBatDau"];

                        lich.GioKetThuc =
                            (TimeSpan)reader["GioKetThuc"];

                        danhSach.Add(lich);
                    }
                }
            }

            return danhSach;
        }


    }

}
