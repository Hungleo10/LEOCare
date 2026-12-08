using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;

namespace QLPhongKham.BacSi
{
    public partial class QuanLyBenhNhan : TrangBacSi
    {
        private readonly BenhNhanBLL benhNhanBLL = new BenhNhanBLL();
        private int? maBenhNhanYeuCau;
        private string tabYeuCau;
        private Dictionary<int, List<ChiTietDonThuocHienThiDTO>> chiTietTheoDon;

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            lblThongBao.Text = "";
        }

        protected override void OnPreRender(EventArgs e)
        {
            // Giữ các control của postback đến khi đọc xong sự kiện, rồi thay toàn bộ dữ liệu đã khôi phục.
            try
            {
                XoaHoSo();
                int maTaiKhoan = TaiKhoanDaXacMinh?.MaTaiKhoan ?? throw new UnauthorizedAccessException();
                var danhSach = benhNhanBLL.LayTrangQuanLyChoBacSi(maTaiKhoan, maBenhNhanYeuCau, tabYeuCau,
                    out var hoSo, out var lichSu, out var donThuoc, out chiTietTheoDon);

                HienThiDanhSachBenhNhan(danhSach);
                if (hoSo != null)
                    HienThiHoSo(hoSo, lichSu, donThuoc);
            }
            catch (UnauthorizedAccessException)
            {
                XoaDuLieuBenhAn();
                lblThongBao.Text = "Không tìm thấy hồ sơ được phép truy cập hoặc bạn không còn quyền xem.";
            }
            catch (Exception ex)
            {
                XoaDuLieuBenhAn();
                System.Diagnostics.Trace.TraceError("Lỗi tải bệnh án phía bác sĩ: {0}", ex.GetType().Name);
                lblThongBao.Text = "Không thể tải dữ liệu bệnh án. Vui lòng thử lại sau.";
            }

            if (ScriptManager.GetCurrent(this)?.IsInAsyncPostBack == true)
                upQuanLyBenhNhan.Update();

            base.OnPreRender(e);
        }

