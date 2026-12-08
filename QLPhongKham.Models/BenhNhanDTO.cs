using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class BenhNhanDTO
    {
        public int MaBenhNhan { get; set; }

        public int? MaTaiKhoan { get; set; }

        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        public string GioiTinh { get; set; }

        public string SoDienThoai { get; set; }

        public string Email { get; set; }

        public string DiaChi { get; set; }
    }
}
