using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class TinTucDTO
    {
        public int MaTinTuc { get; set; }

        public string TieuDe { get; set; }

        public string TomTat { get; set; }

        public string NoiDung { get; set; }

        public string AnhDaiDien { get; set; }

        public string DanhMuc { get; set; }

        public DateTime NgayDang { get; set; }

        public bool TrangThai { get; set; }
    }
}
