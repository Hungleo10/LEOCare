using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;
using System.Text.RegularExpressions;
using System.Net.Mail;

namespace QLPhongKham.BLL
{
    public class BacSiBLL
    {
        private ChuyenKhoaDAL chuyenKhoaDAL = new ChuyenKhoaDAL();

        public List<ChuyenKhoaDTO> LayDanhSachChuyenKhoa()
        {
            return chuyenKhoaDAL.LayDanhSach();
        }

        private BacSiDAL bacSiDAL = new BacSiDAL();

        public List<BacSiDTO> LayDanhSach()
        {
            return bacSiDAL.LayDanhSach();
        }

        public List<BacSiDTO> LayTheoChuyenKhoa(int maChuyenKhoa, bool chiNhanLich = false)
        {
            // Kiểm tra mã chuyên khoa hợp lệ
            if (maChuyenKhoa <= 0)
            {
                return new List<BacSiDTO>();
            }

            // Gọi DAL để lấy bác sĩ theo chuyên khoa
            return bacSiDAL.LayTheoChuyenKhoa(maChuyenKhoa, chiNhanLich);
        }

        public List<BacSiDTO> LayDanhSachNhanLich()
        {
            return bacSiDAL.LayTheoChuyenKhoa(0, chiNhanLich: true);
        }

        public Task<Tuple<List<ChuyenKhoaDTO>, List<BacSiDTO>>> DocDanhBaCongKhaiAsync(CancellationToken token)
        {
            return bacSiDAL.DocDanhBaCongKhaiAsync(token);
        }
        // Lấy thông tin chi tiết của một bác sĩ theo mã
        public BacSiDTO LayTheoMa(int maBacSi)
        {
            // Kiểm tra mã bác sĩ hợp lệ
            if (maBacSi <= 0)
            {
                return null;
            }

            // Gọi tầng DAL để lấy thông tin bác sĩ
            return bacSiDAL.LayTheoMa(maBacSi);
        }

        public BacSiDTO LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                return null;

            return bacSiDAL.LayTheoMaTaiKhoan(maTaiKhoan);
        }

        public BacSiDTO TraCuuHoSoBaoMat(int maTaiKhoan, out bool trungLienKet)
        {
            return bacSiDAL.TraCuuHoSoBaoMat(maTaiKhoan, out trungLienKet);
        }

        public bool Them(BacSiDTO bs)
        {
            return Them(bs, null, out _);
        }

        public bool ThemBacSiChoAdmin(int maAdmin, BacSiDTO bs, out bool daBatDauCommit)
        {
            return Them(bs, maAdmin, out daBatDauCommit);
        }

