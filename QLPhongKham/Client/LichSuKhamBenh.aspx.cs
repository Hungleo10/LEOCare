using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public partial class LichSuKhamBenh : TrangBenhNhan
    {
        private PhieuKhamBLL phieuKhamBLL = new PhieuKhamBLL();
        private DonThuocBLL donThuocBLL = new DonThuocBLL();
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            // Sự kiện postback chỉ đổi trạng thái mở/đóng. Dữ liệu được nạp lại
            // trước khi render, kể cả những đơn đã mở từ postback trước.
            var phieuDangMo = new HashSet<int>();
            foreach (RepeaterItem item in rptLichSuKham.Items)
            {
                var panel = (Panel)item.FindControl("pnlDonThuoc");
                var nut = (LinkButton)item.FindControl("btnXemDonThuoc");
                if (panel.Visible && int.TryParse(nut.CommandArgument, out int maPhieu))
                    phieuDangMo.Add(maPhieu);
            }

            try
            {
                int maTaiKhoan = TaiKhoanDaXacMinh.MaTaiKhoan;
                var danhSach = phieuKhamBLL.LayLichSuTheoTaiKhoan(maTaiKhoan);
                GanLichSu(danhSach);
                foreach (RepeaterItem item in rptLichSuKham.Items)
                {
                    var nut = (LinkButton)item.FindControl("btnXemDonThuoc");
                    if (int.TryParse(nut.CommandArgument, out int maPhieu) && phieuDangMo.Contains(maPhieu))
                        HienThiDonThuoc(item, nut, maPhieu, maTaiKhoan);
                }
            }
            catch (UnauthorizedAccessException)
            {
                XoaLichSuVaThongBao("Bạn không còn quyền xem dữ liệu này.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi tải lịch sử khám: {0}", ex.GetType().Name);
                XoaLichSuVaThongBao("Không thể tải lịch sử khám. Vui lòng làm mới trang.");
            }

            if (ScriptManager.GetCurrent(this)?.IsInAsyncPostBack == true)
            {
                upLichSuKham.Update();
                // Bộ đếm ở ngoài UpdatePanel nên cần đồng bộ khi danh sách thay đổi.
                string id = System.Web.HttpUtility.JavaScriptStringEncode(lblTongLanKham.ClientID, true);
                string soLan = System.Web.HttpUtility.JavaScriptStringEncode(lblTongLanKham.Text, true);
                string script = "(function(){var label=document.getElementById(" + id +
                    ");if(label){label.textContent=" + soLan + ";}})();";
                ScriptManager.RegisterStartupScript(this, GetType(), "TongLanKham", script, true);
            }
        }

        protected void btnXemDonThuoc_Click(object sender, EventArgs e)
        {
            if (sender is LinkButton nut && nut.NamingContainer is RepeaterItem item &&
                item.FindControl("pnlDonThuoc") is Panel panel)
                panel.Visible = !panel.Visible;
        }

        private void GanLichSu(IList<PhieuKhamDTO> danhSach)
        {
            lblTongLanKham.Text = danhSach.Count.ToString();
            rptLichSuKham.DataSource = danhSach;
            rptLichSuKham.DataBind();
            pnlKhongCoDuLieu.Visible = danhSach.Count == 0;
        }

        private void XoaLichSuVaThongBao(string thongBao)
        {
            GanLichSu(Array.Empty<PhieuKhamDTO>());
            string script = "alert(" + System.Web.HttpUtility.JavaScriptStringEncode(thongBao, true) + ");";
            ScriptManager.RegisterStartupScript(this, GetType(), "LoiLichSuKham", script, true);
        }

        private void HienThiDonThuoc(RepeaterItem item, LinkButton nut, int maPhieu, int maTaiKhoan)
        {
            DonThuocDTO don = donThuocBLL.LayDonThuocVaChiTietChoBenhNhan(
                maPhieu, maTaiKhoan, out List<ChiTietDonThuocHienThiDTO> chiTiet);

            ((Panel)item.FindControl("pnlDonThuoc")).Visible = true;
            ((Panel)item.FindControl("pnlChuaCoDonThuoc")).Visible = don == null;
            ((Panel)item.FindControl("pnlCoDonThuoc")).Visible = don != null;
            nut.Text = "▲ Thu gọn đơn thuốc";
            if (don == null)
                return;

            ((Label)item.FindControl("lblMaDonThuoc")).Text = "#" + don.MaDonThuoc;
            ((Label)item.FindControl("lblNgayKeDon")).Text = don.NgayKeDon.ToString("dd/MM/yyyy");
            ((Label)item.FindControl("lblGhiChuDonThuoc")).Text = Server.HtmlEncode(
                string.IsNullOrWhiteSpace(don.GhiChu) ? "Không có ghi chú" : don.GhiChu);

            var repeater = (Repeater)item.FindControl("rptChiTietDonThuoc");
            repeater.DataSource = chiTiet;
            repeater.DataBind();
            ((Panel)item.FindControl("pnlChuaCoChiTietThuoc")).Visible = chiTiet.Count == 0;
        }
    }
}
