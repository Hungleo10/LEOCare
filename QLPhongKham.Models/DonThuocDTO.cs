using System;

namespace QLPhongKham.Models
{
    public class DonThuocDTO
    {
        public int MaDonThuoc { get; set; }

        public int MaBacSi { get; set; }
        public string TenBacSi { get; set; }

        public int MaPhieuKham { get; set; }

        public string TenBenhNhan { get; set; }

        public DateTime NgayKeDon { get; set; }

        public string GhiChu { get; set; }

        public string TrangThai { get; set; } = "BanNhap";
    }
}