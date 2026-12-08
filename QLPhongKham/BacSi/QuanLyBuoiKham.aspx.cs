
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
    public partial class QuanLyBuoiKham : TrangBacSi
    {
        private readonly PhieuKhamBLL phieuKhamBLL =
            new PhieuKhamBLL();

        private bool daLuuKetQua;
        private bool daTuChoiGhi;
        private string thongBaoLoiGhi;
        private int? maLichMoiMo;
        private const string KhoaBanSaoBuoiKham = "LEOCare.BanSaoBuoiKham";
        private const int SoBanSaoToiDa = 16;

        private string MaBanSaoBuoiKham
        {
            get => ViewState["MaBanSaoBuoiKham"] as string;
            set => ViewState["MaBanSaoBuoiKham"] = value;
        }

        private LichHenDTO LayLichDaHienThi()
        {
            string ma = MaBanSaoBuoiKham;
            var cacBanSao = Session[KhoaBanSaoBuoiKham] as Dictionary<string, LichHenDTO>;
            return ma != null && cacBanSao != null && cacBanSao.TryGetValue(ma, out var lich)
                ? lich : null;
        }

        private void LuuLichDaHienThi(LichHenDTO lich)
        {
            var cacBanSao = Session[KhoaBanSaoBuoiKham] as Dictionary<string, LichHenDTO>
                ?? new Dictionary<string, LichHenDTO>(StringComparer.Ordinal);
            if (cacBanSao.Count >= SoBanSaoToiDa)
                cacBanSao.Remove(cacBanSao.Keys.First());
            MaBanSaoBuoiKham = Guid.NewGuid().ToString("N");
            cacBanSao.Add(MaBanSaoBuoiKham, lich);
            Session[KhoaBanSaoBuoiKham] = cacBanSao;
        }

        private int? MaLichXemKetQua
        {
            get { return ViewState["MaLichXemKetQua"] as int?; }
            set { ViewState["MaLichXemKetQua"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!daTuChoiGhi)
                TaiDuLieuTruocKhiHienThi();

            if (ScriptManager.GetCurrent(this)?.IsInAsyncPostBack == true)
                upQuanLyBuoiKham.Update();
            base.OnPreRender(e);
        }

        private void TaiDuLieuTruocKhiHienThi()
        {
            try
            {
                var danhSach = phieuKhamBLL.LayTrangBuoiKhamChoBacSi(
                    TaiKhoanDaXacMinh.MaTaiKhoan, MaLichXemKetQua, out var ketQua);
                if (pnlBuoiKham.Visible)
                    HienThiLichDangKham(danhSach);
                else
                    XoaLichDangKham();

                HienThiDanhSachBuoiKham(danhSach);
                XoaKetQuaDangXem();
                if (ketQua != null)
                    HienThiKetQua(ketQua);

                if (daLuuKetQua)
                    BaoThongBao("Lưu kết quả khám thành công!");
            }
            catch (UnauthorizedAccessException)
            {
                XoaDuLieuBuoiKham();
                BaoLoiDoc("Không tìm thấy lịch khám hoặc bạn không có quyền xem.");
            }
            catch (Exception ex)
            {
                XoaDuLieuBuoiKham();
                System.Diagnostics.Trace.TraceError("Lỗi đọc buổi khám: {0}", ex.GetType().Name);
                BaoLoiDoc("Không thể tải dữ liệu buổi khám.");
            }
        }

        // Hiển thị danh sách buổi khám
        private void HienThiDanhSachBuoiKham(List<LichHenDTO> danhSach)
        {
            // Thống kê trước khi lọc
            lblTongBuoiKham.Text =
                danhSach.Count.ToString();

            lblChoKham.Text = danhSach.Count(
                lich => lich.TrangThai == "Đã xác nhận"
            ).ToString();

            lblDaHoanThanh.Text = danhSach.Count(
                lich => lich.TrangThai == "Đã hoàn thành"
            ).ToString();

            // Lọc theo ngày khám
            DateTime ngayLoc;

            if (!string.IsNullOrWhiteSpace(txtNgayLoc.Text)
                && DateTime.TryParse(
                    txtNgayLoc.Text, out ngayLoc))
            {
                danhSach = danhSach.Where(
                    lich => lich.NgayKham.Date == ngayLoc.Date
                ).ToList();
            }

            // Lọc theo trạng thái
            string trangThai = ddlTrangThai.SelectedValue;

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                danhSach = danhSach.Where(
                    lich => lich.TrangThai == trangThai
                ).ToList();
            }

            // Sắp xếp lịch khám
            danhSach = danhSach
                .OrderByDescending(lich => lich.NgayKham)
                .ThenBy(lich => lich.GioKham)
                .ToList();

            gvBuoiKham.DataSource = danhSach;
            gvBuoiKham.DataBind();
        }

        // Lọc danh sách
        protected void btnLoc_Click(object sender, EventArgs e)
        {
            // Bộ lọc được áp dụng trên dữ liệu đọc lại tại OnPreRender.
        }

        // Xóa bộ lọc
        protected void btnXemTatCa_Click(
            object sender, EventArgs e)
        {
            txtNgayLoc.Text = "";
            ddlTrangThai.SelectedIndex = 0;
        }

        // Mở popup khám bệnh
        protected void btnMoBuoiKham_Click(
            object sender, EventArgs e)
        {
            Button btn = sender as Button;

            if (btn == null)
                return;

            int maLichHen;

            if (!int.TryParse(
                btn.CommandArgument, out maLichHen) || maLichHen <= 0)
            {
                XoaLichDangKham();
                BaoThongBao("Mã lịch khám không hợp lệ.");
                return;
            }

            XoaLichDangKham();
            MaLichXemKetQua = null;
            maLichMoiMo = maLichHen;
            hdnMaLichHen.Value = maLichHen.ToString();
            pnlBuoiKham.Visible = true;
        }

        private void HienThiLichDangKham(List<LichHenDTO> danhSach)
        {
            var lichDaHienThi = LayLichDaHienThi();
            int? maLichHen = maLichMoiMo ?? lichDaHienThi?.MaLichHen;
            if (!maLichHen.HasValue)
            {
                XoaLichDangKham();
                BaoThongBao("Vui lòng mở lại buổi khám.");
                return;
            }

            var lich = danhSach.Find(x => x.MaLichHen == maLichHen.Value);
            if (lich == null)
                throw new UnauthorizedAccessException();
            if (lich.TrangThai != "Đã xác nhận" ||
                (!maLichMoiMo.HasValue && !lichDaHienThi.TrungThongTinBuoiKham(lich)))
            {
                XoaLichDangKham();
                BaoThongBao(thongBaoLoiGhi ?? "Thông tin lịch hẹn đã thay đổi. Vui lòng mở lại buổi khám.");
                return;
            }

            if (maLichMoiMo.HasValue)
                LuuLichDaHienThi(lich);

            // Hiển thị thông tin bệnh nhân
            lblTenBenhNhan.Text =
                Server.HtmlEncode(lich.TenBenhNhan ?? "");

            lblNgayKham.Text =
                lich.NgayKham.ToString("dd/MM/yyyy");

            lblGioKham.Text =
                lich.GioKham.ToString(@"hh\:mm");
        }

        // Đóng popup
        protected void btnDongPopup_Click(
            object sender, EventArgs e)
        {
            XoaLichDangKham();
        }

        protected void btnLuuKetQua_Click(object sender, EventArgs e)
        {
            var lichDaHienThi = LayLichDaHienThi();
            if (!pnlBuoiKham.Visible || lichDaHienThi == null ||
                !int.TryParse(hdnMaLichHen.Value, out int maLichHen) ||
                maLichHen != lichDaHienThi.MaLichHen)
            {
                XoaLichDangKham();
                BaoThongBao("Vui lòng mở lại buổi khám.");
                return;
            }

            // 3. Lấy dữ liệu từ form
            string trieuChung = txtTrieuChung.Text.Trim();
            string chanDoan = txtChanDoan.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim();

            // 4. Kiểm tra dữ liệu bắt buộc
            if (string.IsNullOrWhiteSpace(trieuChung)
                || string.IsNullOrWhiteSpace(chanDoan))
            {
                lblThongBao.Text =
                    "Vui lòng nhập đầy đủ triệu chứng và chẩn đoán.";

                pnlBuoiKham.Visible = true;
                return;
            }

            // 5. Kiểm tra độ dài dữ liệu
            if (trieuChung.Length > 2000
                || chanDoan.Length > 2000
                || ghiChu.Length > 4000)
            {
                lblThongBao.Text =
                    "Nội dung nhập vượt quá độ dài cho phép.";

                pnlBuoiKham.Visible = true;
                return;
            }

            try
            {
                // 6. Gọi BLL lưu kết quả khám
                bool thanhCong =
                    phieuKhamBLL.HoanThanhBuoiKhamCuaBacSi(
                         TaiKhoanDaXacMinh.MaTaiKhoan,
                         lichDaHienThi,
                        trieuChung,
                        chanDoan,
                        ghiChu
                    );

                if (thanhCong)
                {
                    daLuuKetQua = true;
                    XoaLichDangKham();
                }
                else
                {
                    lblThongBao.Text =
                        "Không thể hoàn thành buổi khám. " +
                        "Lịch hẹn có thể chưa đến giờ khám hoặc đã có phiếu khám.";

                    pnlBuoiKham.Visible = true;
                }
            }
            catch (BuoiKhamDaThayDoiException ex)
            {
                XoaLichDangKham();
                BaoThongBao(ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                daTuChoiGhi = true;
                XoaDuLieuBuoiKham();
                BaoThongBao("Không thể hoàn thành lịch hẹn này. Vui lòng tải lại và mở lại buổi khám.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Lỗi hoàn thành buổi khám: {0}", ex.GetType().Name);
                thongBaoLoiGhi =
                    "Không thể xác nhận kết quả lưu. Vui lòng kiểm tra lại danh sách buổi khám.";
                lblThongBao.Text = thongBaoLoiGhi;
                pnlBuoiKham.Visible = true;
            }
        }


        protected void btnXemKetQua_Click(object sender, EventArgs e)
        {
            // 2. Lấy mã lịch hẹn từ nút Xem kết quả
            Button btn = sender as Button;

            if (btn == null)
                return;

            int maLichHen;

            if (!int.TryParse(btn.CommandArgument, out maLichHen)
                || maLichHen <= 0)
            {
                MaLichXemKetQua = null;
                BaoThongBao("Mã lịch khám không hợp lệ.");
                return;
            }

            XoaLichDangKham();
            MaLichXemKetQua = maLichHen;
        }

        private void HienThiKetQua(PhieuKhamDTO phieu)
        {
            // 4. Hiển thị thông tin phiếu khám
            lblKQMaPhieu.Text =
                phieu.MaPhieuKham.ToString();

            lblKQBenhNhan.Text =
                Server.HtmlEncode(phieu.TenBenhNhan ?? "");

            lblKQBacSi.Text =
                Server.HtmlEncode(phieu.TenBacSi ?? "");

            lblKQNgayKham.Text =
                phieu.NgayKham.ToString("dd/MM/yyyy HH:mm");

            // 5. Hiển thị kết quả khám
            lblKQTrieuChung.Text =
                Server.HtmlEncode(
                    string.IsNullOrWhiteSpace(phieu.TrieuChung)
                        ? "Không có"
                        : phieu.TrieuChung
                );

            lblKQChanDoan.Text =
                Server.HtmlEncode(
                    string.IsNullOrWhiteSpace(phieu.ChanDoan)
                        ? "Không có"
                        : phieu.ChanDoan
                );

            lblKQGhiChu.Text =
                Server.HtmlEncode(
                    string.IsNullOrWhiteSpace(phieu.GhiChu)
                        ? "Không có"
                        : phieu.GhiChu
                );

            // 6. Đảm bảo popup nhập kết quả được đóng
            pnlBuoiKham.Visible = false;

            // 7. Mở popup xem kết quả
            pnlXemKetQua.Visible = true;
        }


        protected void btnDongKetQua_Click(object sender, EventArgs e)
        {
            MaLichXemKetQua = null;
            XoaKetQuaDangXem();
        }

        private void XoaKetQuaDangXem()
        {
            pnlXemKetQua.Visible = false;
            lblKQMaPhieu.Text = lblKQBenhNhan.Text = lblKQBacSi.Text = lblKQNgayKham.Text = "";
            lblKQTrieuChung.Text = lblKQChanDoan.Text = lblKQGhiChu.Text = "";
        }

        private void XoaLichDangKham()
        {
            string ma = MaBanSaoBuoiKham;
            if (ma != null && Session[KhoaBanSaoBuoiKham] is Dictionary<string, LichHenDTO> cacBanSao)
            {
                cacBanSao.Remove(ma);
                Session[KhoaBanSaoBuoiKham] = cacBanSao;
            }
            MaBanSaoBuoiKham = null;
            maLichMoiMo = null;
            pnlBuoiKham.Visible = false;
            hdnMaLichHen.Value = "";
            lblTenBenhNhan.Text = lblNgayKham.Text = lblGioKham.Text = lblThongBao.Text = "";
            txtTrieuChung.Text = txtChanDoan.Text = txtGhiChu.Text = "";
        }

        private void XoaDuLieuBuoiKham()
        {
            MaLichXemKetQua = null;
            XoaKetQuaDangXem();
            XoaLichDangKham();
            lblTongBuoiKham.Text = lblChoKham.Text = lblDaHoanThanh.Text = "";
            gvBuoiKham.DataSource = null;
            gvBuoiKham.DataBind();
        }

        private void BaoLoiDoc(string thongBao)
        {
            if (daLuuKetQua)
                BaoThongBao("Đã lưu kết quả khám nhưng chưa tải lại được dữ liệu. Không cần lưu lại.");
            else if (thongBaoLoiGhi != null)
                BaoThongBao(thongBaoLoiGhi);
            else
                BaoThongBao(thongBao);
        }

        private void BaoThongBao(string thongBao)
        {
            string noiDung = HttpUtility.JavaScriptStringEncode(thongBao, addDoubleQuotes: true);
            ScriptManager.RegisterStartupScript(this, GetType(), "ThongBaoBuoiKham", "alert(" + noiDung + ");", true);
        }

    }
}
