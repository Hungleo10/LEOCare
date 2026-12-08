using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public partial class LichHenCuaToi : TrangBenhNhan
    {
        private LichHenBLL lichHenBLL = new LichHenBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiDanhSach();
            }
        }

        private void HienThiDanhSach()
        {
            try
            {
                List<LichHenDTO> danhSach =
                    lichHenBLL.LayTheoMaTaiKhoan(TaiKhoanDaXacMinh.MaTaiKhoan);


                // Lấy trạng thái đang được chọn
                string trangThai = ddlTrangThai.SelectedValue;

                // Mặc định hiển thị tất cả lịch hẹn
                List<LichHenDTO> danhSachLoc = danhSach;

                // Nếu chọn trạng thái cụ thể thì lọc
                if (trangThai != "TatCa")
                {
                    danhSachLoc = danhSach
                        .Where(x => x.TrangThai == trangThai)
                        .ToList();
                }

                // Hiển thị danh sách sau khi lọc
                gvLichHen.DataSource = danhSachLoc;
                gvLichHen.DataBind();


                lblTongLichHen.Text =
                    danhSach.Count.ToString();

                lblChoXacNhan.Text =
                    danhSach.Count(x =>
                        x.TrangThai == "Chờ xác nhận").ToString();

                lblDaHoanThanh.Text =
                    danhSach.Count(x =>
                        x.TrangThai == "Đã hoàn thành").ToString();

                pnlThongBao.Visible = false;
            }
            catch (Exception)
            {
                pnlThongBao.Visible = true;
                lblThongBao.Text =
                    "Không thể tải danh sách lịch hẹn. Vui lòng thử lại.";

                gvLichHen.DataSource = new List<LichHenDTO>();
                gvLichHen.DataBind();
            }
        }

        public string LayCssTrangThai(object trangThai)
        {
            string giaTri = Convert.ToString(trangThai);

            switch (giaTri)
            {
                case "Chờ xác nhận":
                    return "status-pending";

                case "Đã xác nhận":
                    return "status-confirmed";

                case "Đã hoàn thành":
                    return "status-completed";

                case "Đã hủy":
                    return "status-cancelled";

                default:
                    return "";
            }
        }
        protected void ddlTrangThai_SelectedIndexChanged(
                 object sender, EventArgs e)
        {
            HienThiDanhSach();
        }


        protected void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;

            int maLichHen;

            if (btn == null ||
                !int.TryParse(btn.CommandArgument, out maLichHen))
            {
                pnlChiTiet.Visible = false;
                return;
            }

            try
            {
                LichHenDTO lich =
                    lichHenBLL.LayChiTietCuaBenhNhan(
                        maLichHen, TaiKhoanDaXacMinh.MaTaiKhoan);

                if (lich == null)
                {
                    pnlChiTiet.Visible = false;
                    pnlThongBao.Visible = true;
                    lblThongBao.Text =
                        "Không tìm thấy lịch hẹn hoặc bạn không có quyền xem.";
                    return;
                }

                lblCTMaLichHen.Text = lich.MaLichHen.ToString();

                lblCTBenhNhan.Text =
                    HttpUtility.HtmlEncode(lich.TenBenhNhan);

                lblCTBacSi.Text =
                    HttpUtility.HtmlEncode(lich.TenBacSi);

                lblCTNgayKham.Text =
                    lich.NgayKham.ToString("dd/MM/yyyy");

                lblCTGioKham.Text =
                    lich.GioKham.ToString(@"hh\:mm");

                lblCTTrangThai.Text =
                    HttpUtility.HtmlEncode(lich.TrangThai);

                lblCTLyDoKham.Text =
                    string.IsNullOrWhiteSpace(lich.LyDoKham)
                        ? "Không có"
                        : HttpUtility.HtmlEncode(lich.LyDoKham);

                pnlThongBao.Visible = false;
                pnlChiTiet.Visible = true;
            }
            catch (Exception)
            {
                pnlChiTiet.Visible = false;
                pnlThongBao.Visible = true;
                lblThongBao.Text =
                    "Không thể tải chi tiết lịch hẹn. Vui lòng thử lại.";
            }
        }

        protected void btnDongChiTiet_Click(object sender, EventArgs e)
        {
            pnlChiTiet.Visible = false;
        }

        protected bool DuocHuyLich(
            object trangThai,
            object ngayKham,
            object gioKham)
        {
            string trangThaiHienTai = Convert.ToString(trangThai);

            // Chỉ cho phép trạng thái chờ hoặc đã xác nhận
            if (trangThaiHienTai != "Chờ xác nhận" &&
                trangThaiHienTai != "Đã xác nhận")
            {
                return false;
            }

            DateTime ngay = Convert.ToDateTime(ngayKham);
            TimeSpan gio = (TimeSpan)gioKham;

            DateTime thoiGianKham = ngay.Date.Add(gio);

            // Chỉ hiển thị nút khi chưa đến giờ khám
            return thoiGianKham > DateTime.Now;
        }


        protected void btnHuyLich_Click(object sender, EventArgs e)
        {
            // 2. Lấy mã lịch hẹn từ nút Hủy
            LinkButton btn = sender as LinkButton;
            int maLichHen;

            if (btn == null ||
                !int.TryParse(btn.CommandArgument, out maLichHen) ||
                maLichHen <= 0)
            {
                pnlThongBao.Visible = true;
                pnlThongBao.CssClass = "appointment-alert alert-error";

                lblThongBao.Text =
                    "<i class='fa-solid fa-circle-exclamation'></i>" +
                    "Mã lịch hẹn không hợp lệ.";

                updThongBao.Update();
                return;
            }

            try
            {
                // 4. Gọi BLL để hủy lịch hẹn
                bool thanhCong =
                    lichHenBLL.HuyLichHenCuaBenhNhan(
                        maLichHen,
                        TaiKhoanDaXacMinh.MaTaiKhoan
                    );

                // 5. Tải lại danh sách và tính lại thống kê
                HienThiDanhSach();

                // 6. Cập nhật 3 ô thống kê bằng AJAX
                updThongKe.Update();

                // 7. Đóng khung chi tiết cũ
                pnlChiTiet.Visible = false;

                // 8. Hiển thị thông báo kết quả
                pnlThongBao.Visible = true;


                if (thanhCong)
                {
                    pnlThongBao.CssClass =
                        "appointment-alert alert-success";

                    lblThongBao.Text =
                        "<i class='fa-solid fa-circle-check'></i>" +
                        "Hủy lịch hẹn thành công!";
                }
                else
                {
                    pnlThongBao.CssClass =
                        "appointment-alert alert-error";

                    lblThongBao.Text =
                        "<i class='fa-solid fa-circle-exclamation'></i>" +
                        "Không thể hủy lịch hẹn. " +
                        "Lịch có thể đã đến giờ khám hoặc đã thay đổi trạng thái.";
                }

            }
            catch (UnauthorizedAccessException)
            {
                pnlChiTiet.Visible = false;
                pnlThongBao.Visible = true;
                pnlThongBao.CssClass = "appointment-alert alert-error";
                lblThongBao.Text = "<i class='fa-solid fa-circle-exclamation'></i>" +
                    "Không tìm thấy lịch hẹn hoặc bạn không có quyền hủy.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi hủy lịch hẹn: {0}", ex.GetType().Name);
                pnlThongBao.Visible = true;

                pnlThongBao.CssClass =
                    "appointment-alert alert-error";

                lblThongBao.Text =
                    "<i class='fa-solid fa-circle-exclamation'></i>" +
                    "Không thể xác nhận kết quả hủy lịch. Vui lòng kiểm tra lại danh sách lịch hẹn.";
            }

            // 9. Cập nhật thông báo bằng AJAX
            updThongBao.Update();
        }


    }
}
