using QLPhongKham.Security;
using System;

namespace QLPhongKham.Admin
{
    public partial class SiteAdmin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ScriptManager1.RegisterPostBackControl(btnDangXuat);
        }

        protected void btnDangXuat_Click(object sender, EventArgs e)
        {
            PhienDangNhap.Xoa(Context);
            Session.Abandon();

            Response.Redirect(ResolveUrl("~/Login.aspx"), false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
