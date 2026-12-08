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
    public partial class ChiTietTinTuc : System.Web.UI.Page
    {
        private readonly TinTucBLL tinTucBLL = new TinTucBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadChiTietTinTuc();
            }
        }

        private void LoadChiTietTinTuc()
        {
            int maTinTuc;

            // Kiểm tra ID từ URL.
            if (!int.TryParse(
                Request.QueryString["id"],
                out maTinTuc) || maTinTuc <= 0)
            {
                HienThiKhongTimThay();
                return;
            }

            // Chỉ lấy bài viết đã xuất bản.
            TinTucDTO tin =
                tinTucBLL.LayTinDaXuatBanTheoMa(maTinTuc);

            if (tin == null)
            {
                HienThiKhongTimThay();
                return;
            }

            pnlBaiViet.Visible = true;
            pnlKhongTimThay.Visible = false;

            // Hiển thị thông tin bài viết.
            lblDanhMuc.Text =
                Server.HtmlEncode(tin.DanhMuc ?? "");

            litTieuDe.Text = tin.TieuDe ?? "";

            litTomTat.Text = tin.TomTat ?? "";

            litNoiDung.Text = tin.NoiDung ?? "";

            lblNgayDang.Text =
                tin.NgayDang.ToString("dd/MM/yyyy");

            // Hiển thị ảnh nếu có.
            if (!string.IsNullOrWhiteSpace(tin.AnhDaiDien))
            {
                imgAnhDaiDien.ImageUrl =
                    ResolveUrl(tin.AnhDaiDien);

                imgAnhDaiDien.Visible = true;
            }
            else
            {
                imgAnhDaiDien.Visible = false;
            }

            // Cập nhật tiêu đề tab trình duyệt.
            Page.Title = tin.TieuDe + " - LEOCare";
        }

        private void HienThiKhongTimThay()
        {
            pnlBaiViet.Visible = false;
            pnlKhongTimThay.Visible = true;

            Page.Title = "Không tìm thấy bài viết - LEOCare";
        }
    }
}