        private void HienThiDanhSachBenhNhan(List<BenhNhanBacSiDTO> ds)
        {
            lblTongBenhNhan.Text = ds.Count.ToString();
            lblBenhNhanThangNay.Text = ds.Count(x => x.SoLuotKhamThangNay > 0).ToString();
            lblTongLuotKham.Text = ds.Sum(x => x.SoLuotKham).ToString();
            string key = txtTimKiem.Text.Trim();
            if (!string.IsNullOrWhiteSpace(key))
                ds = ds.Where(x => (x.HoTen ?? "").IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.SoDienThoai ?? "").IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            gvBenhNhan.PageIndex = Math.Min(gvBenhNhan.PageIndex, Math.Max(0, (ds.Count - 1) / gvBenhNhan.PageSize));
            gvBenhNhan.DataSource = ds;
            gvBenhNhan.DataBind();
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvBenhNhan.PageIndex = 0;
        }
        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            btnTimKiem_Click(sender, e);
        }
        protected void gvBenhNhan_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBenhNhan.PageIndex = e.NewPageIndex;
        }
        protected void gvBenhNhan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "XemHoSo") ChonHoSo(Convert.ToString(e.CommandArgument), "info");
        }
        protected void btnTab_Click(object sender, EventArgs e)
        {
            var btn = sender as LinkButton;
            if (btn != null) ChonHoSo(hfMaBenhNhan.Value, btn.CommandArgument);
        }

        // HiddenField chỉ giữ mã lựa chọn, không phải bằng chứng phân quyền.
        private void ChonHoSo(string maBenhNhan, string tab)
        {
            if (!int.TryParse(maBenhNhan, out int maBN) || maBN <= 0 ||
                (tab != "info" && tab != "history" && tab != "rx"))
            {
                lblThongBao.Text = "Yêu cầu không hợp lệ.";
                return;
            }
            maBenhNhanYeuCau = maBN;
            tabYeuCau = tab;
        }

        private void HienThiHoSo(BenhNhanBacSiDTO bn, List<PhieuKhamDTO> lichSu, List<DonThuocDTO> donThuoc)
        {
            hfMaBenhNhan.Value = bn.MaBenhNhan.ToString();
            lblHoSoMaBenhNhan.Text = hfMaBenhNhan.Value;
            lblHoSoHoTen.Text = HienThiNoiDung(bn.HoTen);
            lblHoSoNgaySinh.Text = bn.NgaySinh.HasValue ? bn.NgaySinh.Value.ToString("dd/MM/yyyy") : "Chưa cập nhật";
            lblHoSoGioiTinh.Text = HienThiNoiDung(bn.GioiTinh);
            lblHoSoSoDienThoai.Text = HienThiNoiDung(bn.SoDienThoai);
            lblHoSoSoLuotKham.Text = bn.SoLuotKham + " lượt";
            lblHoSoLuotKhamThangNay.Text = bn.SoLuotKhamThangNay + " lượt";
            lblHoSoNgayKhamGanNhat.Text = bn.NgayKhamGanNhat.HasValue ? bn.NgayKhamGanNhat.Value.ToString("dd/MM/yyyy HH:mm") : "Chưa có";
            pnlThongTin.Visible = tabYeuCau == "info";
            pnlLichSu.Visible = tabYeuCau == "history";
            pnlDonThuoc.Visible = tabYeuCau == "rx";
            btnTabThongTin.CssClass = CssTab(tabYeuCau == "info");
            btnTabLichSu.CssClass = CssTab(tabYeuCau == "history");
            btnTabDonThuoc.CssClass = CssTab(tabYeuCau == "rx");
            if (lichSu != null)
            {
                lblLichSuTrong.Text = lichSu.Count == 0 ? "Chưa có lịch sử khám." : "";
                rptLichSu.DataSource = lichSu;
                rptLichSu.DataBind();
            }
            else if (donThuoc != null)
            {
                lblDonThuocTrong.Text = donThuoc.Count == 0 ? "Chưa có đơn thuốc." : "";
                rptDonThuoc.DataSource = donThuoc;
                rptDonThuoc.DataBind();
            }
            pnlHoSo.Visible = true;
        }

        private void XoaHoSo()
        {
            pnlHoSo.Visible = false;
            pnlThongTin.Visible = false;
            pnlLichSu.Visible = false;
            pnlDonThuoc.Visible = false;
            hfMaBenhNhan.Value = "";
            lblHoSoMaBenhNhan.Text = lblHoSoHoTen.Text = lblHoSoNgaySinh.Text = "";
            lblHoSoGioiTinh.Text = lblHoSoSoDienThoai.Text = "";
            lblHoSoSoLuotKham.Text = lblHoSoLuotKhamThangNay.Text = lblHoSoNgayKhamGanNhat.Text = "";
            lblLichSuTrong.Text = lblDonThuocTrong.Text = "";
            chiTietTheoDon = null;
            rptLichSu.DataSource = null;
            rptLichSu.DataBind();
            rptDonThuoc.DataSource = null;
            rptDonThuoc.DataBind();
        }

        private void XoaDuLieuBenhAn()
        {
            maBenhNhanYeuCau = null;
            tabYeuCau = null;
            XoaHoSo();
            txtTimKiem.Text = "";
            lblTongBenhNhan.Text = lblBenhNhanThangNay.Text = lblTongLuotKham.Text = "";
            gvBenhNhan.PageIndex = 0;
            gvBenhNhan.DataSource = null;
            gvBenhNhan.DataBind();
        }
        protected void rptDonThuoc_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;
            var don = (DonThuocDTO)e.Item.DataItem;
            var gv = (GridView)e.Item.FindControl("gvThuoc");
            gv.DataSource = chiTietTheoDon.TryGetValue(don.MaDonThuoc, out var chiTiet)
                ? (IEnumerable<ChiTietDonThuocHienThiDTO>)chiTiet
                : Enumerable.Empty<ChiTietDonThuocHienThiDTO>();
            gv.DataBind();
        }
        protected string TenTrangThai(object value)
        {
            switch (Convert.ToString(value))
            {
                case "BanNhap": return "Đang kê đơn";
                case "HoanTat": return "Đã kê đơn";
                default: return "Không xác định";
            }
        }
        private string CssTab(bool active)
        {
            return "patient-btn " + (active ? "patient-btn-search" : "patient-btn-reset");
        }
        private string HienThiNoiDung(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? "Chưa cập nhật" : Server.HtmlEncode(text);
        }
        protected void btnDongHoSo_Click(object sender, EventArgs e)
        {
            maBenhNhanYeuCau = null;
            tabYeuCau = null;
        }
    }
}
