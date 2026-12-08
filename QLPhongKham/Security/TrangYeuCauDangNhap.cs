using QLPhongKham.BLL;
using QLPhongKham.Models;
using System.Web;
using System.Web.UI;

namespace QLPhongKham.Security
{
    public abstract class TrangYeuCauDangNhap : Page
    {
        internal virtual string VaiTroYeuCau => PhienDangNhap.Admin;
        protected internal TaiKhoanPhien TaiKhoanDaXacMinh { get; private set; }
        protected TaiKhoanPhien TaiKhoanAdmin => TaiKhoanDaXacMinh;
        internal BaoVeTruyCap.HoSoDaXacMinh HoSo { get; private set; }

        // Lớp .aspx do Web Forms sinh gọi base.ProcessRequest cho các trang đồng bộ.
        public override void ProcessRequest(HttpContext context)
        {
            TaiKhoanPhien taiKhoan;
            BaoVeTruyCap.HoSoDaXacMinh hoSo;
            if (!BaoVeTruyCap.ChoPhep(context, VaiTroYeuCau, out taiKhoan, out hoSo))
            {
                context.ApplicationInstance.CompleteRequest();
                return;
            }

            TaiKhoanDaXacMinh = taiKhoan;
            HoSo = hoSo;
            // Chốt phiên đã kiểm tra khóa; đặt trước khi Web Forms nạp ViewState.
            ViewStateUserKey = PhienDangNhap.LayKhoaViewState(context);
            base.ProcessRequest(context);
        }
    }

    public abstract class TrangBacSi : TrangYeuCauDangNhap
    {
        internal override string VaiTroYeuCau => PhienDangNhap.BacSi;
        protected internal BacSiDTO HoSoBacSi => HoSo.BacSi;
    }

    public abstract class TrangBenhNhan : TrangYeuCauDangNhap
    {
        internal override string VaiTroYeuCau => PhienDangNhap.BenhNhan;
        protected BenhNhanDTO HoSoBenhNhan => HoSo.BenhNhan;
    }
}
