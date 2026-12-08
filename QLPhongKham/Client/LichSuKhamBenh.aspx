<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="LichSuKhamBenh.aspx.cs" Inherits="QLPhongKham.Client.LichSuKhamBenh" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .history-page {
            background: #f5f8fc;
            min-height: 75vh;
            padding: 55px 20px;
        }

        .history-container {
            max-width: 1150px;
            margin: 0 auto;
        }

        .history-header {
            margin-bottom: 30px;
        }

        .history-header h1 {
            color: #173b53;
            font-size: 32px;
            font-weight: 700;
            margin-bottom: 10px;
        }

        .history-header p {
            color: #64748b;
            font-size: 15px;
            line-height: 1.7;
        }

        .history-summary {
            background: linear-gradient(120deg, #087fba, #16a6a1);
            color: white;
            border-radius: 18px;
            padding: 25px 30px;
            margin-bottom: 30px;
            box-shadow: 0 10px 25px rgba(8, 127, 186, .12);
        }

        .history-summary span {
            display: block;
            font-size: 14px;
            opacity: .9;
            margin-bottom: 8px;
        }

        .history-summary strong {
            display: block;
            font-size: 32px;
        }

        .history-list {
            display: grid;
            gap: 20px;
        }

        .history-card {
            background: white;
            border: 1px solid #e5edf5;
            border-radius: 18px;
            padding: 25px;
            box-shadow: 0 5px 20px rgba(20, 50, 80, .04);
        }

        .history-card-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            gap: 15px;
            border-bottom: 1px solid #edf2f7;
            padding-bottom: 18px;
            margin-bottom: 20px;
        }

        .history-card-title {
            font-size: 19px;
            font-weight: 700;
            color: #173b53;
            margin: 0 0 8px;
        }

        .history-doctor {
            color: #64748b;
            font-size: 14px;
        }

        .history-date {
            background: #e8f7fc;
            color: #087fba;
            border-radius: 9px;
            padding: 9px 13px;
            font-size: 13px;
            font-weight: 600;
            white-space: nowrap;
        }

        .history-details {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .history-detail-label {
            display: block;
            color: #64748b;
            font-size: 13px;
            margin-bottom: 8px;
        }

        .history-detail-value {
            display: block;
            color: #243b53;
            font-size: 15px;
            line-height: 1.6;
            overflow-wrap: anywhere;
            white-space: pre-line;
        }
        
/* Khu vực thao tác của phiếu khám */
        .history-actions {
            display: flex;
            justify-content: flex-end;
            margin-top: 22px;
            padding-top: 18px;
            border-top: 1px solid #edf2f7;
        }

        /* Nút xem đơn thuốc */
        .history-prescription-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 11px 20px;
            background: #e8f7fc;
            color: #087fba;
            border: 1px solid #c8eaf6;
            border-radius: 10px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: all .2s ease;
        }

        .history-prescription-btn:hover {
            background: #087fba;
            color: #fff;
            border-color: #087fba;
        }

        @media (max-width: 480px) {
            .history-prescription-btn {
                width: 100%;
            }
        }
        
        /* Khu vực hiển thị đơn thuốc */
        .history-prescription {
            margin-top: 20px;
            padding: 22px;
            background: #f7fbfe;
            border: 1px solid #dcecf5;
            border-radius: 14px;
        }

        .history-prescription h4 {
            margin: 0 0 18px;
            color: #173b53;
            font-size: 18px;
        }

        .history-prescription-info {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 18px;
        }

        .history-prescription-empty {
            color: #64748b;
            font-size: 14px;
            line-height: 1.6;
        }

        @media (max-width: 768px) {
            .history-prescription {
                padding: 16px;
            }

            .history-prescription-info {
                grid-template-columns: 1fr;
            }
        }
        
        /* Danh sách thuốc trong đơn */
        .history-medicine-section {
            margin-top: 24px;
            padding-top: 20px;
            border-top: 1px solid #dcecf5;
        }

        .history-medicine-title {
            color: #173b53;
            font-size: 16px;
            font-weight: 700;
            margin: 0 0 15px;
        }

        .history-medicine-list {
            display: grid;
            gap: 12px;
        }

        .history-medicine-item {
            background: #fff;
            border: 1px solid #e5edf5;
            border-radius: 12px;
            padding: 16px;
        }

        .history-medicine-header {
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 10px;
        }

        .history-medicine-name {
            color: #173b53;
            font-size: 15px;
            font-weight: 700;
        }

        .history-medicine-quantity {
            background: #e8f7fc;
            color: #087fba;
            padding: 6px 12px;
            border-radius: 8px;
            font-size: 13px;
            font-weight: 600;
        }

        .history-medicine-usage {
            color: #52657a;
            font-size: 14px;
            line-height: 1.7;
            overflow-wrap: anywhere;
            white-space: pre-line;
        }

        .history-medicine-empty {
            color: #64748b;
            font-size: 14px;
            padding: 15px;
            background: #fff;
            border-radius: 10px;
        }

        @media (max-width: 480px) {
            .history-medicine-item {
                padding: 14px;
            }
        }

        .history-empty {
            background: white;
            padding: 55px 25px;
            text-align: center;
            border-radius: 18px;
            border: 1px solid #e5edf5;
        }

        .history-empty h3 {
            color: #173b53;
            font-size: 20px;
            margin-bottom: 10px;
        }

        .history-empty p {
            color: #64748b;
            line-height: 1.7;
        }

        @media (max-width: 768px) {
            .history-page {
                padding: 30px 15px;
            }

            .history-header h1 {
                font-size: 25px;
            }

            .history-card {
                padding: 20px;
            }

            .history-card-header {
                flex-direction: column;
            }

            .history-details {
                grid-template-columns: 1fr;
            }

            .history-date {
                white-space: normal;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="history-page">
        <div class="history-container">

            <div class="history-header">
                <h1>Lịch sử khám bệnh</h1>
                <p>
                    Theo dõi các lần khám, thông tin bác sĩ
                    và kết quả khám bệnh của bạn tại LEOCare.
                </p>
            </div>

            <div class="history-summary">
                <span>Tổng số lần khám</span>
                <strong>
                    <asp:Label ID="lblTongLanKham"
                        runat="server"
                        Text="0" />
                </strong>
            </div>
            <asp:UpdatePanel
                ID="upLichSuKham"
                runat="server"
                UpdateMode="Conditional">

                <ContentTemplate>
            <div class="history-list">

                <asp:Repeater ID="rptLichSuKham"
                    runat="server">

                    <ItemTemplate>
                        <div class="history-card">

                            <div class="history-card-header">

                                <div>
                                    <h3 class="history-card-title">
                                        Phiếu khám #<%#: Eval("MaPhieuKham") %>
                                    </h3>

                                    <div class="history-doctor">
                                        Bác sĩ:
                                        <%#: Eval("TenBacSi") %>
                                    </div>
                                </div>

                                <div class="history-date">
                                    <%#: Eval("NgayKham", "{0:dd/MM/yyyy}") %>
                                </div>

                            </div>

                            <div class="history-details">

                                <div>
                                    <span class="history-detail-label">
                                        Triệu chứng
                                    </span>

                                    <span class="history-detail-value">
                                        <%#: Eval("TrieuChung") %>
                                    </span>
                                </div>

                                <div>
                                    <span class="history-detail-label">
                                        Chẩn đoán
                                    </span>

                                    <span class="history-detail-value">
                                        <%#: Eval("ChanDoan") %>
                                    </span>
                                </div>

                                <div>
                                    <span class="history-detail-label">
                                        Ghi chú
                                    </span>

                                    <span class="history-detail-value">
                                        <%#: Eval("GhiChu") %>
                                    </span>
                                </div>

                                <div>
                                    <span class="history-detail-label">
                                        Mã lịch hẹn
                                    </span>

                                    <span class="history-detail-value">
                                        #<%#: Eval("MaLichHen") %>
                                    </span>
                                </div>

                            </div>
                            
                            <div class="history-actions">
                                <asp:LinkButton
                                    ID="btnXemDonThuoc"
                                    runat="server"
                                    CssClass="history-prescription-btn"
                                    CommandArgument='<%# Eval("MaPhieuKham") %>'
                                    CausesValidation="false"
                                    OnClick="btnXemDonThuoc_Click">
                                    &#128196; Xem đơn thuốc
                                </asp:LinkButton>
                            </div>
                            
                            <asp:Panel
                                ID="pnlDonThuoc"
                                runat="server"
                                CssClass="history-prescription"
                                Visible="false">

                                <h4>Thông tin đơn thuốc</h4>

                                <asp:Panel
                                    ID="pnlCoDonThuoc"
                                    runat="server"
                                    Visible="false">

                                    <div class="history-prescription-info">

                                        <div>
                                            <span class="history-detail-label">
                                                Mã đơn thuốc
                                            </span>
                                            <asp:Label
                                                ID="lblMaDonThuoc"
                                                runat="server"
                                                CssClass="history-detail-value" />
                                        </div>

                                        <div>
                                            <span class="history-detail-label">
                                                Ngày kê đơn
                                            </span>
                                            <asp:Label
                                                ID="lblNgayKeDon"
                                                runat="server"
                                                CssClass="history-detail-value" />
                                        </div>

                                        <div>
                                            <span class="history-detail-label">
                                                Ghi chú đơn thuốc
                                            </span>
                                            <asp:Label
                                                ID="lblGhiChuDonThuoc"
                                                runat="server"
                                                CssClass="history-detail-value" />
                                        </div>

                                    </div>
                                    
                                <div class="history-medicine-section">

                                    <h5 class="history-medicine-title">
                                        Danh sách thuốc được kê
                                    </h5>

                                    <div class="history-medicine-list">

                                        <asp:Repeater
                                            ID="rptChiTietDonThuoc"
                                            runat="server">

                                            <ItemTemplate>
                                                <div class="history-medicine-item">

                                                    <div class="history-medicine-header">

                                                        <span class="history-medicine-name">
                                                            <%#: Eval("TenThuoc") %>
                                                        </span>

                                                        <span class="history-medicine-quantity">
                                                            <%#: Eval("SoLuong") %>
                                                            <%#: Eval("DonViTinh") %>
                                                        </span>

                                                    </div>

                                                    <div class="history-medicine-usage">
                                                        <strong>Cách dùng:</strong>
                                                        <%#: Eval("CachDung") %>
                                                    </div>

                                                </div>
                                            </ItemTemplate>

                                        </asp:Repeater>

                                    </div>

                                    <asp:Panel
                                        ID="pnlChuaCoChiTietThuoc"
                                        runat="server"
                                        CssClass="history-medicine-empty"
                                        Visible="false">

                                        Đơn thuốc này chưa có thuốc được kê.

                                    </asp:Panel>

                                </div>

                                </asp:Panel>

                                <asp:Panel
                                    ID="pnlChuaCoDonThuoc"
                                    runat="server"
                                    Visible="false">

                                    <div class="history-prescription-empty">
                                        Phiếu khám này chưa có đơn thuốc.
                                    </div>

                                </asp:Panel>

                            </asp:Panel>

                        </div>
                    </ItemTemplate>

                </asp:Repeater>

            </div>
            </ContentTemplate>

            </asp:UpdatePanel>
            <asp:Panel ID="pnlKhongCoDuLieu"
                runat="server"
                CssClass="history-empty"
                Visible="true">

                <h3>Chưa có lịch sử khám bệnh</h3>

                <p>
                    Khi bạn hoàn thành buổi khám và có phiếu khám,
                    thông tin sẽ được hiển thị tại đây.
                </p>

            </asp:Panel>

        </div>
    </section>
    <script>
        (function () {
            function dangKyDonDuLieuKhiLoi() {
                var ajax = window.Sys && window.Sys.WebForms;
                if (!ajax) return;

                var manager = ajax.PageRequestManager.getInstance();
                if (manager.leoCareDonLichSuKhamDaDangKy) return;
                manager.leoCareDonLichSuKhamDaDangKy = true;
                manager.add_endRequest(function (sender, args) {
                    if (!args.get_error()) return;
                    var panel = document.getElementById("<%= upLichSuKham.ClientID %>");
                    var boDem = document.getElementById("<%= lblTongLanKham.ClientID %>");
                    if (panel) panel.textContent = "Không thể tải lịch sử khám.";
                    if (boDem) boDem.textContent = "";
                });
            }

            // Đặt ngoài UpdatePanel và đăng ký trước script thông báo dùng chung ở master.
            if (document.readyState === "loading")
                document.addEventListener("DOMContentLoaded", dangKyDonDuLieuKhiLoi);
            else
                dangKyDonDuLieuKhiLoi();
        })();
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
