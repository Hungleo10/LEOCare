<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyLienHe.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyLienHe" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .contact-admin {
            color: #1e293b;
        }

        .contact-admin .page-heading {
            margin-bottom: 25px;
        }

        .contact-admin .page-heading h2 {
            font-size: 26px;
            margin: 0 0 8px;
            font-weight: 700;
        }

        .contact-admin .page-heading p {
            margin: 0;
            color: #64748b;
            font-size: 14px;
        }

        /* Thống kê */
        .contact-admin .stats-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 20px;
            margin-bottom: 25px;
        }

        .contact-admin .stat-card {
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 14px;
            padding: 24px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .contact-admin .stat-card h3 {
            font-size: 14px;
            color: #64748b;
            margin: 0 0 12px;
            font-weight: 600;
        }

        .contact-admin .stat-number {
            font-size: 30px;
            font-weight: 800;
        }

        .contact-admin .stat-icon {
            width: 55px;
            height: 55px;
            border-radius: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 23px;
        }

        .contact-admin .stat-blue {
            background: #e0f2fe;
            color: #0284c7;
        }

        .contact-admin .stat-orange {
            background: #fff7ed;
            color: #ea580c;
        }

        .contact-admin .stat-green {
            background: #dcfce7;
            color: #16a34a;
        }

        /* Khung nội dung */
        .contact-admin .admin-card {
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 14px;
            padding: 25px;
            margin-bottom: 25px;
        }

        .contact-admin .card-title {
            font-size: 19px;
            margin: 0 0 20px;
        }

        /* Tìm kiếm */
        .contact-admin .filter-bar {
            display: flex;
            gap: 12px;
            flex-wrap: wrap;
            align-items: center;
        }

        .contact-admin .input-control {
            padding: 12px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font: inherit;
            font-size: 14px;
            background: #fff;
            min-width: 0;
        }

        .contact-admin .search-input {
            flex: 1;
            min-width: 220px;
        }

        .contact-admin .input-control:focus {
            outline: none;
            border-color: #0284c7;
            box-shadow: 0 0 0 3px rgba(2,132,199,.1);
        }

        .contact-admin .admin-btn {
            padding: 12px 18px;
            border: none;
            border-radius: 8px;
            font-weight: 600;
            font-size: 14px;
            cursor: pointer;
            transition: .2s;
        }

        .contact-admin .admin-btn:hover {
            filter: brightness(.93);
        }

        .contact-admin .btn-search {
            background: #0284c7;
            color: #fff;
        }

        .contact-admin .btn-reset {
            background: #e2e8f0;
            color: #334155;
        }

        .contact-admin .btn-success {
            background: #16a34a;
            color: #fff;
        }

        /* Bảng */
        .contact-admin .table-responsive {
            width: 100%;
            overflow-x: auto;
        }

        .contact-admin .contact-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 850px;
        }

        .contact-admin .contact-table th {
            background: #f1f5f9;
            color: #334155;
            font-size: 13px;
            padding: 14px;
            text-align: left;
            white-space: nowrap;
        }

        .contact-admin .contact-table td {
            padding: 14px;
            border-bottom: 1px solid #e2e8f0;
            font-size: 14px;
            vertical-align: middle;
        }

        .contact-admin .contact-table tr:hover td {
            background: #f8fafc;
        }

        .contact-admin .status-badge {
            display: inline-block;
            padding: 6px 11px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 700;
        }

        .contact-admin .status-pending {
            background: #fff7ed;
            color: #c2410c;
        }

        .contact-admin .status-done {
            background: #dcfce7;
            color: #15803d;
        }

        .contact-admin .btn-view {
            color: #0284c7;
            font-weight: 700;
            text-decoration: none;
        }

        .contact-admin .btn-view:hover {
            text-decoration: underline;
        }

        /* Chi tiết */
        .contact-admin .detail-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 18px;
        }

        .contact-admin .detail-item label {
            display: block;
            font-size: 13px;
            color: #64748b;
            margin-bottom: 7px;
        }

        .contact-admin .detail-value {
            font-size: 15px;
            font-weight: 600;
            overflow-wrap: anywhere;
        }

        .contact-admin .detail-full {
            grid-column: 1 / -1;
        }

        .contact-admin .detail-content {
            padding: 18px;
            background: #f8fafc;
            border-radius: 10px;
            line-height: 1.8;
            white-space: pre-wrap;
            overflow-wrap: anywhere;
        }

        .contact-admin .detail-actions {
            margin-top: 22px;
        }

        .contact-admin .admin-message {
            display: block;
            margin: 15px 0;
            font-weight: 600;
        }

        .contact-admin .pager {
            padding: 14px;
        }

        .contact-admin .pager table {
            margin: 0 auto;
        }

        .contact-admin .pager a,
        .contact-admin .pager span {
            display: inline-block;
            padding: 6px 10px;
            border-radius: 6px;
        }

        .contact-admin .pager a {
            color: #0284c7;
        }

        .contact-admin .pager span {
            background: #0284c7;
            color: #fff;
        }

        /* Responsive */
        @media (max-width: 900px) {
            .contact-admin .stats-grid {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 600px) {
            .contact-admin .admin-card {
                padding: 16px;
            }

            .contact-admin .filter-bar {
                flex-direction: column;
                align-items: stretch;
            }

            .contact-admin .search-input {
                min-width: 0;
                width: 100%;
            }

            .contact-admin .detail-grid {
                grid-template-columns: 1fr;
            }

            .contact-admin .detail-full {
                grid-column: 1;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel
        ID="upQuanLyLienHe"
        runat="server"
        UpdateMode="Conditional">

        <ContentTemplate>

            <div class="contact-admin">

                <!-- Tiêu đề -->
                <div class="page-heading">
                    <h2>Quản lý liên hệ</h2>
                    <p>
                        Theo dõi và xử lý lời nhắn
                        được gửi từ bệnh nhân.
                    </p>
                </div>

                <!-- Thống kê -->
                <div class="stats-grid">

                    <div class="stat-card">
                        <div>
                            <h3>Tổng liên hệ</h3>
                            <asp:Label
                                ID="lblTongLienHe"
                                runat="server"
                                Text="0"
                                CssClass="stat-number" />
                        </div>
                        <div class="stat-icon stat-blue">
                            <i class="fa-solid fa-envelope"></i>
                        </div>
                    </div>

                    <div class="stat-card">
                        <div>
                            <h3>Chưa xử lý</h3>
                            <asp:Label
                                ID="lblChuaXuLy"
                                runat="server"
                                Text="0"
                                CssClass="stat-number" />
                        </div>
                        <div class="stat-icon stat-orange">
                            <i class="fa-solid fa-clock"></i>
                        </div>
                    </div>

                    <div class="stat-card">
                        <div>
                            <h3>Đã xử lý</h3>
                            <asp:Label
                                ID="lblDaXuLy"
                                runat="server"
                                Text="0"
                                CssClass="stat-number" />
                        </div>
                        <div class="stat-icon stat-green">
                            <i class="fa-solid fa-check-circle"></i>
                        </div>
                    </div>

                </div>

                <!-- Bộ lọc -->
                <div class="admin-card">
                    <h3 class="card-title">Tìm kiếm liên hệ</h3>

                    <div class="filter-bar">

                        <asp:TextBox
                            ID="txtTimKiem"
                            runat="server"
                            CssClass="input-control search-input"
                            placeholder="Nhập tên, email hoặc chủ đề..." />

                        <asp:DropDownList
                            ID="ddlTrangThai"
                            runat="server"
                            CssClass="input-control">
                            <asp:ListItem Value="">Tất cả trạng thái</asp:ListItem>
                            <asp:ListItem Value="0">Chưa xử lý</asp:ListItem>
                            <asp:ListItem Value="1">Đã xử lý</asp:ListItem>
                        </asp:DropDownList>

                        <asp:Button
                            ID="btnTimKiem"
                            runat="server"
                            Text="Tìm kiếm"
                            CssClass="admin-btn btn-search"
                            OnClick="btnTimKiem_Click" />

                        <asp:Button
                            ID="btnLamMoi"
                            runat="server"
                            Text="Làm mới"
                            CssClass="admin-btn btn-reset"
                            OnClick="btnLamMoi_Click" />

                    </div>
                </div>

                <!-- Danh sách -->
                <div class="admin-card">
                    <h3 class="card-title">Danh sách lời nhắn</h3>

                    <div class="table-responsive">

                        <asp:GridView
                            ID="gvLienHe"
                            runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="MaLienHe"
                            CssClass="contact-table"
                            AllowPaging="True"
                            PageSize="10"
                            EmptyDataText="Chưa có lời nhắn nào."
                            OnPageIndexChanging="gvLienHe_PageIndexChanging"
                            OnSelectedIndexChanged="gvLienHe_SelectedIndexChanged">

                            <Columns>

                                <asp:BoundField
                                    DataField="MaLienHe"
                                    HeaderText="Mã" />

                                <asp:BoundField
                                    DataField="HoTen"
                                    HeaderText="Người gửi" />

                                <asp:BoundField
                                    DataField="Email"
                                    HeaderText="Email" />

                                <asp:BoundField
                                    DataField="ChuDe"
                                    HeaderText="Chủ đề" />

                                <asp:BoundField
                                    DataField="NgayGui"
                                    HeaderText="Ngày gửi"
                                    DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                                <asp:TemplateField HeaderText="Trạng thái">
                                    <ItemTemplate>
                                        <asp:Label
                                            runat="server"
                                            CssClass='<%# Convert.ToBoolean(Eval("TrangThai")) ? "status-badge status-done" : "status-badge status-pending" %>'
                                            Text='<%# Convert.ToBoolean(Eval("TrangThai")) ? "Đã xử lý" : "Chưa xử lý" %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Thao tác">
                                    <ItemTemplate>
                                        <asp:LinkButton
                                            runat="server"
                                            CommandName="Select"
                                            CssClass="btn-view"
                                            Text="Xem chi tiết" />
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                            <PagerStyle CssClass="pager" />

                        </asp:GridView>

                    </div>
                </div>

                <!-- Chi tiết liên hệ -->
                <asp:Panel
                    ID="pnlChiTiet"
                    runat="server"
                    CssClass="admin-card"
                    Visible="false">

                    <h3 class="card-title">Chi tiết lời nhắn</h3>

                    <asp:HiddenField
                        ID="hfMaLienHe"
                        runat="server" />

                    <div class="detail-grid">

                        <div class="detail-item">
                            <label>Họ và tên</label>
                            <asp:Label
                                ID="lblChiTietHoTen"
                                runat="server"
                                CssClass="detail-value" />
                        </div>

                        <div class="detail-item">
                            <label>Email</label>
                            <asp:Label
                                ID="lblChiTietEmail"
                                runat="server"
                                CssClass="detail-value" />
                        </div>

                        <div class="detail-item">
                            <label>Số điện thoại</label>
                            <asp:Label
                                ID="lblChiTietSoDienThoai"
                                runat="server"
                                CssClass="detail-value" />
                        </div>

                        <div class="detail-item">
                            <label>Chủ đề</label>
                            <asp:Label
                                ID="lblChiTietChuDe"
                                runat="server"
                                CssClass="detail-value" />
                        </div>

                        <div class="detail-item detail-full">
                            <label>Nội dung lời nhắn</label>
                            <div class="detail-content">
                                <asp:Label
                                    ID="lblChiTietNoiDung"
                                    runat="server" />
                            </div>
                        </div>

                    </div>

                    <div class="detail-actions">

                        <asp:Button
                            ID="btnDanhDauDaXuLy"
                            runat="server"
                            Text="Đánh dấu đã xử lý"
                            CssClass="admin-btn btn-success"
                            OnClick="btnDanhDauDaXuLy_Click" />

                    </div>

                </asp:Panel>

                <asp:Label
                    ID="lblThongBao"
                    runat="server"
                    CssClass="admin-message" />

            </div>

        </ContentTemplate>

    </asp:UpdatePanel>
</asp:Content>
