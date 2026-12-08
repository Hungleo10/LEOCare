<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuenMatKhau.aspx.cs" Inherits="QLPhongKham.QuenMatKhau" ResponseEncoding="utf-8" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Khôi phục tài khoản - LEOCare</title>
    <style>
        * {
            box-sizing: border-box;
        }

        body {
            margin: 0;
            min-height: 100vh;
            font-family: 'Segoe UI', Arial, sans-serif;
            color: #193b50;
            background:
                radial-gradient(circle at 12% 18%, rgba(8, 124, 174, 0.14), transparent 32%),
                radial-gradient(circle at 88% 82%, rgba(16, 169, 158, 0.12), transparent 34%),
                #f1f7fa;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 28px 16px;
        }

        form {
            width: 100%;
            display: flex;
            justify-content: center;
        }

        .page-shell {
            width: 100%;
            max-width: 520px;
        }

        .brand {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 12px;
            margin-bottom: 22px;
            text-decoration: none;
            color: #193b50;
        }

        .brand-icon {
            width: 46px;
            height: 46px;
            border-radius: 14px;
            background: linear-gradient(145deg, #087cae, #0a9f95);
            color: #ffffff;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 24px;
            box-shadow: 0 8px 20px rgba(8, 124, 174, 0.22);
        }

        .brand-text strong {
            display: block;
            font-size: 20px;
            letter-spacing: 1.5px;
        }

        .brand-text span {
            display: block;
            margin-top: 2px;
            color: #7c909d;
            font-size: 9px;
            letter-spacing: 1.4px;
        }

        .card {
            background: #ffffff;
            border: 1px solid #e4eef4;
            border-radius: 22px;
            padding: 30px;
            box-shadow: 0 22px 55px rgba(25, 59, 80, 0.12);
        }

        .steps {
            display: flex;
            align-items: center;
            gap: 8px;
            margin-bottom: 26px;
        }

        .step {
            flex: 1;
            display: flex;
            align-items: center;
            gap: 8px;
            min-width: 0;
            color: #94a4af;
            font-size: 11px;
            font-weight: 600;
        }

        .step::after {
            content: "";
            flex: 1;
            height: 2px;
            border-radius: 2px;
            background: #e6eef3;
        }

        .step:last-child::after {
            display: none;
        }

        .step-number {
            width: 28px;
            height: 28px;
            flex: 0 0 28px;
            border-radius: 50%;
            background: #eef4f8;
            color: #78909f;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 12px;
            font-weight: 700;
        }

        .step.active {
            color: #087cae;
        }

        .step.active .step-number {
            background: #087cae;
            color: #ffffff;
            box-shadow: 0 0 0 4px rgba(8, 124, 174, 0.12);
        }

        .step.done {
            color: #0f8b67;
        }

        .step.done .step-number {
            background: #e8f7f0;
            color: #0f8b67;
        }

        .view-head {
            margin-bottom: 22px;
        }

        .view-head h1 {
            margin: 0 0 9px;
            font-size: 26px;
            line-height: 1.3;
        }

        .view-head p {
            margin: 0;
            color: #7d8f9c;
            font-size: 13px;
            line-height: 1.7;
        }

        .field {
            margin-bottom: 18px;
        }

        .field label {
            display: block;
            margin-bottom: 8px;
            color: #36566a;
            font-size: 13px;
            font-weight: 600;
        }

        .input-control {
            width: 100%;
            height: 50px;
            padding: 0 14px;
            border: 1px solid #dce7ef;
            border-radius: 11px;
            outline: none;
            background: #f8fbfd;
            color: #193b50;
            font: inherit;
            font-size: 14px;
            transition: 0.2s;
        }

        .input-control:focus {
            border-color: #087cae;
            background: #ffffff;
            box-shadow: 0 0 0 4px rgba(8, 124, 174, 0.1);
        }

        .input-control::placeholder {
            color: #a5b2bb;
        }

        .password-wrap {
            position: relative;
        }

        .password-wrap .input-control {
            padding-right: 66px;
        }

        .toggle-btn {
            position: absolute;
            top: 50%;
            right: 10px;
            transform: translateY(-50%);
            border: none;
            background: transparent;
            color: #087cae;
            font-size: 12px;
            font-weight: 700;
            cursor: pointer;
            padding: 6px;
        }

        .btn-primary,
        .btn-secondary {
            width: 100%;
            min-height: 50px;
            border: none;
            border-radius: 11px;
            font-family: inherit;
            font-size: 14px;
            font-weight: 700;
            cursor: pointer;
            transition: 0.2s;
        }

        .btn-primary {
            background: linear-gradient(100deg, #087cae, #0a9f95);
            color: #ffffff;
            box-shadow: 0 9px 20px rgba(8, 124, 174, 0.2);
            margin-top: 6px;
        }

        .btn-primary:hover {
            transform: translateY(-1px);
            box-shadow: 0 12px 24px rgba(8, 124, 174, 0.26);
        }

        .btn-secondary {
            background: #eef4f8;
            color: #36566a;
            margin-top: 10px;
        }

        .btn-secondary:hover {
            background: #e3edf4;
        }

        .btn-link {
            display: inline-block;
            width: auto;
            min-height: 0;
            margin-top: 14px;
            border: none;
            background: transparent;
            color: #087cae;
            font: inherit;
            font-size: 12px;
            font-weight: 600;
            cursor: pointer;
            padding: 0;
        }

        .btn-link:hover {
            text-decoration: underline;
        }

        .field-error {
            display: block;
            margin-top: 6px;
            color: #c0263c;
            font-size: 11px;
            line-height: 1.5;
        }

        .page-message {
            display: block;
            margin-bottom: 20px;
            padding: 12px 14px;
            border-radius: 10px;
            font-size: 13px;
            line-height: 1.65;
            border: 1px solid transparent;
        }

        .page-message.error {
            background: #fff1f2;
            border-color: #f6c9cf;
            color: #a51f35;
        }

        .page-message.success {
            background: #eaf8f1;
            border-color: #bde5d2;
            color: #116b4f;
        }

        .hint {
            display: block;
            margin-top: 8px;
            color: #90a0ab;
            font-size: 11px;
            line-height: 1.6;
        }

        .form-footer {
            margin-top: 20px;
            padding-top: 18px;
            border-top: 1px solid #eef3f6;
            text-align: center;
            font-size: 12px;
            color: #8fa0ab;
        }

        .form-footer a {
            color: #087cae;
            font-weight: 700;
            text-decoration: none;
        }

        .form-footer a:hover {
            text-decoration: underline;
        }

        .button-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 10px;
        }

        .button-row .btn-primary,
        .button-row .btn-secondary {
            margin-top: 6px;
        }

        .mode-switch {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 6px;
            padding: 5px;
            margin-bottom: 22px;
            background: #eef4f8;
            border-radius: 12px;
        }

        .mode-btn {
            display: block;
            min-height: 40px;
            padding: 9px 10px;
            border: none;
            border-radius: 9px;
            background: transparent;
            color: #6c8292;
            font: inherit;
            font-size: 12px;
            font-weight: 700;
            text-align: center;
            text-decoration: none;
            cursor: pointer;
        }

        .mode-btn.active {
            background: #ffffff;
            color: #087cae;
            box-shadow: 0 3px 10px rgba(25, 59, 80, 0.10);
        }

        .support-box {
            margin-top: 20px;
            padding: 14px 16px;
            border: 1px solid #e4eef4;
            border-radius: 12px;
            background: #f8fbfd;
            color: #7d8f9c;
            font-size: 12px;
            line-height: 1.7;
        }

        .support-box strong {
            color: #36566a;
        }

        .support-box a {
            color: #087cae;
            font-weight: 700;
            text-decoration: none;
        }

        .support-box a:hover {
            text-decoration: underline;
        }

        .username-reveal {
            margin: 18px 0;
            padding: 20px;
            border: 1px solid #bde5d2;
            border-radius: 12px;
            background: #eaf8f1;
            text-align: center;
        }

        .username-reveal span {
            display: block;
            color: #116b4f;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .username-reveal strong {
            display: block;
            color: #0b5f45;
            font-size: 22px;
            font-weight: 800;
            overflow-wrap: anywhere;
        }

        @media (max-width: 480px) {
            body {
                padding: 18px 12px;
                align-items: flex-start;
            }

            .card {
                padding: 22px 18px;
                border-radius: 18px;
            }

            .view-head h1 {
                font-size: 23px;
            }

            .step {
                font-size: 10px;
            }

            .button-row {
                grid-template-columns: 1fr;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="page-shell">

            <a href="<%= ResolveUrl("~/Login.aspx") %>" class="brand">
                <div class="brand-icon">&#9829;</div>
                <div class="brand-text">
                    <strong>LEOCARE</strong>
                    <span>CHĂM SÓC SỨC KHỎE TOÀN DIỆN</span>
                </div>
            </a>

            <div class="card">

                <div class="steps">
                    <asp:Panel ID="pnlBuoc1" runat="server" CssClass="step active">
                        <span class="step-number">1</span>
                        <asp:Label ID="lblBuoc1" runat="server" Text="Thông tin" />
                    </asp:Panel>

                    <asp:Panel ID="pnlBuoc2" runat="server" CssClass="step">
                        <span class="step-number">2</span>
                        <asp:Label ID="lblBuoc2" runat="server" Text="Xác minh" />
                    </asp:Panel>

                    <asp:Panel ID="pnlBuoc3" runat="server" CssClass="step">
                        <span class="step-number">3</span>
                        <asp:Label ID="lblBuoc3" runat="server" Text="Mật khẩu" />
                    </asp:Panel>
                </div>

                <asp:Panel ID="pnlCheDo" runat="server" CssClass="mode-switch">
                    <asp:LinkButton ID="btnCheDoMatKhau"
                        runat="server"
                        CssClass="mode-btn active"
                        CausesValidation="false"
                        OnClick="btnCheDoMatKhau_Click">
                        Quên mật khẩu
                    </asp:LinkButton>

                    <asp:LinkButton ID="btnCheDoTenDangNhap"
                        runat="server"
                        CssClass="mode-btn"
                        CausesValidation="false"
                        OnClick="btnCheDoTenDangNhap_Click">
                        Quên tên đăng nhập
                    </asp:LinkButton>
                </asp:Panel>

                <asp:Label ID="lblThongBao"
                    runat="server"
                    EnableViewState="false"
                    Visible="false"
                    aria-live="polite"
                    CssClass="page-message error" />

                <asp:MultiView ID="mvQuenMatKhau"
                    runat="server"
                    ActiveViewIndex="0">

                    <asp:View ID="vwNhapThongTin" runat="server">
                        <div class="view-head">
                            <h1><asp:Label ID="lblTieuDeBuoc1" runat="server" Text="Khôi phục tài khoản" /></h1>
                            <p><asp:Label ID="lblMoTaBuoc1" runat="server" Text="Chọn hình thức khôi phục và nhập thông tin tương ứng." /></p>
                        </div>

                        <asp:Panel ID="pnlNhapTenDangNhap" runat="server">
                            <div class="field">
                                <label for="<%= txtTenDangNhap.ClientID %>">Tên đăng nhập</label>
                                <asp:TextBox ID="txtTenDangNhap"
                                    runat="server"
                                    CssClass="input-control"
                                    MaxLength="50"
                                    EnableViewState="false"
                                    autocomplete="username"
                                    placeholder="Nhập tên đăng nhập" />

                                <asp:RequiredFieldValidator ID="rfvTenDangNhap"
                                    runat="server"
                                    ControlToValidate="txtTenDangNhap"
                                    ValidationGroup="NhapThongTin"
                                    Display="Dynamic"
                                    CssClass="field-error"
                                    ErrorMessage="Vui lòng nhập tên đăng nhập." />
                            </div>
                        </asp:Panel>

                        <div class="field">
                            <label for="<%= txtEmail.ClientID %>"><asp:Label ID="lblNhanEmail" runat="server" Text="Email đã xác minh" /></label>
                            <asp:TextBox ID="txtEmail"
                                runat="server"
                                CssClass="input-control"
                                MaxLength="100"
                                TextMode="Email"
                                EnableViewState="false"
                                autocomplete="email"
                                placeholder="demo@example.com" />

                            <asp:RequiredFieldValidator ID="rfvEmail"
                                runat="server"
                                ControlToValidate="txtEmail"
                                ValidationGroup="NhapThongTin"
                                Display="Dynamic"
                                CssClass="field-error"
                                ErrorMessage="Vui lòng nhập email." />

                            <asp:RegularExpressionValidator ID="revEmail"
                                runat="server"
                                ControlToValidate="txtEmail"
                                ValidationGroup="NhapThongTin"
                                Display="Dynamic"
                                CssClass="field-error"
                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                ErrorMessage="Email không hợp lệ." />
                        </div>

                        <asp:Button ID="btnGuiMa"
                            runat="server"
                            Text="Gửi mã xác minh"
                            CssClass="btn-primary"
                            OnClick="btnGuiMa_Click"
                            ValidationGroup="NhapThongTin" />

                        <div class="form-footer">
                            <a href="<%= ResolveUrl("~/Login.aspx") %>">Quay lại đăng nhập</a>
                        </div>
                    </asp:View>

                    <asp:View ID="vwXacMinhOTP" runat="server">
                        <div class="view-head">
                            <h1>Xác minh OTP</h1>
                            <p>
                                Nếu thông tin hợp lệ, mã xác minh đã được gửi tới email đã đăng ký.
                                Vui lòng kiểm tra hộp thư và nhập mã 6 chữ số.
                            </p>
                        </div>

                        <div class="field">
                            <label for="<%= txtOTP.ClientID %>">Mã xác minh</label>
                            <asp:TextBox ID="txtOTP"
                                runat="server"
                                CssClass="input-control"
                                MaxLength="6"
                                EnableViewState="false"
                                autocomplete="one-time-code"
                                inputmode="numeric"
                                placeholder="Nhập 6 chữ số" />

                            <asp:RequiredFieldValidator ID="rfvOTP"
                                runat="server"
                                ControlToValidate="txtOTP"
                                ValidationGroup="XacMinhOTP"
                                Display="Dynamic"
                                CssClass="field-error"
                                ErrorMessage="Vui lòng nhập mã xác minh." />

                            <asp:RegularExpressionValidator ID="revOTP"
                                runat="server"
                                ControlToValidate="txtOTP"
                                ValidationGroup="XacMinhOTP"
                                Display="Dynamic"
                                CssClass="field-error"
                                ValidationExpression="^[0-9]{6}$"
                                ErrorMessage="Mã xác minh phải gồm 6 chữ số." />

                            <span class="hint">
                                Mã có hiệu lực 5 phút. Nếu không nhận được mã, vui lòng thử lại sau
                                hoặc <a href="<%= ResolveUrl("~/Client/LienHe.aspx") %>">liên hệ hỗ trợ</a>.
                                Không chia sẻ mã với bất kỳ ai.
                            </span>
                        </div>

                        <div class="button-row">
                            <asp:Button ID="btnXacNhanOTP"
                                runat="server"
                                Text="Xác minh"
                                CssClass="btn-primary"
                                OnClick="btnXacNhanOTP_Click"
                                ValidationGroup="XacMinhOTP" />

                            <asp:Button ID="btnGuiLaiOTP"
                                runat="server"
                                Text="Gửi lại mã"
                                CssClass="btn-secondary"
                                OnClick="btnGuiLaiOTP_Click"
                                CausesValidation="false" />
                        </div>

                        <asp:Button ID="btnQuayLaiNhap"
                            runat="server"
                            Text="Thay đổi thông tin"
                            CssClass="btn-link"
                            OnClick="btnQuayLaiNhap_Click"
                            CausesValidation="false" />
                    </asp:View>

                    <asp:View ID="vwDatMatKhau" runat="server">
                        <div class="view-head">
                            <h1>Đặt mật khẩu mới</h1>
                            <p>
                                Mật khẩu mới từ 8 đến 128 ký tự. Sau khi đặt lại, bạn cần đăng nhập lại.
                            </p>
                        </div>

                        <div class="field">
                            <label for="<%= txtMatKhauMoi.ClientID %>">Mật khẩu mới</label>
                            <div class="password-wrap">
                                <asp:TextBox ID="txtMatKhauMoi"
                                    runat="server"
                                    CssClass="input-control"
                                    TextMode="Password"
                                    MaxLength="128"
                                    EnableViewState="false"
                                    autocomplete="new-password"
                                    placeholder="Nhập mật khẩu mới" />

                                <button type="button"
                                    class="toggle-btn"
                                    onclick="togglePassword('<%= txtMatKhauMoi.ClientID %>', this)">
                                    Hiện
                                </button>
                            </div>

                            <asp:RequiredFieldValidator ID="rfvMatKhauMoi"
                                runat="server"
                                ControlToValidate="txtMatKhauMoi"
                                ValidationGroup="DatMatKhau"
                                Display="Dynamic"
                                CssClass="field-error"
                                ErrorMessage="Vui lòng nhập mật khẩu mới." />

                            <asp:RegularExpressionValidator ID="revDoDaiMatKhau"
                                runat="server"
                                ControlToValidate="txtMatKhauMoi"
                                ValidationGroup="DatMatKhau"
                                Display="Dynamic"
                                CssClass="field-error"
                                ValidationExpression="^[\s\S]{8,128}$"
                                ErrorMessage="Mật khẩu mới phải từ 8 đến 128 ký tự." />
                        </div>

                        <div class="field">
                            <label for="<%= txtXacNhanMatKhau.ClientID %>">Xác nhận mật khẩu mới</label>
                            <div class="password-wrap">
                                <asp:TextBox ID="txtXacNhanMatKhau"
                                    runat="server"
                                    CssClass="input-control"
                                    TextMode="Password"
                                    MaxLength="128"
                                    EnableViewState="false"
                                    autocomplete="new-password"
                                    placeholder="Nhập lại mật khẩu mới" />

                                <button type="button"
                                    class="toggle-btn"
                                    onclick="togglePassword('<%= txtXacNhanMatKhau.ClientID %>', this)">
                                    Hiện
                                </button>
                            </div>

                            <asp:RequiredFieldValidator ID="rfvXacNhanMatKhau"
                                runat="server"
                                ControlToValidate="txtXacNhanMatKhau"
                                ValidationGroup="DatMatKhau"
                                Display="Dynamic"
                                CssClass="field-error"
                                ErrorMessage="Vui lòng xác nhận mật khẩu mới." />

                            <asp:CompareValidator ID="cvXacNhanMatKhau"
                                runat="server"
                                ControlToValidate="txtXacNhanMatKhau"
                                ControlToCompare="txtMatKhauMoi"
                                Operator="Equal"
                                Type="String"
                                ValidationGroup="DatMatKhau"
                                Display="Dynamic"
                                CssClass="field-error"
                                ErrorMessage="Xác nhận mật khẩu không trùng khớp." />
                        </div>

                        <asp:Button ID="btnDatLaiMatKhau"
                            runat="server"
                            Text="Đặt lại mật khẩu"
                            CssClass="btn-primary"
                            OnClick="btnDatLaiMatKhau_Click"
                            ValidationGroup="DatMatKhau" />

                        <div class="form-footer">
                            <a href="<%= ResolveUrl("~/Login.aspx") %>">Quay lại đăng nhập</a>
                        </div>
                    </asp:View>

                    <asp:View ID="vwHienThiTenDangNhap" runat="server">
                        <div class="view-head">
                            <h1>Khôi phục thành công</h1>
                            <p>
                                Email đã được xác minh. Tên đăng nhập bên dưới
                                chỉ hiển thị một lần trong phiên này.
                            </p>
                        </div>

                        <div class="username-reveal">
                            <span>Tên đăng nhập của bạn</span>
                            <strong><asp:Label ID="lblTenDangNhapKhoiPhuc" runat="server" /></strong>

                            <button type="button"
                                class="btn-link"
                                onclick="copyUsername(this)">
                                Sao chép
                            </button>
                        </div>

                        <a href="<%= ResolveUrl("~/Login.aspx") %>"
                           class="btn-primary"
                           style="display:block;text-align:center;line-height:50px;text-decoration:none;">
                            Quay lại đăng nhập
                        </a>

                        <asp:Button ID="btnDungMatKhauNgay"
                            runat="server"
                            Text="Tôi cũng quên mật khẩu"
                            CssClass="btn-secondary"
                            OnClick="btnDungMatKhauNgay_Click"
                            CausesValidation="false" />
                    </asp:View>

                </asp:MultiView>

                <div class="support-box">
                    <strong>Bạn vẫn không thể truy cập tài khoản?</strong><br />
                    Vui lòng gửi yêu cầu tại
                    <a href="<%= ResolveUrl("~/Client/LienHe.aspx") %>">trang Liên hệ</a>
                    để được hỗ trợ.
                </div>

            </div>
        </div>
    </form>

    <script>
        function togglePassword(inputId, button) {
            var input = document.getElementById(inputId);

            if (!input || !button) {
                return;
            }

            var isPassword = input.getAttribute("type") === "password";
            input.setAttribute("type", isPassword ? "text" : "password");
            button.textContent = isPassword ? "Ẩn" : "Hiện";
        }

        function copyUsername(button) {
            var label = document.getElementById("<%= lblTenDangNhapKhoiPhuc.ClientID %>");

            if (!label) {
                return;
            }

            var text = (label.textContent || label.innerText || "").trim();

            function done() {
                if (!button) {
                    return;
                }

                var original = button.textContent;
                button.textContent = "Đã sao chép";
                window.setTimeout(function () {
                    button.textContent = original;
                }, 1600);
            }

            if (navigator.clipboard && window.isSecureContext) {
                navigator.clipboard.writeText(text).then(done);
                return;
            }

            var area = document.createElement("textarea");
            area.value = text;
            area.setAttribute("readonly", "readonly");
            area.style.position = "fixed";
            area.style.opacity = "0";
            document.body.appendChild(area);
            area.select();

            try {
                document.execCommand("copy");
                done();
            } finally {
                document.body.removeChild(area);
            }
        }
    </script>
</body>
</html>
