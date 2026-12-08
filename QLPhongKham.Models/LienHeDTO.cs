using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class LienHeDTO
    {
        public int MaLienHe { get; set; }

        public string HoTen { get; set; }

        public string Email { get; set; }

        public string SoDienThoai { get; set; }

        public string ChuDe { get; set; }

        public string NoiDung { get; set; }

        public DateTime NgayGui { get; set; }

        public bool TrangThai { get; set; }
    }
}
