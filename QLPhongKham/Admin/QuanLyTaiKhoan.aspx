<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyTaiKhoan.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyTaiKhoan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        /* ==============================
           ACCOUNT MANAGEMENT - MAIN
        ============================== */

        .account-page {
            padding: 28px;
            background: #f5f7fb;
            min-height: 100vh;
            color: #1e293b;
            font-family: 'Segoe UI', Arial, sans-serif;
        }

        .account-page * {
            box-sizing: border-box;
        }

        /* HEADER */

        .page-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 16px;
            margin-bottom: 28px;
        }

        .page-heading {
            display: flex;
            align-items: center;
            gap: 15px;
        }

        .page-icon {
            width: 55px;
            height: 55px;
            display: flex;
            justify-content: center;
            align-items: center;
            background: linear-gradient(135deg, #2563eb, #60a5fa);
            border-radius: 16px;
            color: white;
            font-size: 25px;
            box-shadow: 0 8px 20px rgba(37,99,235,.22);
        }

        .page-title {
            font-size: 25px;
            font-weight: 750;
            color: #172554;
            margin: 0 0 5px;
        }

        .page-subtitle {
            color: #8491a5;
            font-size: 13px;
            margin: 0;
        }

        .page-date {
            background: white;
            border: 1px solid #e8edf5;
            padding: 11px 16px;
            border-radius: 10px;
            color: #64748b;
            font-size: 13px;
        }

        /* STATISTICS */

        .stats-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
            margin-bottom: 24px;
        }

        .stat-card {
            background: white;
            border: 1px solid #edf1f7;
            border-radius: 15px;
            padding: 21px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            box-shadow: 0 3px 12px rgba(15,23,42,.025);
            transition: .25s ease;
        }

        .stat-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 10px 25px rgba(15,23,42,.07);
        }

        .stat-label {
            color: #8491a5;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 10px;
        }

        .stat-number {
            color: #172554;
            font-size: 29px;
            font-weight: 750;
            line-height: 1;
        }

        .stat-icon {
            width: 48px;
            height: 48px;
            border-radius: 13px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 21px;
        }

        .stat-blue {
            background: #eaf2ff;
            color: #2563eb;
        }

        .stat-green {
            background: #e7f8ef;
            color: #16a34a;
        }

        .stat-red {
            background: #fff0f0;
            color: #dc2626;
        }

        /* PANEL */

        .content-panel {
            background: white;
            border: 1px solid #edf1f7;
            border-radius: 15px;
            padding: 24px;
            margin-bottom: 22px;
            box-shadow: 0 3px 12px rgba(15,23,42,.025);
        }

        .panel-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            margin-bottom: 22px;
        }

        .panel-heading {
            display: flex;
            align-items: center;
            gap: 11px;
        }

        .panel-heading-icon {
            width: 38px;
            height: 38px;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #eff6ff;
            color: #2563eb;
            font-size: 17px;
        }

        .panel-title {
            font-size: 17px;
            font-weight: 700;
            color: #1e293b;
            margin: 0;
        }

        .panel-description {
            font-size: 12px;
            color: #94a3b8;
            margin-top: 4px;
        }

        /* FORM */

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 18px;
        }

        .form-group label {
            display: block;
            color: #475569;
            font-size: 13px;
            font-weight: 650;
            margin-bottom: 9px;
        }

        .required {
            color: #ef4444;
        }

        .input-wrapper {
            position: relative;
        }

        .input-icon {
            position: absolute;
            left: 13px;
            top: 50%;
            transform: translateY(-50%);
            color: #94a3b8;
            font-size: 15px;
            pointer-events: none;
        }

        .account-input {
            width: 100%;
            height: 44px;
            padding: 0 13px 0 39px;
            border: 1px solid #e2e8f0;
            border-radius: 9px;
            outline: none;
            background: #fbfcfe;
            color: #334155;
            font-size: 13px;
            transition: .2s;
        }

        .account-input:focus {
            border-color: #3b82f6;
            background: white;
            box-shadow: 0 0 0 3px rgba(59,130,246,.10);
        }

        .account-input::placeholder {
            color: #b0bac8;
        }

        .form-note {
            margin-top: 7px;
            color: #94a3b8;
            font-size: 11px;
        }

        .form-actions {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-top: 22px;
            padding-top: 19px;
            border-top: 1px solid #f1f5f9;
        }

        /* BUTTONS */

        .btn-account {
            height: 41px;
            padding: 0 18px;
            border: none;
            border-radius: 8px;
            font-size: 13px;
            font-weight: 650;
            cursor: pointer;
            transition: .2s ease;
        }

        .btn-add {
            color: white;
            background: linear-gradient(135deg, #2563eb, #3b82f6);
            box-shadow: 0 4px 10px rgba(37,99,235,.17);
        }

        .btn-add:hover {
            background: #1d4ed8;
            transform: translateY(-1px);
            box-shadow: 0 6px 14px rgba(37,99,235,.25);
        }

        .btn-search {
            color: white;
            background: #2563eb;
        }

        .btn-search:hover {
            background: #1d4ed8;
        }

        .btn-refresh {
            color: #475569;
            background: #f1f5f9;
            border: 1px solid #e2e8f0;
        }

        .btn-refresh:hover {
            background: #e2e8f0;
        }

        /* SEARCH */

        .search-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
            margin-bottom: 20px;
        }

        .search-box {
            display: flex;
            align-items: center;
            gap: 9px;
            flex-wrap: wrap;
            flex: 1;
        }

        .search-input-wrapper {
            position: relative;
            width: 310px;
            max-width: 100%;
        }

        .search-input {
            width: 100%;
            height: 42px;
            border: 1px solid #e2e8f0;
            border-radius: 9px;
            padding: 0 13px 0 38px;
            outline: none;
            background: #fbfcfe;
            font-size: 13px;
            color: #334155;
        }

        .search-input:focus {
            border-color: #3b82f6;
            box-shadow: 0 0 0 3px rgba(59,130,246,.08);
        }

        .search-icon {
            position: absolute;
            top: 50%;
            left: 13px;
            transform: translateY(-50%);
            color: #94a3b8;
        }

        .result-label {
            font-size: 12px;
            color: #94a3b8;
        }

        /* GRIDVIEW TABLE */

        .table-container {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #edf1f7;
            border-radius: 11px;
        }

        .account-table {
            width: 100%;
            min-width: 680px;
            border-collapse: collapse;
            font-size: 13px;
        }

        .account-table th {
            background: #f8fafc;
            color: #64748b;
            font-weight: 700;
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: .35px;
            padding: 16px 18px;
            text-align: left;
            border-bottom: 1px solid #edf1f7;
            white-space: nowrap;
        }

        .account-table td {
            padding: 16px 18px;
            border-bottom: 1px solid #f1f5f9;
            color: #475569;
            vertical-align: middle;
        }

        .account-table tr:last-child td {
            border-bottom: none;
        }

        .account-table tr:hover td {
            background: #f8fbff;
        }

        .account-table th:first-child,
        .account-table td:first-child {
            padding-left: 21px;
        }

        /* BADGES */

        .status-badge {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 6px 10px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            white-space: nowrap;
        }

        .status-active {
            background: #eafaf0;
            color: #15803d;
        }

        .status-locked {
            background: #fff0f0;
            color: #dc2626;
        }

        .role-admin {
            background: #f3e8ff;
            color: #7e22ce;
        }

        .role-doctor {
            background: #eaf2ff;
            color: #2563eb;
        }

        .role-patient {
            background: #e7f8ef;
            color: #15803d;
        }

        /* ACTION BUTTON */

        .btn-lock {
            padding: 7px 12px;
            border-radius: 7px;
            border: 1px solid #fecaca;
            color: #dc2626;
            background: #fff7f7;
            font-size: 11px;
            font-weight: 700;
            cursor: pointer;
            transition: .2s;
        }

        .btn-lock:hover {
            background: #fee2e2;
        }

        .btn-unlock {
            padding: 7px 12px;
            border-radius: 7px;
            border: 1px solid #bbf7d0;
            color: #15803d;
            background: #f0fdf4;
            font-size: 11px;
            font-weight: 700;
            cursor: pointer;
            transition: .2s;
        }

        .btn-unlock:hover {
            background: #dcfce7;
        }

        /* MESSAGE */

        .message {
            display: block;
            margin-top: 14px;
            font-size: 13px;
            font-weight: 600;
        }

        .table-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            padding-top: 16px;
            color: #94a3b8;
            font-size: 12px;
        }
        
        /* Tabs phân loại tài khoản */
        .account-tabs {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-bottom: 24px;
            padding: 8px;
            background: #ffffff;
            border: 1px solid #edf1f7;
            border-radius: 14px;
        }

        .account-tab {
            flex: 1;
            min-width: 130px;
            padding: 13px 18px;
            border: none;
            border-radius: 10px;
            background: transparent;
            color: #64748b;
            font-size: 14px;
            font-weight: 650;
            cursor: pointer;
            transition: all .2s ease;
        }

        .account-tab:hover {
            background: #eff6ff;
            color: #2563eb;
        }

        .account-tab.active {
            background: #2563eb;
            color: #ffffff;
            box-shadow: 0 4px 12px rgba(37,99,235,.18);
        }
        
        /* Dropdown cấp tài khoản bác sĩ */
        .doctor-select-panel {
            margin-bottom: 20px;
            padding: 20px;
            background: #f8fbff;
            border: 1px solid #dbeafe;
            border-radius: 12px;
        }

        .doctor-select-panel .form-group {
            max-width: 550px;
        }

        .doctor-select-panel .account-input {
            padding-left: 14px;
            cursor: pointer;
        }

        @media (max-width: 650px) {
            .doctor-select-panel {
                padding: 15px;
            }
        }


        @media (max-width: 650px) {
            .account-tabs {
                gap: 6px;
                padding: 6px;
            }

            .account-tab {
                min-width: 0;
                padding: 12px 8px;
                font-size: 12px;
            }
        }


        /* RESPONSIVE */

        @media (max-width: 1000px) {
            .stats-grid {
                grid-template-columns: repeat(2, 1fr);
            }

            .form-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 650px) {
            .account-page {
                padding: 15px;
            }

            .stats-grid,
            .form-grid {
                grid-template-columns: 1fr;
            }

            .content-panel {
                padding: 17px;
            }

            .page-title {
                font-size: 21px;
            }

            .search-input-wrapper {
                width: 100%;
            }

            .search-box {
                width: 100%;
            }
        }
        
        .btn-edit {
            padding: 7px 14px;
            border-radius: 7px;
            border: 1px solid #bfdbfe;
            background: #eff6ff;
            color: #2563eb;
            font-size: 11px;
            font-weight: 700;
            cursor: pointer;
            margin-right: 6px;
        }

        .btn-edit:hover {
            background: #dbeafe;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="account-page">

        <!-- PAGE HEADER -->

        <div class="page-header">

            <div class="page-heading">

                <div class="page-icon">♙</div>

                <div>
                    <h1 class="page-title">Quản lý tài khoản</h1>
                    <p class="page-subtitle">
                        Quản lý người dùng, phân quyền và trạng thái tài khoản hệ thống.
                    </p>
                </div>

            </div>

            <div class="page-date">
                <span>✦</span>
                Hệ thống quản lý phòng khám
            </div>

        </div>


        <!-- STATISTICS -->
        
        <!-- Tabs phân loại tài khoản -->
        <div class="account-tabs">

            <asp:Button
                ID="btnTabAdmin"
                runat="server"
                Text="Quản trị viên"
                CssClass="account-tab"
                CausesValidation="false"
                OnClick="btnTabAdmin_Click" />

            <asp:Button
                ID="btnTabBacSi"
                runat="server"
                Text="Bác sĩ"
                CssClass="account-tab"
                CausesValidation="false"
                OnClick="btnTabBacSi_Click" />

            <asp:Button
                ID="btnTabBenhNhan"
                runat="server"
                Text="Bệnh nhân"
                CssClass="account-tab"
                CausesValidation="false"
                OnClick="btnTabBenhNhan_Click" />

        </div>


        <div class="stats-grid">

            <div class="stat-card">

                <div>
                    <div class="stat-label">Tổng tài khoản</div>
                    <div class="stat-number">
                        <asp:Label ID="lblTongTaiKhoan" runat="server" Text="0" />
                    </div>
                </div>

                <div class="stat-icon stat-blue">♙</div>

            </div>


            <div class="stat-card">

                <div>
                    <div class="stat-label">Đang hoạt động</div>
                    <div class="stat-number">
                        <asp:Label ID="lblDangHoatDong" runat="server" Text="0" />
                    </div>
                </div>

                <div class="stat-icon stat-green">✓</div>

            </div>


            <div class="stat-card">

                <div>
                    <div class="stat-label">Đã khóa</div>
                    <div class="stat-number">
                        <asp:Label ID="lblDaKhoa" runat="server" Text="0" />
                    </div>
                </div>

                <div class="stat-icon stat-red">⊘</div>

            </div>

        </div>


        <!-- ADD ACCOUNT -->

        <asp:Panel
            ID="pnlTaoTaiKhoan"
            runat="server"
            CssClass="content-panel">

            <div class="panel-header">

                <div class="panel-heading">

                    <div class="panel-heading-icon">＋</div>

                    <div>
                        <h3 class="panel-title">Tạo tài khoản mới</h3>
                        <div class="panel-description">
                            Thêm tài khoản truy cập vào hệ thống phòng khám.
                        </div>
                    </div>

                </div>

            </div>
            
            <!-- Chọn bác sĩ khi cấp tài khoản -->
            <asp:Panel
                ID="pnlChonBacSi"
                runat="server"
                Visible="false"
                CssClass="doctor-select-panel">

                <div class="form-group">
                    <label>
                        Chọn bác sĩ cần cấp tài khoản
                        <span class="required">*</span>
                    </label>

                    <asp:DropDownList
                        ID="ddlBacSi"
                        runat="server"
                        CssClass="account-input">
                    </asp:DropDownList>

                    <div class="form-note">
                        Chỉ hiển thị bác sĩ chưa được cấp tài khoản.
                    </div>
                </div>

            </asp:Panel>

            <asp:Panel
                ID="pnlChonBenhNhan"
                runat="server"
                Visible="false"
                CssClass="doctor-select-panel">

                <div class="form-group">
                    <label>
                        Chọn bệnh nhân cần cấp tài khoản
                        <span class="required">*</span>
                    </label>

                    <asp:DropDownList
                        ID="ddlBenhNhan"
                        runat="server"
                        CssClass="account-input">
                    </asp:DropDownList>

                    <div class="form-note">
                        Chỉ hiển thị bệnh nhân có hồ sơ chưa liên kết tài khoản.
                    </div>
                </div>

            </asp:Panel>

            <div class="form-grid">

                <div class="form-group">

                    <label>
                        Tên đăng nhập <span class="required">*</span>
                    </label>

                    <div class="input-wrapper">

                        <span class="input-icon">♙</span>

                        <asp:TextBox ID="txtTenDangNhap"
                            runat="server"
                            CssClass="account-input"
                            MaxLength="50"
                            placeholder="Nhập tên đăng nhập">
                        </asp:TextBox>

                    </div>

                </div>


                <div class="form-group">

                    <label>
                        Mật khẩu <span class="required">*</span>
                    </label>

                    <div class="input-wrapper">

                        <span class="input-icon">♙</span>

                        <asp:TextBox ID="txtMatKhau"
                            runat="server"
                            TextMode="Password"
                            CssClass="account-input"
                            placeholder="Nhập mật khẩu">
                        </asp:TextBox>

                    </div>

                    <div class="form-note">
                        Mật khẩu phải có ít nhất 8 ký tự.
                    </div>

                </div>


                

            </div>


            <div class="form-actions">

                <asp:Button ID="btnThem"
                    runat="server"
                    Text="＋  Tạo tài khoản"
                    CssClass="btn-account btn-add"
                    OnClick="btnThem_Click" />

            </div>

            <asp:Label ID="lblThongBaoThem"
                runat="server"
                CssClass="message">
            </asp:Label>

        </asp:Panel>
        
        <!-- FORM SỬA TÀI KHOẢN -->
        <asp:Panel ID="pnlSuaTaiKhoan"
            runat="server"
            Visible="false"
            CssClass="content-panel">

            <div class="panel-header">
                <div class="panel-heading">
                    <div class="panel-heading-icon">✎</div>
                    <div>
                        <h3 class="panel-title">Chỉnh sửa tài khoản</h3>
                        <div class="panel-description">
                            Cập nhật thông tin đăng nhập của tài khoản.
                        </div>
                    </div>
                </div>
            </div>

            <asp:HiddenField ID="hfMaTaiKhoanSua" runat="server" />

            <div class="form-grid">

                <div class="form-group">
                    <label>Tên đăng nhập mới</label>
                    <asp:TextBox ID="txtTenDangNhapSua"
                        runat="server"
                        CssClass="account-input"
                        MaxLength="50" />
                </div>

                <div class="form-group">
                    <label>Mật khẩu mới (để trống nếu không đổi)</label>
                    <asp:TextBox ID="txtMatKhauSua"
                        runat="server"
                        TextMode="Password"
                        CssClass="account-input" />
                </div>

            </div>

            <div class="form-actions">
                <asp:Button ID="btnLuuSua"
                    runat="server"
                    Text="Lưu thay đổi"
                    CssClass="btn-account btn-add"
                    CausesValidation="false"
                    OnClick="btnLuuSua_Click" />

                <asp:Button ID="btnHuySua"
                    runat="server"
                    Text="Hủy"
                    CssClass="btn-account btn-refresh"
                    CausesValidation="false"
                    OnClick="btnHuySua_Click" />
            </div>

            <asp:Label ID="lblThongBaoSua"
                runat="server"
                CssClass="message" />

        </asp:Panel>


        <!-- ACCOUNT LIST -->

        <div class="content-panel">

            <div class="panel-header">

                <div class="panel-heading">

                    <div class="panel-heading-icon">▤</div>

                    <div>
                        <h3 class="panel-title">Danh sách tài khoản</h3>
                        <div class="panel-description">
                            Theo dõi và quản lý các tài khoản đang có trong hệ thống.
                        </div>
                    </div>

                </div>

            </div>


            <!-- SEARCH -->

            <div class="search-toolbar">

                <div class="search-box">

                    <div class="search-input-wrapper">

                        <span class="search-icon">⌕</span>

                        <asp:TextBox ID="txtTimKiem"
                            runat="server"
                            CssClass="search-input"
                            placeholder="Tìm theo tên đăng nhập...">
                        </asp:TextBox>

                    </div>


                    <asp:Button ID="btnTimKiem"
                        runat="server"
                        Text="Tìm kiếm"
                        CssClass="btn-account btn-search"
                        OnClick="btnTimKiem_Click" />


                    <asp:Button ID="btnLamMoi"
                        runat="server"
                        Text="↻ Làm mới"
                        CssClass="btn-account btn-refresh"
                        OnClick="btnLamMoi_Click" />

                </div>

                <div class="result-label">
                    Dữ liệu tài khoản hệ thống
                </div>

            </div>


            <!-- TABLE -->

            <div class="table-container">

                <asp:GridView ID="gvTaiKhoan"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="account-table"
                    GridLines="None"
                    DataKeyNames="MaTaiKhoan"
                    EmptyDataText="Không tìm thấy tài khoản nào."
                    OnRowCommand="gvTaiKhoan_RowCommand">

                    <Columns>

                        <asp:BoundField
                            DataField="MaTaiKhoan"
                            HeaderText="Mã tài khoản" />


                        <asp:BoundField
                            DataField="TenDangNhap"
                            HeaderText="Tên đăng nhập" />


                        <asp:TemplateField HeaderText="Vai trò">

                            <ItemTemplate>

                                <asp:Label ID="lblVaiTro"
                                    runat="server"
                                    Text='<%# Eval("VaiTro").ToString() == "Admin" ? "Quản trị viên" : (Eval("VaiTro").ToString() == "BacSi" ? "Bác sĩ" : "Bệnh nhân") %>'
                                    CssClass='<%# Eval("VaiTro").ToString() == "Admin" ? "status-badge role-admin" : (Eval("VaiTro").ToString() == "BacSi" ? "status-badge role-doctor" : "status-badge role-patient") %>'>
                                </asp:Label>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Trạng thái">

                            <ItemTemplate>

                                <asp:Label ID="lblTrangThai"
                                    runat="server"
                                    Text='<%# Convert.ToBoolean(Eval("TrangThai")) ? "● Hoạt động" : "● Đã khóa" %>'
                                    CssClass='<%# Convert.ToBoolean(Eval("TrangThai")) ? "status-badge status-active" : "status-badge status-locked" %>'>
                                </asp:Label>

                            </ItemTemplate>

                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Thao tác">

                            <ItemTemplate>

                                <asp:Button ID="btnTrangThai"
                                    runat="server"
                                    Text='<%# Convert.ToBoolean(Eval("TrangThai")) ? "Khóa tài khoản" : "Mở khóa" %>'
                                    CommandName="DoiTrangThai"
                                    CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                    CssClass='<%# Convert.ToBoolean(Eval("TrangThai")) ? "btn-lock" : "btn-unlock" %>'
                                    OnClientClick="return confirm('Bạn có chắc chắn muốn thay đổi trạng thái tài khoản này?');" />

                                
                                <asp:Button ID="btnXoa"
                                    runat="server"
                                    Text="Xóa"
                                    CommandName="XoaTaiKhoan"
                                    CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                    CssClass="btn-lock"
                                    Visible='<%# Eval("VaiTro").ToString() != "Admin" %>'
                                    OnClientClick="return confirm('Bạn có chắc chắn muốn xóa vĩnh viễn tài khoản này không?');" />

                                
                                <asp:Button ID="btnSua"
                                    runat="server"
                                    Text="Sửa"
                                    CommandName="SuaTaiKhoan"
                                    CommandArgument='<%# Eval("MaTaiKhoan") %>'
                                    CssClass="btn-edit"
                                    Visible='<%# Eval("VaiTro").ToString() != "Admin" %>'
                                    CausesValidation="false" />

                            </ItemTemplate>

                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>


            <div class="table-footer">

                <span>
                    Thông tin tài khoản được quản lý tập trung.
                </span>

                <span>
                    QLPhongKham · Admin
                </span>

            </div>


            <asp:Label ID="lblThongBaoDanhSach"
                runat="server"
                CssClass="message">
            </asp:Label>

        </div>

    </div>
</asp:Content>
