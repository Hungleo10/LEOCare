
using QLPhongKham.BLL;
using QLPhongKham.DAL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.BacSi
{
    public partial class KeDonThuoc : TrangBacSi
    {
        private readonly DonThuocBLL donThuocBLL = new DonThuocBLL();
        private bool daGhiDonThuoc;
        private bool daLoiDoc;
        private string thongBaoLoiGhi;

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!daLoiDoc)
            {
                try
                {
                    int? maDon = null;
                    if (mvKeDonThuoc.ActiveViewIndex > 0)
                    {
                        if (!int.TryParse(hfMaDonThuoc.Value, out int ma) || ma <= 0)
                            throw new LoiNghiepVuDonThuoc("Mã đơn thuốc không hợp lệ.");
                        maDon = ma;
                    }

                    var danhSach = donThuocBLL.LayTrangKeDonChoBacSi(
                        TaiKhoanDaXacMinh.MaTaiKhoan, maDon, out var phieuKham, out var don, out var chiTiet);

                    HienThiDanhSachPhieuKham(phieuKham);
                    HienThiDanhSachDonThuoc(danhSach);
                    if (don != null)
                        HienThiDonDangChon(don, chiTiet);
                    else
                        XoaDonDangChon();
                }
                catch (Exception ex)
                {
                    BaoLoiDoc(ex);
                }
            }

            CapNhatThanhTienTrinh();
            if (ScriptManager.GetCurrent(this)?.IsInAsyncPostBack == true)
                upKeDonThuoc.Update();
            base.OnPreRender(e);
        }


        private void HienThiDanhSachPhieuKham(List<PhieuKhamDonThuocDTO> danhSach)
        {
            string maPhieuDangChon = ddlPhieuKham.SelectedValue;
            ddlPhieuKham.Items.Clear();

            ddlPhieuKham.Items.Add(
                new ListItem(
                    "-- Chọn phiếu khám chưa kê đơn --",
                    ""
                )
            );

            lblChoKe.Text = danhSach.Count.ToString();
            foreach (PhieuKhamDonThuocDTO phieu in danhSach)
            {
                string noiDung =
                    "Phiếu #" + phieu.MaPhieuKham +
                    " - " + phieu.TenBenhNhan +
                    " - " + phieu.NgayKham.ToString("dd/MM/yyyy");

                ddlPhieuKham.Items.Add(
                    new ListItem(
                        noiDung,
                        phieu.MaPhieuKham.ToString()
                    )
                );
            }
            if (ddlPhieuKham.Items.FindByValue(maPhieuDangChon) != null)
                ddlPhieuKham.SelectedValue = maPhieuDangChon;
            else if (!string.IsNullOrEmpty(maPhieuDangChon))
                txtGhiChu.Text = "";
        }

        protected void btnThemThuoc_Click(object sender, EventArgs e)
        {

            lblThongBao.Visible = false;
            if (MaChiTietSua > 0) { LuuDongThuoc(); return; }

            // 2. Kiểm tra đơn thuốc đang chọn
            if (!int.TryParse(
                hfMaDonThuoc.Value,
                out int maDonThuoc) ||
                maDonThuoc <= 0)
            {
                HienThiThongBao(
                    "Vui lòng chọn đơn thuốc cần kê.", false);
                return;
            }

            // 3. Kiểm tra thuốc
            if (!int.TryParse(
                ddlThuoc.SelectedValue,
                out int maThuoc) ||
                maThuoc <= 0)
            {
                HienThiThongBao(
                    "Vui lòng chọn thuốc.", false);
                return;
            }

            // 4. Kiểm tra số lượng
            if (!int.TryParse(
                txtSoLuong.Text.Trim(),
                out int soLuong) ||
                soLuong <= 0)
            {
                HienThiThongBao(
                    "Số lượng thuốc phải là số nguyên lớn hơn 0.",
                    false);
                return;
            }

            try
            {
                // 5. Tạo đối tượng chi tiết đơn thuốc
                ChiTietDonThuocDTO chiTiet =
                    new ChiTietDonThuocDTO
                    {
                        MaDonThuoc = maDonThuoc,
                        MaThuoc = maThuoc,
                        SoLuong = soLuong,
                        CachDung = txtCachDung.Text.Trim()
                    };

                // 6. Gọi BLL xử lý nghiệp vụ
                ChiTietDonThuocBLL bll =
                    new ChiTietDonThuocBLL();

                bool ketQua = bll.ThemThuocChoBacSi(
                    chiTiet, TaiKhoanDaXacMinh.MaTaiKhoan);

                if (ketQua)
                {
                    daGhiDonThuoc = true;
                    mvKeDonThuoc.ActiveViewIndex = 1;
                    DatLaiFormThuoc();
                    HienThiThongBao(
                        "Đã thêm thuốc vào đơn thành công!",
                        true);
                }
                else
                {
                    HienThiThongBao(
                        "Không thể thêm thuốc vào đơn.",
                        false);
                }
            }
            catch (Exception ex)
            {
                BaoLoiChinhSua(ex);
            }
        }


        protected void btnTaoDon_Click(object sender, EventArgs e)
        {
            lblThongBao.Visible = false;

            int maTaiKhoan = TaiKhoanDaXacMinh.MaTaiKhoan;

            if (!int.TryParse(
                ddlPhieuKham.SelectedValue,
                out int maPhieuKham) ||
                maPhieuKham <= 0)
            {
                HienThiThongBao(
                    "Vui lòng chọn phiếu khám cần kê đơn.", false);
                return;
            }

            try
            {
                DonThuocDTO donThuoc = new DonThuocDTO
                {
                    MaPhieuKham = maPhieuKham,
                    NgayKeDon = DateTime.Now,
                    GhiChu = txtGhiChu.Text.Trim()
                };

                bool ketQua = donThuocBLL.TaoDonThuocChoBacSi(
                    donThuoc, maTaiKhoan);

                if (!ketQua)
                {
                    HienThiThongBao(
                        "Không thể tạo đơn thuốc. Phiếu khám có thể đã được kê đơn.",
                        false);
                    return;
                }
                daGhiDonThuoc = true;
            }
            catch (Exception ex)
            {
                BaoLoiChinhSua(ex);
                return;
            }

            try
            {
                var donVuaTao = donThuocBLL.LayDanhSachDonThuocCuaBacSi(maTaiKhoan)
                    .Find(x => x.MaPhieuKham == maPhieuKham);
                if (donVuaTao == null)
                    throw new UnauthorizedAccessException();

                DatLaiFormThuoc();
                hfMaDonThuoc.Value = donVuaTao.MaDonThuoc.ToString();
                mvKeDonThuoc.ActiveViewIndex = 1;
                txtGhiChu.Text = "";
                HienThiThongBao("Tạo đơn thuốc thành công! Tiếp tục thêm thuốc vào đơn.", true);
            }
            catch (Exception ex)
            {
                BaoLoiDoc(ex);
            }
        }

        private void CapNhatThanhTienTrinh()
        {
            lblTieuDe.Text = mvKeDonThuoc.ActiveViewIndex == 0 ? "Kê đơn mới" :
                mvKeDonThuoc.ActiveViewIndex == 1 ? "Kê thuốc cho bệnh nhân" : "Chi tiết đơn thuốc";
        }

        private void VeKeDonMoi()
        {
            XoaDonDangChon();
            ddlPhieuKham.ClearSelection();
            txtGhiChu.Text = "";
        }

        protected void btnKeDonMoi_Click(object sender, EventArgs e)
        {
            VeKeDonMoi();
        }

        private void HienThiThongBao(string noiDung, bool thanhCong)
        {
            lblThongBao.Visible = true;
            lblThongBao.Text =
                System.Web.HttpUtility.HtmlEncode(noiDung);

            lblThongBao.ForeColor = thanhCong
                ? System.Drawing.Color.FromArgb(21, 155, 131)
                : System.Drawing.Color.FromArgb(207, 70, 82);
        }

        private void HienThiDanhSachDonThuoc(List<DonThuocDTO> danhSach)
        {
            lblTongDon.Text = danhSach.Count.ToString();
            lblDaKe.Text = danhSach.Count(x => x.TrangThai == "HoanTat").ToString();
            gvDonThuoc.DataSource = danhSach;
            gvDonThuoc.DataBind();
        }

        protected void gvDonThuoc_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "XemChiTiet")
                return;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out int maDonThuoc) || maDonThuoc <= 0)
            {
                XoaDonDangChon();
                HienThiThongBao(
                    "Mã đơn thuốc không hợp lệ.",
                    false);
                return;
            }

            XoaDonDangChon();
            hfMaDonThuoc.Value = maDonThuoc.ToString();
            mvKeDonThuoc.ActiveViewIndex = 1;
        }

        private void TaiDanhSachThuoc(ChiTietDonThuocHienThiDTO dongDangSua)
        {
            string maThuocDangChon = ddlThuoc.SelectedValue;
            ddlThuoc.Items.Clear();

            ddlThuoc.Items.Add(
                new ListItem("-- Chọn thuốc --", "")
            );

            ThuocBLL bll = new ThuocBLL();

            List<ThuocDTO> danhSach = bll.LayDanhSach();

            foreach (ThuocDTO thuoc in danhSach)
            {
                // Chỉ hiển thị thuốc còn tồn kho
                if (thuoc.SoLuongTon <= 0)
                    continue;

                string noiDung =
                    thuoc.TenThuoc +
                    " (" + thuoc.DonViTinh + ")" +
                    " - Tồn kho: " + thuoc.SoLuongTon;

                ddlThuoc.Items.Add(
                    new ListItem(
                        noiDung,
                        thuoc.MaThuoc.ToString()
                    ));
            }

            if (dongDangSua != null)
            {
                string maThuocCu = dongDangSua.MaThuoc.ToString();
                if (ddlThuoc.Items.FindByValue(maThuocCu) == null)
                    ddlThuoc.Items.Add(new ListItem(dongDangSua.TenThuoc, maThuocCu));
            }

            if (ddlThuoc.Items.FindByValue(maThuocDangChon) != null)
                ddlThuoc.SelectedValue = maThuocDangChon;
        }

        private bool ThuDocDonDangChon(out DonThuocDTO don, out List<ChiTietDonThuocHienThiDTO> chiTiet)
        {
            don = null;
            chiTiet = null;
            try
            {
                if (!int.TryParse(hfMaDonThuoc.Value, out int maDonThuoc) || maDonThuoc <= 0)
                    throw new LoiNghiepVuDonThuoc("Mã đơn thuốc không hợp lệ.");

                don = donThuocBLL.LayDonVaChiTietChoBacSi(
                    TaiKhoanDaXacMinh.MaTaiKhoan, maDonThuoc, out chiTiet);
                return true;
            }
            catch (Exception ex)
            {
                BaoLoiDoc(ex);
                return false;
            }
        }

        private void HienThiDonDangChon(DonThuocDTO donThuoc, List<ChiTietDonThuocHienThiDTO> danhSach)
        {
            bool laBanNhap = donThuoc.TrangThai == "BanNhap";
            if (!laBanNhap && donThuoc.TrangThai != "HoanTat")
            {
                XoaDonDangChon();
                HienThiThongBao("Trạng thái đơn thuốc không hợp lệ.", false);
                return;
            }

            if (!laBanNhap)
            {
                DatLaiFormThuoc();
                mvKeDonThuoc.ActiveViewIndex = 2;
            }

            ChiTietDonThuocHienThiDTO dongDangSua = null;
            if (MaChiTietSua > 0)
            {
                dongDangSua = danhSach.Find(x => x.MaChiTiet == MaChiTietSua);
                if (dongDangSua == null || dongDangSua.MaThuoc != MaThuocLucMoForm)
                {
                    dongDangSua = null;
                    DatLaiFormThuoc();
                    HienThiThongBao("Dòng thuốc không còn trong đơn hoặc đã đổi loại. Vui lòng chọn lại.", false);
                }
            }

            pnlDonDangChon.Visible = true;
            lblMaDonDangChon.Text = "Phiếu #" + donThuoc.MaPhieuKham;
            lblSoThuoc.Text = "Đã thêm " + danhSach.Select(x => x.MaThuoc).Distinct().Count() +
                " loại thuốc (" + danhSach.Count + " dòng).";
            btnDenKiemTra.Enabled = laBanNhap && danhSach.Count > 0 && MaChiTietSua == 0;

            if (mvKeDonThuoc.ActiveViewIndex == 1)
                TaiDanhSachThuoc(dongDangSua);

            lblReviewMaDon.Text =
                "#" + donThuoc.MaDonThuoc;

            lblReviewTenBenhNhan.Text =
                string.IsNullOrWhiteSpace(donThuoc.TenBenhNhan)
                ? "Không có thông tin"
                : System.Web.HttpUtility.HtmlEncode(
                    donThuoc.TenBenhNhan);

            lblReviewMaPhieu.Text =
                "#" + donThuoc.MaPhieuKham;

            lblReviewNgayKe.Text =
                donThuoc.NgayKeDon.ToString("dd/MM/yyyy HH:mm");

            lblReviewGhiChu.Text =
                string.IsNullOrWhiteSpace(donThuoc.GhiChu)
                ? "Không có"
                : System.Web.HttpUtility.HtmlEncode(donThuoc.GhiChu);

            lblReviewTrangThai.Text = laBanNhap
                ? "Chưa hoàn tất"
                : "Đã hoàn tất";

            gvChiTietDonThuoc.Columns[4].Visible = laBanNhap;
            gvChiTietDonThuoc.DataSource = danhSach;
            gvChiTietDonThuoc.DataBind();
            btnMoLaiDon.Visible = donThuoc.TrangThai == "HoanTat";
            btnXacNhanHoanTat.Text = "Lưu và hoàn tất";

            pnlHuongDan.Visible = laBanNhap;
            btnKeDonMoi.Visible = !laBanNhap;
            btnQuayLaiKeThuoc.Visible = laBanNhap;
            btnQuayLaiKeThuoc.Text = "Thêm thuốc";

            btnXacNhanHoanTat.Visible = laBanNhap;

            btnXacNhanHoanTat.Enabled =
                laBanNhap && danhSach.Count > 0;
        }
        protected void btnDenKiemTra_Click(
    object sender, EventArgs e)
        {
            lblThongBao.Visible = false;

            if (!ThuDocDonDangChon(out var donThuoc, out var chiTiet))
                return;

            if (donThuoc.TrangThai != "BanNhap")
            {
                HienThiThongBao(
                    "Đơn thuốc không hợp lệ.", false);
                return;
            }

            if (chiTiet.Count == 0)
            {
                HienThiThongBao(
                    "Vui lòng thêm ít nhất một thuốc vào đơn.",
                    false);
                return;
            }

            mvKeDonThuoc.ActiveViewIndex = 2;
        }
        protected void btnQuayLaiKeThuoc_Click(
                object sender, EventArgs e)
        {
            lblThongBao.Visible = false;

            if (!ThuDocDonDangChon(out var donThuoc, out _))
                return;

            if (donThuoc.TrangThai != "BanNhap")
            {
                HienThiThongBao(
                    "Đơn thuốc không thể chỉnh sửa.",
                    false);
                return;
            }

            DatLaiFormThuoc();
            mvKeDonThuoc.ActiveViewIndex = 1;
        }

        protected void btnXacNhanHoanTat_Click(
            object sender, EventArgs e)
        {
            lblThongBao.Visible = false;

            if (!int.TryParse(
                hfMaDonThuoc.Value,
                out int maDonThuoc) ||
                maDonThuoc <= 0)
            {
                HienThiThongBao(
                    "Mã đơn thuốc không hợp lệ.",
                    false);
                return;
            }

            try
            {
                bool ketQua = donThuocBLL.XacNhanDonThuocChoBacSi(
                    maDonThuoc,
                    TaiKhoanDaXacMinh.MaTaiKhoan);

                if (!ketQua)
                {
                    HienThiThongBao(
                        "Không thể xác nhận đơn thuốc. " +
                        "Vui lòng kiểm tra lại trạng thái và danh sách thuốc.",
                        false);

                    return;
                }

                daGhiDonThuoc = true;
                VeKeDonMoi();

                HienThiThongBao(
                    "Đã hoàn tất kê đơn thuốc thành công!",
                    true);
            }
            catch (Exception ex)
            {
                BaoLoiChinhSua(ex);
            }
        }


        private int MaChiTietSua
        {
            get { return ViewState["MaChiTietSua"] is int id ? id : 0; }
            set { ViewState["MaChiTietSua"] = value; }
        }

        private int? MaThuocLucMoForm
        {
            get => ViewState["MaThuocLucMoForm"] as int?;
            set => ViewState["MaThuocLucMoForm"] = value;
        }

        private void DatLaiFormThuoc()
        {
            MaChiTietSua = 0;
            MaThuocLucMoForm = null;
            if (ddlThuoc.Items.Count > 0) ddlThuoc.SelectedIndex = 0;
            txtSoLuong.Text = txtCachDung.Text = "";
            btnThemThuoc.Text = "Thêm thuốc vào đơn";
            btnHuySua.Visible = false;
        }

        protected void btnMoLaiDon_Click(object sender, EventArgs e)
        {
            if (!ThuDocDonDangChon(out var don, out _))
                return;

            try
            {
                if (don.TrangThai != "HoanTat" ||
                    !donThuocBLL.MoLaiDonThuocChoBacSi(don.MaDonThuoc, TaiKhoanDaXacMinh.MaTaiKhoan))
                {
                    HienThiThongBao("Không thể mở lại đơn thuốc.", false);
                    return;
                }
                daGhiDonThuoc = true;
                DatLaiFormThuoc();
                mvKeDonThuoc.ActiveViewIndex = 2;
                HienThiThongBao("Đã mở lại đơn. Hãy xác nhận lại sau khi chỉnh sửa.", true);
            }
            catch (Exception ex) { BaoLoiChinhSua(ex); }
        }

        protected void gvChiTietDonThuoc_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SuaThuoc" && e.CommandName != "XoaThuoc") return;
            if (!ThuDocDonDangChon(out var don, out var chiTiet))
                return;

            try
            {
                if (don.TrangThai != "BanNhap" ||
                    !int.TryParse(Convert.ToString(e.CommandArgument), out int ma) || ma <= 0)
                {
                    HienThiThongBao("Không thể chỉnh sửa đơn thuốc này.", false);
                    return;
                }
                var ct = chiTiet.Find(x => x.MaChiTiet == ma);
                if (ct == null) { HienThiThongBao("Không tìm thấy dòng thuốc.", false); return; }
                if (e.CommandName == "XoaThuoc")
                {
                    if (!new ChiTietDonThuocBLL().XoaThuocChoBacSi(
                        don.MaDonThuoc, ma, TaiKhoanDaXacMinh.MaTaiKhoan))
                    { HienThiThongBao("Không thể xóa thuốc.", false); return; }
                    daGhiDonThuoc = true;
                    HienThiThongBao("Đã xóa thuốc khỏi đơn.", true);
                    return;
                }
                DatLaiFormThuoc();
                string maThuocCu = ct.MaThuoc.ToString();
                if (ddlThuoc.Items.FindByValue(maThuocCu) == null)
                    ddlThuoc.Items.Add(new ListItem(ct.TenThuoc, maThuocCu));
                ddlThuoc.SelectedValue = maThuocCu;
                MaChiTietSua = ma;
                MaThuocLucMoForm = ct.MaThuoc;
                txtSoLuong.Text = ct.SoLuong.ToString();
                txtCachDung.Text = ct.CachDung ?? "";
                btnThemThuoc.Text = "Lưu dòng thuốc";
                btnHuySua.Visible = true;
                mvKeDonThuoc.ActiveViewIndex = 1;
            }
            catch (Exception ex) { BaoLoiChinhSua(ex); }
        }

        private void LuuDongThuoc()
        {
            if (!ThuDocDonDangChon(out var don, out var chiTiet))
                return;

            try
            {
                if (don.TrangThai != "BanNhap" || !MaThuocLucMoForm.HasValue ||
                    !chiTiet.Any(x => x.MaChiTiet == MaChiTietSua))
                { HienThiThongBao("Dòng thuốc không hợp lệ.", false); return; }
                if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
                { HienThiThongBao("Số lượng phải là số nguyên dương.", false); return; }
                if (!int.TryParse(ddlThuoc.SelectedValue, out int maThuoc) || maThuoc <= 0)
                { HienThiThongBao("Vui lòng chọn thuốc.", false); return; }
                var ct = new ChiTietDonThuocDTO
                {
                    MaChiTiet = MaChiTietSua,
                    MaDonThuoc = don.MaDonThuoc,
                    MaThuoc = maThuoc,
                    SoLuong = sl,
                    CachDung = txtCachDung.Text.Trim()
                };
                if (!new ChiTietDonThuocBLL().CapNhatThuocChoBacSi(
                    ct, TaiKhoanDaXacMinh.MaTaiKhoan, MaThuocLucMoForm))
                { HienThiThongBao("Không thể cập nhật thuốc.", false); return; }
                daGhiDonThuoc = true;
                DatLaiFormThuoc();
                mvKeDonThuoc.ActiveViewIndex = 2;
                HienThiThongBao("Đã cập nhật dòng thuốc.", true);
            }
            catch (Exception ex) { BaoLoiChinhSua(ex); }
        }

        protected void btnHuySua_Click(object sender, EventArgs e)
        {
            DatLaiFormThuoc();
            mvKeDonThuoc.ActiveViewIndex = 2;
        }

        private void XoaDonDangChon()
        {
            DatLaiFormThuoc();
            hfMaDonThuoc.Value = "";
            mvKeDonThuoc.ActiveViewIndex = 0;
            pnlDonDangChon.Visible = false;
            ddlThuoc.Items.Clear();
            lblMaDonDangChon.Text = lblSoThuoc.Text = "";
            lblReviewMaDon.Text = lblReviewTenBenhNhan.Text = lblReviewMaPhieu.Text = "";
            lblReviewNgayKe.Text = lblReviewGhiChu.Text = lblReviewTrangThai.Text = "";
            btnDenKiemTra.Enabled = btnXacNhanHoanTat.Enabled = false;
            btnMoLaiDon.Visible = false;
            gvChiTietDonThuoc.DataSource = null;
            gvChiTietDonThuoc.DataBind();
        }

        private void XoaDuLieuKeDon()
        {
            XoaDonDangChon();
            ddlPhieuKham.Items.Clear();
            txtGhiChu.Text = "";
            lblTongDon.Text = lblDaKe.Text = lblChoKe.Text = "";
            gvDonThuoc.DataSource = null;
            gvDonThuoc.DataBind();
        }

        private void BaoLoiDoc(Exception ex)
        {
            daLoiDoc = true;
            XoaDuLieuKeDon();

            string thongBao;
            if (ex is UnauthorizedAccessException)
                thongBao = "Không tìm thấy dữ liệu hoặc bạn không có quyền xem.";
            else if (ex is LoiNghiepVuDonThuoc)
                thongBao = ex.Message;
            else
            {
                System.Diagnostics.Trace.TraceError("Lỗi đọc đơn thuốc: {0}", ex.GetType().Name);
                thongBao = "Không thể tải dữ liệu kê đơn.";
            }

            if (daGhiDonThuoc)
                thongBao = "Đã lưu thay đổi nhưng chưa tải lại được dữ liệu. Không cần thực hiện lại thao tác.";
            HienThiThongBao(thongBaoLoiGhi ?? thongBao, false);
        }

        private void BaoLoiChinhSua(Exception ex)
        {
            if (ex is UnauthorizedAccessException)
                BaoLoiDoc(ex);
            else if (ex is LoiNghiepVuDonThuoc)
                HienThiThongBao(ex.Message, false);
            else
            {
                System.Diagnostics.Trace.TraceError("Lỗi thao tác đơn thuốc: {0}", ex.GetType().Name);
                thongBaoLoiGhi = daGhiDonThuoc
                    ? "Đã lưu thay đổi nhưng chưa tải lại được dữ liệu. Không cần thực hiện lại thao tác."
                    : "Không thể xác nhận kết quả thao tác. Vui lòng kiểm tra lại đơn thuốc.";
                HienThiThongBao(thongBaoLoiGhi, false);
            }
        }
    }
}
