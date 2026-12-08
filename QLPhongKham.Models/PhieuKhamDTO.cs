using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class PhieuKhamDTO
    {
        public int MaPhieuKham { get; set; }

        public int MaLichHen { get; set; }
        public string TenBenhNhan { get; set; }
        public int MaBacSi { get; set; }
        public string TenBacSi { get; set; }

        public string TrieuChung { get; set; }

        public string ChanDoan { get; set; }

        public string GhiChu { get; set; }

        public DateTime NgayKham { get; set; }                  
    }
}
