using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;


namespace QLPhongKham.BLL
{
    public class ThuocBLL
    {
        private ThuocDAL thuocDAL = new ThuocDAL();
        public List<ThuocDTO> LayDanhSach()
        {
            return thuocDAL.LayDanhSach();
        }

        public bool Them(ThuocDTO thuoc)
        {
            if (!KiemTraThongTin(thuoc))
                return false;

            return thuocDAL.Them(thuoc);
        }

        public bool ThemThuocChoAdmin(int maAdmin, ThuocDTO thuoc, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (!KiemTraThongTin(thuoc))
                throw new LoiNghiepVuHoSoAdmin("Thông tin thuốc không hợp lệ.");

            return thuocDAL.ThemThuocChoAdmin(maAdmin, thuoc, out daBatDauCommit);
        }

        public bool CapNhat(ThuocDTO thuoc)
        {
            if (thuoc == null || thuoc.MaThuoc <= 0)
                return false;

            if (!KiemTraThongTin(thuoc, kiemTraTonKho: false))
                return false;

            return thuocDAL.CapNhat(thuoc);
        }

        public bool CapNhatThuocChoAdmin(int maAdmin, ThuocDTO thuoc, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (thuoc == null || thuoc.MaThuoc <= 0)
                throw new LoiNghiepVuHoSoAdmin("Mã thuốc không hợp lệ.");
            if (!KiemTraThongTin(thuoc, kiemTraTonKho: false))
                throw new LoiNghiepVuHoSoAdmin("Thông tin thuốc không hợp lệ.");

            return thuocDAL.CapNhatThuocChoAdmin(maAdmin, thuoc, out daBatDauCommit);
        }

        public bool KiemKeTonKhoChoAdmin(int maAdmin, int maThuoc, int tonGoc, int tonMoi,
            out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (maThuoc <= 0 || tonGoc < 0 || tonMoi < 0)
                throw new LoiNghiepVuHoSoAdmin("Thông tin kiểm kê tồn kho không hợp lệ.");

            return thuocDAL.KiemKeTonKhoChoAdmin(maAdmin, maThuoc, tonGoc, tonMoi,
                out daBatDauCommit);
        }

        public bool Xoa(int maThuoc)
        {
            if (maThuoc <= 0)
                return false;

            return thuocDAL.Xoa(maThuoc);
        }

        public bool XoaThuocChoAdmin(int maAdmin, int maThuoc, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (maThuoc <= 0)
                throw new LoiNghiepVuHoSoAdmin("Mã thuốc không hợp lệ.");

            return thuocDAL.XoaThuocChoAdmin(maAdmin, maThuoc, out daBatDauCommit);
        }

        public List<ThuocDTO> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return thuocDAL.LayDanhSach();

            return thuocDAL.TimKiem(tuKhoa.Trim());
        }

        private bool KiemTraThongTin(ThuocDTO thuoc, bool kiemTraTonKho = true)
        {
            if (thuoc == null)
                return false;

            if (string.IsNullOrWhiteSpace(thuoc.TenThuoc))
                return false;

            if (thuoc.TenThuoc.Trim().Length > 200)
                return false;

            if (string.IsNullOrWhiteSpace(thuoc.DonViTinh))
                return false;

            if (thuoc.DonViTinh.Trim().Length > 50)
                return false;

            if (thuoc.Gia <= 0)
                return false;

            if (kiemTraTonKho && thuoc.SoLuongTon < 0)
                return false;

            if (thuoc.MoTa != null && thuoc.MoTa.Length > 500)
                return false;

            thuoc.TenThuoc = thuoc.TenThuoc.Trim();
            thuoc.DonViTinh = thuoc.DonViTinh.Trim();
            thuoc.MoTa = string.IsNullOrWhiteSpace(thuoc.MoTa)
                ? null : thuoc.MoTa.Trim();

            return true;
        }

    }
}
