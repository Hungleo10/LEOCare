using QLPhongKham.BLL;
using QLPhongKham.Client;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Admin
{
    public partial class QuanLyLienHe : TrangYeuCauDangNhap

    {
        private readonly LienHeBLL lienHeBLL = new LienHeBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachLienHe();
            }
        }

        private void TaiDanhSachLienHe()
        {
            // 1. Lấy toàn bộ danh sách từ BLL
            List<LienHeDTO> danhSach = lienHeBLL.LayDanhSach();

            // 2. Thống kê dựa trên toàn bộ dữ liệu
            lblTongLienHe.Text = danhSach.Count.ToString();

            lblChuaXuLy.Text = danhSach
                .Count(lh => !lh.TrangThai)
                .ToString();

            lblDaXuLy.Text = danhSach
                .Count(lh => lh.TrangThai)
                .ToString();

            // 3. Lấy từ khóa tìm kiếm
            string tuKhoa = txtTimKiem.Text.Trim();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach
                    .Where(lh =>
                        (lh.HoTen ?? "").IndexOf(
                            tuKhoa,
                            StringComparison.CurrentCultureIgnoreCase) >= 0
                        ||
                        (lh.Email ?? "").IndexOf(
                            tuKhoa,
                            StringComparison.CurrentCultureIgnoreCase) >= 0
                        ||
                        (lh.ChuDe ?? "").IndexOf(
                            tuKhoa,
                            StringComparison.CurrentCultureIgnoreCase) >= 0
                    )
                    .ToList();
            }

            // 4. Lọc theo trạng thái
            string trangThai = ddlTrangThai.SelectedValue;

            if (trangThai == "0")
            {
                danhSach = danhSach
                    .Where(lh => !lh.TrangThai)
                    .ToList();
            }
            else if (trangThai == "1")
            {
                danhSach = danhSach
                    .Where(lh => lh.TrangThai)
                    .ToList();
            }

            // 5. Đưa dữ liệu đã lọc lên GridView
            gvLienHe.DataSource = danhSach;
            gvLienHe.DataBind();
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvLienHe.PageIndex = 0;
            pnlChiTiet.Visible = false;
            lblThongBao.Text = "";

            TaiDanhSachLienHe();
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa từ khóa
            txtTimKiem.Text = "";

            // Trở về tất cả trạng thái
            ddlTrangThai.SelectedIndex = 0;

            // Trở về trang đầu tiên
            gvLienHe.PageIndex = 0;

            // Ẩn chi tiết đang chọn
            pnlChiTiet.Visible = false;

            // Xóa thông báo cũ
            lblThongBao.Text = "";

            // Tải lại toàn bộ danh sách
            TaiDanhSachLienHe();
        }

        protected void gvLienHe_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvLienHe.PageIndex = e.NewPageIndex;

            pnlChiTiet.Visible = false;

            TaiDanhSachLienHe();
        }

        protected void gvLienHe_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            // 1. Lấy mã liên hệ từ dòng được chọn
            int maLienHe = Convert.ToInt32(
                gvLienHe.SelectedDataKey.Value);

            // 2. Lấy lời nhắn theo mã liên hệ từ BLL
            LienHeDTO lienHe = lienHeBLL.LayTheoMa(maLienHe);

            // 4. Kiểm tra lời nhắn có tồn tại không
            if (lienHe == null)
            {
                pnlChiTiet.Visible = false;
                lblThongBao.Text = "Không tìm thấy lời nhắn.";
                return;
            }

            // 5. Lưu mã liên hệ đang chọn
            hfMaLienHe.Value = lienHe.MaLienHe.ToString();

            // 6. Hiển thị thông tin chi tiết
            lblChiTietHoTen.Text =
                Server.HtmlEncode(lienHe.HoTen);

            lblChiTietEmail.Text =
                Server.HtmlEncode(lienHe.Email);

            lblChiTietSoDienThoai.Text =
                Server.HtmlEncode(lienHe.SoDienThoai ?? "");

            lblChiTietChuDe.Text =
                Server.HtmlEncode(lienHe.ChuDe);

            lblChiTietNoiDung.Text =
                Server.HtmlEncode(lienHe.NoiDung);

            // 7. Hiển thị nút xử lý khi lời nhắn chưa xử lý
            btnDanhDauDaXuLy.Visible = !lienHe.TrangThai;

            // 8. Hiển thị khung chi tiết
            pnlChiTiet.Visible = true;

            // 9. Xóa thông báo cũ
            lblThongBao.Text = "";
        }

        protected void btnDanhDauDaXuLy_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // 1. Lấy mã liên hệ đang được chọn
                int maLienHe;

                if (!int.TryParse(hfMaLienHe.Value, out maLienHe)
                    || maLienHe <= 0)
                {
                    lblThongBao.ForeColor = System.Drawing.Color.Red;
                    lblThongBao.Text =
                        "Vui lòng chọn một lời nhắn hợp lệ.";
                    return;
                }

                // 2. Kiểm tra lời nhắn hiện tại
                LienHeDTO lienHe = lienHeBLL.LayTheoMa(maLienHe);

                if (lienHe == null)
                {
                    pnlChiTiet.Visible = false;

                    lblThongBao.ForeColor = System.Drawing.Color.Red;
                    lblThongBao.Text =
                        "Lời nhắn không tồn tại hoặc đã bị xóa.";
                    return;
                }

                // 3. Nếu đã xử lý thì không cập nhật lại
                if (lienHe.TrangThai)
                {
                    btnDanhDauDaXuLy.Visible = false;

                    lblThongBao.ForeColor = System.Drawing.Color.DarkOrange;
                    lblThongBao.Text =
                        "Lời nhắn này đã được xử lý trước đó.";
                    return;
                }

                // 4. Gọi BLL cập nhật trạng thái
                bool ketQua = lienHeBLL.CapNhatTrangThai(
                    maLienHe, true);

                if (ketQua)
                {
                    // 5. Cập nhật danh sách và thống kê
                    TaiDanhSachLienHe();

                    // 6. Ẩn nút vì lời nhắn đã xử lý
                    btnDanhDauDaXuLy.Visible = false;

                    // 7. Thông báo thành công
                    lblThongBao.ForeColor = System.Drawing.Color.Green;
                    lblThongBao.Text =
                        "Đã cập nhật trạng thái lời nhắn thành công!";
                }
                else
                {
                    lblThongBao.ForeColor = System.Drawing.Color.Red;
                    lblThongBao.Text =
                        "Không thể cập nhật trạng thái lời nhắn.";
                }
            }
            catch (Exception)
            {
                lblThongBao.ForeColor = System.Drawing.Color.Red;
                lblThongBao.Text =
                    "Đã xảy ra lỗi khi cập nhật trạng thái. " +
                    "Vui lòng thử lại.";
            }
        }
    }
}
