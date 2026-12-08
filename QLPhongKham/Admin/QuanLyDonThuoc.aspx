<%@ Page Title="Quản lý đơn thuốc" Language="C#"
    MasterPageFile="~/Admin/SiteAdmin.Master"
    AutoEventWireup="true"
    CodeBehind="QuanLyDonThuoc.aspx.cs"
    Inherits="QLPhongKham.Admin.QuanLyDonThuoc" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head" runat="server">

    <style>
        .rx-admin {
            padding: 25px;
            color: #263449;
            font-family: 'Segoe UI', sans-serif;
        }

        .rx-admin h2 {
            color: #183b67;
            font-size: 27px;
            margin: 0 0 8px;
        }

        .rx-subtitle {
            color: #8492a6;
            font-size: 14px;
            margin-bottom: 25px;
        }

        /* THỐNG KÊ */

        .rx-stats {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px;
            margin-bottom: 24px;
        }

        .rx-stat {
            display: flex;
            align-items: center;
            gap: 16px;
            background: #fff;
            border: 1px solid #e9eef5;
            border-radius: 14px;
            padding: 22px;
            box-shadow: 0 4px 15px rgba(35,67,110,.06);
        }

        .rx-stat-icon {
            width: 52px;
            height: 52px;
            flex-shrink: 0;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 24px;
        }

        .rx-blue {
            background: #eaf3ff;
            color: #2878d0;
        }

        .rx-orange {
            background: #fff4dc;
            color: #b58116;
        }

        .rx-green {
            background: #e8f7ef;
            color: #16865b;
        }

        .rx-stat-label {
            color: #667085;
            font-size: 13px;
            margin-bottom: 6px;
        }

        .rx-stat-value {
            display: block;
            font-size: 28px;
            font-weight: 700;
            color: #183b67;
        }

        /* CARD */

        .rx-card {
            background: #fff;
            padding: 24px;
            border: 1px solid #e9eef5;
            border-radius: 14px;
            box-shadow: 0 5px 20px rgba(35,67,110,.06);
        }

        .rx-card h3 {
            margin: 0 0 20px;
            color: #23466f;
            font-size: 18px;
        }

        /* BỘ LỌC */

        .rx-filter {
            background: #f8fafc;
            border: 1px solid #e5eaf0;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 22px;
        }

        .rx-filter-title {
            font-weight: 700;
            margin-bottom: 18px;
        }

        .rx-filter-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 18px;
        }

        .rx-field label {
            display: block;
            font-size: 13px;
            font-weight: 600;
            color: #475467;
            margin-bottom: 8px;
        }

        .rx-full {
            grid-column: 1 / -1;
        }

        .rx-control {
            width: 100%;
            box-sizing: border-box;
            padding: 11px 13px;
            border: 1px solid #dce4ef;
            border-radius: 8px;
            background: #fff;
            color: #34445b;
            font-size: 14px;
            min-height: 42px;
        }

        .rx-control:focus {
            outline: none;
            border-color: #3984e8;
            box-shadow: 0 0 0 3px rgba(57,132,232,.1);
        }

        .rx-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 18px;
        }

        .rx-btn {
            border: none;
            border-radius: 8px;
            padding: 11px 18px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            width: auto;
        }

        .rx-btn-primary {
            background: #2878d0;
            color: #fff;
        }

        .rx-btn-secondary {
            background: #edf1f5;
            color: #475467;
        }

        /* BẢNG DỮ LIỆU */

        .rx-table-wrap {
            width: 100%;
            overflow-x: auto;
        }

        .rx-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
            min-width: 760px;
        }

        .rx-table th {
            background: #f0f5fc;
            color: #23466f;
            font-weight: 600;
            padding: 14px;
            text-align: left;
            white-space: nowrap;
        }

        .rx-table td {
            padding: 14px;
            border-bottom: 1px solid #edf1f5;
            vertical-align: middle;
            overflow-wrap: anywhere;
        }

        .rx-table tr:hover td {
            background: #f8fafc;
        }

        .rx-view {
            color: #2878d0;
            text-decoration: none;
            font-weight: 600;
            white-space: nowrap;
        }

        .rx-status {
            display: inline-block;
            padding: 6px 10px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 600;
            white-space: nowrap;
        }

        .rx-status-draft {
            background: #fff4dc;
            color: #a66b10;
        }

        .rx-status-complete {
            background: #e8f7ef;
            color: #16865b;
        }

        .rx-status-unknown {
            background: #edf1f5;
            color: #667085;
        }

        .rx-pager td {
            padding: 12px;
        }

        .rx-pager a,
        .rx-pager span {
            display: inline-block;
            padding: 6px 10px;
            text-decoration: none;
            border-radius: 6px;
        }

        .rx-pager span {
            background: #2878d0;
            color: white;
        }

        .rx-message {
            display: block;
            color: #b45309;
            margin-bottom: 12px;
            font-size: 14px;
        }

        /* POPUP */

        .rx-modal-overlay {
            position: fixed;
            inset: 0;
            z-index: 9999;
            background: rgba(15,23,42,.55);
            backdrop-filter: blur(3px);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            box-sizing: border-box;
        }

        .rx-modal {
            width: 100%;
            max-width: 1000px;
            max-height: 90vh;
            overflow-y: auto;
            background: #fff;
            border-radius: 16px;
            box-shadow: 0 20px 60px rgba(0,0,0,.2);
        }

        .rx-modal-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            padding: 22px 25px;
            border-bottom: 1px solid #e5eaf0;
        }

        .rx-modal-header h3 {
            margin: 0;
            color: #183b67;
            font-size: 20px;
        }

        .rx-modal-close {
            border: none;
            background: #edf1f5;
            border-radius: 8px;
            width: 36px;
            height: 36px;
            cursor: pointer;
            font-size: 20px;
            flex-shrink: 0;
        }

        .rx-modal-body {
            padding: 25px;
        }

        .rx-modal-body h4 {
            color: #2878d0;
            margin: 0 0 18px;
        }

        .rx-detail-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 16px;
            margin-bottom: 24px;
        }

        .rx-detail-value {
            display: block;
            padding: 12px;
            background: #f8fafc;
            border: 1px solid #e5eaf0;
            border-radius: 8px;
            white-space: pre-wrap;
            overflow-wrap: anywhere;
            line-height: 1.6;
        }

        .rx-total {
            margin-top: 20px;
            padding: 18px;
            border-radius: 10px;
            background: #eaf3ff;
            text-align: right;
            color: #183b67;
        }

        .rx-total-value {
            font-size: 22px;
            font-weight: 700;
            color: #2878d0;
        }

        .rx-modal-footer {
            display: flex;
            justify-content: flex-end;
            padding: 18px 25px;
            border-top: 1px solid #e5eaf0;
        }

        /* LOADING */

        .rx-loading-overlay {
            position: fixed;
            inset: 0;
            z-index: 10000;
            background: rgba(15,23,42,.2);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .rx-loading-box {
            background: white;
            padding: 22px 30px;
            border-radius: 12px;
            text-align: center;
            box-shadow: 0 10px 35px rgba(0,0,0,.12);
        }

        .rx-spinner {
            width: 34px;
            height: 34px;
            border: 4px solid #e5eaf0;
            border-top-color: #2878d0;
            border-radius: 50%;
            margin: 0 auto 12px;
            animation: rxSpin .8s linear infinite;
        }

        @keyframes rxSpin {
            to {
                transform: rotate(360deg);
            }
        }

        /* RESPONSIVE */

        @media (max-width: 992px) {
            .rx-admin {
                padding: 16px;
            }

            .rx-filter-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .rx-stat {
                padding: 16px;
                gap: 10px;
            }
        }

        @media (max-width: 768px) {
            .rx-stats {
                grid-template-columns: 1fr;
                gap: 12px;
            }
        }

        @media (max-width: 576px) {
            .rx-admin {
                padding: 10px;
            }

            .rx-card,
            .rx-filter {
                padding: 15px;
            }

            .rx-filter-grid,
            .rx-detail-grid {
                grid-template-columns: 1fr;
            }

            .rx-modal-overlay {
                padding: 10px;
            }

            .rx-modal-header,
            .rx-modal-body,
            .rx-modal-footer {
                padding: 16px;
            }

            .rx-actions .rx-btn {
                flex: 1;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upDonThuoc"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="rx-admin">

                <h2>Quản lý đơn thuốc</h2>

                <div class="rx-subtitle">
                    Tra cứu và theo dõi các đơn thuốc do bác sĩ kê
                </div>

                <!-- THỐNG KÊ -->

                <div class="rx-stats">

                    <div class="rx-stat">
                        <div class="rx-stat-icon rx-blue">📋</div>

                        <div>
                            <div class="rx-stat-label">
                                Tổng đơn thuốc
                            </div>

                            <asp:Label ID="lblTongDonThuoc"
                                runat="server"
                                Text="0"
                                CssClass="rx-stat-value" />
                        </div>
                    </div>

                    <div class="rx-stat">
                        <div class="rx-stat-icon rx-orange">📝</div>

                        <div>
                            <div class="rx-stat-label">
                                Đang kê đơn
                            </div>

                            <asp:Label ID="lblDangKeDon"
                                runat="server"
                                Text="0"
                                CssClass="rx-stat-value" />
                        </div>
                    </div>

                    <div class="rx-stat">
                        <div class="rx-stat-icon rx-green">✔</div>

                        <div>
                            <div class="rx-stat-label">
                                Đã hoàn tất
                            </div>

                            <asp:Label ID="lblHoanTat"
                                runat="server"
                                Text="0"
                                CssClass="rx-stat-value" />
                        </div>
                    </div>

                </div>

                <!-- DANH SÁCH -->

                <div class="rx-card">

                    <h3>📋 Danh sách đơn thuốc</h3>

                    <!-- BỘ LỌC -->

                    <div class="rx-filter">

                        <div class="rx-filter-title">
                            🔎 Tìm kiếm và bộ lọc
                        </div>

                        <div class="rx-filter-grid">

                            <div class="rx-field rx-full">
                                <label>Từ khóa tìm kiếm</label>

                                <asp:TextBox ID="txtTimKiem"
                                    runat="server"
                                    CssClass="rx-control"
                                    placeholder="Nhập tên bệnh nhân hoặc bác sĩ..." />
                            </div>

                            <div class="rx-field">
                                <label>Ngày kê đơn</label>

                                <asp:TextBox ID="txtNgayLoc"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="rx-control" />
                            </div>

                            <div class="rx-field">
                                <label>Bác sĩ phụ trách</label>

                                <asp:DropDownList ID="ddlBacSiLoc"
                                    runat="server"
                                    CssClass="rx-control" />
                            </div>

                            <div class="rx-field">
                                <label>Trạng thái</label>

                                <asp:DropDownList ID="ddlTrangThaiLoc"
                                    runat="server"
                                    CssClass="rx-control">

                                    <asp:ListItem Text="Tất cả trạng thái"
                                        Value="" />

                                    <asp:ListItem Text="Đang kê đơn"
                                        Value="BanNhap" />

                                    <asp:ListItem Text="Đã hoàn tất"
                                        Value="HoanTat" />

                                </asp:DropDownList>
                            </div>

                        </div>

                        <div class="rx-actions">

                            <asp:Button ID="btnTimKiem"
                                runat="server"
                                Text="Tìm kiếm &amp; lọc"
                                CssClass="rx-btn rx-btn-primary"
                                OnClick="btnTimKiem_Click"
                                CausesValidation="false" />

                            <asp:Button ID="btnLamMoi"
                                runat="server"
                                Text="Xem tất cả"
                                CssClass="rx-btn rx-btn-secondary"
                                OnClick="btnLamMoi_Click"
                                CausesValidation="false" />

                        </div>

                    </div>

                    <asp:Label ID="lblThongBao"
                        runat="server"
                        CssClass="rx-message" />

                    <!-- GRIDVIEW -->

                    <div class="rx-table-wrap">

                        <asp:GridView ID="gvDonThuoc"
                            runat="server"
                            AutoGenerateColumns="false"
                            CssClass="rx-table"
                            GridLines="None"
                            AllowPaging="true"
                            PageSize="10"
                            DataKeyNames="MaDonThuoc"
                            EmptyDataText="Không tìm thấy đơn thuốc."
                            OnRowCommand="gvDonThuoc_RowCommand"
                            OnPageIndexChanging="gvDonThuoc_PageIndexChanging">

                            <PagerStyle CssClass="rx-pager" />

                            <Columns>

                                <asp:BoundField
                                    DataField="MaDonThuoc"
                                    HeaderText="Mã đơn" />

                                <asp:BoundField
                                    DataField="MaPhieuKham"
                                    HeaderText="Mã phiếu" />

                                <asp:BoundField
                                    DataField="TenBenhNhan"
                                    HeaderText="Bệnh nhân" />

                                <asp:BoundField
                                    DataField="TenBacSi"
                                    HeaderText="Bác sĩ" />

                                <asp:BoundField
                                    DataField="NgayKeDon"
                                    HeaderText="Ngày kê đơn"
                                    DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                                <asp:TemplateField HeaderText="Trạng thái">

                                    <ItemTemplate>

                                        <span class='<%# LayCssTrangThai(Eval("TrangThai")) %>'>
                                            <%# LayTenTrangThai(Eval("TrangThai")) %>
                                        </span>

                                    </ItemTemplate>

                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Thao tác">

                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnXem"
                                            runat="server"
                                            Text="👁 Xem chi tiết"
                                            CommandName="XemDon"
                                            CommandArgument='<%# Eval("MaDonThuoc") %>'
                                            CssClass="rx-view"
                                            CausesValidation="false" />

                                    </ItemTemplate>

                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                </div>

            </div>

            <!-- POPUP CHI TIẾT -->

            <asp:Panel ID="pnlChiTiet"
                runat="server"
                Visible="false"
                EnableViewState="false"
                CssClass="rx-modal-overlay">

                <div class="rx-modal"
                    role="dialog"
                    aria-modal="true"
                    aria-labelledby="rxModalTitle">

                    <div class="rx-modal-header">

                        <h3 id="rxModalTitle">
                            📋 Chi tiết đơn thuốc
                        </h3>

                        <asp:Button ID="btnDongPopup"
                            runat="server"
                            Text="×"
                            ToolTip="Đóng popup"
                            CssClass="rx-modal-close"
                            OnClick="btnDongChiTiet_Click"
                            CausesValidation="false" />

                    </div>

                    <div class="rx-modal-body">

                        <h4>Thông tin đơn thuốc</h4>

                        <div class="rx-detail-grid">

                            <div class="rx-field">
                                <label>Mã đơn thuốc</label>

                                <asp:Label ID="lblCTMaDon"
                                    runat="server"
                                    CssClass="rx-detail-value" />
                            </div>

                            <div class="rx-field">
                                <label>Mã phiếu khám</label>

                                <asp:Label ID="lblCTMaPhieu"
                                    runat="server"
                                    CssClass="rx-detail-value" />
                            </div>

                            <div class="rx-field">
                                <label>Bệnh nhân</label>

                                <asp:Label ID="lblCTBenhNhan"
                                    runat="server"
                                    CssClass="rx-detail-value" />
                            </div>

                            <div class="rx-field">
                                <label>Bác sĩ phụ trách</label>

                                <asp:Label ID="lblCTBacSi"
                                    runat="server"
                                    CssClass="rx-detail-value" />
                            </div>

                            <div class="rx-field">
                                <label>Ngày kê đơn</label>

                                <asp:Label ID="lblCTNgayKe"
                                    runat="server"
                                    CssClass="rx-detail-value" />
                            </div>

                            <div class="rx-field">
                                <label>Trạng thái</label>

                                <asp:Label ID="lblCTTrangThai"
                                    runat="server"
                                    CssClass="rx-detail-value" />
                            </div>

                            <div class="rx-field rx-full">
                                <label>Ghi chú</label>

                                <asp:Label ID="lblCTGhiChu"
                                    runat="server"
                                    CssClass="rx-detail-value" />
                            </div>

                        </div>

                        <h4>Danh sách thuốc trong đơn</h4>

                        <div class="rx-table-wrap">

                            <asp:GridView ID="gvChiTiet"
                                runat="server"
                                AutoGenerateColumns="false"
                                GridLines="None"
                                CssClass="rx-table"
                                EmptyDataText="Đơn thuốc chưa có thuốc.">

                                <Columns>

                                    <asp:BoundField
                                        DataField="TenThuoc"
                                        HeaderText="Tên thuốc" />

                                    <asp:BoundField
                                        DataField="DonViTinh"
                                        HeaderText="Đơn vị" />

                                    <asp:BoundField
                                        DataField="SoLuong"
                                        HeaderText="Số lượng" />

                                    <asp:BoundField
                                        DataField="DonGia"
                                        HeaderText="Đơn giá"
                                        NullDisplayText="Chưa có giá lịch sử"
                                        DataFormatString="{0:N2} đ" />

                                    <asp:BoundField
                                        DataField="CachDung"
                                        HeaderText="Cách dùng" />

                                    <asp:BoundField DataField="ThanhTien"
                                        HeaderText="Thành tiền"
                                        NullDisplayText="—"
                                        DataFormatString="{0:N2} đ" />

                                </Columns>

                            </asp:GridView>

                        </div>

                        <div class="rx-total">

                            Tổng tiền theo đơn giá đã lưu:

                            <asp:Label ID="lblCTTongTien"
                                runat="server"
                                CssClass="rx-total-value" />

                        </div>

                    </div>

                    <div class="rx-modal-footer">

                        <asp:Button ID="btnDongChiTiet"
                            runat="server"
                            Text="Đóng"
                            CssClass="rx-btn rx-btn-secondary"
                            OnClick="btnDongChiTiet_Click"
                            CausesValidation="false" />

                    </div>

                </div>

            </asp:Panel>

        </ContentTemplate>

    </asp:UpdatePanel>

    <!-- HIỆU ỨNG LOADING -->

    <asp:UpdateProgress ID="progressDonThuoc"
        runat="server"
        AssociatedUpdatePanelID="upDonThuoc"
        DisplayAfter="300">

        <ProgressTemplate>

            <div class="rx-loading-overlay">

                <div class="rx-loading-box">

                    <div class="rx-spinner"></div>

                    Đang tải dữ liệu...

                </div>

            </div>

        </ProgressTemplate>

    </asp:UpdateProgress>

</asp:Content>