        private bool Them(BacSiDTO bs, int? maAdmin, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (bs == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(bs.HoTen))
            {
                return false;
            }

            if (!KiemTraHoSoQuanLy(bs))
            {
                return false;
            }

            bs.HoTen = bs.HoTen.Trim();

            if (!string.IsNullOrWhiteSpace(bs.GioiTinh))
            {
                bs.GioiTinh = bs.GioiTinh.Trim();
            }

            if (!string.IsNullOrWhiteSpace(bs.SoDienThoai))
            {
                bs.SoDienThoai = bs.SoDienThoai.Trim();
            }


            if (!string.IsNullOrWhiteSpace(bs.Email))
            {
                bs.Email = bs.Email.Trim();
            }

            if (!string.IsNullOrWhiteSpace(bs.AnhDaiDien))
            {
                bs.AnhDaiDien = bs.AnhDaiDien.Trim();
            }

            // Kiểm tra thông tin hồ sơ chuyên môn
            if (bs.SoNamKinhNghiem.HasValue &&
                bs.SoNamKinhNghiem.Value < 0)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(bs.HocVi))
            {
                bs.HocVi = bs.HocVi.Trim();

                if (bs.HocVi.Length > 100)
                {
                    return false;
                }
            }
            return maAdmin.HasValue
                ? bacSiDAL.ThemBacSiChoAdmin(maAdmin.Value, bs, out daBatDauCommit)
                : bacSiDAL.Them(bs);
        }

        public bool CapNhat(BacSiDTO bs)
        {
            return CapNhat(bs, null, null, out _);
        }

        public bool CapNhatBacSiChoAdmin(int maAdmin, BacSiDTO bs, int? maTaiKhoanLucChon,
            out bool daBatDauCommit)
        {
            return CapNhat(bs, maAdmin, maTaiKhoanLucChon, out daBatDauCommit);
        }

        private bool CapNhat(BacSiDTO bs, int? maAdmin, int? maTaiKhoanLucChon, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (bs == null ||
                bs.MaBacSi <= 0)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(bs.HoTen))
            {
                return false;
            }

            if (!KiemTraHoSoQuanLy(bs))
            {
                return false;
            }

            bs.HoTen = bs.HoTen.Trim();

            if (!string.IsNullOrWhiteSpace(bs.GioiTinh))
            {
                bs.GioiTinh = bs.GioiTinh.Trim();
            }

            if (!string.IsNullOrWhiteSpace(bs.SoDienThoai))
            {
                bs.SoDienThoai = bs.SoDienThoai.Trim();
            }

            if (!string.IsNullOrWhiteSpace(bs.Email))
            {
                bs.Email = bs.Email.Trim();
            }

            if (!string.IsNullOrWhiteSpace(bs.AnhDaiDien))
            {
                bs.AnhDaiDien = bs.AnhDaiDien.Trim();
            }

            // Kiểm tra thông tin hồ sơ chuyên môn
            if (bs.SoNamKinhNghiem.HasValue &&
                bs.SoNamKinhNghiem.Value < 0)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(bs.HocVi))
            {
                bs.HocVi = bs.HocVi.Trim();

                if (bs.HocVi.Length > 100)
                {
                    return false;
                }
            }
            return maAdmin.HasValue
                ? bacSiDAL.CapNhatBacSiChoAdmin(maAdmin.Value, bs, maTaiKhoanLucChon, out daBatDauCommit)
                : bacSiDAL.CapNhat(bs);
        }

        public bool Xoa(int maBacSi)
        {
            if (maBacSi <= 0)
            {
                return false;
            }

            return bacSiDAL.Xoa(maBacSi);
        }

        public bool XoaBacSiChoAdmin(int maAdmin, int maBacSi)
        {
            return maBacSi > 0 && bacSiDAL.XoaBacSiChoAdmin(maAdmin, maBacSi);
        }
        public int DemSoLuong()
        {
            BacSiDAL dal = new BacSiDAL();
            return dal.DemSoLuong();
        }

        private static bool KiemTraHoSoQuanLy(BacSiDTO bs)
        {
            return bs.MaChuyenKhoa > 0 &&
                (!bs.NgaySinh.HasValue || bs.NgaySinh.Value.Date <= DateTime.Today) &&
                KiemTraThongTinLienHe(bs);
        }
        public bool CapNhatHoSoCaNhan(
            int maTaiKhoan, BacSiDTO bs)
        {
            return CapNhatHoSoCaNhan(maTaiKhoan, null, bs);
        }

        public bool CapNhatHoSoCaNhan(int maTaiKhoan, int? maBacSiDaXacMinh, BacSiDTO bs)
        {
            // Kiểm tra dữ liệu đầu vào
            if (maTaiKhoan <= 0 || bs == null)
            {
                return false;
            }

            return KiemTraThongTinLienHe(bs) &&
                bacSiDAL.CapNhatHoSoCaNhan(maTaiKhoan, maBacSiDaXacMinh, bs);
        }

        private static bool KiemTraThongTinLienHe(BacSiDTO bs)
        {
            // Chuẩn hóa dữ liệu
            bs.SoDienThoai = (bs.SoDienThoai ?? "").Trim();

            bs.Email = (bs.Email ?? "").Trim();

            bs.GioiThieu = (bs.GioiThieu ?? "").Trim();

            // Kiểm tra số điện thoại
            if (!string.IsNullOrWhiteSpace(bs.SoDienThoai))
            {
                if (!Regex.IsMatch(
                    bs.SoDienThoai, @"\A0[0-9]{9}\z"))
                {
                    return false;
                }
            }

            // Kiểm tra email
            if (!string.IsNullOrWhiteSpace(bs.Email))
            {
                if (bs.Email.Length > 100)
                {
                    return false;
                }

                try
                {
                    MailAddress email = new MailAddress(bs.Email);

                    if (!string.Equals(
                        email.Address,
                        bs.Email,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return false;
                    }
                }
                catch (FormatException)
                {
                    return false;
                }
            }

            // Kiểm tra độ dài giới thiệu
            if (bs.GioiThieu.Length > 2000)
            {
                return false;
            }

            return true;
        }

        public bool DoiEmailCaNhan(
            int maTaiKhoan,
            int maBacSi,
            string emailCu,
            string emailMoi,
            string matKhauHienTai,
            long phienBanPhienPhien,
            out string thongBao)
        {
            thongBao = "";

            emailCu = (emailCu ?? "").Trim();
            emailMoi = (emailMoi ?? "").Trim();

            if (maTaiKhoan <= 0 || maBacSi <= 0)
            {
                thongBao = "Phiên đăng nhập không hợp lệ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(emailMoi) || emailMoi.Length > 100)
            {
                thongBao = "Email mới không hợp lệ.";
                return false;
            }

            try
            {
                System.Net.Mail.MailAddress diaChi =
                    new System.Net.Mail.MailAddress(emailMoi);

                if (!string.Equals(
                    diaChi.Address,
                    emailMoi,
                    StringComparison.OrdinalIgnoreCase))
                {
                    thongBao = "Email mới không hợp lệ.";
                    return false;
                }
            }
            catch (FormatException)
            {
                thongBao = "Email mới không hợp lệ.";
                return false;
            }
            catch (ArgumentException)
            {
                thongBao = "Email mới không hợp lệ.";
                return false;
            }

            if (string.Equals(emailCu, emailMoi, StringComparison.OrdinalIgnoreCase))
            {
                thongBao = "Email mới phải khác email hiện tại.";
                return false;
            }

            TaiKhoanDTO snapshot;

            if (!new TaiKhoanBLL().KiemTraMatKhauVaTraSnapshot(
                maTaiKhoan,
                "BacSi",
                matKhauHienTai,
                phienBanPhienPhien,
                out snapshot,
                out thongBao))
            {
                return false;
            }

            if (new TaiKhoanDAL()
                .EmailDaDuocXacMinhBoiTaiKhoanKhac(emailMoi, maTaiKhoan))
            {
                thongBao = "Email này không khả dụng. Vui lòng chọn email khác hoặc liên hệ hỗ trợ.";
                return false;
            }

            bool ketQua = bacSiDAL.DoiEmailCaNhan(
                maTaiKhoan,
                maBacSi,
                emailCu,
                emailMoi,
                snapshot.PhienBanPhien,
                snapshot.MatKhauHash,
                snapshot.Salt);

            if (!ketQua)
            {
                thongBao = "Không thể đổi email do dữ liệu đã thay đổi. " +
                    "Vui lòng tải lại trang và thử lại hoặc liên hệ hỗ trợ.";
                return false;
            }

            thongBao = "Đổi email thành công. Vui lòng xác minh email mới.";
            return true;
        }

        public bool CapNhatAnhDaiDien(
            int maTaiKhoan, string anhDaiDien)
        {
            return CapNhatAnhDaiDien(maTaiKhoan, null, anhDaiDien, out _);
        }

        public bool CapNhatAnhDaiDien(
            int maTaiKhoan, int? maBacSiDaXacMinh, string anhDaiDien, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            // Kiểm tra dữ liệu đầu vào
            if (maTaiKhoan <= 0 ||
                string.IsNullOrWhiteSpace(anhDaiDien))
            {
                return false;
            }

            // Chuẩn hóa đường dẫn
            anhDaiDien = anhDaiDien.Trim();

            // Upload từ trang cá nhân chỉ được lưu tên server sinh cho đúng hồ sơ.
            string mauAnh = maBacSiDaXacMinh.HasValue
                ? @"\A~/img/Doctor_Pic/doctor_" +
                    maBacSiDaXacMinh.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                    @"_[a-f0-9]{32}\.jpg\z"
                : @"\A~/img/Doctor_Pic/[a-zA-Z0-9_-]+\.(jpg|jpeg|png)\z";
            if (!Regex.IsMatch(anhDaiDien, mauAnh, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            {
                return false;
            }

            // Gọi DAL cập nhật ảnh đại diện
            return bacSiDAL.CapNhatAnhDaiDien(
                maTaiKhoan, maBacSiDaXacMinh, anhDaiDien, out daBatDauCommit);
        }
    }
}
