using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class ThuocDTO
    {
        public int MaThuoc { get; set; }

        public string TenThuoc { get; set; }

        public string DonViTinh { get; set; }

        public decimal Gia { get; set; }

        public int SoLuongTon { get; set; }

        public string MoTa { get; set; }
    }
}
