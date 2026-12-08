using System;
using System.Web;
using System.Web.UI;

namespace QLPhongKham.Client
{
    public partial class TuVanAI : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }
    }
}
