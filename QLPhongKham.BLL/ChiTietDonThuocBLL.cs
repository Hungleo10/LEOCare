using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class ChiTietDonThuocBLL
    {
        private ChiTietDonThuocDAL chiTietDAL =
            new ChiTietDonThuocDAL();

        // Lấy danh sách chi tiết theo mã đơn thuốc
        public List<ChiTietDonThuocDTO> LayDanhSach(int maDonThuoc)
        {
            if (maDonThuoc <= 0)
                throw new Exception("Mã đơn thuốc không hợp lệ.");

            return chiTietDAL.LayDanhSach(maDonThuoc);
        }

        // Thêm thuốc vào đơn
        public bool Them(ChiTietDonThuocDTO chiTiet)
        {
            KiemTraThongTin(chiTiet);
            return chiTietDAL.Them(chiTiet);
        }

        public bool ThemThuocChoBacSi(
            ChiTietDonThuocDTO chiTiet,
            int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                throw new UnauthorizedAccessException(
                    "Tài khoản bác sĩ không hợp lệ.");
            }

            if (chiTiet == null)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Thông tin thuốc không được để trống.");
            }

            if (chiTiet.MaDonThuoc <= 0)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Mã đơn thuốc không hợp lệ.");
            }

            if (chiTiet.MaThuoc <= 0)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Vui lòng chọn thuốc hợp lệ.");
            }

            if (chiTiet.SoLuong <= 0)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Số lượng thuốc phải lớn hơn 0.");
            }

            if (!string.IsNullOrWhiteSpace(chiTiet.CachDung) &&
                chiTiet.CachDung.Trim().Length > 1000)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Cách dùng không được vượt quá 1000 ký tự.");
            }

            chiTiet.CachDung = chiTiet.CachDung?.Trim();

            ChiTietDonThuocDAL dal = new ChiTietDonThuocDAL();

            return dal.ThemThuocChoBacSi(
                chiTiet,
                maTaiKhoan
            );
        }


        // Cập nhật chi tiết đơn thuốc
        public bool CapNhat(ChiTietDonThuocDTO chiTiet)
        {
            KiemTraThongTin(chiTiet);

            if (chiTiet.MaChiTiet <= 0)
                throw new Exception("Mã chi tiết không hợp lệ.");

            return chiTietDAL.CapNhat(chiTiet);
        }

        public bool CapNhatThuocChoBacSi(
            ChiTietDonThuocDTO chiTiet,
            int maTaiKhoan, int? maThuocLucMoForm = null)
        {
            // Bước 1: Kiểm tra tài khoản
            if (maTaiKhoan <= 0)
            {
                throw new UnauthorizedAccessException(
                    "Tài khoản bác sĩ không hợp lệ.");
            }

            // Bước 2: Kiểm tra dữ liệu
            if (chiTiet == null)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Thông tin chi tiết đơn thuốc không hợp lệ.");
            }

            if (chiTiet.MaChiTiet <= 0 || chiTiet.MaDonThuoc <= 0)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Mã đơn hoặc mã chi tiết đơn thuốc không hợp lệ.");
            }

            if (chiTiet.SoLuong <= 0)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Số lượng thuốc phải lớn hơn 0.");
            }

            if (!string.IsNullOrWhiteSpace(chiTiet.CachDung) &&
                chiTiet.CachDung.Trim().Length > 1000)
            {
                throw new LoiNghiepVuDonThuoc(
                    "Cách dùng không được vượt quá 1000 ký tự.");
            }

            // Bước 3: Chuẩn hóa dữ liệu
            chiTiet.CachDung = chiTiet.CachDung?.Trim();

            // Bước 4: Gọi DAL có kiểm tra quyền bác sĩ
            ChiTietDonThuocDAL dal = new ChiTietDonThuocDAL();

            return dal.CapNhatThuocChoBacSi(
                chiTiet,
                maTaiKhoan,
                maThuocLucMoForm
            );
        }


        // Xóa chi tiết đơn thuốc
        public bool Xoa(int maChiTiet)
        {
            if (maChiTiet <= 0)
                throw new Exception("Mã chi tiết không hợp lệ.");

            return chiTietDAL.Xoa(maChiTiet);
        }


        public bool XoaThuocChoBacSi(
            int maChiTiet,
            int maTaiKhoan)
        {
            // Bước 1: Kiểm tra tài khoản bác sĩ
            if (maTaiKhoan <= 0)
            {
                throw new UnauthorizedAccessException(
                    "Tài khoản bác sĩ không hợp lệ.");
            }

            // Bước 2: Kiểm tra mã chi tiết đơn thuốc
            if (maChiTiet <= 0)
            {
                throw new ArgumentException(
                    "Mã chi tiết đơn thuốc không hợp lệ.");
            }

            // Bước 3: Gọi DAL có kiểm tra quyền bác sĩ
            ChiTietDonThuocDAL dal = new ChiTietDonThuocDAL();

            return dal.XoaThuocChoBacSi(
                maChiTiet,
                maTaiKhoan
            );
        }

        public bool XoaThuocChoBacSi(int maDonThuoc, int maChiTiet, int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                throw new UnauthorizedAccessException();
            if (maDonThuoc <= 0 || maChiTiet <= 0)
                throw new LoiNghiepVuDonThuoc("Mã đơn hoặc mã chi tiết đơn thuốc không hợp lệ.");

            return chiTietDAL.XoaThuocChoBacSi(maDonThuoc, maChiTiet, maTaiKhoan);
        }

        // Kiểm tra thông tin chi tiết
        private void KiemTraThongTin(ChiTietDonThuocDTO chiTiet)
        {
            if (chiTiet == null)
                throw new Exception("Thông tin chi tiết không được để trống.");

            if (chiTiet.MaDonThuoc <= 0)
                throw new Exception("Mã đơn thuốc không hợp lệ.");

            if (chiTiet.MaThuoc <= 0)
                throw new Exception("Vui lòng chọn thuốc hợp lệ.");

            if (chiTiet.SoLuong <= 0)
                throw new Exception("Số lượng thuốc phải lớn hơn 0.");

            if (!string.IsNullOrWhiteSpace(chiTiet.CachDung)
                && chiTiet.CachDung.Length > 1000)
                throw new Exception("Cách dùng không được vượt quá 1000 ký tự.");

            if (chiTiet.CachDung != null)
                chiTiet.CachDung = chiTiet.CachDung.Trim();
        }


        public List<ChiTietDonThuocHienThiDTO> LayDanhSachHienThi(int maDonThuoc)
        {
            if (maDonThuoc <= 0)
            {
                throw new Exception("Mã đơn thuốc không hợp lệ!");
            }

            return chiTietDAL.LayDanhSachHienThi(maDonThuoc);
        }


        // Lấy danh sách thuốc trong đơn của bệnh nhân
        public List<ChiTietDonThuocHienThiDTO> LayDanhSachChoBenhNhan(
            int maDonThuoc, int maTaiKhoan)
        {
            // Kiểm tra tham số hợp lệ
            if (maDonThuoc <= 0 || maTaiKhoan <= 0)
            {
                return new List<ChiTietDonThuocHienThiDTO>();
            }

            // Gọi DAL để lấy dữ liệu có kiểm tra quyền sở hữu
            return new ChiTietDonThuocDAL().LayDanhSachChoBenhNhan(
                maDonThuoc, maTaiKhoan);
        }


        public List<ChiTietDonThuocHienThiDTO> LayChiTietChoBacSi(
            int maDonThuoc,
            int maTaiKhoan)
        {
            if (maDonThuoc <= 0 || maTaiKhoan <= 0)
            {
                return new List<ChiTietDonThuocHienThiDTO>();
            }

            ChiTietDonThuocDAL dal = new ChiTietDonThuocDAL();

            return dal.LayChiTietChoBacSi(
                maDonThuoc,
                maTaiKhoan
            );
        }
        public List<ChiTietDonThuocHienThiDTO> LayChiTietChoAdmin(
    int maDonThuoc,
    int maTaiKhoan)
        {
            if (maDonThuoc <= 0 || maTaiKhoan <= 0)
            {
                return new List<ChiTietDonThuocHienThiDTO>();
            }

            return chiTietDAL.LayChiTietChoAdmin(
                maDonThuoc,
                maTaiKhoan
            );
        }


    }
}
