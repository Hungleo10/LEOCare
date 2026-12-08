<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="DangKyBenhNhan.aspx.cs" Inherits="QLPhongKham.Client.DangKyBenhNhan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        

        .register-page {
            padding: 55px 20px;
            background: #f3f8fc;
            min-height: 750px;
            font-family: 'Be Vietnam Pro', sans-serif;
        }

        .register-container {
            max-width: 1100px;
            margin: 0 auto;
            display: grid;
            grid-template-columns: 0.85fr 1.15fr;
            background: #ffffff;
            border-radius: 20px;
            overflow: hidden;
            box-shadow: 0 12px 45px rgba(20, 80, 120, 0.09);
        }

        /* Phần giới thiệu */

        .register-intro {
            position: relative;
            overflow: hidden;
            padding: 55px 40px;
            color: #ffffff;
            background: linear-gradient(145deg, #087cae, #075985);
        }

        .register-logo {
            width: 65px;
            height: 65px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 18px;
            background: rgba(255, 255, 255, 0.17);
            font-size: 30px;
            margin-bottom: 35px;
        }

        .register-subtitle {
            font-size: 12px;
            font-weight: 700;
            letter-spacing: 1.5px;
            color: #b9e8ff;
        }

        .register-intro h1 {
            font-size: 32px;
            line-height: 1.4;
            margin: 15px 0;
            font-weight: 800;
        }

        .register-intro > p {
            font-size: 14px;
            line-height: 1.9;
            color: #e1f3fb;
            margin-bottom: 35px;
        }

        .register-benefits {
            display: flex;
            flex-direction: column;
            gap: 22px;
        }

        .register-benefits div {
            display: flex;
            align-items: center;
            gap: 13px;
            font-size: 14px;
            color: #ffffff;
        }

        .register-benefits i {
            width: 35px;
            height: 35px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 10px;
            background: rgba(255, 255, 255, 0.16);
        }

        .register-decoration {
            position: absolute;
            right: -35px;
            bottom: -55px;
            font-size: 220px;
            color: rgba(255, 255, 255, 0.07);
        }

        /* Form đăng ký */

        .register-form-wrapper {
            padding: 45px 50px;
        }

        .register-heading {
            margin-bottom: 30px;
        }

        .form-label-top {
            color: #0785b9;
            font-size: 11px;
            font-weight: 800;
            letter-spacing: 1px;
        }

        .register-heading h2 {
            color: #173b54;
            font-size: 27px;
            margin: 10px 0;
            font-weight: 800;
        }

        .register-heading p {
            color: #8495a3;
            font-size: 13px;
            margin: 0;
        }

        /* Tiêu đề nhóm */

        .form-section-title {
            display: flex;
            align-items: center;
            gap: 10px;
            color: #087cae;
            font-size: 14px;
            font-weight: 700;
            padding-bottom: 12px;
            margin-bottom: 20px;
            border-bottom: 1px solid #e8eff4;
        }

        .form-section-title i {
            font-size: 15px;
        }

        .personal-title {
            margin-top: 28px;
        }

        /* Các trường nhập liệu */

        .form-row {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 18px;
        }

        .form-group {
            margin-bottom: 19px;
            min-width: 0;
        }

        .form-group label {
            display: block;
            color: #344f61;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .form-group label span {
            color: #e05252;
        }

        .form-hint {
            display: block;
            margin-top: 7px;
            color: #8a9aa7;
            font-size: 11px;
            line-height: 1.6;
        }

        .form-error {
            display: block;
            margin-top: 7px;
            color: #be123c;
            font-size: 11px;
            line-height: 1.5;
        }

        .register-input {
            width: 100%;
            height: 45px;
            padding: 0 13px;
            border: 1px solid #dce6ed;
            border-radius: 8px;
            outline: none;
            background: #fbfdff;
            color: #29475b;
            font-family: inherit;
            font-size: 13px;
            box-sizing: border-box;
            transition: 0.2s;
        }

        .register-input:focus {
            border-color: #0785b9;
            background: #ffffff;
            box-shadow: 0 0 0 3px rgba(7, 133, 185, 0.1);
        }

        .register-input::placeholder {
            color: #a8b5bf;
        }

        /* Nút đăng ký */

        .otp-panel {
            padding: 22px;
            border: 1px solid #e2edf3;
            border-radius: 14px;
            background: #f8fbfd;
        }

        .otp-panel h3 {
            margin: 0 0 8px;
            color: #173b54;
            font-size: 20px;
        }

        .otp-panel p {
            margin: 0 0 18px;
            color: #7d8f9c;
            font-size: 13px;
            line-height: 1.7;
        }

        .btn-register-secondary {
            background: #eef4f8;
            color: #36566a;
            margin-top: 10px;
        }

        .btn-register-secondary:hover {
            background: #e3edf4;
            color: #1f4157;
            box-shadow: none;
            transform: none;
        }

        .btn-register {
            width: 100%;
            height: 48px;
            border: none;
            border-radius: 9px;
            background: linear-gradient(90deg, #087cae, #0799c9);
            color: #ffffff;
            font-family: inherit;
            font-size: 14px;
            font-weight: 700;
            cursor: pointer;
            transition: 0.25s;
            margin-top: 5px;
        }

        .btn-register:hover {
            background: linear-gradient(90deg, #06658f, #087cae);
            box-shadow: 0 6px 18px rgba(8, 124, 174, 0.2);
            transform: translateY(-1px);
        }

        .btn-register.btn-register-secondary {
            background: #eef4f8;
            color: #36566a;
            margin-top: 10px;
        }

        .btn-register.btn-register-secondary:hover {
            background: #e3edf4;
            color: #1f4157;
            box-shadow: none;
            transform: none;
        }

        /* Đăng nhập và ghi chú */

        .register-login {
            text-align: center;
            font-size: 13px;
            color: #81919e;
            margin-top: 22px;
        }

        .register-login a {
            color: #087cae;
            font-weight: 700;
            text-decoration: none;
        }

        .register-login a:hover {
            text-decoration: underline;
        }

        .register-note {
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 7px;
            color: #91a0aa;
            font-size: 11px;
            margin-top: 22px;
        }

        .register-note i {
            color: #159b83;
        }

        /* Thông báo validation */

        .register-validation {
            padding: 12px 15px;
            margin-bottom: 20px;
            border-radius: 8px;
            background: #fff2f0;
            color: #cf4545;
            font-size: 12px;
        }
        .register-message {
            display: block;
            padding: 12px 14px;
            margin: 15px 0;
            border-radius: 8px;
            font-size: 13px;
        }

        .register-message.success {
            color: #16845f;
            background: #eaf8f1;
        }

        .register-message.error {
            color: #d04444;
            background: #fff0f0;
        }

        /* Responsive */

        @media (max-width: 850px) {
            .register-container {
                grid-template-columns: 1fr;
                max-width: 620px;
            }

            .register-intro {
                padding: 35px;
            }

            .register-logo {
                margin-bottom: 20px;
            }

            .register-intro h1 {
                font-size: 27px;
            }

            .register-benefits {
                gap: 14px;
            }

            .register-decoration {
                font-size: 150px;
            }

            .register-form-wrapper {
                padding: 35px;
            }
        }

        @media (max-width: 480px) {
            .register-page {
                padding: 25px 12px;
            }

            .register-intro {
                padding: 28px 23px;
            }

            .register-form-wrapper {
                padding: 28px 20px;
            }

            .register-intro h1 {
                font-size: 24px;
            }

            .register-heading h2 {
                font-size: 23px;
            }

            .form-row {
                grid-template-columns: 1fr;
                gap: 0;
            }
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="register-page">
        <div class="register-container">

            <!-- Phần giới thiệu -->
            <div class="register-intro">
                <div class="register-logo">
                    <i class="fa-solid fa-heart-pulse"></i>
                </div>

                <span class="register-subtitle">CHÀO MỪNG ĐẾN VỚI LEOCARE</span>

                <h1>Tạo tài khoản<br />chăm sóc sức khỏe</h1>

                <p>
                    Đăng ký tài khoản để dễ dàng đặt lịch khám,
                    quản lý hồ sơ cá nhân và theo dõi lịch sử khám bệnh.
                </p>

                <div class="register-benefits">
                    <div>
                        <i class="fa-solid fa-calendar-check"></i>
                        <span>Đặt lịch khám trực tuyến</span>
                    </div>

                    <div>
                        <i class="fa-solid fa-file-medical"></i>
                        <span>Quản lý hồ sơ khám bệnh</span>
                    </div>

                    <div>
                        <i class="fa-solid fa-user-doctor"></i>
                        <span>Tra cứu thông tin bác sĩ</span>
                    </div>
                </div>

                <div class="register-decoration">
                    <i class="fa-solid fa-stethoscope"></i>
                </div>
            </div>

            <!-- Form đăng ký -->
            <div class="register-form-wrapper">

                <div class="register-heading">
                    <span class="form-label-top">TÀI KHOẢN BỆNH NHÂN</span>
                    <h2>Đăng ký tài khoản</h2>
                    <p>Vui lòng điền đầy đủ thông tin bên dưới.</p>
                </div>

                <asp:Panel ID="pnlDangKyForm" runat="server">

                <asp:ValidationSummary
                    ID="vsDangKy"
                    runat="server"
                    ValidationGroup="DangKy"
                    CssClass="register-validation"
                    HeaderText="Vui lòng kiểm tra lại:"
                    DisplayMode="BulletList" />

                <div class="form-section-title">
                    <i class="fa-solid fa-lock"></i>
                    <span>Thông tin tài khoản</span>
                </div>

                <div class="form-group">
                    <label for="<%= txtTenDangNhap.ClientID %>">
                        Tên đăng nhập <span>*</span>
                    </label>

                    <asp:TextBox
                        ID="txtTenDangNhap"
                        runat="server"
                        CssClass="register-input"
                        MaxLength="50"
                        placeholder="Nhập tên đăng nhập" />

                    <asp:RequiredFieldValidator
                        ID="rfvTenDangNhap"
                        runat="server"
                        ControlToValidate="txtTenDangNhap"
                        ErrorMessage="Vui lòng nhập tên đăng nhập."
                        ValidationGroup="DangKy"
                        Display="None" />
                </div>

                <div class="form-row">
                    <div class="form-group">
                        <label for="<%= txtMatKhau.ClientID %>">
                            Mật khẩu <span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtMatKhau"
                            runat="server"
                            TextMode="Password"
                            CssClass="register-input"
                            MaxLength="100"
                            placeholder="Tối thiểu 8 ký tự" />

                        <asp:RequiredFieldValidator
                            ID="rfvMatKhau"
                            runat="server"
                            ControlToValidate="txtMatKhau"
                            ErrorMessage="Vui lòng nhập mật khẩu."
                            ValidationGroup="DangKy"
                            Display="None" />
                    </div>

                    <div class="form-group">
                        <label for="<%= txtXacNhanMatKhau.ClientID %>">
                            Xác nhận mật khẩu <span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtXacNhanMatKhau"
                            runat="server"
                            TextMode="Password"
                            CssClass="register-input"
                            MaxLength="100"
                            placeholder="Nhập lại mật khẩu" />

                        <asp:RequiredFieldValidator
                            ID="rfvXacNhanMatKhau"
                            runat="server"
                            ControlToValidate="txtXacNhanMatKhau"
                            ErrorMessage="Vui lòng xác nhận mật khẩu."
                            ValidationGroup="DangKy"
                            Display="None" />
                    </div>
                </div>

                <div class="form-section-title personal-title">
                    <i class="fa-solid fa-user"></i>
                    <span>Thông tin cá nhân</span>
                </div>

                <div class="form-group">
                    <label for="<%= txtHoTen.ClientID %>">
                        Họ và tên <span>*</span>
                    </label>

                    <asp:TextBox
                        ID="txtHoTen"
                        runat="server"
                        CssClass="register-input"
                        MaxLength="100"
                        placeholder="Nhập họ và tên đầy đủ" />

                    <asp:RequiredFieldValidator
                        ID="rfvHoTen"
                        runat="server"
                        ControlToValidate="txtHoTen"
                        ErrorMessage="Vui lòng nhập họ tên."
                        ValidationGroup="DangKy"
                        Display="None" />
                </div>

                <div class="form-row">
                    <div class="form-group">
                        <label for="<%= txtNgaySinh.ClientID %>">Ngày sinh</label>

                        <asp:TextBox
                            ID="txtNgaySinh"
                            runat="server"
                            TextMode="Date"
                            CssClass="register-input" />
                    </div>

                    <div class="form-group">
                        <label for="<%= ddlGioiTinh.ClientID %>">Giới tính</label>

                        <asp:DropDownList
                            ID="ddlGioiTinh"
                            runat="server"
                            CssClass="register-input">
                            <asp:ListItem Text="-- Chọn giới tính --" Value="" />
                            <asp:ListItem Text="Nam" Value="Nam" />
                            <asp:ListItem Text="Nữ" Value="Nữ" />
                            <asp:ListItem Text="Khác" Value="Khác" />
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="form-row">
                    <div class="form-group">
                        <label for="<%= txtSoDienThoai.ClientID %>">Số điện thoại</label>

                        <asp:TextBox
                            ID="txtSoDienThoai"
                            runat="server"
                            CssClass="register-input"
                            MaxLength="15"
                            placeholder="Nhập số điện thoại" />
                    </div>

                    <div class="form-group">
                        <label for="<%= txtEmail.ClientID %>">
                            Email <span>*</span>
                        </label>

                        <asp:TextBox
                            ID="txtEmail"
                            runat="server"
                            TextMode="Email"
                            CssClass="register-input"
                            MaxLength="100"
                            placeholder="demo@example.com" />

                        <asp:RequiredFieldValidator
                            ID="rfvEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ValidationGroup="DangKy"
                            Display="Dynamic"
                            CssClass="form-error"
                            ErrorMessage="Vui lòng nhập email." />

                        <asp:RegularExpressionValidator
                            ID="revEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ValidationGroup="DangKy"
                            Display="Dynamic"
                            CssClass="form-error"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Email không hợp lệ." />

                        <span class="form-hint">
                            Email dùng để xác minh tài khoản và khôi phục mật khẩu.
                            Bạn sẽ nhận mã OTP sau khi tạo tài khoản.
                        </span>
                    </div>
                </div>

                <div class="form-group">
                    <label for="<%= txtDiaChi.ClientID %>">Địa chỉ</label>

                    <asp:TextBox
                        ID="txtDiaChi"
                        runat="server"
                        CssClass="register-input"
                        MaxLength="200"
                        placeholder="Nhập địa chỉ của bạn" />
                </div>

                <asp:Label
                    ID="lblThongBao"
                    runat="server"
                    EnableViewState="false" />

                <asp:Button
                    ID="btnDangKy"
                    runat="server"
                    Text="Tạo tài khoản"
                    CssClass="btn-register"
                    ValidationGroup="DangKy"
                    OnClick="btnDangKy_Click"/>

                <asp:Button
                    ID="btnTiepTucDangKy"
                    runat="server"
                    Text="Đã đăng ký nhưng chưa xác minh? Tiếp tục"
                    CssClass="btn-register btn-register-secondary"
                    OnClick="btnTiepTucDangKy_Click"
                    CausesValidation="false" />

                <span class="form-hint">
                    Chỉ cần tên đăng nhập và email đã đăng ký để nhận lại mã xác minh.
                </span>

                </asp:Panel>

                <asp:Panel ID="pnlOTP" runat="server" Visible="false">
                    <div class="otp-panel">
                        <h3>Xác minh email</h3>
                        <p>
                            Tài khoản của bạn đã được tạo ở trạng thái chờ kích hoạt.
                            Vui lòng nhập mã OTP đã gửi tới email đăng ký để hoàn tất.
                        </p>

                        <asp:Label
                            ID="lblThongBaoOTP"
                            runat="server"
                            EnableViewState="false" />

                        <div class="form-group">
                            <label for="<%= txtOTPDangKy.ClientID %>">
                                Mã OTP 6 chữ số <span>*</span>
                            </label>

                            <asp:TextBox
                                ID="txtOTPDangKy"
                                runat="server"
                                CssClass="register-input"
                                MaxLength="6"
                                EnableViewState="false"
                                autocomplete="one-time-code"
                                inputmode="numeric"
                                placeholder="Nhập mã OTP" />

                            <asp:RequiredFieldValidator
                                ID="rfvOTPDangKy"
                                runat="server"
                                ControlToValidate="txtOTPDangKy"
                                ValidationGroup="XacMinhDangKy"
                                Display="Dynamic"
                                CssClass="form-error"
                                ErrorMessage="Vui lòng nhập mã OTP." />

                            <asp:RegularExpressionValidator
                                ID="revOTPDangKy"
                                runat="server"
                                ControlToValidate="txtOTPDangKy"
                                ValidationGroup="XacMinhDangKy"
                                Display="Dynamic"
                                CssClass="form-error"
                                ValidationExpression="^[0-9]{6}$"
                                ErrorMessage="Mã OTP phải gồm 6 chữ số." />
                        </div>

                        <asp:Button
                            ID="btnXacNhanOTP"
                            runat="server"
                            Text="Kích hoạt tài khoản"
                            CssClass="btn-register"
                            ValidationGroup="XacMinhDangKy"
                            OnClick="btnXacNhanOTP_Click" />

                        <asp:Button
                            ID="btnGuiLaiOTP"
                            runat="server"
                            Text="Gửi lại mã"
                            CssClass="btn-register btn-register-secondary"
                            OnClick="btnGuiLaiOTP_Click"
                            CausesValidation="false" />

                        <span class="form-hint">
                            Mã có hiệu lực 5 phút. Gửi lại sau 60 giây.
                            Nếu không nhận được mã, vui lòng kiểm tra hộp thư hoặc liên hệ hỗ trợ.
                        </span>
                    </div>
                </asp:Panel>

                <div class="register-login">
                    Đã có tài khoản?
                    <a href="<%= ResolveUrl("~/Login.aspx") %>">Đăng nhập ngay</a>
                </div>

                <div class="register-note">
                    <i class="fa-solid fa-shield-halved"></i>
                    Thông tin cá nhân của bạn được bảo mật.
                </div>

            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
