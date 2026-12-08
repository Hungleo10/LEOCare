using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class BenhNhanBacSiDTO
    {
        // Thông tin bệnh nhân
        public int MaBenhNhan { get; set; }

        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        public string GioiTinh { get; set; }

        public string SoDienThoai { get; set; }

        // Thống kê khám bệnh
        public int SoLuotKham { get; set; }

        public int SoLuotKhamThangNay { get; set; }

        public DateTime? NgayKhamGanNhat { get; set; }
    }
}
