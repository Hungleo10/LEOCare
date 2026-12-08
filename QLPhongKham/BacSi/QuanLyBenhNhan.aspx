<%@ Page Title="Quản lý bệnh nhân" Language="C#" MasterPageFile="~/BacSi/BacSi.Master" AutoEventWireup="true" CodeBehind="QuanLyBenhNhan.aspx.cs" Inherits="QLPhongKham.BacSi.QuanLyBenhNhan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .patient-page {
            width: 100%;
            color: #243b53;
        }

        .patient-page * {
            box-sizing: border-box;
        }

        /* ================= TIÊU ĐỀ ================= */

        .patient-heading {
            margin-bottom: 25px;
        }

        .patient-heading h1 {
            font-size: 28px;
            font-weight: 700;
            color: #193b50;
            margin: 0 0 8px;
        }

        .patient-heading p {
            color: #64748b;
            font-size: 14px;
            margin: 0;
            line-height: 1.6;
        }

        /* ================= THỐNG KÊ ================= */

        .patient-stats {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px;
            margin-bottom: 25px;
        }

        .patient-stat-card {
            background: #ffffff;
            border: 1px solid #e8edf3;
            border-radius: 16px;
            padding: 22px;
            display: flex;
            align-items: center;
            gap: 16px;
            box-shadow: 0 4px 15px rgba(15, 23, 42, 0.04);
            transition: transform 0.2s ease;
        }

        .patient-stat-card:hover {
            transform: translateY(-3px);
        }

        .patient-stat-icon {
            width: 56px;
            height: 56px;
            flex-shrink: 0;
            border-radius: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 23px;
        }

        .patient-icon-blue {
            background: #e8f2ff;
            color: #2563eb;
        }

        .patient-icon-green {
            background: #e5f8ef;
            color: #059669;
        }

        .patient-icon-orange {
            background: #fff3df;
            color: #d97706;
        }

        .patient-stat-info p {
            color: #64748b;
            font-size: 13px;
            margin: 0 0 7px;
        }

        .patient-stat-number {
            color: #193b50;
            font-size: 29px;
            font-weight: 700;
        }

        /* ================= CARD ================= */

        .patient-card {
            background: #ffffff;
            border: 1px solid #e8edf3;
            border-radius: 16px;
            padding: 24px;
            box-shadow: 0 4px 15px rgba(15, 23, 42, 0.04);
        }

        .patient-card-title {
            display: flex;
            align-items: center;
            gap: 10px;
            margin: 0 0 20px;
            font-size: 19px;
            font-weight: 700;
            color: #193b50;
        }

        /* ================= TÌM KIẾM ================= */

        .patient-search-box {
            background: #f8fafc;
            border: 1px solid #e8edf3;
            border-radius: 12px;
            padding: 18px;
            margin-bottom: 22px;
        }

        .patient-search-label {
            display: block;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 9px;
        }

        .patient-search-row {
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .patient-input-wrap {
            position: relative;
            flex: 1;
            min-width: 0;
        }

        .patient-input-wrap i {
            position: absolute;
            left: 15px;
            top: 50%;
            transform: translateY(-50%);
            color: #94a3b8;
        }

        .patient-input {
            width: 100%;
            height: 44px;
            padding: 0 14px 0 42px;
            border: 1px solid #dbe3ec;
            border-radius: 9px;
            outline: none;
            font-size: 14px;
            background: #ffffff;
        }

        .patient-input:focus {
            border-color: #0d9488;
            box-shadow: 0 0 0 3px rgba(13, 148, 136, 0.1);
        }

        /* ================= BUTTON ================= */

        .patient-btn {
            min-height: 44px;
            padding: 11px 19px;
            border: none;
            border-radius: 9px;
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 7px;
            white-space: nowrap;
            transition: background 0.2s ease;
        }

        .patient-btn-search {
            background: #0d9488;
            color: #ffffff;
        }

        .patient-btn-search:hover {
            background: #0f766e;
        }

        .patient-btn-reset {
            background: #e9eef4;
            color: #475569;
        }

        .patient-btn-reset:hover {
            background: #dce4ed;
        }

        .patient-btn-view {
            background: #e8f5ff;
            color: #0369a1;
            padding: 9px 13px;
            min-height: 36px;
        }

        .patient-btn-view:hover {
            background: #d6edff;
        }

        /* ================= TABLE ================= */

        .patient-table-wrap {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #e8edf3;
            border-radius: 12px;
        }

        .patient-table {
            width: 100%;
            min-width: 850px;
            border-collapse: collapse;
            font-size: 13px;
        }

        .patient-table th {
            background: #f1f5f9;
            color: #475569;
            font-weight: 600;
            padding: 16px 14px;
            text-align: left;
            white-space: nowrap;
            border-bottom: 1px solid #e2e8f0;
        }

        .patient-table td {
            padding: 16px 14px;
            border-bottom: 1px solid #edf2f7;
            vertical-align: middle;
        }

        .patient-table tr:last-child td {
            border-bottom: none;
        }

        .patient-table tr:hover td {
            background: #f8fafc;
        }

        .patient-name-cell {
            display: flex;
            align-items: center;
            gap: 11px;
        }

        .patient-avatar {
            width: 40px;
            height: 40px;
            flex-shrink: 0;
            border-radius: 50%;
            background: #e6f4f2;
            color: #0d9488;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 17px;
        }

        .patient-name {
            font-weight: 600;
            color: #193b50;
            margin-bottom: 4px;
        }

        .patient-code {
            color: #94a3b8;
            font-size: 12px;
        }

        .patient-visit-count {
            background: #e8f2ff;
            color: #2563eb;
            font-weight: 600;
            border-radius: 7px;
            padding: 6px 11px;
            display: inline-block;
        }

        /* ================= PHÂN TRANG ================= */

        .patient-pager td {
            padding: 15px 10px;
            background: #ffffff;
        }

        .patient-pager table {
            margin: auto;
        }

        .patient-pager table td {
            border: none;
            padding: 3px;
        }

        .patient-pager a,
        .patient-pager span {
            display: inline-block;
            padding: 8px 12px;
            border-radius: 7px;
            text-decoration: none;
        }

        .patient-pager a {
            background: #f1f5f9;
            color: #475569;
        }

        .patient-pager span {
            background: #0d9488;
            color: #ffffff;
        }

        /* ================= THÔNG BÁO ================= */

        .patient-message {
            display: block;
            color: #b45309;
            font-size: 14px;
            margin-bottom: 15px;
        }

        .patient-message:empty {
            display: none;
        }

        .patient-empty {
            text-align: center;
            padding: 45px 20px;
            color: #64748b;
        }

        .patient-empty i {
            font-size: 40px;
            color: #cbd5e1;
            margin-bottom: 15px;
        }

        /* ================= POPUP HỒ SƠ ================= */

        .patient-modal-overlay {
            position: fixed;
            inset: 0;
            z-index: 9999;
            background: rgba(15, 23, 42, 0.55);
            backdrop-filter: blur(3px);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }

        .patient-modal {
            background: #ffffff;
            width: 100%;
            max-width: 800px;
            max-height: 90vh;
            overflow-y: auto;
            border-radius: 18px;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.18);
        }

        .patient-modal-header {
            padding: 22px 25px;
            border-bottom: 1px solid #e8edf3;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 15px;
        }

        .patient-modal-header h2 {
            margin: 0;
            color: #193b50;
            font-size: 21px;
        }

        .patient-modal-close {
            border: none;
            background: #f1f5f9;
            color: #64748b;
            border-radius: 50%;
            width: 35px;
            height: 35px;
            display: flex;
            align-items: center;
            justify-content: center;
            text-decoration: none;
            cursor: pointer;
        }

        .patient-modal-body {
            padding: 25px;
        }

        .patient-profile-banner {
            background: #f0f9f8;
            border-radius: 12px;
            padding: 20px;
            display: flex;
            align-items: center;
            gap: 15px;
            margin-bottom: 22px;
        }

        .patient-profile-avatar {
            width: 65px;
            height: 65px;
            flex-shrink: 0;
            border-radius: 50%;
            background: #d5efeb;
            color: #0d9488;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 27px;
        }

        .patient-profile-name {
            font-size: 21px;
            font-weight: 700;
            color: #193b50;
            overflow-wrap: anywhere;
        }

        .patient-detail-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 16px;
        }

        .patient-detail-item {
            padding: 16px;
            background: #f8fafc;
            border: 1px solid #e8edf3;
            border-radius: 10px;
            overflow-wrap: anywhere;
        }

        .patient-detail-label {
            display: block;
            color: #64748b;
            font-size: 12px;
            margin-bottom: 8px;
        }

        .patient-detail-value {
            font-weight: 600;
            color: #193b50;
            font-size: 14px;
        }

        .patient-modal-footer {
            display: flex;
            justify-content: flex-end;
            padding: 18px 25px;
            border-top: 1px solid #e8edf3;
        }

        /* ================= RESPONSIVE ================= */

        @media (max-width: 1100px) {
            .patient-stats {
                gap: 12px;
            }

            .patient-stat-card {
                padding: 16px;
                gap: 12px;
            }

            .patient-stat-icon {
                width: 45px;
                height: 45px;
                font-size: 19px;
            }
        }

        @media (max-width: 768px) {
            .patient-stats {
                grid-template-columns: 1fr;
            }

            .patient-heading h1 {
                font-size: 23px;
            }

            .patient-card {
                padding: 16px;
            }

            .patient-search-row {
                flex-wrap: wrap;
            }

            .patient-input-wrap {
                flex-basis: 100%;
            }

            .patient-search-row .patient-btn {
                flex: 1;
            }
        }

        @media (max-width: 576px) {
            .patient-detail-grid {
                grid-template-columns: 1fr;
            }

            .patient-modal-overlay {
                padding: 10px;
            }

            .patient-modal-header,
            .patient-modal-body,
            .patient-modal-footer {
                padding: 16px;
            }

            .patient-profile-name {
                font-size: 18px;
            }

            .patient-profile-banner {
                padding: 14px;
            }
        }

        .patient-modal { max-width: 960px; }
        .patient-tabs { display:flex; gap:8px; flex-wrap:wrap; margin-bottom:20px; }
        .patient-tabs a { flex:1; white-space:normal; text-align:center; }
        .patient-record { border:1px solid #e2e8f0; border-radius:12px; padding:16px; margin-bottom:12px; overflow-wrap:anywhere; }
        .patient-record summary { cursor:pointer; font-weight:600; color:#193b50; padding:8px 0; }
        .patient-record p { white-space:pre-wrap; line-height:1.6; margin:8px 0; }
        .patient-rx-table { min-width:520px; }
        @media(max-width:576px) { .patient-tabs a { flex-basis:100%; } .patient-record { padding:12px; } }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="upQuanLyBenhNhan"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="patient-page">

                <!-- TIÊU ĐỀ -->
                <div class="patient-heading">
                    <h1>Quản lý bệnh nhân</h1>
                    <p>
                        Theo dõi thông tin và lịch sử khám bệnh
                        của các bệnh nhân bạn đã phụ trách.
                    </p>
                </div>

                <!-- THỐNG KÊ -->
                <div class="patient-stats">

                    <div class="patient-stat-card">
                        <div class="patient-stat-icon patient-icon-blue">
                            <i class="fa-solid fa-users"></i>
                        </div>

                        <div class="patient-stat-info">
                            <p>Tổng bệnh nhân</p>
                            <asp:Label ID="lblTongBenhNhan"
                                runat="server"
                                CssClass="patient-stat-number"
                                Text="0" />
                        </div>
                    </div>

                    <div class="patient-stat-card">
                        <div class="patient-stat-icon patient-icon-green">
                            <i class="fa-solid fa-calendar-days"></i>
                        </div>

                        <div class="patient-stat-info">
                            <p>Bệnh nhân tháng này</p>
                            <asp:Label ID="lblBenhNhanThangNay"
                                runat="server"
                                CssClass="patient-stat-number"
                                Text="0" />
                        </div>
                    </div>

                    <div class="patient-stat-card">
                        <div class="patient-stat-icon patient-icon-orange">
                            <i class="fa-solid fa-stethoscope"></i>
                        </div>

                        <div class="patient-stat-info">
                            <p>Tổng lượt khám</p>
                            <asp:Label ID="lblTongLuotKham"
                                runat="server"
                                CssClass="patient-stat-number"
                                Text="0" />
                        </div>
                    </div>

                </div>

                <!-- DANH SÁCH BỆNH NHÂN -->
                <div class="patient-card">

                    <h2 class="patient-card-title">
                        <i class="fa-solid fa-list-ul"></i>
                        Danh sách bệnh nhân
                    </h2>

                    <!-- TÌM KIẾM -->
                    <asp:Panel ID="pnlTimKiem"
                        runat="server"
                        DefaultButton="btnTimKiem"
                        CssClass="patient-search-box">

                        <asp:Label runat="server"
                            AssociatedControlID="txtTimKiem"
                            CssClass="patient-search-label"
                            Text="Tìm kiếm bệnh nhân" />

                        <div class="patient-search-row">

                            <div class="patient-input-wrap">
                                <i class="fa-solid fa-magnifying-glass"></i>

                                <asp:TextBox ID="txtTimKiem"
                                    runat="server"
                                    MaxLength="100"
                                    CssClass="patient-input"
                                    placeholder="Nhập họ tên hoặc số điện thoại..." />
                            </div>

                            <asp:LinkButton ID="btnTimKiem"
                                runat="server"
                                CssClass="patient-btn patient-btn-search"
                                CausesValidation="false"
                                OnClick="btnTimKiem_Click">

                                <i class="fa-solid fa-magnifying-glass"></i>
                                Tìm kiếm

                            </asp:LinkButton>

                            <asp:LinkButton ID="btnLamMoi"
                                runat="server"
                                CssClass="patient-btn patient-btn-reset"
                                CausesValidation="false"
                                OnClick="btnLamMoi_Click">

                                <i class="fa-solid fa-rotate-right"></i>
                                Xem tất cả

                            </asp:LinkButton>

                        </div>
                    </asp:Panel>

                    <asp:Label ID="lblThongBao"
                        runat="server"
                        CssClass="patient-message" />

                    <!-- GRIDVIEW -->
                    <div class="patient-table-wrap">

                        <asp:GridView ID="gvBenhNhan"
                            runat="server"
                            AutoGenerateColumns="false"
                            CssClass="patient-table"
                            GridLines="None"
                            DataKeyNames="MaBenhNhan"
                            AllowPaging="true"
                            PageSize="10"
                            OnPageIndexChanging="gvBenhNhan_PageIndexChanging"
                            OnRowCommand="gvBenhNhan_RowCommand">

                            <PagerStyle CssClass="patient-pager" />
                            <PagerSettings Mode="NumericFirstLast"
                                FirstPageText="«"
                                LastPageText="»" />

                            <Columns>

                                <asp:TemplateField HeaderText="Bệnh nhân">
                                    <ItemTemplate>

                                        <div class="patient-name-cell">

                                            <div class="patient-avatar">
                                                <i class="fa-solid fa-user"></i>
                                            </div>

                                            <div>
                                                <div class="patient-name">
                                                    <%#: Eval("HoTen") %>
                                                </div>

                                                <div class="patient-code">
                                                    BN<%#: Eval("MaBenhNhan") %>
                                                </div>
                                            </div>

                                        </div>

                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField
                                    DataField="NgaySinh"
                                    HeaderText="Ngày sinh"
                                    DataFormatString="{0:dd/MM/yyyy}"
                                    NullDisplayText="Chưa cập nhật" />

                                <asp:BoundField
                                    DataField="GioiTinh"
                                    HeaderText="Giới tính" />

                                <asp:BoundField
                                    DataField="SoDienThoai"
                                    HeaderText="Số điện thoại" />

                                <asp:TemplateField HeaderText="Lượt khám">
                                    <ItemTemplate>
                                        <span class="patient-visit-count">
                                            <%#: Eval("SoLuotKham") %> lượt
                                        </span>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField
                                    DataField="NgayKhamGanNhat"
                                    HeaderText="Khám gần nhất"
                                    DataFormatString="{0:dd/MM/yyyy}"
                                    NullDisplayText="Chưa có" />

                                <asp:TemplateField HeaderText="Thao tác">
                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnXemHoSo"
                                            runat="server"
                                            CssClass="patient-btn patient-btn-view"
                                            CommandName="XemHoSo"
                                            CommandArgument='<%# Eval("MaBenhNhan") %>'
                                            CausesValidation="false">

                                            <i class="fa-solid fa-eye"></i>
                                            Xem hồ sơ

                                        </asp:LinkButton>

                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                            <EmptyDataTemplate>
                                <div class="patient-empty">
                                    <i class="fa-solid fa-users-slash"></i>
                                    <h3>Không tìm thấy bệnh nhân</h3>
                                    <p>Chưa có bệnh nhân phù hợp với điều kiện tìm kiếm.</p>
                                </div>
                            </EmptyDataTemplate>

                        </asp:GridView>

                    </div>
                </div>
            </div>

            <!-- POPUP HỒ SƠ BỆNH NHÂN -->
            <asp:Panel ID="pnlHoSo"
                runat="server"
                Visible="false"
                EnableViewState="false"
                CssClass="patient-modal-overlay">

                <div class="patient-modal"
                    role="dialog"
                    aria-modal="true"
                    aria-label="Hồ sơ bệnh nhân">

                    <div class="patient-modal-header">

                        <h2>
                            <i class="fa-solid fa-address-card"></i>
                            Hồ sơ bệnh nhân
                        </h2>

                        <asp:LinkButton ID="btnDongPopup"
                            runat="server"
                            CssClass="patient-modal-close"
                            CausesValidation="false"
                            aria-label="Đóng hồ sơ"
                            OnClick="btnDongHoSo_Click">

                            <i class="fa-solid fa-xmark"></i>

                        </asp:LinkButton>

                    </div>

                    <div class="patient-modal-body">

                        <div class="patient-profile-banner">

                            <div class="patient-profile-avatar">
                                <i class="fa-solid fa-user"></i>
                            </div>

                            <div>
                                <asp:Label ID="lblHoSoHoTen"
                                    runat="server"
                                    CssClass="patient-profile-name" />

                                <div class="patient-code">
                                    Mã bệnh nhân:
                                    <asp:Label ID="lblHoSoMaBenhNhan"
                                        runat="server" />
                                </div>
                            </div>

                        </div>

                        <asp:HiddenField ID="hfMaBenhNhan" runat="server" />
                        <div class="patient-tabs">
                            <asp:LinkButton ID="btnTabThongTin" runat="server" CommandArgument="info" OnClick="btnTab_Click" CausesValidation="false" CssClass="patient-btn patient-btn-search">Thông tin</asp:LinkButton>
                            <asp:LinkButton ID="btnTabLichSu" runat="server" CommandArgument="history" OnClick="btnTab_Click" CausesValidation="false" CssClass="patient-btn patient-btn-reset">Lịch sử khám</asp:LinkButton>
                            <asp:LinkButton ID="btnTabDonThuoc" runat="server" CommandArgument="rx" OnClick="btnTab_Click" CausesValidation="false" CssClass="patient-btn patient-btn-reset">Đơn thuốc</asp:LinkButton>
                        </div>
                        <asp:Panel ID="pnlThongTin" runat="server">
                        <div class="patient-detail-grid">

                            <div class="patient-detail-item">
                                <span class="patient-detail-label">
                                    Ngày sinh
                                </span>
                                <asp:Label ID="lblHoSoNgaySinh"
                                    runat="server"
                                    CssClass="patient-detail-value" />
                            </div>

                            <div class="patient-detail-item">
                                <span class="patient-detail-label">
                                    Giới tính
                                </span>
                                <asp:Label ID="lblHoSoGioiTinh"
                                    runat="server"
                                    CssClass="patient-detail-value" />
                            </div>

                            <div class="patient-detail-item">
                                <span class="patient-detail-label">
                                    Số điện thoại
                                </span>
                                <asp:Label ID="lblHoSoSoDienThoai"
                                    runat="server"
                                    CssClass="patient-detail-value" />
                            </div>

                            <div class="patient-detail-item">
                                <span class="patient-detail-label">
                                    Tổng lượt khám với bạn
                                </span>
                                <asp:Label ID="lblHoSoSoLuotKham"
                                    runat="server"
                                    CssClass="patient-detail-value" />
                            </div>

                            <div class="patient-detail-item">
                                <span class="patient-detail-label">
                                    Lượt khám tháng này
                                </span>
                                <asp:Label ID="lblHoSoLuotKhamThangNay"
                                    runat="server"
                                    CssClass="patient-detail-value" />
                            </div>

                            <div class="patient-detail-item">
                                <span class="patient-detail-label">
                                    Ngày khám gần nhất
                                </span>
                                <asp:Label ID="lblHoSoNgayKhamGanNhat"
                                    runat="server"
                                    CssClass="patient-detail-value" />
                            </div>

                        </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlLichSu" runat="server" Visible="false">
                            <asp:Label ID="lblLichSuTrong" runat="server" CssClass="patient-message" />
                            <asp:Repeater ID="rptLichSu" runat="server">
                                <ItemTemplate>
                                    <details class="patient-record">
                                        <summary>Phiếu khám #<%#: Eval("MaPhieuKham") %> — <%#: Eval("NgayKham", "{0:dd/MM/yyyy HH:mm}") %></summary>
                                        <strong>Triệu chứng</strong><p><%#: Eval("TrieuChung") %></p>
                                        <strong>Chẩn đoán</strong><p><%#: Eval("ChanDoan") %></p>
                                        <strong>Ghi chú</strong><p><%#: Eval("GhiChu") %></p>
                                    </details>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                        <asp:Panel ID="pnlDonThuoc" runat="server" Visible="false">
                            <asp:Label ID="lblDonThuocTrong" runat="server" CssClass="patient-message" />
                            <asp:Repeater ID="rptDonThuoc" runat="server" OnItemDataBound="rptDonThuoc_ItemDataBound">
                                <ItemTemplate>
                                    <details class="patient-record">
                                        <summary>Đơn #<%#: Eval("MaDonThuoc") %> — <%#: Eval("NgayKeDon", "{0:dd/MM/yyyy}") %> — <%#: TenTrangThai(Eval("TrangThai")) %></summary>
                                        <p>Phiếu khám #<%#: Eval("MaPhieuKham") %></p>
                                        <p>Ghi chú: <%#: Eval("GhiChu") %></p>
                                        <div class="patient-table-wrap">
                                            <asp:GridView ID="gvThuoc" runat="server" AutoGenerateColumns="false" CssClass="patient-table patient-rx-table" GridLines="None" EmptyDataText="Chưa có thuốc trong đơn.">
                                                <Columns>
                                                    <asp:BoundField DataField="TenThuoc" HeaderText="Tên thuốc" />
                                                    <asp:BoundField DataField="DonViTinh" HeaderText="Đơn vị" />
                                                    <asp:BoundField DataField="SoLuong" HeaderText="Số lượng" />
                                                    <asp:BoundField DataField="CachDung" HeaderText="Cách dùng đã lưu" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                    </details>
                                </ItemTemplate>
                            </asp:Repeater>
                        </asp:Panel>
                    </div>

                    <div class="patient-modal-footer">

                        <asp:LinkButton ID="btnDongHoSo"
                            runat="server"
                            CssClass="patient-btn patient-btn-reset"
                            CausesValidation="false"
                            OnClick="btnDongHoSo_Click">

                            Đóng hồ sơ

                        </asp:LinkButton>

                    </div>

                </div>
            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>

    <!-- HIỆU ỨNG LOADING AJAX -->
    <asp:UpdateProgress ID="progressBenhNhan"
        runat="server"
        AssociatedUpdatePanelID="upQuanLyBenhNhan"
        DisplayAfter="300">

        <ProgressTemplate>
            <div class="bs-loading-overlay">
                <div class="bs-loading-box">
                    <div class="bs-spinner"></div>
                    <span>Đang xử lý...</span>
                </div>
            </div>
        </ProgressTemplate>

    </asp:UpdateProgress>

    <script>
        (function () {
            "use strict";

            function dangKyDonDuLieuKhiLoi() {
                var ajax = window.Sys && window.Sys.WebForms;
                if (!ajax) {
                    return;
                }

                ajax.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    // Nếu request lỗi trước handler, trình duyệt không nhận được bản cập nhật panel.
                    if (!args.get_error()) {
                        return;
                    }

                    var panel = document.getElementById("<%= upQuanLyBenhNhan.ClientID %>");
                    if (panel) {
                        panel.textContent = "Không thể tải dữ liệu bệnh án.";
                    }
                });
            }

            if (document.readyState === "loading") {
                document.addEventListener("DOMContentLoaded", dangKyDonDuLieuKhiLoi);
            } else {
                dangKyDonDuLieuKhiLoi();
            }
        })();
    </script>

</asp:Content>
