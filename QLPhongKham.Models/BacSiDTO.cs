using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.Models
{
    public class BacSiDTO
    {
        public int MaBacSi { get; set; }

        public int? MaTaiKhoan { get; set; }

        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        public string GioiTinh { get; set; }

        public string SoDienThoai { get; set; }

        public string Email { get; set; }

        /// <summary>
        /// Email đã được Bác sĩ xác minh bằng OTP. NULL nghĩa là chưa xác minh.
        /// </summary>
        public string EmailDaXacMinh { get; set; }

        public DateTime? EmailXacMinhLuc { get; set; }

        public string AnhDaiDien { get; set; }

        public int MaChuyenKhoa { get; set; }

        // Thông tin chuyên môn bác sĩ
        public string HocVi { get; set; }

        public int? SoNamKinhNghiem { get; set; }

        public string GioiThieu { get; set; }

        public string QuaTrinhCongTac { get; set; }
    }
}
