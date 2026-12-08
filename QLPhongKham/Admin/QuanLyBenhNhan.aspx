<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyBenhNhan.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyBenhNhan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .bn-page {
            padding: 24px;
            background: #f4f7fb;
            min-height: 100vh;
            color: #233044;
            font-family: Arial, sans-serif;
        }

        .bn-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 24px;
        }

        .bn-title {
            margin: 0 0 8px;
            font-size: 27px;
            font-weight: 700;
            color: #153b65;
        }

        .bn-subtitle {
            margin: 0;
            color: #718096;
            font-size: 14px;
        }

        .bn-badge {
            background: #dff7ed;
            color: #087f5b;
            padding: 9px 14px;
            border-radius: 20px;
            font-size: 13px;
            font-weight: 600;
        }

        .bn-stats {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 18px;
            margin-bottom: 24px;
        }

        .bn-stat {
            background: #fff;
            border: 1px solid #e6edf5;
            border-radius: 15px;
            padding: 22px;
            box-shadow: 0 4px 15px rgba(31, 55, 85, .04);
        }

        .bn-stat-label {
            color: #718096;
            font-size: 14px;
            margin-bottom: 12px;
        }

        .bn-stat-value {
            display: block;
            color: #153b65;
            font-size: 30px;
            font-weight: 700;
        }

        .bn-card {
            background: #fff;
            border: 1px solid #e6edf5;
            border-radius: 15px;
            padding: 24px;
            margin-bottom: 22px;
            box-shadow: 0 4px 15px rgba(31, 55, 85, .04);
        }

        .bn-section-title {
            font-size: 19px;
            font-weight: 700;
            color: #153b65;
            margin: 0 0 7px;
        }

        .bn-section-desc {
            color: #718096;
            font-size: 13px;
            margin: 0 0 22px;
        }

        .bn-form-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 18px;
        }

        .bn-field label {
            display: block;
            font-size: 13px;
            font-weight: 600;
            color: #475569;
            margin-bottom: 8px;
        }

        .bn-input {
            box-sizing: border-box;
            width: 100%;
            min-height: 42px;
            border: 1px solid #d9e2ec;
            border-radius: 8px;
            padding: 10px 12px;
            background: #fff;
            color: #233044;
            font-size: 14px;
        }

        .bn-input:focus {
            outline: none;
            border-color: #2485d0;
            box-shadow: 0 0 0 3px rgba(36, 133, 208, .12);
        }

        .bn-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 22px;
        }

        .bn-btn {
            display: inline-block;
            border: none;
            border-radius: 8px;
            padding: 11px 17px;
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
        }

        .bn-primary {
            background: #1769aa;
            color: #fff;
        }

        .bn-primary:hover {
            background: #12558b;
        }

        .bn-success {
            background: #087f5b;
            color: #fff;
        }

        .bn-light {
            background: #edf2f7;
            color: #334155;
        }

        .bn-search-row {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 14px;
            margin-bottom: 20px;
        }

        .bn-search-box {
            display: flex;
            gap: 8px;
            flex: 1;
            max-width: 520px;
        }

        .bn-search-box .bn-input {
            flex: 1;
            min-width: 0;
        }

        .bn-table-wrap {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #e6edf5;
            border-radius: 10px;
        }

        .bn-table {
            width: 100%;
            min-width: 900px;
            border-collapse: collapse;
            font-size: 13px;
        }

        .bn-table th {
            background: #f0f6fc;
            color: #38516d;
            padding: 14px 12px;
            text-align: left;
            white-space: nowrap;
            border-bottom: 1px solid #e1eaf3;
        }

        .bn-table td {
            padding: 13px 12px;
            border-bottom: 1px solid #edf1f5;
            color: #475569;
            vertical-align: middle;
        }

        .bn-table tr:last-child td {
            border-bottom: none;
        }

        .bn-table tr:hover td {
            background: #f8fbff;
        }

        .bn-table a {
            text-decoration: none;
            font-weight: 600;
        }

        .bn-select-link {
            color: #1769aa;
        }

        .bn-delete-link {
            color: #d64545;
        }

        .bn-message {
            display: block;
            margin-bottom: 16px;
            padding: 12px 15px;
            background: #e8f7ef;
            color: #087f5b;
            border-radius: 8px;
            font-size: 14px;
        }

        .bn-pager {
            margin-top: 18px;
            text-align: right;
        }

        .bn-pager table {
            margin-left: auto;
        }

        .bn-pager a, .bn-pager span {
            display: inline-block;
            padding: 8px 12px;
            margin: 3px;
            border-radius: 7px;
            text-decoration: none;
            font-size: 13px;
        }

        .bn-pager a {
            background: #edf2f7;
            color: #334155;
        }

        .bn-pager span {
            background: #1769aa;
            color: #fff;
        }

        .bn-empty {
            padding: 22px;
            text-align: center;
            color: #718096;
        }

        .bn-footer {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            margin-top: 18px;
            color: #718096;
            font-size: 13px;
        }

        .bn-page-size {
            width: auto;
            min-width: 75px;
            margin-left: 5px;
        }

        @media (max-width: 900px) {
            .bn-stats {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .bn-form-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 600px) {
            .bn-page {
                padding: 14px;
            }

            .bn-title {
                font-size: 22px;
            }

            .bn-stats {
                grid-template-columns: 1fr;
                gap: 12px;
            }

            .bn-stat, .bn-card {
                padding: 17px;
            }

            .bn-form-grid {
                grid-template-columns: 1fr;
            }

            .bn-search-box {
                max-width: none;
                width: 100%;
            }

            .bn-search-box .bn-btn {
                padding: 10px;
            }
        }
    </style>

    <!-- Thêm dòng ScriptManager này để khắc phục lỗi thiếu ScriptManager cho UpdatePanel -->
    

    <div class="bn-page">

        <div class="bn-header">
            <div>
                <h1 class="bn-title">Quản lý bệnh nhân</h1>
                <p class="bn-subtitle">
                    Quản lý hồ sơ và thông tin bệnh nhân của phòng khám.
                </p>
            </div>

            <span class="bn-badge">● Hệ thống quản lý</span>
        </div>

        <asp:UpdatePanel ID="upBenhNhan" runat="server"
            UpdateMode="Conditional" ChildrenAsTriggers="true">
            <ContentTemplate>

                <asp:Label ID="lblThongBao" runat="server"
                    CssClass="bn-message" Visible="false"></asp:Label>

                <div class="bn-stats">
                    <div class="bn-stat">
                        <div class="bn-stat-label">Tổng số bệnh nhân</div>
                        <asp:Label ID="lblTongBenhNhan" runat="server"
                            CssClass="bn-stat-value" Text="0"></asp:Label>
                    </div>

                    <div class="bn-stat">
                        <div class="bn-stat-label">Kết quả tìm kiếm</div>
                        <asp:Label ID="lblKetQua" runat="server"
                            CssClass="bn-stat-value" Text="0"></asp:Label>
                    </div>

                    <div class="bn-stat">
                        <div class="bn-stat-label">Số bản ghi mỗi trang</div>
                        <asp:Label ID="lblSoBanGhi" runat="server"
                            CssClass="bn-stat-value" Text="10"></asp:Label>
                    </div>
                </div>

                <div class="bn-card">
                    <h2 class="bn-section-title">Thông tin bệnh nhân</h2>
                    <p class="bn-section-desc">
                        Nhập thông tin bên dưới để thêm mới hoặc cập nhật hồ sơ.
                    </p>

                    <asp:HiddenField ID="hfMaBenhNhan" runat="server" />

                    <div class="bn-form-grid">
                        <div class="bn-field">
                            <label>Họ và tên *</label>
                            <asp:TextBox ID="txtHoTen" runat="server"
                                CssClass="bn-input" MaxLength="100"
                                placeholder="Nhập họ và tên"></asp:TextBox>
                        </div>

                        <div class="bn-field">
                            <label>Ngày sinh</label>
                            <asp:TextBox ID="txtNgaySinh" runat="server"
                                CssClass="bn-input" TextMode="Date"></asp:TextBox>
                        </div>

                        <div class="bn-field">
                            <label>Giới tính</label>
                            <asp:DropDownList ID="ddlGioiTinh" runat="server"
                                CssClass="bn-input">
                                <asp:ListItem Text="-- Chọn giới tính --" Value=""></asp:ListItem>
                                <asp:ListItem Text="Nam" Value="Nam"></asp:ListItem>
                                <asp:ListItem Text="Nữ" Value="Nữ"></asp:ListItem>
                                <asp:ListItem Text="Khác" Value="Khác"></asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="bn-field">
                            <label>Số điện thoại</label>
                            <asp:TextBox ID="txtSoDienThoai" runat="server"
                                CssClass="bn-input" MaxLength="15"
                                placeholder="Nhập số điện thoại"></asp:TextBox>
                        </div>

                        <div class="bn-field">
                            <label>Email</label>
                            <asp:TextBox ID="txtEmail" runat="server"
                                CssClass="bn-input" TextMode="Email"
                                MaxLength="100" placeholder="demo@example.com"></asp:TextBox>
                        </div>

                        <div class="bn-field">
                            <label>Địa chỉ</label>
                            <asp:TextBox ID="txtDiaChi" runat="server"
                                CssClass="bn-input" MaxLength="200"
                                placeholder="Nhập địa chỉ"></asp:TextBox>
                        </div>
                    </div>

                    <div class="bn-actions">
                        <asp:Button ID="btnThem" runat="server"
                            Text="＋ Thêm bệnh nhân"
                            CssClass="bn-btn bn-primary"
                            OnClick="btnThem_Click" />

                        <asp:Button ID="btnCapNhat" runat="server"
                            Text="Lưu cập nhật"
                            CssClass="bn-btn bn-success"
                            OnClick="btnCapNhat_Click" />

                        <asp:Button ID="btnLamMoi" runat="server"
                            Text="Làm mới biểu mẫu"
                            CssClass="bn-btn bn-light"
                            CausesValidation="false"
                            OnClick="btnLamMoi_Click" />
                    </div>
                </div>

                <div class="bn-card">
                    <h2 class="bn-section-title">Danh sách bệnh nhân</h2>
                    <p class="bn-section-desc">
                        Tìm kiếm, xem hồ sơ và thao tác với từng bệnh nhân.
                    </p>

                    <div class="bn-search-row">
                        <div class="bn-search-box">
                            <asp:TextBox ID="txtTimKiem" runat="server"
                                CssClass="bn-input"
                                placeholder="Tìm theo mã, họ tên, điện thoại, email..."
                                AutoPostBack="true"
                                OnTextChanged="txtTimKiem_TextChanged"></asp:TextBox>

                            <asp:Button ID="btnTimKiem" runat="server"
                                Text="Tìm kiếm"
                                CssClass="bn-btn bn-primary"
                                CausesValidation="false"
                                OnClick="btnTimKiem_Click" />
                        </div>

                        <div>
                            <label for="<%= ddlSoDong.ClientID %>">Hiển thị:</label>
                            <asp:DropDownList ID="ddlSoDong" runat="server"
                                CssClass="bn-input bn-page-size"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlSoDong_SelectedIndexChanged">
                                <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                <asp:ListItem Text="10" Value="10" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="20" Value="20"></asp:ListItem>
                                <asp:ListItem Text="50" Value="50"></asp:ListItem>
                            </asp:DropDownList>
                            <span> dòng</span>
                        </div>
                    </div>

                    <div class="bn-table-wrap">
                        <asp:GridView ID="gvBenhNhan" runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="MaBenhNhan"
                            CssClass="bn-table"
                            GridLines="None"
                            AllowPaging="True"
                            PageSize="10"
                            OnPageIndexChanging="gvBenhNhan_PageIndexChanging"
                            OnSelectedIndexChanged="gvBenhNhan_SelectedIndexChanged"
                            OnRowDeleting="gvBenhNhan_RowDeleting"
                            EmptyDataText="Không tìm thấy bệnh nhân phù hợp."
                            EmptyDataRowStyle-CssClass="bn-empty"
                            PagerStyle-CssClass="bn-pager">

                            <Columns>
                                <asp:BoundField DataField="MaBenhNhan"
                                    HeaderText="Mã BN" />

                                <asp:BoundField DataField="HoTen"
                                    HeaderText="Họ và tên" />

                                <asp:BoundField DataField="NgaySinh"
                                    HeaderText="Ngày sinh"
                                    DataFormatString="{0:dd/MM/yyyy}"
                                    NullDisplayText="—" />

                                <asp:BoundField DataField="GioiTinh"
                                    HeaderText="Giới tính" />

                                <asp:BoundField DataField="SoDienThoai"
                                    HeaderText="Số điện thoại" />

                                <asp:BoundField DataField="Email"
                                    HeaderText="Email" />

                                <asp:BoundField DataField="DiaChi"
                                    HeaderText="Địa chỉ" />

                                <asp:CommandField ShowSelectButton="True"
                                    SelectText="Chọn sửa"
                                    ControlStyle-CssClass="bn-select-link" />

                                <asp:TemplateField HeaderText="Thao tác">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnXoaDong" runat="server"
                                            Text="Xóa"
                                            CommandName="Delete"
                                            CssClass="bn-delete-link"
                                            CausesValidation="false"
                                            OnClientClick="return confirm('Bạn có chắc chắn muốn xóa bệnh nhân này?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>

                            <PagerSettings Mode="NumericFirstLast"
                                FirstPageText="Đầu"
                                LastPageText="Cuối"
                                PageButtonCount="5" />
                        </asp:GridView>
                    </div>

                    <div class="bn-footer">
                        <asp:Label ID="lblTrangThaiDanhSach" runat="server"
                            Text="Danh sách bệnh nhân"></asp:Label>
                        <span>Dữ liệu được quản lý từ hệ thống phòng khám.</span>
                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>

    </div>
</asp:Content>