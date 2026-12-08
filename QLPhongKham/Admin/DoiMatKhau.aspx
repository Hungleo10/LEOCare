<%@ Page Title="Đổi mật khẩu"
    Language="C#"
    MasterPageFile="~/Admin/SiteAdmin.Master"
    AutoEventWireup="true"
    CodeBehind="DoiMatKhau.aspx.cs"
    Inherits="QLPhongKham.Admin.DoiMatKhau" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .admin-password-page {
            width: 100%;
            max-width: 760px;
            margin: 0 auto;
        }

        .admin-password-page * {
            box-sizing: border-box;
        }

        .admin-password-card {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 16px;
            padding: 28px;
            box-shadow: 0 8px 30px rgba(15, 45, 65, 0.06);
        }

        .admin-password-header {
            display: flex;
            align-items: flex-start;
            gap: 14px;
            padding-bottom: 22px;
            margin-bottom: 22px;
            border-bottom: 1px solid #edf1f5;
        }

        .admin-password-icon {
            width: 48px;
            height: 48px;
            flex-shrink: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e0f2fe;
            color: #0284c7;
            border-radius: 12px;
            font-size: 20px;
        }

        .admin-password-header h2 {
            margin: 0 0 8px;
            color: #173b50;
            font-size: 20px;
        }

        .admin-password-header p {
            margin: 0;
            color: #64748b;
            font-size: 13px;
            line-height: 1.6;
        }

        .admin-password-info {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 15px;
            padding: 14px 16px;
            margin-bottom: 12px;
            background: #f8fafc;
            border: 1px solid #eef2f7;
            border-radius: 10px;
        }

        .admin-password-info span {
            color: #64748b;
            font-size: 13px;
        }

        .admin-password-info strong {
            color: #1e293b;
            font-size: 14px;
            overflow-wrap: anywhere;
            text-align: right;
        }

        .admin-password-mask {
            letter-spacing: 2px;
        }

        .admin-password-field {
            margin-top: 18px;
        }

        .admin-password-field label {
            display: block;
            color: #334155;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 9px;
        }

        .admin-password-field label span {
            color: #dc2626;
        }

        .admin-password-input {
            display: block;
            width: 100%;
            height: 46px;
            padding: 11px 14px;
            border: 1px solid #dce5eb;
            border-radius: 9px;
            background: #ffffff;
            color: #173b50;
            font: inherit;
            font-size: 14px;
            outline: none;
            transition: border-color 0.2s, box-shadow 0.2s;
        }

        .admin-password-input:focus {
            border-color: #0284c7;
            box-shadow: 0 0 0 3px rgba(2, 132, 199, 0.1);
        }

        .admin-password-error {
            display: block;
            color: #be123c;
            font-size: 12px;
            margin-top: 7px;
        }

        .admin-password-alert {
            display: block;
            padding: 13px 15px;
            margin-bottom: 18px;
            border-radius: 9px;
            font-size: 13px;
            line-height: 1.7;
            border: 1px solid #fecdd3;
            background: #fff1f2;
            color: #be123c;
        }

        .admin-password-alert-border-success {
            border-color: #bbf7d0;
            background: #f0fdf4;
            color: #15803d;
        }

        .admin-password-actions {
            display: flex;
            align-items: center;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 12px;
            padding-top: 22px;
            margin-top: 24px;
            border-top: 1px solid #edf1f5;
        }

        .admin-password-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            min-height: 44px;
            padding: 11px 20px;
            border: 1px solid transparent;
            border-radius: 9px;
            font: inherit;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.2s;
        }

        .admin-password-btn-primary {
            background: #0284c7;
            color: #ffffff;
        }

        .admin-password-btn-primary:hover {
            background: #0369a1;
        }

        .admin-password-btn-secondary {
            background: #ffffff;
            border-color: #dce5eb;
            color: #64748b;
        }

        .admin-password-btn-secondary:hover {
            background: #f1f5f9;
            color: #334155;
        }

        .admin-password-hint {
            display: flex;
            align-items: flex-start;
            gap: 9px;
            margin: 18px 0 0;
            padding: 13px 15px;
            border-radius: 9px;
            background: #f0f9ff;
            border: 1px solid #e0f2fe;
            color: #0369a1;
            font-size: 12px;
            line-height: 1.7;
        }

        .admin-password-hint i {
            flex-shrink: 0;
            margin-top: 3px;
        }

        @media (max-width: 600px) {
            .admin-password-card {
                padding: 20px;
            }

            .admin-password-header {
                flex-direction: column;
            }

            .admin-password-info {
                align-items: flex-start;
                flex-direction: column;
                gap: 5px;
            }

            .admin-password-info strong {
                text-align: left;
            }

            .admin-password-actions {
                flex-direction: column-reverse;
            }

            .admin-password-actions .admin-password-btn {
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="admin-password-page">
        <div class="admin-password-card">

            <div class="admin-password-header">
                <div class="admin-password-icon">
                    <i class="fa-solid fa-key"></i>
                </div>
                <div>
                    <h2>Đổi mật khẩu</h2>
                    <p>Cập nhật mật khẩu để bảo vệ tài khoản quản trị LEOCare.</p>
                </div>
            </div>

            <div class="admin-password-info">
                <span>Tên đăng nhập</span>
                <strong>
                    <asp:Label ID="lblTenDangNhap"
                        runat="server"
                        EnableViewState="false" />
                </strong>
            </div>

            <div class="admin-password-info">
                <span>Mật khẩu</span>
                <strong class="admin-password-mask">••••••••</strong>
            </div>

            <asp:UpdatePanel ID="upDoiMatKhau"
                runat="server"
                UpdateMode="Conditional"
                ChildrenAsTriggers="true">

                <ContentTemplate>

                    <asp:Panel ID="pnlThongBao"
                        runat="server"
                        Visible="false"
                        CssClass="admin-password-alert"
                        ClientIDMode="Static">

                        <asp:Label ID="lblThongBao"
                            runat="server"
                            EnableViewState="false" />

                    </asp:Panel>

                    <div class="admin-password-field">
                        <label for="<%= txtMatKhauCu.ClientID %>">
                            Mật khẩu hiện tại <span>*</span>
                        </label>

                        <asp:TextBox ID="txtMatKhauCu"
                            runat="server"
                            ClientIDMode="Static"
                            EnableViewState="false"
                            TextMode="Password"
                            CssClass="admin-password-input"
                            autocomplete="current-password"
                            placeholder="Nhập mật khẩu hiện tại" />

                        <asp:RequiredFieldValidator ID="rfvMatKhauCu"
                            runat="server"
                            ControlToValidate="txtMatKhauCu"
                            ValidationGroup="DoiMatKhau"
                            Display="Dynamic"
                            CssClass="admin-password-error"
                            ErrorMessage="Vui lòng nhập mật khẩu hiện tại." />
                    </div>

                    <div class="admin-password-field">
                        <label for="<%= txtMatKhauMoi.ClientID %>">
                            Mật khẩu mới <span>*</span>
                        </label>

                        <asp:TextBox ID="txtMatKhauMoi"
                            runat="server"
                            ClientIDMode="Static"
                            EnableViewState="false"
                            TextMode="Password"
                            CssClass="admin-password-input"
                            autocomplete="new-password"
                            placeholder="Nhập mật khẩu mới" />

                        <asp:RequiredFieldValidator ID="rfvMatKhauMoi"
                            runat="server"
                            ControlToValidate="txtMatKhauMoi"
                            ValidationGroup="DoiMatKhau"
                            Display="Dynamic"
                            CssClass="admin-password-error"
                            ErrorMessage="Vui lòng nhập mật khẩu mới." />
                    </div>

                    <div class="admin-password-field">
                        <label for="<%= txtXacNhanMatKhau.ClientID %>">
                            Xác nhận mật khẩu mới <span>*</span>
                        </label>

                        <asp:TextBox ID="txtXacNhanMatKhau"
                            runat="server"
                            ClientIDMode="Static"
                            EnableViewState="false"
                            TextMode="Password"
                            CssClass="admin-password-input"
                            autocomplete="new-password"
                            placeholder="Nhập lại mật khẩu mới" />

                        <asp:RequiredFieldValidator ID="rfvXacNhanMatKhau"
                            runat="server"
                            ControlToValidate="txtXacNhanMatKhau"
                            ValidationGroup="DoiMatKhau"
                            Display="Dynamic"
                            CssClass="admin-password-error"
                            ErrorMessage="Vui lòng xác nhận mật khẩu mới." />

                        <asp:CompareValidator ID="cvXacNhanMatKhau"
                            runat="server"
                            ControlToValidate="txtXacNhanMatKhau"
                            ControlToCompare="txtMatKhauMoi"
                            Operator="Equal"
                            Type="String"
                            ValidationGroup="DoiMatKhau"
                            Display="Dynamic"
                            CssClass="admin-password-error"
                            ErrorMessage="Xác nhận mật khẩu không trùng khớp." />
                    </div>

                    <div class="admin-password-actions">
                        <button type="button"
                            class="admin-password-btn admin-password-btn-secondary"
                            onclick="resetAdminPasswordForm();">
                            Hủy
                        </button>

                        <asp:Button ID="btnDoiMatKhau"
                            runat="server"
                            Text="Cập nhật mật khẩu"
                            CssClass="admin-password-btn admin-password-btn-primary"
                            OnClick="btnDoiMatKhau_Click"
                            ValidationGroup="DoiMatKhau"
                            CausesValidation="true" />
                    </div>

                </ContentTemplate>

            </asp:UpdatePanel>

            <p class="admin-password-hint">
                <i class="fa-solid fa-circle-info"></i>
                <span>
                    Mật khẩu mới phải từ 8 đến 128 ký tự.
                    Với tài khoản Admin, nên dùng ít nhất 12 ký tự.
                </span>
            </p>

        </div>
    </div>

    <script type="text/javascript">
        function resetAdminPasswordForm() {
            var ids = [
                "txtMatKhauCu",
                "txtMatKhauMoi",
                "txtXacNhanMatKhau"
            ];

            for (var i = 0; i < ids.length; i++) {
                var input = document.getElementById(ids[i]);

                if (input) {
                    input.value = "";
                }
            }

            var alertBox = document.getElementById("pnlThongBao");

            if (alertBox) {
                alertBox.style.display = "none";
            }
        }
    </script>
</asp:Content>
