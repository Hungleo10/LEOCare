using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;

namespace QLPhongKham.Admin
{
    public partial class QuanLyDonThuoc : TrangYeuCauDangNhap
    {
        private readonly DonThuocBLL donThuocBLL =
            new DonThuocBLL();

        private readonly ChiTietDonThuocBLL chiTietBLL =
            new ChiTietDonThuocBLL();

        private readonly BacSiBLL bacSiBLL =
            new BacSiBLL();

        // =========================
        // PAGE LOAD
        // =========================

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlChiTiet.Visible = false;

            if (!IsPostBack)
            {
                TaiDanhSachBacSi();
                TaiDanhSachDonThuoc();
            }
        }

        // =========================
        // DANH SÁCH BÁC SĨ
        // =========================

        private void TaiDanhSachBacSi()
        {
            ddlBacSiLoc.DataSource = bacSiBLL.LayDanhSach().OrderBy(bs => bs.HoTen)
                .Select(bs => new { bs.MaBacSi, Ten = bs.HoTen + " (#" + bs.MaBacSi + ")" });
            ddlBacSiLoc.DataTextField = "Ten";
            ddlBacSiLoc.DataValueField = "MaBacSi";
            ddlBacSiLoc.DataBind();

            ddlBacSiLoc.Items.Insert(
                0,
                new ListItem("Tất cả bác sĩ", "")
            );

            ddlBacSiLoc.SelectedIndex = 0;
        }

        // =========================
        // THỐNG KÊ
        // =========================

        private void TaiThongKe(
            List<DonThuocDTO> danhSach)
        {
            lblTongDonThuoc.Text =
                danhSach.Count.ToString();

            lblDangKeDon.Text =
                danhSach.Count(d =>
                    d.TrangThai == "BanNhap"
                ).ToString();

            lblHoanTat.Text =
                danhSach.Count(d =>
                    d.TrangThai == "HoanTat"
                ).ToString();
        }

        // =========================
        // LỌC ĐƠN THUỐC
        // =========================

        private List<DonThuocDTO> LocDonThuoc(
            List<DonThuocDTO> danhSach)
        {
            // 1. Tìm kiếm theo từ khóa

            string tuKhoa = txtTimKiem.Text.Trim();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach.Where(d =>
                    (d.TenBenhNhan ?? "").IndexOf(
                        tuKhoa,
                        StringComparison.OrdinalIgnoreCase
                    ) >= 0
                    ||
                    (d.TenBacSi ?? "").IndexOf(
                        tuKhoa,
                        StringComparison.OrdinalIgnoreCase
                    ) >= 0
                ).ToList();
            }

            // 2. Lọc theo ngày kê đơn

            if (!string.IsNullOrWhiteSpace(txtNgayLoc.Text))
            {
                DateTime ngayLoc;

                if (!DateTime.TryParseExact(
                    txtNgayLoc.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out ngayLoc))
                {
                    lblThongBao.Text =
                        "Ngày kê đơn không hợp lệ.";

                    return new List<DonThuocDTO>();
                }

                danhSach = danhSach.Where(d =>
                    d.NgayKeDon.Date == ngayLoc.Date
                ).ToList();
            }

            // 3. Lọc theo tên bác sĩ

            if (int.TryParse(ddlBacSiLoc.SelectedValue, out int maBacSi))
                danhSach = danhSach.Where(d => d.MaBacSi == maBacSi).ToList();

            // 4. Lọc theo trạng thái

