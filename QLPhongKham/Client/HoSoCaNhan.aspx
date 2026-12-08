<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="HoSoCaNhan.aspx.cs" Inherits="QLPhongKham.Client.HoSoCaNhan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        
        .profile-page {
            background: #f3f8fc;
            min-height: 650px;
            padding: 45px 20px 75px;
            font-family: 'Be Vietnam Pro', sans-serif;
        }

        .profile-container {
            max-width: 1180px;
            margin: 0 auto;
        }

        .profile-heading {
            margin-bottom: 30px;
        }

        .profile-heading > span {
            color: #087cae;
            font-size: 12px;
            font-weight: 600;
        }

        .profile-heading h1 {
            font-size: 30px;
            color: #183b50;
            margin: 13px 0 8px;
        }

        .profile-heading p {
            color: #8193a1;
            font-size: 14px;
        }

        .profile-layout {
            display: grid;
            grid-template-columns: 300px minmax(0, 1fr);
            gap: 25px;
            align-items: start;
        }

        /* Sidebar */

        .profile-sidebar {
            background: #ffffff;
            border: 1px solid #e6eef4;
            border-radius: 18px;
            padding: 35px 25px;
            text-align: center;
            box-shadow: 0 8px 30px rgba(20, 80, 120, 0.04);
        }

        .profile-avatar {
            width: 100px;
            height: 100px;
            border-radius: 50%;
            background: linear-gradient(135deg, #e1f5fa, #b9e7ee);
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0 auto 20px;
            color: #087cae;
            font-size: 40px;
        }

        .profile-sidebar h2 {
            font-size: 19px;
            color: #193b50;
            margin: 0 0 10px;
            overflow-wrap: anywhere;
        }

        .profile-role {
            display: inline-block;
            background: #eaf8f5;
            color: #168c80;
            border-radius: 20px;
            padding: 7px 14px;
            font-size: 12px;
            font-weight: 700;
        }

        .profile-code {
            margin-top: 25px;
            padding: 17px 10px;
            background: #f5f9fc;
            border-radius: 10px;
            color: #7b8d9c;
            font-size: 12px;
        }

        .profile-code strong {
            color: #087cae;
            margin-left: 5px;
        }

        .profile-sidebar-footer {
            border-top: 1px solid #eaf0f5;
            margin-top: 25px;
            padding-top: 20px;
            color: #8093a0;
            font-size: 12px;
        }

        .profile-sidebar-footer i {
            color: #159c91;
            margin-right: 5px;
        }

        /* Thẻ thông tin */

        .profile-card {
            background: #ffffff;
            border: 1px solid #e6eef4;
            border-radius: 18px;
            padding: 30px;
            box-shadow: 0 8px 30px rgba(20, 80, 120, 0.04);
        }

        .profile-card-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            padding-bottom: 25px;
            border-bottom: 1px solid #e9eff4;
        }

        .profile-card-header h2 {
            color: #193b50;
            font-size: 20px;
            margin: 0 0 8px;
        }

        .profile-card-header p {
            color: #8a9aa7;
            font-size: 12px;
            margin: 0;
        }

        .profile-status {
            background: #e9f8f1;
            color: #16916a;
            padding: 9px 13px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            white-space: nowrap;
        }

        /* Grid thông tin */

        .profile-info-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 25px;
            padding: 30px 0;
        }

        .profile-info-item {
            min-width: 0;
            padding: 15px;
            background: #f8fbfd;
            border: 1px solid #eef3f7;
            border-radius: 10px;
        }

        .info-label {
            display: block;
            font-size: 12px;
            color: #8395a3;
            margin-bottom: 12px;
        }

        .info-label i {
            color: #087cae;
            margin-right: 7px;
        }

        .profile-info-item strong {
            display: block;
            color: #25465c;
            font-size: 14px;
            font-weight: 600;
            overflow-wrap: anywhere;
        }

        /* Footer */

        .profile-card-footer {
            border-top: 1px solid #e9eff4;
            padding-top: 25px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
        }

        .profile-card-footer > span {
            color: #899aa7;
            font-size: 11px;
        }

        .profile-card-footer > span i {
            color: #159c91;
            margin-right: 5px;
        }

        .btn-edit-profile {
            background: #087cae;
            color: white;
            border: none;
            padding: 13px 18px;
            border-radius: 9px;
            font-family: inherit;
            font-size: 12px;
            font-weight: 700;
            white-space: nowrap;
        }

        .btn-edit-profile:disabled {
            opacity: 0.55;
            cursor: not-allowed;
        }

        /* Thông báo */

        .profile-alert {
            background: #fff3e8;
            border: 1px solid #f5d9bd;
            color: #a65d24;
            border-radius: 10px;
            padding: 15px;
            margin-bottom: 20px;
            font-size: 13px;
        }
        .profile-alert-success {
            background: #eaf8f1;
            border-color: #bde8d2;
            color: #16734d;
        }

        /* Responsive */

        @media (max-width: 900px) {
            .profile-layout {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 600px) {
            .profile-page {
                padding: 25px 12px 50px;
            }

            .profile-heading h1 {
                font-size: 24px;
            }

            .profile-card {
                padding: 20px;
            }

            .profile-info-grid {
                grid-template-columns: 1fr;
                gap: 14px;
            }

            .profile-card-header,
            .profile-card-footer {
                flex-direction: column;
                align-items: flex-start;
            }

            .profile-sidebar {
                padding: 25px 20px;
            }
        }
        
/* Form chỉnh sửa hồ sơ */

        .profile-edit-section {
            grid-column: 2;
            background: #ffffff;
            border: 1px solid #e6eef4;
            border-radius: 18px;
            padding: 30px;
            box-shadow: 0 8px 30px rgba(20, 80, 120, 0.04);
        }

        .profile-edit-section[hidden] {
            display: none !important;
        }

        .profile-edit-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            gap: 15px;
            padding-bottom: 22px;
            border-bottom: 1px solid #e9eff4;
        }

        .profile-edit-header h2 {
            margin: 0 0 8px;
            font-size: 20px;
            color: #193b50;
        }

        .profile-edit-header h2 i {
            color: #087cae;
            margin-right: 8px;
        }

        .profile-edit-header p {
            color: #8a9aa7;
            font-size: 12px;
            margin: 0;
        }

        .profile-close-btn {
            width: 34px;
            height: 34px;
            border: none;
            border-radius: 9px;
            background: #f1f5f8;
            color: #6c8292;
            cursor: pointer;
        }

        .profile-edit-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
            margin-top: 25px;
        }

        .profile-edit-field {
            min-width: 0;
        }

        .profile-edit-field label {
            display: block;
            color: #36566a;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 9px;
        }

        .profile-edit-field input,
        .profile-edit-field select,
        .profile-edit-field textarea {
            width: 100%;
            box-sizing: border-box;
            padding: 12px 14px;
            border: 1px solid #dce7ef;
            border-radius: 9px;
            background: #f9fcfe;
            color: #25465c;
            font: inherit;
            font-size: 13px;
            outline: none;
            transition: border-color 0.2s, box-shadow 0.2s;
        }

        .profile-edit-field input:focus,
        .profile-edit-field select:focus,
        .profile-edit-field textarea:focus {
            border-color: #087cae;
            box-shadow: 0 0 0 3px rgba(8, 124, 174, 0.1);
        }

        .profile-edit-field textarea {
            resize: vertical;
        }

        .profile-edit-full {
            grid-column: 1 / -1;
        }

        .profile-edit-actions {
            display: flex;
            justify-content: flex-end;
            gap: 12px;
            padding-top: 25px;
            margin-top: 25px;
            border-top: 1px solid #e9eff4;
        }

        .profile-cancel-btn,
        .profile-save-btn {
            border: none;
            padding: 12px 20px;
            border-radius: 9px;
            font: inherit;
            font-size: 12px;
            font-weight: 700;
            cursor: pointer;
        }

        .profile-cancel-btn {
            background: #edf2f6;
            color: #587184;
        }

        .profile-save-btn {
            background: #087cae;
            color: #ffffff;
        }

        .profile-save-btn:disabled {
            opacity: 0.5;
            cursor: not-allowed;
        }

        .btn-edit-profile:not(:disabled) {
            cursor: pointer;
        }

        @media (max-width: 900px) {
            .profile-edit-section {
                grid-column: 1;
            }
        }

        @media (max-width: 600px) {
            .profile-edit-section {
                padding: 20px;
            }

            .profile-edit-grid {
                grid-template-columns: 1fr;
                gap: 16px;
            }

            .profile-edit-actions {
                flex-wrap: wrap;
            }
        }

        /* Bảo mật tài khoản */

        .security-section {
            margin-top: 25px;
        }

        .security-card {
            background: #ffffff;
            border: 1px solid #e6eef4;
            border-radius: 18px;
            padding: 30px;
            box-shadow: 0 8px 30px rgba(20, 80, 120, 0.04);
        }

        .security-card-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            gap: 15px;
            padding-bottom: 22px;
            border-bottom: 1px solid #e9eff4;
        }

        .security-card-header h2 {
            margin: 0 0 8px;
            font-size: 20px;
            color: #193b50;
        }

        .security-card-header h2 i {
            color: #087cae;
            margin-right: 8px;
        }

        .security-card-header p {
            margin: 0;
            color: #8a9aa7;
            font-size: 12px;
        }

        .security-open-btn {
            background: #087cae;
            color: #ffffff;
            border: none;
            padding: 12px 18px;
            border-radius: 9px;
            font-family: inherit;
            font-size: 12px;
            font-weight: 700;
            cursor: pointer;
            white-space: nowrap;
        }

        .security-info-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
            padding: 25px 0;
        }

        .security-info-item {
            min-width: 0;
            padding: 15px;
            background: #f8fbfd;
            border: 1px solid #eef3f7;
            border-radius: 10px;
        }

        .security-info-item span {
            display: block;
            color: #8395a3;
            font-size: 12px;
            margin-bottom: 10px;
        }

        .security-info-item strong {
            display: block;
            color: #25465c;
            font-size: 14px;
            font-weight: 600;
            overflow-wrap: anywhere;
        }

        .security-password-mask {
            letter-spacing: 2px;
        }

        .security-form {
            border-top: 1px solid #e9eff4;
            margin-top: 25px;
            padding-top: 25px;
        }

        .security-form[hidden] {
            display: none !important;
        }

        .security-form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .security-field {
            min-width: 0;
        }

        .security-field-full {
            grid-column: 1 / -1;
        }

        .security-field label {
            display: block;
            color: #36566a;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 9px;
        }

        .security-input {
            width: 100%;
            box-sizing: border-box;
            padding: 12px 14px;
            border: 1px solid #dce7ef;
            border-radius: 9px;
            background: #f9fcfe;
            color: #25465c;
            font: inherit;
            font-size: 13px;
            outline: none;
            transition: border-color 0.2s, box-shadow 0.2s;
        }

        .security-input:focus {
            border-color: #087cae;
            box-shadow: 0 0 0 3px rgba(8, 124, 174, 0.1);
        }

        .security-field-error {
            display: block;
            color: #be123c;
            font-size: 12px;
            margin-top: 7px;
        }

        .security-alert {
            border-radius: 10px;
            padding: 13px 15px;
            margin-bottom: 20px;
            font-size: 13px;
            line-height: 1.7;
            border: 1px solid #f5d9bd;
            background: #fff3e8;
            color: #a65d24;
        }

        .security-alert-success {
            background: #eaf8f1;
            border-color: #bde8d2;
            color: #16734d;
        }

        .security-alert-error {
            background: #fff1f2;
            border-color: #fecdd3;
            color: #be123c;
        }

        .security-form-actions {
            display: flex;
            justify-content: flex-end;
            gap: 12px;
            padding-top: 22px;
            margin-top: 22px;
            border-top: 1px solid #e9eff4;
        }

        .security-cancel-btn,
        .security-save-btn {
            border: none;
            padding: 12px 20px;
            border-radius: 9px;
            font: inherit;
            font-size: 12px;
            font-weight: 700;
            cursor: pointer;
        }

        .security-cancel-btn {
            background: #edf2f6;
            color: #587184;
        }

        .security-save-btn {
            background: #087cae;
            color: #ffffff;
        }

        @media (max-width: 900px) {
            .security-info-grid,
            .security-form-grid {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 600px) {
            .security-card {
                padding: 20px;
            }

            .security-card-header {
                flex-direction: column;
                align-items: flex-start;
            }

            .security-open-btn {
                width: 100%;
            }

            .security-form-actions {
                flex-wrap: wrap;
            }

            .security-cancel-btn,
            .security-save-btn {
                width: 100%;
            }
        }

        /* Email khôi phục */

        .profile-readonly {
            background: #f1f5f8 !important;
            color: #64748b !important;
            cursor: default;
        }

        .email-recovery-section {
            margin-top: 25px;
            padding-top: 25px;
            border-top: 1px solid #e9eff4;
        }

        .email-recovery-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            gap: 15px;
            margin-bottom: 18px;
        }

        .email-recovery-header h3 {
            margin: 0 0 7px;
            color: #193b50;
            font-size: 17px;
        }

        .email-recovery-header h3 i {
            color: #087cae;
            margin-right: 7px;
        }

        .email-recovery-header p {
            margin: 0;
            color: #8a9aa7;
            font-size: 12px;
            line-height: 1.6;
        }

        .email-status-badge {
            display: inline-flex;
            align-items: center;
            padding: 7px 11px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            white-space: nowrap;
        }

        .email-status-verified {
            background: #eaf8f1;
            color: #16734d;
        }

        .email-status-unverified {
            background: #fff7ed;
            color: #b45309;
        }

        .email-recovery-info {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 15px;
            margin-bottom: 18px;
        }

        .email-recovery-info-item {
            min-width: 0;
            padding: 13px 15px;
            background: #f8fbfd;
            border: 1px solid #eef3f7;
            border-radius: 10px;
        }

        .email-recovery-info-item span {
            display: block;
            color: #8395a3;
            font-size: 12px;
            margin-bottom: 8px;
        }

        .email-recovery-info-item strong {
            display: block;
            color: #25465c;
            font-size: 13px;
            overflow-wrap: anywhere;
        }

        .email-recovery-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
        }

        .email-recovery-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 7px;
            border: none;
            border-radius: 9px;
            padding: 11px 16px;
            font-family: inherit;
            font-size: 12px;
            font-weight: 700;
            cursor: pointer;
        }

        .email-recovery-btn-primary {
            background: #087cae;
            color: #ffffff;
        }

        .email-recovery-btn-secondary {
            background: #edf2f6;
            color: #587184;
        }

        .email-recovery-alert {
            padding: 12px 14px;
            margin-bottom: 16px;
            border-radius: 9px;
            font-size: 13px;
            line-height: 1.7;
            background: #fff7ed;
            border: 1px solid #f5d9bd;
            color: #a65d24;
        }

        .email-recovery-alert-success {
            background: #eaf8f1;
            border-color: #bde8d2;
            color: #16734d;
        }

        .email-recovery-form {
            margin-top: 18px;
            padding-top: 18px;
            border-top: 1px dashed #dce7ef;
        }

        .email-recovery-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 15px;
        }

        .email-recovery-field {
            min-width: 0;
        }

        .email-recovery-field label {
            display: block;
            color: #36566a;
            font-size: 12px;
            font-weight: 600;
            margin-bottom: 8px;
        }

        .email-recovery-input {
            width: 100%;
            box-sizing: border-box;
            padding: 11px 13px;
            border: 1px solid #dce7ef;
            border-radius: 9px;
            background: #f9fcfe;
            color: #25465c;
            font: inherit;
            font-size: 13px;
            outline: none;
        }

        .email-recovery-input:focus {
            border-color: #087cae;
            box-shadow: 0 0 0 3px rgba(8, 124, 174, 0.1);
        }

        .email-recovery-error {
            display: block;
            color: #be123c;
            font-size: 12px;
            margin-top: 6px;
        }

        .email-recovery-form-actions {
            display: flex;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 16px;
        }

        .email-recovery-hint {
            display: block;
            color: #8a9aa7;
            font-size: 11px;
            line-height: 1.6;
            margin-top: 10px;
        }

        @media (max-width: 600px) {
            .email-recovery-header {
                flex-direction: column;
            }

            .email-recovery-info,
            .email-recovery-grid {
                grid-template-columns: 1fr;
            }
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="profile-page">
        <div class="profile-container">

            <div class="profile-heading">
                <span><i class="fa-solid fa-house"></i> / Hồ sơ cá nhân</span>
                <h1>Hồ sơ cá nhân</h1>
                <p>Quản lý thông tin cá nhân của bạn tại LEOCare.</p>
            </div>

            <asp:UpdatePanel ID="updHoSo" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

            <asp:Panel ID="pnlThongBao" runat="server" Visible="false"
                CssClass="profile-alert">
                <asp:Label ID="lblThongBao" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlHoSo" runat="server" Visible="false">

                <div class="profile-layout">

                    <!-- Thông tin tóm tắt -->
                    <aside class="profile-sidebar">
                        <div class="profile-avatar">
                            <i class="fa-solid fa-user"></i>
                        </div>

                        <h2>
                            <asp:Label ID="lblTenBenhNhan" runat="server" />
                        </h2>

                        <span class="profile-role">Bệnh nhân LEOCare</span>

                        <div class="profile-code">
                            Mã bệnh nhân:
                            <strong>
                                <asp:Label ID="lblMaBenhNhan" runat="server" />
                            </strong>
                        </div>

                        <div class="profile-sidebar-footer">
                            <i class="fa-solid fa-shield-heart"></i>
                            Thông tin hồ sơ của bạn
                        </div>
                    </aside>

                    <!-- Thông tin chi tiết -->
                    <div class="profile-card">

                        <div class="profile-card-header">
                            <div>
                                <h2>Thông tin cá nhân</h2>
                                <p>Thông tin được lưu trong hệ thống LEOCare.</p>
                            </div>

                            <span class="profile-status">
                                <i class="fa-solid fa-circle-check"></i>
                                Hồ sơ bệnh nhân
                            </span>
                        </div>

                        <div class="profile-info-grid">

                            <div class="profile-info-item">
                                <span class="info-label">
                                    <i class="fa-regular fa-user"></i>
                                    Họ và tên
                                </span>
                                <strong>
                                    <asp:Label ID="lblHoTen" runat="server" />
                                </strong>
                            </div>

                            <div class="profile-info-item">
                                <span class="info-label">
                                    <i class="fa-regular fa-calendar"></i>
                                    Ngày sinh
                                </span>
                                <strong>
                                    <asp:Label ID="lblNgaySinh" runat="server" />
                                </strong>
                            </div>

                            <div class="profile-info-item">
                                <span class="info-label">
                                    <i class="fa-solid fa-venus-mars"></i>
                                    Giới tính
                                </span>
                                <strong>
                                    <asp:Label ID="lblGioiTinh" runat="server" />
                                </strong>
                            </div>

                            <div class="profile-info-item">
                                <span class="info-label">
                                    <i class="fa-solid fa-phone"></i>
                                    Số điện thoại
                                </span>
                                <strong>
                                    <asp:Label ID="lblSoDienThoai" runat="server" />
                                </strong>
                            </div>

                            <div class="profile-info-item">
                                <span class="info-label">
                                    <i class="fa-regular fa-envelope"></i>
                                    Email
                                </span>
                                <strong>
                                    <asp:Label ID="lblEmail" runat="server" />
                                </strong>
                            </div>

                            <div class="profile-info-item">
                                <span class="info-label">
                                    <i class="fa-solid fa-location-dot"></i>
                                    Địa chỉ
                                </span>
                                <strong>
                                    <asp:Label ID="lblDiaChi" runat="server" />
                                </strong>
                            </div>

                        </div>

                        <div class="profile-card-footer">
                            <span>
                                <i class="fa-solid fa-lock"></i>
                                Thông tin chỉ dành cho tài khoản của bạn.
                            </span>

                            <button type="button"
                                    class="btn-edit-profile"
                                    onclick="moFormChinhSua()">
                                <i class="fa-solid fa-pen"></i>
                                Chỉnh sửa hồ sơ
                            </button>
                        </div>
                        
                    <!-- Form chỉnh sửa hồ sơ -->
                    <div id="formChinhSuaHoSo" class="profile-edit-section" hidden>

                        <div class="profile-edit-header">
                            <div>
                                <h2>
                                    <i class="fa-solid fa-user-pen"></i>
                                    Chỉnh sửa hồ sơ
                                </h2>
                                <p>Cập nhật thông tin cá nhân của bạn.</p>
                            </div>

                            <button type="button"
                                    class="profile-close-btn"
                                    onclick="dongFormChinhSua()"
                                    aria-label="Đóng form">
                                <i class="fa-solid fa-xmark"></i>
                            </button>
                        </div>

                        <div class="profile-edit-grid">

                            <div class="profile-edit-field">
                                <label for="<%= txtHoTen.ClientID %>">Họ và tên *</label>
                                <asp:TextBox ID="txtHoTen"
                                    runat="server"
                                    MaxLength="100"
                                    placeholder="Nhập họ và tên" />
                            </div>

                            <div class="profile-edit-field">
                                <label for="<%= txtNgaySinh.ClientID %>">Ngày sinh</label>
                                <asp:TextBox ID="txtNgaySinh"
                                    runat="server"
                                    TextMode="Date" />
                            </div>

                            <div class="profile-edit-field">
                                <label for="<%= ddlGioiTinh.ClientID %>">Giới tính</label>
                                <asp:DropDownList ID="ddlGioiTinh" runat="server">
                                    <asp:ListItem Text="Chưa chọn" Value="" />
                                    <asp:ListItem Text="Nam" Value="Nam" />
                                    <asp:ListItem Text="Nữ" Value="Nữ" />
                                    <asp:ListItem Text="Khác" Value="Khác" />
                                </asp:DropDownList>
                            </div>

                            <div class="profile-edit-field">
                                <label for="<%= txtSoDienThoai.ClientID %>">Số điện thoại</label>
                                <asp:TextBox ID="txtSoDienThoai"
                                    runat="server"
                                    MaxLength="15"
                                    TextMode="Phone"
                                    placeholder="Nhập số điện thoại" />
                            </div>

                            <div class="profile-edit-field">
                                <label for="<%= txtEmail.ClientID %>">
                                    Email (đổi trong Email khôi phục)
                                </label>
                                <asp:TextBox ID="txtEmail"
                                    runat="server"
                                    MaxLength="100"
                                    TextMode="Email"
                                    ReadOnly="true"
                                    CssClass="profile-readonly"
                                    placeholder="Email đã đăng ký" />
                            </div>

                            <div class="profile-edit-field profile-edit-full">
                                <label for="<%= txtDiaChi.ClientID %>">Địa chỉ</label>
                                <asp:TextBox ID="txtDiaChi"
                                    runat="server"
                                    MaxLength="200"
                                    TextMode="MultiLine"
                                    Rows="3"
                                    placeholder="Nhập địa chỉ" />
                            </div>

                        </div>

                        <div class="profile-edit-actions">
                            <button type="button"
                                    class="profile-cancel-btn"
                                    onclick="dongFormChinhSua()">
                                Hủy
                            </button>

                            <asp:Button ID="btnLuuHoSo"
                                runat="server"
                                Text="Lưu thay đổi"
                                CssClass="profile-save-btn"
                                OnClick="btnLuuHoSo_Click"
                                OnClientClick="return confirm('Bạn có chắc chắn muốn lưu thay đổi?');"
                                CausesValidation="false" />
                        </div>

                    </div>

                    </div>
                </div>
            </asp:Panel>
            </ContentTemplate>
            </asp:UpdatePanel>

            <asp:Panel ID="pnlBaoMatTaiKhoan"
                runat="server"
                Visible="false"
                CssClass="security-section">

                <div class="security-card">

                    <div class="security-card-header">
                        <div>
                            <h2>
                                <i class="fa-solid fa-shield-halved"></i>
                                Bảo mật tài khoản
                            </h2>
                            <p>Quản lý thông tin đăng nhập của bạn tại LEOCare.</p>
                        </div>

                        <button type="button"
                                class="security-open-btn"
                                onclick="moFormDoiMatKhau()">
                            <i class="fa-solid fa-key"></i>
                            Đổi mật khẩu
                        </button>
                    </div>

                    <div class="security-info-grid">

                        <div class="security-info-item">
                            <span>Tên đăng nhập</span>
                            <strong>
                                <asp:Label ID="lblTenDangNhapBaoMat"
                                    runat="server"
                                    EnableViewState="false" />
                            </strong>
                        </div>

                        <div class="security-info-item">
                            <span>Mật khẩu</span>
                            <strong class="security-password-mask">••••••••</strong>
                        </div>

                    </div>

                    <div class="email-recovery-section" id="email-khoi-phuc">

                        <asp:UpdatePanel ID="updEmail"
                            runat="server"
                            UpdateMode="Conditional"
                            ChildrenAsTriggers="true">

                            <ContentTemplate>

                                <div class="email-recovery-header">
                                    <div>
                                        <h3>
                                            <i class="fa-solid fa-envelope-circle-check"></i>
                                            Email khôi phục
                                        </h3>
                                        <p>
                                            Email đã xác minh được dùng để khôi phục mật khẩu.
                                        </p>
                                    </div>

                                    <asp:Label ID="lblEmailTrangThai"
                                        runat="server"
                                        CssClass="email-status-badge email-status-unverified"
                                        Text="Chưa xác minh" />
                                </div>

                                <asp:Panel ID="pnlThongBaoEmail"
                                    runat="server"
                                    Visible="false"
                                    CssClass="email-recovery-alert">

                                    <asp:Label ID="lblThongBaoEmail"
                                        runat="server"
                                        EnableViewState="false" />

                                </asp:Panel>

                                <div class="email-recovery-info">
                                    <div class="email-recovery-info-item">
                                        <span>Email hiện tại</span>
                                        <strong>
                                            <asp:Label ID="lblEmailHienTai"
                                                runat="server" />
                                        </strong>
                                    </div>

                                    <div class="email-recovery-info-item">
                                        <span>Xác minh lúc</span>
                                        <strong>
                                            <asp:Label ID="lblEmailXacMinhLuc"
                                                runat="server"
                                                Text="Chưa xác minh" />
                                        </strong>
                                    </div>
                                </div>

                                <div class="email-recovery-actions">
                                    <asp:Button ID="btnGuiOTPEmail"
                                        runat="server"
                                        Text="Gửi mã xác minh"
                                        CssClass="email-recovery-btn email-recovery-btn-primary"
                                        OnClick="btnGuiOTPEmail_Click"
                                        CausesValidation="false" />

                                    <asp:Button ID="btnMoDoiEmail"
                                        runat="server"
                                        Text="Đổi email"
                                        CssClass="email-recovery-btn email-recovery-btn-secondary"
                                        OnClick="btnMoDoiEmail_Click"
                                        CausesValidation="false" />
                                </div>

                                <asp:Panel ID="pnlOTPEmail"
                                    runat="server"
                                    Visible="false"
                                    CssClass="email-recovery-form">

                                    <div class="email-recovery-grid">
                                        <div class="email-recovery-field">
                                            <label for="<%= txtOTPEmail.ClientID %>">
                                                Mã OTP 6 chữ số *
                                            </label>

                                            <asp:TextBox ID="txtOTPEmail"
                                                runat="server"
                                                MaxLength="6"
                                                EnableViewState="false"
                                                CssClass="email-recovery-input"
                                                autocomplete="one-time-code"
                                                inputmode="numeric"
                                                placeholder="Nhập mã OTP" />

                                            <asp:RequiredFieldValidator
                                                ID="rfvOTPEmail"
                                                runat="server"
                                                ControlToValidate="txtOTPEmail"
                                                ValidationGroup="XacMinhEmail"
                                                Display="Dynamic"
                                                CssClass="email-recovery-error"
                                                ErrorMessage="Vui lòng nhập mã OTP." />

                                            <asp:RegularExpressionValidator
                                                ID="revOTPEmail"
                                                runat="server"
                                                ControlToValidate="txtOTPEmail"
                                                ValidationGroup="XacMinhEmail"
                                                Display="Dynamic"
                                                CssClass="email-recovery-error"
                                                ValidationExpression="^[0-9]{6}$"
                                                ErrorMessage="Mã OTP phải gồm 6 chữ số." />
                                        </div>
                                    </div>

                                    <div class="email-recovery-form-actions">
                                        <asp:Button ID="btnGuiLaiOTPEmail"
                                            runat="server"
                                            Text="Gửi lại mã"
                                            CssClass="email-recovery-btn email-recovery-btn-secondary"
                                            OnClick="btnGuiLaiOTPEmail_Click"
                                            CausesValidation="false" />

                                        <asp:Button ID="btnXacNhanOTPEmail"
                                            runat="server"
                                            Text="Xác nhận email"
                                            CssClass="email-recovery-btn email-recovery-btn-primary"
                                            OnClick="btnXacNhanOTPEmail_Click"
                                            ValidationGroup="XacMinhEmail" />
                                    </div>

                                    <span class="email-recovery-hint">
                                        Mã có hiệu lực 5 phút. Gửi lại sau 60 giây.
                                        Không chia sẻ mã với bất kỳ ai.
                                    </span>
                                </asp:Panel>

                                <asp:Panel ID="pnlDoiEmail"
                                    runat="server"
                                    Visible="false"
                                    CssClass="email-recovery-form">

                                    <div class="email-recovery-grid">
                                        <div class="email-recovery-field">
                                            <label for="<%= txtEmailMoi.ClientID %>">
                                                Email mới *
                                            </label>

                                            <asp:TextBox ID="txtEmailMoi"
                                                runat="server"
                                                MaxLength="100"
                                                TextMode="Email"
                                                CssClass="email-recovery-input"
                                                placeholder="demo@example.com" />

                                            <asp:RequiredFieldValidator
                                                ID="rfvEmailMoi"
                                                runat="server"
                                                ControlToValidate="txtEmailMoi"
                                                ValidationGroup="DoiEmail"
                                                Display="Dynamic"
                                                CssClass="email-recovery-error"
                                                ErrorMessage="Vui lòng nhập email mới." />

                                            <asp:RegularExpressionValidator
                                                ID="revEmailMoi"
                                                runat="server"
                                                ControlToValidate="txtEmailMoi"
                                                ValidationGroup="DoiEmail"
                                                Display="Dynamic"
                                                CssClass="email-recovery-error"
                                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                                                ErrorMessage="Email mới không hợp lệ." />
                                        </div>

                                        <div class="email-recovery-field">
                                            <label for="<%= txtMatKhauDoiEmail.ClientID %>">
                                                Mật khẩu hiện tại *
                                            </label>

                                            <asp:TextBox ID="txtMatKhauDoiEmail"
                                                runat="server"
                                                EnableViewState="false"
                                                TextMode="Password"
                                                CssClass="email-recovery-input"
                                                autocomplete="current-password"
                                                placeholder="Nhập mật khẩu hiện tại" />

                                            <asp:RequiredFieldValidator
                                                ID="rfvMatKhauDoiEmail"
                                                runat="server"
                                                ControlToValidate="txtMatKhauDoiEmail"
                                                ValidationGroup="DoiEmail"
                                                Display="Dynamic"
                                                CssClass="email-recovery-error"
                                                ErrorMessage="Vui lòng nhập mật khẩu hiện tại." />
                                        </div>
                                    </div>

                                    <div class="email-recovery-form-actions">
                                        <asp:Button ID="btnHuyDoiEmail"
                                            runat="server"
                                            Text="Hủy"
                                            CssClass="email-recovery-btn email-recovery-btn-secondary"
                                            OnClick="btnHuyDoiEmail_Click"
                                            CausesValidation="false" />

                                        <asp:Button ID="btnCapNhatEmail"
                                            runat="server"
                                            Text="Cập nhật email"
                                            CssClass="email-recovery-btn email-recovery-btn-primary"
                                            OnClick="btnCapNhatEmail_Click"
                                            ValidationGroup="DoiEmail" />
                                    </div>

                                    <span class="email-recovery-hint">
                                        Đổi email sẽ yêu cầu xác minh lại.
                                        Cần nhập mật khẩu hiện tại để bảo vệ tài khoản.
                                    </span>
                                </asp:Panel>

                            </ContentTemplate>

                        </asp:UpdatePanel>

                    </div>

                    <asp:UpdatePanel ID="updDoiMatKhau"
                        runat="server"
                        UpdateMode="Conditional"
                        ChildrenAsTriggers="true">

                        <ContentTemplate>

                            <asp:Panel ID="pnlThongBaoBaoMat"
                                runat="server"
                                Visible="false"
                                CssClass="security-alert"
                                ClientIDMode="Static">

                                <asp:Label ID="lblThongBaoBaoMat"
                                    runat="server"
                                    EnableViewState="false" />

                            </asp:Panel>

                            <div id="formDoiMatKhau"
                                class="security-form"
                                hidden>

                                <div class="security-form-grid">

                                    <div class="security-field">
                                        <label for="<%= txtMatKhauCuBaoMat.ClientID %>">
                                            Mật khẩu hiện tại *
                                        </label>

                                        <asp:TextBox ID="txtMatKhauCuBaoMat"
                                            runat="server"
                                            ClientIDMode="Static"
                                            EnableViewState="false"
                                            TextMode="Password"
                                            CssClass="security-input"
                                            autocomplete="current-password"
                                            onkeydown="return xuLyEnterDoiMatKhau(event);"
                                            placeholder="Nhập mật khẩu hiện tại" />

                                        <asp:RequiredFieldValidator ID="rfvMatKhauCuBaoMat"
                                            runat="server"
                                            ControlToValidate="txtMatKhauCuBaoMat"
                                            ValidationGroup="DoiMatKhau"
                                            Display="Dynamic"
                                            CssClass="security-field-error"
                                            ErrorMessage="Vui lòng nhập mật khẩu hiện tại." />
                                    </div>

                                    <div class="security-field">
                                        <label for="<%= txtMatKhauMoiBaoMat.ClientID %>">
                                            Mật khẩu mới *
                                        </label>

                                        <asp:TextBox ID="txtMatKhauMoiBaoMat"
                                            runat="server"
                                            ClientIDMode="Static"
                                            EnableViewState="false"
                                            TextMode="Password"
                                            CssClass="security-input"
                                            autocomplete="new-password"
                                            onkeydown="return xuLyEnterDoiMatKhau(event);"
                                            placeholder="Nhập mật khẩu mới" />

                                        <asp:RequiredFieldValidator ID="rfvMatKhauMoiBaoMat"
                                            runat="server"
                                            ControlToValidate="txtMatKhauMoiBaoMat"
                                            ValidationGroup="DoiMatKhau"
                                            Display="Dynamic"
                                            CssClass="security-field-error"
                                            ErrorMessage="Vui lòng nhập mật khẩu mới." />
                                    </div>

                                    <div class="security-field security-field-full">
                                        <label for="<%= txtXacNhanMatKhauBaoMat.ClientID %>">
                                            Xác nhận mật khẩu mới *
                                        </label>

                                        <asp:TextBox ID="txtXacNhanMatKhauBaoMat"
                                            runat="server"
                                            ClientIDMode="Static"
                                            EnableViewState="false"
                                            TextMode="Password"
                                            CssClass="security-input"
                                            autocomplete="new-password"
                                            onkeydown="return xuLyEnterDoiMatKhau(event);"
                                            placeholder="Nhập lại mật khẩu mới" />

                                        <asp:RequiredFieldValidator ID="rfvXacNhanMatKhauBaoMat"
                                            runat="server"
                                            ControlToValidate="txtXacNhanMatKhauBaoMat"
                                            ValidationGroup="DoiMatKhau"
                                            Display="Dynamic"
                                            CssClass="security-field-error"
                                            ErrorMessage="Vui lòng xác nhận mật khẩu mới." />

                                        <asp:CompareValidator ID="cvXacNhanMatKhauBaoMat"
                                            runat="server"
                                            ControlToValidate="txtXacNhanMatKhauBaoMat"
                                            ControlToCompare="txtMatKhauMoiBaoMat"
                                            Operator="Equal"
                                            Type="String"
                                            ValidationGroup="DoiMatKhau"
                                            Display="Dynamic"
                                            CssClass="security-field-error"
                                            ErrorMessage="Xác nhận mật khẩu không trùng khớp." />
                                    </div>

                                </div>

                                <div class="security-form-actions">
                                    <button type="button"
                                            class="security-cancel-btn"
                                            onclick="huyFormDoiMatKhau()">
                                        Hủy
                                    </button>

                                    <asp:Button ID="btnDoiMatKhauBaoMat"
                                        runat="server"
                                        ClientIDMode="Static"
                                        Text="Cập nhật mật khẩu"
                                        CssClass="security-save-btn"
                                        OnClick="btnDoiMatKhauBaoMat_Click"
                                        ValidationGroup="DoiMatKhau"
                                        CausesValidation="true" />
                                </div>

                            </div>

                        </ContentTemplate>

                    </asp:UpdatePanel>

                </div>

            </asp:Panel>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
    <script>
        function xuLyEnterDoiMatKhau(event) {
            if (event.key !== "Enter") {
                return true;
            }

            event.preventDefault();

            var button = document.getElementById(
                "btnDoiMatKhauBaoMat"
            );

            if (button) {
                button.click();
            }

            return false;
        }

        function moFormDoiMatKhau() {
            const form = document.getElementById("formDoiMatKhau");

            if (form) {
                form.hidden = false;
                form.scrollIntoView({
                    behavior: "smooth",
                    block: "start"
                });
            }
        }

        function huyFormDoiMatKhau() {
            const ids = [
                "txtMatKhauCuBaoMat",
                "txtMatKhauMoiBaoMat",
                "txtXacNhanMatKhauBaoMat"
            ];

            ids.forEach(function (id) {
                const input = document.getElementById(id);

                if (input) {
                    input.value = "";
                }
            });

            const form = document.getElementById("formDoiMatKhau");

            if (form) {
                form.hidden = true;
            }

            const alertBox = document.getElementById("pnlThongBaoBaoMat");

            if (alertBox) {
                alertBox.style.display = "none";
            }
        }

        function moFormChinhSua() {
            const form = document.getElementById("formChinhSuaHoSo");

            if (form) {
                form.hidden = false;
                form.scrollIntoView({
                    behavior: "smooth",
                    block: "start"
                });
            }
        }

        function dongFormChinhSua() {
            const form = document.getElementById("formChinhSuaHoSo");

            if (form) {
                form.hidden = true;
            }
        }

        function dongFormSauKhiLuu() {
            const form = document.getElementById("formChinhSuaHoSo");

            if (form) {
                form.hidden = true;
            }
        }
    </script>

</asp:Content>
