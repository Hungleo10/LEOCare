using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Diagnostics;
using System.Web;
using System.Web.UI;

namespace QLPhongKham
{
    public partial class QuenMatKhau : System.Web.UI.Page
    {
        private const string KhoaPhien = "QuenMatKhau.Phien";
        private const string KhoaCsrf = "QuenMatKhau.Csrf";
        private const string KhoaCheDo = "QuenMatKhau.CheDo";

        private readonly OTPBLL otpBLL = new OTPBLL();
        private readonly TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();

        private enum CheDoKhoiPhuc
        {
            MatKhau,
            TenDangNhap
        }

        [Serializable]
        private sealed class PhienQuenMatKhau
        {
            public CheDoKhoiPhuc CheDo;
            public string TenDangNhap;
            public string Email;
            public Guid MaYeuCau;
            public int MaTaiKhoan;
            public string VaiTro;
            public int MaHoSo;
            public string EmailNhan;
            public long PhienBanTaiKhoan;
            public DateTime? HetHanLuc;
            public bool DaXacThuc;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session[KhoaCsrf] == null)
                Session[KhoaCsrf] = Guid.NewGuid().ToString("N");

            ViewStateUserKey = (string)Session[KhoaCsrf];
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            if (!IsPostBack)
            {
                if (string.Equals(
                    Request.QueryString["cheDo"],
                    "ten",
                    StringComparison.OrdinalIgnoreCase))
                {
                    DatCheDo(CheDoKhoiPhuc.TenDangNhap);
                }

                AnThongBao();
                KhoiPhucBuoc();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            // Không giữ OTP/mật khẩu trong ViewState hoặc HTML sau khi xử lý.
            txtOTP.Text = "";
            txtMatKhauMoi.Text = "";
            txtXacNhanMatKhau.Text = "";

            ApDungCheDoGiaoDien();
        }

        protected void btnCheDoMatKhau_Click(object sender, EventArgs e)
        {
            ChuyenCheDo(CheDoKhoiPhuc.MatKhau);
        }

        protected void btnCheDoTenDangNhap_Click(object sender, EventArgs e)
        {
            ChuyenCheDo(CheDoKhoiPhuc.TenDangNhap);
        }

        private void ChuyenCheDo(CheDoKhoiPhuc cheDo)
        {
            DatCheDo(cheDo);
            XoaPhien();
            AnThongBao();

            txtTenDangNhap.Text = "";
            txtEmail.Text = "";
            txtOTP.Text = "";
            txtMatKhauMoi.Text = "";
            txtXacNhanMatKhau.Text = "";

            ChuyenBuoc(0);
        }

        protected void btnGuiMa_Click(object sender, EventArgs e)
        {
            Stopwatch dongHo = Stopwatch.StartNew();
            AnThongBao();

            if (!Page.IsValid)
                return;

            CheDoKhoiPhuc cheDo = LayCheDo();
            string tenDangNhap = cheDo == CheDoKhoiPhuc.MatKhau
                ? txtTenDangNhap.Text.Trim()
                : "";
            string email = txtEmail.Text.Trim();

            // Bắt đầu yêu cầu mới: xóa reset grant cũ trong Session.
            XoaPhien();

            try
            {
                OTPDTO otp;

                if (cheDo == CheDoKhoiPhuc.MatKhau)
                {
                    otpBLL.GuiOTPKhoiPhucMatKhau(
                        tenDangNhap,
                        email,
                        Request.UserHostAddress,
                        out otp,
                        out _);
                }
                else
                {
                    otpBLL.GuiOTPKhoiPhucTenDangNhap(
                        email,
                        Request.UserHostAddress,
                        out otp,
                        out _);
                }

                PhienQuenMatKhau phien = new PhienQuenMatKhau
                {
                    CheDo = cheDo,
                    TenDangNhap = tenDangNhap,
                    Email = email,
                    // GUID giả để phản hồi trung tính khi tài khoản không đủ điều kiện.
                    MaYeuCau = Guid.NewGuid()
                };

                if (otp != null)
                {
                    phien.MaYeuCau = otp.MaYeuCau;
                    phien.MaTaiKhoan = otp.MaTaiKhoan;
                    phien.VaiTro = otp.VaiTro;
                    phien.MaHoSo = otp.MaHoSo;
                    phien.TenDangNhap = otp.TenDangNhap ?? tenDangNhap;
                    phien.EmailNhan = otp.EmailNhan;
                    phien.PhienBanTaiKhoan = otp.PhienBanTaiKhoan;
                }

                LuuPhien(phien);
                txtOTP.Text = "";
                ChuyenBuoc(1);

                HienThiThongBao(
                    "Nếu thông tin hợp lệ, mã xác minh đã được gửi tới email đã đăng ký. " +
                    "Vui lòng kiểm tra hộp thư. Nếu không nhận được mã, vui lòng liên hệ hỗ trợ.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi gửi OTP khôi phục tài khoản. Loại lỗi: {0}",
                    ex.GetType().Name);

                HienThiThongBao(
                    "Không thể xử lý yêu cầu lúc này. Vui lòng thử lại sau.",
                    false);
            }
            finally
            {
                ChoToiThieu(dongHo, 500);
            }
        }

