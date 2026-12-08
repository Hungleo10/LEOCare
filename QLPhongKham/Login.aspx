<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="QLPhongKham.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng nhập - Phòng khám</title>
    <link href="Login.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">

        <div class="login-container">

            <!-- KHU VỰC GIỚI THIỆU -->
            <div class="login-banner">

                <a href="<%= ResolveUrl("~/Client/TrangChuBenhNhan.aspx") %>" class="brand">
                    <div class="brand-icon">♥</div>
                    <div>
                        <h2>LEOCARE</h2>
                        <span>CHĂM SÓC SỨC KHỎE TOÀN DIỆN</span>
                    </div>
                </a>

                <div class="banner-content">
                    <span class="banner-label">
                        CHÀO MỪNG ĐẾN VỚI LE OCARE
                    </span>

                    <h1>
                        Sức khỏe của bạn
                        <span>là ưu tiên</span>
                        của chúng tôi
                    </h1>

                    <p>
                        Đồng hành cùng bạn trên hành trình chăm sóc
                        sức khỏe. Đặt lịch khám dễ dàng, theo dõi
                        thông tin và quản lý hồ sơ y tế thuận tiện.
                    </p>

                    <div class="banner-features">
                        <div class="feature-item">
                            <span>✓</span>
                            Đặt lịch khám trực tuyến
                        </div>

                        <div class="feature-item">
                            <span>✓</span>
                            Đội ngũ bác sĩ chuyên nghiệp
                        </div>

                        <div class="feature-item">
                            <span>✓</span>
                            Quản lý hồ sơ sức khỏe
                        </div>
                    </div>
                </div>

                <div class="banner-footer">
                    © 2026 LEOCare. Chăm sóc sức khỏe toàn diện.
                </div>

            </div>

            <!-- KHU VỰC ĐĂNG NHẬP -->
            <div class="login-content">

                <div class="login-form">

                    <div class="mobile-brand">
                        <div class="brand-icon">♥</div>
                        <h2>LEOCARE</h2>
                    </div>

                    <div class="form-heading">
                        <span class="welcome-text">WELCOME BACK</span>

                        <h1>Đăng nhập</h1>

                        <p>
                            Vui lòng đăng nhập để tiếp tục sử dụng
                            dịch vụ của LEOCare.
                        </p>
                    </div>

                    <!-- Tên đăng nhập -->
                    <div class="form-group">
                        <label for="txtTenDangNhap">
                            Tên đăng nhập
                        </label>

                        <div class="input-wrapper">
                            <span class="input-icon">♙</span>

                            <asp:TextBox
                                ID="txtTenDangNhap"
                                runat="server"
                                CssClass="input-control"
                                placeholder="Nhập tên đăng nhập"
                                autocomplete="username">
                            </asp:TextBox>
                        </div>
                    </div>

                    <!-- Mật khẩu -->
                    <div class="form-group">
                        <label for="txtMatKhau">
                            Mật khẩu
                        </label>

                        <div class="input-wrapper">
                            <span class="input-icon">♙</span>

                            <asp:TextBox
                                ID="txtMatKhau"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Password"
                                CssClass="input-control"
                                placeholder="Nhập mật khẩu"
                                autocomplete="current-password">
                            </asp:TextBox>

                            <button
                                type="button"
                                class="toggle-password"
                                onclick="togglePassword()">
                                Hiện
                            </button>
                        </div>
                    </div>

                    <div style="text-align: right; margin: -8px 0 18px;">
                        <a href="<%= ResolveUrl("~/QuenMatKhau.aspx") %>"
                           style="color: #087cae; font-size: 13px; font-weight: 600; text-decoration: none;">
                            Quên thông tin đăng nhập?
                        </a>
                    </div>

                    <!-- Thông báo -->
                    <asp:Label
                        ID="lblThongBao"
                        runat="server"
                        CssClass="msg-error">
                    </asp:Label>

                    <!-- Nút đăng nhập -->
                    <!-- Nút đăng nhập -->
                    <asp:Button
                        ID="btnDangNhap"
                        runat="server"
                        Text="Đăng nhập"
                        CssClass="btn-submit"
                        OnClick="btnDangNhap_Click" />

                    <!-- Liên kết đăng ký -->
                    <div class="register-link">
                        Chưa có tài khoản?
                        <a href="<%= ResolveUrl("~/Client/DangKyBenhNhan.aspx") %>">
                            Đăng ký ngay
                        </a>
                    </div>

                    <div class="login-note">
                        Bằng việc đăng nhập, bạn đang sử dụng
                        hệ thống quản lý và đặt lịch khám LEOCare.
                    </div>

                </div>

            </div>

        </div>

    </form>

    <script>

            function togglePassword() {
                const passwordInput =
                    document.getElementById("txtMatKhau");

                const toggleButton =
                    document.querySelector(".toggle-password");

                if (!passwordInput || !toggleButton) {
                    return;
                }

                const isPassword =
                    passwordInput.getAttribute("type") === "password";

                passwordInput.setAttribute(
                    "type",
                    isPassword ? "text" : "password"
                );

                toggleButton.textContent =
                    isPassword ? "Ẩn" : "Hiện";
            }

    </script>
</body>
</html>
