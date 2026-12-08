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
    public partial class ChiTietChuyenKhoa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiChiTietChuyenKhoa();
            }
        }
        private void TaiChiTietChuyenKhoa()
        {
            int maChuyenKhoa;

            if (!int.TryParse(
                Request.QueryString["id"],
                out maChuyenKhoa) || maChuyenKhoa <= 0)
            {
                ChuyenVeDanhSach();
                return;
            }

            ChuyenKhoaBLL bll = new ChuyenKhoaBLL();

            ChuyenKhoaDTO chuyenKhoa =
                bll.LayTheoMa(maChuyenKhoa);

            if (chuyenKhoa == null)
            {
                ChuyenVeDanhSach();
                return;
            }

            litTenChuyenKhoa.Text =
                chuyenKhoa.TenChuyenKhoa;

            litMoTa.Text =
                string.IsNullOrWhiteSpace(chuyenKhoa.MoTa)
                    ? "Thông tin chuyên khoa đang được cập nhật."
                    : chuyenKhoa.MoTa;

            Page.Title =
                chuyenKhoa.TenChuyenKhoa + " - LEOCare";

            BacSiBLL bacSiBLL = new BacSiBLL();

            List<BacSiDTO> danhSachBacSi =
                bacSiBLL.LayTheoChuyenKhoa(maChuyenKhoa);

            rptBacSi.DataSource = danhSachBacSi;
            rptBacSi.DataBind();

            pnlKhongCoBacSi.Visible =
                danhSachBacSi == null || danhSachBacSi.Count == 0;
        }

        private void ChuyenVeDanhSach()
        {
            Response.Redirect(
                ResolveUrl("~/Client/ChuyenKhoa.aspx"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}