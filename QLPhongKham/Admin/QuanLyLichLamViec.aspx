<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyLichLamViec.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyLichLamViec" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .schedule-page {
            padding: 25px;
            color: #263449;
            font-family: Arial, sans-serif;
        }

        .schedule-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            flex-wrap: wrap;
            gap: 12px;
            margin-bottom: 24px;
        }

        .schedule-title {
            font-size: 25px;
            font-weight: 700;
            color: #172b4d;
            margin: 0;
        }

        .schedule-subtitle {
            color: #8492a6;
            font-size: 13px;
            margin-top: 7px;
        }

        .schedule-card {
            background: #fff;
            border-radius: 13px;
            padding: 24px;
            margin-bottom: 22px;
            box-shadow: 0 3px 15px rgba(31, 45, 61, 0.06);
            border: 1px solid #edf0f5;
        }

        .card-heading {
            display: flex;
            align-items: center;
            gap: 10px;
            margin-bottom: 22px;
        }

        .heading-icon {
            width: 39px;
            height: 39px;
            border-radius: 10px;
            background: #eaf3ff;
            color: #2878d0;
            display: flex;
            justify-content: center;
            align-items: center;
            font-size: 18px;
        }

        .card-heading h3 {
            font-size: 17px;
            font-weight: 700;
            margin: 0;
            color: #263449;
        }

        .card-heading p {
            font-size: 12px;
            color: #98a2b3;
            margin: 5px 0 0;
        }

        .schedule-form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 18px;
        }

        .schedule-field {
            min-width: 0;
        }

        .schedule-field label {
            display: block;
            font-size: 13px;
            font-weight: 600;
            color: #475467;
            margin-bottom: 8px;
        }

        .schedule-control {
            width: 100%;
            height: 43px;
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

        .schedule-control:focus {
            border-color: #3984df;
            box-shadow: 0 0 0 3px rgba(57, 132, 223, .12);
        }

        .schedule-actions {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-top: 22px;
        }

        .schedule-btn {
            border: none;
            border-radius: 8px;
            padding: 11px 19px;
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            transition: .2s;
        }

        .schedule-btn:hover {
            opacity: .88;
            transform: translateY(-1px);
        }

        .btn-add {
            background: #16865b;
            color: white;
        }

        .btn-update {
            background: #2878d0;
            color: white;
        }

        .btn-reset {
            background: #edf1f5;
            color: #475467;
        }

        .schedule-message {
            display: block;
            padding: 11px 14px;
            border-radius: 8px;
            margin-bottom: 18px;
            font-size: 13px;
            font-weight: 600;
        }

        .schedule-message:empty {
            display: none;
        }

        .schedule-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            flex-wrap: wrap;
            margin-bottom: 18px;
        }

        .schedule-search {
            display: flex;
            gap: 9px;
            flex: 1;
            max-width: 480px;
        }

        .schedule-search .schedule-control {
            flex: 1;
        }

        .btn-search {
            background: #2878d0;
            color: white;
            white-space: nowrap;
        }

        .table-responsive {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #edf0f5;
            border-radius: 9px;
        }

        .schedule-table {
            width: 100%;
            min-width: 650px;
            border-collapse: collapse;
            font-size: 13px;
            background: white;
        }

        .schedule-table th {
            background: #f5f8fc;
            color: #53657d;
            padding: 15px 13px;
            text-align: left;
            font-weight: 700;
            white-space: nowrap;
            border-bottom: 1px solid #e8edf3;
        }

        .schedule-table td {
            padding: 14px 13px;
            border-bottom: 1px solid #f0f2f5;
            color: #475467;
        }

        .schedule-table tr:last-child td {
            border-bottom: none;
        }

        .schedule-table tr:hover td {
            background: #f8fbff;
        }

        .schedule-table a {
            text-decoration: none;
            font-weight: 600;
            margin-right: 9px;
        }

        .schedule-table a:hover {
            text-decoration: underline;
        }

        .schedule-table .pager td {
            padding: 15px;
            background: #fff;
        }

        .schedule-table .pager a,
        .schedule-table .pager span {
            display: inline-block;
            padding: 6px 10px;
            margin: 2px;
            border-radius: 6px;
        }

        .schedule-table .pager a {
            background: #f0f5fc;
            color: #2878d0;
        }

        .schedule-table .pager span {
            background: #2878d0;
            color: #fff;
        }

        .schedule-loading {
            display: none;
            position: fixed;
            inset: 0;
            z-index: 9999;
            background: rgba(255,255,255,.55);
            align-items: center;
            justify-content: center;
        }

        .schedule-loading-inner {
            background: #fff;
            padding: 17px 24px;
            border-radius: 10px;
            box-shadow: 0 3px 18px rgba(0,0,0,.12);
            color: #2878d0;
            font-size: 14px;
            font-weight: 600;
        }

        @media (max-width: 768px) {
            .schedule-page {
                padding: 14px;
            }

            .schedule-title {
                font-size: 21px;
            }

            .schedule-card {
                padding: 17px;
            }

            .schedule-form-grid {
                grid-template-columns: 1fr;
                gap: 15px;
            }

            .schedule-toolbar {
                align-items: stretch;
            }

            .schedule-search {
                max-width: none;
                width: 100%;
            }

            .schedule-actions .schedule-btn {
                flex: 1;
            }
        }

        @media (max-width: 420px) {
            .schedule-search {
                flex-direction: column;
            }

            .schedule-search .schedule-btn {
                width: 100%;
            }
        }
    </style>

    <div class="schedule-page">

        <!-- TIÊU ĐỀ -->
        <div class="schedule-header">
            <div>
                <h2 class="schedule-title">Quản lý lịch làm việc bác sĩ</h2>
                <div class="schedule-subtitle">
                    Quản lý và sắp xếp thời gian làm việc của đội ngũ bác sĩ
                </div>
            </div>
        </div>

        <!-- UPDATE PANEL: CẬP NHẬT BẤT ĐỒNG BỘ -->
        <asp:UpdatePanel ID="upLichLamViec" runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

                <!-- FORM NHẬP LIỆU -->
                <div class="schedule-card">

                    <div class="card-heading">
                        <div class="heading-icon">📅</div>
                        <div>
                            <h3>Thông tin lịch làm việc</h3>
                            <p>Nhập thông tin ca làm việc của bác sĩ</p>
                        </div>
                    </div>

                    <asp:Label ID="lblThongBao" runat="server"
                        CssClass="schedule-message"></asp:Label>

                    <asp:HiddenField ID="hfMaLichLamViec" runat="server" />

                    <div class="schedule-form-grid">

                        <div class="schedule-field">
                            <label>Bác sĩ phụ trách</label>

                            <asp:DropDownList ID="ddlBacSi" runat="server"
                                CssClass="schedule-control">
                            </asp:DropDownList>
                        </div>

                        <div class="schedule-field">
                            <label>Ngày làm việc</label>

                            <asp:TextBox ID="txtNgayLam" runat="server"
                                TextMode="Date"
                                CssClass="schedule-control">
                            </asp:TextBox>
                        </div>

                        <div class="schedule-field">
                            <label>Giờ bắt đầu</label>

                            <asp:TextBox ID="txtGioBatDau" runat="server"
                                TextMode="Time"
                                CssClass="schedule-control">
                            </asp:TextBox>
                        </div>

                        <div class="schedule-field">
                            <label>Giờ kết thúc</label>

                            <asp:TextBox ID="txtGioKetThuc" runat="server"
                                TextMode="Time"
                                CssClass="schedule-control">
                            </asp:TextBox>
                        </div>

                    </div>

                    <div class="schedule-actions">

                        <asp:Button ID="btnThem" runat="server"
                            Text="＋ Thêm lịch"
                            CssClass="schedule-btn btn-add"
                            OnClick="btnThem_Click" />

                        <asp:Button ID="btnCapNhat" runat="server"
                            Text="✓ Cập nhật"
                            CssClass="schedule-btn btn-update"
                            OnClick="btnCapNhat_Click"
                            Visible="false" />

                        <asp:Button ID="btnLamMoi" runat="server"
                            Text="↻ Làm mới"
                            CssClass="schedule-btn btn-reset"
                            OnClick="btnLamMoi_Click" />

                    </div>

                </div>

                <!-- DANH SÁCH -->
                <div class="schedule-card">

                    <div class="card-heading">
                        <div class="heading-icon">📋</div>
                        <div>
                            <h3>Danh sách lịch làm việc</h3>
                            <p>Theo dõi và quản lý các ca làm việc đã đăng ký</p>
                        </div>
                    </div>

                    <div class="schedule-toolbar">

                        <div class="schedule-search">

                            <asp:TextBox ID="txtTimKiem" runat="server"
                                CssClass="schedule-control"
                                placeholder="Nhập tên bác sĩ cần tìm...">
                            </asp:TextBox>

                            <asp:Button ID="btnTimKiem" runat="server"
                                Text="Tìm kiếm"
                                CssClass="schedule-btn btn-search"
                                OnClick="btnTimKiem_Click" />

                        </div>

                    </div>

                    <div class="table-responsive">

                        <asp:GridView ID="gvLichLamViec" runat="server"
                            AutoGenerateColumns="False"
                            CssClass="schedule-table"
                            DataKeyNames="MaLichLamViec"
                            AllowPaging="True"
                            PageSize="10"
                            OnPageIndexChanging="gvLichLamViec_PageIndexChanging"
                            OnRowCommand="gvLichLamViec_RowCommand"
                            EmptyDataText="Chưa có lịch làm việc nào."
                            GridLines="None">

                            <Columns>

                                <asp:BoundField DataField="MaLichLamViec"
                                    HeaderText="Mã lịch" />

                                <asp:TemplateField HeaderText="Bác sĩ">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTenBacSi" runat="server" 
                                            Text='<%# Eval("HoTen") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="NgayLam"
                                    HeaderText="Ngày làm việc"
                                    DataFormatString="{0:dd/MM/yyyy}" />

                                <asp:BoundField DataField="GioBatDau"
                                    HeaderText="Giờ bắt đầu"
                                    DataFormatString="{0:hh\:mm}" />

                                <asp:BoundField DataField="GioKetThuc"
                                    HeaderText="Giờ kết thúc"
                                    DataFormatString="{0:hh\:mm}" />

                                <asp:TemplateField HeaderText="Thao tác">
                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnSua" runat="server"
                                            Text="✎ Sửa"
                                            ForeColor="#2878d0"
                                            CommandName="SuaLich"
                                            CommandArgument='<%# Eval("MaLichLamViec") %>' />

                                        <asp:LinkButton ID="btnXoa" runat="server"
                                            Text="✕ Xóa"
                                            ForeColor="#dc3545"
                                            CommandName="XoaLich"
                                            CommandArgument='<%# Eval("MaLichLamViec") %>'
                                            OnClientClick="return confirm('Bạn có chắc chắn muốn xóa lịch này không?');" />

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

        <!-- HIỆU ỨNG ĐANG XỬ LÝ -->
        <asp:UpdateProgress ID="progressLichLamViec" runat="server"
            AssociatedUpdatePanelID="upLichLamViec">

            <ProgressTemplate>
                <div class="schedule-loading" style="display:flex;">
                    <div class="schedule-loading-inner">
                        Đang xử lý dữ liệu...
                    </div>
                </div>
            </ProgressTemplate>

        </asp:UpdateProgress>

    </div>
</asp:Content>
