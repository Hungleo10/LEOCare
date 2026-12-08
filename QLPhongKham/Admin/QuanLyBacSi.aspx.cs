using QLPhongKham.BLL;
using QLPhongKham.DAL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Globalization;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web.UI.WebControls;

namespace QLPhongKham.Admin
{
    public partial class QuanLyBacSi : TrangYeuCauDangNhap
    {
        private BacSiBLL bll = new BacSiBLL();
        private const string KhoaHoSoDangSua = "Admin.QuanLyBacSi.HoSoDangSua";

        protected void Page_Load(object sender, EventArgs e)
        {
            lblAnhDaiDien.Text = "Chỉ chọn ảnh JPG, JPEG hoặc PNG; tối đa 5 MB.";

            if (!IsPostBack)
            {
                LoadChuyenKhoa();
                LoadDanhSach();
            }
        }

        private void LoadChuyenKhoa()
        {
            ddlChuyenKhoa.DataSource = bll.LayDanhSachChuyenKhoa();
            ddlChuyenKhoa.DataTextField = "TenChuyenKhoa";
            ddlChuyenKhoa.DataValueField = "MaChuyenKhoa";
            ddlChuyenKhoa.DataBind();

            ddlChuyenKhoa.Items.Insert(
                0, new ListItem("-- Chọn chuyên khoa --", ""));
        }

        // Cập nhật hàm LoadDanhSach để hỗ trợ tìm kiếm và giữ nguyên cấu trúc cũ
        private void LoadDanhSach(string keyword = "")
        {
            var list = bll.LayDanhSach();
            if (!string.IsNullOrEmpty(keyword))
            {
                // Lọc theo Họ tên hoặc Số điện thoại (không phân biệt hoa thường)
                list = list.FindAll(x =>
                    (!string.IsNullOrEmpty(x.HoTen) && x.HoTen.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(x.SoDienThoai) && x.SoDienThoai.Contains(keyword))
                );
            }
            gvBacSi.DataSource = list;
            gvBacSi.DataBind();
        }

        // Bổ sung sự kiện phân trang cho GridView
        protected void gvBacSi_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBacSi.PageIndex = e.NewPageIndex;
            LoadDanhSach(txtTimKiem.Text.Trim());
        }

