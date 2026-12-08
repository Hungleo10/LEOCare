using QLPhongKham.BLL;
using QLPhongKham.DAL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Admin
{
    public partial class QuanLyBenhNhan : TrangYeuCauDangNhap
    {
        private BenhNhanBLL bll = new BenhNhanBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                gvBenhNhan.PageSize = 10;
                TaiDanhSach();
            }
        }

        private void TaiDanhSach()
        {
            List<BenhNhanDTO> danhSach = bll.LayDanhSach();

            lblTongBenhNhan.Text = danhSach.Count.ToString();

            string tuKhoa = txtTimKiem.Text.Trim();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach.Where(bn =>
                    bn.MaBenhNhan.ToString().Contains(tuKhoa) ||
                    (bn.HoTen ?? "").IndexOf(
                        tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (bn.SoDienThoai ?? "").Contains(tuKhoa) ||
                    (bn.Email ?? "").IndexOf(
                        tuKhoa, StringComparison.OrdinalIgnoreCase) >= 0
                ).ToList();
            }

            lblKetQua.Text = danhSach.Count.ToString();
            lblSoBanGhi.Text = gvBenhNhan.PageSize.ToString();

            int tongTrang = (int)Math.Ceiling(
                (double)danhSach.Count / gvBenhNhan.PageSize);

            if (tongTrang == 0)
                tongTrang = 1;

            if (gvBenhNhan.PageIndex >= tongTrang)
                gvBenhNhan.PageIndex = tongTrang - 1;

            gvBenhNhan.DataSource = danhSach;
            gvBenhNhan.DataBind();

            int batDau = danhSach.Count == 0
                ? 0
                : gvBenhNhan.PageIndex * gvBenhNhan.PageSize + 1;

            int ketThuc = Math.Min(
                (gvBenhNhan.PageIndex + 1) * gvBenhNhan.PageSize,
                danhSach.Count);

            lblTrangThaiDanhSach.Text = danhSach.Count == 0
                ? "Không có bệnh nhân phù hợp."
                : string.Format(
                    "Đang hiển thị {0}–{1} trên tổng số {2} kết quả.",
                    batDau, ketThuc, danhSach.Count);
        }

        private void HienThongBao(string noiDung, bool thanhCong)
        {
            lblThongBao.Text = noiDung;
            lblThongBao.Visible = true;

            lblThongBao.Style["background"] = thanhCong
                ? "#e8f7ef"
                : "#fdecec";

            lblThongBao.Style["color"] = thanhCong
                ? "#087f5b"
                : "#b42318";
        }

        private BenhNhanDTO LayDuLieuForm()
        {
            BenhNhanDTO bn = new BenhNhanDTO();

            bn.HoTen = txtHoTen.Text.Trim();
            bn.GioiTinh = ddlGioiTinh.SelectedValue;
            bn.SoDienThoai = txtSoDienThoai.Text.Trim();
            bn.Email = txtEmail.Text.Trim();
            bn.DiaChi = txtDiaChi.Text.Trim();

            if (!string.IsNullOrWhiteSpace(txtNgaySinh.Text))
            {
                DateTime ngaySinh;

                bool hopLe = DateTime.TryParseExact(
                    txtNgaySinh.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out ngaySinh);

                if (!hopLe)
                    throw new LoiNghiepVuHoSoAdmin("Ngày sinh không hợp lệ.");

                if (ngaySinh.Date > DateTime.Today)
                    throw new LoiNghiepVuHoSoAdmin("Ngày sinh không được ở tương lai.");

                bn.NgaySinh = ngaySinh;
            }

            if (bn.HoTen.Length == 0)
                throw new LoiNghiepVuHoSoAdmin("Vui lòng nhập họ và tên.");

            return bn;
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            bool daGhi = false;
            try
            {
                BenhNhanDTO bn = LayDuLieuForm();

                daGhi = bll.ThemBenhNhanChoAdmin(TaiKhoanAdmin.MaTaiKhoan, bn);
                if (daGhi)
                {
                    HienThongBao("Thêm bệnh nhân thành công!", true);
                    LamMoiForm();
                    gvBenhNhan.PageIndex = 0;
                    TaiDanhSach();
                }
                else
                {
                    HienThongBao(
                        "Không thể thêm bệnh nhân. Vui lòng kiểm tra dữ liệu.",
                        false);
                }
            }
            catch (Exception ex)
            {
                BaoLoiGhi(ex, daGhi);
            }
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            bool daGhi = false;
            try
            {
                int maBenhNhan;

                if (!int.TryParse(hfMaBenhNhan.Value, out maBenhNhan) ||
                    maBenhNhan <= 0)
                {
                    HienThongBao(
                        "Vui lòng chọn bệnh nhân trong danh sách trước khi cập nhật.",
                        false);
                    return;
                }

                BenhNhanDTO bn = LayDuLieuForm();
                bn.MaBenhNhan = maBenhNhan;

                daGhi = bll.CapNhatBenhNhanChoAdmin(TaiKhoanAdmin.MaTaiKhoan, bn);
                if (daGhi)
                {
                    HienThongBao("Cập nhật bệnh nhân thành công!", true);
                    LamMoiForm();
                    TaiDanhSach();
                }
                else
                {
                    HienThongBao("Cập nhật bệnh nhân thất bại.", false);
                }
            }
            catch (Exception ex)
            {
                BaoLoiGhi(ex, daGhi);
            }
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            lblThongBao.Visible = false;
        }

        private void LamMoiForm()
        {
            hfMaBenhNhan.Value = "";
            txtHoTen.Text = "";
            txtNgaySinh.Text = "";
            ddlGioiTinh.SelectedIndex = 0;
            txtSoDienThoai.Text = "";
            txtEmail.Text = "";
            txtDiaChi.Text = "";
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvBenhNhan.PageIndex = 0;
            TaiDanhSach();
        }

        protected void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            gvBenhNhan.PageIndex = 0;
            TaiDanhSach();
        }

        protected void gvBenhNhan_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int maBenhNhan = Convert.ToInt32(
                gvBenhNhan.SelectedDataKey.Value);

            BenhNhanDTO bn = bll.LayDanhSach()
                .FirstOrDefault(x => x.MaBenhNhan == maBenhNhan);

            if (bn == null)
            {
                HienThongBao("Không tìm thấy bệnh nhân.", false);
                return;
            }

            hfMaBenhNhan.Value = bn.MaBenhNhan.ToString();
            txtHoTen.Text = bn.HoTen;
            txtNgaySinh.Text = bn.NgaySinh.HasValue
                ? bn.NgaySinh.Value.ToString("yyyy-MM-dd")
                : "";

            ddlGioiTinh.SelectedValue =
                ddlGioiTinh.Items.FindByValue(bn.GioiTinh ?? "") != null
                ? bn.GioiTinh ?? ""
                : "";

            txtSoDienThoai.Text = bn.SoDienThoai;
            txtEmail.Text = bn.Email;
            txtDiaChi.Text = bn.DiaChi;

            HienThongBao(
                "Đã tải thông tin bệnh nhân. Bạn có thể chỉnh sửa và lưu.",
                true);
        }

        protected void gvBenhNhan_RowDeleting(
            object sender, GridViewDeleteEventArgs e)
        {
            bool daGhi = false;
            try
            {
                int maBenhNhan = Convert.ToInt32(
                    gvBenhNhan.DataKeys[e.RowIndex].Value);

                daGhi = bll.XoaBenhNhanChoAdmin(TaiKhoanAdmin.MaTaiKhoan, maBenhNhan);
                if (daGhi)
                {
                    HienThongBao("Xóa bệnh nhân thành công!", true);
                    LamMoiForm();
                    TaiDanhSach();
                }
                else
                {
                    HienThongBao(
                        "Không tìm thấy bệnh nhân cần xóa.",
                        false);
                }
            }
            catch (Exception ex)
            {
                BaoLoiGhi(ex, daGhi);
            }
        }

        private void BaoLoiGhi(Exception ex, bool daGhi)
        {
            if (ex is TuChoiQuyenHoSoAdmin && !daGhi)
                HienThongBao("Bạn không còn quyền thực hiện thao tác này.", false);
            else if (ex is LoiNghiepVuHoSoAdmin && !daGhi)
                HienThongBao(Server.HtmlEncode(ex.Message), false);
            else if (ex is System.Data.SqlClient.SqlException lienKet && lienKet.Number == 50001 && !daGhi)
                HienThongBao("Không thể xóa hồ sơ bệnh nhân còn liên kết tài khoản.", false);
            else if (ex is System.Data.SqlClient.SqlException sql && sql.Number == 547 && !daGhi)
                HienThongBao("Không thể thực hiện thao tác do hồ sơ có ràng buộc dữ liệu.", false);
            else
            {
                System.Diagnostics.Trace.TraceError("Lỗi quản lý bệnh nhân: {0}", ex.GetType().Name);
                HienThongBao(
                    daGhi ? "Đã lưu thay đổi nhưng chưa tải lại được danh sách."
                        : "Không thể xác nhận kết quả. Vui lòng tải lại danh sách để kiểm tra.", false);
            }
        }

        protected void ddlSoDong_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int soDong;

            if (int.TryParse(ddlSoDong.SelectedValue, out soDong))
            {
                gvBenhNhan.PageSize = soDong;
                gvBenhNhan.PageIndex = 0;
                TaiDanhSach();
            }
        }

        protected void gvBenhNhan_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBenhNhan.PageIndex = e.NewPageIndex;
            TaiDanhSach();
        }

    }
}
