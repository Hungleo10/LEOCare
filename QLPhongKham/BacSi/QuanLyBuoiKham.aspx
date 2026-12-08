
<%@ Page Title="Quản lý buổi khám" Language="C#" MasterPageFile="~/BacSi/BacSi.Master" AutoEventWireup="true" CodeBehind="QuanLyBuoiKham.aspx.cs" Inherits="QLPhongKham.BacSi.QuanLyBuoiKham" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        .exam-page {
            padding: 26px;
            min-height: 100vh;
            background: #f5f8fc;
        }

        .exam-heading {
            margin-bottom: 25px;
        }

        .exam-heading h1 {
            margin: 0 0 8px;
            font-size: 27px;
            font-weight: 700;
            color: #173b50;
        }

        .exam-heading p {
            margin: 0;
            font-size: 14px;
            color: #64748b;
        }

        .exam-stats {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
            margin-bottom: 24px;
        }

        .exam-stat {
            padding: 22px;
            background: #fff;
            border: 1px solid #e6edf3;
            border-radius: 15px;
            box-shadow: 0 4px 15px rgba(0,0,0,.03);
        }

        .exam-stat span {
            display: block;
            margin-bottom: 12px;
            font-size: 14px;
            color: #64748b;
        }

        .exam-stat strong {
            display: block;
            font-size: 30px;
            font-weight: 700;
            color: #0f766e;
        }

        .exam-panel {
            padding: 24px;
            background: #fff;
            border: 1px solid #e6edf3;
            border-radius: 16px;
            box-shadow: 0 4px 15px rgba(0,0,0,.03);
        }

        .exam-panel h2 {
            margin: 0 0 20px;
            font-size: 19px;
            color: #173b50;
        }

        .exam-filter {
            display: flex;
            flex-wrap: wrap;
            align-items: end;
            gap: 14px;
            margin-bottom: 24px;
        }

        .exam-field {
            display: flex;
            flex-direction: column;
            gap: 7px;
        }

        .exam-field label {
            font-size: 13px;
            font-weight: 600;
            color: #475569;
        }

        .exam-input {
            box-sizing: border-box;
            min-width: 175px;
            height: 42px;
            padding: 0 12px;
            border: 1px solid #dbe3eb;
            border-radius: 9px;
            background: #fff;
            color: #334155;
            font-size: 14px;
        }

        .exam-input:focus,
        .exam-textarea:focus {
            outline: none;
            border-color: #0d9488;
        }

        .exam-btn {
            height: 42px;
            padding: 0 20px;
            border: none;
            border-radius: 9px;
            background: #0d9488;
            color: #fff;
            font-weight: 600;
            cursor: pointer;
        }

        .exam-btn:hover {
            background: #0f766e;
        }

        .exam-btn-reset {
            background: #f1f5f9;
            color: #334155;
            border: 1px solid #cbd5e1;
        }

        .exam-btn-reset:hover {
            background: #e2e8f0;
        }

        .exam-table-wrapper {
            width: 100%;
            overflow-x: auto;
        }

        .exam-table {
            width: 100%;
            min-width: 850px;
            border-collapse: collapse;
        }

        .exam-table th {
            padding: 15px 13px;
            background: #f1f7f9;
            color: #475569;
            text-align: left;
            font-size: 13px;
        }

        .exam-table td {
            padding: 15px 13px;
            border-bottom: 1px solid #edf2f7;
            color: #334155;
            font-size: 14px;
            vertical-align: middle;
        }

        .exam-table tr:hover td {
            background: #f8fbfc;
        }

        .exam-status {
            display: inline-block;
            padding: 6px 11px;
            border-radius: 20px;
            background: #e0f2fe;
            color: #0369a1;
            font-size: 12px;
            font-weight: 600;
        }

        .exam-action {
            padding: 9px 14px;
            border: 1px solid #bce9df;
            border-radius: 8px;
            background: #e6f7f4;
            color: #0f766e;
            font-weight: 600;
            cursor: pointer;
        }

        .exam-action:hover {
            background: #ccfbf1;
        }

        /* Popup */
        .exam-modal {
            position: fixed;
            inset: 0;
            z-index: 9999;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 16px;
            background: rgba(15, 23, 42, .55);
        }

        .exam-modal-box {
            width: 100%;
            max-width: 620px;
            max-height: 90vh;
            overflow-y: auto;
            background: #fff;
            border-radius: 18px;
            box-shadow: 0 20px 60px rgba(0,0,0,.18);
        }

        .exam-modal-header {
            padding: 22px 25px;
            border-bottom: 1px solid #e2e8f0;
        }

        .exam-modal-header h2 {
            margin: 0 0 6px;
            color: #173b50;
            font-size: 21px;
        }

        .exam-modal-header p {
            margin: 0;
            color: #64748b;
            font-size: 13px;
        }

        .exam-modal-body {
            padding: 24px 25px;
        }

        .exam-info {
            padding: 15px;
            margin-bottom: 20px;
            background: #f1f7f9;
            border-radius: 10px;
        }

        .exam-info p {
            margin: 6px 0;
            color: #334155;
            font-size: 14px;
        }

        .exam-form-field {
            display: flex;
            flex-direction: column;
            gap: 8px;
            margin-bottom: 18px;
        }

        .exam-form-field label {
            font-size: 14px;
            font-weight: 600;
            color: #334155;
        }

        .exam-textarea {
            box-sizing: border-box;
            width: 100%;
            min-height: 90px;
            padding: 12px;
            border: 1px solid #dbe3eb;
            border-radius: 9px;
            font-family: inherit;
            font-size: 14px;
            resize: vertical;
        }

        .exam-modal-footer {
            display: flex;
            justify-content: flex-end;
            flex-wrap: wrap;
            gap: 10px;
            padding: 18px 25px;
            border-top: 1px solid #e2e8f0;
        }

        .exam-message {
            display: block;
            margin-bottom: 15px;
            color: #dc2626;
            font-size: 13px;
        }

        
        .exam-action-view {
            background: #eff6ff;
            color: #1d4ed8;
            border: 1px solid #bfdbfe;
        }

        .exam-action-view:hover {
            background: #dbeafe;
        }

        .exam-result-content {
            white-space: pre-wrap;
            overflow-wrap: anywhere;
            color: #334155;
            line-height: 1.7;
        }

        .exam-result-label {
            display: block;
            margin-bottom: 8px;
            color: #64748b;
            font-size: 13px;
            font-weight: 600;
        }

        .exam-result-section {
            padding: 14px 0;
            border-bottom: 1px solid #edf2f7;
        }

        @media (max-width: 768px) {
            .exam-page {
                padding: 15px;
            }

            .exam-heading h1 {
                font-size: 22px;
            }

            .exam-stats {
                grid-template-columns: 1fr;
                gap: 12px;
            }

            .exam-panel {
                padding: 16px;
            }

            .exam-filter {
                flex-direction: column;
                align-items: stretch;
            }

            .exam-field,
            .exam-input,
            .exam-filter .exam-btn {
                width: 100%;
            }
        }

        @media (max-width: 480px) {
            .exam-modal-header,
            .exam-modal-body,
            .exam-modal-footer {
                padding: 16px;
            }

            .exam-modal-footer .exam-btn {
                width: 100%;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel
        ID="upQuanLyBuoiKham"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

    <div class="exam-page">

        <div class="exam-heading">
            <h1>Quản lý buổi khám</h1>
            <p>Theo dõi lịch khám và ghi nhận kết quả khám bệnh.</p>
        </div>

        <div class="exam-stats">

            <div class="exam-stat">
                <span>Tổng lịch hẹn</span>
                <strong>
                    <asp:Label ID="lblTongBuoiKham"
                        runat="server" Text="0" />
                </strong>
            </div>

            <div class="exam-stat">
                <span>Chờ khám</span>
                <strong>
                    <asp:Label ID="lblChoKham"
                        runat="server" Text="0" />
                </strong>
            </div>

            <div class="exam-stat">
                <span>Đã hoàn thành</span>
                <strong>
                    <asp:Label ID="lblDaHoanThanh"
                        runat="server" Text="0" />
                </strong>
            </div>

        </div>

        <div class="exam-panel">

            <h2>Danh sách buổi khám</h2>

            <div class="exam-filter">

                <div class="exam-field">
                    <label>Ngày khám</label>
                    <asp:TextBox
                        ID="txtNgayLoc"
                        runat="server"
                        TextMode="Date"
                        CssClass="exam-input" />
                </div>

                <div class="exam-field">
                    <label>Trạng thái</label>
                    <asp:DropDownList
                        ID="ddlTrangThai"
                        runat="server"
                        CssClass="exam-input">
                        <asp:ListItem Text="Tất cả trạng thái" Value="" />
                        <asp:ListItem Text="Đã xác nhận" Value="Đã xác nhận" />
                        <asp:ListItem Text="Đã hoàn thành" Value="Đã hoàn thành" />
                    </asp:DropDownList>
                </div>

                <asp:Button
                    ID="btnLoc"
                    runat="server"
                    Text="Lọc lịch"
                    CssClass="exam-btn"
                    CausesValidation="false"
                    OnClick="btnLoc_Click" />

                <asp:Button
                    ID="btnXemTatCa"
                    runat="server"
                    Text="Xem tất cả"
                    CssClass="exam-btn exam-btn-reset"
                    CausesValidation="false"
                    OnClick="btnXemTatCa_Click" />

            </div>

            <div class="exam-table-wrapper">

                <asp:GridView
                    ID="gvBuoiKham"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="exam-table"
                    GridLines="None"
                    EmptyDataText="Không có buổi khám phù hợp.">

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
                                <span class="exam-status">
                                    <%#: Eval("TrangThai") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        
                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>

                                <%-- Lịch đã xác nhận: cho phép khám bệnh --%>
                                <asp:Button
                                    ID="btnMoBuoiKham"
                                    runat="server"
                                    Text="Khám bệnh"
                                    CssClass="exam-action"
                                    CommandArgument='<%# Eval("MaLichHen") %>'
                                    OnClick="btnMoBuoiKham_Click"
                                    CausesValidation="false"
                                    Visible='<%# Convert.ToString(Eval("TrangThai")) == "Đã xác nhận" %>' />

                                <%-- Lịch đã hoàn thành: xem kết quả --%>
                                <asp:Button
                                    ID="btnXemKetQua"
                                    runat="server"
                                    Text="Xem kết quả"
                                    CssClass="exam-action exam-action-view"
                                    CommandArgument='<%# Eval("MaLichHen") %>'
                                    OnClick="btnXemKetQua_Click"
                                    CausesValidation="false"
                                    Visible='<%# Convert.ToString(Eval("TrangThai")) == "Đã hoàn thành" %>' />

                            </ItemTemplate>
                        </asp:TemplateField>


                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>

    <!-- Popup ghi nhận kết quả khám -->
    <asp:Panel
        ID="pnlBuoiKham"
        runat="server"
        CssClass="exam-modal"
        Visible="false">

        <div class="exam-modal-box"
             role="dialog"
             aria-modal="true"
             aria-labelledby="examModalTitle">

            <div class="exam-modal-header">
                <h2 id="examModalTitle">Ghi nhận kết quả khám</h2>
                <p>Nhập thông tin khám bệnh cho bệnh nhân.</p>
            </div>

            <div class="exam-modal-body">

                <asp:HiddenField
                    ID="hdnMaLichHen"
                    runat="server" />

                <div class="exam-info">
                    <p>
                        <strong>Bệnh nhân:</strong>
                        <asp:Label ID="lblTenBenhNhan"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Ngày khám:</strong>
                        <asp:Label ID="lblNgayKham"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Giờ khám:</strong>
                        <asp:Label ID="lblGioKham"
                            runat="server" />
                    </p>
                </div>

                <asp:Label
                    ID="lblThongBao"
                    runat="server"
                    CssClass="exam-message" />

                <div class="exam-form-field">
                    <label>Triệu chứng *</label>
                    <asp:TextBox
                        ID="txtTrieuChung"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="3"
                        MaxLength="2000"
                        CssClass="exam-textarea"
                        placeholder="Nhập triệu chứng của bệnh nhân..." />
                </div>

                <div class="exam-form-field">
                    <label>Chẩn đoán *</label>
                    <asp:TextBox
                        ID="txtChanDoan"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="3"
                        MaxLength="2000"
                        CssClass="exam-textarea"
                        placeholder="Nhập kết quả chẩn đoán..." />
                </div>

                <div class="exam-form-field">
                    <label>Ghi chú</label>
                    <asp:TextBox
                        ID="txtGhiChu"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="3"
                        MaxLength="4000"
                        CssClass="exam-textarea"
                        placeholder="Nhập ghi chú bổ sung (nếu có)..." />
                </div>

            </div>

            <div class="exam-modal-footer">

                <asp:Button
                    ID="btnLuuKetQua"
                    runat="server"
                    Text="Lưu kết quả khám"
                    CssClass="exam-btn"
                    CausesValidation="false"
                    OnClick="btnLuuKetQua_Click" />

                <asp:Button
                    ID="btnDongPopup"
                    runat="server"
                    Text="Đóng"
                    CssClass="exam-btn exam-btn-reset"
                    CausesValidation="false"
                    OnClick="btnDongPopup_Click" />

            </div>

        </div>

    </asp:Panel>
    
    <!-- Popup xem kết quả khám đã hoàn thành -->
    <asp:Panel
        ID="pnlXemKetQua"
        runat="server"
        CssClass="exam-modal"
        Visible="false">

        <div class="exam-modal-box"
                role="dialog"
                aria-modal="true"
                aria-labelledby="examResultTitle">

            <div class="exam-modal-header">
                <h2 id="examResultTitle">
                    Kết quả khám bệnh
                </h2>
                <p>Thông tin phiếu khám đã hoàn thành.</p>
            </div>

            <div class="exam-modal-body">

                <div class="exam-info">
                    <p>
                        <strong>Mã phiếu khám:</strong>
                        <asp:Label
                            ID="lblKQMaPhieu"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Bệnh nhân:</strong>
                        <asp:Label
                            ID="lblKQBenhNhan"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Bác sĩ:</strong>
                        <asp:Label
                            ID="lblKQBacSi"
                            runat="server" />
                    </p>

                    <p>
                        <strong>Ngày ghi nhận:</strong>
                        <asp:Label
                            ID="lblKQNgayKham"
                            runat="server" />
                    </p>
                </div>

                <div class="exam-result-section">
                    <span class="exam-result-label">
                        Triệu chứng
                    </span>
                    <asp:Label
                        ID="lblKQTrieuChung"
                        runat="server"
                        CssClass="exam-result-content" />
                </div>

                <div class="exam-result-section">
                    <span class="exam-result-label">
                        Chẩn đoán
                    </span>
                    <asp:Label
                        ID="lblKQChanDoan"
                        runat="server"
                        CssClass="exam-result-content" />
                </div>

                <div class="exam-result-section">
                    <span class="exam-result-label">
                        Ghi chú
                    </span>
                    <asp:Label
                        ID="lblKQGhiChu"
                        runat="server"
                        CssClass="exam-result-content" />
                </div>

            </div>

            <div class="exam-modal-footer">
                <asp:Button
                    ID="btnDongKetQua"
                    runat="server"
                    Text="Đóng"
                    CssClass="exam-btn exam-btn-reset"
                    CausesValidation="false"
                    OnClick="btnDongKetQua_Click" />
            </div>

        </div>

    </asp:Panel>
            </ContentTemplate>

    </asp:UpdatePanel>
    <asp:UpdateProgress
    ID="upLoadingQuanLyBuoiKham"
    runat="server"
    AssociatedUpdatePanelID="upQuanLyBuoiKham"
    DisplayAfter="300"
    DynamicLayout="true">

    <ProgressTemplate>

        <div class="bs-loading-overlay"
            role="status"
            aria-live="polite">

            <div class="bs-loading-box">

                <div class="bs-spinner"></div>

                <h4>Đang xử lý buổi khám...</h4>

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

                ajax.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    if (!args.get_error()) return;
                    var panel = document.getElementById("<%= upQuanLyBuoiKham.ClientID %>");
                    if (panel) {
                        panel.textContent = "Không thể tải dữ liệu buổi khám. Nếu vừa lưu, hãy kiểm tra kết quả trước khi thao tác lại.";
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
