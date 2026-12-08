using System;

namespace QLPhongKham.Models
{
    public class OTPDTO
    {
        public Guid MaYeuCau { get; set; }

        public int MaTaiKhoan { get; set; }

        /// <summary>
        /// Chủ thể OTP: BenhNhan hoặc BacSi. Không dùng Admin.
        /// Với dữ liệu cũ trước migration, giá trị mặc định là BenhNhan.
        /// </summary>
        public string VaiTro { get; set; }

        /// <summary>
        /// Mã hồ sơ Bệnh nhân. Chỉ có giá trị khi VaiTro = BenhNhan.
        /// </summary>
        public int? MaBenhNhan { get; set; }

        /// <summary>
        /// Mã hồ sơ Bác sĩ. Chỉ có giá trị khi VaiTro = BacSi.
        /// </summary>
        public int? MaBacSi { get; set; }

        /// <summary>
        /// Mã hồ sơ tổng quát theo VaiTro, dùng nội bộ BLL/DAL.
        /// Không phải cột trong bảng YeuCauOTP.
        /// </summary>
        public int MaHoSo { get; set; }

        public string MucDich { get; set; }

        /// <summary>
        /// Tên đăng nhập của chủ thể. Không phải cột trong YeuCauOTP;
        /// dùng để chuyển tiếp kết quả tra cứu trong luồng khôi phục username.
        /// </summary>
        public string TenDangNhap { get; set; }

        public string EmailNhan { get; set; }

        public byte[] MaBamOTP { get; set; }

        public byte[] SaltOTP { get; set; }

        public long PhienBanTaiKhoan { get; set; }

        public int SoLanNhapSai { get; set; }

        public DateTime LanGuiCuoi { get; set; }

        public DateTime HetHanLuc { get; set; }

        public bool DaXacThuc { get; set; }

        public bool DaSuDung { get; set; }

        public bool DaHuy { get; set; }

        public DateTime NgayTao { get; set; }
    }
}
