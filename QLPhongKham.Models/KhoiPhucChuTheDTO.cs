namespace QLPhongKham.Models
{
    /// <summary>
    /// Chủ thể hợp lệ cho luồng khôi phục tài khoản công khai.
    /// Chỉ nhận VaiTro BenhNhan hoặc BacSi; Admin không bao giờ được trả về.
    /// </summary>
    public sealed class KhoiPhucChuTheDTO
    {
        public int MaTaiKhoan { get; set; }

        public string TenDangNhap { get; set; }

        public string VaiTro { get; set; }

        public int MaHoSo { get; set; }

        public string EmailDaXacMinh { get; set; }

        public bool HopLe
        {
            get
            {
                return MaTaiKhoan > 0
                    && MaHoSo > 0
                    && (VaiTro == "BenhNhan" || VaiTro == "BacSi")
                    && !string.IsNullOrWhiteSpace(TenDangNhap)
                    && !string.IsNullOrWhiteSpace(EmailDaXacMinh);
            }
        }
    }
}
