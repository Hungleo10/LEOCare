
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.BacSi
{
    public partial class LichHenKham : TrangBacSi
    {
        private readonly LichHenBLL lichHenBLL = new LichHenBLL();
        private bool daXacNhan;
        private bool tuChoiGhi;
        private bool chuaRoKetQuaGhi;
        private string thongBao;

        private int? MaLichDangXem
        {
            get { return ViewState["MaLichDangXem"] as int?; }
            set { ViewState["MaLichDangXem"] = value; }
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!tuChoiGhi)
                TaiDuLieuTruocKhiHienThi();

            if (!string.IsNullOrEmpty(thongBao))
            {
                string noiDung = System.Web.HttpUtility.JavaScriptStringEncode(thongBao, true);
                ScriptManager.RegisterStartupScript(this, GetType(),
                    "ThongBaoLichHen", "alert(" + noiDung + ");", true);
            }

            if (ScriptManager.GetCurrent(this)?.IsInAsyncPostBack == true)
                upLichHenKham.Update();
            base.OnPreRender(e);
        }

        private void TaiDuLieuTruocKhiHienThi()
        {
            try
            {
                var danhSach = lichHenBLL.LayTrangLichHenChoBacSi(
                    TaiKhoanDaXacMinh.MaTaiKhoan, MaLichDangXem, out var chiTiet);
                HienThiLichHen(danhSach);
                if (chiTiet != null)
                    HienThiChiTiet(chiTiet);
                else
                    XoaChiTiet();
            }
            catch (UnauthorizedAccessException)
            {
                BaoLoiDoc("Không tìm thấy lịch hẹn hoặc bạn không còn quyền xem.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi đọc lịch hẹn phía bác sĩ: {0}", ex.GetType().Name);
                BaoLoiDoc("Không thể tải dữ liệu lịch hẹn. Vui lòng thử lại sau.");
            }
        }

        private void HienThiLichHen(List<LichHenDTO> danhSach)
        {
            DateTime homNay = DateTime.Today;

            // Thống kê trên toàn bộ lịch hẹn
            lblTongLichHen.Text = danhSach.Count.ToString();

            lblChoXacNhan.Text = danhSach.Count(
                lich => lich.TrangThai == "Chờ xác nhận"
            ).ToString();

            lblLichHomNay.Text = danhSach.Count(
                lich => lich.NgayKham.Date == homNay
            ).ToString();

            // Lọc theo ngày
            DateTime ngayLoc;

            if (!string.IsNullOrWhiteSpace(txtNgayLoc.Text)
                && DateTime.TryParse(txtNgayLoc.Text, out ngayLoc))
            {
                danhSach = danhSach.Where(
                    lich => lich.NgayKham.Date == ngayLoc.Date
                ).ToList();
            }

            // Lọc theo trạng thái
            string trangThai = ddlTrangThai.SelectedValue;

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                danhSach = danhSach.Where(
                    lich => lich.TrangThai == trangThai
                ).ToList();
            }

            gvLichHen.DataSource = danhSach;
            gvLichHen.DataBind();
        }

        protected void btnLoc_Click(object sender, EventArgs e)
        {
            // Áp dụng bộ lọc trên dữ liệu vừa đọc tại OnPreRender.
        }

        protected void btnXemTatCa_Click(object sender, EventArgs e)
        {
            txtNgayLoc.Text = "";
            ddlTrangThai.SelectedIndex = 0;
        }


        protected void btnChiTiet_Click(object sender, EventArgs e)
        {
            // 2. Lấy mã lịch hẹn từ nút được nhấn
            Button btn = sender as Button;

            if (btn == null)
                return;

            int maLichHen;

            if (!int.TryParse(btn.CommandArgument, out maLichHen)
                || maLichHen <= 0)
            {
                XoaChiTiet();
                thongBao = "Mã lịch hẹn không hợp lệ.";
                return;
            }

            MaLichDangXem = maLichHen;
        }

        private void HienThiChiTiet(LichHenDTO lich)
        {
            // 4. Hiển thị thông tin lên popup
            lblCTMaLichHen.Text = lich.MaLichHen.ToString();

            lblCTBenhNhan.Text =
                Server.HtmlEncode(lich.TenBenhNhan ?? "");

            lblCTNgayKham.Text =
                lich.NgayKham.ToString("dd/MM/yyyy");

            lblCTGioKham.Text =
                lich.GioKham.ToString(@"hh\:mm");

            lblCTLyDo.Text = Server.HtmlEncode(
                string.IsNullOrWhiteSpace(lich.LyDoKham)
                    ? "Không có"
                    : lich.LyDoKham
            );

            lblCTTrangThai.Text =
                Server.HtmlEncode(lich.TrangThai ?? "");


            // Lưu mã lịch hẹn đang xem
            hdnMaLichHen.Value = lich.MaLichHen.ToString();

            // Chỉ cho xác nhận lịch chưa được xác nhận
            // và có thời gian khám trong tương lai
            DateTime thoiGianKham =
                lich.NgayKham.Date.Add(lich.GioKham);

            btnXacNhanLichHen.Visible =
                lich.TrangThai == "Chờ xác nhận"
                && thoiGianKham > DateTime.Now;

            // Mở popup chi tiết
            pnlChiTiet.Visible = true;
        }


        protected void btnDongChiTiet_Click(object sender, EventArgs e)
        {
            XoaChiTiet();
        }

        protected void btnXacNhanLichHen_Click(object sender, EventArgs e)
        {
            // 2. Lấy mã lịch hẹn đang chọn
            int maLichHen;

            if (!int.TryParse(hdnMaLichHen.Value, out maLichHen)
                || maLichHen <= 0 || maLichHen != MaLichDangXem)
            {
                XoaChiTiet();
                thongBao = "Vui lòng chọn lại lịch hẹn cần xác nhận.";
                return;
            }

            XoaChiTiet();

            try
            {
                daXacNhan = lichHenBLL.XacNhanLichHenCuaBacSi(
                    maLichHen, TaiKhoanDaXacMinh.MaTaiKhoan);
                thongBao = daXacNhan
                    ? "Xác nhận lịch hẹn thành công!"
                    : "Không thể xác nhận lịch hẹn. Lịch có thể đã thay đổi trạng thái hoặc quá thời gian khám.";
            }
            catch (UnauthorizedAccessException)
            {
                tuChoiGhi = true;
                XoaDuLieuLichHen();
                thongBao = "Không tìm thấy lịch hẹn hoặc bạn không có quyền xác nhận.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi xác nhận lịch hẹn: {0}", ex.GetType().Name);
                chuaRoKetQuaGhi = true;
                thongBao = "Không thể xác nhận kết quả thao tác. Vui lòng kiểm tra lại danh sách lịch hẹn.";
            }
        }

        private void XoaChiTiet()
        {
            MaLichDangXem = null;
            hdnMaLichHen.Value = "";
            pnlChiTiet.Visible = false;
            btnXacNhanLichHen.Visible = false;
            lblCTMaLichHen.Text = lblCTBenhNhan.Text = lblCTNgayKham.Text = "";
            lblCTGioKham.Text = lblCTLyDo.Text = lblCTTrangThai.Text = "";
        }

        private void XoaDuLieuLichHen()
        {
            XoaChiTiet();
            lblTongLichHen.Text = lblChoXacNhan.Text = lblLichHomNay.Text = "";
            gvLichHen.DataSource = null;
            gvLichHen.DataBind();
        }

        private void BaoLoiDoc(string loiDoc)
        {
            XoaDuLieuLichHen();
            if (daXacNhan)
                thongBao = "Đã xác nhận lịch hẹn nhưng chưa tải lại được dữ liệu. Không cần xác nhận lần nữa.";
            else if (!chuaRoKetQuaGhi)
                thongBao = loiDoc;
        }
    }
}
