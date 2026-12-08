<%@ Page Title="Hồ sơ cá nhân"
    Language="C#"
    MasterPageFile="~/BacSi/BacSi.Master"
    AutoEventWireup="true"
    CodeBehind="HoSoCaNhan.aspx.cs"
    Inherits="QLPhongKham.BacSi.HoSoCaNhan" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .profile-page {
            width: 100%;
            min-width: 0;
        }

        .profile-page * {
            box-sizing: border-box;
        }

        /* BANNER */

        .profile-banner {
            background: linear-gradient(120deg, #123b55, #178f87);
            border-radius: 18px;
            padding: 30px;
            color: white;
            margin-bottom: 25px;
        }

        .profile-banner h2 {
            margin: 0 0 10px;
            font-size: 26px;
        }

        .profile-banner p {
            margin: 0;
            color: #e2f5f2;
            line-height: 1.7;
            font-size: 14px;
        }

        /* BỐ CỤC CHÍNH */

        .profile-layout {
            display: grid;
            grid-template-columns: minmax(240px, 1fr) minmax(0, 2.3fr);
            gap: 24px;
            align-items: start;
        }

        .profile-sidebar {
            min-width: 0;
        }

        .profile-main {
            min-width: 0;
        }

        .profile-card {
            background: #ffffff;
            border: 1px solid #e8edf2;
            border-radius: 16px;
            padding: 25px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(15, 45, 65, 0.04);
        }

        /* THÔNG TIN NHẬN DIỆN */

        .profile-identity {
            text-align: center;
        }

        .profile-avatar-wrap {
            width: 145px;
            height: 145px;
            margin: 0 auto 20px;
            padding: 5px;
            border: 2px solid #d5eeea;
            border-radius: 50%;
        }

        .profile-avatar {
            width: 100%;
            height: 100%;
            object-fit: cover;
            border-radius: 50%;
            background: #edf5f4;
        }

        .profile-name {
            display: block;
            color: #173b50;
            font-size: 21px;
            font-weight: 700;
            line-height: 1.5;
            overflow-wrap: anywhere;
            margin-bottom: 8px;
        }

        .profile-specialty {
            display: block;
            color: #178f87;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 10px;
        }

        .profile-degree {
            display: block;
            color: #64748b;
            font-size: 14px;
            line-height: 1.6;
        }

        .profile-experience {
            display: block;
            color: #64748b;
            font-size: 13px;
            margin-top: 8px;
        }

        .profile-role {
            display: inline-flex;
            align-items: center;
            gap: 7px;
            background: #e5f8f1;
            color: #059669;
            padding: 8px 14px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            margin-top: 18px;
        }

        /* KHU VỰC ẢNH ĐẠI DIỆN */

        .profile-upload {
            border-top: 1px solid #e8edf2;
            padding-top: 20px;
            margin-top: 24px;
        }

        .profile-upload h4 {
            color: #173b50;
            font-size: 14px;
            margin: 0 0 15px;
        }

        .profile-file {
            display: block;
            width: 100%;
            min-width: 0;
            padding: 10px;
            border: 1px dashed #b8d9d4;
            background: #f6fbfa;
            border-radius: 8px;
            font-size: 12px;
            color: #64748b;
            margin-bottom: 12px;
        }

        .profile-file::file-selector-button {
            border: none;
            border-radius: 5px;
            background: #e2f2ef;
            color: #176b68;
            padding: 7px 10px;
            margin-right: 8px;
            cursor: pointer;
        }

        .profile-upload-note {
            font-size: 12px;
            color: #94a3b8;
            line-height: 1.7;
            margin: 10px 0 0;
        }

        /* TIÊU ĐỀ THẺ */

        .profile-card-header {
            display: flex;
            align-items: center;
            gap: 12px;
            padding-bottom: 18px;
            margin-bottom: 22px;
            border-bottom: 1px solid #edf1f5;
        }

        .profile-header-icon {
            width: 42px;
            height: 42px;
            flex-shrink: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e5f5f2;
            color: #178f87;
            border-radius: 10px;
            font-size: 18px;
        }

        .profile-card-header h3 {
            margin: 0 0 5px;
            color: #173b50;
            font-size: 18px;
        }

        .profile-card-header p {
            margin: 0;
            color: #94a3b8;
            font-size: 12px;
            line-height: 1.6;
        }

        /* FORM THÔNG TIN */

        .profile-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .profile-field {
            min-width: 0;
        }

        .profile-full {
            grid-column: 1 / -1;
        }

        .profile-label {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 8px;
            color: #334155;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 9px;
        }

        .profile-label i {
            color: #94a3b8;
            font-size: 11px;
        }

        .profile-label .profile-edit-icon {
            color: #178f87;
        }

        .profile-control {
            display: block;
            width: 100%;
            min-height: 45px;
            padding: 12px 14px;
            border: 1px solid #dce5eb;
            border-radius: 9px;
            background: #ffffff;
            color: #173b50;
            font-family: inherit;
            font-size: 14px;
            outline: none;
            transition: border-color 0.2s, box-shadow 0.2s;
        }

        .profile-control:focus {
            border-color: #178f87;
            box-shadow: 0 0 0 3px rgba(23, 143, 135, 0.09);
        }

        .profile-readonly {
            display: block;
            width: 100%;
            min-height: 45px;
            padding: 12px 14px;
            background: #f5f7fa;
            border: 1px solid #e8edf2;
            border-radius: 9px;
            color: #64748b;
            font-size: 14px;
            line-height: 1.5;
            overflow-wrap: anywhere;
        }

        .profile-textarea {
            min-height: 145px;
            resize: vertical;
            line-height: 1.7;
        }

        .profile-long-content {
            min-height: 100px;
            white-space: pre-wrap;
            line-height: 1.8;
        }

        .profile-hint {
            display: block;
            color: #94a3b8;
            font-size: 12px;
            line-height: 1.6;
            margin-top: 7px;
        }

        /* GHI CHÚ PHÂN QUYỀN */

        .profile-notice {
            display: flex;
            align-items: flex-start;
            gap: 10px;
            padding: 14px 16px;
            background: #eef7fc;
            border: 1px solid #dcecf6;
            border-radius: 9px;
            color: #42718b;
            font-size: 13px;
            line-height: 1.7;
            margin-top: 22px;
        }

        .profile-notice i {
            margin-top: 4px;
            flex-shrink: 0;
        }

        /* NÚT THAO TÁC */

        .profile-actions {
            display: flex;
            align-items: center;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 12px;
            padding-top: 22px;
            margin-top: 22px;
            border-top: 1px solid #edf1f5;
        }

        .profile-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            min-height: 43px;
            padding: 12px 20px;
            border: 1px solid transparent;
            border-radius: 9px;
            font-family: inherit;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            cursor: pointer;
            transition: background 0.2s;
        }

        .profile-btn-primary {
            background: #178f87;
            color: white;
        }

        .profile-btn-primary:hover {
            background: #11766f;
            color: white;
            text-decoration: none;
        }

        .profile-btn-secondary {
            background: #ffffff;
            border-color: #dce5eb;
            color: #64748b;
        }

        .profile-btn-secondary:hover {
            background: #f1f5f9;
            color: #334155;
            text-decoration: none;
        }

        .profile-btn-upload {
            width: 100%;
            background: #e5f5f2;
            color: #176b68;
            border-color: #d5eeea;
        }

        .profile-btn-upload:hover {
            background: #d5eeea;
            color: #176b68;
            text-decoration: none;
        }

        .profile-btn-upload:disabled {
            opacity: 0.6;
            cursor: not-allowed;
        }

        /* THÔNG BÁO */

        .profile-message {
            display: block;
            padding: 13px 16px;
            margin-bottom: 20px;
            border-radius: 9px;
            font-size: 14px;
            line-height: 1.6;
        }

        .profile-message-success {
            background: #eaf8f0;
            border: 1px solid #c5ead3;
            color: #15803d;
        }

        .profile-message-error {
            background: #fff1f2;
            border: 1px solid #fecdd3;
            color: #be123c;
        }

        /* LOADING */

        .profile-loading-overlay {
            position: fixed;
            inset: 0;
            background: rgba(15, 23, 42, 0.18);
            z-index: 9999;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .profile-loading-box {
            display: flex;
            align-items: center;
            gap: 12px;
            background: white;
            padding: 20px 26px;
            border-radius: 12px;
            color: #173b50;
            font-size: 14px;
            box-shadow: 0 8px 25px rgba(0, 0, 0, 0.12);
        }

        .profile-spinner {
            width: 26px;
            height: 26px;
            border: 3px solid #dcefeb;
            border-top-color: #178f87;
            border-radius: 50%;
            animation: profileSpin 0.8s linear infinite;
        }

        @keyframes profileSpin {
            to {
                transform: rotate(360deg);
            }
        }

        /* RESPONSIVE */

        @media (max-width: 1100px) {
            .profile-layout {
                grid-template-columns: minmax(0, 1fr);
            }

            .profile-identity {
                max-width: none;
            }
        }

        @media (max-width: 600px) {
            .profile-banner {
                padding: 24px 20px;
            }

            .profile-banner h2 {
                font-size: 22px;
            }

            .profile-card {
                padding: 18px;
            }

            .profile-grid {
                grid-template-columns: minmax(0, 1fr);
                gap: 16px;
            }

            .profile-card-header h3 {
                font-size: 16px;
            }

            .profile-avatar-wrap {
                width: 120px;
                height: 120px;
            }

            .profile-actions {
                flex-direction: column-reverse;
            }

            .profile-actions .profile-btn {
                width: 100%;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="profile-page">

        <!-- BANNER -->

        <section class="profile-banner">

            <h2>
                <i class="fa-solid fa-user-doctor"></i>
                Hồ sơ cá nhân
            </h2>

            <p>
                Quản lý thông tin cá nhân và hồ sơ chuyên môn
                của bạn tại hệ thống LEOCare.
            </p>

        </section>

        <asp:UpdatePanel ID="upHoSoCaNhan"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

                <!-- THÔNG BÁO -->

                <asp:Label ID="lblThongBao"
                    runat="server"
                    Visible="false" />

                <div class="profile-layout">

                    <!-- CỘT BÊN TRÁI -->

                    <aside class="profile-sidebar">

                        <section class="profile-card profile-identity">

                            <div class="profile-avatar-wrap">

                                <asp:Image ID="imgAnhDaiDien"
                                    runat="server"
                                    CssClass="profile-avatar"
                                    ImageUrl="~/img/Doctor_Pic/default-doctor.png"
                                    AlternateText="Ảnh đại diện bác sĩ" />

                            </div>

                            <asp:Label ID="lblTenBacSi"
                                runat="server"
                                CssClass="profile-name"
                                Text="Bác sĩ" />

                            <asp:Label ID="lblTenChuyenKhoa"
                                runat="server"
                                CssClass="profile-specialty"
                                Text="Chuyên khoa" />

                            <asp:Label ID="lblHocViTomTat"
                                runat="server"
                                CssClass="profile-degree" />

                            <asp:Label ID="lblKinhNghiemTomTat"
                                runat="server"
                                CssClass="profile-experience" />

                            <div class="profile-role">

                                <i class="fa-solid fa-user-doctor"></i>

                                Tài khoản bác sĩ

                            </div>

                            <!-- THAY ĐỔI ẢNH ĐẠI DIỆN -->

                            <div class="profile-upload">

                                <h4>
                                    <i class="fa-solid fa-camera"></i>
                                    Thay đổi ảnh đại diện
                                </h4>

                                <asp:FileUpload ID="fuAnhDaiDien"
                                    runat="server"
                                    CssClass="profile-file"
                                    accept=".jpg,.jpeg,.png" />

                                <asp:Button ID="btnCapNhatAnh"
                                    runat="server"
                                    Text="Cập nhật ảnh"
                                    CssClass="profile-btn profile-btn-upload"
                                    CausesValidation="false"
                                    OnClick="btnCapNhatAnh_Click" />

                                <p class="profile-upload-note">
                                     Định dạng: JPG, JPEG, PNG.
                                    Dung lượng tối đa 2 MB.
                                </p>

                            </div>

                        </section>

                    </aside>

                    <!-- CỘT BÊN PHẢI -->

                    <main class="profile-main">

                        <!-- THÔNG TIN CÁ NHÂN -->

                        <section class="profile-card">

                            <div class="profile-card-header">

                                <div class="profile-header-icon">

                                    <i class="fa-solid fa-id-card"></i>

                                </div>

                                <div>

                                    <h3>Thông tin cá nhân</h3>

                                    <p>
                                        Thông tin nhận diện và liên hệ
                                        của bác sĩ.
                                    </p>

                                </div>

                            </div>

                            <div class="profile-grid">

                                <!-- MÃ BÁC SĨ -->

                                <div class="profile-field">

                                    <div class="profile-label">
                                        Mã bác sĩ
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblMaBacSi"
                                        runat="server"
                                        CssClass="profile-readonly" />

                                </div>

                                <!-- HỌ VÀ TÊN -->

                                <div class="profile-field">

                                    <div class="profile-label">
                                        Họ và tên
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblHoTen"
                                        runat="server"
                                        CssClass="profile-readonly" />

                                </div>

                                <!-- NGÀY SINH -->

                                <div class="profile-field">

                                    <div class="profile-label">
                                        Ngày sinh
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblNgaySinh"
                                        runat="server"
                                        CssClass="profile-readonly" />

                                </div>

                                <!-- GIỚI TÍNH -->

                                <div class="profile-field">

                                    <div class="profile-label">
                                        Giới tính
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblGioiTinh"
                                        runat="server"
                                        CssClass="profile-readonly" />

                                </div>

                                <!-- SỐ ĐIỆN THOẠI -->

                                <div class="profile-field">

                                    <asp:Label ID="lblLabelSoDienThoai"
                                        runat="server"
                                        AssociatedControlID="txtSoDienThoai"
                                        CssClass="profile-label">

                                        Số điện thoại

                                        <i class="fa-solid fa-pen profile-edit-icon"></i>

                                    </asp:Label>

                                    <asp:TextBox ID="txtSoDienThoai"
                                        runat="server"
                                        CssClass="profile-control"
                                        TextMode="Phone"
                                        MaxLength="10"
                                        placeholder="Nhập số điện thoại" />

                                    <span class="profile-hint">
                                        Số điện thoại gồm 10 chữ số.
                                    </span>

                                </div>

                                <!-- EMAIL -->

                                <div class="profile-field">

                                    <asp:Label ID="lblLabelEmail"
                                        runat="server"
                                        AssociatedControlID="txtEmail"
                                        CssClass="profile-label">

                                        Email

                                        <i class="fa-solid fa-lock"></i>

                                    </asp:Label>

                                    <asp:TextBox ID="txtEmail"
                                        runat="server"
                                        CssClass="profile-control profile-readonly"
                                        TextMode="Email"
                                        MaxLength="100"
                                        ReadOnly="true"
                                        placeholder="Email đã đăng ký" />

                                    <span class="profile-hint">
                                        Email được đổi trong mục "Email khôi phục" bên dưới.
                                    </span>

                                </div>

                            </div>

                            <!-- EMAIL KHÔI PHỤC / XÁC MINH -->
                            <div id="email-khoi-phuc" style="margin-top: 22px; padding-top: 22px; border-top: 1px solid #edf1f5;">

                                <div style="display: flex; justify-content: space-between; align-items: flex-start; gap: 14px; flex-wrap: wrap; margin-bottom: 16px;">
                                    <div>
                                        <h4 style="margin: 0 0 6px; color: #173b50; font-size: 15px;">
                                            <i class="fa-solid fa-envelope-circle-check" style="color: #178f87;"></i>
                                            Email khôi phục
                                        </h4>
                                        <p style="margin: 0; color: #94a3b8; font-size: 12px; line-height: 1.6;">
                                            Email đã xác minh được dùng để khôi phục mật khẩu hoặc tên đăng nhập.
                                        </p>
                                    </div>

                                    <asp:Label ID="lblEmailTrangThai"
                                        runat="server"
                                        Text="Chưa xác minh"
                                        style="display:inline-flex;align-items:center;padding:7px 11px;border-radius:20px;font-size:11px;font-weight:700;background:#fff7ed;color:#b45309;white-space:nowrap;" />
                                </div>

                                <asp:Panel ID="pnlThongBaoEmail"
                                    runat="server"
                                    Visible="false"
                                    CssClass="profile-message">
                                    <asp:Label ID="lblThongBaoEmail"
                                        runat="server"
                                        EnableViewState="false" />
                                </asp:Panel>

                                <div class="profile-grid">
                                    <div class="profile-field">
                                        <div class="profile-label">Email hiện tại</div>
                                        <asp:Label ID="lblEmailHienTai"
                                            runat="server"
                                            CssClass="profile-readonly"
                                            Text="Chưa cập nhật" />
                                    </div>

                                    <div class="profile-field">
                                        <div class="profile-label">Xác minh lúc</div>
                                        <asp:Label ID="lblEmailXacMinhLuc"
                                            runat="server"
                                            CssClass="profile-readonly"
                                            Text="Chưa xác minh" />
                                    </div>
                                </div>

                                <div class="profile-actions" style="justify-content: flex-start; border-top: none; padding-top: 14px; margin-top: 14px;">
                                    <asp:Button ID="btnGuiOTPEmail"
                                        runat="server"
                                        Text="Gửi mã xác minh"
                                        CssClass="profile-btn profile-btn-primary"
                                        OnClick="btnGuiOTPEmail_Click"
                                        CausesValidation="false" />

                                    <asp:Button ID="btnMoDoiEmail"
                                        runat="server"
                                        Text="Đổi email"
                                        CssClass="profile-btn profile-btn-secondary"
                                        OnClick="btnMoDoiEmail_Click"
                                        CausesValidation="false" />
                                </div>

                                <asp:Panel ID="pnlOTPEmail"
                                    runat="server"
                                    Visible="false"
                                    style="margin-top:16px;padding-top:16px;border-top:1px dashed #dce7ef;">
                                    <div class="profile-grid">
                                        <div class="profile-field">
                                            <label class="profile-label" for="<%= txtOTPEmail.ClientID %>">Mã OTP 6 chữ số *</label>
                                            <asp:TextBox ID="txtOTPEmail"
                                                runat="server"
                                                CssClass="profile-control"
                                                MaxLength="6"
                                                EnableViewState="false"
                                                autocomplete="one-time-code"
                                                inputmode="numeric"
                                                placeholder="Nhập mã OTP" />

                                            <asp:RequiredFieldValidator ID="rfvOTPEmail"
                                                runat="server"
                                                ControlToValidate="txtOTPEmail"
                                                ValidationGroup="XacMinhEmailBacSi"
                                                Display="Dynamic"
                                                CssClass="profile-message profile-message-error"
                                                ErrorMessage="Vui lòng nhập mã OTP." />

                                            <asp:RegularExpressionValidator ID="revOTPEmail"
                                                runat="server"
                                                ControlToValidate="txtOTPEmail"
                                                ValidationGroup="XacMinhEmailBacSi"
                                                Display="Dynamic"
                                                CssClass="profile-message profile-message-error"
                                                ValidationExpression="^[0-9]{6}$"
                                                ErrorMessage="Mã OTP phải gồm 6 chữ số." />
                                        </div>
                                    </div>

                                    <div class="profile-actions" style="justify-content: flex-start; border-top: none; padding-top: 14px; margin-top: 14px;">
                                        <asp:Button ID="btnGuiLaiOTPEmail"
                                            runat="server"
                                            Text="Gửi lại mã"
                                            CssClass="profile-btn profile-btn-secondary"
                                            OnClick="btnGuiLaiOTPEmail_Click"
                                            CausesValidation="false" />

                                        <asp:Button ID="btnXacNhanOTPEmail"
                                            runat="server"
                                            Text="Xác nhận email"
                                            CssClass="profile-btn profile-btn-primary"
                                            OnClick="btnXacNhanOTPEmail_Click"
                                            ValidationGroup="XacMinhEmailBacSi" />
                                    </div>

                                    <span class="profile-hint">
                                        Mã có hiệu lực 5 phút. Gửi lại sau 60 giây. Không chia sẻ mã với bất kỳ ai.
                                    </span>
                                </asp:Panel>

                                <asp:Panel ID="pnlDoiEmail"
                                    runat="server"
                                    Visible="false"
                                    style="margin-top:16px;padding-top:16px;border-top:1px dashed #dce7ef;">
                                    <div class="profile-grid">
                                        <div class="profile-field">
                                            <label class="profile-label" for="<%= txtEmailMoi.ClientID %>">Email mới *</label>
                                            <asp:TextBox ID="txtEmailMoi"
                                                runat="server"
                                                CssClass="profile-control"
                                                MaxLength="100"
                                                TextMode="Email"
                                                placeholder="demo@example.com" />

                                            <asp:RequiredFieldValidator ID="rfvEmailMoi"
                                                runat="server"
                                                ControlToValidate="txtEmailMoi"
                                                ValidationGroup="DoiEmailBacSi"
                                                Display="Dynamic"
                                                CssClass="profile-message profile-message-error"
                                                ErrorMessage="Vui lòng nhập email mới." />

                                            <asp:RegularExpressionValidator ID="revEmailMoi"
                                                runat="server"
                                                ControlToValidate="txtEmailMoi"
                                                ValidationGroup="DoiEmailBacSi"
                                                Display="Dynamic"
                                                CssClass="profile-message profile-message-error"
                                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                                ErrorMessage="Email mới không hợp lệ." />
                                        </div>

                                        <div class="profile-field">
                                            <label class="profile-label" for="<%= txtMatKhauDoiEmail.ClientID %>">Mật khẩu hiện tại *</label>
                                            <asp:TextBox ID="txtMatKhauDoiEmail"
                                                runat="server"
                                                CssClass="profile-control"
                                                EnableViewState="false"
                                                TextMode="Password"
                                                autocomplete="current-password"
                                                placeholder="Nhập mật khẩu hiện tại" />

                                            <asp:RequiredFieldValidator ID="rfvMatKhauDoiEmail"
                                                runat="server"
                                                ControlToValidate="txtMatKhauDoiEmail"
                                                ValidationGroup="DoiEmailBacSi"
                                                Display="Dynamic"
                                                CssClass="profile-message profile-message-error"
                                                ErrorMessage="Vui lòng nhập mật khẩu hiện tại." />
                                        </div>
                                    </div>

                                    <div class="profile-actions" style="justify-content: flex-start; border-top: none; padding-top: 14px; margin-top: 14px;">
                                        <asp:Button ID="btnHuyDoiEmail"
                                            runat="server"
                                            Text="Hủy"
                                            CssClass="profile-btn profile-btn-secondary"
                                            OnClick="btnHuyDoiEmail_Click"
                                            CausesValidation="false" />

                                        <asp:Button ID="btnCapNhatEmail"
                                            runat="server"
                                            Text="Cập nhật email"
                                            CssClass="profile-btn profile-btn-primary"
                                            OnClick="btnCapNhatEmail_Click"
                                            ValidationGroup="DoiEmailBacSi" />
                                    </div>

                                    <span class="profile-hint">
                                        Đổi email sẽ yêu cầu xác minh lại. Cần nhập mật khẩu hiện tại để bảo vệ tài khoản.
                                    </span>
                                </asp:Panel>

                            </div>

                        </section>

                        <!-- THÔNG TIN CHUYÊN MÔN -->

                        <section class="profile-card">

                            <div class="profile-card-header">

                                <div class="profile-header-icon">

                                    <i class="fa-solid fa-graduation-cap"></i>

                                </div>

                                <div>

                                    <h3>Thông tin chuyên môn</h3>

                                    <p>
                                        Hồ sơ nghề nghiệp và kinh nghiệm
                                        khám chữa bệnh.
                                    </p>

                                </div>

                            </div>

                            <div class="profile-grid">

                                <!-- CHUYÊN KHOA -->

                                <div class="profile-field">

                                    <div class="profile-label">
                                        Chuyên khoa
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblChuyenKhoa"
                                        runat="server"
                                        CssClass="profile-readonly" />

                                </div>

                                <!-- HỌC VỊ -->

                                <div class="profile-field">

                                    <div class="profile-label">
                                        Học vị
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblHocVi"
                                        runat="server"
                                        CssClass="profile-readonly" />

                                </div>

                                <!-- KINH NGHIỆM -->

                                <div class="profile-field">

                                    <div class="profile-label">
                                        Số năm kinh nghiệm
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblSoNamKinhNghiem"
                                        runat="server"
                                        CssClass="profile-readonly" />

                                </div>

                                <!-- QUÁ TRÌNH CÔNG TÁC -->

                                <div class="profile-field profile-full">

                                    <div class="profile-label">
                                        Quá trình công tác
                                        <i class="fa-solid fa-lock"></i>
                                    </div>

                                    <asp:Label ID="lblQuaTrinhCongTac"
                                        runat="server"
                                        CssClass="profile-readonly profile-long-content" />

                                </div>

                                <!-- GIỚI THIỆU BẢN THÂN -->

                                <div class="profile-field profile-full">

                                    <asp:Label ID="lblLabelGioiThieu"
                                        runat="server"
                                        AssociatedControlID="txtGioiThieu"
                                        CssClass="profile-label">

                                        Giới thiệu bản thân

                                        <i class="fa-solid fa-pen profile-edit-icon"></i>

                                    </asp:Label>

                                    <asp:TextBox ID="txtGioiThieu"
                                        runat="server"
                                        CssClass="profile-control profile-textarea"
                                        TextMode="MultiLine"
                                        Rows="6"
                                        placeholder="Nhập thông tin giới thiệu về bản thân..." />

                                    <span class="profile-hint">
                                        Tối đa 2.000 ký tự.
                                    </span>

                                </div>

                            </div>

                            <!-- LƯU Ý -->

                            <div class="profile-notice">

                                <i class="fa-solid fa-circle-info"></i>

                                <span>
                                    Bạn có thể cập nhật số điện thoại và giới thiệu bản thân.
                                    Email được quản lý trong mục "Email khôi phục".
                                    Các thông tin nhận diện và chuyên môn
                                    khác được quản lý bởi quản trị viên
                                    của hệ thống.
                                </span>

                            </div>

                            <!-- NÚT THAO TÁC -->

                            <div class="profile-actions">

                                <asp:LinkButton ID="btnHuyThayDoi"
                                    runat="server"
                                    CssClass="profile-btn profile-btn-secondary"
                                    CausesValidation="false"
                                    OnClick="btnHuyThayDoi_Click">

                                    <i class="fa-solid fa-rotate-left"></i>
                                    Hủy thay đổi

                                </asp:LinkButton>

                                <asp:LinkButton ID="btnLuuThayDoi"
                                    runat="server"
                                    CssClass="profile-btn profile-btn-primary"
                                    CausesValidation="true"
                                    OnClick="btnLuuThayDoi_Click">

                                    <i class="fa-solid fa-floppy-disk"></i>
                                    Lưu thay đổi

                                </asp:LinkButton>

                            </div>

                        </section>

                    </main>

                </div>

            </ContentTemplate>

            <Triggers>

                <asp:PostBackTrigger
                    ControlID="btnCapNhatAnh" />

            </Triggers>

        </asp:UpdatePanel>

        <!-- HIỆU ỨNG LOADING -->

        <asp:UpdateProgress ID="progressHoSoCaNhan"
            runat="server"
            AssociatedUpdatePanelID="upHoSoCaNhan"
            DisplayAfter="300">

            <ProgressTemplate>

                <div class="profile-loading-overlay">

                    <div class="profile-loading-box">

                        <div class="profile-spinner"></div>

                        <span>Đang xử lý thông tin...</span>

                    </div>

                </div>

            </ProgressTemplate>

        </asp:UpdateProgress>

    </div>

</asp:Content>