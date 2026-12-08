using QLPhongKham.BLL;
using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public partial class TinTuc : System.Web.UI.Page
    {
        private readonly TinTucBLL tinTucBLL = new TinTucBLL();

        private const int KichThuocTrang = 6;

        private int TrangHienTai
        {
            get
            {
                return ViewState["TrangHienTai"] == null
                    ? 0
                    : Convert.ToInt32(ViewState["TrangHienTai"]);
            }
            set
            {
                ViewState["TrangHienTai"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<TinTucDTO> danhSach =
                    tinTucBLL.LayDanhSachDaXuatBan();

                LoadDanhMuc(danhSach);
                LoadTinTuc(danhSach);
            }
        }

        private void LoadDanhMuc(List<TinTucDTO> danhSach)
        {
            ddlDanhMuc.Items.Clear();

            ddlDanhMuc.Items.Add(
                new ListItem("Tất cả danh mục", ""));

            var danhMuc = danhSach
                .Where(t => !string.IsNullOrWhiteSpace(t.DanhMuc))
                .Select(t => t.DanhMuc.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(dm => dm);

            foreach (string dm in danhMuc)
            {
                ddlDanhMuc.Items.Add(new ListItem(dm, dm));
            }
        }

        private void LoadTinTuc(List<TinTucDTO> danhSach = null)
        {
            if (danhSach == null)
            {
                danhSach = tinTucBLL.LayDanhSachDaXuatBan();
            }

            string tuKhoa = txtTimKiem.Text.Trim();
            string danhMuc = ddlDanhMuc.SelectedValue;

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach
                    .Where(t =>
                        !string.IsNullOrWhiteSpace(t.TieuDe) &&
                        t.TieuDe.IndexOf(
                            tuKhoa,
                            StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(danhMuc))
            {
                danhSach = danhSach
                    .Where(t => string.Equals(
                        t.DanhMuc,
                        danhMuc,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Bài mới nhất lên trước.
            danhSach = danhSach
                .OrderByDescending(t => t.NgayDang)
                .ThenByDescending(t => t.MaTinTuc)
                .ToList();

            int tongTin = danhSach.Count;

            int tongTrang = (int)Math.Ceiling(
                (double)tongTin / KichThuocTrang);

            if (tongTrang == 0)
            {
                TrangHienTai = 0;
            }
            else if (TrangHienTai >= tongTrang)
            {
                TrangHienTai = tongTrang - 1;
            }

            List<TinTucDTO> tinTrangHienTai = danhSach
                .Skip(TrangHienTai * KichThuocTrang)
                .Take(KichThuocTrang)
                .ToList();

            rptTinTuc.DataSource = tinTrangHienTai;
            rptTinTuc.DataBind();

            pnlKhongCoTin.Visible = tongTin == 0;
            pnlPhanTrang.Visible = tongTrang > 1;

            lblTrang.Text = string.Format(
                "Trang {0} / {1}",
                TrangHienTai + 1,
                tongTrang);

            btnTrangTruoc.Enabled = TrangHienTai > 0;

            btnTrangSau.Enabled =
                TrangHienTai < tongTrang - 1;
        }

        protected void btnTimKiem_Click(
            object sender, EventArgs e)
        {
            TrangHienTai = 0;
            LoadTinTuc();
        }

        protected void btnLamMoi_Click(
            object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            ddlDanhMuc.SelectedIndex = 0;

            TrangHienTai = 0;
            LoadTinTuc();
        }

        protected void btnTrangTruoc_Click(
            object sender, EventArgs e)
        {
            if (TrangHienTai > 0)
            {
                TrangHienTai--;
            }

            LoadTinTuc();
        }

        protected void btnTrangSau_Click(
            object sender, EventArgs e)
        {
            TrangHienTai++;
            LoadTinTuc();
        }
    }
}