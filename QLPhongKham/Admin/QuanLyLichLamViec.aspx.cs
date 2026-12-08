
using QLPhongKham.BLL;
using QLPhongKham.DAL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Admin
{
    public partial class QuanLyLichLamViec : TrangYeuCauDangNhap
    {
        private LichLamViecBLL lichBLL = new LichLamViecBLL();
        private BacSiBLL bacSiBLL = new BacSiBLL();

        // 1. Khởi tạo trang
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachBacSi();
                TaiDanhSach();

                btnCapNhat.Visible = false;
            }
        }

        // 2. Tải danh sách bác sĩ vào DropDownList
        private void TaiDanhSachBacSi()
        {
            List<BacSiDTO> danhSach = bacSiBLL.LayDanhSach();

            ddlBacSi.DataSource = danhSach;
            ddlBacSi.DataTextField = "HoTen";
            ddlBacSi.DataValueField = "MaBacSi";
            ddlBacSi.DataBind();

            ddlBacSi.Items.Insert(
                0,
                new ListItem("-- Chọn bác sĩ --", "0")
            );
        }

        // 3. Tải danh sách lịch làm việc
        private void TaiDanhSach()
        {
            // Lấy danh sách lịch làm việc và danh sách bác sĩ
            List<LichLamViecDTO> danhSachLich = lichBLL.LayDanhSach();
            List<BacSiDTO> danhSachBacSi = bacSiBLL.LayDanhSach();

            string tuKhoa = txtTimKiem.Text.Trim();

            // Dùng LINQ Join để gắn thêm tên bác sĩ vào danh sách hiển thị
            var query = from l in danhSachLich
                        join bs in danhSachBacSi on l.MaBacSi equals bs.MaBacSi
                        select new
                        {
                            l.MaLichLamViec,
                            l.MaBacSi,
                            bs.HoTen, // Lấy tên bác sĩ từ bảng Bác Sĩ sang
                            l.NgayLam,
                            l.GioBatDau,
                            l.GioKetThuc
                        };

            // Tìm kiếm theo tên bác sĩ
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(x => x.HoTen != null &&
                                         x.HoTen.IndexOf(tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            gvLichLamViec.DataSource = query.ToList();
            gvLichLamViec.DataBind();
        }

        // 4. Làm mới form nhập liệu
        private void LamMoiForm()
        {
            hfMaLichLamViec.Value = "";

            ddlBacSi.SelectedIndex = 0;

            txtNgayLam.Text = "";
            txtGioBatDau.Text = "";
            txtGioKetThuc.Text = "";

            btnThem.Visible = true;
            btnCapNhat.Visible = false;
        }

        // 5. Làm mới form
        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();

            lblThongBao.Text = "";
        }

        // 6. Kiểm tra và lấy dữ liệu từ form
        private bool LayThongTinForm(out LichLamViecDTO lich)
        {
            lich = null;

            if (!int.TryParse(ddlBacSi.SelectedValue, out int maBacSi) || maBacSi <= 0)
            {
                lblThongBao.Text = "Vui lòng chọn bác sĩ!";
                return false;
            }

            if (!DateTime.TryParseExact(
                txtNgayLam.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime ngayLam))
            {
                lblThongBao.Text = "Vui lòng chọn ngày làm việc hợp lệ!";
                return false;
            }

            if (!TimeSpan.TryParse(
                txtGioBatDau.Text,
                out TimeSpan gioBD))
            {
                lblThongBao.Text = "Giờ bắt đầu không hợp lệ!";
                return false;
            }

            if (!TimeSpan.TryParse(
                txtGioKetThuc.Text,
                out TimeSpan gioKT))
            {
                lblThongBao.Text = "Giờ kết thúc không hợp lệ!";
                return false;
            }

            if (gioBD >= gioKT)
            {
                lblThongBao.Text =
                    "Giờ bắt đầu phải nhỏ hơn giờ kết thúc!";
                return false;
            }

            lich = new LichLamViecDTO
            {
                MaBacSi = maBacSi,
                NgayLam = ngayLam,
                GioBatDau = gioBD,
                GioKetThuc = gioKT
            };

            return true;
        }

        // 7. Thêm lịch làm việc
        protected void btnThem_Click(object sender, EventArgs e)
        {
            LichLamViecDTO lich;

            if (!LayThongTinForm(out lich))
                return;

            GhiLichLamViec(
                (int maAdmin, out bool daBatDauCommit) =>
                    lichBLL.ThemLichLamViecChoAdmin(maAdmin, lich, out daBatDauCommit),
                "Thêm lịch làm việc thành công!",
                "Không có lịch làm việc nào được thêm.",
                veTrangDau: true);
        }

        // 8. Cập nhật lịch làm việc
        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfMaLichLamViec.Value, out int maLich) || maLich <= 0)
            {
                lblThongBao.Text =
                    "Vui lòng chọn lịch cần cập nhật!";
                return;
            }

            LichLamViecDTO lich;

            if (!LayThongTinForm(out lich))
                return;

            lich.MaLichLamViec = maLich;

            GhiLichLamViec(
                (int maAdmin, out bool daBatDauCommit) =>
                    lichBLL.CapNhatLichLamViecChoAdmin(maAdmin, lich, out daBatDauCommit),
                "Cập nhật lịch làm việc thành công!",
                "Không tìm thấy lịch làm việc cần cập nhật.");
        }

        // 9. Tìm kiếm lịch làm việc
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvLichLamViec.PageIndex = 0;

            TaiDanhSach();

            lblThongBao.Text = "";
        }

        // 10. Phân trang GridView
        protected void gvLichLamViec_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvLichLamViec.PageIndex = e.NewPageIndex;

            TaiDanhSach();
        }

        // 11. Xử lý thao tác Sửa và Xóa
        protected void gvLichLamViec_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SuaLich" &&
                e.CommandName != "XoaLich")
            {
                return;
            }

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out int maLich) || maLich <= 0)
            {
                lblThongBao.Text = "Mã lịch làm việc không hợp lệ!";
                return;
            }

            // SỬA LỊCH
            if (e.CommandName == "SuaLich")
            {
                List<LichLamViecDTO> danhSach =
                    lichBLL.LayDanhSach();

                LichLamViecDTO lich = danhSach
                    .FirstOrDefault(l =>
                        l.MaLichLamViec == maLich
                    );

                if (lich == null)
                {
                    lblThongBao.Text =
                        "Không tìm thấy lịch làm việc!";
                    return;
                }

                hfMaLichLamViec.Value =
                    lich.MaLichLamViec.ToString();

                ddlBacSi.SelectedValue =
                    lich.MaBacSi.ToString();

                txtNgayLam.Text =
                    lich.NgayLam.ToString("yyyy-MM-dd");

                txtGioBatDau.Text =
                    lich.GioBatDau.ToString(@"hh\:mm");

                txtGioKetThuc.Text =
                    lich.GioKetThuc.ToString(@"hh\:mm");

                btnThem.Visible = false;
                btnCapNhat.Visible = true;

                lblThongBao.Text =
                    "Đang chỉnh sửa lịch làm việc.";
            }

            // XÓA LỊCH
            else if (e.CommandName == "XoaLich")
            {
                GhiLichLamViec(
                    (int maAdmin, out bool daBatDauCommit) =>
                        lichBLL.XoaLichLamViecChoAdmin(maAdmin, maLich, out daBatDauCommit),
                    "Xóa lịch làm việc thành công!",
                    "Không tìm thấy lịch làm việc cần xóa.",
                    luiTrangNeuTrong: true);
            }
        }

        private delegate bool LenhGhiAdmin(int maAdmin, out bool daBatDauCommit);

        private void GhiLichLamViec(LenhGhiAdmin ghi, string thongBaoThanhCong,
            string thongBaoKhongCoDong, bool veTrangDau = false, bool luiTrangNeuTrong = false)
        {
            bool daBatDauCommit = false;
            bool daGhi = false;
            try
            {
                int maAdmin = TaiKhoanAdmin?.MaTaiKhoan ?? throw new TuChoiQuyenHoSoAdmin();
                daGhi = ghi(maAdmin, out daBatDauCommit);
                if (!daGhi)
                {
                    lblThongBao.Text = thongBaoKhongCoDong;
                    return;
                }

                LamMoiForm();
                if (veTrangDau)
                    gvLichLamViec.PageIndex = 0;
                TaiDanhSach();
                if (luiTrangNeuTrong && gvLichLamViec.Rows.Count == 0 && gvLichLamViec.PageIndex > 0)
                {
                    gvLichLamViec.PageIndex--;
                    TaiDanhSach();
                }

                lblThongBao.Text = thongBaoThanhCong;
            }
            catch (TuChoiQuyenHoSoAdmin) when (!daBatDauCommit)
            {
                lblThongBao.Text = "Bạn không còn quyền thực hiện thao tác này.";
            }
            catch (LoiNghiepVuHoSoAdmin ex) when (!daBatDauCommit)
            {
                lblThongBao.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException ex) when (!daBatDauCommit &&
                (ex.Number == 547 || ex.Number == 2601 || ex.Number == 2627))
            {
                lblThongBao.Text = "Không thể ghi lịch làm việc do ràng buộc dữ liệu.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi ghi lịch làm việc: {0}", ex.GetType().Name);
                lblThongBao.Text = daGhi
                    ? "Đã lưu thay đổi nhưng chưa tải lại được danh sách."
                    : daBatDauCommit
                        ? "Chưa xác nhận được kết quả. Vui lòng tải lại danh sách để kiểm tra."
                        : "Có lỗi hệ thống khi ghi lịch làm việc.";
            }
        }
    }
}
