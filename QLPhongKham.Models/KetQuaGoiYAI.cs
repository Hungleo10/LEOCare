using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class KetQuaGoiYAI
    {
        public bool CanhBaoKhanCap { get; set; }

        public List<int> MaChuyenKhoa { get; set; }
            = new List<int>();

        public string LyDo { get; set; }

        public string LuuY { get; set; }
    }
}
