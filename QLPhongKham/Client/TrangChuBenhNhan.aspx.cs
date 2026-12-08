using QLPhongKham.BLL;
using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public partial class TrangChuBenhNhan : System.Web.UI.Page
    {
        protected int SoLuongBacSi = 0;
        protected int SoLuongChuyenKhoa = 0;
        protected int SoLuongBenhNhan = 0;
        protected int SoLuongLichHen = 0;
        protected List<ChuyenKhoaDTO> DanhSachChuyenKhoa;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TaiThongKe();
                TaiChuyenKhoa();
                TaiBacSiNoiBat();
                TaiTinTucMoiNhat();
            }
        }
        private void TaiTinTucMoiNhat()
        {
            TinTucBLL tinTucBLL = new TinTucBLL();

            var danhSach = tinTucBLL.LayDanhSachDaXuatBan(3);

            rptTinTucMoiNhat.DataSource = danhSach;
            rptTinTucMoiNhat.DataBind();

            pnlKhongCoTinTrangChu.Visible = danhSach.Count == 0;
        }

        private void TaiThongKe()
        {
            BacSiBLL bacSiBLL = new BacSiBLL();
            ChuyenKhoaBLL chuyenKhoaBLL = new ChuyenKhoaBLL();
            BenhNhanBLL benhNhanBLL = new BenhNhanBLL();
            LichHenBLL lichHenBLL = new LichHenBLL();

            SoLuongBacSi = bacSiBLL.DemSoLuong();
            SoLuongChuyenKhoa = chuyenKhoaBLL.DemSoLuong();
            SoLuongBenhNhan = benhNhanBLL.DemSoLuong();
            SoLuongLichHen = lichHenBLL.DemSoLuong();
        }
        private void TaiChuyenKhoa()
        {
            ChuyenKhoaBLL chuyenKhoaBLL = new ChuyenKhoaBLL();

            var danhSach = chuyenKhoaBLL
                .LayDanhSach()
                .Take(6)
                .ToList();

            rptChuyenKhoa.DataSource = danhSach;
            rptChuyenKhoa.DataBind();
        }
        private void TaiBacSiNoiBat()
        {
            BacSiBLL bacSiBLL = new BacSiBLL();
            ChuyenKhoaBLL chuyenKhoaBLL = new ChuyenKhoaBLL();

            // Lấy danh sách bác sĩ và chuyên khoa
            var danhSachBacSi = bacSiBLL.LayDanhSach();
            var danhSachChuyenKhoa = chuyenKhoaBLL.LayDanhSach();

            // Ưu tiên bác sĩ có ảnh và hồ sơ chuyên môn đầy đủ
            var ketQua = danhSachBacSi
                .OrderByDescending(bs =>
                    !string.IsNullOrWhiteSpace(bs.AnhDaiDien)
                        ? 1 : 0)
                .ThenByDescending(bs =>
                    !string.IsNullOrWhiteSpace(bs.HocVi)
                        ? 1 : 0)
                .ThenByDescending(bs =>
                    bs.SoNamKinhNghiem ?? 0)
                .ThenBy(bs => bs.MaBacSi)
                .Take(3)
                .Select(bs => new
                {
                    bs.MaBacSi,
                    bs.HoTen,
                    bs.AnhDaiDien,
                    bs.HocVi,
                    bs.SoNamKinhNghiem,

                    TenChuyenKhoa = danhSachChuyenKhoa
                        .Where(ck => ck.MaChuyenKhoa == bs.MaChuyenKhoa)
                        .Select(ck => ck.TenChuyenKhoa)
                        .FirstOrDefault() ?? "Đang cập nhật"
                })
                .ToList();

            rptBacSiNoiBat.DataSource = ketQua;
            rptBacSiNoiBat.DataBind();
        }
        protected string LayIconChuyenKhoa(string tenChuyenKhoa)
        {
            string ten = (tenChuyenKhoa ?? "").ToLower().Trim();

            if (ten.Contains("nội"))
                return "fa-heart-pulse";

            if (ten.Contains("nhi"))
                return "fa-baby";

            if (ten.Contains("da liễu"))
                return "fa-hand-dots";

            if (ten.Contains("tai mũi họng"))
                return "fa-ear-listen";

            if (ten.Contains("răng") || ten.Contains("nha"))
                return "fa-tooth";

            if (ten.Contains("xét nghiệm"))
                return "fa-microscope";

            if (ten.Contains("tim"))
                return "fa-heart";

            if (ten.Contains("mắt"))
                return "fa-eye";

            if (ten.Contains("xương") || ten.Contains("chấn thương"))
                return "fa-bone";

            if (ten.Contains("thần kinh"))
                return "fa-brain";

            if (ten.Contains("sản") || ten.Contains("phụ khoa"))
                return "fa-person-pregnant";

            return "fa-stethoscope";
        }

        protected string LayMauChuyenKhoa(string tenChuyenKhoa)
        {
            string ten = (tenChuyenKhoa ?? "").ToLower().Trim();

            if (ten.Contains("nội"))
                return "blue";

            if (ten.Contains("nhi"))
                return "pink";

            if (ten.Contains("da liễu"))
                return "green";

            if (ten.Contains("tai mũi họng"))
                return "orange";

            if (ten.Contains("răng") || ten.Contains("nha"))
                return "purple";

            if (ten.Contains("xét nghiệm"))
                return "cyan";

            if (ten.Contains("tim"))
                return "pink";

            if (ten.Contains("mắt"))
                return "cyan";

            if (ten.Contains("xương") || ten.Contains("chấn thương"))
                return "orange";

            if (ten.Contains("thần kinh"))
                return "purple";

            if (ten.Contains("sản") || ten.Contains("phụ khoa"))
                return "green";

            return "blue";
        }
        protected string LayClassIcon(string tenChuyenKhoa)
        {
            return "specialty-icon " + LayMauChuyenKhoa(tenChuyenKhoa);
        }

        protected string LayClassFontAwesome(string tenChuyenKhoa)
        {
            return "fa-solid " + LayIconChuyenKhoa(tenChuyenKhoa);
        }
    }
}