        protected void btnXacNhanOTP_Click(object sender, EventArgs e)
        {
            Stopwatch dongHo = Stopwatch.StartNew();
            AnThongBao();

            if (!Page.IsValid)
                return;

            PhienQuenMatKhau phien = LayPhien();

            if (phien == null || phien.MaYeuCau == Guid.Empty)
            {
                XoaPhien();
                ChuyenBuoc(0);
                HienThiThongBao(
                    "Phiên xác minh không còn hiệu lực. Vui lòng thực hiện lại.",
                    false);
                return;
            }

            try
            {
                CheDoKhoiPhuc cheDo = phien.CheDo;
                string mucDich = cheDo == CheDoKhoiPhuc.MatKhau
                    ? OTPBLL.MucDichDatLaiMatKhau
                    : OTPBLL.MucDichKhoiPhucTenDangNhap;

                OTPDTO otp;

                bool ketQua = otpBLL.XacNhanOTPKhoiPhuc(
                    phien.MaYeuCau,
                    txtOTP.Text,
                    mucDich,
                    out otp,
                    out _);

                bool hopLe =
                    ketQua &&
                    otp != null &&
                    string.Equals(otp.MucDich, mucDich, StringComparison.Ordinal) &&
                    otp.DaXacThuc &&
                    !otp.DaHuy &&
                    otp.HetHanLuc > DateTime.UtcNow &&
                    otp.MaTaiKhoan == phien.MaTaiKhoan &&
                    string.Equals(otp.VaiTro, phien.VaiTro, StringComparison.Ordinal) &&
                    otp.MaHoSo == phien.MaHoSo &&
                    string.Equals(
                        otp.EmailNhan,
                        phien.EmailNhan,
                        StringComparison.OrdinalIgnoreCase);

                if (cheDo == CheDoKhoiPhuc.MatKhau)
                {
                    hopLe = hopLe && !otp.DaSuDung;
                }
                else
                {
                    // Grant khôi phục username phải bị tiêu thụ trong transaction.
                    hopLe = hopLe &&
                        otp.DaSuDung &&
                        !string.IsNullOrWhiteSpace(phien.TenDangNhap);
                }

                if (!hopLe)
                {
                    HienThiThongBao(
                        "Mã xác minh không hợp lệ hoặc đã hết hiệu lực.",
                        false);
                    return;
                }

                if (cheDo == CheDoKhoiPhuc.MatKhau)
                {
                    phien.PhienBanTaiKhoan = otp.PhienBanTaiKhoan;
                    phien.HetHanLuc = otp.HetHanLuc;
                    phien.DaXacThuc = true;
                    LuuPhien(phien);

                    txtOTP.Text = "";
                    ChuyenBuoc(2);

                    HienThiThongBao(
                        "Xác minh thành công. Vui lòng đặt mật khẩu mới.",
                        true);
                }
                else
                {
                    phien.DaXacThuc = true;
                    LuuPhien(phien);

                    lblTenDangNhapKhoiPhuc.Text =
                        HttpUtility.HtmlEncode(phien.TenDangNhap);

                    txtOTP.Text = "";
                    ChuyenBuoc(2);

                    HienThiThongBao(
                        "Xác minh thành công. Tên đăng nhập của bạn đã được hiển thị.",
                        true);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi xác minh OTP khôi phục tài khoản. Loại lỗi: {0}",
                    ex.GetType().Name);

                HienThiThongBao(
                    "Không thể xác minh OTP lúc này. Vui lòng thử lại sau.",
                    false);
            }
            finally
            {
                ChoToiThieu(dongHo, 450);
            }
        }

