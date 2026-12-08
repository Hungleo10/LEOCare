
<%@ Page Title="Lịch hẹn khám" Language="C#" MasterPageFile="~/BacSi/BacSi.Master" AutoEventWireup="true" CodeBehind="LichHenKham.aspx.cs" Inherits="QLPhongKham.BacSi.LichHenKham" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .appointment-page {
            padding: 26px;
            background: #f5f8fc;
            min-height: 100vh;
        }

        .appointment-heading {
            margin-bottom: 25px;
        }

        .appointment-heading h1 {
            font-size: 27px;
            font-weight: 700;
            color: #173b50;
            margin: 0 0 8px;
        }

        .appointment-heading p {
            color: #64748b;
            margin: 0;
            font-size: 14px;
        }

        .appointment-stats {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
            margin-bottom: 24px;
        }

        .appointment-stat {
            background: white;
            padding: 22px;
            border-radius: 15px;
            border: 1px solid #e6edf3;
            box-shadow: 0 4px 15px rgba(0,0,0,.03);
        }

        .appointment-stat span {
            display: block;
            font-size: 14px;
            color: #64748b;
            margin-bottom: 12px;
        }

        .appointment-stat strong {
            display: block;
            font-size: 30px;
            color: #0f766e;
            font-weight: 700;
        }

        .appointment-panel {
            background: white;
            border-radius: 16px;
            padding: 24px;
            border: 1px solid #e6edf3;
            box-shadow: 0 4px 15px rgba(0,0,0,.03);
        }

        .appointment-panel h2 {
            font-size: 19px;
            color: #173b50;
            margin: 0 0 20px;
        }

        .appointment-filter {
            display: flex;
            flex-wrap: wrap;
            align-items: end;
            gap: 14px;
            margin-bottom: 24px;
        }

        .appointment-field {
            display: flex;
            flex-direction: column;
            gap: 7px;
        }

        .appointment-field label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }

        .appointment-input {
            height: 42px;
            padding: 0 12px;
            border: 1px solid #dbe3eb;
            border-radius: 9px;
            background: #fff;
            color: #334155;
            font-size: 14px;
            min-width: 175px;
        }

        .appointment-input:focus {
            outline: none;
            border-color: #0d9488;
        }

        .appointment-btn {
            height: 42px;
            padding: 0 20px;
            border: none;
            border-radius: 9px;
            background: #0d9488;
            color: white;
            font-weight: 600;
            cursor: pointer;
        }

        .appointment-btn:hover {
            background: #0f766e;
        }

        .appointment-btn-reset {
            background: #f1f5f9;
            color: #334155;
            border: 1px solid #cbd5e1;
        }

        .appointment-btn-reset:hover {
            background: #e2e8f0;
        }

        .appointment-table-wrapper {
            width: 100%;
            overflow-x: auto;
        }

        .appointment-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 850px;
        }

        .appointment-table th {
            background: #f1f7f9;
            color: #475569;
            padding: 15px 13px;
            text-align: left;
            font-size: 13px;
            font-weight: 700;
        }

        .appointment-table td {
            padding: 15px 13px;
            border-bottom: 1px solid #edf2f7;
            color: #334155;
            font-size: 14px;
            vertical-align: middle;
        }

        .appointment-table tr:hover td {
            background: #f8fbfc;
        }

        .appointment-status {
            display: inline-block;
            padding: 6px 11px;
            border-radius: 20px;
            background: #e0f2fe;
            color: #0369a1;
            font-size: 12px;
            font-weight: 600;
        }

        .appointment-detail-btn {
            background: #e6f7f4;
            color: #0f766e;
            border: 1px solid #bce9df;
            padding: 8px 12px;
            border-radius: 8px;
            cursor: pointer;
            font-weight: 600;
        }

        .appointment-detail-btn:hover {
            background: #ccfbf1;
        }

        
        /* Popup chi tiết lịch hẹn */
        .appointment-modal {
            position: fixed;
            inset: 0;
            z-index: 9999;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 16px;
            background: rgba(15, 23, 42, 0.55);
        }

        .appointment-modal-box {
            background: #fff;
            width: 100%;
            max-width: 520px;
            max-height: 90vh;
            overflow-y: auto;
            border-radius: 18px;
            box-shadow: 0 20px 60px rgba(0, 0, 0, 0.18);
        }

        .appointment-modal-header {
            padding: 22px 25px;
            border-bottom: 1px solid #e2e8f0;
        }

        .appointment-modal-header h2 {
            margin: 0;
            font-size: 21px;
            color: #173b50;
        }

        .appointment-modal-body {
            padding: 24px 25px;
        }

        .appointment-detail-row {
            display: flex;
            justify-content: space-between;
            gap: 15px;
            padding: 12px 0;
            border-bottom: 1px solid #f1f5f9;
        }

        .appointment-detail-row span {
            color: #64748b;
            font-size: 14px;
        }

        .appointment-detail-row strong {
            color: #173b50;
            font-size: 14px;
            text-align: right;
            overflow-wrap: anywhere;
        }

        .appointment-modal-footer {
            padding: 18px 25px;
            display: flex;
            justify-content: flex-end;
            border-top: 1px solid #e2e8f0;
        }
        
        .appointment-modal-footer {
            gap: 10px;
            flex-wrap: wrap;
        }
        /* AJAX Loading dùng chung cho khu vực bác sĩ */

        .bs-loading-overlay {
            position: fixed;
            inset: 0;
            z-index: 99999;
            background: rgba(20, 45, 60, 0.15);
            backdrop-filter: blur(2px);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .bs-loading-box {
            background: #fff;
            padding: 28px 40px;
            border-radius: 16px;
            text-align: center;
            box-shadow: 0 10px 40px rgba(0, 0, 0, 0.1);
            max-width: 90%;
            box-sizing: border-box;
        }

        .bs-spinner {
            width: 42px;
            height: 42px;
            border: 4px solid #e0f2ed;
            border-top-color: #159b83;
            border-radius: 50%;
            margin: 0 auto 16px;
            animation: bsSpin 0.8s linear infinite;
        }

        .bs-loading-box h4 {
            margin: 0 0 8px;
            color: #193b53;
            font-size: 16px;
        }

        .bs-loading-box p {
            margin: 0;
            color: #788b9d;
            font-size: 13px;
        }

        @keyframes bsSpin {
            to {
                transform: rotate(360deg);
            }
        }

        @media (max-width: 480px) {
            .appointment-modal-footer .appointment-btn {
                width: 100%;
            }
        }


        @media (max-width: 480px) {
            .appointment-modal-header,
            .appointment-modal-body,
            .appointment-modal-footer {
                padding: 16px;
            }

            .appointment-detail-row {
                flex-direction: column;
                gap: 5px;
            }

            .appointment-detail-row strong {
                text-align: left;
            }
        }


        @media (max-width: 768px) {
            .appointment-page {
                padding: 15px;
            }

            .appointment-heading h1 {
                font-size: 22px;
            }

            .appointment-stats {
                grid-template-columns: 1fr;
                gap: 12px;
            }

            .appointment-panel {
                padding: 16px;
            }

            .appointment-filter {
                flex-direction: column;
                align-items: stretch;
            }

            .appointment-field,
            .appointment-input,
            .appointment-btn {
                width: 100%;
                box-sizing: border-box;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <asp:UpdatePanel
        ID="upLichHenKham"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>
    <div class="appointment-page">

        <div class="appointment-heading">
            <h1>Lịch hẹn khám của tôi</h1>
            <p>Theo dõi và quản lý lịch hẹn khám của bệnh nhân.</p>
        </div>

        <div class="appointment-stats">

            <div class="appointment-stat">
                <span>Tổng lịch hẹn</span>
                <strong>
                    <asp:Label ID="lblTongLichHen" runat="server" Text="0" />
                </strong>
            </div>

            <div class="appointment-stat">
                <span>Chờ xác nhận</span>
                <strong>
                    <asp:Label ID="lblChoXacNhan" runat="server" Text="0" />
                </strong>
            </div>

            <div class="appointment-stat">
                <span>Lịch khám hôm nay</span>
                <strong>
                    <asp:Label ID="lblLichHomNay" runat="server" Text="0" />
                </strong>
            </div>

        </div>

        <div class="appointment-panel">

            <h2>Danh sách lịch hẹn</h2>

            <div class="appointment-filter">

                <div class="appointment-field">
                    <label>Ngày khám</label>
                    <asp:TextBox
                        ID="txtNgayLoc"
                        runat="server"
                        TextMode="Date"
                        CssClass="appointment-input" />
                </div>

                <div class="appointment-field">
                    <label>Trạng thái</label>
                    <asp:DropDownList
                        ID="ddlTrangThai"
                        runat="server"
                        CssClass="appointment-input">
                        <asp:ListItem Text="Tất cả trạng thái" Value="" />
                        <asp:ListItem Text="Chờ xác nhận" Value="Chờ xác nhận" />
                        <asp:ListItem Text="Đã xác nhận" Value="Đã xác nhận" />
                        <asp:ListItem Text="Đã hủy" Value="Đã hủy" />
                        <asp:ListItem Text="Đã hoàn thành" Value="Đã hoàn thành" />
                    </asp:DropDownList>
                </div>

                <asp:Button
                    ID="btnLoc"
                    runat="server"
                    Text="Lọc lịch"
                    CssClass="appointment-btn"
                    CausesValidation="false"
                    OnClick="btnLoc_Click" />

                <asp:Button
                    ID="btnXemTatCa"
                    runat="server"
                    Text="Xem tất cả"
                    CssClass="appointment-btn appointment-btn-reset"
                    CausesValidation="false"
                    OnClick="btnXemTatCa_Click" />

            </div>

            <div class="appointment-table-wrapper">

                <asp:GridView
                    ID="gvLichHen"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="appointment-table"
                    GridLines="None"
                    EmptyDataText="Không có lịch hẹn phù hợp.">

                    <Columns>

                        <asp:BoundField
                            DataField="MaLichHen"
                            HeaderText="Mã lịch" />

                        <asp:BoundField
                            DataField="TenBenhNhan"
                            HeaderText="Bệnh nhân" />

                        <asp:BoundField
                            DataField="NgayKham"
                            HeaderText="Ngày khám"
                            DataFormatString="{0:dd/MM/yyyy}" />

                        <asp:TemplateField HeaderText="Giờ khám">
                            <ItemTemplate>
                                <%# ((TimeSpan)Eval("GioKham")).ToString(@"hh\:mm") %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField
                            DataField="LyDoKham"
                            HeaderText="Lý do khám" />

                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <span class="appointment-status">
                                    <%#: Eval("TrangThai") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>
                                <asp:Button
                                    ID="btnChiTiet"
                                    runat="server"
                                    Text="Xem chi tiết"
                                    CssClass="appointment-detail-btn"
                                    CommandArgument='<%# Eval("MaLichHen") %>'
                                    OnClick="btnChiTiet_Click"
                                    CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>
    
    <asp:Panel
        ID="pnlChiTiet"
        runat="server"
        CssClass="appointment-modal"
        Visible="false">

        <div class="appointment-modal-box"
                role="dialog"
                aria-modal="true"
                aria-labelledby="appointmentModalTitle">

            <div class="appointment-modal-header">
                <h2 id="appointmentModalTitle">
                    Chi tiết lịch hẹn khám
                </h2>
            </div>

            <div class="appointment-modal-body">

                <div class="appointment-detail-row">
                    <span>Mã lịch hẹn</span>
                    <strong>
                        <asp:Label ID="lblCTMaLichHen"
                            runat="server" />
                    </strong>
                </div>

                <div class="appointment-detail-row">
                    <span>Bệnh nhân</span>
                    <strong>
                        <asp:Label ID="lblCTBenhNhan"
                            runat="server" />
                    </strong>
                </div>

                <div class="appointment-detail-row">
                    <span>Ngày khám</span>
                    <strong>
                        <asp:Label ID="lblCTNgayKham"
                            runat="server" />
                    </strong>
                </div>

                <div class="appointment-detail-row">
                    <span>Giờ khám</span>
                    <strong>
                        <asp:Label ID="lblCTGioKham"
                            runat="server" />
                    </strong>
                </div>

                <div class="appointment-detail-row">
                    <span>Lý do khám</span>
                    <strong>
                        <asp:Label ID="lblCTLyDo"
                            runat="server" />
                    </strong>
                </div>

                <div class="appointment-detail-row">
                    <span>Trạng thái</span>
                    <strong>
                        <asp:Label ID="lblCTTrangThai"
                            runat="server" />
                    </strong>
                </div>

            </div>

            
            <div class="appointment-modal-footer">

                <asp:HiddenField
                    ID="hdnMaLichHen"
                    runat="server" />

                <asp:Button
                    ID="btnXacNhanLichHen"
                    runat="server"
                    Text="Xác nhận lịch hẹn"
                    CssClass="appointment-btn"
                    CausesValidation="false"
                    OnClick="btnXacNhanLichHen_Click" />

                <asp:Button
                    ID="btnDongChiTiet"
                    runat="server"
                    Text="Đóng"
                    CssClass="appointment-btn appointment-btn-reset"
                    CausesValidation="false"
                    OnClick="btnDongChiTiet_Click" />

            </div>


        </div>

    </asp:Panel>
            </ContentTemplate>

    </asp:UpdatePanel>
        <asp:UpdateProgress
        ID="upLoadingLichHenKham"
        runat="server"
        AssociatedUpdatePanelID="upLichHenKham"
        DisplayAfter="300"
        DynamicLayout="true">

        <ProgressTemplate>

            <div class="bs-loading-overlay"
                role="status"
                aria-live="polite">

                <div class="bs-loading-box">

                    <div class="bs-spinner"></div>

                    <h4>Đang xử lý lịch hẹn...</h4>

                    <p>Vui lòng chờ trong giây lát</p>

                </div>

            </div>

        </ProgressTemplate>

    </asp:UpdateProgress>
    <script>
        (function () {
            function dangKyDonDuLieuKhiLoi() {
                var ajax = window.Sys && window.Sys.WebForms;
                if (!ajax) return;

                var manager = ajax.PageRequestManager.getInstance();
                if (manager.leoCareDonLichHenDaDangKy) return;
                manager.leoCareDonLichHenDaDangKy = true;
                manager.add_endRequest(function (sender, args) {
                    if (!args.get_error()) return;
                    var panel = document.getElementById("<%= upLichHenKham.ClientID %>");
                    if (panel) {
                        panel.textContent = "Không thể tải dữ liệu lịch hẹn. Nếu vừa xác nhận, hãy kiểm tra trạng thái lịch trước khi thao tác lại.";
                    }
                });
            }

            if (document.readyState === "loading")
                document.addEventListener("DOMContentLoaded", dangKyDonDuLieuKhiLoi);
            else
                dangKyDonDuLieuKhiLoi();
        })();
    </script>
</asp:Content>
