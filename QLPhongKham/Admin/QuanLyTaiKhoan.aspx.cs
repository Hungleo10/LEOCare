using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;

namespace QLPhongKham.Admin
{
    public partial class QuanLyTaiKhoan : TrangYeuCauDangNhap
    {
        private TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();

        private string VaiTroDangChon
        {
            get
            {
                return ViewState["VaiTroDangChon"] as string
                    ?? "BacSi";
            }
            set
            {
                ViewState["VaiTroDangChon"] = value;
            }
        }

        private void CapNhatTab()
        {
            btnTabAdmin.CssClass =
                "account-tab" +
                (VaiTroDangChon == "Admin" ? " active" : "");

            btnTabBacSi.CssClass =
                "account-tab" +
                (VaiTroDangChon == "BacSi" ? " active" : "");

            btnTabBenhNhan.CssClass =
                "account-tab" +
                (VaiTroDangChon == "BenhNhan" ? " active" : "");
        }

        protected void btnTabAdmin_Click(object sender, EventArgs e)
        {
            ChuyenTab("Admin");
        }

        protected void btnTabBacSi_Click(object sender, EventArgs e)
        {
            ChuyenTab("BacSi");
        }

        protected void btnTabBenhNhan_Click(object sender, EventArgs e)
        {
            ChuyenTab("BenhNhan");
        }


