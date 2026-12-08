using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class ThongKeBacSiBLL
    {
        private ThongKeBacSiDAL dal =
            new ThongKeBacSiDAL();

        // ================= KIỂM TRA DỮ LIỆU =================

        private bool KiemTraDuLieu(
            int maTaiKhoan,
            DateTime tuNgay,
            DateTime denNgay)
        {
            return maTaiKhoan > 0
                && tuNgay.Date <= denNgay.Date
                && denNgay.Date < DateTime.MaxValue.Date
                && (denNgay.Date - tuNgay.Date).TotalDays <= 365;
        }

        // ================= XÁC ĐỊNH KHOẢNG THỜI GIAN =================

        public void XacDinhKhoangThoiGian(
            string boLoc,
            out DateTime tuNgay,
            out DateTime denNgay,
            out bool theoThang)
        {
            DateTime homNay = DateTime.Today;

            theoThang = false;

            switch (boLoc)
            {
                case "Tuan":
                    // Tuần bắt đầu từ thứ Hai
                    int soNgay =
                        ((int)homNay.DayOfWeek + 6) % 7;

                    tuNgay = homNay.AddDays(-soNgay);
                    denNgay = tuNgay.AddDays(6);
                    break;

                case "Nam":
                    tuNgay = new DateTime(
                        homNay.Year, 1, 1);

                    denNgay = new DateTime(
                        homNay.Year, 12, 31);

                    theoThang = true;
                    break;

                case "Thang":
                default:
                    tuNgay = new DateTime(
                        homNay.Year,
                        homNay.Month,
                        1);

                    denNgay = tuNgay
                        .AddMonths(1)
                        .AddDays(-1);
                    break;
            }
        }

        // ================= THỐNG KÊ TỔNG QUAN =================

        public ThongKeBacSiDTO LayThongKeTongQuan(
            int maTaiKhoan,
            DateTime tuNgay,
            DateTime denNgay)
        {
            if (!KiemTraDuLieu(
                maTaiKhoan, tuNgay, denNgay))
            {
                return new ThongKeBacSiDTO();
            }

            return dal.LayThongKeTongQuan(
                maTaiKhoan,
                tuNgay.Date,
                denNgay.Date
            );
        }

        // ================= BIỂU ĐỒ LƯỢT KHÁM =================

        public List<ThongKeLuotKhamDTO> LayThongKeLuotKham(
            int maTaiKhoan,
            DateTime tuNgay,
            DateTime denNgay,
            bool theoThang)
        {
            List<ThongKeLuotKhamDTO> ketQua =
                new List<ThongKeLuotKhamDTO>();

            if (!KiemTraDuLieu(
                maTaiKhoan, tuNgay, denNgay))
            {
                return ketQua;
            }

            List<ThongKeLuotKhamDTO> duLieu =
                dal.LayThongKeLuotKham(
                    maTaiKhoan,
                    tuNgay.Date,
                    denNgay.Date,
                    theoThang
                );

            Dictionary<DateTime, int> traCuu =
                duLieu.ToDictionary(
                    x => x.MocThoiGian.Date,
                    x => x.SoLuotKham
                );

            DateTime moc = theoThang
                ? new DateTime(
                    tuNgay.Year, tuNgay.Month, 1)
                : tuNgay.Date;

            while (moc <= denNgay.Date)
            {
                int soLuotKham;

                if (!traCuu.TryGetValue(
                    moc, out soLuotKham))
                {
                    soLuotKham = 0;
                }

                ketQua.Add(new ThongKeLuotKhamDTO
                {
                    MocThoiGian = moc,

                    Nhan = theoThang
                        ? "T" + moc.Month
                        : moc.ToString("dd/MM"),

                    SoLuotKham = soLuotKham
                });

                if (theoThang &&
                    moc.Year == denNgay.Year &&
                    moc.Month == denNgay.Month)
                {
                    break;
                }

                moc = theoThang
                    ? moc.AddMonths(1)
                    : moc.AddDays(1);
            }

            return ketQua;
        }

        // ================= BIỂU ĐỒ TRẠNG THÁI =================

        public List<ThongKeTrangThaiLichHenDTO>
            LayThongKeTrangThaiLichHen(
                int maTaiKhoan,
                DateTime tuNgay,
                DateTime denNgay)
        {
            List<ThongKeTrangThaiLichHenDTO> ketQua =
                new List<ThongKeTrangThaiLichHenDTO>();

            if (!KiemTraDuLieu(
                maTaiKhoan, tuNgay, denNgay))
            {
                return ketQua;
            }

            List<ThongKeTrangThaiLichHenDTO> duLieu =
                dal.LayThongKeTrangThaiLichHen(
                    maTaiKhoan,
                    tuNgay.Date,
                    denNgay.Date
                );

            string[] cacTrangThai =
            {
                "Đã hoàn thành",
                "Đã xác nhận",
                "Chờ xác nhận",
                "Đã hủy"
            };

            foreach (string trangThai in cacTrangThai)
            {
                int soLuong = duLieu
                    .Where(x => x.TrangThai == trangThai)
                    .Sum(x => x.SoLuong);

                ketQua.Add(
                    new ThongKeTrangThaiLichHenDTO
                    {
                        TrangThai = trangThai,
                        SoLuong = soLuong
                    });
            }

            // Giữ lại trạng thái khác nếu database có
            foreach (var item in duLieu)
            {
                if (!cacTrangThai.Contains(item.TrangThai))
                {
                    ketQua.Add(item);
                }
            }

            return ketQua;
        }
    }
}
