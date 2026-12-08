using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class DonThuocBLL
    {
        private DonThuocDAL donThuocDAL = new DonThuocDAL();

        // Lấy danh sách đơn thuốc
        public List<DonThuocDTO> LayDanhSach()
        {
            return donThuocDAL.LayDanhSach();
        }


        public DonThuocDTO LayTheoMaPhieuKham(
            int maPhieuKham, int maTaiKhoan)
        {
            // Kiểm tra tham số hợp lệ
            if (maPhieuKham <= 0 || maTaiKhoan <= 0)
            {
                return null;
            }

            // Gọi DAL lấy đơn thuốc thuộc bệnh nhân
            return new DonThuocDAL().LayTheoMaPhieuKham(
                maPhieuKham, maTaiKhoan);
        }

        public DonThuocDTO LayDonThuocVaChiTietChoBenhNhan(
            int maPhieuKham, int maTaiKhoan, out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            if (maTaiKhoan <= 0 || maPhieuKham <= 0)
                throw new UnauthorizedAccessException();

            return donThuocDAL.LayDonThuocVaChiTietChoBenhNhan(maPhieuKham, maTaiKhoan, out chiTiet);
        }

        // Thêm đơn thuốc
        public bool Them(DonThuocDTO donThuoc)
        {
            KiemTraThongTin(donThuoc);
            return donThuocDAL.Them(donThuoc);
        }

        // Cập nhật đơn thuốc
        public bool CapNhat(DonThuocDTO donThuoc)
        {
            KiemTraThongTin(donThuoc);

            if (donThuoc.MaDonThuoc <= 0)
                throw new Exception("Mã đơn thuốc không hợp lệ.");

            return donThuocDAL.CapNhat(donThuoc);
        }

        // Xóa đơn thuốc
        public bool Xoa(int maDonThuoc)
        {
            if (maDonThuoc <= 0)
                throw new Exception("Mã đơn thuốc không hợp lệ.");

            return donThuocDAL.Xoa(maDonThuoc);
        }

        // Kiểm tra thông tin
        private void KiemTraThongTin(DonThuocDTO donThuoc, bool choBacSi = false)
        {
            string loi = null;
            if (donThuoc == null)
                loi = "Thông tin đơn thuốc không được để trống.";
            else if (donThuoc.MaPhieuKham <= 0)
                loi = "Vui lòng chọn phiếu khám hợp lệ.";
            else if (donThuoc.NgayKeDon == DateTime.MinValue)
                loi = "Ngày kê đơn không hợp lệ.";
            else if (!string.IsNullOrWhiteSpace(donThuoc.GhiChu)
                    && donThuoc.GhiChu.Trim().Length > 500)
                loi = "Ghi chú không được vượt quá 500 ký tự.";

            if (loi != null)
            {
                if (choBacSi)
                    throw new LoiNghiepVuDonThuoc(loi);
                throw new Exception(loi);
            }

            if (donThuoc.GhiChu != null)
                donThuoc.GhiChu = donThuoc.GhiChu.Trim();
        }
        public List<PhieuKhamDonThuocDTO> LayDanhSachPhieuKhamChuaKeDon()
        {
            return donThuocDAL.LayDanhSachPhieuKhamChuaKeDon();
        }

        public bool TaoDonThuocChoBacSi(
            DonThuocDTO donThuoc,
            int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                return false;
            }

            // Tái sử dụng kiểm tra dữ liệu hiện có
            KiemTraThongTin(donThuoc, choBacSi: true);

            // Tạo đơn thuốc với kiểm tra quyền tại DAL
            return donThuocDAL.TaoDonThuocChoBacSi(
                donThuoc,
                maTaiKhoan
            );
        }

        public List<PhieuKhamDonThuocDTO> LayPhieuKhamChuaKeDonCuaBacSi(
            int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                return new List<PhieuKhamDonThuocDTO>();
            }

            return donThuocDAL.LayPhieuKhamChuaKeDonCuaBacSi(
                maTaiKhoan
            );
        }

        public List<DonThuocDTO> LayDanhSachDonThuocCuaBacSi(
            int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                return new List<DonThuocDTO>();
            }

            return donThuocDAL.LayDanhSachDonThuocCuaBacSi(
                maTaiKhoan
            );
        }

        public List<DonThuocDTO> LayTrangKeDonChoBacSi(int maTaiKhoan, int? maDonThuoc,
            out List<PhieuKhamDonThuocDTO> phieuKham, out DonThuocDTO donDangChon,
            out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            return donThuocDAL.LayTrangKeDonChoBacSi(maTaiKhoan, maDonThuoc,
                out phieuKham, out donDangChon, out chiTiet);
        }

        public DonThuocDTO LayDonVaChiTietChoBacSi(int maTaiKhoan, int maDonThuoc,
            out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            if (maDonThuoc <= 0)
                throw new LoiNghiepVuDonThuoc("Mã đơn thuốc không hợp lệ.");

            return donThuocDAL.LayDonVaChiTietChoBacSi(maTaiKhoan, maDonThuoc, out chiTiet);
        }

        public bool XacNhanDonThuocChoBacSi(
            int maDonThuoc,
            int maTaiKhoan)
        {
            if (maDonThuoc <= 0)
            {
                throw new ArgumentException(
                    "Mã đơn thuốc không hợp lệ.");
            }

            if (maTaiKhoan <= 0)
            {
                throw new ArgumentException(
                    "Tài khoản bác sĩ không hợp lệ.");
            }

            DonThuocDAL dal = new DonThuocDAL();

            return dal.XacNhanDonThuocChoBacSi(
                maDonThuoc,
                maTaiKhoan);
        }
        public bool MoLaiDonThuocChoBacSi(
    int maDonThuoc,
    int maTaiKhoan)
        {
            if (maDonThuoc <= 0)
            {
                throw new ArgumentException(
                    "Mã đơn thuốc không hợp lệ.");
            }

            if (maTaiKhoan <= 0)
            {
                throw new UnauthorizedAccessException(
                    "Tài khoản bác sĩ không hợp lệ.");
            }

            return donThuocDAL.MoLaiDonThuocChoBacSi(
                maDonThuoc,
                maTaiKhoan
            );
        }
        public List<DonThuocDTO> LayDanhSachChoAdmin(
            int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                return new List<DonThuocDTO>();
            }

            return donThuocDAL.LayDanhSachChoAdmin(
                maTaiKhoan
            );
        }
        public List<DonThuocDTO> LayDanhSachDonThuocBenhNhanChoBacSi(
    int maBenhNhan,
    int maTaiKhoan)
        {
            if (maBenhNhan <= 0 || maTaiKhoan <= 0)
            {
                return new List<DonThuocDTO>();
            }

            return donThuocDAL.LayDanhSachDonThuocBenhNhanChoBacSi(
                maBenhNhan,
                maTaiKhoan
            );
        }
    }
}
