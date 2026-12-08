using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System.Globalization;
namespace QLPhongKham.Admin
{
    public partial class QuanLyPhieuKham : TrangYeuCauDangNhap
    {
        private PhieuKhamBLL phieuKhamBLL =
            new PhieuKhamBLL();
        private BacSiBLL bacSiBLL = new BacSiBLL();
        private int? MaPhieuDangXem
        {
            get { return ViewState["MaPhieuDangXem"] as int?; }
            set { ViewState["MaPhieuDangXem"] = value; }
        }
        // =========================
        // PAGE LOAD
        // =========================
        protected void Page_Load(object sender, EventArgs e)
        {
            lblThongBao.Text = "";
        }

        protected override void OnPreRender(EventArgs e)
        {
            // Sau khi các sự kiện GridView đã chạy, thay dữ liệu cũ bằng kết quả đã kiểm tra quyền.
            try
            {
                var danhSach = phieuKhamBLL.LayTrangPhieuKhamChoAdmin(
                    TaiKhoanAdmin.MaTaiKhoan, MaPhieuDangXem, out var chiTiet);
                if (ddlBacSiLoc.Items.Count == 0)
                    TaiDanhSachBacSi();

                HienThiDanhSachPhieuKham(danhSach);
                if (chiTiet != null)
                {
                    HienThiChiTiet(chiTiet);
                }
                else
                {
                    if (MaPhieuDangXem.HasValue)
                        lblThongBao.Text = "Không tìm thấy phiếu khám được phép truy cập.";
                    XoaChiTiet();
                }
            }
            catch (UnauthorizedAccessException)
            {
                XoaDuLieuPhieuKham();
                lblThongBao.Text = "Bạn không còn quyền xem phiếu khám.";
            }
            catch (Exception ex)
            {
                XoaDuLieuPhieuKham();
                System.Diagnostics.Trace.TraceError("Lỗi đọc phiếu khám phía Admin: {0}", ex.GetType().Name);
                lblThongBao.Text = "Không thể tải dữ liệu phiếu khám. Vui lòng thử lại sau.";
            }

            if (ScriptManager.GetCurrent(this)?.IsInAsyncPostBack == true)
                upPhieuKham.Update();
            base.OnPreRender(e);
        }

        // =========================
        // HIỂN THỊ DANH SÁCH
        // =========================
        private void HienThiDanhSachPhieuKham(List<PhieuKhamDTO> danhSach)
        {
            // Thống kê toàn bộ phiếu khám
            TaiThongKe(danhSach);

            // Áp dụng các điều kiện lọc
            danhSach = LocPhieuKham(danhSach);

            // Kiểm tra lại chỉ số phân trang
            int trangCuoi = Math.Max(
                0,
                (danhSach.Count - 1) / gvPhieuKham.PageSize
            );

            if (gvPhieuKham.PageIndex > trangCuoi)
            {
                gvPhieuKham.PageIndex = trangCuoi;
            }

            // Hiển thị kết quả
            gvPhieuKham.DataSource = danhSach;

            gvPhieuKham.DataBind();
        }

        // =========================
        // TÌM KIẾM
        // =========================
        protected void btnTimKiem_Click(
            object sender,
            EventArgs e)
        {
            gvPhieuKham.PageIndex = 0;
        }

        // =========================
        // LÀM MỚI
        // =========================
        protected void btnLamMoi_Click(
            object sender,
            EventArgs e)
        {
            txtTimKiem.Text = "";

            txtNgayLoc.Text = "";

            ddlBacSiLoc.SelectedIndex = 0;

            gvPhieuKham.PageIndex = 0;
        }

        // =========================
        // PHÂN TRANG
        // =========================
        protected void gvPhieuKham_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvPhieuKham.PageIndex = e.NewPageIndex;
        }

