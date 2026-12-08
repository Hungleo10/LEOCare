using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class LichLamViecDTO
    {
        public int MaLichLamViec { get; set; }

        public int MaBacSi { get; set; }

        public DateTime NgayLam { get; set; }

        public TimeSpan GioBatDau { get; set; }

        public TimeSpan GioKetThuc { get; set; }
    }
}
