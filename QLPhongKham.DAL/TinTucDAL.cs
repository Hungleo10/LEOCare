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
    public class TinTucDAL
    {
        public List<TinTucDTO> LayDanhSach()
        {
            List<TinTucDTO> danhSach = new List<TinTucDTO>();

            string sql = @"
                SELECT MaTinTuc, TieuDe, TomTat,
                       AnhDaiDien, DanhMuc,
                       NgayDang, TrangThai
                FROM TinTuc
                ORDER BY NgayDang DESC, MaTinTuc DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TinTucDTO tin = new TinTucDTO();

                        tin.MaTinTuc =
                            Convert.ToInt32(reader["MaTinTuc"]);

                        tin.TieuDe =
                            reader["TieuDe"].ToString();

                        tin.TomTat =
                            reader["TomTat"].ToString();

                        tin.AnhDaiDien =
                            reader["AnhDaiDien"] == DBNull.Value
                            ? null
                            : reader["AnhDaiDien"].ToString();

                        tin.DanhMuc =
                            reader["DanhMuc"].ToString();

                        tin.NgayDang =
                            Convert.ToDateTime(reader["NgayDang"]);

                        tin.TrangThai =
                            Convert.ToBoolean(reader["TrangThai"]);

                        danhSach.Add(tin);
                    }
                }
            }

            return danhSach;
        }

        public List<TinTucDTO> LayDanhSachDaXuatBan(int soLuong = 0)
        {
            List<TinTucDTO> danhSach = new List<TinTucDTO>();

            string sql = @"
                SELECT " + (soLuong > 0 ? "TOP (@SoLuong) " : "") + @"
                       MaTinTuc, TieuDe, TomTat,
                       AnhDaiDien, DanhMuc,
                       NgayDang, TrangThai
                FROM TinTuc
                WHERE TrangThai = 1
                ORDER BY NgayDang DESC, MaTinTuc DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (soLuong > 0)
                {
                    cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = soLuong;
                }

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        TinTucDTO tin = new TinTucDTO();

                        tin.MaTinTuc =
                            Convert.ToInt32(reader["MaTinTuc"]);

                        tin.TieuDe =
                            reader["TieuDe"].ToString();

                        tin.TomTat =
                            reader["TomTat"].ToString();

                        tin.AnhDaiDien =
                            reader["AnhDaiDien"] == DBNull.Value
                            ? null
                            : reader["AnhDaiDien"].ToString();

                        tin.DanhMuc =
                            reader["DanhMuc"].ToString();

                        tin.NgayDang =
                            Convert.ToDateTime(reader["NgayDang"]);

                        tin.TrangThai =
                            Convert.ToBoolean(reader["TrangThai"]);

                        danhSach.Add(tin);
                    }
                }
            }

            return danhSach;
        }


        public TinTucDTO LayTheoMa(int maTinTuc)
        {
            string sql = @"
                SELECT MaTinTuc, TieuDe, TomTat,
                       NoiDung, AnhDaiDien, DanhMuc,
                       NgayDang, TrangThai
                FROM TinTuc
                WHERE MaTinTuc = @MaTinTuc";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaTinTuc", SqlDbType.Int
                ).Value = maTinTuc;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        TinTucDTO tin = new TinTucDTO();

                        tin.MaTinTuc =
                            Convert.ToInt32(reader["MaTinTuc"]);

                        tin.TieuDe =
                            reader["TieuDe"].ToString();

                        tin.TomTat =
                            reader["TomTat"].ToString();

                        tin.NoiDung =
                            reader["NoiDung"].ToString();

                        tin.AnhDaiDien =
                            reader["AnhDaiDien"] == DBNull.Value
                            ? null
                            : reader["AnhDaiDien"].ToString();

                        tin.DanhMuc =
                            reader["DanhMuc"].ToString();

                        tin.NgayDang =
                            Convert.ToDateTime(reader["NgayDang"]);

                        tin.TrangThai =
                            Convert.ToBoolean(reader["TrangThai"]);

                        return tin;
                    }
                }
            }

            return null;
        }

        public bool ThemTinTuc(TinTucDTO tin)
        {
            string sql = @"
        INSERT INTO TinTuc
        (
            TieuDe,
            TomTat,
            NoiDung,
            AnhDaiDien,
            DanhMuc,
            NgayDang,
            TrangThai
        )
        VALUES
        (
            @TieuDe,
            @TomTat,
            @NoiDung,
            @AnhDaiDien,
            @DanhMuc,
            GETDATE(),
            @TrangThai
        )";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TieuDe", SqlDbType.NVarChar, 250)
                    .Value = tin.TieuDe;

                cmd.Parameters.Add("@TomTat", SqlDbType.NVarChar, 500)
                    .Value = tin.TomTat;

                cmd.Parameters.Add("@NoiDung", SqlDbType.NVarChar, -1)
                    .Value = tin.NoiDung;

                cmd.Parameters.Add("@AnhDaiDien", SqlDbType.NVarChar, 500)
                    .Value = string.IsNullOrWhiteSpace(tin.AnhDaiDien)
                        ? (object)DBNull.Value
                        : tin.AnhDaiDien;

                cmd.Parameters.Add("@DanhMuc", SqlDbType.NVarChar, 100)
                    .Value = tin.DanhMuc;

                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                    .Value = tin.TrangThai;

                conn.Open();

                int soDongAnhHuong = cmd.ExecuteNonQuery();

                return soDongAnhHuong > 0;
            }
        }


        public bool CapNhatTinTuc(TinTucDTO tin)
        {
            string sql = @"
                UPDATE TinTuc
                SET
                    TieuDe = @TieuDe,
                    TomTat = @TomTat,
                    NoiDung = @NoiDung,
                    AnhDaiDien = @AnhDaiDien,
                    DanhMuc = @DanhMuc,
                    TrangThai = @TrangThai
                WHERE MaTinTuc = @MaTinTuc";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTinTuc", SqlDbType.Int)
                    .Value = tin.MaTinTuc;

                cmd.Parameters.Add("@TieuDe", SqlDbType.NVarChar, 250)
                    .Value = tin.TieuDe;

                cmd.Parameters.Add("@TomTat", SqlDbType.NVarChar, 500)
                    .Value = tin.TomTat;

                cmd.Parameters.Add("@NoiDung", SqlDbType.NVarChar, -1)
                    .Value = tin.NoiDung;

                cmd.Parameters.Add("@AnhDaiDien", SqlDbType.NVarChar, 500)
                    .Value = string.IsNullOrWhiteSpace(tin.AnhDaiDien)
                        ? (object)DBNull.Value
                        : tin.AnhDaiDien;

                cmd.Parameters.Add("@DanhMuc", SqlDbType.NVarChar, 100)
                    .Value = tin.DanhMuc;

                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                    .Value = tin.TrangThai;

                conn.Open();

                int soDongAnhHuong = cmd.ExecuteNonQuery();

                return soDongAnhHuong > 0;
            }
        }


        public bool XoaTinTuc(int maTinTuc)
        {
            string sql = @"
                DELETE FROM TinTuc
                WHERE MaTinTuc = @MaTinTuc";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTinTuc", SqlDbType.Int)
                    .Value = maTinTuc;

                conn.Open();

                int soDongAnhHuong = cmd.ExecuteNonQuery();

                return soDongAnhHuong > 0;
            }
        }


    }
}