        protected void btnGuiLaiOTP_Click(object sender, EventArgs e)
        {
            Stopwatch dongHo = Stopwatch.StartNew();
            AnThongBao();

            PhienQuenMatKhau phien = LayPhien();

            if (phien == null ||
                string.IsNullOrWhiteSpace(phien.Email) ||
                (phien.CheDo == CheDoKhoiPhuc.MatKhau &&
                 string.IsNullOrWhiteSpace(phien.TenDangNhap)))
            {
                XoaPhien();
                ChuyenBuoc(0);
                HienThiThongBao(
                    "Phiên xác minh không còn hiệu lực. Vui lòng thực hiện lại.",
                    false);
                return;
            }

            try
            {
                OTPDTO otp;

                if (phien.CheDo == CheDoKhoiPhuc.MatKhau)
                {
                    otpBLL.GuiOTPKhoiPhucMatKhau(
                        phien.TenDangNhap,
                        phien.Email,
                        Request.UserHostAddress,
                        out otp,
                        out _);
                }
                else
                {
                    otpBLL.GuiOTPKhoiPhucTenDangNhap(
                        phien.Email,
                        Request.UserHostAddress,
                        out otp,
                        out _);
                }

                // Chỉ thay grant khi thực sự có OTP mới.
                // Nếu bị cooldown/rate limit, giữ grant cũ còn hiệu lực.
                if (otp != null)
                {
                    phien.MaYeuCau = otp.MaYeuCau;
                    phien.MaTaiKhoan = otp.MaTaiKhoan;
                    phien.VaiTro = otp.VaiTro;
                    phien.MaHoSo = otp.MaHoSo;
                    phien.TenDangNhap = otp.TenDangNhap ?? phien.TenDangNhap;
                    phien.EmailNhan = otp.EmailNhan;
                    phien.PhienBanTaiKhoan = otp.PhienBanTaiKhoan;
                    phien.HetHanLuc = null;
                    phien.DaXacThuc = false;
                    LuuPhien(phien);
                }

                txtOTP.Text = "";
                ChuyenBuoc(1);

                HienThiThongBao(
                    "Nếu thông tin hợp lệ, mã xác minh đã được gửi lại. " +
                    "Vui lòng kiểm tra hộp thư. Nếu không nhận được mã, vui lòng liên hệ hỗ trợ.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi gửi lại OTP khôi phục tài khoản. Loại lỗi: {0}",
                    ex.GetType().Name);

                HienThiThongBao(
                    "Không thể gửi lại mã lúc này. Vui lòng thử lại sau.",
                    false);
            }
            finally
            {
                ChoToiThieu(dongHo, 500);
            }
        }

        protected void btnQuayLaiNhap_Click(object sender, EventArgs e)
        {
            AnThongBao();

            PhienQuenMatKhau phien = LayPhien();

            if (phien != null)
            {
                if (phien.CheDo == CheDoKhoiPhuc.MatKhau)
                    txtTenDangNhap.Text = phien.TenDangNhap ?? "";

                txtEmail.Text = phien.Email ?? "";
            }

            XoaPhien();
            ChuyenBuoc(0);
        }

        protected void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            AnThongBao();

            if (!Page.IsValid)
                return;

            string matKhauMoi = txtMatKhauMoi.Text;
            string xacNhanMatKhau = txtXacNhanMatKhau.Text;

            if (matKhauMoi.Length < 8 || matKhauMoi.Length > 128)
            {
                HienThiThongBao(
                    "Mật khẩu mới phải từ 8 đến 128 ký tự.",
                    false);
                return;
            }

            if (!string.Equals(
                matKhauMoi,
                xacNhanMatKhau,
                StringComparison.Ordinal))
            {
                HienThiThongBao(
                    "Xác nhận mật khẩu không trùng khớp.",
                    false);
                return;
            }

            PhienQuenMatKhau phien = LayPhien();

