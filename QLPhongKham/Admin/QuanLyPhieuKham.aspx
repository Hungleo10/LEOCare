
<%@ Page Title="Quản lý phiếu khám" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyPhieuKham.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyPhieuKham" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .exam-page {
            padding: 25px;
            color: #263449;
            font-family: Arial, sans-serif;
        }

        .exam-header {
            margin-bottom: 24px;
        }

        .exam-title {
            font-size: 25px;
            font-weight: 700;
            color: #172b4d;
            margin: 0;
        }

        .exam-subtitle {
            color: #8492a6;
            font-size: 13px;
            margin-top: 7px;
        }

        .exam-card {
            background: #fff;
            border-radius: 13px;
            padding: 24px;
            margin-bottom: 22px;
            box-shadow: 0 3px 15px rgba(31, 45, 61, .06);
            border: 1px solid #edf0f5;
        }

        .exam-card-heading {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 22px;
        }

        .exam-icon {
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

        .exam-card-heading h3 {
            font-size: 17px;
            font-weight: 700;
            margin: 0;
            color: #263449;
        }

        .exam-card-heading p {
            font-size: 12px;
            color: #98a2b3;
            margin: 5px 0 0;
        }

        .exam-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .exam-field {
            min-width: 0;
        }

        .exam-field label {
            display: block;
            font-size: 13px;
            font-weight: 600;
            color: #475467;
            margin-bottom: 8px;
        }

        .exam-info {
            display: block;
            width: 100%;
            min-height: 44px;
            box-sizing: border-box;
            padding: 13px;
            border: 1px solid #e5eaf0;
            border-radius: 8px;
            background: #f8fafc;
            color: #344054;
            font-size: 14px;
        }

        .exam-control {
            width: 100%;
            min-height: 44px;
            box-sizing: border-box;
            padding: 12px 13px;
            border: 1px solid #dce2ea;
            border-radius: 8px;
            font-family: Arial, sans-serif;
            font-size: 14px;
            outline: none;
        }

        .exam-control:focus {
            border-color: #3984df;
            box-shadow: 0 0 0 3px rgba(57, 132, 223, .12);
        }

        .exam-textarea {
            min-height: 110px;
            resize: vertical;
        }

        .exam-full {
            grid-column: 1 / -1;
        }

        .exam-message {
            display: block;
            padding: 11px 14px;
            border-radius: 8px;
            margin-bottom: 18px;
            font-size: 13px;
            font-weight: 600;
            background: #edf5ff;
            color: #2878d0;
        }

        .exam-message:empty {
            display: none;
        }

        .exam-actions {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-top: 23px;
        }

        .exam-btn {
            display: inline-block;
            border: none;
            border-radius: 8px;
            padding: 11px 19px;
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            text-decoration: none;
        }

        .exam-btn:hover {
            opacity: .9;
        }

        .exam-btn-save {
            background: #16865b;
            color: white;
        }

        .exam-btn-back {
            background: #edf1f5;
            color: #475467;
        }

        /* TÌM KIẾM */
        .exam-search {
            display: flex;
            gap: 10px;
            flex-wrap: wrap;
            margin-bottom: 20px;
        }

        .exam-search input {
            flex: 1;
            min-width: 220px;
        }

        .exam-btn-search {
            background: #2878d0;
            color: white;
        }

        .exam-btn-reset {
            background: #edf1f5;
            color: #475467;
        }

        /* GRIDVIEW */
        .exam-table-wrapper {
            width: 100%;
            overflow-x: auto;
        }

        .exam-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 700px;
            font-size: 13px;
        }

        .exam-table th {
            background: #f3f6fa;
            color: #344054;
            font-weight: 700;
            padding: 13px 12px;
            text-align: left;
            border: 1px solid #e5eaf0;
            white-space: nowrap;
        }

        .exam-table td {
            padding: 13px 12px;
            border: 1px solid #e5eaf0;
            color: #475467;
            vertical-align: middle;
        }

        .exam-table tr:hover td {
            background: #f8fafc;
        }

        .exam-table a {
            text-decoration: none;
            margin-right: 8px;
        }

        .exam-btn-edit {
            color: #2878d0;
            font-weight: 600;
        }

        .exam-btn-delete {
            color: #dc3545;
            font-weight: 600;
        }

        .exam-pager {
            padding: 14px;
            text-align: center;
        }

        .exam-pager a,
        .exam-pager span {
            display: inline-block;
            padding: 7px 12px;
            margin: 2px;
            border-radius: 6px;
            text-decoration: none;
        }

        .exam-pager a {
            background: #edf1f5;
            color: #344054;
        }

        .exam-pager span {
            background: #2878d0;
            color: white;
        }
        /* =========================
   POPUP CHI TIẾT PHIẾU KHÁM
   ========================= */

        .exam-modal-overlay {
            position: fixed;
            inset: 0;
            z-index: 9999;
            background: rgba(15, 23, 42, .55);
            backdrop-filter: blur(3px);
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            box-sizing: border-box;
        }

        .exam-modal {
            width: 100%;
            max-width: 850px;
            max-height: 90vh;
            overflow-y: auto;
            background: #fff;
            border-radius: 16px;
            box-shadow: 0 20px 60px rgba(0, 0, 0, .2);
        }

        .exam-modal-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 15px;
            padding: 22px 25px;
            border-bottom: 1px solid #e5eaf0;
        }

        .exam-modal-header h3 {
            margin: 0;
            font-size: 20px;
            color: #172b4d;
        }

        .exam-modal-close {
            border: none;
            background: #edf1f5;
            color: #475467;
            width: 35px;
            height: 35px;
            border-radius: 8px;
            font-size: 20px;
            cursor: pointer;
            flex-shrink: 0;
        }

        .exam-modal-body {
            padding: 25px;
        }

        .exam-modal-section {
            margin-bottom: 24px;
        }

        .exam-modal-section h4 {
            font-size: 15px;
            color: #2878d0;
            margin: 0 0 16px;
            padding-bottom: 10px;
            border-bottom: 1px solid #edf0f5;
        }

        .exam-detail-content {
            display: block;
            background: #f8fafc;
            border: 1px solid #e5eaf0;
            border-radius: 8px;
            padding: 14px;
            min-height: 45px;
            line-height: 1.7;
            color: #344054;
            white-space: pre-wrap;
            overflow-wrap: anywhere;
        }

        .exam-modal-footer {
            display: flex;
            justify-content: flex-end;
            padding: 18px 25px;
            border-top: 1px solid #e5eaf0;
        }
        /* =========================
           THỐNG KÊ PHIẾU KHÁM
           ========================= */

        .exam-stats {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px;
            margin-bottom: 24px;
        }

        .exam-stat-card {
            display: flex;
            align-items: center;
            gap: 16px;
            background: #fff;
            padding: 22px;
            border-radius: 13px;
            border: 1px solid #edf0f5;
            box-shadow: 0 3px 15px rgba(31, 45, 61, .06);
        }

        .exam-stat-icon {
            width: 52px;
            height: 52px;
            flex-shrink: 0;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 24px;
        }

        .exam-stat-blue {
            background: #eaf3ff;
            color: #2878d0;
        }

        .exam-stat-green {
            background: #e8f7ef;
            color: #16865b;
        }

        .exam-stat-purple {
            background: #f1eafd;
            color: #8054c7;
        }

        .exam-stat-label {
            font-size: 13px;
            font-weight: 500;
            color: #667085;
            margin-bottom: 7px;
        }

        .exam-stat-value {
            display: block;
            font-size: 28px;
            font-weight: 700;
            color: #172b4d;
        }
        /* =========================
           BỘ LỌC PHIẾU KHÁM
           ========================= */

        .exam-filter-box {
            background: #f8fafc;
            border: 1px solid #e5eaf0;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 22px;
        }

        .exam-filter-title {
            font-size: 15px;
            font-weight: 700;
            color: #344054;
            margin-bottom: 18px;
        }

        .exam-filter-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 18px;
        }

        .exam-filter-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 20px;
        }

        .exam-filter-actions .exam-btn {
            width: auto;
            min-width: 130px;
            min-height: 42px;
        }

        @media (max-width: 576px) {
            .exam-filter-grid {
                grid-template-columns: 1fr;
            }

            .exam-filter-box {
                padding: 15px;
            }

            .exam-filter-actions .exam-btn {
                flex: 1;
            }
        }
        @media (max-width: 992px) {
            .exam-stat-card {
                padding: 16px;
                gap: 12px;
            }

            .exam-stat-value {
                font-size: 24px;
            }
        }

        @media (max-width: 768px) {
            .exam-stats {
                grid-template-columns: 1fr;
                gap: 12px;
            }
        }
        @media (max-width: 576px) {
            .exam-modal-overlay {
                padding: 10px;
            }

            .exam-modal-header,
            .exam-modal-body,
            .exam-modal-footer {
                padding: 16px;
            }

            .exam-modal-header h3 {
                font-size: 17px;
            }

            .exam-modal {
                max-height: 92vh;
            }
        }

        @media (max-width: 768px) {
            .exam-page {
                padding: 14px;
            }

            .exam-card {
                padding: 17px;
            }

            .exam-grid {
                grid-template-columns: 1fr;
                gap: 16px;
            }

            .exam-full {
                grid-column: auto;
            }

            .exam-title {
                font-size: 21px;
            }

            .exam-search {
                flex-direction: column;
            }

            .exam-search input {
                width: 100%;
            }
        }
    </style>

    <div class="exam-page">

        <!-- HEADER -->
        <div class="exam-header">
            <h2 class="exam-title">Quản lý phiếu khám</h2>

            <div class="exam-subtitle">
                Tra cứu và theo dõi kết quả khám bệnh của bệnh nhân
            </div>
        </div>

        <asp:UpdatePanel ID="upPhieuKham"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

                <asp:Label ID="lblThongBao"
                    runat="server"
                    CssClass="exam-message" />
                <!-- THỐNG KÊ PHIẾU KHÁM -->

                <div class="exam-stats">

                    <!-- TỔNG PHIẾU KHÁM -->
                    <div class="exam-stat-card">

                        <div class="exam-stat-icon exam-stat-blue">
                            📋
                        </div>

                        <div>
                            <div class="exam-stat-label">
                                Tổng phiếu khám
                            </div>

                            <asp:Label ID="lblTongPhieuKham"
                                runat="server"
                                Text="0"
                                CssClass="exam-stat-value" />
                        </div>

                    </div>

                    <!-- KHÁM HÔM NAY -->
                    <div class="exam-stat-card">

                        <div class="exam-stat-icon exam-stat-green">
                            📅
                        </div>

                        <div>
                            <div class="exam-stat-label">
                                Khám hôm nay
                            </div>

                            <asp:Label ID="lblKhamHomNay"
                                runat="server"
                                Text="0"
                                CssClass="exam-stat-value" />
                        </div>

                    </div>

                    <!-- KHÁM THÁNG NÀY -->
                    <div class="exam-stat-card">

                        <div class="exam-stat-icon exam-stat-purple">
                            📊
                        </div>

                        <div>
                            <div class="exam-stat-label">
                                Khám tháng này
                            </div>

                            <asp:Label ID="lblKhamThangNay"
                                runat="server"
                                Text="0"
                                CssClass="exam-stat-value" />
                        </div>

                    </div>

                </div>
                <!-- DANH SÁCH PHIẾU KHÁM -->
                <div class="exam-card">

                    <div class="exam-card-heading">
                        <div class="exam-icon">📋</div>

                        <div>
                            <h3>Danh sách phiếu khám</h3>
                            <p>Tra cứu và quản lý các phiếu khám đã lập</p>
                        </div>
                    </div>

                    
                    <!-- TÌM KIẾM VÀ BỘ LỌC -->

                    <div class="exam-filter-box">

                        <div class="exam-filter-title">
                            🔎 Tìm kiếm và bộ lọc
                        </div>

                        <div class="exam-filter-grid">

                            <!-- TỪ KHÓA -->
                            <div class="exam-field exam-full">

                                <label>Từ khóa tìm kiếm</label>

                                <asp:TextBox ID="txtTimKiem"
                                    runat="server"
                                    CssClass="exam-control"
                                    placeholder="Nhập tên bệnh nhân hoặc bác sĩ..." />

                            </div>

                            <!-- NGÀY KHÁM -->
                            <div class="exam-field">

                                <label>Ngày khám</label>

                                <asp:TextBox ID="txtNgayLoc"
                                    runat="server"
                                    TextMode="Date"
                                    CssClass="exam-control" />

                            </div>

                            <!-- BÁC SĨ -->
                            <div class="exam-field">

                                <label>Bác sĩ phụ trách</label>

                                <asp:DropDownList ID="ddlBacSiLoc"
                                    runat="server"
                                    CssClass="exam-control" />

                            </div>

                        </div>

                        <div class="exam-filter-actions">

                            <asp:Button ID="btnTimKiem"
                                runat="server"
                                Text="Tìm kiếm &amp; lọc"
                                CssClass="exam-btn exam-btn-search"
                                CausesValidation="false"
                                OnClick="btnTimKiem_Click" />

                            <asp:Button ID="btnLamMoi"
                                runat="server"
                                Text="Xem tất cả"
                                CssClass="exam-btn exam-btn-reset"
                                CausesValidation="false"
                                OnClick="btnLamMoi_Click" />

                        </div>

                    </div>

                    <!-- GRIDVIEW -->
                    <div class="exam-table-wrapper">

                        <asp:GridView ID="gvPhieuKham"
                            runat="server"
                            AutoGenerateColumns="False"
                            CssClass="exam-table"
                            DataKeyNames="MaPhieuKham"
                            EmptyDataText="Chưa có phiếu khám nào."
                            AllowPaging="True"
                            PageSize="10"
                            OnPageIndexChanging="gvPhieuKham_PageIndexChanging"
                            OnRowCommand="gvPhieuKham_RowCommand"
                            PagerStyle-CssClass="exam-pager">

                            <Columns>

                                <asp:BoundField
                                    DataField="MaPhieuKham"
                                    HeaderText="Mã phiếu" />

                                <asp:BoundField
                                    DataField="MaLichHen"
                                    HeaderText="Mã lịch hẹn" />

                                <asp:BoundField
                                    DataField="TenBenhNhan"
                                    HeaderText="Bệnh nhân" />

                                <asp:BoundField
                                    DataField="TenBacSi"
                                    HeaderText="Bác sĩ" />

                                <asp:BoundField
                                    DataField="NgayKham"
                                    HeaderText="Ngày khám"
                                    DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                                <asp:TemplateField HeaderText="Thao tác">
                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnXem"
                                            runat="server"
                                            Text="👁 Xem chi tiết"
                                            CommandName="XemPhieu"
                                            CommandArgument='<%# Eval("MaPhieuKham") %>'
                                            CausesValidation="false"
                                            CssClass="exam-btn-edit" />

                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>

                </div>
                <!-- POPUP CHI TIẾT PHIẾU KHÁM -->

                <asp:Panel ID="pnlChiTiet"
                    runat="server"
                    Visible="false"
                    CssClass="exam-modal-overlay">

                    <div class="exam-modal"
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="examModalTitle">

                        <!-- HEADER -->
                        <div class="exam-modal-header">

                            <div>
                                <h3 id="examModalTitle">
                                    📋 Chi tiết phiếu khám
                                </h3>

                                <div class="exam-subtitle">
                                    Kết quả khám do bác sĩ ghi nhận
                                </div>
                            </div>

                            <asp:Button ID="btnDongPopup"
                                runat="server"
                                Text="×"
                                ToolTip="Đóng chi tiết phiếu khám"
                                CssClass="exam-modal-close"
                                CausesValidation="false"
                                OnClick="btnDongChiTiet_Click" />

                        </div>

                        <!-- BODY -->
                        <div class="exam-modal-body">

                            <!-- THÔNG TIN CHUNG -->
                            <div class="exam-modal-section">

                                <h4>Thông tin chung</h4>

                                <div class="exam-grid">

                                    <div class="exam-field">
                                        <label>Mã phiếu khám</label>
                                        <asp:Label ID="lblCTMaPhieuKham"
                                            runat="server"
                                            CssClass="exam-info" />
                                    </div>

                                    <div class="exam-field">
                                        <label>Mã lịch hẹn</label>
                                        <asp:Label ID="lblCTMaLichHen"
                                            runat="server"
                                            CssClass="exam-info" />
                                    </div>

                                    <div class="exam-field">
                                        <label>Bệnh nhân</label>
                                        <asp:Label ID="lblCTBenhNhan"
                                            runat="server"
                                            CssClass="exam-info" />
                                    </div>

                                    <div class="exam-field">
                                        <label>Bác sĩ phụ trách</label>
                                        <asp:Label ID="lblCTBacSi"
                                            runat="server"
                                            CssClass="exam-info" />
                                    </div>

                                    <div class="exam-field exam-full">
                                        <label>Thời gian khám</label>
                                        <asp:Label ID="lblCTNgayKham"
                                            runat="server"
                                            CssClass="exam-info" />
                                    </div>

                                </div>

                            </div>

                            <!-- KẾT QUẢ KHÁM -->
                            <div class="exam-modal-section">

                                <h4>Kết quả khám bệnh</h4>

                                <div class="exam-grid">

                                    <div class="exam-field exam-full">
                                        <label>Triệu chứng</label>

                                        <asp:Label ID="lblCTTrieuChung"
                                            runat="server"
                                            CssClass="exam-detail-content" />
                                    </div>

                                    <div class="exam-field exam-full">
                                        <label>Chẩn đoán</label>

                                        <asp:Label ID="lblCTChanDoan"
                                            runat="server"
                                            CssClass="exam-detail-content" />
                                    </div>

                                    <div class="exam-field exam-full">
                                        <label>Ghi chú</label>

                                        <asp:Label ID="lblCTGhiChu"
                                            runat="server"
                                            CssClass="exam-detail-content" />
                                    </div>

                                </div>

                            </div>

                        </div>

                        <!-- FOOTER -->
                        <div class="exam-modal-footer">

                            <asp:Button ID="btnDongChiTiet"
                                runat="server"
                                Text="Đóng"
                                CssClass="exam-btn exam-btn-back"
                                CausesValidation="false"
                                OnClick="btnDongChiTiet_Click" />

                        </div>

                    </div>

                </asp:Panel>
            </ContentTemplate>

        </asp:UpdatePanel>

    </div>

    <script>
        (function () {
            function dangKyDonDuLieuKhiLoi() {
                var ajax = window.Sys && window.Sys.WebForms;
                if (!ajax) return;

                var manager = ajax.PageRequestManager.getInstance();
                if (manager.leoCareDonPhieuKhamDaDangKy) return;
                manager.leoCareDonPhieuKhamDaDangKy = true;
                manager.add_endRequest(function (sender, args) {
                    if (!args.get_error()) return;
                    var panel = document.getElementById("<%= upPhieuKham.ClientID %>");
                    if (panel) panel.textContent = "Không thể tải dữ liệu phiếu khám.";
                });
            }

            if (document.readyState === "loading")
                document.addEventListener("DOMContentLoaded", dangKyDonDuLieuKhiLoi);
            else
                dangKyDonDuLieuKhiLoi();
        })();
    </script>
</asp:Content>
