using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QLPhongKham.BLL;
using QLPhongKham.Models;

namespace QLPhongKham.Client
{
    public partial class DanhSachBacSi : System.Web.UI.Page
    {
        private BacSiBLL bacSiBLL = new BacSiBLL();
        private ChuyenKhoaBLL chuyenKhoaBLL = new ChuyenKhoaBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadChuyenKhoa();
                LoadDanhSachBacSi();
            }
        }

        // Nạp danh sách chuyên khoa vào DropDownList
        private void LoadChuyenKhoa()
        {
            ddlChuyenKhoa.DataSource = chuyenKhoaBLL.LayDanhSach();
            ddlChuyenKhoa.DataTextField = "TenChuyenKhoa";
            ddlChuyenKhoa.DataValueField = "MaChuyenKhoa";
            ddlChuyenKhoa.DataBind();

            // Thêm lựa chọn hiển thị tất cả
            ddlChuyenKhoa.Items.Insert(
                0,
                new ListItem("Tất cả chuyên khoa", "")
            );
        }

        private void LoadDanhSachBacSi()
        {
            try
            {
                // 1. Lấy danh sách từ BLL
                var danhSachBacSi = bacSiBLL.LayDanhSach();
                var danhSachChuyenKhoa = chuyenKhoaBLL.LayDanhSach();

                // 2. Lọc theo tên bác sĩ
                string tuKhoa = txtTimKiem.Text.Trim();

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    danhSachBacSi = danhSachBacSi
                        .Where(bs =>
                            !string.IsNullOrEmpty(bs.HoTen)
                            && bs.HoTen.IndexOf(
                                tuKhoa,
                                StringComparison.CurrentCultureIgnoreCase
                            ) >= 0
                        )
                        .ToList();
                }

                // 3. Lọc theo chuyên khoa
                int maChuyenKhoa;

                if (int.TryParse(
                    ddlChuyenKhoa.SelectedValue,
                    out maChuyenKhoa))
                {
                    danhSachBacSi = danhSachBacSi
                        .Where(bs =>
                            bs.MaChuyenKhoa == maChuyenKhoa)
                        .ToList();
                }

                // 4. Ghép tên chuyên khoa vào danh sách
                var ketQua = danhSachBacSi.Select(bs => new
                {
                    bs.MaBacSi,
                    bs.HoTen,
                    bs.AnhDaiDien,

                    TenChuyenKhoa = danhSachChuyenKhoa
                        .Where(ck =>
                            ck.MaChuyenKhoa == bs.MaChuyenKhoa)
                        .Select(ck => ck.TenChuyenKhoa)
                        .FirstOrDefault() ?? "Đang cập nhật"

                }).ToList();

                // 5. Hiển thị danh sách bác sĩ
                rptBacSi.DataSource = ketQua;
                rptBacSi.DataBind();

                // 6. Thông báo khi không có kết quả
                pnlKhongCoBacSi.Visible = ketQua.Count == 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);

                rptBacSi.DataSource = null;
                rptBacSi.DataBind();

                pnlKhongCoBacSi.Visible = true;
            }
        }

        // Nút tìm kiếm theo tên
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSachBacSi();
        }

        // Khi người dùng thay đổi chuyên khoa
        protected void ddlChuyenKhoa_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadDanhSachBacSi();
        }
        protected string LayDuongDanAnh(string duongDan)
        {
            return AnhBacSi.LayDuongDan(Server, duongDan);
        }
    }
}
