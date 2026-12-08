
using System;
using System.Web.UI;
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;

namespace QLPhongKham.Admin
{
    public partial class TrangChuAdmin : TrangYeuCauDangNhap
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string tenDangNhap = TaiKhoanAdmin.TenDangNhap ?? "Admin";
                lblTenAdmin.Text = Server.HtmlEncode(tenDangNhap);

                ThongKeBLL bll = new ThongKeBLL();
                ThongKeDTO tk = bll.LayThongKeTongQuan();

                lblBenhNhan.Text = tk.TongBenhNhan.ToString();
                lblBacSi.Text = tk.TongBacSi.ToString();
                lblLichHen.Text = tk.LichHenHomNay.ToString();
                lblLuotKham.Text = tk.LuotKhamHomNay.ToString();
            }
        }
    }
}
