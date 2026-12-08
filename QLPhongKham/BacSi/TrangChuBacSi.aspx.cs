using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace QLPhongKham.BacSi
{
    public partial class TrangChuBacSi : TrangBacSi
    {
        private ThongKeBacSiBLL thongKeBLL =
            new ThongKeBacSiBLL();

        // ================= PAGE LOAD =================

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                HienThiThongTinBacSi();
                ddlThoiGian.SelectedValue = "Thang";

                TaiDashboard();
            }
        }

        // ================= THÔNG TIN BÁC SĨ =================

        private void HienThiThongTinBacSi()
        {
            lblChaoBacSi.Text =
                HttpUtility.HtmlEncode(HoSoBacSi.HoTen);

            lblNgayHienTai.Text =
                DateTime.Today.ToString(
                    "dddd, dd/MM/yyyy",
                    new CultureInfo("vi-VN"));

        }

        // ================= TẢI DASHBOARD =================

        private void TaiDashboard()
        {
            int maTaiKhoan = TaiKhoanDaXacMinh.MaTaiKhoan;

            lblThongBao.Text = "";

            try
            {
                DateTime tuNgay;
                DateTime denNgay;
                bool theoThang;

                // Xác định khoảng thời gian

                thongKeBLL.XacDinhKhoangThoiGian(
                    ddlThoiGian.SelectedValue,
                    out tuNgay,
                    out denNgay,
                    out theoThang
                );

                lblKhoangThoiGian.Text =
                    "Thời gian thống kê: "
                    + tuNgay.ToString("dd/MM/yyyy")
                    + " - "
                    + denNgay.ToString("dd/MM/yyyy");

                // Lấy thống kê tổng quan

                ThongKeBacSiDTO tk =
                    thongKeBLL.LayThongKeTongQuan(
                        maTaiKhoan,
                        tuNgay,
                        denNgay
                    );

                // Lấy dữ liệu lượt khám

                List<ThongKeLuotKhamDTO> luotKham =
                    thongKeBLL.LayThongKeLuotKham(
                        maTaiKhoan,
                        tuNgay,
                        denNgay,
                        theoThang
                    );

                // Lấy dữ liệu trạng thái lịch hẹn

                List<ThongKeTrangThaiLichHenDTO> trangThai =
                    thongKeBLL.LayThongKeTrangThaiLichHen(
                        maTaiKhoan,
                        tuNgay,
                        denNgay
                    );

                // Hiển thị công việc hôm nay

                lblLichHenHomNay.Text =
                    tk.TongLichHenHomNay.ToString();

                lblChoXacNhan.Text =
                    tk.LichHenChoXacNhanHomNay.ToString();

                lblHoanThanh.Text =
                    tk.LichHenHoanThanhHomNay.ToString();

                lblChuaKeDon.Text =
                    tk.PhieuKhamChuaKeDon.ToString();

                // Hiển thị thống kê hoạt động

                lblLuotKham.Text =
                    tk.TongLuotKham.ToString();

                lblBenhNhan.Text =
                    tk.TongBenhNhan.ToString();

                lblDonThuoc.Text =
                    tk.TongDonThuocHoanTat.ToString();

                lblTyLe.Text =
                    tk.TongLichHen == 0
                    ? "--"
                    : tk.TyLeHoanThanh.ToString("0.#")
                        + "%";

                // Chuyển dữ liệu sang JSON

                var duLieuBieuDo = new
                {
                    VisitLabels = luotKham
                        .Select(x => x.Nhan)
                        .ToArray(),

                    VisitValues = luotKham
                        .Select(x => x.SoLuotKham)
                        .ToArray(),

                    StatusLabels = trangThai
                        .Select(x => x.TrangThai)
                        .ToArray(),

                    StatusValues = trangThai
                        .Select(x => x.SoLuong)
                        .ToArray()
                };

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                hfDashboardData.Value =
                    serializer.Serialize(duLieuBieuDo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Dashboard BacSi: {0}", ex);

                XoaDuLieuDashboard();

                lblThongBao.Text =
                    "Không thể tải dữ liệu thống kê. "
                    + "Vui lòng thử lại.";
            }
        }

        // ================= THAY ĐỔI BỘ LỌC =================

        protected void ddlThoiGian_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            TaiDashboard();
        }

        // ================= XÓA DỮ LIỆU =================

        private void XoaDuLieuDashboard()
        {
            lblLichHenHomNay.Text = "--";
            lblChoXacNhan.Text = "--";
            lblHoanThanh.Text = "--";
            lblChuaKeDon.Text = "--";

            lblLuotKham.Text = "--";
            lblBenhNhan.Text = "--";
            lblDonThuoc.Text = "--";
            lblTyLe.Text = "--";

            hfDashboardData.Value = "";
        }
    }
}
