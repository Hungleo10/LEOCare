
using QLPhongKham.BLL;
using QLPhongKham.Models;
using QLPhongKham.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;

namespace QLPhongKham.BacSi
{
    public partial class LichLamViec : TrangBacSi
    {
        private readonly LichLamViecBLL lichBLL = new LichLamViecBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                HienThiLichLamViec();
            }
        }

        private void HienThiLichLamViec()
        {
            // Chỉ lấy lịch của bác sĩ đang đăng nhập
            List<LichLamViecDTO> danhSach =
                lichBLL.LayTheoBacSi(HoSoBacSi.MaBacSi);

            DateTime homNay = DateTime.Today;

            // Thống kê trên toàn bộ lịch của bác sĩ
            lblTongCa.Text = danhSach.Count.ToString();

            lblCaHomNay.Text = danhSach.Count(
                lich => lich.NgayLam.Date == homNay
            ).ToString();

            lblCaSapToi.Text = danhSach.Count(
                lich => lich.NgayLam.Date > homNay ||
                (lich.NgayLam.Date == homNay &&
                 lich.GioBatDau > DateTime.Now.TimeOfDay)
            ).ToString();

            // Lọc danh sách theo ngày được chọn
            DateTime ngayLoc;

            if (!string.IsNullOrWhiteSpace(txtNgayLoc.Text))
            {
                if (DateTime.TryParse(
                    txtNgayLoc.Text, out ngayLoc))
                {
                    danhSach = danhSach.Where(
                        lich => lich.NgayLam.Date == ngayLoc.Date
                    ).ToList();
                }
            }

            gvLichLamViec.DataSource = danhSach;
            gvLichLamViec.DataBind();
        }

        protected void btnLoc_Click(object sender, EventArgs e)
        {
            HienThiLichLamViec();
        }

        protected void btnXemTatCa_Click(object sender, EventArgs e)
        {
            // Xóa ngày đang được chọn
            txtNgayLoc.Text = "";

            // Hiển thị lại toàn bộ lịch của bác sĩ đăng nhập
            HienThiLichLamViec();
        }

    }
}
