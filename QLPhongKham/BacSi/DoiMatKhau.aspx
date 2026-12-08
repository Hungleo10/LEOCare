<%@ Page Title="Đổi mật khẩu"
    Language="C#"
    MasterPageFile="~/BacSi/BacSi.Master"
    AutoEventWireup="true"
    CodeBehind="DoiMatKhau.aspx.cs"
    Inherits="QLPhongKham.BacSi.DoiMatKhau" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .password-page {
            width: 100%;
            min-width: 0;
        }

        .password-page * {
            box-sizing: border-box;
        }

        /* BANNER */

        .password-banner {
            background: linear-gradient(120deg, #123b55, #178f87);
            padding: 30px;
            border-radius: 18px;
            color: #ffffff;
            margin-bottom: 25px;
        }

        .password-banner h2 {
            font-size: 26px;
            margin: 0 0 10px;
        }

        .password-banner p {
            margin: 0;
            font-size: 14px;
            color: #e2f5f2;
            line-height: 1.7;
        }

        /* BỐ CỤC */

        .password-layout {
            display: grid;
            grid-template-columns: minmax(0, 1.7fr) minmax(260px, 1fr);
            gap: 24px;
            align-items: start;
        }

        .password-card {
            min-width: 0;
            background: #ffffff;
            border: 1px solid #e8edf2;
            border-radius: 16px;
            padding: 28px;
            box-shadow: 0 3px 12px rgba(15, 45, 65, 0.04);
        }

        /* TIÊU ĐỀ */

        .password-card-header {
            display: flex;
            align-items: center;
            gap: 14px;
            padding-bottom: 20px;
            margin-bottom: 25px;
            border-bottom: 1px solid #edf1f5;
        }

        .password-header-icon {
            width: 46px;
            height: 46px;
            flex-shrink: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e5f5f2;
            color: #178f87;
            border-radius: 12px;
            font-size: 20px;
        }

        .password-card-header h3 {
            margin: 0 0 6px;
            color: #173b50;
            font-size: 18px;
        }

        .password-card-header p {
            margin: 0;
            font-size: 13px;
            color: #64748b;
            line-height: 1.6;
        }

        /* FORM NHẬP MẬT KHẨU */

        .password-field {
            margin-bottom: 24px;
        }

        .password-label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            color: #334155;
            margin-bottom: 10px;
        }

        .password-required {
            color: #dc2626;
        }

        .password-input-wrap {
            position: relative;
        }

        .password-input-icon {
            position: absolute;
            top: 50%;
            left: 15px;
            transform: translateY(-50%);
            color: #94a3b8;
            font-size: 14px;
            pointer-events: none;
        }

        .password-control {
            display: block;
            width: 100%;
            height: 49px;
            padding: 12px 48px 12px 42px;
            border: 1px solid #dce5eb;
            border-radius: 10px;
            background: #ffffff;
            color: #173b50;
            font-family: inherit;
            font-size: 14px;
            outline: none;
            transition: border-color 0.2s, box-shadow 0.2s;
        }

        .password-control:focus {
            border-color: #178f87;
            box-shadow: 0 0 0 3px rgba(23, 143, 135, 0.1);
        }

        .password-control::placeholder {
            color: #94a3b8;
        }

        .password-toggle {
            position: absolute;
            top: 50%;
            right: 8px;
            transform: translateY(-50%);
            width: 35px;
            height: 35px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: transparent;
            border: none;
            border-radius: 7px;
            color: #94a3b8;
            cursor: pointer;
        }

        .password-toggle:hover {
            color: #178f87;
            background: #eaf7f4;
        }

        .password-hint {
            display: block;
            font-size: 12px;
            color: #64748b;
            margin-top: 8px;
            line-height: 1.6;
        }

        /* ĐỘ MẠNH MẬT KHẨU */

        .password-strength {
            margin-top: 14px;
        }

        .password-strength-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
            margin-bottom: 9px;
            font-size: 12px;
            color: #64748b;
        }

        .password-strength-track {
            width: 100%;
            height: 7px;
            border-radius: 10px;
            background: #e8edf2;
            overflow: hidden;
        }

        .password-strength-bar {
            width: 0;
            height: 100%;
            border-radius: 10px;
            transition: width 0.25s, background 0.25s;
        }

        .password-match {
            display: block;
            font-size: 12px;
            margin-top: 9px;
            min-height: 18px;
        }

        /* NÚT THAO TÁC */

        .password-actions {
            display: flex;
            align-items: center;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 12px;
            padding-top: 22px;
            margin-top: 25px;
            border-top: 1px solid #edf1f5;
        }

        .password-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 9px;
            min-height: 44px;
            padding: 12px 20px;
            border: 1px solid transparent;
            border-radius: 9px;
            font-family: inherit;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
            transition: background 0.2s;
        }

        .password-btn-primary {
            background: #178f87;
            color: #ffffff;
        }

        .password-btn-primary:hover {
            background: #11766f;
            color: #ffffff;
            text-decoration: none;
        }

        .password-btn-secondary {
            background: #ffffff;
            border-color: #dce5eb;
            color: #64748b;
        }

        .password-btn-secondary:hover {
            background: #f1f5f9;
            color: #334155;
        }

        /* LƯU Ý BẢO MẬT */

        .password-security {
            text-align: center;
            padding: 10px 0 22px;
        }

        .password-shield {
            width: 90px;
            height: 90px;
            margin: 0 auto 20px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e5f5f2;
            color: #178f87;
            border-radius: 50%;
            font-size: 38px;
        }

        .password-security h3 {
            color: #173b50;
            font-size: 19px;
            margin: 0 0 10px;
        }

        .password-security p {
            color: #64748b;
            font-size: 13px;
            line-height: 1.8;
            margin: 0;
        }

        .password-rules {
            border-top: 1px solid #edf1f5;
            padding-top: 20px;
        }

        .password-rules h4 {
            color: #173b50;
            font-size: 14px;
            margin: 0 0 18px;
        }

        .password-rule {
            display: flex;
            align-items: flex-start;
            gap: 11px;
            margin-bottom: 17px;
            color: #475569;
            font-size: 13px;
            line-height: 1.7;
        }

        .password-rule i {
            flex-shrink: 0;
            color: #178f87;
            margin-top: 4px;
        }

        .password-notice {
            display: flex;
            align-items: flex-start;
            gap: 10px;
            background: #eef7fc;
            border: 1px solid #dcecf6;
            border-radius: 10px;
            padding: 15px;
            color: #42718b;
            font-size: 13px;
            line-height: 1.7;
            margin-top: 15px;
        }

        .password-notice i {
            flex-shrink: 0;
            margin-top: 4px;
        }

        /* THÔNG BÁO */

        .password-message {
            display: block;
            padding: 14px 16px;
            margin-bottom: 22px;
            border-radius: 9px;
            font-size: 14px;
            line-height: 1.7;
        }

        .password-message-success {
            background: #eaf8f0;
            border: 1px solid #c5ead3;
            color: #15803d;
        }

        .password-message-error {
            background: #fff1f2;
            border: 1px solid #fecdd3;
            color: #be123c;
        }

        /* RESPONSIVE */

        @media (max-width: 1100px) {
            .password-layout {
                grid-template-columns: minmax(0, 1fr);
            }
        }

        @media (max-width: 600px) {
            .password-banner {
                padding: 24px 20px;
            }

            .password-banner h2 {
                font-size: 22px;
            }

            .password-card {
                padding: 20px;
            }

            .password-actions {
                flex-direction: column-reverse;
            }

            .password-actions .password-btn {
                width: 100%;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="password-page">

        <!-- BANNER -->

        <section class="password-banner">

            <h2>
                <i class="fa-solid fa-lock"></i>
                Đổi mật khẩu
            </h2>

            <p>
                Cập nhật mật khẩu và tăng cường bảo mật
                cho tài khoản bác sĩ tại LEOCare.
            </p>

        </section>

        <asp:UpdatePanel ID="upDoiMatKhau"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

                <asp:Label ID="lblThongBao"
                    runat="server"
                    ClientIDMode="Static"
                    EnableViewState="false"
                    Visible="false" />

                <div class="password-layout">

                    <!-- FORM ĐỔI MẬT KHẨU -->

                    <section class="password-card">

                        <div class="password-card-header">

                            <div class="password-header-icon">
                                <i class="fa-solid fa-key"></i>
                            </div>

                            <div>
                                <h3>Thay đổi mật khẩu</h3>

                                <p>
                                    Vui lòng nhập đầy đủ thông tin
                                    để cập nhật mật khẩu.
                                </p>
                            </div>

                        </div>

                        <!-- MẬT KHẨU HIỆN TẠI -->

                        <div class="password-field">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtMatKhauCu"
                                CssClass="password-label">

                                Mật khẩu hiện tại

                                <span class="password-required">*</span>

                            </asp:Label>

                            <div class="password-input-wrap">

                                <i class="fa-solid fa-lock
                                    password-input-icon"></i>

                                <asp:TextBox ID="txtMatKhauCu"
                                    runat="server"
                                    ClientIDMode="Static"
                                    EnableViewState="false"
                                    TextMode="Password"
                                    CssClass="password-control"
                                    autocomplete="current-password"
                                    placeholder="Nhập mật khẩu hiện tại" />

                                <button type="button"
                                    class="password-toggle"
                                    aria-label="Hiện mật khẩu"
                                    aria-pressed="false"
                                    onclick="toggleDoctorPassword('txtMatKhauCu', this)">

                                    <i class="fa-solid fa-eye"></i>

                                </button>

                            </div>

                        </div>

                        <!-- MẬT KHẨU MỚI -->

                        <div class="password-field">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtMatKhauMoi"
                                CssClass="password-label">

                                Mật khẩu mới

                                <span class="password-required">*</span>

                            </asp:Label>

                            <div class="password-input-wrap">

                                <i class="fa-solid fa-lock
                                    password-input-icon"></i>

                                <asp:TextBox ID="txtMatKhauMoi"
                                    runat="server"
                                    ClientIDMode="Static"
                                    EnableViewState="false"
                                    TextMode="Password"
                                    MaxLength="128"
                                    CssClass="password-control"
                                    autocomplete="new-password"
                                    placeholder="Nhập mật khẩu mới"
                                    oninput="checkDoctorPasswordStrength(); checkDoctorPasswordMatch();" />

                                <button type="button"
                                    class="password-toggle"
                                    aria-label="Hiện mật khẩu"
                                    aria-pressed="false"
                                    onclick="toggleDoctorPassword('txtMatKhauMoi', this)">

                                    <i class="fa-solid fa-eye"></i>

                                </button>

                            </div>

                            <!-- THANH ĐỘ MẠNH -->

                            <div class="password-strength">

                                <div class="password-strength-header">

                                    <span>Độ mạnh mật khẩu (ước tính)</span>

                                    <span id="passwordStrengthText">
                                        Chưa nhập
                                    </span>

                                </div>

                                <div class="password-strength-track">

                                    <div id="passwordStrengthBar"
                                        class="password-strength-bar">
                                    </div>

                                </div>

                            </div>

                            <span class="password-hint">
                                Mật khẩu mới phải từ 8 đến 128 ký tự.
                            </span>

                        </div>

                        <!-- XÁC NHẬN MẬT KHẨU -->

                        <div class="password-field">

                            <asp:Label
                                runat="server"
                                AssociatedControlID="txtXacNhanMatKhau"
                                CssClass="password-label">

                                Xác nhận mật khẩu mới

                                <span class="password-required">*</span>

                            </asp:Label>

                            <div class="password-input-wrap">

                                <i class="fa-solid fa-lock
                                    password-input-icon"></i>

                                <asp:TextBox ID="txtXacNhanMatKhau"
                                    runat="server"
                                    ClientIDMode="Static"
                                    EnableViewState="false"
                                    TextMode="Password"
                                    MaxLength="128"
                                    CssClass="password-control"
                                    autocomplete="new-password"
                                    placeholder="Nhập lại mật khẩu mới"
                                    oninput="checkDoctorPasswordMatch();" />

                                <button type="button"
                                    class="password-toggle"
                                    aria-label="Hiện mật khẩu"
                                    aria-pressed="false"
                                    onclick="toggleDoctorPassword('txtXacNhanMatKhau', this)">

                                    <i class="fa-solid fa-eye"></i>

                                </button>

                            </div>

                            <span id="passwordMatchText"
                                class="password-match"
                                aria-live="polite">
                            </span>

                        </div>

                        <!-- NÚT THAO TÁC -->

                        <div class="password-actions">

                            <button type="button"
                                class="password-btn password-btn-secondary"
                                onclick="resetDoctorPasswordForm();">

                                <i class="fa-solid fa-rotate-left"></i>

                                Làm mới

                            </button>

                            <asp:LinkButton ID="btnDoiMatKhau"
                                runat="server"
                                CssClass="password-btn password-btn-primary"
                                CausesValidation="false"
                                OnClick="btnDoiMatKhau_Click">

                                <i class="fa-solid fa-shield-halved"></i>
                                Đổi mật khẩu

                            </asp:LinkButton>

                        </div>

                    </section>

                    <!-- LƯU Ý BẢO MẬT -->

                    <aside class="password-card">

                        <div class="password-security">

                            <div class="password-shield">
                                <i class="fa-solid fa-shield-halved"></i>
                            </div>

                            <h3>Bảo mật tài khoản</h3>

                            <p>
                                Sử dụng mật khẩu an toàn giúp bảo vệ
                                tài khoản và thông tin của bạn
                                tại hệ thống LEOCare.
                            </p>

                        </div>

                        <div class="password-rules">

                            <h4>Khuyến nghị bảo mật</h4>

                            <div class="password-rule">

                                <i class="fa-solid fa-circle-check"></i>

                                <span>
                                    Mật khẩu phải có từ 8 đến 128 ký tự.
                                    Nên sử dụng ít nhất 15 ký tự.
                                </span>

                            </div>

                            <div class="password-rule">

                                <i class="fa-solid fa-circle-check"></i>

                                <span>
                                    Nên kết hợp chữ hoa, chữ thường,
                                    chữ số và ký tự đặc biệt.
                                </span>

                            </div>

                            <div class="password-rule">

                                <i class="fa-solid fa-circle-check"></i>

                                <span>
                                    Không sử dụng mật khẩu dễ đoán
                                    như ngày sinh hoặc số điện thoại.
                                </span>

                            </div>

                            <div class="password-rule">

                                <i class="fa-solid fa-circle-check"></i>

                                <span>
                                    Mật khẩu mới phải khác
                                    mật khẩu hiện tại.
                                </span>

                            </div>

                            <div class="password-rule">

                                <i class="fa-solid fa-circle-check"></i>

                                <span>
                                    Không chia sẻ mật khẩu
                                    với bất kỳ người nào.
                                </span>

                            </div>

                        </div>

                        <div class="password-notice">

                            <i class="fa-solid fa-circle-info"></i>

                            <span>
                                Nếu quên mật khẩu hiện tại,
                                vui lòng liên hệ quản trị viên
                                để được hỗ trợ.
                            </span>

                        </div>

                    </aside>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

        <!-- LOADING AJAX -->

        <asp:UpdateProgress ID="progressDoiMatKhau"
            runat="server"
            AssociatedUpdatePanelID="upDoiMatKhau"
            DisplayAfter="300">

            <ProgressTemplate>

                <div class="bs-loading-overlay">

                    <div class="bs-loading-box">

                        <div class="bs-spinner"></div>

                        <span>Đang xử lý yêu cầu...</span>

                    </div>

                </div>

            </ProgressTemplate>

        </asp:UpdateProgress>

    </div>

    <!-- JAVASCRIPT -->

    <script type="text/javascript">

// ==========================================
// HIỂN THỊ / ẨN MẬT KHẨU
// ==========================================

function toggleDoctorPassword(
    inputId = "",
    button = document.createElement("button")
) {
    const input = document.getElementById(inputId);

    if (!(input instanceof HTMLInputElement)) {
        return;
    }

    const icon = button.querySelector("i");

    const isHidden = input.type === "password";

    input.type = isHidden ? "text" : "password";

    button.setAttribute(
        "aria-label",
        isHidden ? "Ẩn mật khẩu" : "Hiện mật khẩu"
    );

    button.setAttribute(
        "aria-pressed",
        String(isHidden)
    );

    if (icon) {
        icon.className = isHidden
            ? "fa-solid fa-eye-slash"
            : "fa-solid fa-eye";
    }
}

// ==========================================
// ĐÁNH GIÁ SƠ BỘ ĐỘ MẠNH MẬT KHẨU
// ==========================================

function checkDoctorPasswordStrength() {

    const input =
        document.getElementById("txtMatKhauMoi");

    const bar =
        document.getElementById("passwordStrengthBar");

    const text =
        document.getElementById("passwordStrengthText");

    if (!(input instanceof HTMLInputElement)
        || !bar || !text) {
        return;
    }

    const password = input.value;

    if (password.length === 0) {

        bar.style.width = "0%";
        bar.style.backgroundColor = "transparent";

        text.textContent = "Chưa nhập";
        text.style.color = "#64748b";

        return;
    }

    let score = 0;

    if (password.length >= 8) {
        score++;
    }

    if (password.length >= 15) {
        score++;
    }

    if (/[A-Z]/.test(password)
        && /[a-z]/.test(password)) {
        score++;
    }

    if (/[0-9]/.test(password)) {
        score++;
    }

    if (/[^A-Za-z0-9\s]/.test(password)) {
        score++;
    }

    if (password.length < 8) {

        bar.style.width = "20%";
        bar.style.backgroundColor = "#dc2626";

        text.textContent = "Quá ngắn";
        text.style.color = "#dc2626";

    } else if (score <= 2) {

        bar.style.width = "35%";
        bar.style.backgroundColor = "#dc2626";

        text.textContent = "Yếu";
        text.style.color = "#dc2626";

    } else if (score === 3) {

        bar.style.width = "60%";
        bar.style.backgroundColor = "#d97706";

        text.textContent = "Trung bình";
        text.style.color = "#d97706";

    } else if (score === 4) {

        bar.style.width = "80%";
        bar.style.backgroundColor = "#2563eb";

        text.textContent = "Khá";
        text.style.color = "#2563eb";

    } else {

        bar.style.width = "100%";
        bar.style.backgroundColor = "#059669";

        text.textContent = "Mạnh";
        text.style.color = "#059669";
    }
}

// ==========================================
// KIỂM TRA XÁC NHẬN MẬT KHẨU
// ==========================================

function checkDoctorPasswordMatch() {

    const password =
        document.getElementById("txtMatKhauMoi");

    const confirmPassword =
        document.getElementById("txtXacNhanMatKhau");

    const message =
        document.getElementById("passwordMatchText");

    if (!(password instanceof HTMLInputElement)
        || !(confirmPassword instanceof HTMLInputElement)
        || !message) {
        return;
    }

    if (confirmPassword.value.length === 0) {

        message.textContent = "";

        return;
    }

    if (password.value === confirmPassword.value) {

        message.textContent = "Mật khẩu trùng khớp.";
        message.style.color = "#059669";

    } else {

        message.textContent =
            "Xác nhận mật khẩu không trùng khớp.";

        message.style.color = "#dc2626";
    }
}

// ==========================================
// LÀM MỚI FORM
// ==========================================

function resetDoctorPasswordForm() {

    const ids = [
        "txtMatKhauCu",
        "txtMatKhauMoi",
        "txtXacNhanMatKhau"
    ];

    ids.forEach(function (id) {

        const input = document.getElementById(id);

        if (input instanceof HTMLInputElement) {

            input.value = "";
            input.type = "password";
        }
    });

    document.querySelectorAll(
        ".password-toggle"
    ).forEach(function (button) {

        const icon = button.querySelector("i");

        if (icon) {
            icon.className = "fa-solid fa-eye";
        }

        button.setAttribute(
            "aria-label", "Hiện mật khẩu"
        );

        button.setAttribute(
            "aria-pressed", "false"
        );
    });

    checkDoctorPasswordStrength();

    checkDoctorPasswordMatch();

    const message =
        document.getElementById("lblThongBao");

    if (message) {
        message.style.display = "none";
    }

    const firstInput =
        document.getElementById("txtMatKhauCu");

    if (firstInput instanceof HTMLInputElement) {
        firstInput.focus();
    }
}

</script>

</asp:Content>