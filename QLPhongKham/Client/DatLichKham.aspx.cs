using QLPhongKham.BLL;
using QLPhongKham.DAL;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public partial class DatLichKham : TrangBenhNhan
    {
        private ChuyenKhoaBLL chuyenKhoaBLL =
            new ChuyenKhoaBLL();
        private BacSiBLL bacSiBLL = new BacSiBLL();

        private LichHenBLL lichHenBLL = new LichHenBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiChuyenKhoa();
                TuDongChonBacSiTuUrl();
            }
        }

        // Lấy danh sách chuyên khoa từ SQL Server
        private void HienThiChuyenKhoa()
        {
            ddlChuyenKhoa.DataSource =
                chuyenKhoaBLL.LayDanhSach();

            ddlChuyenKhoa.DataTextField = "TenChuyenKhoa";
            ddlChuyenKhoa.DataValueField = "MaChuyenKhoa";

            ddlChuyenKhoa.DataBind();

            // Thêm lựa chọn mặc định
            ddlChuyenKhoa.Items.Insert(
                0,
                new ListItem("-- Chọn chuyên khoa --", "")
            );
        }
        private void TuDongChonBacSiTuUrl()
        {
            // 1. Lấy mã bác sĩ từ URL
            int maBacSi;

            if (!int.TryParse(
                Request.QueryString["MaBacSi"],
                out maBacSi) || maBacSi <= 0)
            {
                return;
            }

            // 2. Tìm bác sĩ trong danh sách
            var bacSi = bacSiBLL.LayTheoMa(maBacSi);

            if (bacSi == null)
            {
                return;
            }

            // 3. Tự động chọn chuyên khoa
            string maChuyenKhoa = bacSi.MaChuyenKhoa.ToString();

            if (ddlChuyenKhoa.Items.FindByValue(maChuyenKhoa) == null)
            {
                return;
            }

            ddlChuyenKhoa.SelectedValue = maChuyenKhoa;

            // 4. Tải danh sách bác sĩ theo chuyên khoa
            ddlChuyenKhoa_SelectedIndexChanged(
                ddlChuyenKhoa,
                EventArgs.Empty
            );

            // 5. Tự động chọn đúng bác sĩ
            string maBacSiChuoi = maBacSi.ToString();

            if (ddlBacSi.Items.FindByValue(maBacSiChuoi) != null)
            {
                ddlBacSi.SelectedValue = maBacSiChuoi;
            }
            else
                HienThiThongBao("Bác sĩ hiện không thể nhận lịch. Vui lòng chọn bác sĩ khác.");
        }

        protected void ddlChuyenKhoa_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ddlGioKham.Items.Clear();
            ddlGioKham.Items.Add(
                new ListItem("-- Chọn bác sĩ và ngày khám --", "")
            );
            // Xóa danh sách bác sĩ cũ
            ddlBacSi.Items.Clear();

            ddlBacSi.Items.Add(
                new ListItem("-- Chọn bác sĩ --", "")
            );

            // Kiểm tra mã chuyên khoa
            int maChuyenKhoa;

            if (!int.TryParse(
                ddlChuyenKhoa.SelectedValue,
                out maChuyenKhoa))
            {
                return;
            }

            // Lấy bác sĩ thuộc chuyên khoa đã chọn
            ddlBacSi.DataSource =
                bacSiBLL.LayTheoChuyenKhoa(maChuyenKhoa, chiNhanLich: true);

            ddlBacSi.DataTextField = "HoTen";
            ddlBacSi.DataValueField = "MaBacSi";

            ddlBacSi.DataBind();

            // Thêm lựa chọn mặc định
            ddlBacSi.Items.Insert(
                0,
                new ListItem("-- Chọn bác sĩ --", "")
            );
        }
        protected void ddlBacSi_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            HienThiGioKham();
        }

        protected void txtNgayKham_TextChanged(
            object sender, EventArgs e)
        {
            HienThiGioKham();
        }


        private void HienThiGioKham()
        {
            // Xóa danh sách giờ khám cũ
            ddlGioKham.Items.Clear();
            ddlGioKham.Items.Add(
                new ListItem("-- Chọn bác sĩ và ngày khám --", "")
            );

            int maBacSi;
            DateTime ngayKham;

            // Kiểm tra bác sĩ đã được chọn chưa
            if (!int.TryParse(ddlBacSi.SelectedValue, out maBacSi))
            {
                return;
            }

            // Kiểm tra ngày khám hợp lệ
            if (!DateTime.TryParseExact(
                txtNgayKham.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out ngayKham))
            {
                return;
            }

            // Gọi BLL lấy các giờ còn trống
            LichLamViecBLL lichLamViecBLL = new LichLamViecBLL();

            var danhSachGio = lichLamViecBLL.LayGioKhamConTrong(
                maBacSi,
                ngayKham,
                HoSoBenhNhan.MaBenhNhan
            );

            // Không có giờ khám phù hợp
            if (danhSachGio.Count == 0)
            {
                ddlGioKham.Items.Clear();
                ddlGioKham.Items.Add(
                    new ListItem("-- Không có giờ khám còn trống --", "")
                );

                return;
            }

            // Hiển thị các giờ khám còn trống
            ddlGioKham.Items.Clear();
            ddlGioKham.Items.Add(
                new ListItem("-- Chọn giờ khám --", "")
            );

            foreach (TimeSpan gio in danhSachGio)
            {
                string gioHienThi = gio.Ticks % TimeSpan.TicksPerMinute == 0
                    ? gio.ToString(@"hh\:mm")
                    : gio.ToString("c", CultureInfo.InvariantCulture);

                ddlGioKham.Items.Add(
                    new ListItem(gioHienThi, gioHienThi)
                );
            }
        }
        protected void btnDatLich_Click(object sender, EventArgs e)
        {
            // 2. Kiểm tra bác sĩ
            int maBacSi;

            if (!int.TryParse(ddlBacSi.SelectedValue, out maBacSi)
                || maBacSi <= 0)
            {
                HienThiThongBao("Vui lòng chọn bác sĩ.");
                return;
            }

            // 3. Kiểm tra ngày khám
            DateTime ngayKham;

            if (!DateTime.TryParseExact(
                txtNgayKham.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out ngayKham))
            {
                HienThiThongBao("Vui lòng chọn ngày khám hợp lệ.");
                return;
            }

            // 4. Kiểm tra giờ khám
            TimeSpan gioKham;

            if (!TimeSpan.TryParseExact(
                ddlGioKham.SelectedValue,
                new[] { @"hh\:mm", "c" },
                CultureInfo.InvariantCulture,
                out gioKham))
            {
                HienThiThongBao("Vui lòng chọn giờ khám.");
                return;
            }

            // 5. Lấy lý do khám
            string lyDoKham = txtLyDoKham.Text.Trim();

            // 6. Gọi BLL để đặt lịch
            try
            {
                bool ketQua = lichHenBLL.DatLichKhamChoBenhNhan(
                    TaiKhoanDaXacMinh.MaTaiKhoan,
                    maBacSi,
                    ngayKham,
                    gioKham,
                    lyDoKham
                );

                if (ketQua)
                {
                    HienThiThongBao(
                        "Đặt lịch khám thành công! Vui lòng chờ xác nhận."
                    );

                    // Làm mới danh sách giờ còn trống
                    HienThiGioKham();
                }
                else
                {
                    HienThiThongBao(
                        "Không thể đặt lịch. Giờ khám có thể đã được đặt hoặc thông tin chưa hợp lệ."
                    );

                    HienThiGioKham();
                }
            }
            catch (UnauthorizedAccessException)
            {
                HienThiThongBao("Bạn không còn quyền đặt lịch khám.");
            }
            catch (LoiNghiepVuHoSoAdmin ex)
            {
                try
                {
                    HienThiGioKham();
                }
                catch (Exception loiTaiGio)
                {
                    System.Diagnostics.Trace.TraceError("Lỗi tải lại giờ khám: {0}", loiTaiGio.GetType().Name);
                }
                HienThiThongBao(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi đặt lịch khám: {0}", ex.GetType().Name);
                HienThiThongBao(
                    "Không thể xác nhận kết quả đặt lịch. Vui lòng kiểm tra lại lịch hẹn của bạn."
                );
            }
        }

        private void HienThiThongBao(string noiDung)
        {
            string thongBao =
                HttpUtility.JavaScriptStringEncode(noiDung);

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "ThongBaoDatLich",
                "alert('" + thongBao + "');",
                true
            );
        }

    }
}