            if (phien == null ||
                LayCheDo() != CheDoKhoiPhuc.MatKhau ||
                !phien.DaXacThuc ||
                !phien.HetHanLuc.HasValue ||
                phien.HetHanLuc.Value <= DateTime.UtcNow ||
                phien.MaYeuCau == Guid.Empty ||
                phien.MaTaiKhoan <= 0 ||
                phien.MaHoSo <= 0 ||
                string.IsNullOrWhiteSpace(phien.VaiTro) ||
                string.IsNullOrWhiteSpace(phien.EmailNhan))
            {
                XoaPhien();
                ChuyenBuoc(0);
                HienThiThongBao(
                    "Phiên đặt lại mật khẩu đã hết hiệu lực. Vui lòng thực hiện lại.",
                    false);
                return;
            }

            bool ketQua;
            string thongBao;

            try
            {
                ketQua = taiKhoanBLL.DatLaiMatKhauBangOTPKhoiPhuc(
                    phien.MaYeuCau,
                    phien.MaTaiKhoan,
                    phien.VaiTro,
                    phien.MaHoSo,
                    phien.EmailNhan,
                    phien.PhienBanTaiKhoan,
                    matKhauMoi,
                    xacNhanMatKhau,
                    out thongBao);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Lỗi đặt lại mật khẩu khôi phục tài khoản. Loại lỗi: {0}",
                    ex.GetType().Name);

                XoaPhien();
                ChuyenBuoc(0);
                HienThiThongBao(
                    "Không thể đặt lại mật khẩu. Vui lòng thực hiện lại quy trình.",
                    false);
                return;
            }

            // Reset grant chỉ dùng một lần, kể cả khi ghi thất bại.
            XoaPhien();

            if (!ketQua)
            {
                ChuyenBuoc(0);
                HienThiThongBao(
                    string.IsNullOrWhiteSpace(thongBao)
                        ? "Không thể đặt lại mật khẩu. Vui lòng thực hiện lại quy trình."
                        : thongBao,
                    false);
                return;
            }

            // Không tự động đăng nhập.
            PhienDangNhap.XoaCookieChuyenTiep(Context);
            Session.Abandon();

