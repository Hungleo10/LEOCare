using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class PhieuKhamDonThuocDTO
    {
        public int MaPhieuKham { get; set; }
        public string TenBenhNhan { get; set; }
        public string TenBacSi { get; set; }
        public DateTime NgayKham { get; set; }
    }
}