        private void ChuyenTab(string vaiTro)
        {
            VaiTroDangChon = vaiTro;
            txtTimKiem.Text = "";
            lblThongBaoDanhSach.Text = "";

            CapNhatFormTheoTab();
            HienThiDanhSach();
        }



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiDanhSach();
                CapNhatFormTheoTab();
            }
        }

        // 1. Hiển thị danh sách tài khoản

        private void HienThiDanhSach()
        {
            List<TaiKhoanDTO> tatCa =
                taiKhoanBLL.LayDanhSach();

            List<TaiKhoanDTO> danhSach =
                tatCa.Where(tk =>
                    tk.VaiTro == VaiTroDangChon)
                .ToList();

            string tuKhoa = txtTimKiem.Text.Trim();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach.Where(tk =>
                    tk.TenDangNhap != null &&
                    tk.TenDangNhap.IndexOf(
                        tuKhoa,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
            }

            gvTaiKhoan.DataSource = danhSach;
            gvTaiKhoan.DataBind();

            // Thống kê theo tab đang chọn
            CapNhatThongKe(danhSach);

            CapNhatTab();
        }


        // 2. Cập nhật thống kê
        private void CapNhatThongKe(List<TaiKhoanDTO> danhSach)
        {
            int tongTaiKhoan = danhSach.Count;
            int dangHoatDong = 0;
            int daKhoa = 0;

            foreach (TaiKhoanDTO tk in danhSach)
            {
                if (tk.TrangThai)
                {
                    dangHoatDong++;
                }
                else
                {
                    daKhoa++;
                }
            }

            lblTongTaiKhoan.Text = tongTaiKhoan.ToString();
            lblDangHoatDong.Text = dangHoatDong.ToString();
            lblDaKhoa.Text = daKhoa.ToString();
        }

        // 3. Thêm tài khoản
        protected void btnThem_Click(object sender, EventArgs e)
        {
            bool laBacSi = VaiTroDangChon == "BacSi";
            if (!laBacSi && VaiTroDangChon != "BenhNhan")
                return;

            string loaiHoSo = laBacSi ? "bác sĩ" : "bệnh nhân";
            DropDownList danhSachHoSo = laBacSi ? ddlBacSi : ddlBenhNhan;
            if (!int.TryParse(danhSachHoSo.SelectedValue, out int maHoSo) || maHoSo <= 0)
            {
                lblThongBaoThem.Text = "Vui lòng chọn " + loaiHoSo + " cần cấp tài khoản!";
                lblThongBaoThem.ForeColor = System.Drawing.Color.Red;
                return;
            }

            int maAdmin = TaiKhoanAdmin.MaTaiKhoan;
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            bool? ketQua = ThucHienGhiTaiKhoan(
                () => laBacSi
                    ? taiKhoanBLL.CapTaiKhoanBacSiChoAdmin(maAdmin, maHoSo, tenDangNhap, matKhau)
                    : taiKhoanBLL.CapTaiKhoanBenhNhanChoAdmin(maAdmin, maHoSo, tenDangNhap, matKhau),
                lblThongBaoThem);

            if (ketQua == true)
            {
                lblThongBaoThem.Text = "Cấp tài khoản " + loaiHoSo + " thành công!";
                lblThongBaoThem.ForeColor =
                    System.Drawing.Color.Green;

                txtTenDangNhap.Text = "";
                txtMatKhau.Text = "";

                TaiLaiDanhSachSauThaoTac(lblThongBaoThem, taiHoSo: true);
            }
            else if (ketQua == false)
            {
                lblThongBaoThem.Text = laBacSi
                    ? "Không thể cấp tài khoản. Vui lòng kiểm tra thông tin!"
                    : "Không thể cấp tài khoản. Kiểm tra hồ sơ, tên đăng nhập và mật khẩu.";

                lblThongBaoThem.ForeColor =
                    System.Drawing.Color.Red;
            }
        }

        // 4. Tìm kiếm tài khoản
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            HienThiDanhSach();
        }

        // 5. Làm mới danh sách
        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            lblThongBaoDanhSach.Text = "";

            if (VaiTroDangChon == "BenhNhan")
                TaiDanhSachBenhNhanChuaCoTaiKhoan();
            HienThiDanhSach();
        }

        // 6. Khóa hoặc mở khóa tài khoản
        protected void gvTaiKhoan_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {

            if (e.CommandName == "SuaTaiKhoan")
            {
                int maTaiKhoan;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out maTaiKhoan))
                {
                    return;
                }

                TaiKhoanDTO taiKhoan = taiKhoanBLL.LayDanhSach()
                    .FirstOrDefault(tk =>
                        tk.MaTaiKhoan == maTaiKhoan &&
                        (tk.VaiTro == "BacSi" || tk.VaiTro == "BenhNhan"));

                if (taiKhoan == null)
                {
                    lblThongBaoDanhSach.Text =
                        "Không tìm thấy tài khoản cần sửa!";
                    return;
                }

                hfMaTaiKhoanSua.Value = taiKhoan.MaTaiKhoan.ToString();
                txtTenDangNhapSua.Text = taiKhoan.TenDangNhap;
                txtMatKhauSua.Text = "";
                lblThongBaoSua.Text = "";

                pnlSuaTaiKhoan.Visible = true;

                return;
            }


            if (e.CommandName == "XoaTaiKhoan")
            {
                int maTaiKhoan;

                if (!int.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out maTaiKhoan))
                {
                    return;
                }

                bool? ketQuaXoa = ThucHienGhiTaiKhoan(
                    () => taiKhoanBLL.XoaTaiKhoanChoAdmin(
                        TaiKhoanAdmin.MaTaiKhoan, maTaiKhoan),
                    lblThongBaoDanhSach);

                if (!ketQuaXoa.HasValue)
                    return;

                if (ketQuaXoa.Value)
                {
                    lblThongBaoDanhSach.Text =
                        "Đã xóa vĩnh viễn tài khoản thành công!";

                    lblThongBaoDanhSach.ForeColor =
                        System.Drawing.Color.Green;
                }
                else
                {
                    lblThongBaoDanhSach.Text =
                        "Không thể xóa tài khoản này!";

                    lblThongBaoDanhSach.ForeColor =
                        System.Drawing.Color.Red;
                }

                TaiLaiDanhSachSauThaoTac(lblThongBaoDanhSach,
                    taiHoSo: ketQuaXoa.Value && VaiTroDangChon == "BenhNhan");
                return;
            }

            if (e.CommandName == "DoiTrangThai")
            {
                int maTaiKhoan;

                if (!int.TryParse(
                    e.CommandArgument.ToString(),
                    out maTaiKhoan))
                {
                    return;
                }

                bool? ketQua = ThucHienGhiTaiKhoan(
                    () =>
                    {
                        TaiKhoanDTO tkCanSua = taiKhoanBLL.LayDanhSach()
                            .FirstOrDefault(tk => tk.MaTaiKhoan == maTaiKhoan);
                        return tkCanSua != null && taiKhoanBLL.CapNhatTrangThaiChoAdmin(
                            TaiKhoanAdmin.MaTaiKhoan, maTaiKhoan, !tkCanSua.TrangThai);
                    },
                    lblThongBaoDanhSach);

                if (!ketQua.HasValue)
                    return;

                if (ketQua.Value)
                {
                    lblThongBaoDanhSach.Text =
                        "Cập nhật trạng thái tài khoản thành công!";

                    lblThongBaoDanhSach.ForeColor =
                        System.Drawing.Color.Green;
                }
                else
                {
                    lblThongBaoDanhSach.Text =
                        "Không thể thay đổi trạng thái tài khoản này!";

                    lblThongBaoDanhSach.ForeColor =
                        System.Drawing.Color.Red;
                }

                // Cập nhật lại giao diện
                // Giữ nguyên tab và bộ lọc sau khi đổi trạng thái
                TaiLaiDanhSachSauThaoTac(lblThongBaoDanhSach);
            }
        }

        private void TaiDanhSachBacSiChuaCoTaiKhoan()
        {
            BacSiBLL bacSiBLL = new BacSiBLL();

            List<BacSiDTO> danhSach =
                bacSiBLL.LayDanhSach();

            ddlBacSi.Items.Clear();

            ddlBacSi.Items.Add(
                new ListItem(
                    "-- Chọn bác sĩ --", ""));

            foreach (BacSiDTO bs in danhSach)
            {
                if (!bs.MaTaiKhoan.HasValue)
                {
                    ddlBacSi.Items.Add(
                        new ListItem(
                            bs.HoTen + " (Mã BS: " + bs.MaBacSi + ")",
                            bs.MaBacSi.ToString()));
                }
            }
        }


        private void TaiDanhSachBenhNhanChuaCoTaiKhoan()
        {
            var danhSach = new BenhNhanBLL().LayDanhSach();
            string maDangChon = ddlBenhNhan.SelectedValue;
            ddlBenhNhan.Items.Clear();
            ddlBenhNhan.Items.Add(new ListItem("-- Chọn bệnh nhân --", ""));

            foreach (var bn in danhSach)
            {
                if (bn.MaBenhNhan > 0 && !bn.MaTaiKhoan.HasValue)
                    ddlBenhNhan.Items.Add(new ListItem(
                        bn.HoTen + " (Mã BN: " + bn.MaBenhNhan + ")", bn.MaBenhNhan.ToString()));
            }

            if (ddlBenhNhan.Items.FindByValue(maDangChon) != null)
                ddlBenhNhan.SelectedValue = maDangChon;
        }

        private void CapNhatFormTheoTab()
        {
            bool laBacSi = VaiTroDangChon == "BacSi";
            bool laBenhNhan = VaiTroDangChon == "BenhNhan";

            pnlChonBacSi.Visible = laBacSi;
            pnlChonBenhNhan.Visible = laBenhNhan;

            pnlTaoTaiKhoan.Visible = laBacSi || laBenhNhan;

            if (laBacSi)
                TaiDanhSachBacSiChuaCoTaiKhoan();
            else if (laBenhNhan)
                TaiDanhSachBenhNhanChuaCoTaiKhoan();
        }

        protected void btnHuySua_Click(object sender, EventArgs e)
        {
            pnlSuaTaiKhoan.Visible = false;
            hfMaTaiKhoanSua.Value = "";
            lblThongBaoSua.Text = "";
        }


        protected void btnLuuSua_Click(object sender, EventArgs e)
        {
            int maTaiKhoan;

            if (!int.TryParse(hfMaTaiKhoanSua.Value, out maTaiKhoan))
            {
                lblThongBaoSua.Text = "Tài khoản không hợp lệ!";
                lblThongBaoSua.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string tenDangNhap = txtTenDangNhapSua.Text.Trim();
            string matKhauMoi = txtMatKhauSua.Text;

            bool? ketQua = ThucHienGhiTaiKhoan(
                () => taiKhoanBLL.CapNhatThongTinTaiKhoanChoAdmin(
                    TaiKhoanAdmin.MaTaiKhoan, maTaiKhoan, tenDangNhap, matKhauMoi),
                lblThongBaoSua);

            if (ketQua == true)
            {
                pnlSuaTaiKhoan.Visible = false;
                hfMaTaiKhoanSua.Value = "";
                txtMatKhauSua.Text = "";

                lblThongBaoDanhSach.Text =
                    "Cập nhật tài khoản thành công!";
                lblThongBaoDanhSach.ForeColor =
                    System.Drawing.Color.Green;

                TaiLaiDanhSachSauThaoTac(lblThongBaoDanhSach);
            }
            else if (ketQua == false)
            {
                lblThongBaoSua.Text =
                    "Cập nhật thất bại! Kiểm tra tên đăng nhập hoặc mật khẩu mới (ít nhất 8 ký tự).";
                lblThongBaoSua.ForeColor =
                    System.Drawing.Color.Red;

                pnlSuaTaiKhoan.Visible = true;
            }
        }
        private static bool? ThucHienGhiTaiKhoan(Func<bool> ghi, Label thongBao)
        {
            try
            {
                return ghi();
            }
            catch (UnauthorizedAccessException)
            {
                thongBao.Text = "Bạn không còn quyền thực hiện thao tác này.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi khi ghi thông tin quản lý tài khoản: {0}", ex.GetType().Name);
                thongBao.Text = "Không thể xác nhận kết quả thao tác. Vui lòng kiểm tra lại danh sách tài khoản.";
            }

            thongBao.ForeColor = System.Drawing.Color.Red;
            return null;
        }

        private void TaiLaiDanhSachSauThaoTac(Label thongBao, bool taiHoSo = false)
        {
            try
            {
                if (taiHoSo)
                    CapNhatFormTheoTab();

                HienThiDanhSach();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi khi tải lại danh sách quản lý tài khoản: {0}", ex.GetType().Name);
                thongBao.Text += " Chưa thể tải lại danh sách.";
            }
        }
    }
}
