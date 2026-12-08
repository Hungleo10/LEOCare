using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class LichHenDTO
    {
        public int MaLichHen { get; set; }

        public int MaBenhNhan { get; set; }
        public string TenBenhNhan { get; set; }


        public int MaBacSi { get; set; }
        public string TenBacSi { get; set; }

        public DateTime NgayKham { get; set; }

        public TimeSpan GioKham { get; set; }

        public string LyDoKham { get; set; }

        public string TrangThai { get; set; }

        public bool TrungThongTinBuoiKham(LichHenDTO lich)
        {
            return lich != null && MaLichHen == lich.MaLichHen &&
                MaBenhNhan == lich.MaBenhNhan && MaBacSi == lich.MaBacSi &&
                NgayKham.Date == lich.NgayKham.Date && GioKham == lich.GioKham &&
                TenBenhNhan == lich.TenBenhNhan && TenBacSi == lich.TenBacSi &&
                (LyDoKham ?? "") == (lich.LyDoKham ?? "") && TrangThai == lich.TrangThai;
        }
    }
}
