using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class TaiKhoanDTO
    {
        public int MaTaiKhoan { get; set; }

        public string TenDangNhap { get; set; }

        public string MatKhauHash { get; set; }

        public string Salt { get; set; }

        public string VaiTro { get; set; }

        public bool TrangThai { get; set; }

        public long PhienBanPhien { get; set; }
    }
}
