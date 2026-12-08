using QLPhongKham.BLL;
using QLPhongKham.DAL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Admin
{
    public partial class QuanLyThuoc : TrangYeuCauDangNhap
    {
        private ThuocBLL thuocBLL = new ThuocBLL();
        private int MaThuocDangSua
        {
            get => ViewState["MaThuocDangSua"] as int? ?? 0;
            set => ViewState["MaThuocDangSua"] = value;
        }

        private int? TonKhoLucMoForm
        {
            get => ViewState["TonKhoLucMoForm"] as int?;
            set => ViewState["TonKhoLucMoForm"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachThuoc();
            }
        }

        private void TaiDanhSachThuoc()
        {
            List<ThuocDTO> danhSach = thuocBLL.LayDanhSach();

            gvThuoc.DataSource = danhSach;
            gvThuoc.DataBind();
        }

        private ThuocDTO LayThongTinTuForm(bool layTonKho = false)
        {
            decimal gia;
            int soLuongTon = 0;

            if (!decimal.TryParse(txtGia.Text.Trim(),
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out gia))
            {
                lblThongBao.Text = "Giá thuốc không hợp lệ.";
                return null;
            }

            if (layTonKho && !int.TryParse(txtSoLuongTon.Text.Trim(), out soLuongTon))
            {
                lblThongBao.Text = "Số lượng tồn không hợp lệ.";
                return null;
            }

            ThuocDTO thuoc = new ThuocDTO
            {
                TenThuoc = txtTenThuoc.Text.Trim(),
                DonViTinh = txtDonViTinh.Text.Trim(),
                Gia = gia,
                SoLuongTon = soLuongTon,
                MoTa = txtMoTa.Text.Trim()
            };

            return thuoc;
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            ThuocDTO thuoc = LayThongTinTuForm(layTonKho: true);

            if (thuoc == null)
                return;

            GhiThuoc(
                (int maAdmin, out bool daBatDauCommit) =>
                    thuocBLL.ThemThuocChoAdmin(maAdmin, thuoc, out daBatDauCommit),
                "Thêm thuốc thành công.",
                "Không có thuốc nào được thêm.",
                veTrangDau: true);
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            int maThuoc = MaThuocDangSua;
            if (maThuoc <= 0)
            {
                lblThongBao.Text = "Vui lòng chọn thuốc cần cập nhật.";
                return;
            }

            ThuocDTO thuoc = LayThongTinTuForm();

            if (thuoc == null)
                return;

            thuoc.MaThuoc = maThuoc;

            GhiThuoc(
                (int maAdmin, out bool daBatDauCommit) =>
                    thuocBLL.CapNhatThuocChoAdmin(maAdmin, thuoc, out daBatDauCommit),
                "Đã cập nhật thông tin thuốc.",
                "Không tìm thấy thuốc cần cập nhật.");
        }

        protected void btnKiemKeTonKho_Click(object sender, EventArgs e)
        {
            int maThuoc = MaThuocDangSua;
            int? tonGoc = TonKhoLucMoForm;
            if (maThuoc <= 0 || !tonGoc.HasValue ||
                !int.TryParse(txtSoLuongTon.Text.Trim(), out int tonMoi) || tonMoi < 0)
            {
                lblThongBao.Text = "Vui lòng chọn thuốc và nhập số tồn kiểm kê không âm.";
                return;
            }

            GhiThuoc(
                (int maAdmin, out bool daBatDauCommit) =>
                    thuocBLL.KiemKeTonKhoChoAdmin(maAdmin, maThuoc, tonGoc.Value, tonMoi, out daBatDauCommit),
                "Đã cập nhật tồn kho. Thông tin danh mục không thay đổi.",
                "Tồn kho đã thay đổi hoặc thuốc không còn tồn tại. Hãy mở lại thuốc để kiểm kê.");
        }

        protected void gvThuoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int maThuoc;

            if (!int.TryParse(Convert.ToString(e.CommandArgument), out maThuoc)
                || maThuoc <= 0)
            {
                lblThongBao.Text = "Mã thuốc không hợp lệ.";
                return;
            }

            if (e.CommandName == "SuaThuoc")
            {
                List<ThuocDTO> danhSach = thuocBLL.LayDanhSach();

                ThuocDTO thuoc = danhSach.Find(x => x.MaThuoc == maThuoc);

                if (thuoc == null)
                {
                    lblThongBao.Text = "Không tìm thấy thuốc.";
                    return;
                }

                MaThuocDangSua = thuoc.MaThuoc;
                TonKhoLucMoForm = thuoc.SoLuongTon;
                txtTenThuoc.Text = thuoc.TenThuoc;
                txtDonViTinh.Text = thuoc.DonViTinh;
                txtGia.Text = thuoc.Gia.ToString(CultureInfo.InvariantCulture);
                txtSoLuongTon.Text = thuoc.SoLuongTon.ToString();
                txtMoTa.Text = thuoc.MoTa;

                btnThem.Visible = false;
                btnCapNhat.Visible = true;
                btnKiemKeTonKho.Visible = true;

                lblThongBao.Text = "Đang chỉnh sửa thuốc: " + thuoc.TenThuoc;
            }
            else if (e.CommandName == "XoaThuoc")
            {
                GhiThuoc(
                    (int maAdmin, out bool daBatDauCommit) =>
                        thuocBLL.XoaThuocChoAdmin(maAdmin, maThuoc, out daBatDauCommit),
                    "Xóa thuốc thành công.",
                    "Không tìm thấy thuốc cần xóa.");
            }
        }

        private delegate bool LenhGhiAdmin(int maAdmin, out bool daBatDauCommit);

        private void GhiThuoc(LenhGhiAdmin ghi, string thongBaoThanhCong,
            string thongBaoKhongCoDong, bool veTrangDau = false)
        {
            bool daBatDauCommit = false;
            bool daGhi = false;
            try
            {
                int maAdmin = TaiKhoanAdmin?.MaTaiKhoan ?? throw new TuChoiQuyenHoSoAdmin();
                daGhi = ghi(maAdmin, out daBatDauCommit);
                if (!daGhi)
                {
                    lblThongBao.Text = thongBaoKhongCoDong;
                    return;
                }

                LamMoiForm();
                if (veTrangDau)
                    gvThuoc.PageIndex = 0;
                TaiDanhSachThuoc();
                lblThongBao.Text = thongBaoThanhCong;
            }
            catch (TuChoiQuyenHoSoAdmin) when (!daBatDauCommit)
            {
                lblThongBao.Text = "Bạn không còn quyền thực hiện thao tác này.";
            }
            catch (LoiNghiepVuHoSoAdmin ex) when (!daBatDauCommit)
            {
                lblThongBao.Text = Server.HtmlEncode(ex.Message);
            }
            catch (SqlException ex) when (!daBatDauCommit &&
                (ex.Number == 547 || ex.Number == 2601 || ex.Number == 2627))
            {
                lblThongBao.Text = "Không thể ghi thuốc do ràng buộc dữ liệu.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi ghi thuốc: {0}", ex.GetType().Name);
                lblThongBao.Text = daGhi
                    ? "Đã lưu thay đổi nhưng chưa tải lại được danh sách."
                    : daBatDauCommit
                        ? "Chưa xác nhận được kết quả. Vui lòng tải lại danh sách để kiểm tra."
                        : "Có lỗi hệ thống khi ghi thuốc.";
            }
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvThuoc.PageIndex = 0;

            List<ThuocDTO> danhSach =
                thuocBLL.TimKiem(txtTimKiem.Text.Trim());

            gvThuoc.DataSource = danhSach;
            gvThuoc.DataBind();
        }

        protected void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            gvThuoc.PageIndex = 0;

            TaiDanhSachThuoc();
        }

        protected void gvThuoc_PageIndexChanging(
            object sender, GridViewPageEventArgs e)
        {
            gvThuoc.PageIndex = e.NewPageIndex;

            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                TaiDanhSachThuoc();
            }
            else
            {
                List<ThuocDTO> danhSach =
                    thuocBLL.TimKiem(txtTimKiem.Text.Trim());

                gvThuoc.DataSource = danhSach;
                gvThuoc.DataBind();
            }
        }

        protected void btnLamMoiForm_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            lblThongBao.Text = "Đã làm mới biểu mẫu.";
        }
        private void LamMoiForm()
        {
            MaThuocDangSua = 0;
            TonKhoLucMoForm = null;

            txtTenThuoc.Text = "";
            txtDonViTinh.Text = "";
            txtGia.Text = "";
            txtSoLuongTon.Text = "";
            txtMoTa.Text = "";

            btnThem.Visible = true;
            btnCapNhat.Visible = false;
            btnKiemKeTonKho.Visible = false;
        }
    }
}
