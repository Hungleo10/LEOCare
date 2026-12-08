using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class LichHenBLL
    {
        private LichHenDAL lichHenDAL = new LichHenDAL();

        // 1. Lấy danh sách lịch hẹn
        public List<LichHenDTO> LayDanhSach()
        {
            return lichHenDAL.LayDanhSach();
        }

        // Lấy danh sách lịch hẹn của tài khoản bệnh nhân
        public List<LichHenDTO> LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                return new List<LichHenDTO>();
            }

            return lichHenDAL.LayTheoMaTaiKhoan(maTaiKhoan);
        }

        public LichHenDTO LayChiTietCuaBenhNhan(
            int maLichHen,
            int maTaiKhoan)
        {
            // Kiểm tra mã lịch hẹn và mã tài khoản
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return null;
            }

            // Gọi DAL để lấy lịch hẹn thuộc tài khoản bệnh nhân
            return lichHenDAL.LayChiTietCuaBenhNhan(
                maLichHen,
                maTaiKhoan
            );
        }

        public bool HuyLichHenCuaBenhNhan(int maLichHen, int maTaiKhoan)
        {
            // Kiểm tra mã lịch hẹn và mã tài khoản
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return false;
            }

            // Gọi DAL để thực hiện hủy lịch hẹn
            return lichHenDAL.HuyLichHenCuaBenhNhan(
                maLichHen,
                maTaiKhoan
            );
        }



        // 2. Kiểm tra dữ liệu lịch hẹn
        private bool KiemTraThongTin(LichHenDTO lich)
        {
            return lich != null && lich.MaBenhNhan > 0 && KiemTraThongTinLichKham(lich);
        }

        private bool KiemTraThongTinLichKham(LichHenDTO lich)
        {
            if (lich.MaBacSi <= 0)
            {
                return false;
            }

            if (lich.NgayKham == DateTime.MinValue)
            {
                return false;
            }

            if (lich.GioKham < TimeSpan.Zero ||
                lich.GioKham >= TimeSpan.FromDays(1))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(lich.TrangThai))
            {
                return false;
            }

            lich.LyDoKham = string.IsNullOrWhiteSpace(lich.LyDoKham)
                ? null
                : lich.LyDoKham.Trim();

            lich.TrangThai = lich.TrangThai.Trim();

            return true;
        }

        public bool Them(LichHenDTO lich)
        {
            if (!KiemTraThongTin(lich))
            {
                return false;
            }

            return lichHenDAL.Them(lich);
        }

        public bool DatLichKhamChoBenhNhan(
            int maTaiKhoan,
            int maBacSi,
            DateTime ngayKham,
            TimeSpan gioKham,
            string lyDoKham)
        {
            if (maTaiKhoan <= 0)
                return false;

            var lich = new LichHenDTO
            {
                MaBacSi = maBacSi,
                NgayKham = ngayKham,
                GioKham = gioKham,
                LyDoKham = lyDoKham,
                TrangThai = "Chờ xác nhận"
            };

            // DAL xác định MaBenhNhan từ tài khoản trong chính transaction thêm lịch.
            return KiemTraThongTinLichKham(lich) &&
                lichHenDAL.DatLichKhamChoBenhNhan(lich, maTaiKhoan);
        }


        // 4. Cập nhật lịch hẹn
        public bool CapNhat(LichHenDTO lich)
        {
            if (lich == null || lich.MaLichHen <= 0)
            {
                return false;
            }

            if (!KiemTraThongTin(lich))
            {
                return false;
            }

            return lichHenDAL.CapNhat(lich);
        }

        // 5. Xóa lịch hẹn
        public bool Xoa(int maLichHen)
        {
            if (maLichHen <= 0)
            {
                return false;
            }

            return lichHenDAL.Xoa(maLichHen);
        }
        public int DemSoLuong()
        {
            LichHenDAL dal = new LichHenDAL();
            return dal.DemSoLuong();
        }

        public List<LichHenDTO> LayLichHenCuaBacSi(int maTaiKhoan)
        {
            // Kiểm tra mã tài khoản hợp lệ
            if (maTaiKhoan <= 0)
            {
                return new List<LichHenDTO>();
            }

            // Lấy lịch hẹn thuộc tài khoản bác sĩ
            return lichHenDAL.LayLichHenCuaBacSi(maTaiKhoan);
        }


        public LichHenDTO LayChiTietCuaBacSi(
            int maLichHen,
            int maTaiKhoan)
        {
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return null;
            }

            return lichHenDAL.LayChiTietCuaBacSi(
                maLichHen,
                maTaiKhoan
            );
        }

        public List<LichHenDTO> LayTrangLichHenChoBacSi(int maTaiKhoan,
            int? maLichHen, out LichHenDTO chiTiet)
        {
            return lichHenDAL.LayTrangLichHenChoBacSi(maTaiKhoan, maLichHen, out chiTiet);
        }

        public bool XacNhanLichHenCuaBacSi(
            int maLichHen,
            int maTaiKhoan)
        {
            // Kiểm tra dữ liệu đầu vào
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return false;
            }

            // Gọi DAL để xác nhận lịch hẹn
            return lichHenDAL.XacNhanLichHenCuaBacSi(
                maLichHen,
                maTaiKhoan
            );
        }
        public bool XacNhanLichHenChoAdmin(
    int maLichHen,
    int maTaiKhoan)
        {
            // Kiểm tra dữ liệu đầu vào
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return false;
            }

            // Gọi DAL xác nhận lịch hẹn
            return lichHenDAL.XacNhanLichHenChoAdmin(
                maLichHen,
                maTaiKhoan
            );
        }
        public bool HuyLichHenChoAdmin(
    int maLichHen,
    int maTaiKhoan)
        {
            // Kiểm tra dữ liệu đầu vào
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return false;
            }

            // Gọi DAL để hủy lịch hẹn
            return lichHenDAL.HuyLichHenChoAdmin(
                maLichHen,
                maTaiKhoan
            );
        }
        public bool ThemLichHenChoAdmin(
    LichHenDTO lich,
    int maTaiKhoan)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (lich == null || maTaiKhoan <= 0)
            {
                return false;
            }

            // 2. Đây là lịch hẹn mới
            lich.MaLichHen = 0;

            // 3. Thiết lập trạng thái ban đầu
            lich.TrangThai = "Chờ xác nhận";

            // 4. Kiểm tra nghiệp vụ hiện tại
            if (!KiemTraThongTin(lich))
            {
                return false;
            }

            // 5. Gọi DAL dành riêng cho Admin
            return lichHenDAL.ThemLichHenChoAdmin(
                lich,
                maTaiKhoan
            );
        }
        public bool CapNhatLichHenChoAdmin(
            LichHenDTO lich,
            int maTaiKhoan)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (lich == null ||
                lich.MaLichHen <= 0 ||
                maTaiKhoan <= 0)
            {
                return false;
            }

            // 2. Giá trị phục vụ kiểm tra thông tin.
            // Trạng thái thực tế sẽ do DAL quyết định.
            lich.TrangThai = "Chờ xác nhận";

            // 3. Kiểm tra nghiệp vụ lịch hẹn
            if (!KiemTraThongTin(lich))
            {
                return false;
            }

            // 4. Cập nhật lịch hẹn
            return lichHenDAL.CapNhatLichHenChoAdmin(
                lich,
                maTaiKhoan
            );
        }
    }
}
