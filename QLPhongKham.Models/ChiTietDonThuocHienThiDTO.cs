using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class ChiTietDonThuocHienThiDTO
    {
        public int MaChiTiet { get; set; }
        public int MaDonThuoc { get; set; }
        public int MaThuoc { get; set; }

        public string TenThuoc { get; set; }
        public string DonViTinh { get; set; }

        public decimal? DonGia { get; set; }
        public int SoLuong { get; set; }

        public decimal? ThanhTien => DonGia * SoLuong;

        public string CachDung { get; set; }
    }
}