            Response.Redirect(
                ResolveUrl("~/Login.aspx?reset=thanhcong"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnDungMatKhauNgay_Click(object sender, EventArgs e)
        {
            AnThongBao();

            PhienQuenMatKhau phien = LayPhien();

            if (phien != null)
            {
                txtTenDangNhap.Text = phien.TenDangNhap ?? "";
                txtEmail.Text = phien.Email ?? "";
            }

            DatCheDo(CheDoKhoiPhuc.MatKhau);
            XoaPhien();
            ChuyenBuoc(0);

            HienThiThongBao(
                "Vui lòng nhận mã xác minh mới để đặt lại mật khẩu.",
                true);
        }

        private void KhoiPhucBuoc()
        {
            CheDoKhoiPhuc cheDo = LayCheDo();
            PhienQuenMatKhau phien = LayPhien();

            if (phien == null || phien.CheDo != cheDo)
            {
                if (phien != null)
                    XoaPhien();

                ChuyenBuoc(0);
                return;
            }

            if (phien.DaXacThuc)
            {
                if (cheDo == CheDoKhoiPhuc.MatKhau &&
                    phien.HetHanLuc.HasValue &&
                    phien.HetHanLuc.Value > DateTime.UtcNow &&
                    phien.MaTaiKhoan > 0 &&
                    phien.MaHoSo > 0 &&
                    !string.IsNullOrWhiteSpace(phien.VaiTro) &&
                    !string.IsNullOrWhiteSpace(phien.EmailNhan))
                {
                    ChuyenBuoc(2);
                    return;
                }

                if (cheDo == CheDoKhoiPhuc.TenDangNhap &&
                    !string.IsNullOrWhiteSpace(phien.TenDangNhap))
                {
                    lblTenDangNhapKhoiPhuc.Text =
                        HttpUtility.HtmlEncode(phien.TenDangNhap);
                    ChuyenBuoc(2);
                    return;
                }

                XoaPhien();
                ChuyenBuoc(0);
                HienThiThongBao(
                    "Phiên đặt lại mật khẩu đã hết hiệu lực. Vui lòng thực hiện lại.",
                    false);
                return;
            }

            if (phien.MaYeuCau != Guid.Empty)
            {
                ChuyenBuoc(1);
                return;
            }

            XoaPhien();
            ChuyenBuoc(0);
        }

        private void ChuyenBuoc(int chiSo)
        {
            PhienQuenMatKhau phien = LayPhien();
            CheDoKhoiPhuc cheDo = phien != null ? phien.CheDo : LayCheDo();

            mvQuenMatKhau.ActiveViewIndex = chiSo == 2 && cheDo == CheDoKhoiPhuc.TenDangNhap
                ? 3
                : chiSo;

            CapNhatChiBaoBuoc(chiSo);
        }

        private void CapNhatChiBaoBuoc(int chiSo)
        {
            pnlBuoc1.CssClass = chiSo > 0 ? "step done" : "step active";

            pnlBuoc2.CssClass = chiSo == 1
                ? "step active"
                : chiSo > 1 ? "step done" : "step";

            pnlBuoc3.CssClass = chiSo == 2 ? "step active" : "step";
        }

        private void ApDungCheDoGiaoDien()
        {
            CheDoKhoiPhuc cheDo = LayCheDo();
            bool matKhau = cheDo == CheDoKhoiPhuc.MatKhau;
            PhienQuenMatKhau phien = LayPhien();

            bool dangHienThiThanhCong =
                cheDo == CheDoKhoiPhuc.TenDangNhap &&
                phien != null &&
                phien.DaXacThuc;

            pnlCheDo.Visible = !dangHienThiThanhCong;

            pnlNhapTenDangNhap.Visible = matKhau;
            txtTenDangNhap.Enabled = matKhau;
            rfvTenDangNhap.Enabled = matKhau;

            lblTieuDeBuoc1.Text = "Khôi phục tài khoản";

            lblMoTaBuoc1.Text = matKhau
                ? "Nhập tên đăng nhập và email đã xác minh để đặt lại mật khẩu."
                : "Nhập email đã xác minh để nhận lại tên đăng nhập.";

            lblNhanEmail.Text = matKhau
                ? "Email đã xác minh"
                : "Email đã xác minh trong hồ sơ";

            lblBuoc1.Text = matKhau ? "Thông tin" : "Email";
            lblBuoc2.Text = "Xác minh";
            lblBuoc3.Text = matKhau ? "Mật khẩu" : "Tên đăng nhập";

            btnCheDoMatKhau.CssClass = matKhau
                ? "mode-btn active"
                : "mode-btn";

            btnCheDoTenDangNhap.CssClass = matKhau
                ? "mode-btn"
                : "mode-btn active";
        }

        private CheDoKhoiPhuc LayCheDo()
        {
            return string.Equals(
                Session[KhoaCheDo] as string,
                "TenDangNhap",
                StringComparison.Ordinal)
                ? CheDoKhoiPhuc.TenDangNhap
                : CheDoKhoiPhuc.MatKhau;
        }

        private void DatCheDo(CheDoKhoiPhuc cheDo)
        {
            Session[KhoaCheDo] = cheDo == CheDoKhoiPhuc.TenDangNhap
                ? "TenDangNhap"
                : "MatKhau";
        }

        private PhienQuenMatKhau LayPhien()
        {
            return Session[KhoaPhien] as PhienQuenMatKhau;
        }

        private void LuuPhien(PhienQuenMatKhau phien)
        {
            Session[KhoaPhien] = phien;
        }

        private void XoaPhien()
        {
            Session.Remove(KhoaPhien);
        }

        private void HienThiThongBao(string noiDung, bool thanhCong)
        {
            lblThongBao.Visible = true;
            lblThongBao.Text = HttpUtility.HtmlEncode(noiDung);
            lblThongBao.CssClass = thanhCong
                ? "page-message success"
                : "page-message error";
        }

        private void AnThongBao()
        {
            lblThongBao.Visible = false;
            lblThongBao.Text = "";
        }

        private static void ChoToiThieu(Stopwatch dongHo, int miliGiay)
        {
            int conLai = miliGiay - (int)dongHo.ElapsedMilliseconds;
            if (conLai > 0)
                System.Threading.Thread.Sleep(conLai);
        }
    }
}
