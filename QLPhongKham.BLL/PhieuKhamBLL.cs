using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class PhieuKhamBLL
    {
        private PhieuKhamDAL phieuKhamDAL = new PhieuKhamDAL();
        private LichHenDAL lichHenDAL = new LichHenDAL();

        public List<PhieuKhamDTO> LayDanhSach()
        {
            return phieuKhamDAL.LayDanhSach();
        }
        public List<PhieuKhamDTO> LayLichSuTheoTaiKhoan(int maTaiKhoan)
        {
            // Kiểm tra mã tài khoản hợp lệ
            if (maTaiKhoan <= 0)
            {
                return new List<PhieuKhamDTO>();
            }

            // Gọi DAL lấy lịch sử khám của bệnh nhân
            return phieuKhamDAL.LayLichSuTheoTaiKhoan(maTaiKhoan);
        }

        public List<PhieuKhamDTO> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return phieuKhamDAL.LayDanhSach();
            }

            return phieuKhamDAL.TimKiem(tuKhoa.Trim());
        }

        private bool KiemTraThongTin(PhieuKhamDTO phieu)
        {
            if (phieu == null)
            {
                return false;
            }

            if (phieu.MaLichHen <= 0)
            {
                return false;
            }

            if (phieu.NgayKham == DateTime.MinValue)
            {
                return false;
            }

            phieu.TrieuChung = string.IsNullOrWhiteSpace(phieu.TrieuChung)
                ? null : phieu.TrieuChung.Trim();

            phieu.ChanDoan = string.IsNullOrWhiteSpace(phieu.ChanDoan)
                ? null : phieu.ChanDoan.Trim();

            phieu.GhiChu = string.IsNullOrWhiteSpace(phieu.GhiChu)
                ? null : phieu.GhiChu.Trim();

            return true;
        }

        public bool Them(PhieuKhamDTO phieu)
        {
            if (!KiemTraThongTin(phieu))
                return false;

            // Lấy thông tin lịch hẹn
            LichHenDTO lich = lichHenDAL.LayThongTinLichHen(phieu.MaLichHen);

            // Lịch hẹn không tồn tại hoặc đã bị hủy
            if (lich == null || lich.TrangThai == "Đã hủy")
                return false;

            // Kiểm tra lịch hẹn đã có phiếu khám chưa
            if (phieuKhamDAL.KiemTraPhieuKham(phieu.MaLichHen))
                return false;

            return phieuKhamDAL.Them(phieu);
        }

        public bool CapNhat(PhieuKhamDTO phieu)
        {
            if (phieu == null || phieu.MaPhieuKham <= 0)
                return false;

            if (!KiemTraThongTin(phieu))
                return false;

            return phieuKhamDAL.CapNhat(phieu);
        }

        public bool Xoa(int maPhieuKham)
        {
            if (maPhieuKham <= 0)
            {
                return false;
            }

            return phieuKhamDAL.Xoa(maPhieuKham);
        }
        public LichHenDTO LayThongTinLichHen(int maLichHen)
        {
            if (maLichHen <= 0)
                return null;

            return lichHenDAL.LayThongTinLichHen(maLichHen);
        }
        public PhieuKhamDTO LayTheoMaLichHen(int maLichHen)
        {
            if (maLichHen <= 0)
                return null;

            return phieuKhamDAL.LayTheoMaLichHen(maLichHen);
        }

        public PhieuKhamDTO LayKetQuaKhamCuaBacSi(
            int maLichHen,
            int maTaiKhoan)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (maLichHen <= 0 || maTaiKhoan <= 0)
            {
                return null;
            }

            // 2. Gọi DAL lấy kết quả khám
            // Chỉ trả về phiếu khám thuộc bác sĩ đăng nhập
            // và có lịch hẹn đã hoàn thành
            return phieuKhamDAL.LayKetQuaKhamCuaBacSi(
                maLichHen,
                maTaiKhoan
            );
        }


        public List<LichHenDTO> LayTrangBuoiKhamChoBacSi(
            int maTaiKhoan, int? maLichXemKetQua, out PhieuKhamDTO ketQua)
        {
            return phieuKhamDAL.LayTrangBuoiKhamChoBacSi(maTaiKhoan, maLichXemKetQua, out ketQua);
        }

        public bool KiemTraPhieuKham(int maLichHen)
        {
            if (maLichHen <= 0)
                return false;

            return phieuKhamDAL.KiemTraPhieuKham(maLichHen);
        }

        public bool HoanThanhBuoiKhamCuaBacSi(
            int maTaiKhoan,
            LichHenDTO lichDaHienThi,
            string trieuChung,
            string chanDoan,
            string ghiChu)
        {
            // 1. Kiểm tra tài khoản và lịch hẹn
            if (maTaiKhoan <= 0 || lichDaHienThi == null || lichDaHienThi.MaLichHen <= 0)
            {
                return false;
            }

            // 2. Triệu chứng không được để trống
            if (string.IsNullOrWhiteSpace(trieuChung))
            {
                return false;
            }

            // 3. Chẩn đoán không được để trống
            if (string.IsNullOrWhiteSpace(chanDoan))
            {
                return false;
            }

            // 4. Chuẩn hóa dữ liệu
            trieuChung = trieuChung.Trim();
            chanDoan = chanDoan.Trim();

            ghiChu = string.IsNullOrWhiteSpace(ghiChu)
                ? null
                : ghiChu.Trim();

            // 5. Giới hạn độ dài dữ liệu đầu vào
            if (trieuChung.Length > 2000 ||
                chanDoan.Length > 2000 ||
                (ghiChu != null && ghiChu.Length > 4000))
            {
                return false;
            }

            // 6. Gọi DAL lưu phiếu khám và hoàn thành lịch hẹn
            return phieuKhamDAL.HoanThanhBuoiKhamCuaBacSi(
                maTaiKhoan,
                lichDaHienThi,
                trieuChung,
                chanDoan,
                ghiChu
            );
        }
        public List<PhieuKhamDTO> LayDanhSachChoAdmin(
    int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                return new List<PhieuKhamDTO>();
            }

            return phieuKhamDAL.LayDanhSachChoAdmin(
                maTaiKhoan
            );
        }
        public PhieuKhamDTO LayChiTietChoAdmin(
    int maPhieuKham,
    int maTaiKhoan)
        {
            // Kiểm tra dữ liệu đầu vào
            if (maPhieuKham <= 0 || maTaiKhoan <= 0)
            {
                return null;
            }

            // Lấy chi tiết phiếu khám
            return phieuKhamDAL.LayChiTietChoAdmin(
                maPhieuKham,
                maTaiKhoan
            );
        }
        public List<PhieuKhamDTO> LayTrangPhieuKhamChoAdmin(int maTaiKhoan,
            int? maPhieuKham, out PhieuKhamDTO chiTiet)
        {
            return phieuKhamDAL.LayTrangPhieuKhamChoAdmin(maTaiKhoan, maPhieuKham, out chiTiet);
        }

        public List<PhieuKhamDTO> LayLichSuKhamBenhNhanChoBacSi(
    int maBenhNhan,
    int maTaiKhoan)
        {
            if (maBenhNhan <= 0 || maTaiKhoan <= 0)
            {
                return new List<PhieuKhamDTO>();
            }

            return phieuKhamDAL.LayLichSuKhamBenhNhanChoBacSi(
                maBenhNhan,
                maTaiKhoan
            );
        }
    }
}
