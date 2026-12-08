<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyLichHen.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyLichHen" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .appointment-page {
            padding: 25px;
            color: #263449;
            font-family: Arial, sans-serif;
        }

        .appointment-header {
            margin-bottom: 24px;
        }

        .appointment-title {
            font-size: 25px;
            font-weight: 700;
            color: #172b4d;
            margin: 0;
        }

        .appointment-subtitle {
            color: #8492a6;
            font-size: 13px;
            margin-top: 7px;
        }

        .appointment-card {
            background: #fff;
            border-radius: 13px;
            padding: 24px;
            margin-bottom: 22px;
            box-shadow: 0 3px 15px rgba(31, 45, 61, .06);
            border: 1px solid #edf0f5;
        }

        .appointment-card-heading {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 22px;
        }

        .appointment-icon {
            width: 42px;
            height: 42px;
            flex-shrink: 0;
            border-radius: 10px;
            background: #eaf3ff;
            color: #2878d0;
            display: flex;
            justify-content: center;
            align-items: center;
            font-size: 20px;
        }

        .appointment-card-heading h3 {
            font-size: 17px;
            font-weight: 700;
            margin: 0;
            color: #263449;
        }

        .appointment-card-heading p {
            font-size: 12px;
            color: #98a2b3;
            margin: 5px 0 0;
        }

        .appointment-form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .appointment-field {
            min-width: 0;
        }

        .appointment-field label {
            display: block;
            font-size: 13px;
            font-weight: 600;
            color: #475467;
            margin-bottom: 8px;
        }

        .appointment-control {
            width: 100%;
            height: 44px;
            box-sizing: border-box;
            padding: 0 13px;
            border: 1px solid #dce2ea;
            border-radius: 8px;
            background: #fff;
            color: #344054;
            font-size: 14px;
            outline: none;
            transition: border-color .2s, box-shadow .2s;
        }

        .appointment-control:focus {
            border-color: #3984df;
            box-shadow: 0 0 0 3px rgba(57, 132, 223, .12);
        }

        .appointment-textarea {
            width: 100%;
            min-height: 90px;
            box-sizing: border-box;
            padding: 12px 13px;
            border: 1px solid #dce2ea;
            border-radius: 8px;
            font-family: Arial, sans-serif;
            font-size: 14px;
            resize: vertical;
            outline: none;
        }

        .appointment-textarea:focus {
            border-color: #3984df;
            box-shadow: 0 0 0 3px rgba(57, 132, 223, .12);
        }

        .appointment-full {
            grid-column: 1 / -1;
        }

        .appointment-actions {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-top: 23px;
        }

        .appointment-btn {
            border: none;
            border-radius: 8px;
            padding: 11px 19px;
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            transition: .2s;
        }

        .appointment-btn:hover {
            opacity: .9;
            transform: translateY(-1px);
        }

        .btn-appointment-add {
            background: #16865b;
            color: white;
        }

        .btn-appointment-update {
            background: #2878d0;
            color: white;
        }

        .btn-appointment-reset {
            background: #edf1f5;
            color: #475467;
        }

        .btn-appointment-search {
            background: #2878d0;
            color: white;
            white-space: nowrap;
        }

        .appointment-message {
            display: block;
            padding: 11px 14px;
            border-radius: 8px;
            margin-bottom: 18px;
            font-size: 13px;
            font-weight: 600;
            background: #edf5ff;
            color: #2878d0;
        }

        .appointment-message:empty {
            display: none;
        }

        .appointment-toolbar {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 18px;
        }

        .appointment-search {
            display: flex;
            gap: 9px;
            flex: 1;
        }

        .appointment-search .appointment-control {
            flex: 1;
        }

        .appointment-table-wrapper {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #edf0f5;
            border-radius: 9px;
        }

        .appointment-table {
            width: 100%;
            min-width: 950px;
            border-collapse: collapse;
            background: white;
            font-size: 13px;
        }

        .appointment-table th {
            background: #f5f8fc;
            color: #53657d;
            padding: 15px 13px;
            text-align: left;
            font-weight: 700;
            white-space: nowrap;
            border-bottom: 1px solid #e8edf3;
        }

        .appointment-table td {
            padding: 14px 13px;
            border-bottom: 1px solid #f0f2f5;
            color: #475467;
            vertical-align: middle;
        }

        .appointment-table tr:last-child td {
            border-bottom: none;
        }

        .appointment-table tr:hover td {
            background: #f8fbff;
        }

        .appointment-table a {
            text-decoration: none;
            font-weight: 600;
            margin-right: 10px;
        }

        .appointment-table a:hover {
            text-decoration: underline;
        }

        .appointment-table .pager td {
            padding: 15px;
            text-align: center;
            background: white;
        }

        .appointment-table .pager a,
        .appointment-table .pager span {
            display: inline-block;
            padding: 7px 11px;
            margin: 2px;
            border-radius: 6px;
        }

        .appointment-table .pager a {
            background: #f0f5fc;
            color: #2878d0;
        }

        .appointment-table .pager span {
            background: #2878d0;
            color: white;
        }

        .appointment-loading {
            position: fixed;
            inset: 0;
            z-index: 9999;
            background: rgba(255, 255, 255, .55);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .appointment-loading-inner {
            background: white;
            padding: 18px 25px;
            border-radius: 10px;
            box-shadow: 0 3px 18px rgba(0, 0, 0, .12);
            color: #2878d0;
            font-size: 14px;
            font-weight: 600;
        }
        /* THỐNG KÊ LỊCH HẸN */
        .appointment-stats {
            display: grid;
            grid-template-columns: repeat(5, minmax(0, 1fr));
            gap: 16px;
            margin-bottom: 24px;
        }

        .appointment-stat-card {
            --stat-color: #2878d0;
            background: #fff;
            border: 1px solid #edf0f5;
            border-left: 4px solid var(--stat-color);
            border-radius: 12px;
            padding: 20px;
            min-width: 0;
            box-shadow: 0 3px 15px rgba(31, 45, 61, .06);
            transition: transform .2s ease;
        }

        .appointment-stat-card:hover {
            transform: translateY(-3px);
        }

        .appointment-stat-icon {
            font-size: 23px;
            margin-bottom: 12px;
        }

        .appointment-stat-label {
            display: block;
            font-size: 13px;
            font-weight: 600;
            color: #667085;
            margin-bottom: 8px;
        }

        .appointment-stat-number {
            display: block;
            font-size: 30px;
            font-weight: 700;
            color: var(--stat-color);
        }

        .stat-total {
            --stat-color: #2878d0;
        }

        .stat-pending {
            --stat-color: #d97706;
        }

        .stat-confirmed {
            --stat-color: #2563eb;
        }

        .stat-completed {
            --stat-color: #16865b;
        }

        .stat-cancelled {
            --stat-color: #dc3545;
        }
        /* BỘ LỌC LỊCH HẸN */
        .appointment-filter-box {
            background: #f8fafc;
            border: 1px solid #edf0f5;
            border-radius: 10px;
            padding: 18px;
            margin-bottom: 22px;
        }

        .appointment-filter-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 16px;
        }

        .appointment-filter-search {
            grid-column: 1 / -1;
        }

        .appointment-filter-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 18px;
        }

        @media (max-width: 992px) {
            .appointment-filter-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 576px) {
            .appointment-filter-grid {
                grid-template-columns: 1fr;
            }

            .appointment-filter-actions .appointment-btn {
                flex: 1;
            }

            .appointment-filter-box {
                padding: 14px;
            }
        }
        /* RESPONSIVE */
        @media (max-width: 1200px) {
            .appointment-stats {
                grid-template-columns: repeat(3, minmax(0, 1fr));
            }
        }

        @media (max-width: 768px) {
            .appointment-stats {
                grid-template-columns: repeat(2, minmax(0, 1fr));
                gap: 12px;
            }

            .appointment-stat-card {
                padding: 15px;
            }

            .appointment-stat-number {
                font-size: 25px;
            }
        }

        @media (max-width: 360px) {
            .appointment-stats {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 768px) {
            .appointment-page {
                padding: 14px;
            }

            .appointment-title {
                font-size: 21px;
            }

            .appointment-card {
                padding: 17px;
            }

            .appointment-form-grid {
                grid-template-columns: 1fr;
                gap: 16px;
            }

            .appointment-full {
                grid-column: auto;
            }

            .appointment-actions .appointment-btn {
                flex: 1;
            }

            .appointment-toolbar {
                align-items: stretch;
            }
        }
        .appointment-row-actions {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
        }

        .appointment-row-actions a {
            font-size: 13px;
            font-weight: 600;
            text-decoration: none;
            white-space: nowrap;
            transition: opacity .2s ease;
        }

        .appointment-row-actions a:hover {
            opacity: .7;
            text-decoration: underline;
        }

        @media (max-width: 480px) {
            .appointment-search {
                flex-direction: column;
            }

            .appointment-search .appointment-btn {
                width: 100%;
            }
        }
    </style>

    <div class="appointment-page">

        <!-- HEADER -->
        <div class="appointment-header">
            <h2 class="appointment-title">
                Quản lý lịch hẹn
            </h2>

            <div class="appointment-subtitle">
                Theo dõi, quản lý và xác nhận lịch khám của bệnh nhân
            </div>
        </div>

        <asp:UpdatePanel ID="upLichHen"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>
                <!-- THỐNG KÊ LỊCH HẸN -->
        <div class="appointment-stats">

            <!-- TỔNG LỊCH HẸN -->
            <div class="appointment-stat-card stat-total">

                <div class="appointment-stat-icon">📅</div>

                <span class="appointment-stat-label">
                    Tổng lịch hẹn
                </span>

                <asp:Label
                    ID="lblTongLichHen"
                    runat="server"
                    Text="0"
                    CssClass="appointment-stat-number" />

            </div>

            <!-- CHỜ XÁC NHẬN -->
            <div class="appointment-stat-card stat-pending">

                <div class="appointment-stat-icon">⏳</div>

                <span class="appointment-stat-label">
                    Chờ xác nhận
                </span>

                <asp:Label
                    ID="lblChoXacNhan"
                    runat="server"
                    Text="0"
                    CssClass="appointment-stat-number" />

            </div>

            <!-- ĐÃ XÁC NHẬN -->
            <div class="appointment-stat-card stat-confirmed">

                <div class="appointment-stat-icon">📋</div>

                <span class="appointment-stat-label">
                    Đã xác nhận
                </span>

                <asp:Label
                    ID="lblDaXacNhan"
                    runat="server"
                    Text="0"
                    CssClass="appointment-stat-number" />

            </div>

            <!-- ĐÃ HOÀN THÀNH -->
            <div class="appointment-stat-card stat-completed">

                <div class="appointment-stat-icon">✅</div>

                <span class="appointment-stat-label">
                    Đã hoàn thành
                </span>

                <asp:Label
                    ID="lblDaHoanThanh"
                    runat="server"
                    Text="0"
                    CssClass="appointment-stat-number" />

            </div>

            <!-- ĐÃ HỦY -->
            <div class="appointment-stat-card stat-cancelled">

                <div class="appointment-stat-icon">❌</div>

                <span class="appointment-stat-label">
                    Đã hủy
                </span>

                <asp:Label
                    ID="lblDaHuy"
                    runat="server"
                    Text="0"
                    CssClass="appointment-stat-number" />

            </div>

        </div>
                <!-- FORM -->
                <div class="appointment-card">

                    <div class="appointment-card-heading">
                        <div class="appointment-icon">📅</div>

                        <div>
                            <h3>Thông tin lịch hẹn</h3>
                            <p>Nhập thông tin đăng ký khám bệnh</p>
                        </div>
                    </div>

                    <asp:Label ID="lblThongBao"
                        runat="server"
                        CssClass="appointment-message">
                    </asp:Label>

                    <asp:HiddenField ID="hfMaLichHen"
                        runat="server" />

                    <div class="appointment-form-grid">

                        <!-- BỆNH NHÂN -->
                        <div class="appointment-field">
                            <label>Bệnh nhân</label>

                            <asp:DropDownList ID="ddlBenhNhan"
                                runat="server"
                                CssClass="appointment-control">
                            </asp:DropDownList>
                        </div>

                        <!-- BÁC SĨ -->
                        <div class="appointment-field">
                            <label>Bác sĩ phụ trách</label>

                            <asp:DropDownList ID="ddlBacSi"
                                runat="server"
                                CssClass="appointment-control">
                            </asp:DropDownList>
                        </div>

                        <!-- NGÀY KHÁM -->
                        <div class="appointment-field">
                            <label>Ngày khám</label>

                            <asp:TextBox ID="txtNgayKham"
                                runat="server"
                                TextMode="Date"
                                CssClass="appointment-control">
                            </asp:TextBox>
                        </div>

                        <!-- GIỜ KHÁM -->
                        <div class="appointment-field">
                            <label>Giờ khám</label>

                            <asp:TextBox ID="txtGioKham"
                                runat="server"
                                TextMode="Time"
                                step="any"
                                CssClass="appointment-control">
                            </asp:TextBox>
                            <small>Chọn giờ bắt đầu ca hoặc một mốc cách giờ bắt đầu ca theo bội số 30 phút.</small>
                        </div>

                        <!-- LÝ DO KHÁM -->
                        <div class="appointment-field appointment-full">
                            <label>Lý do khám</label>

                            <asp:TextBox ID="txtLyDoKham"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="appointment-textarea"
                                placeholder="Nhập lý do khám của bệnh nhân...">
                            </asp:TextBox>
                        </div>

                    
                        

                    </div>

                    <!-- BUTTON -->
                    <div class="appointment-actions">

                        <asp:Button ID="btnThem"
                            runat="server"
                            Text="＋ Thêm lịch hẹn"
                            CssClass="appointment-btn btn-appointment-add"
                            OnClick="btnThem_Click" />

                        <asp:Button ID="btnCapNhat"
                            runat="server"
                            Text="✓ Cập nhật"
                            CssClass="appointment-btn btn-appointment-update"
                            OnClick="btnCapNhat_Click"
                            Visible="false" />

                        <asp:Button ID="btnLamMoi"
                            runat="server"
                            Text="↻ Làm mới"
                            CssClass="appointment-btn btn-appointment-reset"
                            OnClick="btnLamMoi_Click" />

                    </div>

                </div>

                <!-- DANH SÁCH LỊCH HẸN -->
                <div class="appointment-card">

                    <div class="appointment-card-heading">
                        <div class="appointment-icon">📋</div>

                        <div>
                            <h3>Danh sách lịch hẹn</h3>
                            <p>Danh sách các lịch khám đã đăng ký</p>
                        </div>
                    </div>

                    <!-- TÌM KIẾM VÀ BỘ LỌC -->
                    <div class="appointment-filter-box">

                        <div class="appointment-filter-grid">

                            <!-- TỪ KHÓA -->
                            <div class="appointment-field appointment-filter-search">

                                <label>Tìm kiếm lịch hẹn</label>

                                <asp:TextBox
                                    ID="txtTimKiem"
                                    runat="server"
                                    CssClass="appointment-control"
                                    placeholder="Nhập tên bệnh nhân hoặc bác sĩ..." />

                            </div>

                            <!-- NGÀY KHÁM -->
                            <div class="appointment-field">

                                <label>Ngày khám</label>

                                <asp:TextBox
                                    ID="txtNgayLoc"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="appointment-control" />

                            </div>

                            <!-- BÁC SĨ -->
                            <div class="appointment-field">

                                <label>Bác sĩ</label>

                                <asp:DropDownList
                                    ID="ddlBacSiLoc"
                                    runat="server"
                                    CssClass="appointment-control" />

                            </div>

                            <!-- TRẠNG THÁI -->
                            <div class="appointment-field">

                                <label>Trạng thái</label>

                                <asp:DropDownList
                                    ID="ddlTrangThaiLoc"
                                    runat="server"
                                    CssClass="appointment-control">

                                    <asp:ListItem
                                        Text="Tất cả trạng thái"
                                        Value="" />

                                    <asp:ListItem
                                        Text="Chờ xác nhận"
                                        Value="Chờ xác nhận" />

                                    <asp:ListItem
                                        Text="Đã xác nhận"
                                        Value="Đã xác nhận" />

                                    <asp:ListItem
                                        Text="Đã hoàn thành"
                                        Value="Đã hoàn thành" />

                                    <asp:ListItem
                                        Text="Đã hủy"
                                        Value="Đã hủy" />

                                </asp:DropDownList>

                            </div>

                        </div>

                        <!-- NÚT THAO TÁC -->
                        <div class="appointment-filter-actions">

                            <asp:Button
                                ID="btnTimKiem"
                                runat="server"
                                Text="Tìm kiếm &amp; lọc"
                                CssClass="appointment-btn btn-appointment-search"
                                CausesValidation="false"
                                OnClick="btnTimKiem_Click" />

                            <asp:Button
                                ID="btnXemTatCa"
                                runat="server"
                                Text="↻ Xem tất cả"
                                CssClass="appointment-btn btn-appointment-reset"
                                CausesValidation="false"
                                OnClick="btnXemTatCa_Click" />

                        </div>

                    </div>

                    <!-- GRIDVIEW -->
                    <div class="appointment-table-wrapper">

                        <asp:GridView ID="gvLichHen"
                            runat="server"
                            AutoGenerateColumns="False"
                            CssClass="appointment-table"
                            DataKeyNames="MaLichHen"
                            AllowPaging="True"
                            PageSize="10"
                            OnPageIndexChanging="gvLichHen_PageIndexChanging"
                            OnRowCommand="gvLichHen_RowCommand"
                            EmptyDataText="Chưa có lịch hẹn nào."
                            GridLines="None">

                            <Columns>

                                <asp:BoundField
                                    DataField="MaLichHen"
                                    HeaderText="Mã lịch" />

                                <asp:BoundField DataField="TenBenhNhan"
                                    HeaderText="Bệnh nhân" />

                                <asp:BoundField DataField="TenBacSi"
                                    HeaderText="Bác sĩ phụ trách" />

                                <asp:BoundField
                                    DataField="NgayKham"
                                    HeaderText="Ngày khám"
                                    DataFormatString="{0:dd/MM/yyyy}" />

                                <asp:BoundField
                                    DataField="GioKham"
                                    HeaderText="Giờ khám" />

                                <asp:BoundField
                                    DataField="LyDoKham"
                                    HeaderText="Lý do khám" />

                                <asp:BoundField
                                    DataField="TrangThai"
                                    HeaderText="Trạng thái" />

                                <asp:TemplateField HeaderText="Thao tác">
                                <ItemTemplate>

                                    <div class="appointment-row-actions">

                                        <asp:LinkButton
                                            ID="btnSua"
                                            runat="server"
                                            Text="✎ Sửa"
                                            ForeColor="#2878d0"
                                            CommandName="SuaLich"
                                            CausesValidation="false"
                                            CommandArgument='<%# Eval("MaLichHen") %>'
                                            Visible='<%# CoTheThaoTac(
                                                Eval("TrangThai"),
                                                Eval("NgayKham"),
                                                Eval("GioKham")) %>' />

                                        <asp:LinkButton
                                            ID="btnXacNhan"
                                            runat="server"
                                            Text="✓ Xác nhận"
                                            ForeColor="#16865b"
                                            CommandName="XacNhanLich"
                                            CausesValidation="false"
                                            CommandArgument='<%# Eval("MaLichHen") %>'
                                            Visible='<%# CoTheXacNhan(
                                                Eval("TrangThai"),
                                                Eval("NgayKham"),
                                                Eval("GioKham")) %>'
                                            OnClientClick="return confirm('Bạn có muốn xác nhận lịch hẹn này không?');" />

                                        <asp:LinkButton
                                            ID="btnHuy"
                                            runat="server"
                                            Text="✕ Hủy"
                                            ForeColor="#dc3545"
                                            CommandName="HuyLich"
                                            CausesValidation="false"
                                            CommandArgument='<%# Eval("MaLichHen") %>'
                                            Visible='<%# CoTheThaoTac(
                                                Eval("TrangThai"),
                                                Eval("NgayKham"),
                                                Eval("GioKham")) %>'
                                            OnClientClick="return confirm('Bạn có chắc chắn muốn hủy lịch hẹn này không?');" />

                                    </div>

                                </ItemTemplate>
                            </asp:TemplateField>

                            </Columns>

                            <PagerStyle CssClass="pager"
                                HorizontalAlign="Center" />

                        </asp:GridView>

                    </div>

                </div>

            </ContentTemplate>

        </asp:UpdatePanel>

        <!-- LOADING -->
        <asp:UpdateProgress
            ID="progressLichHen"
            runat="server"
            AssociatedUpdatePanelID="upLichHen">

            <ProgressTemplate>
                <div class="appointment-loading">
                    <div class="appointment-loading-inner">
                        Đang xử lý dữ liệu...
                    </div>
                </div>
            </ProgressTemplate>

        </asp:UpdateProgress>

    </div>
</asp:Content>
