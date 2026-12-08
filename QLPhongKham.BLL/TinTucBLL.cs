using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class TinTucBLL
    {
        private readonly TinTucDAL tinTucDAL = new TinTucDAL();

        // Lấy tất cả tin tức cho Admin
        public List<TinTucDTO> LayDanhSach()
        {
            return tinTucDAL.LayDanhSach();
        }

        // Lấy tin tức đã xuất bản cho Client
        public List<TinTucDTO> LayDanhSachDaXuatBan(int soLuong = 0)
        {
            return tinTucDAL.LayDanhSachDaXuatBan(soLuong);
        }

        // Lấy chi tiết tin tức cho Admin
        public TinTucDTO LayTheoMa(int maTinTuc)
        {
            if (maTinTuc <= 0)
            {
                return null;
            }

            return tinTucDAL.LayTheoMa(maTinTuc);
        }

        // Lấy chi tiết tin tức cho Client
        public TinTucDTO LayTinDaXuatBanTheoMa(int maTinTuc)
        {
            if (maTinTuc <= 0)
            {
                return null;
            }

            TinTucDTO tin = tinTucDAL.LayTheoMa(maTinTuc);

            if (tin == null || !tin.TrangThai)
            {
                return null;
            }

            return tin;
        }

        public bool ThemTinTuc(TinTucDTO tin)
        {
            if (tin == null)
            {
                throw new ArgumentException(
                    "Thông tin bài viết không hợp lệ.");
            }

            // Kiểm tra tiêu đề
            if (string.IsNullOrWhiteSpace(tin.TieuDe))
            {
                throw new ArgumentException(
                    "Vui lòng nhập tiêu đề bài viết.");
            }

            tin.TieuDe = tin.TieuDe.Trim();

            if (tin.TieuDe.Length > 250)
            {
                throw new ArgumentException(
                    "Tiêu đề không được vượt quá 250 ký tự.");
            }

            // Kiểm tra tóm tắt
            if (string.IsNullOrWhiteSpace(tin.TomTat))
            {
                throw new ArgumentException(
                    "Vui lòng nhập tóm tắt bài viết.");
            }

            tin.TomTat = tin.TomTat.Trim();

            if (tin.TomTat.Length > 500)
            {
                throw new ArgumentException(
                    "Tóm tắt không được vượt quá 500 ký tự.");
            }

            // Kiểm tra nội dung
            if (string.IsNullOrWhiteSpace(tin.NoiDung))
            {
                throw new ArgumentException(
                    "Vui lòng nhập nội dung bài viết.");
            }

            tin.NoiDung = tin.NoiDung.Trim();

            // Kiểm tra danh mục
            if (string.IsNullOrWhiteSpace(tin.DanhMuc))
            {
                throw new ArgumentException(
                    "Vui lòng chọn danh mục tin tức.");
            }

            tin.DanhMuc = tin.DanhMuc.Trim();

            if (tin.DanhMuc.Length > 100)
            {
                throw new ArgumentException(
                    "Danh mục không được vượt quá 100 ký tự.");
            }

            // Kiểm tra đường dẫn ảnh
            if (!string.IsNullOrWhiteSpace(tin.AnhDaiDien))
            {
                tin.AnhDaiDien = tin.AnhDaiDien.Trim();

                if (tin.AnhDaiDien.Length > 500)
                {
                    throw new ArgumentException(
                        "Đường dẫn ảnh không được vượt quá 500 ký tự.");
                }
            }
            else
            {
                tin.AnhDaiDien = null;
            }

            // Dữ liệu hợp lệ thì gọi DAL
            return tinTucDAL.ThemTinTuc(tin);
        }

        private void KiemTraDuLieuTinTuc(TinTucDTO tin)
        {
            if (tin == null)
            {
                throw new ArgumentException(
                    "Thông tin bài viết không hợp lệ.");
            }

            if (string.IsNullOrWhiteSpace(tin.TieuDe))
                throw new ArgumentException(
                    "Vui lòng nhập tiêu đề bài viết.");

            tin.TieuDe = tin.TieuDe.Trim();

            if (tin.TieuDe.Length > 250)
                throw new ArgumentException(
                    "Tiêu đề không được vượt quá 250 ký tự.");

            if (string.IsNullOrWhiteSpace(tin.TomTat))
                throw new ArgumentException(
                    "Vui lòng nhập tóm tắt bài viết.");

            tin.TomTat = tin.TomTat.Trim();

            if (tin.TomTat.Length > 500)
                throw new ArgumentException(
                    "Tóm tắt không được vượt quá 500 ký tự.");

            if (string.IsNullOrWhiteSpace(tin.NoiDung))
                throw new ArgumentException(
                    "Vui lòng nhập nội dung bài viết.");

            tin.NoiDung = tin.NoiDung.Trim();

            if (string.IsNullOrWhiteSpace(tin.DanhMuc))
                throw new ArgumentException(
                    "Vui lòng chọn danh mục tin tức.");

            tin.DanhMuc = tin.DanhMuc.Trim();

            if (tin.DanhMuc.Length > 100)
                throw new ArgumentException(
                    "Danh mục không được vượt quá 100 ký tự.");

            if (!string.IsNullOrWhiteSpace(tin.AnhDaiDien))
            {
                tin.AnhDaiDien = tin.AnhDaiDien.Trim();

                if (tin.AnhDaiDien.Length > 500)
                    throw new ArgumentException(
                        "Đường dẫn ảnh không được vượt quá 500 ký tự.");
            }
            else
            {
                tin.AnhDaiDien = null;
            }
        }

        public bool CapNhatTinTuc(TinTucDTO tin)
        {
            if (tin == null || tin.MaTinTuc <= 0)
            {
                throw new ArgumentException(
                    "Mã tin tức không hợp lệ.");
            }

            // Kiểm tra bài viết có tồn tại không
            TinTucDTO tinCu = tinTucDAL.LayTheoMa(tin.MaTinTuc);

            if (tinCu == null)
            {
                throw new ArgumentException(
                    "Bài viết không tồn tại hoặc đã bị xóa.");
            }

            // Kiểm tra dữ liệu trước khi cập nhật
            KiemTraDuLieuTinTuc(tin);

            // Gọi DAL thực hiện UPDATE
            return tinTucDAL.CapNhatTinTuc(tin);
        }


        public bool XoaTinTuc(int maTinTuc)
        {
            // Kiểm tra mã tin tức
            if (maTinTuc <= 0)
            {
                throw new ArgumentException(
                    "Mã tin tức không hợp lệ.");
            }

            // Kiểm tra bài viết có tồn tại không
            TinTucDTO tin = tinTucDAL.LayTheoMa(maTinTuc);

            if (tin == null)
            {
                throw new ArgumentException(
                    "Bài viết không tồn tại hoặc đã bị xóa.");
            }

            // Gọi DAL thực hiện DELETE
            return tinTucDAL.XoaTinTuc(maTinTuc);
        }

    }
}