            string trangThai =
                ddlTrangThaiLoc.SelectedValue;

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                danhSach = danhSach.Where(d =>
                    d.TrangThai == trangThai
                ).ToList();
            }

            return danhSach;
        }

        // =========================
        // TẢI DANH SÁCH ĐƠN THUỐC
        // =========================

        private void TaiDanhSachDonThuoc()
        {
            List<DonThuocDTO> danhSach =
                donThuocBLL.LayDanhSachChoAdmin(
                    TaiKhoanAdmin.MaTaiKhoan
                );

            // Thống kê toàn bộ dữ liệu

            TaiThongKe(danhSach);

            // Áp dụng bộ lọc

            danhSach = LocDonThuoc(danhSach);

            // Kiểm tra phân trang

            int trangCuoi = Math.Max(
                0,
                (danhSach.Count - 1) / gvDonThuoc.PageSize
            );

            if (gvDonThuoc.PageIndex > trangCuoi)
            {
                gvDonThuoc.PageIndex = trangCuoi;
            }

            gvDonThuoc.DataSource = danhSach;

            gvDonThuoc.DataBind();
        }

        // =========================
        // HIỂN THỊ TRẠNG THÁI
        // =========================

        protected string LayTenTrangThai(object giaTri)
        {
            string trangThai = Convert.ToString(giaTri);

            switch (trangThai)
            {
                case "BanNhap":
                    return "Đang kê đơn";

                case "HoanTat":
                    return "Đã hoàn tất";

                default:
                    return "Không xác định";
            }
        }

        protected string LayCssTrangThai(object giaTri)
        {
            string trangThai = Convert.ToString(giaTri);

            switch (trangThai)
            {
                case "BanNhap":
                    return "rx-status rx-status-draft";

                case "HoanTat":
                    return "rx-status rx-status-complete";

                default:
                    return "rx-status rx-status-unknown";
            }
        }

        // =========================
        // TÌM KIẾM
        // =========================

        protected void btnTimKiem_Click(
            object sender, EventArgs e)
        {
            lblThongBao.Text = "";

            gvDonThuoc.PageIndex = 0;

            TaiDanhSachDonThuoc();
        }

        // =========================
        // XEM TẤT CẢ
        // =========================

        protected void btnLamMoi_Click(
            object sender, EventArgs e)
        {
            txtTimKiem.Text = "";

            txtNgayLoc.Text = "";

            ddlBacSiLoc.SelectedIndex = 0;

            ddlTrangThaiLoc.SelectedIndex = 0;

            lblThongBao.Text = "";

            gvDonThuoc.PageIndex = 0;

            TaiDanhSachDonThuoc();
        }

        // =========================
        // PHÂN TRANG
        // =========================

        protected void gvDonThuoc_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            lblThongBao.Text = "";

            gvDonThuoc.PageIndex = e.NewPageIndex;

            TaiDanhSachDonThuoc();
        }

        // =========================
        // XEM CHI TIẾT ĐƠN THUỐC
        // =========================

        protected void gvDonThuoc_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "XemDon")
            {
                return;
            }

            pnlChiTiet.Visible = false;

            lblThongBao.Text = "";

            int maTaiKhoan = TaiKhoanAdmin.MaTaiKhoan;

            int maDonThuoc;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out maDonThuoc) || maDonThuoc <= 0)
            {
                lblThongBao.Text =
                    "Mã đơn thuốc không hợp lệ.";

                return;
            }

            try
            {
                // Lấy thông tin đơn thuốc có kiểm tra quyền

                DonThuocDTO donThuoc =
                    donThuocBLL
                    .LayDanhSachChoAdmin(maTaiKhoan)
                    .FirstOrDefault(d =>
                        d.MaDonThuoc == maDonThuoc
                    );

                if (donThuoc == null)
                {
                    lblThongBao.Text =
                        "Không tìm thấy đơn thuốc hoặc không có quyền truy cập.";

                    return;
                }

                // Lấy danh sách thuốc trong đơn

                List<ChiTietDonThuocHienThiDTO> chiTiet =
                    chiTietBLL.LayChiTietChoAdmin(
                        maDonThuoc,
                        maTaiKhoan
                    );

                // Hiển thị thông tin chung

                lblCTMaDon.Text =
                    "#" + donThuoc.MaDonThuoc;

                lblCTMaPhieu.Text =
                    "#" + donThuoc.MaPhieuKham;

                lblCTBenhNhan.Text =
                    HienThiNoiDung(donThuoc.TenBenhNhan);

                lblCTBacSi.Text =
                    HienThiNoiDung(donThuoc.TenBacSi);

                lblCTNgayKe.Text =
                    donThuoc.NgayKeDon.ToString(
                        "dd/MM/yyyy HH:mm"
                    );

                lblCTTrangThai.Text =
                    LayTenTrangThai(donThuoc.TrangThai);

                lblCTGhiChu.Text =
                    HienThiNoiDung(donThuoc.GhiChu);

                // Hiển thị danh sách thuốc

                gvChiTiet.DataSource = chiTiet;

                gvChiTiet.DataBind();

                lblCTTongTien.Text = chiTiet.Any(ct => !ct.DonGia.HasValue)
                    ? "Không xác định: có dòng chưa có giá lịch sử."
                    : chiTiet.Sum(ct => ct.ThanhTien).GetValueOrDefault().ToString("N2") + " đ";

                // Mở popup

                pnlChiTiet.Visible = true;
            }
            catch (Exception)
            {
                pnlChiTiet.Visible = false;

                lblThongBao.Text =
                    "Không thể tải chi tiết đơn thuốc. Vui lòng thử lại.";
            }
        }

        // =========================
        // MÃ HÓA NỘI DUNG
        // =========================

        private string HienThiNoiDung(string noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                return "Không có thông tin";
            }

            return Server.HtmlEncode(noiDung);
        }

        // =========================
        // ĐÓNG POPUP
        // =========================

        protected void btnDongChiTiet_Click(
            object sender, EventArgs e)
        {
            pnlChiTiet.Visible = false;

            lblCTMaDon.Text = "";
            lblCTMaPhieu.Text = "";
            lblCTBenhNhan.Text = "";
            lblCTBacSi.Text = "";
            lblCTNgayKe.Text = "";
            lblCTTrangThai.Text = "";
            lblCTGhiChu.Text = "";
            lblCTTongTien.Text = "";

            gvChiTiet.DataSource = null;

            gvChiTiet.DataBind();
        }
    }
}