        // =========================
        // XEM CHI TIẾT PHIẾU KHÁM
        // =========================
        protected void gvPhieuKham_RowCommand(
    object sender,
    GridViewCommandEventArgs e)
        {
            if (e.CommandName != "XemPhieu")
            {
                return;
            }

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out int maPhieuKham) || maPhieuKham <= 0)
            {
                XoaChiTiet();
                lblThongBao.Text = "Mã phiếu khám không hợp lệ!";
                return;
            }

            MaPhieuDangXem = maPhieuKham;
        }

        private void HienThiChiTiet(PhieuKhamDTO phieu)
        {
            lblCTMaPhieuKham.Text = "#" + phieu.MaPhieuKham;
            lblCTMaLichHen.Text = "#" + phieu.MaLichHen;
            lblCTBenhNhan.Text = Server.HtmlEncode(phieu.TenBenhNhan);
            lblCTBacSi.Text = Server.HtmlEncode(phieu.TenBacSi);
            lblCTNgayKham.Text = phieu.NgayKham.ToString("dd/MM/yyyy HH:mm");
            lblCTTrieuChung.Text = HienThiNoiDung(phieu.TrieuChung);
            lblCTChanDoan.Text = HienThiNoiDung(phieu.ChanDoan);
            lblCTGhiChu.Text = HienThiNoiDung(phieu.GhiChu);
            pnlChiTiet.Visible = true;
        }

        private void TaiDanhSachBacSi()
        {
            List<BacSiDTO> danhSach =
                bacSiBLL.LayDanhSach();

            ddlBacSiLoc.DataSource = danhSach.OrderBy(bs => bs.HoTen)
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
        private string HienThiNoiDung(string noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                return "Không có thông tin";
            }

            return Server.HtmlEncode(noiDung);
        }
        protected void btnDongChiTiet_Click(
            object sender,
            EventArgs e)
        {
            XoaChiTiet();
        }

        private void XoaChiTiet()
        {
            MaPhieuDangXem = null;
            pnlChiTiet.Visible = false;

            lblCTMaPhieuKham.Text = "";
            lblCTMaLichHen.Text = "";
            lblCTBenhNhan.Text = "";
            lblCTBacSi.Text = "";
            lblCTNgayKham.Text = "";
            lblCTTrieuChung.Text = "";
            lblCTChanDoan.Text = "";
            lblCTGhiChu.Text = "";
        }

        private void XoaDuLieuPhieuKham()
        {
            XoaChiTiet();
            lblTongPhieuKham.Text = lblKhamHomNay.Text = lblKhamThangNay.Text = "";
            gvPhieuKham.PageIndex = 0;
            gvPhieuKham.DataSource = null;
            gvPhieuKham.DataBind();
        }

        private List<PhieuKhamDTO> LocPhieuKham(
    List<PhieuKhamDTO> danhSach)
        {
            // 1. Lọc theo từ khóa
            string tuKhoa = txtTimKiem.Text.Trim();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach.Where(p =>
                    (p.TenBenhNhan ?? "").IndexOf(
                        tuKhoa,
                        StringComparison.OrdinalIgnoreCase
                    ) >= 0
                    ||
                    (p.TenBacSi ?? "").IndexOf(
                        tuKhoa,
                        StringComparison.OrdinalIgnoreCase
                    ) >= 0
                ).ToList();
            }

            // 2. Lọc theo ngày khám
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
                    lblThongBao.Text = "Ngày khám không hợp lệ.";

                    return new List<PhieuKhamDTO>();
                }

                danhSach = danhSach.Where(p =>
                    p.NgayKham.Date == ngayLoc.Date
                ).ToList();
            }

            // 3. Lọc theo bác sĩ
            if (int.TryParse(ddlBacSiLoc.SelectedValue, out int maBacSi))
                danhSach = danhSach.Where(p => p.MaBacSi == maBacSi).ToList();

            return danhSach;
        }
        private void TaiThongKe(List<PhieuKhamDTO> danhSach)
        {
            DateTime homNay = DateTime.Today;

            // Tổng số phiếu khám
            lblTongPhieuKham.Text =
                danhSach.Count.ToString();

            // Số phiếu khám hôm nay
            lblKhamHomNay.Text =
                danhSach.Count(p =>
                    p.NgayKham.Date == homNay
                ).ToString();

            // Số phiếu khám trong tháng hiện tại
            lblKhamThangNay.Text =
                danhSach.Count(p =>
                    p.NgayKham.Month == homNay.Month &&
                    p.NgayKham.Year == homNay.Year
                ).ToString();
        }
    }
}
