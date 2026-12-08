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
    public partial class ChiTietBacSi : System.Web.UI.Page
    {
        private BacSiBLL bacSiBLL = new BacSiBLL();
        private ChuyenKhoaBLL chuyenKhoaBLL = new ChuyenKhoaBLL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int maBacSi;

                if (!int.TryParse(Request.QueryString["MaBacSi"], out maBacSi)
                    || maBacSi <= 0)
                {
                    Response.Redirect(
                        ResolveUrl("~/Client/DanhSachBacSi.aspx"),
                        false);

                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                HienThiChiTietBacSi(maBacSi);
            }
        }

        private void HienThiChiTietBacSi(int maBacSi)
        {
            BacSiDTO bs = bacSiBLL.LayTheoMa(maBacSi);

            if (bs == null)
            {
                Response.Redirect(
                    ResolveUrl("~/Client/DanhSachBacSi.aspx"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Họ tên bác sĩ
            litHoTen.Text = HttpUtility.HtmlEncode(bs.HoTen);

            // Ảnh đại diện
            imgBacSi.ImageUrl = ResolveUrl(AnhBacSi.LayDuongDan(Server, bs.AnhDaiDien));

            
            // Lấy thông tin chuyên khoa của bác sĩ
            ChuyenKhoaDTO ck = chuyenKhoaBLL.LayTheoMa(bs.MaChuyenKhoa);

            // Hiển thị tên chuyên khoa
            litChuyenKhoa.Text = ck != null
                ? HttpUtility.HtmlEncode(ck.TenChuyenKhoa)
                : "Đang cập nhật";

            // Học vị
            litHocVi.Text = string.IsNullOrWhiteSpace(bs.HocVi)
                ? "Đang cập nhật"
                : HttpUtility.HtmlEncode(bs.HocVi);

            // Số năm kinh nghiệm
            litKinhNghiem.Text = bs.SoNamKinhNghiem.HasValue
                ? bs.SoNamKinhNghiem.Value + " năm"
                : "Đang cập nhật";

            // Giới thiệu
            litGioiThieu.Text =
                string.IsNullOrWhiteSpace(bs.GioiThieu)
                ? "Thông tin giới thiệu đang được cập nhật."
                : HttpUtility.HtmlEncode(bs.GioiThieu);

            // Quá trình công tác
            litQuaTrinhCongTac.Text =
                string.IsNullOrWhiteSpace(bs.QuaTrinhCongTac)
                ? "Thông tin quá trình công tác đang được cập nhật."
                : HttpUtility.HtmlEncode(bs.QuaTrinhCongTac);

            // Đặt lịch đúng bác sĩ
            lnkDatLich.NavigateUrl = ResolveUrl(
                "~/Client/DatLichKham.aspx?MaBacSi=" + bs.MaBacSi);
        }
    }
}