        // Bổ sung sự kiện nút Tìm kiếm
        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvBacSi.PageIndex = 0; // Về trang đầu tiên khi tìm kiếm mới
            LoadDanhSach(txtTimKiem.Text.Trim());
        }

        // Bổ sung sự kiện nút Tất cả (Hủy tìm kiếm)
        protected void btnTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            gvBacSi.PageIndex = 0;
            LoadDanhSach("");
        }

        private string LuuAnhMoi(out string fileMoi)
        {
            fileMoi = null;
            if (!fuAnhDaiDien.HasFile)
                return null;

            var tep = fuAnhDaiDien.PostedFile;
            string tenTaiLen = tep.FileName ?? "";
            bool tenPng = tenTaiLen.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
            if (!tenPng && !tenTaiLen.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) &&
                !tenTaiLen.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
                throw new LoiNghiepVuHoSoAdmin("Chỉ chấp nhận ảnh JPG, JPEG hoặc PNG.");
            if (tep.ContentLength <= 0 || tep.ContentLength > 5 * 1024 * 1024)
                throw new LoiNghiepVuHoSoAdmin("Ảnh phải có dung lượng hợp lệ và không vượt quá 5 MB.");

            System.Drawing.Image anhGoc;
            try
            {
                anhGoc = System.Drawing.Image.FromStream(tep.InputStream, false, true);
            }
            catch (ArgumentException)
            {
                throw new LoiNghiepVuHoSoAdmin("Nội dung file ảnh không hợp lệ.");
            }

            using (anhGoc)
            {
                Guid dinhDang = tenPng ? ImageFormat.Png.Guid : ImageFormat.Jpeg.Guid;
                if (anhGoc.RawFormat.Guid != dinhDang)
                    throw new LoiNghiepVuHoSoAdmin("Nội dung file ảnh không đúng định dạng.");
                if (anhGoc.Width <= 0 || anhGoc.Height <= 0 ||
                    anhGoc.Width > 4096 || anhGoc.Height > 4096)
                    throw new LoiNghiepVuHoSoAdmin("Kích thước ảnh không được vượt quá 4096 x 4096 pixel.");

                double tyLe = Math.Min(1.0, 800.0 / Math.Max(anhGoc.Width, anhGoc.Height));
                int rong = Math.Max(1, (int)(anhGoc.Width * tyLe));
                int cao = Math.Max(1, (int)(anhGoc.Height * tyLe));
                const string thuMucAo = "~/img/Doctor_Pic/";
                string thuMuc = Server.MapPath(thuMucAo);
                Directory.CreateDirectory(thuMuc);
                string tenFile = "admin_" + Guid.NewGuid().ToString("N") + ".jpg";
                string duongDan = Path.Combine(thuMuc, tenFile);

                using (var anhMoi = new Bitmap(rong, cao))
                {
                    using (var graphics = Graphics.FromImage(anhMoi))
                    {
                        graphics.Clear(Color.White);
                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        graphics.DrawImage(anhGoc, 0, 0, rong, cao);
                    }

                    using (var file = new FileStream(duongDan, FileMode.CreateNew, FileAccess.Write))
                    {
                        fileMoi = duongDan;
                        anhMoi.Save(file, ImageFormat.Jpeg);
                    }
                }

                return thuMucAo + tenFile;
            }
        }

        private BacSiDTO LayThongTinTuForm()
        {
            BacSiDTO bs = new BacSiDTO();

            bs.HoTen = txtHoTen.Text.Trim();

            bs.GioiTinh = string.IsNullOrWhiteSpace(
                ddlGioiTinh.SelectedValue)
                ? null
                : ddlGioiTinh.SelectedValue;

            bs.SoDienThoai = txtSoDienThoai.Text.Trim();
            bs.Email = txtEmail.Text.Trim();

            int maTaiKhoan;

            if (int.TryParse(
                txtMaTaiKhoan.Text.Trim(), out maTaiKhoan))
            {
                bs.MaTaiKhoan = maTaiKhoan;
            }
            else if (string.IsNullOrWhiteSpace(txtMaTaiKhoan.Text))
            {
                bs.MaTaiKhoan = null;
            }
            else
            {
                throw new LoiNghiepVuHoSoAdmin("Mã tài khoản phải là số nguyên.");
            }

            DateTime ngaySinh;

            if (DateTime.TryParseExact(
                txtNgaySinh.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out ngaySinh))
            {
                bs.NgaySinh = ngaySinh;
            }
            else if (string.IsNullOrWhiteSpace(txtNgaySinh.Text))
            {
                bs.NgaySinh = null;
            }
            else
            {
                throw new LoiNghiepVuHoSoAdmin("Ngày sinh không hợp lệ.");
            }

            int maChuyenKhoa;

            if (int.TryParse(
                ddlChuyenKhoa.SelectedValue, out maChuyenKhoa))
            {
                bs.MaChuyenKhoa = maChuyenKhoa;
            }
            else
            {
                throw new LoiNghiepVuHoSoAdmin("Vui lòng chọn chuyên khoa.");
            }

            // Lấy ảnh mới hoặc giữ ảnh cũ.
            // Lấy thông tin hồ sơ chuyên môn
            bs.HocVi = txtHocVi.Text.Trim();
            bs.GioiThieu = txtGioiThieu.Text.Trim();
            bs.QuaTrinhCongTac = txtQuaTrinhCongTac.Text.Trim();

            // Kiểm tra số năm kinh nghiệm
            int soNamKinhNghiem;

            if (string.IsNullOrWhiteSpace(txtSoNamKinhNghiem.Text))
            {
                bs.SoNamKinhNghiem = null;
            }
            else if (int.TryParse(txtSoNamKinhNghiem.Text.Trim(),
                out soNamKinhNghiem) && soNamKinhNghiem >= 0)
            {
                bs.SoNamKinhNghiem = soNamKinhNghiem;
            }
            else
            {
                throw new LoiNghiepVuHoSoAdmin(
                    "Số năm kinh nghiệm phải là số nguyên không âm.");
            }

            return bs;
        }

        protected void btnThem_Click(object sender, EventArgs e)
        {
            LuuBacSi(capNhat: false);
        }

        protected void btnCapNhat_Click(object sender, EventArgs e)
        {
            LuuBacSi(capNhat: true);
        }

        private void LuuBacSi(bool capNhat)
        {
            string fileMoi = null;
            bool daBatDauCommit = false;
            bool daLuu = false;
            try
            {
                var hoSoLucChon = capNhat ? LayHoSoLucChon() : null;
                BacSiDTO bs = LayThongTinTuForm();
                bs.MaBacSi = hoSoLucChon?.Item2 ?? 0;
                bs.AnhDaiDien = LuuAnhMoi(out fileMoi);

                int maAdmin = TaiKhoanAdmin.MaTaiKhoan;
                daLuu = capNhat
                    ? bll.CapNhatBacSiChoAdmin(maAdmin, bs, hoSoLucChon.Item3, out daBatDauCommit)
                    : bll.ThemBacSiChoAdmin(maAdmin, bs, out daBatDauCommit);
                if (!daLuu)
                {
                    lblThongBao.Text =
                        "Không thể lưu hồ sơ. Vui lòng kiểm tra dữ liệu hoặc chọn lại bác sĩ.";
                    return;
                }

                LamMoiForm();
                LoadDanhSach(txtTimKiem.Text.Trim());
                lblThongBao.Text = capNhat ? "Cập nhật bác sĩ thành công." : "Thêm bác sĩ thành công.";
            }
            catch (Exception ex)
            {
                BaoLoiGhi(ex, daLuu);
            }
            finally
            {
                if (fileMoi != null && !daBatDauCommit)
                {
                    try
                    {
                        File.Delete(fileMoi);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Trace.TraceError("Lỗi dọn ảnh bác sĩ: {0}", ex.GetType().Name);
                    }
                }
            }
        }

        protected void btnXoa_Click(object sender, EventArgs e)
        {
            bool daXoa = false;
            try
            {
                int maBacSi = LayHoSoLucChon().Item2;
                daXoa = bll.XoaBacSiChoAdmin(TaiKhoanAdmin.MaTaiKhoan, maBacSi);
                if (daXoa)
                {
                    LamMoiForm();
                    LoadDanhSach(txtTimKiem.Text.Trim());
                    lblThongBao.Text = "Xóa bác sĩ thành công.";
                }
                else
                {
                    lblThongBao.Text =
                        "Không tìm thấy bác sĩ cần xóa.";
                }
            }
            catch (Exception ex)
            {
                BaoLoiGhi(ex, daXoa);
            }
        }

        private Tuple<string, int, int?> LayHoSoLucChon()
        {
            var hoSo = Session[KhoaHoSoDangSua] as Tuple<string, int, int?>;
            if (hoSo == null || !string.Equals(hoSo.Item1, ViewState[KhoaHoSoDangSua] as string, StringComparison.Ordinal))
                throw new LoiNghiepVuHoSoAdmin("Vui lòng chọn lại hồ sơ bác sĩ cần thao tác.");

            return hoSo;
        }

        private void BaoLoiGhi(Exception ex, bool daGhi)
        {
            if (ex is TuChoiQuyenHoSoAdmin && !daGhi)
                lblThongBao.Text = "Bạn không còn quyền thực hiện thao tác này.";
            else if (ex is LoiNghiepVuHoSoAdmin && !daGhi)
                lblThongBao.Text = Server.HtmlEncode(ex.Message);
            else if (ex is System.Data.SqlClient.SqlException lienKet && lienKet.Number == 50001 && !daGhi)
                lblThongBao.Text = "Không thể xóa hồ sơ bác sĩ còn liên kết tài khoản.";
            else if (ex is System.Data.SqlClient.SqlException sql && sql.Number == 547 && !daGhi)
                lblThongBao.Text = "Không thể thực hiện thao tác do hồ sơ có ràng buộc dữ liệu.";
            else
            {
                System.Diagnostics.Trace.TraceError("Lỗi quản lý bác sĩ: {0}", ex.GetType().Name);
                lblThongBao.Text = daGhi
                    ? "Đã lưu thay đổi nhưng chưa tải lại được danh sách."
                    : "Không thể xác nhận kết quả. Vui lòng tải lại danh sách để kiểm tra.";
            }
        }

        protected void gvBacSi_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int maBacSi = Convert.ToInt32(
                gvBacSi.SelectedDataKey.Value);

            BacSiDTO bs = bll.LayDanhSach().Find(
                x => x.MaBacSi == maBacSi);

            if (bs == null)
            {
                LamMoiForm();
                lblThongBao.Text = "Không tìm thấy thông tin bác sĩ.";
                return;
            }

            lblMaBacSi.Text = "Mã bác sĩ: " + bs.MaBacSi;
            txtHoTen.Text = bs.HoTen;

            txtNgaySinh.Text = bs.NgaySinh.HasValue
                ? bs.NgaySinh.Value.ToString("yyyy-MM-dd")
                : "";

            if (ddlGioiTinh.Items.FindByValue(
                bs.GioiTinh ?? "") != null)
            {
                ddlGioiTinh.SelectedValue = bs.GioiTinh ?? "";
            }
            else
            {
                ddlGioiTinh.SelectedIndex = 0;
            }

            txtSoDienThoai.Text = bs.SoDienThoai ?? "";
            txtEmail.Text = bs.Email ?? "";
            // Hiển thị hồ sơ chuyên môn khi chọn bác sĩ
            txtHocVi.Text = bs.HocVi ?? "";

            txtSoNamKinhNghiem.Text = bs.SoNamKinhNghiem.HasValue
                ? bs.SoNamKinhNghiem.Value.ToString()
                : "";

            txtGioiThieu.Text = bs.GioiThieu ?? "";

            txtQuaTrinhCongTac.Text = bs.QuaTrinhCongTac ?? "";

            txtMaTaiKhoan.Text = bs.MaTaiKhoan.HasValue
                ? bs.MaTaiKhoan.Value.ToString()
                : "";

            if (ddlChuyenKhoa.Items.FindByValue(
                bs.MaChuyenKhoa.ToString()) != null)
            {
                ddlChuyenKhoa.SelectedValue =
                    bs.MaChuyenKhoa.ToString();
            }

            // ViewState chỉ mang mã đối chiếu; hồ sơ và liên kết ban đầu nằm trong Session.
            string maLanChon = Guid.NewGuid().ToString("N");
            ViewState[KhoaHoSoDangSua] = maLanChon;
            Session[KhoaHoSoDangSua] = Tuple.Create(maLanChon, bs.MaBacSi, bs.MaTaiKhoan);

            imgAnhDaiDien.ImageUrl =
                LayDuongDanAnh(bs.AnhDaiDien);

            imgAnhDaiDien.Visible = true;

            lblThongBao.Text = "";
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            LoadDanhSach(txtTimKiem.Text.Trim());
        }

        private void LamMoiForm()
        {
            var hoSo = Session[KhoaHoSoDangSua] as Tuple<string, int, int?>;
            if (hoSo != null && string.Equals(hoSo.Item1, ViewState[KhoaHoSoDangSua] as string, StringComparison.Ordinal))
                Session.Remove(KhoaHoSoDangSua);
            ViewState.Remove(KhoaHoSoDangSua);

            lblMaBacSi.Text = "Mã bác sĩ: Chưa chọn";

            txtHoTen.Text = "";
            txtNgaySinh.Text = "";
            ddlGioiTinh.SelectedIndex = 0;
            txtSoDienThoai.Text = "";
            txtEmail.Text = "";
            txtMaTaiKhoan.Text = "";
            // Xóa thông tin hồ sơ chuyên môn
            txtHocVi.Text = "";
            txtSoNamKinhNghiem.Text = "";
            txtGioiThieu.Text = "";
            txtQuaTrinhCongTac.Text = "";

            imgAnhDaiDien.ImageUrl = "";
            imgAnhDaiDien.Visible = false;

            if (ddlChuyenKhoa.Items.Count > 0)
            {
                ddlChuyenKhoa.SelectedIndex = 0;
            }

            gvBacSi.SelectedIndex = -1;
            lblThongBao.Text = "";
        }
        protected string LayDuongDanAnh(string duongDan)
        {
            const string anhMacDinh =
                "~/img/Doctor_Pic/default-doctor.png";

            if (string.IsNullOrWhiteSpace(duongDan))
            {
                return anhMacDinh;
            }

            duongDan = duongDan.Trim();

            if (duongDan.StartsWith("~/"))
            {
                duongDan = duongDan.Substring(2);
            }

            duongDan = duongDan.TrimStart('/');

            if ((!duongDan.StartsWith(
                    "img/Doctor_Pic/",
                    StringComparison.OrdinalIgnoreCase) &&
                 !duongDan.StartsWith(
                    "img/Doctor_Picture/",
                    StringComparison.OrdinalIgnoreCase)) ||
                duongDan.Contains("..") ||
                duongDan.Contains("\\") ||
                duongDan.Contains("%") ||
                duongDan.Contains("?") ||
                duongDan.Contains("#"))
            {
                return anhMacDinh;
            }

            string duongDanAo = "~/" + duongDan;

            try
            {
                if (File.Exists(Server.MapPath(duongDanAo)))
                {
                    return duongDanAo;
                }
            }
            catch (Exception)
            {
                return anhMacDinh;
            }

            return anhMacDinh;
        }
    }
}
