using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Admin
{
    public partial class QuanLyChuyenKhoa : TrangYeuCauDangNhap
    {
        private ChuyenKhoaBLL bll = new ChuyenKhoaBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDanhSach();
            }
        }

        private void LoadDanhSach()
        {
            var list = bll.LayDanhSach();

            if (list != null)
            {
                string tuKhoa = txtTimKiem.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    list = list.Where(x =>
                        (x.TenChuyenKhoa != null && x.TenChuyenKhoa.ToLower().Contains(tuKhoa)) ||
                        (x.MoTa != null && x.MoTa.ToLower().Contains(tuKhoa))
                    ).ToList();
                }

                gvChuyenKhoa.DataSource = list;
                gvChuyenKhoa.DataBind();
            }
        }
        protected void gvChuyenKhoa_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvChuyenKhoa.PageIndex = e.NewPageIndex;
            LoadDanhSach();
        }
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvChuyenKhoa.PageIndex = 0; // Quay về trang đầu khi tìm kiếm
            LoadDanhSach();
        }

        // --- BỔ SUNG: Sự kiện bấm nút Tất cả (Reset tìm kiếm) ---
        protected void btnResetTimKiem_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            gvChuyenKhoa.PageIndex = 0;
            LoadDanhSach();
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenChuyenKhoa.Text))
            {
                lblThongBao.Text = "Vui lòng nhập tên chuyên khoa.";
                return;
            }

            ChuyenKhoaDTO ck = new ChuyenKhoaDTO
            {
                TenChuyenKhoa = txtTenChuyenKhoa.Text.Trim(),
                MoTa = txtMoTa.Text.Trim()
            };

            try
            {
                if (bll.Them(ck))
                {
                    LamMoiForm();
                    LoadDanhSach();
                    lblThongBao.Text = "Thêm chuyên khoa thành công.";
                }
                else
                {
                    lblThongBao.Text = "Không thể thêm chuyên khoa.";
                }
            }
            catch (Exception)
            {
                lblThongBao.Text =
                    "Thêm thất bại. Vui lòng kiểm tra dữ liệu.";
            }
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            int maChuyenKhoa;
            if (!int.TryParse(
                lblMaChuyenKhoa.Text.Replace(
                    "Mã chuyên khoa: ", ""),
                out maChuyenKhoa))
            {
                lblThongBao.Text = "Vui lòng chọn chuyên khoa cần cập nhật.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenChuyenKhoa.Text))
            {
                lblThongBao.Text = "Vui lòng nhập tên chuyên khoa.";
                return;
            }

            ChuyenKhoaDTO ck = new ChuyenKhoaDTO
            {
                MaChuyenKhoa = maChuyenKhoa,
                TenChuyenKhoa = txtTenChuyenKhoa.Text.Trim(),
                MoTa = txtMoTa.Text.Trim()
            };

            try
            {
                if (bll.CapNhat(ck))
                {
                    LamMoiForm();
                    LoadDanhSach();
                    lblThongBao.Text = "Cập nhật thành công.";
                }
                else
                {
                    lblThongBao.Text =
                        "Cập nhật thất bại. Vui lòng kiểm tra dữ liệu.";
                }
            }
            catch (Exception)
            {
                lblThongBao.Text = "Không thể cập nhật chuyên khoa.";
            }
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            int maChuyenKhoa;

            if (!int.TryParse(
                lblMaChuyenKhoa.Text.Replace(
                    "Mã chuyên khoa: ", ""),
                out maChuyenKhoa))
            {
                lblThongBao.Text = "Vui lòng chọn chuyên khoa cần xóa.";
                return;
            }

            try
            {
                if (bll.Xoa(maChuyenKhoa))
                {
                    LamMoiForm();
                    LoadDanhSach();
                    lblThongBao.Text = "Xóa chuyên khoa thành công.";
                }
                else
                {
                    lblThongBao.Text = "Không tìm thấy chuyên khoa cần xóa.";
                }
            }
            catch (Exception)
            {
                lblThongBao.Text =
                    "Không thể xóa. Chuyên khoa có thể đang được bác sĩ sử dụng.";
            }

        }

        protected void gvChuyenKhoa_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int maChuyenKhoa = Convert.ToInt32(
                gvChuyenKhoa.SelectedDataKey.Value);

            var chuyenKhoa = bll.LayTheoMa(maChuyenKhoa);
            if (chuyenKhoa == null)
            {
                LamMoiForm();
                lblThongBao.Text = "Chuyên khoa không còn tồn tại.";
                return;
            }

            lblMaChuyenKhoa.Text =
                "Mã chuyên khoa: " + maChuyenKhoa;

            txtTenChuyenKhoa.Text = chuyenKhoa.TenChuyenKhoa;
            txtMoTa.Text = chuyenKhoa.MoTa;

            lblThongBao.Text = "";
        }
        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSach();
        }

        private void LamMoiForm()
        {
            lblMaChuyenKhoa.Text = "Mã chuyên khoa: Chưa chọn";
            txtTenChuyenKhoa.Text = "";
            txtMoTa.Text = "";
            lblThongBao.Text = "";
            gvChuyenKhoa.SelectedIndex = -1;
        }
    }
}
