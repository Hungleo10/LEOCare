using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class ChiTietDonThuocDTO
    {
        public int MaChiTiet { get; set; }

        public int MaDonThuoc { get; set; }

        public int MaThuoc { get; set; }

        public int SoLuong { get; set; }

        public string CachDung { get; set; }
    }
}
