using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class ThongKeBacSiDTO
    {
        // ================= CÔNG VIỆC HÔM NAY =================

        public int TongLichHenHomNay { get; set; }

        public int LichHenChoXacNhanHomNay { get; set; }

        public int LichHenHoanThanhHomNay { get; set; }

        public int PhieuKhamChuaKeDon { get; set; }

        // ================= THỐNG KÊ THEO THỜI GIAN =================

        public int TongLichHen { get; set; }

        public int TongLuotKham { get; set; }

        public int TongBenhNhan { get; set; }

        public int TongDonThuocHoanTat { get; set; }

        public int TongLichHenHoanThanh { get; set; }

        // ================= TỶ LỆ HOÀN THÀNH =================

        public double TyLeHoanThanh
        {
            get
            {
                if (TongLichHen == 0)
                {
                    return 0;
                }

                return Math.Round(
                    (double)TongLichHenHoanThanh
                    / TongLichHen * 100, 1);
            }
        }
    }
}
