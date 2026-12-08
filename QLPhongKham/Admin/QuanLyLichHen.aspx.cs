using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QLPhongKham.BLL;
using QLPhongKham.DAL;
using QLPhongKham.Models;
using QLPhongKham.Security;

namespace QLPhongKham.Admin
{
    public partial class QuanLyLichHen : TrangYeuCauDangNhap
    {
        private LichHenBLL lichHenBLL = new LichHenBLL();
        private BenhNhanBLL benhNhanBLL = new BenhNhanBLL();
        private BacSiBLL bacSiBLL = new BacSiBLL();

        // 1. Khởi tạo trang
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachBenhNhan();
                TaiDanhSachBacSi();
                TaiDanhSach();

                btnCapNhat.Visible = false;
            }
        }

        // 2. Tải danh sách bệnh nhân
        private void TaiDanhSachBenhNhan()
        {
            List<BenhNhanDTO> danhSach =
                benhNhanBLL.LayDanhSach();

            ddlBenhNhan.DataSource = danhSach;
            ddlBenhNhan.DataTextField = "HoTen";
            ddlBenhNhan.DataValueField = "MaBenhNhan";
            ddlBenhNhan.DataBind();

            ddlBenhNhan.Items.Insert(
                0,
                new ListItem("-- Chọn bệnh nhân --", "0")
            );
        }

        // 3. Tải danh sách bác sĩ
        private void TaiDanhSachBacSi()
        {
            List<BacSiDTO> danhSach =
                bacSiBLL.LayDanhSach();

            // 1. Danh sách bác sĩ trong form thêm, sửa
            TaiBacSiNhanLich();

            // 2. Danh sách bác sĩ trong bộ lọc
            ddlBacSiLoc.DataSource = danhSach;
            ddlBacSiLoc.DataTextField = "HoTen";
            ddlBacSiLoc.DataValueField = "MaBacSi";
            ddlBacSiLoc.DataBind();
            ddlBacSiLoc.Items.Insert(0, new ListItem("Tất cả bác sĩ", "0"));
            ddlBacSiLoc.SelectedIndex = 0;
        }

        private void TaiBacSiNhanLich()
        {
            ddlBacSi.DataSource = bacSiBLL.LayDanhSachNhanLich();
            ddlBacSi.DataTextField = "HoTen";
            ddlBacSi.DataValueField = "MaBacSi";
            ddlBacSi.DataBind();

            ddlBacSi.Items.Insert(
                0,
                new ListItem("-- Chọn bác sĩ --", "0")
            );

        }
        private List<LichHenDTO> LocLichHen(
            List<LichHenDTO> danhSach)
        {
            // 1. Lọc theo ngày khám
            if (DateTime.TryParseExact(
                txtNgayLoc.Text.Trim(),
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime ngayKham))
            {
                danhSach = danhSach
                    .Where(l => l.NgayKham.Date == ngayKham.Date)
                    .ToList();
            }

            // 2. Lọc theo bác sĩ
            if (int.TryParse(
                ddlBacSiLoc.SelectedValue,
                out int maBacSi) && maBacSi > 0)
            {
                danhSach = danhSach
                    .Where(l => l.MaBacSi == maBacSi)
                    .ToList();
            }

            // 3. Lọc theo trạng thái
            string trangThai = ddlTrangThaiLoc.SelectedValue;

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                danhSach = danhSach
                    .Where(l => l.TrangThai == trangThai)
                    .ToList();
            }

            return danhSach;
        }

        protected void btnXemTatCa_Click(
            object sender,
            EventArgs e)
        {
            // Xóa từ khóa
            txtTimKiem.Text = "";

            // Xóa các điều kiện lọc
            txtNgayLoc.Text = "";
            ddlBacSiLoc.SelectedIndex = 0;
            ddlTrangThaiLoc.SelectedIndex = 0;

            // Quay về trang đầu tiên
            gvLichHen.PageIndex = 0;

            // Tải lại danh sách
            TaiDanhSach();

            lblThongBao.Text = "";
        }
        // 4. Tải danh sách lịch hẹn
        private void TaiDanhSach()
        {
            List<LichHenDTO> danhSach =
                lichHenBLL.LayDanhSach();

            TaiThongKe(danhSach);
            danhSach = LocLichHen(danhSach);

            List<BenhNhanDTO> dsBenhNhan =
                benhNhanBLL.LayDanhSach();

            List<BacSiDTO> dsBacSi =
                bacSiBLL.LayDanhSach();

            string tuKhoa = txtTimKiem.Text.Trim();

            // Tìm kiếm theo tên bệnh nhân hoặc bác sĩ
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                List<int> maBenhNhanTimDuoc = dsBenhNhan
                    .Where(bn =>
                        bn.HoTen != null &&
                        bn.HoTen.IndexOf(
                            tuKhoa,
                            StringComparison.OrdinalIgnoreCase
                        ) >= 0
                    )
                    .Select(bn => bn.MaBenhNhan)
                    .ToList();

                List<int> maBacSiTimDuoc = dsBacSi
                    .Where(bs =>
                        bs.HoTen != null &&
                        bs.HoTen.IndexOf(
                            tuKhoa,
                            StringComparison.OrdinalIgnoreCase
                        ) >= 0
                    )
                    .Select(bs => bs.MaBacSi)
                    .ToList();

                danhSach = danhSach
                    .Where(l =>
                        maBenhNhanTimDuoc.Contains(l.MaBenhNhan) ||
                        maBacSiTimDuoc.Contains(l.MaBacSi)
                    )
                    .ToList();
            }

            // Chuyển mã bệnh nhân và bác sĩ thành tên
            var ketQua = danhSach.Select(l =>
            {
                BenhNhanDTO benhNhan = dsBenhNhan
                    .FirstOrDefault(bn =>
                        bn.MaBenhNhan == l.MaBenhNhan);

                BacSiDTO bacSi = dsBacSi
                    .FirstOrDefault(bs =>
                        bs.MaBacSi == l.MaBacSi);

                return new
                {
                    l.MaLichHen,
                    TenBenhNhan = benhNhan != null
                        ? benhNhan.HoTen
                        : "Không xác định",

                    TenBacSi = bacSi != null
                        ? bacSi.HoTen
                        : "Không xác định",

                    l.NgayKham,
                    l.GioKham,
                    l.LyDoKham,
                    l.TrangThai
                };
            }).ToList();

            gvLichHen.DataSource = ketQua;
            gvLichHen.DataBind();
        }

        // 5. Làm mới form
        private void LamMoiForm()
        {
            hfMaLichHen.Value = "";

            ddlBenhNhan.SelectedIndex = 0;
            TaiBacSiNhanLich();

            txtNgayKham.Text = "";
            txtGioKham.Text = "";
            txtLyDoKham.Text = "";

            
            btnThem.Visible = true;
            btnCapNhat.Visible = false;
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            lblThongBao.Text = "";
        }

        // 6. Kiểm tra và lấy dữ liệu từ form
        private bool LayThongTinForm(out LichHenDTO lich)
        {
            lich = null;

            if (ddlBenhNhan.SelectedValue == "0")
            {
                lblThongBao.Text =
                    "Vui lòng chọn bệnh nhân!";
                return false;
            }

            if (ddlBacSi.SelectedValue == "0")
            {
                lblThongBao.Text =
                    "Vui lòng chọn bác sĩ!";
                return false;
            }

            if (!DateTime.TryParseExact(
                txtNgayKham.Text,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime ngayKham))
            {
                lblThongBao.Text =
                    "Ngày khám không hợp lệ!";
                return false;
            }

            if (!TimeSpan.TryParse(
                txtGioKham.Text,
                out TimeSpan gioKham))
            {
                lblThongBao.Text =
                    "Giờ khám không hợp lệ!";
                return false;
            }

            if (gioKham < TimeSpan.Zero ||
                gioKham >= TimeSpan.FromDays(1))
            {
                lblThongBao.Text =
                    "Giờ khám không hợp lệ!";
                return false;
            }

            

            lich = new LichHenDTO
            {
                MaBenhNhan = Convert.ToInt32(
                    ddlBenhNhan.SelectedValue),

                MaBacSi = Convert.ToInt32(
                    ddlBacSi.SelectedValue),

                NgayKham = ngayKham,

                GioKham = gioKham,

                LyDoKham = txtLyDoKham.Text.Trim(),

                TrangThai = "Chờ xác nhận"
            };

            return true;
        }

        // 7. Thêm lịch hẹn
        protected void btnThem_Click(object sender, EventArgs e)
        {
            LichHenDTO lich;

            if (!LayThongTinForm(out lich))
                return;

            try
            {
                if (lichHenBLL.ThemLichHenChoAdmin(
                    lich,
                    TaiKhoanAdmin.MaTaiKhoan))
                {
                    LamMoiForm();

                    gvLichHen.PageIndex = 0;
                    TaiDanhSach();

                    lblThongBao.Text =
                        "Thêm lịch hẹn thành công!";
                }
                else
                {
                    lblThongBao.Text =
                        "Thêm lịch hẹn thất bại! Vui lòng kiểm tra dữ liệu.";
                }
            }
            catch (UnauthorizedAccessException)
            {
                lblThongBao.Text = "Bạn không còn quyền thêm lịch hẹn.";
            }
            catch (LoiNghiepVuHoSoAdmin ex)
            {
                lblThongBao.Text = Server.HtmlEncode(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi thêm lịch hẹn: {0}", ex.GetType().Name);
                lblThongBao.Text =
                    "Không thể xác nhận kết quả thêm lịch. Vui lòng kiểm tra lại danh sách lịch hẹn.";
            }
        }

        // 8. Cập nhật lịch hẹn
        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(
                hfMaLichHen.Value,
                out int maLichHen))
            {
                lblThongBao.Text =
                    "Vui lòng chọn lịch hẹn cần cập nhật!";
                return;
            }

            LichHenDTO lich;

            if (!LayThongTinForm(out lich))
                return;

            lich.MaLichHen = maLichHen;

            try
            {
                if (lichHenBLL.CapNhatLichHenChoAdmin(
                    lich,
                    TaiKhoanAdmin.MaTaiKhoan))
                {
                    LamMoiForm();
                    TaiDanhSach();

                    lblThongBao.Text =
                        "Cập nhật lịch hẹn thành công!";
                }
                else
                {
                    lblThongBao.Text =
                        "Cập nhật lịch hẹn thất bại!";
                }
            }
            catch (UnauthorizedAccessException)
            {
                lblThongBao.Text = "Bạn không còn quyền cập nhật lịch hẹn.";
            }
            catch (LoiNghiepVuHoSoAdmin ex)
            {
                lblThongBao.Text = Server.HtmlEncode(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi cập nhật lịch hẹn: {0}", ex.GetType().Name);
                lblThongBao.Text =
                    "Không thể xác nhận kết quả cập nhật. Vui lòng kiểm tra lại danh sách lịch hẹn.";
            }
        }

        // 9. Tìm kiếm
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvLichHen.PageIndex = 0;

            TaiDanhSach();

            lblThongBao.Text = "";
        }

        // 10. Phân trang
        protected void gvLichHen_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvLichHen.PageIndex = e.NewPageIndex;

            TaiDanhSach();
        }

        // 11. Sửa và xóa lịch hẹn
        protected void gvLichHen_RowCommand(
    object sender,
    GridViewCommandEventArgs e)
        {
            // 1. Kiểm tra tên thao tác
            if (e.CommandName != "SuaLich" &&
                e.CommandName != "XacNhanLich" &&
                e.CommandName != "HuyLich")
            {
                return;
            }

            // 2. Mã tài khoản đã được lớp cơ sở xác minh
            int maTaiKhoan = TaiKhoanAdmin.MaTaiKhoan;

            // 3. Kiểm tra mã lịch hẹn
            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out int maLichHen) || maLichHen <= 0)
            {
                lblThongBao.Text =
                    "Mã lịch hẹn không hợp lệ!";
                return;
            }

            try
            {
                // ==========================
                // SỬA LỊCH HẸN
                // ==========================
                if (e.CommandName == "SuaLich")
                {
                    LichHenDTO lich = lichHenBLL
                        .LayDanhSach()
                        .FirstOrDefault(l =>
                            l.MaLichHen == maLichHen);

                    if (lich == null)
                    {
                        lblThongBao.Text =
                            "Không tìm thấy lịch hẹn!";
                        return;
                    }

                    if (!CoTheThaoTac(
                        lich.TrangThai,
                        lich.NgayKham,
                        lich.GioKham))
                    {
                        lblThongBao.Text =
                            "Lịch hẹn này không thể chỉnh sửa!";
                        TaiDanhSach();
                        return;
                    }

                    PhieuKhamBLL phieuKhamBLL =
                        new PhieuKhamBLL();

                    if (phieuKhamBLL.KiemTraPhieuKham(maLichHen))
                    {
                        lblThongBao.Text =
                            "Lịch hẹn đã có phiếu khám, không thể sửa!";
                        return;
                    }

                    TaiBacSiNhanLich();
                    string maBacSiCu = lich.MaBacSi.ToString();
                    if (ddlBacSi.Items.FindByValue(maBacSiCu) == null)
                    {
                        var bacSiCu = bacSiBLL.LayTheoMa(lich.MaBacSi);
                        if (bacSiCu != null)
                            ddlBacSi.Items.Add(new ListItem(bacSiCu.HoTen + " (bác sĩ hiện tại)", maBacSiCu));
                    }

                    if (ddlBenhNhan.Items.FindByValue(lich.MaBenhNhan.ToString()) == null ||
                        ddlBacSi.Items.FindByValue(maBacSiCu) == null)
                    {
                        lblThongBao.Text =
                            "Thông tin bệnh nhân hoặc bác sĩ không còn khả dụng!";
                        return;
                    }

                    hfMaLichHen.Value =
                        lich.MaLichHen.ToString();

                    ddlBenhNhan.SelectedValue =
                        lich.MaBenhNhan.ToString();

                    ddlBacSi.SelectedValue =
                        lich.MaBacSi.ToString();

                    txtNgayKham.Text =
                        lich.NgayKham.ToString("yyyy-MM-dd");

                    txtGioKham.Text =
                        lich.GioKham.Ticks % TimeSpan.TicksPerMinute == 0
                            ? lich.GioKham.ToString(@"hh\:mm")
                            : lich.GioKham.ToString("c", System.Globalization.CultureInfo.InvariantCulture);

                    txtLyDoKham.Text = lich.LyDoKham;

                    btnThem.Visible = false;
                    btnCapNhat.Visible = true;

                    lblThongBao.Text =
                        "Đang chỉnh sửa lịch hẹn #" + maLichHen;
                }

                // ==========================
                // XÁC NHẬN LỊCH HẸN
                // ==========================
                else if (e.CommandName == "XacNhanLich")
                {
                    bool ketQua =
                        lichHenBLL.XacNhanLichHenChoAdmin(
                            maLichHen,
                            maTaiKhoan);

                    if (ketQua)
                    {
                        LamMoiForm();
                        TaiDanhSach();

                        lblThongBao.Text =
                            "Xác nhận lịch hẹn thành công!";
                    }
                    else
                    {
                        TaiDanhSach();

                        lblThongBao.Text =
                            "Không thể xác nhận lịch hẹn này!";
                    }
                }

                // ==========================
                // HỦY LỊCH HẸN
                // ==========================
                else if (e.CommandName == "HuyLich")
                {
                    bool ketQua =
                        lichHenBLL.HuyLichHenChoAdmin(
                            maLichHen,
                            maTaiKhoan);

                    if (ketQua)
                    {
                        LamMoiForm();
                        TaiDanhSach();

                        lblThongBao.Text =
                            "Hủy lịch hẹn thành công!";
                    }
                    else
                    {
                        TaiDanhSach();

                        lblThongBao.Text =
                            "Không thể hủy lịch hẹn này!";
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                lblThongBao.Text = "Bạn không còn quyền thực hiện thao tác này.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi thao tác lịch hẹn: {0}", ex.GetType().Name);
                lblThongBao.Text =
                    "Không thể xác nhận kết quả thao tác. Vui lòng kiểm tra lại danh sách lịch hẹn.";
            }
        }
        protected bool CoTheThaoTac(
            object trangThai,
            object ngayKham,
            object gioKham)
        {
            string tt = Convert.ToString(trangThai);

            DateTime thoiGianKham =
                Convert.ToDateTime(ngayKham).Date
                .Add((TimeSpan)gioKham);

            return thoiGianKham > DateTime.Now
                && (tt == "Chờ xác nhận"
                    || tt == "Đã xác nhận");
        }

        protected bool CoTheXacNhan(
            object trangThai,
            object ngayKham,
            object gioKham)
        {
            return Convert.ToString(trangThai)
                == "Chờ xác nhận"
                && CoTheThaoTac(
                    trangThai,
                    ngayKham,
                    gioKham);
        }
        private void TaiThongKe(List<LichHenDTO> danhSach)
        {
            // Tổng số lịch hẹn
            lblTongLichHen.Text =
                danhSach.Count.ToString();

            // Chờ xác nhận
            lblChoXacNhan.Text = danhSach
                .Count(l => l.TrangThai == "Chờ xác nhận")
                .ToString();

            // Đã xác nhận
            lblDaXacNhan.Text = danhSach
                .Count(l => l.TrangThai == "Đã xác nhận")
                .ToString();

            // Đã hoàn thành
            lblDaHoanThanh.Text = danhSach
                .Count(l => l.TrangThai == "Đã hoàn thành")
                .ToString();

            // Đã hủy
            lblDaHuy.Text = danhSach
                .Count(l => l.TrangThai == "Đã hủy")
                .ToString();
        }
    }
}
