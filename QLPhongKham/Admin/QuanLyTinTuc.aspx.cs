
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Admin
{
    public partial class QuanLyTinTuc : TrangYeuCauDangNhap
    {
        private readonly TinTucBLL tinTucBLL = new TinTucBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                List<TinTucDTO> danhSach = tinTucBLL.LayDanhSach();

                LoadThongKe(danhSach);
                LoadDanhMuc(danhSach);
                LoadDanhSachTinTuc(danhSach);
            }
        }

        // ==============================
        // DANH SÁCH VÀ BỘ LỌC
        // ==============================

        private void LoadDanhSachTinTuc(List<TinTucDTO> danhSach)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string danhMuc = ddlDanhMuc.SelectedValue;
            string trangThai = ddlTrangThai.SelectedValue;

            // Tìm kiếm theo tiêu đề
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                danhSach = danhSach
                    .Where(t => !string.IsNullOrEmpty(t.TieuDe)
                        && t.TieuDe.IndexOf(
                            tuKhoa,
                            StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            // Lọc theo danh mục
            if (!string.IsNullOrEmpty(danhMuc))
            {
                danhSach = danhSach
                    .Where(t => string.Equals(
                        t.DanhMuc,
                        danhMuc,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Lọc theo trạng thái
            if (trangThai == "1" || trangThai == "0")
            {
                bool daXuatBan = trangThai == "1";

                danhSach = danhSach
                    .Where(t => t.TrangThai == daXuatBan)
                    .ToList();
            }

            gvTinTuc.DataSource = danhSach;
            gvTinTuc.DataBind();
        }

        protected void gvTinTuc_PageIndexChanging(
            object sender,
            GridViewPageEventArgs e)
        {
            gvTinTuc.PageIndex = e.NewPageIndex;
            LoadDanhSachTinTuc(tinTucBLL.LayDanhSach());
        }

        protected void btnTimKiem_Click(object sender, EventArgs e)
        {
            gvTinTuc.PageIndex = 0;
            LoadDanhSachTinTuc(tinTucBLL.LayDanhSach());
        }

        protected void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            ddlDanhMuc.SelectedIndex = 0;
            ddlTrangThai.SelectedIndex = 0;

            gvTinTuc.PageIndex = 0;
            LoadDanhSachTinTuc(tinTucBLL.LayDanhSach());
        }

        // ==============================
        // DANH MỤC VÀ THỐNG KÊ
        // ==============================

        private void LoadDanhMuc(List<TinTucDTO> danhSach)
        {
            string giaTriCu = ddlDanhMuc.SelectedValue;
            ddlDanhMuc.Items.Clear();
            ddlDanhMuc.Items.Add(new ListItem("Tất cả danh mục", ""));

            var danhMuc = danhSach
                .Where(t => !string.IsNullOrWhiteSpace(t.DanhMuc))
                .Select(t => t.DanhMuc.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(dm => dm);

            foreach (string dm in danhMuc)
                ddlDanhMuc.Items.Add(new ListItem(dm, dm));

            if (ddlDanhMuc.Items.FindByValue(giaTriCu) != null)
                ddlDanhMuc.SelectedValue = giaTriCu;
        }

        private void LoadThongKe(List<TinTucDTO> danhSach)
        {
            lblTongTinTuc.Text = danhSach.Count.ToString();

            lblDaXuatBan.Text = danhSach
                .Count(t => t.TrangThai)
                .ToString();

            lblBanNhap.Text = danhSach
                .Count(t => !t.TrangThai)
                .ToString();
        }

        // ==============================
        // HIỂN THỊ FORM THÊM BÀI VIẾT
        // ==============================

        protected void btnMoFormThem_Click(object sender, EventArgs e)
        {
            pnlSuaTinTuc.Visible = false;
            pnlThemTinTuc.Visible = true;
            lblThongBaoForm.Text = "";
        }

        protected void btnHuyThem_Click(object sender, EventArgs e)
        {
            pnlThemTinTuc.Visible = false;
            lblThongBaoForm.Text = "";
        }

        // ==============================
        // THÊM BÀI VIẾT
        // ==============================

        protected void btnLuuTinTuc_Click(object sender, EventArgs e)
        {
            pnlThemTinTuc.Visible = true;

            string duongDanAnh = null;
            bool daLuuBaiViet = false;

            try
            {
                TinTucDTO tin = new TinTucDTO
                {
                    TieuDe = txtTieuDe.Text,
                    TomTat = txtTomTat.Text,
                    NoiDung = txtNoiDung.Text,
                    DanhMuc = ddlDanhMucBaiViet.SelectedValue,
                    TrangThai =
                        ddlTrangThaiBaiViet.SelectedValue == "1",
                    AnhDaiDien = null
                };

                // Kiểm tra dữ liệu trước khi upload ảnh
                if (string.IsNullOrWhiteSpace(tin.TieuDe) ||
                    tin.TieuDe.Trim().Length > 250 ||
                    string.IsNullOrWhiteSpace(tin.TomTat) ||
                    tin.TomTat.Trim().Length > 500 ||
                    string.IsNullOrWhiteSpace(tin.NoiDung) ||
                    string.IsNullOrWhiteSpace(tin.DanhMuc) ||
                    tin.DanhMuc.Trim().Length > 100)
                {
                    throw new ArgumentException(
                        "Vui lòng kiểm tra các trường bắt buộc và độ dài dữ liệu.");
                }

                // Upload ảnh đại diện
                duongDanAnh = LuuAnhDaiDien(fuAnhDaiDien);
                tin.AnhDaiDien = duongDanAnh;

                // Lưu bài viết vào SQL Server thông qua BLL
                if (!tinTucBLL.ThemTinTuc(tin))
                {
                    throw new InvalidOperationException(
                        "Không thể thêm bài viết.");
                }

                daLuuBaiViet = true;

                // Thông báo thành công
                lblThongBaoForm.ForeColor =
                    System.Drawing.Color.Green;

                lblThongBaoForm.Text =
                    "Thêm bài viết thành công!";

                // Làm sạch form
                txtTieuDe.Text = "";
                txtTomTat.Text = "";
                txtNoiDung.Text = "";

                ddlDanhMucBaiViet.SelectedIndex = 0;
                ddlTrangThaiBaiViet.SelectedIndex = 0;

                // Cập nhật giao diện
                List<TinTucDTO> danhSach = tinTucBLL.LayDanhSach();

                LoadThongKe(danhSach);
                LoadDanhMuc(danhSach);

                gvTinTuc.PageIndex = 0;
                LoadDanhSachTinTuc(danhSach);
            }
            catch (ArgumentException ex)
            {
                lblThongBaoForm.ForeColor =
                    System.Drawing.Color.Red;

                lblThongBaoForm.Text =
                    Server.HtmlEncode(ex.Message);
            }
            catch (Exception)
            {
                lblThongBaoForm.ForeColor =
                    System.Drawing.Color.Red;

                lblThongBaoForm.Text =
                    "Có lỗi xảy ra khi lưu bài viết. Vui lòng thử lại.";
            }
            finally
            {
                // Xóa ảnh nếu lưu bài viết thất bại
                if (!daLuuBaiViet &&
                    !string.IsNullOrEmpty(duongDanAnh))
                {
                    try
                    {
                        string fullPath =
                            Server.MapPath(duongDanAnh);

                        if (File.Exists(fullPath))
                        {
                            File.Delete(fullPath);
                        }
                    }
                    catch (IOException)
                    {
                        // Có thể bổ sung logging sau
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Có thể bổ sung logging sau
                    }
                }
            }
        }

        // ==============================
        // UPLOAD ẢNH ĐẠI DIỆN
        // ==============================

        private string LuuAnhDaiDien(FileUpload fileUpload)
        {
            // Không chọn ảnh vẫn được thêm bài viết
            if (!fileUpload.HasFile)
            {
                return null;
            }

            HttpPostedFile uploadedFile = fileUpload.PostedFile;
            const int maxSize = 2 * 1024 * 1024;

            if (uploadedFile.ContentLength <= 0 ||
                uploadedFile.ContentLength > maxSize)
            {
                throw new ArgumentException(
                    "Ảnh phải có dung lượng lớn hơn 0 và không quá 2 MB.");
            }

            string extension = Path.GetExtension(
                fileUpload.FileName).ToLowerInvariant();

            string[] allowedExtensions =
            {
                ".jpg", ".jpeg", ".png"
            };

            if (!allowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Chỉ hỗ trợ ảnh JPG, JPEG hoặc PNG.");
            }

            // Đọc tối đa 2 MB trước khi decode để tránh file khai báo sai dung lượng.
            byte[] duLieu = DocAnhToiDa(uploadedFile.InputStream, maxSize);

            return LuuAnhJpegPng(duLieu, extension);
        }

        private static byte[] DocAnhToiDa(Stream input, int maxSize)
        {
            if (input == null)
            {
                throw new ArgumentException("Không thể đọc dữ liệu ảnh upload.");
            }

            if (input.CanSeek)
                input.Position = 0;

            using (var boNho = new MemoryStream())
            {
                var dem = new byte[8192];
                int doc;

                while ((doc = input.Read(dem, 0, dem.Length)) > 0)
                {
                    if (boNho.Length + doc > maxSize)
                    {
                        throw new ArgumentException(
                            "Ảnh phải có dung lượng lớn hơn 0 và không quá 2 MB.");
                    }

                    boNho.Write(dem, 0, doc);
                }

                if (boNho.Length == 0)
                {
                    throw new ArgumentException(
                        "Ảnh phải có dung lượng lớn hơn 0 và không quá 2 MB.");
                }

                return boNho.ToArray();
            }
        }

        // Đọc kích thước từ header trước khi giao ảnh cho GDI+ decode.
        private static bool ThuKichThuocPng(
            byte[] duLieu, out int chieuRong, out int chieuCao)
        {
            chieuRong = 0;
            chieuCao = 0;

            if (duLieu == null || duLieu.Length < 24 ||
                duLieu[0] != 0x89 || duLieu[1] != 0x50 ||
                duLieu[2] != 0x4E || duLieu[3] != 0x47 ||
                duLieu[4] != 0x0D || duLieu[5] != 0x0A ||
                duLieu[6] != 0x1A || duLieu[7] != 0x0A ||
                duLieu[12] != (byte)'I' || duLieu[13] != (byte)'H' ||
                duLieu[14] != (byte)'D' || duLieu[15] != (byte)'R')
            {
                return false;
            }

            uint rong = ((uint)duLieu[16] << 24) |
                ((uint)duLieu[17] << 16) |
                ((uint)duLieu[18] << 8) |
                duLieu[19];
            uint cao = ((uint)duLieu[20] << 24) |
                ((uint)duLieu[21] << 16) |
                ((uint)duLieu[22] << 8) |
                duLieu[23];

            if (rong == 0 || cao == 0 || rong > int.MaxValue || cao > int.MaxValue)
                return false;

            chieuRong = (int)rong;
            chieuCao = (int)cao;
            return true;
        }

        private static bool ThuKichThuocJpeg(
            byte[] duLieu, out int chieuRong, out int chieuCao)
        {
            chieuRong = 0;
            chieuCao = 0;

            if (duLieu == null || duLieu.Length < 4 ||
                duLieu[0] != 0xFF || duLieu[1] != 0xD8)
            {
                return false;
            }

            int viTri = 2;

            while (viTri + 3 < duLieu.Length)
            {
                if (duLieu[viTri] != 0xFF)
                {
                    viTri++;
                    continue;
                }

                while (viTri < duLieu.Length && duLieu[viTri] == 0xFF)
                    viTri++;

                if (viTri >= duLieu.Length)
                    return false;

                byte marker = duLieu[viTri++];

                if (marker == 0xD8 || marker == 0xD9 ||
                    marker == 0x01 || (marker >= 0xD0 && marker <= 0xD7))
                {
                    continue;
                }

                if (marker == 0xDA || viTri + 1 >= duLieu.Length)
                    return false;

                int doDai = (duLieu[viTri] << 8) | duLieu[viTri + 1];

                if (doDai < 2 || viTri + doDai > duLieu.Length)
                    return false;

                bool laSOF =
                    (marker >= 0xC0 && marker <= 0xC3) ||
                    (marker >= 0xC5 && marker <= 0xC7) ||
                    (marker >= 0xC9 && marker <= 0xCB) ||
                    (marker >= 0xCD && marker <= 0xCF);

                if (laSOF)
                {
                    if (doDai < 7 || viTri + 6 >= duLieu.Length)
                        return false;

                    chieuCao = (duLieu[viTri + 3] << 8) | duLieu[viTri + 4];
                    chieuRong = (duLieu[viTri + 5] << 8) | duLieu[viTri + 6];
                    return chieuRong > 0 && chieuCao > 0;
                }

                viTri += doDai;
            }

            return false;
        }

        private string LuuAnhJpegPng(byte[] duLieu, string extension)
        {
            int rongKiemTra;
            int caoKiemTra;

            bool coKichThuoc = extension == ".png"
                ? ThuKichThuocPng(duLieu, out rongKiemTra, out caoKiemTra)
                : ThuKichThuocJpeg(duLieu, out rongKiemTra, out caoKiemTra);

            if (!coKichThuoc ||
                rongKiemTra <= 0 || caoKiemTra <= 0 ||
                rongKiemTra > 4096 || caoKiemTra > 4096 ||
                (long)rongKiemTra * caoKiemTra > 4096L * 4096L)
            {
                throw new ArgumentException(
                    "Kích thước ảnh không được vượt quá 4096 x 4096 pixel.");
            }

            using (var boNho = new MemoryStream(duLieu, false))
            {
                System.Drawing.Image anhGoc;

                try
                {
                    anhGoc = System.Drawing.Image.FromStream(
                        boNho, false, true);
                }
                catch (ArgumentException)
                {
                    throw new ArgumentException("Nội dung file ảnh không hợp lệ.");
                }

                using (anhGoc)
                {
                bool laJpeg =
                    anhGoc.RawFormat.Guid ==
                    System.Drawing.Imaging.ImageFormat.Jpeg.Guid;

                bool laPng =
                    anhGoc.RawFormat.Guid ==
                    System.Drawing.Imaging.ImageFormat.Png.Guid;

                bool dungDinhDang =
                    ((extension == ".jpg" || extension == ".jpeg") && laJpeg) ||
                    (extension == ".png" && laPng);

                if (!dungDinhDang)
                {
                    throw new ArgumentException(
                        "Nội dung file không khớp với định dạng ảnh.");
                }

                long tongDiemAnh = (long)anhGoc.Width * anhGoc.Height;

                if (anhGoc.Width <= 0 || anhGoc.Height <= 0 ||
                    anhGoc.Width > 4096 || anhGoc.Height > 4096 ||
                    tongDiemAnh > 4096L * 4096L)
                {
                    throw new ArgumentException(
                        "Kích thước ảnh không được vượt quá 4096 x 4096 pixel.");
                }

                const int kichThuocToiDa = 800;
                double tyLe = Math.Min(
                    1.0,
                    Math.Min(
                        (double)kichThuocToiDa / anhGoc.Width,
                        (double)kichThuocToiDa / anhGoc.Height));

                int chieuRong = Math.Max(1, (int)(anhGoc.Width * tyLe));
                int chieuCao = Math.Max(1, (int)(anhGoc.Height * tyLe));

                string folderPath = Server.MapPath("~/img/News_Pic/");
                Directory.CreateDirectory(folderPath);

                string duoiMoi = laPng ? ".png" : ".jpg";
                string fileName = "news_" +
                    Guid.NewGuid().ToString("N") + duoiMoi;
                string fullPath = Path.Combine(folderPath, fileName);
                bool daTaoFile = false;

                try
                {
                    using (var anhMoi = new System.Drawing.Bitmap(
                        chieuRong, chieuCao))
                    {
                        using (var graphics =
                            System.Drawing.Graphics.FromImage(anhMoi))
                        {
                            graphics.Clear(System.Drawing.Color.White);
                            graphics.InterpolationMode =
                                System.Drawing.Drawing2D.InterpolationMode
                                .HighQualityBicubic;
                            graphics.DrawImage(
                                anhGoc, 0, 0, chieuRong, chieuCao);
                        }

                        using (var file = new FileStream(
                            fullPath, FileMode.CreateNew, FileAccess.Write))
                        {
                            daTaoFile = true;

                            if (laPng)
                                anhMoi.Save(
                                    file,
                                    System.Drawing.Imaging.ImageFormat.Png);
                            else
                                anhMoi.Save(
                                    file,
                                    System.Drawing.Imaging.ImageFormat.Jpeg);
                        }
                    }

                    return "~/img/News_Pic/" + fileName;
                }
                catch
                {
                    if (daTaoFile && File.Exists(fullPath))
                    {
                        try { File.Delete(fullPath); }
                        catch (IOException) { }
                        catch (UnauthorizedAccessException) { }
                    }

                    throw;
                }
            }
            }
        }

        private void KiemTraCoBan(TinTucDTO tin)
        {
            if (string.IsNullOrWhiteSpace(tin.TieuDe) ||
                tin.TieuDe.Trim().Length > 250 ||
                string.IsNullOrWhiteSpace(tin.TomTat) ||
                tin.TomTat.Trim().Length > 500 ||
                string.IsNullOrWhiteSpace(tin.NoiDung) ||
                string.IsNullOrWhiteSpace(tin.DanhMuc) ||
                tin.DanhMuc.Trim().Length > 100)
                throw new ArgumentException(
                    "Vui lòng kiểm tra các trường bắt buộc và độ dài dữ liệu.");
        }

        private void XoaAnhMoiNeuCo(string duongDanAnh)
        {
            if (string.IsNullOrEmpty(duongDanAnh)) return;
            try
            {
                string fullPath = Server.MapPath(duongDanAnh);
                if (File.Exists(fullPath)) File.Delete(fullPath);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        protected void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;

            if (btn == null)
            {
                return;
            }

            int maTinTuc;

            if (!int.TryParse(btn.CommandArgument, out maTinTuc)
                || maTinTuc <= 0)
            {
                return;
            }

            // Lấy bài viết từ SQL thông qua BLL
            TinTucDTO tin = tinTucBLL.LayTheoMa(maTinTuc);

            if (tin == null)
            {
                return;
            }

            // Hiển thị tiêu đề và nội dung
            litTieuDeChiTiet.Text = tin.TieuDe;
            litTomTatChiTiet.Text = tin.TomTat;
            litNoiDungChiTiet.Text = tin.NoiDung;

            // Hiển thị danh mục và ngày đăng
            lblDanhMucChiTiet.Text = Server.HtmlEncode(tin.DanhMuc ?? "");
            lblNgayDangChiTiet.Text =
                tin.NgayDang.ToString("dd/MM/yyyy HH:mm");

            // Hiển thị trạng thái
            lblTrangThaiChiTiet.Text =
                tin.TrangThai ? "Đã xuất bản" : "Bản nháp";

            // Hiển thị ảnh nếu có
            bool coAnh =
                !string.IsNullOrWhiteSpace(tin.AnhDaiDien);

            imgChiTiet.Visible = coAnh;

            if (coAnh)
            {
                imgChiTiet.ImageUrl =
                    ResolveUrl(tin.AnhDaiDien);
            }

            // Mở Modal
            pnlChiTietTinTuc.Visible = true;
        }

        protected void btnDongChiTiet_Click(object sender, EventArgs e)
        {
            pnlChiTietTinTuc.Visible = false;
        }



        protected void btnChonTinTuc_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;
            int ma;
            if (btn == null || !int.TryParse(btn.CommandArgument, out ma) || ma <= 0) return;
            TinTucDTO tin = tinTucBLL.LayTheoMa(ma);
            if (tin == null) return;
            ViewState["MaTinTucDangChon"] = ma;
            pnlThaoTacTinTuc.Visible = true;
            pnlSuaTinTuc.Visible = false;
            lblBaiVietDangChon.Text = Server.HtmlEncode(tin.TieuDe) + " (Mã: " + ma + ")";
        }



        protected void btnSuaBaiVietDaChon_Click(object sender, EventArgs e)
        {
            if (ViewState["MaTinTucDangChon"] == null) return;
            int ma = Convert.ToInt32(ViewState["MaTinTucDangChon"]);
            TinTucDTO tin = tinTucBLL.LayTheoMa(ma);
            if (tin == null) return;
            pnlThemTinTuc.Visible = false;
            pnlChiTietTinTuc.Visible = false;
            pnlThaoTacTinTuc.Visible = true;
            pnlSuaTinTuc.Visible = true;
            lblThongBaoSua.Text = "";
            txtTieuDeSua.Text = tin.TieuDe;
            txtTomTatSua.Text = tin.TomTat;
            txtNoiDungSua.Text = tin.NoiDung;
            ddlDanhMucSua.Items.Clear();
            foreach (ListItem item in ddlDanhMucBaiViet.Items)
                if (!string.IsNullOrWhiteSpace(item.Value))
                    ddlDanhMucSua.Items.Add(new ListItem(item.Text, item.Value));
            if (ddlDanhMucSua.Items.FindByValue(tin.DanhMuc) == null)
                ddlDanhMucSua.Items.Add(new ListItem(tin.DanhMuc, tin.DanhMuc));
            ddlDanhMucSua.SelectedValue = tin.DanhMuc;
            ddlTrangThaiSua.SelectedValue = tin.TrangThai ? "1" : "0";
            bool coAnh = !string.IsNullOrWhiteSpace(tin.AnhDaiDien);
            imgAnhHienTaiSua.Visible = coAnh;
            lblKhongCoAnhSua.Visible = !coAnh;
            if (coAnh) imgAnhHienTaiSua.ImageUrl = ResolveUrl(tin.AnhDaiDien);
        }




        protected void btnXoaBaiVietDaChon_Click(object sender, EventArgs e)
        {
            try
            {
                if (ViewState["MaTinTucDangChon"] == null)
                    throw new ArgumentException("Vui lòng chọn bài viết cần xóa.");
                int ma = Convert.ToInt32(ViewState["MaTinTucDangChon"]);
                if (!tinTucBLL.XoaTinTuc(ma))
                    throw new InvalidOperationException("Không thể xóa bài viết.");
                ViewState["MaTinTucDangChon"] = null;
                pnlThaoTacTinTuc.Visible = false;
                pnlSuaTinTuc.Visible = false;
                pnlChiTietTinTuc.Visible = false;
                gvTinTuc.PageIndex = 0;

                List<TinTucDTO> danhSach = tinTucBLL.LayDanhSach();
                LoadThongKe(danhSach);
                LoadDanhMuc(danhSach);
                LoadDanhSachTinTuc(danhSach);
                ScriptManager.RegisterStartupScript(this, GetType(), "XoaOK",
                    "alert('Đã xóa bài viết thành công!');", true);
            }
            catch (Exception ex)
            {
                string msg = ex is ArgumentException ? ex.Message : "Không thể xóa bài viết. Vui lòng thử lại.";
                ScriptManager.RegisterStartupScript(this, GetType(), "XoaLoi",
                    "alert('" + HttpUtility.JavaScriptStringEncode(msg) + "');", true);
            }
        }
        protected void btnHuyChinhSua_Click(object sender, EventArgs e)
        {
            pnlSuaTinTuc.Visible = false;
            lblThongBaoSua.Text = "";
            pnlThaoTacTinTuc.Visible = ViewState["MaTinTucDangChon"] != null;
        }
        protected void btnLuuChinhSua_Click(object sender, EventArgs e)
        {
            pnlSuaTinTuc.Visible = true;
            string anhMoi = null;
            bool daCapNhat = false;

            try
            {
                int maTinTuc;
                if (ViewState["MaTinTucDangChon"] == null ||
                    !int.TryParse(ViewState["MaTinTucDangChon"].ToString(), out maTinTuc) ||
                    maTinTuc <= 0)
                    throw new ArgumentException("Mã bài viết không hợp lệ.");

                // Luôn lấy lại dữ liệu gốc từ DB, không tin đường dẫn ảnh từ form.
                TinTucDTO tinCu = tinTucBLL.LayTheoMa(maTinTuc);
                if (tinCu == null)
                    throw new ArgumentException("Bài viết không còn tồn tại.");

                TinTucDTO tin = new TinTucDTO
                {
                    MaTinTuc = maTinTuc,
                    TieuDe = txtTieuDeSua.Text,
                    TomTat = txtTomTatSua.Text,
                    NoiDung = txtNoiDungSua.Text,
                    DanhMuc = ddlDanhMucSua.SelectedValue,
                    TrangThai = ddlTrangThaiSua.SelectedValue == "1",
                    AnhDaiDien = tinCu.AnhDaiDien,
                    NgayDang = tinCu.NgayDang
                };

                KiemTraCoBan(tin);
                anhMoi = LuuAnhDaiDien(fuAnhSua);
                if (!string.IsNullOrEmpty(anhMoi))
                    tin.AnhDaiDien = anhMoi;

                if (!tinTucBLL.CapNhatTinTuc(tin))
                    throw new InvalidOperationException("Không thể cập nhật bài viết.");

                daCapNhat = true;
                // Không xóa ảnh cũ để tránh ảnh hưởng các bản ghi khác
                // có thể đang dùng chung đường dẫn.
                pnlSuaTinTuc.Visible = false;
                pnlThaoTacTinTuc.Visible = true;
                lblBaiVietDangChon.Text = Server.HtmlEncode(tin.TieuDe) + " (Mã: " + maTinTuc + ")";

                List<TinTucDTO> danhSach = tinTucBLL.LayDanhSach();
                LoadThongKe(danhSach);
                LoadDanhMuc(danhSach);
                LoadDanhSachTinTuc(danhSach);
            }
            catch (ArgumentException ex)
            {
                lblThongBaoSua.ForeColor = System.Drawing.Color.Red;
                lblThongBaoSua.Text = Server.HtmlEncode(ex.Message);
            }
            catch (Exception)
            {
                lblThongBaoSua.ForeColor = System.Drawing.Color.Red;
                lblThongBaoSua.Text = "Có lỗi khi cập nhật bài viết. Vui lòng thử lại.";
            }
            finally
            {
                if (!daCapNhat) XoaAnhMoiNeuCo(anhMoi);
            }
        }

    }
}
