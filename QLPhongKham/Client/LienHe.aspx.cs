using QLPhongKham.BLL;
using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QLPhongKham.Client
{
    public partial class LienHe : System.Web.UI.Page
    {
        private const string KhoaCsrf = "LienHe.Csrf";
        private readonly LienHeBLL lienHeBLL = new LienHeBLL();

        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session[KhoaCsrf] == null)
                Session[KhoaCsrf] = Guid.NewGuid().ToString("N");

            ViewStateUserKey = (string)Session[KhoaCsrf];
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnGuiLienHe_Click(object sender, EventArgs e)
        {
            lblThongBao.Text = "";

            try
            {
                // Bước 1: Lấy thông tin từ giao diện
                LienHeDTO lienHe = new LienHeDTO
                {
                    HoTen = txtHoTen.Text,
                    Email = txtEmail.Text,
                    SoDienThoai = txtSoDienThoai.Text,
                    ChuDe = txtChuDe.Text,
                    NoiDung = txtNoiDung.Text
                };

                // Bước 2: Gọi BLL kiểm tra và lưu dữ liệu
                bool ketQua = lienHeBLL.Them(
                    lienHe,
                    Request.UserHostAddress,
                    Convert.ToString(Session[KhoaCsrf]));

                if (ketQua)
                {
                    // Bước 3: Thông báo thành công
                    lblThongBao.ForeColor = Color.Green;
                    lblThongBao.Text =
                        "Gửi lời nhắn thành công! " +
                        "LEOCare đã tiếp nhận thông tin của bạn.";

                    // Bước 4: Xóa dữ liệu trên form
                    LamMoiForm();
                }
                else
                {
                    lblThongBao.ForeColor = Color.Red;
                    lblThongBao.Text =
                        "Không thể gửi lời nhắn. " +
                        "Vui lòng thử lại.";
                }
            }
            catch (ArgumentException ex)
            {
                // Lỗi dữ liệu đầu vào từ BLL
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.Text =
                    Server.HtmlEncode(ex.Message);
            }
            catch (Exception)
            {
                // Không hiển thị lỗi hệ thống cho người dùng
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.Text =
                    "Đã xảy ra lỗi khi gửi lời nhắn. " +
                    "Vui lòng thử lại sau.";
            }
        }

        private void LamMoiForm()
        {
            txtHoTen.Text = "";
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
            txtChuDe.Text = "";
            txtNoiDung.Text = "";
        }
    }
}