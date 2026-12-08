using QLPhongKham.Security;
using System;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;

namespace QLPhongKham
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        void Application_BeginRequest(object sender, EventArgs e)
        {
            // Trả 404 ngay cả khi Friendly URLs có thể chuyển hướng URL .aspx.
            if (BaoVeTruyCap.LaTrangBiChan(Context))
            {
                BaoVeTruyCap.PhanHoiKhongTimThay(Context);
                CompleteRequest();
            }
        }

        void Application_AcquireRequestState(object sender, EventArgs e)
        {
            // Kiểm tra lại đích sau định tuyến, trước khi handler hoặc ScriptModule thực thi.
            if (BaoVeTruyCap.LaTrangBiChan(Context) ||
                (BaoVeTruyCap.XacDinhVaiTroYeuCau(Context) != null &&
                 BaoVeTruyCap.LaYeuCauPageMethod(Request)))
            {
                BaoVeTruyCap.PhanHoiKhongTimThay(Context);
                CompleteRequest();
            }
        }

        void Application_PostAcquireRequestState(object sender, EventArgs e)
        {
            string vaiTroYeuCau = BaoVeTruyCap.XacDinhVaiTroYeuCau(Context);
            if (vaiTroYeuCau == null)
                return;

            if (!BaoVeTruyCap.ChoPhep(Context, vaiTroYeuCau, out _, out _))
            {
                CompleteRequest();
                return;
            }
        }
    }
}
