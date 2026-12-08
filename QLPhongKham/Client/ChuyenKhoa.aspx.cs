using QLPhongKham.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public partial class ChuyenKhoa : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiDanhSachChuyenKhoa();
            }
        }

        private void TaiDanhSachChuyenKhoa()
        {
            ChuyenKhoaBLL bll = new ChuyenKhoaBLL();

            rptChuyenKhoa.DataSource = bll.LayDanhSach();
            rptChuyenKhoa.DataBind();
        }

        protected string LayIconChuyenKhoa(string tenChuyenKhoa)
        {
            string ten = (tenChuyenKhoa ?? "").ToLower().Trim();

            if (ten.Contains("nội"))
                return "fa-heart-pulse";

            if (ten.Contains("nhi"))
                return "fa-baby";

            if (ten.Contains("da liễu"))
                return "fa-hand-dots";

            if (ten.Contains("tai mũi họng"))
                return "fa-ear-listen";

            if (ten.Contains("răng") || ten.Contains("nha"))
                return "fa-tooth";

            if (ten.Contains("ngoại") || ten.Contains("phẫu thuật"))
                return "fa-user-doctor";

            if (ten.Contains("xét nghiệm"))
                return "fa-microscope";

            if (ten.Contains("tim"))
                return "fa-heart";

            if (ten.Contains("mắt"))
                return "fa-eye";

            if (ten.Contains("thần kinh"))
                return "fa-brain";

            return "fa-stethoscope";
        }

        protected string LayMauChuyenKhoa(string tenChuyenKhoa)
        {
            string ten = (tenChuyenKhoa ?? "").ToLower().Trim();

            if (ten.Contains("nội")) return "blue";
            if (ten.Contains("nhi")) return "pink";
            if (ten.Contains("da liễu")) return "green";
            if (ten.Contains("tai mũi họng")) return "orange";
            if (ten.Contains("răng") || ten.Contains("nha")) return "purple";
            if (ten.Contains("ngoại")) return "cyan";

            return "blue";
        }

        protected string LayClassIcon(string tenChuyenKhoa)
        {
            return "specialty-icon " + LayMauChuyenKhoa(tenChuyenKhoa);
        }

        protected string LayClassFontAwesome(string tenChuyenKhoa)
        {
            return "fa-solid " + LayIconChuyenKhoa(tenChuyenKhoa);
        }
    }
}