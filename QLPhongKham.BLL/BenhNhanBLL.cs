using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class BenhNhanBLL
    {
        private BenhNhanDAL dal = new BenhNhanDAL();
        public List<BenhNhanDTO> LayDanhSach()
        {
            return dal.LayDanhSach();
        }

        public bool Them(BenhNhanDTO bn)
        {
            return Them(bn, null);
        }

        public bool ThemBenhNhanChoAdmin(int maAdmin, BenhNhanDTO bn)
        {
            return Them(bn, maAdmin);
        }

        private bool Them(BenhNhanDTO bn, int? maAdmin)
        {
            if (!ChuanHoaHoSo(bn))
            {
                return false;
            }

            return maAdmin.HasValue ? dal.ThemBenhNhanChoAdmin(maAdmin.Value, bn) : dal.Them(bn);
        }

        public bool CapNhat(BenhNhanDTO bn)
        {
            return CapNhat(bn, null);
        }

        public bool CapNhatBenhNhanChoAdmin(int maAdmin, BenhNhanDTO bn)
        {
            return CapNhat(bn, maAdmin);
        }

        private bool CapNhat(BenhNhanDTO bn, int? maAdmin)
        {
            if (bn == null ||
                bn.MaBenhNhan <= 0 ||
                !ChuanHoaHoSo(bn))
            {
                return false;
            }

            return maAdmin.HasValue ? dal.CapNhatBenhNhanChoAdmin(maAdmin.Value, bn) : dal.CapNhat(bn);
        }

        public bool Xoa(int maBenhNhan)
        {
            if (maBenhNhan <= 0)
            {
                return false;
            }

            return dal.Xoa(maBenhNhan);
        }

        public bool XoaBenhNhanChoAdmin(int maAdmin, int maBenhNhan)
        {
            return maBenhNhan > 0 && dal.XoaBenhNhanChoAdmin(maAdmin, maBenhNhan);
        }
        public BenhNhanDTO LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
            {
                return null;
            }

            return dal.LayTheoMaTaiKhoan(maTaiKhoan);
        }

        public BenhNhanDTO TraCuuHoSoBaoMat(int maTaiKhoan, out bool trungLienKet)
        {
            trungLienKet = false;
            return maTaiKhoan <= 0 ? null : dal.TraCuuHoSoBaoMat(maTaiKhoan, out trungLienKet);
        }

        public bool CapNhatHoSoCaNhan(int maTaiKhoan, BenhNhanDTO bn)
        {
            return CapNhatHoSoCaNhan(maTaiKhoan, null, bn);
        }

        public bool CapNhatHoSoCaNhan(int maTaiKhoan, int? maBenhNhanDaXacMinh, BenhNhanDTO bn)
        {
            return maTaiKhoan > 0 && ChuanHoaHoSo(bn) &&
                dal.CapNhatHoSoCaNhan(maTaiKhoan, maBenhNhanDaXacMinh, bn);
        }

        internal static bool ChuanHoaHoSo(BenhNhanDTO bn)
        {
            // 2. Kiểm tra họ tên
            if (bn == null || string.IsNullOrWhiteSpace(bn.HoTen))
            {
                return false;
            }

            bn.HoTen = bn.HoTen.Trim();

            if (bn.HoTen.Length > 100)
            {
                return false;
            }

            // 3. Kiểm tra ngày sinh
            if (bn.NgaySinh.HasValue &&
                bn.NgaySinh.Value.Date > DateTime.Today)
            {
                return false;
            }

            // 4. Kiểm tra giới tính
            if (!string.IsNullOrWhiteSpace(bn.GioiTinh))
            {
                bn.GioiTinh = bn.GioiTinh.Trim();

                if (bn.GioiTinh != "Nam" &&
                    bn.GioiTinh != "Nữ" &&
                    bn.GioiTinh != "Khác")
                {
                    return false;
                }
            }

            // 5. Kiểm tra số điện thoại
            if (!string.IsNullOrWhiteSpace(bn.SoDienThoai))
            {
                bn.SoDienThoai = bn.SoDienThoai.Trim();

                if (bn.SoDienThoai.Length > 15)
                {
                    return false;
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(
                    bn.SoDienThoai, @"^\+?[0-9]{9,15}$"))
                {
                    return false;
                }
            }

            // 6. Kiểm tra email
            if (!string.IsNullOrWhiteSpace(bn.Email))
            {
                bn.Email = bn.Email.Trim();

                if (bn.Email.Length > 100)
                {
                    return false;
                }

                try
                {
                    var email = new System.Net.Mail.MailAddress(bn.Email);

                    if (!string.Equals(
                        email.Address,
                        bn.Email,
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

            // 7. Kiểm tra địa chỉ
            if (!string.IsNullOrWhiteSpace(bn.DiaChi))
            {
                bn.DiaChi = bn.DiaChi.Trim();

                if (bn.DiaChi.Length > 200)
                {
                    return false;
                }
            }

            return true;
        }
        public int DemSoLuong()
        {
            BenhNhanDAL dal = new BenhNhanDAL();
            return dal.DemSoLuong();
        }
        public List<BenhNhanBacSiDTO> LayDanhSachChoBacSi(
    int maTaiKhoan)
        {
            // Kiểm tra mã tài khoản hợp lệ
            if (maTaiKhoan <= 0)
            {
                return new List<BenhNhanBacSiDTO>();
            }

            // Gọi DAL để lấy danh sách bệnh nhân
            return dal.LayDanhSachChoBacSi(maTaiKhoan);
        }

        public List<BenhNhanBacSiDTO> LayTrangQuanLyChoBacSi(int maTaiKhoan,
            int? maBenhNhan, string tab, out BenhNhanBacSiDTO hoSo,
            out List<PhieuKhamDTO> lichSu, out List<DonThuocDTO> donThuoc,
            out Dictionary<int, List<ChiTietDonThuocHienThiDTO>> chiTietTheoDon)
        {
            if (maTaiKhoan <= 0)
                throw new UnauthorizedAccessException();
            if (maBenhNhan.HasValue &&
                (maBenhNhan.Value <= 0 || (tab != "info" && tab != "history" && tab != "rx")))
                throw new ArgumentException("Yêu cầu không hợp lệ.");

            return dal.LayTrangQuanLyChoBacSi(maTaiKhoan, maBenhNhan, tab,
                out hoSo, out lichSu, out donThuoc, out chiTietTheoDon);
        }

        public bool DoiEmailCaNhan(
            int maTaiKhoan,
            int maBenhNhan,
            string emailCu,
            string emailMoi,
            string matKhauHienTai,
            long phienBanPhienPhien,
            out string thongBao)
        {
            thongBao = "";

            emailCu = (emailCu ?? "").Trim();
            emailMoi = (emailMoi ?? "").Trim();

            if (maTaiKhoan <= 0 || maBenhNhan <= 0)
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

            bool ketQua = dal.DoiEmailCaNhan(
                maTaiKhoan,
                maBenhNhan,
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
    }
}
