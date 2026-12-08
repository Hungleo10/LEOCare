using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.DAL
{
    public class ThongKeDAL
    {
        public ThongKeDTO LayThongKeTongQuan()
        {
            ThongKeDTO tk = new ThongKeDTO();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        (SELECT COUNT(*) FROM BenhNhan)
                            AS TongBenhNhan,

                        (SELECT COUNT(*) FROM BacSi)
                            AS TongBacSi,

                        (SELECT COUNT(*)
                         FROM LichHen
                         WHERE NgayKham = @NgayHienTai)
                            AS LichHenHomNay,

                        (SELECT COUNT(*)
                         FROM PhieuKham
                         WHERE NgayKham >= @NgayHienTai
                           AND NgayKham < DATEADD(DAY, 1, @NgayHienTai))
                            AS LuotKhamHomNay;
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue(
                        "@NgayHienTai", DateTime.Today);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            tk.TongBenhNhan =
                                Convert.ToInt32(reader["TongBenhNhan"]);

                            tk.TongBacSi =
                                Convert.ToInt32(reader["TongBacSi"]);

                            tk.LichHenHomNay =
                                Convert.ToInt32(reader["LichHenHomNay"]);

                            tk.LuotKhamHomNay =
                                Convert.ToInt32(reader["LuotKhamHomNay"]);
                        }
                    }

                }
            }
            return tk;
        }
    }
}