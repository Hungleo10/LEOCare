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
    public class LienHeDAL
    {
        public bool Them(LienHeDTO lienHe)
        {
            string sql = @"
                INSERT INTO LienHe
                (
                    HoTen,
                    Email,
                    SoDienThoai,
                    ChuDe,
                    NoiDung
                )
                VALUES
                (
                    @HoTen,
                    @Email,
                    @SoDienThoai,
                    @ChuDe,
                    @NoiDung
                )";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100)
                    .Value = lienHe.HoTen;

                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150)
                    .Value = lienHe.Email;

                cmd.Parameters.Add("@SoDienThoai", SqlDbType.VarChar, 15)
                    .Value = string.IsNullOrWhiteSpace(lienHe.SoDienThoai)
                        ? (object)DBNull.Value
                        : lienHe.SoDienThoai;

                cmd.Parameters.Add("@ChuDe", SqlDbType.NVarChar, 200)
                    .Value = lienHe.ChuDe;

                cmd.Parameters.Add("@NoiDung", SqlDbType.NVarChar, -1)
                    .Value = lienHe.NoiDung;

                conn.Open();

                int soDongAnhHuong = cmd.ExecuteNonQuery();

                return soDongAnhHuong > 0;
            }
        }


        public List<LienHeDTO> LayDanhSach()
        {
            List<LienHeDTO> danhSach = new List<LienHeDTO>();

            string sql = @"
                SELECT
                    MaLienHe,
                    HoTen,
                    Email,
                    SoDienThoai,
                    ChuDe,
                    NoiDung,
                    NgayGui,
                    TrangThai
                FROM LienHe
                ORDER BY NgayGui DESC, MaLienHe DESC";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LienHeDTO lienHe = new LienHeDTO
                        {
                            MaLienHe = Convert.ToInt32(
                                reader["MaLienHe"]),

                            HoTen = reader["HoTen"].ToString(),

                            Email = reader["Email"].ToString(),

                            SoDienThoai =
                                reader["SoDienThoai"] == DBNull.Value
                                    ? ""
                                    : reader["SoDienThoai"].ToString(),

                            ChuDe = reader["ChuDe"].ToString(),

                            NoiDung = reader["NoiDung"].ToString(),

                            NgayGui = Convert.ToDateTime(
                                reader["NgayGui"]),

                            TrangThai = Convert.ToBoolean(
                                reader["TrangThai"])
                        };

                        danhSach.Add(lienHe);
                    }
                }
            }

            return danhSach;
        }

        public LienHeDTO LayTheoMa(int maLienHe)
        {
            string sql = @"
                SELECT
                    MaLienHe,
                    HoTen,
                    Email,
                    SoDienThoai,
                    ChuDe,
                    NoiDung,
                    NgayGui,
                    TrangThai
                FROM LienHe
                WHERE MaLienHe = @MaLienHe";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaLienHe", SqlDbType.Int)
                    .Value = maLienHe;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new LienHeDTO
                        {
                            MaLienHe = Convert.ToInt32(
                                reader["MaLienHe"]),

                            HoTen = reader["HoTen"].ToString(),

                            Email = reader["Email"].ToString(),

                            SoDienThoai =
                                reader["SoDienThoai"] == DBNull.Value
                                    ? ""
                                    : reader["SoDienThoai"].ToString(),

                            ChuDe = reader["ChuDe"].ToString(),

                            NoiDung = reader["NoiDung"].ToString(),

                            NgayGui = Convert.ToDateTime(
                                reader["NgayGui"]),

                            TrangThai = Convert.ToBoolean(
                                reader["TrangThai"])
                        };
                    }
                }
            }

            return null;
        }

        public bool CapNhatTrangThai(int maLienHe, bool trangThai)
        {
            string sql = @"
                UPDATE LienHe
                SET TrangThai = @TrangThai
                WHERE MaLienHe = @MaLienHe";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaLienHe", SqlDbType.Int)
                    .Value = maLienHe;

                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                    .Value = trangThai;

                conn.Open();

                int soDongAnhHuong = cmd.ExecuteNonQuery();

                return soDongAnhHuong > 0;
            }
        }

    }
}
