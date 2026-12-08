using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.DAL
{
    public class ChuyenKhoaDAL
    {
        public List<ChuyenKhoaDTO> LayDanhSach()
        {
            List<ChuyenKhoaDTO> danhSach = new List<ChuyenKhoaDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                string sql = @"
                    SELECT MaChuyenKhoa, TenChuyenKhoa, MoTa
                    FROM ChuyenKhoa
                    ORDER BY MaChuyenKhoa;
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ChuyenKhoaDTO ck = new ChuyenKhoaDTO();

                        ck.MaChuyenKhoa =
                            Convert.ToInt32(reader["MaChuyenKhoa"]);

                        ck.TenChuyenKhoa =
                            reader["TenChuyenKhoa"].ToString();

                        ck.MoTa = reader["MoTa"] == DBNull.Value
                            ? ""
                            : reader["MoTa"].ToString();

                        danhSach.Add(ck);
                    }
                }
            }
            return danhSach;
        }

        public bool Them(ChuyenKhoaDTO ck)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                string sql = @"
                    INSERT INTO ChuyenKhoa (TenChuyenKhoa, MoTa)
                    VALUES (@TenChuyenKhoa, @MoTa);
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenChuyenKhoa", ck.TenChuyenKhoa);

                    cmd.Parameters.AddWithValue(
                        "@MoTa",
                        string.IsNullOrWhiteSpace(ck.MoTa)
                            ? (object)DBNull.Value
                            : ck.MoTa);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CapNhat(ChuyenKhoaDTO ck)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                string sql = @"
                    UPDATE ChuyenKhoa
                    SET TenChuyenKhoa = @TenChuyenKhoa,
                        MoTa = @MoTa
                    WHERE MaChuyenKhoa = @MaChuyenKhoa;
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaChuyenKhoa", ck.MaChuyenKhoa);

                    cmd.Parameters.AddWithValue(
                        "@TenChuyenKhoa", ck.TenChuyenKhoa);

                    cmd.Parameters.AddWithValue(
                        "@MoTa",
                        string.IsNullOrWhiteSpace(ck.MoTa)
                            ? (object)DBNull.Value
                            : ck.MoTa);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool Xoa(int maChuyenKhoa)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                string sql = @"
                    DELETE FROM ChuyenKhoa
                    WHERE MaChuyenKhoa = @MaChuyenKhoa;
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaChuyenKhoa", maChuyenKhoa);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public int DemSoLuong()
        {
            string sql = "SELECT COUNT(*) FROM ChuyenKhoa";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public ChuyenKhoaDTO LayTheoMa(int maChuyenKhoa)
        {
            string sql = @"
        SELECT MaChuyenKhoa, TenChuyenKhoa, MoTa
        FROM ChuyenKhoa
        WHERE MaChuyenKhoa = @MaChuyenKhoa";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@MaChuyenKhoa", maChuyenKhoa);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ChuyenKhoaDTO
                        {
                            MaChuyenKhoa =
                                Convert.ToInt32(reader["MaChuyenKhoa"]),

                            TenChuyenKhoa =
                                reader["TenChuyenKhoa"].ToString(),

                            MoTa = reader["MoTa"] == DBNull.Value
                                ? ""
                                : reader["MoTa"].ToString()
                        };
                    }
                }
            }

            return null;
        }
    }
}
