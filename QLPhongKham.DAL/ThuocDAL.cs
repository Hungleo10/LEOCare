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
    public class ThuocDAL
    {
        public List<ThuocDTO> LayDanhSach()
        {
            List<ThuocDTO> danhSach = new List<ThuocDTO>();
            {
                using (SqlConnection conn = KetNoi.TaoKetNoi())
                {
                    string sql = @"SELECT MaThuoc, TenThuoc, DonViTinh,
                                      Gia, SoLuongTon, MoTa
                               FROM Thuoc
                               ORDER BY MaThuoc DESC";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ThuocDTO thuoc = new ThuocDTO
                        {
                            MaThuoc = Convert.ToInt32(reader["MaThuoc"]),
                            TenThuoc = reader["TenThuoc"].ToString(),
                            DonViTinh = reader["DonViTinh"].ToString(),
                            Gia = Convert.ToDecimal(reader["Gia"]),
                            SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                            MoTa = reader["MoTa"] == DBNull.Value
                            ? null : reader["MoTa"].ToString()
                        };
                        danhSach.Add(thuoc);
                    }
                }
                return danhSach;
            }
        }
        public bool Them(ThuocDTO thuoc)
        {
            return Them(thuoc, null, out _);
        }

        public bool ThemThuocChoAdmin(int maAdmin, ThuocDTO thuoc, out bool daBatDauCommit)
        {
            return Them(thuoc, maAdmin, out daBatDauCommit);
        }

        private bool Them(ThuocDTO thuoc, int? maAdmin, out bool daBatDauCommit)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                string sql = @"INSERT INTO Thuoc
                               (TenThuoc, DonViTinh, Gia, SoLuongTon, MoTa)
                               VALUES
                               (@TenThuoc, @DonViTinh, @Gia, @SoLuongTon, @MoTa)";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    GanThongTinThuoc(cmd, thuoc);
                    return ThucThiGhi(cmd);
                }
            }, out daBatDauCommit);
        }

        public bool CapNhat(ThuocDTO thuoc)
        {
            return CapNhat(thuoc, null, out _);
        }

        public bool CapNhatThuocChoAdmin(int maAdmin, ThuocDTO thuoc, out bool daBatDauCommit)
        {
            return CapNhat(thuoc, maAdmin, out daBatDauCommit);
        }

        private bool CapNhat(ThuocDTO thuoc, int? maAdmin, out bool daBatDauCommit)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                string sql = @"UPDATE Thuoc
                               SET TenThuoc = @TenThuoc,
                                   DonViTinh = @DonViTinh,
                                    Gia = @Gia,
                                   MoTa = @MoTa
                               WHERE MaThuoc = @MaThuoc";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaThuoc", thuoc.MaThuoc);
                    GanThongTinThuoc(cmd, thuoc, ganTonKho: false);
                    return ThucThiGhi(cmd);
                }
            }, out daBatDauCommit);
        }

        public bool KiemKeTonKhoChoAdmin(int maAdmin, int maThuoc, int tonGoc, int tonMoi,
            out bool daBatDauCommit)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                const string sql = @"
                    UPDATE Thuoc SET SoLuongTon = @TonMoi
                    WHERE MaThuoc = @MaThuoc AND SoLuongTon = @TonGoc";
                using (var cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.Add("@MaThuoc", SqlDbType.Int).Value = maThuoc;
                    cmd.Parameters.Add("@TonGoc", SqlDbType.Int).Value = tonGoc;
                    cmd.Parameters.Add("@TonMoi", SqlDbType.Int).Value = tonMoi;
                    return ThucThiGhi(cmd);
                }
            }, out daBatDauCommit);
        }

        public bool Xoa(int maThuoc)
        {
            return Xoa(maThuoc, null, out _);
        }

        public bool XoaThuocChoAdmin(int maAdmin, int maThuoc, out bool daBatDauCommit)
        {
            return Xoa(maThuoc, maAdmin, out daBatDauCommit);
        }

        private bool Xoa(int maThuoc, int? maAdmin, out bool daBatDauCommit)
        {
            return BacSiDAL.GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                string sql = "DELETE FROM Thuoc WHERE MaThuoc = @MaThuoc";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaThuoc", maThuoc);
                    return ThucThiGhi(cmd);
                }
            }, out daBatDauCommit);
        }

        private static void GanThongTinThuoc(SqlCommand cmd, ThuocDTO thuoc, bool ganTonKho = true)
        {
            cmd.Parameters.AddWithValue("@TenThuoc", thuoc.TenThuoc);
            cmd.Parameters.AddWithValue("@DonViTinh", thuoc.DonViTinh);
            cmd.Parameters.AddWithValue("@Gia", thuoc.Gia);
            if (ganTonKho)
                cmd.Parameters.Add("@SoLuongTon", SqlDbType.Int).Value = thuoc.SoLuongTon;
            cmd.Parameters.Add("@MoTa", SqlDbType.NVarChar, 500).Value =
                (object)thuoc.MoTa ?? DBNull.Value;
        }

        private static bool ThucThiGhi(SqlCommand cmd)
        {
            if (cmd.Transaction == null)
                return cmd.ExecuteNonQuery() > 0;

            // Lấy số dòng của lệnh ghi đích thay vì cộng số dòng từ trigger.
            cmd.CommandText += "; SET @SoDongGhi = @@ROWCOUNT;";
            SqlParameter soDongGhi = cmd.Parameters.Add("@SoDongGhi", SqlDbType.Int);
            soDongGhi.Direction = ParameterDirection.Output;
            cmd.ExecuteNonQuery();
            return (int)soDongGhi.Value > 0;
        }

        public List<ThuocDTO> TimKiem(string tuKhoa)
        {
            List<ThuocDTO> danhSach = new List<ThuocDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"SELECT MaThuoc, TenThuoc, DonViTinh,
                                      Gia, SoLuongTon, MoTa
                               FROM Thuoc
                               WHERE TenThuoc LIKE @TuKhoa
                                  OR DonViTinh LIKE @TuKhoa
                               ORDER BY MaThuoc DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ThuocDTO thuoc = new ThuocDTO
                    {
                        MaThuoc = Convert.ToInt32(reader["MaThuoc"]),
                        TenThuoc = reader["TenThuoc"].ToString(),
                        DonViTinh = reader["DonViTinh"].ToString(),
                        Gia = Convert.ToDecimal(reader["Gia"]),
                        SoLuongTon = Convert.ToInt32(reader["SoLuongTon"]),
                        MoTa = reader["MoTa"] == DBNull.Value
                            ? null : reader["MoTa"].ToString()
                    };

                    danhSach.Add(thuoc);
                }
            }

            return danhSach;
        }
    }
}
