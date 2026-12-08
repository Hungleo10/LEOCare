using QLPhongKham.DAL;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace QLPhongKham.BLL
{
    public class EmailBLL
    {
        public bool GuiOTP(
            string email,
            string maOTP,
            string mucDich,
            out string thongBao)
        {
            return GuiOTP(email, maOTP, mucDich, out thongBao, out _);
        }

        public bool GuiOTP(
            string email,
            string maOTP,
            string mucDich,
            out string thongBao,
            out string maLoi)
        {
            thongBao = "Không thể gửi email xác minh.";
            maLoi = "";

            email = (email ?? "").Trim();

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(maOTP))
            {
                maLoi = "SMTP_RECIPIENT_OR_OTP_INVALID";
                return false;
            }

            string host = (ConfigurationManager.AppSettings["SmtpHost"] ?? "").Trim();
            string portText = ConfigurationManager.AppSettings["SmtpPort"];
            string sslText = ConfigurationManager.AppSettings["SmtpEnableSsl"];
            string userName = (ConfigurationManager.AppSettings["SmtpUserName"] ?? "").Trim();
            string appPasswordRaw = ConfigurationManager.AppSettings["SmtpAppPassword"];
            string fromEmail = (ConfigurationManager.AppSettings["SmtpFromEmail"] ?? "").Trim();
            string fromName = (ConfigurationManager.AppSettings["SmtpFromName"] ?? "").Trim();

            bool laGmail = string.Equals(
                host, "smtp.gmail.com", StringComparison.OrdinalIgnoreCase);
            bool appPasswordCoKhoangTrang = CoKhoangTrang(appPasswordRaw);
            string appPassword = laGmail
                ? LoaiBoKhoangTrang(appPasswordRaw)
                : appPasswordRaw;

            int port = 587;
            bool portHopLe = true;
            if (!string.IsNullOrWhiteSpace(portText) &&
                !int.TryParse(portText.Trim(), out port))
            {
                portHopLe = false;
            }

            if (port <= 0)
                port = 587;

            bool enableSsl = true;
            bool sslHopLe = true;
            if (!string.IsNullOrWhiteSpace(sslText) &&
                !bool.TryParse(sslText.Trim(), out enableSsl))
            {
                sslHopLe = false;
            }

            bool userNameLaEmail = LaEmail(userName);
            bool fromLaEmail = LaEmail(fromEmail);
            int doDaiAppPassword = appPassword == null ? 0 : appPassword.Length;

            if (!portHopLe)
            {
                maLoi = "SMTP_CONFIG_PORT";
                thongBao = "Cấu hình cổng SMTP không hợp lệ.";
                GhiLogChanDoan(maLoi, null, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                return false;
            }

            if (!sslHopLe)
            {
                maLoi = "SMTP_CONFIG_SSL";
                thongBao = "Cấu hình SSL SMTP không hợp lệ.";
                GhiLogChanDoan(maLoi, null, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                return false;
            }

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                maLoi = "SMTP_CONFIG_MISSING";
                thongBao = "Cấu hình gửi email chưa được thiết lập.";
                GhiLogChanDoan(maLoi, null, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                return false;
            }

            if (laGmail && port != 587)
            {
                maLoi = "SMTP_GMAIL_PORT";
                thongBao = "Gmail SMTP phải dùng cổng 587 với STARTTLS.";
                GhiLogChanDoan(maLoi, null, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                return false;
            }

            if (laGmail && !enableSsl)
            {
                maLoi = "SMTP_GMAIL_STARTTLS";
                thongBao = "Gmail SMTP phải bật STARTTLS.";
                GhiLogChanDoan(maLoi, null, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                return false;
            }

            if (string.IsNullOrWhiteSpace(fromEmail))
                fromEmail = userName;

            fromEmail = fromEmail.Trim();
            fromLaEmail = LaEmail(fromEmail);

            if (!LaEmail(email))
            {
                maLoi = "SMTP_RECIPIENT_INVALID";
                thongBao = "Địa chỉ nhận email không hợp lệ.";
                GhiLogChanDoan(maLoi, null, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                return false;
            }

            if (!fromLaEmail)
            {
                maLoi = "SMTP_FROM_INVALID";
                thongBao = "Địa chỉ gửi email không hợp lệ.";
                GhiLogChanDoan(maLoi, null, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                return false;
            }

            if (string.IsNullOrWhiteSpace(fromName))
                fromName = "LEOCare";

            try
            {
                MailAddress diaChiNhan = new MailAddress(email);
                MailAddress diaChiGui = new MailAddress(fromEmail, fromName);

                using (MailMessage message =
                    new MailMessage(diaChiGui, diaChiNhan))
                {
                    message.Subject = TaoTieuDe(mucDich);
                    message.SubjectEncoding = Encoding.UTF8;
                    message.Body = TaoNoiDungHtml(maOTP, mucDich);
                    message.BodyEncoding = Encoding.UTF8;
                    message.IsBodyHtml = true;

                    using (SmtpClient client = new SmtpClient(host, port))
                    {
                        client.DeliveryMethod = SmtpDeliveryMethod.Network;
                        client.EnableSsl = enableSsl;
                        client.UseDefaultCredentials = false;
                        client.Credentials = new NetworkCredential(
                            userName,
                            appPassword);
                        client.Timeout = 15000;

                        client.Send(message);
                    }
                }

                maLoi = "SMTP_OK";
                thongBao = "Đã gửi email.";
                return true;
            }
            catch (SmtpException ex)
            {
                maLoi = PhanLoaiLoiSmtp(ex);
                GhiLogChanDoan(maLoi, ex, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                thongBao = ThongBaoLoiGuiEmail(maLoi);
                return false;
            }
            catch (FormatException ex)
            {
                maLoi = "SMTP_FROM_INVALID";
                GhiLogChanDoan(maLoi, ex, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                thongBao = "Địa chỉ gửi email không hợp lệ.";
                return false;
            }
            catch (ArgumentException ex)
            {
                maLoi = "SMTP_FROM_INVALID";
                GhiLogChanDoan(maLoi, ex, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                thongBao = "Địa chỉ gửi email không hợp lệ.";
                return false;
            }
            catch (Exception ex)
            {
                maLoi = PhanLoaiLoiChung(ex);
                GhiLogChanDoan(maLoi, ex, laGmail, port, enableSsl,
                    userNameLaEmail, fromLaEmail, doDaiAppPassword,
                    appPasswordCoKhoangTrang);
                thongBao = ThongBaoLoiGuiEmail(maLoi);
                return false;
            }
        }

        private static bool LaEmail(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
                return false;

            try
            {
                MailAddress diaChi = new MailAddress(giaTri);

                return string.Equals(
                    diaChi.Address,
                    giaTri,
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        private static bool CoKhoangTrang(string giaTri)
        {
            if (string.IsNullOrEmpty(giaTri))
                return false;

            foreach (char c in giaTri)
            {
                if (char.IsWhiteSpace(c))
                    return true;
            }

            return false;
        }

        private static string LoaiBoKhoangTrang(string giaTri)
        {
            if (string.IsNullOrEmpty(giaTri))
                return giaTri;

            StringBuilder ketQua = new StringBuilder(giaTri.Length);

            foreach (char c in giaTri)
            {
                if (!char.IsWhiteSpace(c))
                    ketQua.Append(c);
            }

            return ketQua.ToString();
        }

        private static string PhanLoaiLoiSmtp(SmtpException ex)
        {
            if (ex == null)
                return "SMTP_FAILED";

            int status = (int)ex.StatusCode;

            if (status == 535 || status == 534 || status == 454)
                return "SMTP_AUTH_FAILED";

            if (status == 530 || status == 538)
                return "SMTP_STARTTLS_REQUIRED";

            if (status == 421 || status == 450 || status == 451 || status == 452)
                return "SMTP_NETWORK_FAILED";

            return PhanLoaiLoiChung(ex);
        }

        private static string PhanLoaiLoiChung(Exception ex)
        {
            Exception inner = ex?.InnerException;
            Exception sau = inner?.InnerException;

            WebException web = ex as WebException
                ?? inner as WebException
                ?? sau as WebException;

            if (web != null)
            {
                switch (web.Status)
                {
                    case WebExceptionStatus.TrustFailure:
                    case WebExceptionStatus.SecureChannelFailure:
                        return "SMTP_TLS_FAILED";

                    case WebExceptionStatus.Timeout:
                        return "SMTP_TIMEOUT";

                    case WebExceptionStatus.NameResolutionFailure:
                    case WebExceptionStatus.ConnectFailure:
                    case WebExceptionStatus.ProxyNameResolutionFailure:
                        return "SMTP_NETWORK_FAILED";
                }
            }

            if (ex is System.Security.Authentication.AuthenticationException ||
                inner is System.Security.Authentication.AuthenticationException ||
                sau is System.Security.Authentication.AuthenticationException)
            {
                return "SMTP_TLS_FAILED";
            }

            if (ex is System.Net.Sockets.SocketException ||
                inner is System.Net.Sockets.SocketException ||
                sau is System.Net.Sockets.SocketException)
            {
                return "SMTP_NETWORK_FAILED";
            }

            return "SMTP_FAILED";
        }

        private static string ThongBaoLoiGuiEmail(string maLoi)
        {
            switch (maLoi)
            {
                case "SMTP_CONFIG_MISSING":
                case "SMTP_CONFIG_PORT":
                case "SMTP_CONFIG_SSL":
                case "SMTP_GMAIL_PORT":
                case "SMTP_GMAIL_STARTTLS":
                case "SMTP_FROM_INVALID":
                case "SMTP_RECIPIENT_INVALID":
                    return "Hệ thống chưa gửi được email xác minh. Vui lòng liên hệ hỗ trợ.";

                case "SMTP_AUTH_FAILED":
                    return "Không thể xác thực tài khoản gửi email. Vui lòng liên hệ hỗ trợ.";

                case "SMTP_TLS_FAILED":
                case "SMTP_STARTTLS_REQUIRED":
                    return "Không thể thiết lập kết nối bảo mật tới máy chủ email. Vui lòng liên hệ hỗ trợ.";

                case "SMTP_NETWORK_FAILED":
                case "SMTP_TIMEOUT":
                    return "Không thể kết nối tới máy chủ email. Vui lòng thử lại sau.";

                default:
                    return "Không gửi được email xác minh. Vui lòng thử lại sau.";
            }
        }

        private static void GhiLogChanDoan(
            string maLoi,
            Exception ex,
            bool laGmail,
            int port,
            bool enableSsl,
            bool userNameLaEmail,
            bool fromLaEmail,
            int doDaiAppPassword,
            bool appPasswordCoKhoangTrang)
        {
            SmtpException smtpEx = ex as SmtpException;

            if (smtpEx == null && ex?.InnerException != null)
                smtpEx = ex.InnerException as SmtpException;

            WebException webEx = ex as WebException;

            if (webEx == null && ex?.InnerException != null)
                webEx = ex.InnerException as WebException;

            if (webEx == null && ex?.InnerException?.InnerException != null)
                webEx = ex.InnerException.InnerException as WebException;

            if (webEx == null && smtpEx?.InnerException != null)
                webEx = smtpEx.InnerException as WebException;

            string smtpStatus = smtpEx != null
                ? smtpEx.StatusCode.ToString()
                : "-";

            string innerType = "-";

            if (ex?.InnerException != null)
                innerType = ex.InnerException.GetType().Name;
            else if (smtpEx?.InnerException != null)
                innerType = smtpEx.InnerException.GetType().Name;

            string webStatus = webEx != null
                ? webEx.Status.ToString()
                : "-";

            Trace.TraceError(
                "LEOCare SMTP: MaLoi={0}; SmtpStatus={1}; Inner={2}; WebStatus={3}; " +
                "TLS={4}; Gmail={5}; Port={6}; StartTls={7}; UserIsEmail={8}; " +
                "FromIsEmail={9}; AppPasswordLength={10}; AppPasswordHasWhitespace={11}",
                maLoi,
                smtpStatus,
                innerType,
                webStatus,
                ServicePointManager.SecurityProtocol,
                laGmail,
                port,
                enableSsl,
                userNameLaEmail,
                fromLaEmail,
                doDaiAppPassword,
                appPasswordCoKhoangTrang);
        }

        private static string TaoTieuDe(string mucDich)
        {
            if (mucDich == OTPDAL.MucDichXacMinhEmail)
                return "LEOCare - Mã xác minh email";

            if (mucDich == OTPDAL.MucDichKhoiPhucTenDangNhap)
                return "LEOCare - Mã khôi phục tên đăng nhập";

            return "LEOCare - Mã đặt lại mật khẩu";
        }

        private static string TaoNoiDungHtml(string maOTP, string mucDich)
        {
            bool laXacMinhEmail = mucDich == OTPDAL.MucDichXacMinhEmail;
            bool laKhoiPhucTenDangNhap =
                mucDich == OTPDAL.MucDichKhoiPhucTenDangNhap;

            string tieuDe = laXacMinhEmail
                ? "Xác minh email"
                : laKhoiPhucTenDangNhap
                    ? "Khôi phục tên đăng nhập"
                    : "Đặt lại mật khẩu";

            string moTa = laXacMinhEmail
                ? "Bạn đang xác minh email cho tài khoản LEOCare."
                : laKhoiPhucTenDangNhap
                    ? "Bạn đã yêu cầu khôi phục tên đăng nhập tài khoản LEOCare."
                    : "Bạn đã yêu cầu đặt lại mật khẩu tài khoản LEOCare.";

            string maAnToan = WebUtility.HtmlEncode(maOTP ?? "");

            string html = @"
<!DOCTYPE html>
<html lang=""vi"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>{{TIEU_DE}}</title>
</head>
<body style=""margin:0;padding:0;background:#f1f7fa;font-family:'Segoe UI',Arial,sans-serif;color:#193b50;"">
    <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background:#f1f7fa;padding:28px 12px;"">
        <tr>
            <td align=""center"">
                <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""max-width:560px;background:#ffffff;border-radius:18px;overflow:hidden;box-shadow:0 10px 35px rgba(8,124,174,0.12);"">
                    <tr>
                        <td style=""background:#087cae;background:linear-gradient(135deg,#087cae,#0794ae);padding:28px 30px;color:#ffffff;"">
                            <div style=""font-size:13px;letter-spacing:2px;font-weight:700;opacity:.9;"">LEOCARE</div>
                            <div style=""font-size:24px;font-weight:800;margin-top:8px;"">{{TIEU_DE}}</div>
                            <div style=""font-size:13px;line-height:1.6;margin-top:8px;color:#e1f3fb;"">
                                Chăm sóc sức khỏe toàn diện
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style=""padding:30px;"">
                            <p style=""margin:0 0 14px;font-size:15px;line-height:1.8;color:#344d5d;"">
                                Xin chào,
                            </p>
                            <p style=""margin:0 0 22px;font-size:14px;line-height:1.8;color:#5c7180;"">
                                {{MO_TA}}
                                Vui lòng sử dụng mã OTP bên dưới để tiếp tục.
                            </p>

                            <div style=""background:#f0f9ff;border:1px solid #d9eef9;border-radius:14px;padding:22px;text-align:center;"">
                                <div style=""font-size:12px;letter-spacing:1px;color:#64748b;font-weight:700;text-transform:uppercase;"">
                                    Mã OTP của bạn
                                </div>
                                <div style=""font-size:36px;line-height:1.3;letter-spacing:10px;font-weight:800;color:#087cae;margin-top:12px;"">
                                    {{OTP}}
                                </div>
                                <div style=""font-size:12px;color:#64748b;margin-top:12px;"">
                                    Mã có hiệu lực trong 5 phút.
                                </div>
                            </div>

                            <p style=""margin:22px 0 0;font-size:13px;line-height:1.8;color:#5c7180;"">
                                Tuyệt đối không chia sẻ mã này với bất kỳ ai.
                                LEOCare sẽ không bao giờ yêu cầu bạn cung cấp mật khẩu
                                hoặc mã OTP qua điện thoại.
                            </p>

                            <p style=""margin:22px 0 0;font-size:13px;line-height:1.8;color:#8a9aa7;"">
                                Nếu bạn không thực hiện yêu cầu này, hãy bỏ qua email này.
                            </p>
                        </td>
                    </tr>
                    <tr>
                        <td style=""background:#f8fbfd;padding:18px 30px;text-align:center;font-size:12px;line-height:1.7;color:#8a9aa7;border-top:1px solid #e9eff4;"">
                            © 2026 LEOCare. Chăm sóc sức khỏe toàn diện.
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

            return html
                .Replace("{{TIEU_DE}}", WebUtility.HtmlEncode(tieuDe))
                .Replace("{{MO_TA}}", WebUtility.HtmlEncode(moTa))
                .Replace("{{OTP}}", maAnToan);
        }
    }
}
