
<%@ Page Title="Lịch làm việc"
    Language="C#"
    MasterPageFile="~/BacSi/BacSi.Master"
    AutoEventWireup="true"
    CodeBehind="LichLamViec.aspx.cs"
    Inherits="QLPhongKham.BacSi.LichLamViec" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .schedule-page {
            max-width: 1300px;
            margin: 0 auto;
            padding: 28px 20px;
            font-family: 'Segoe UI', sans-serif;
            color: #1e293b;
        }

        .schedule-header {
            margin-bottom: 26px;
        }

        .schedule-header h1 {
            font-size: 28px;
            font-weight: 750;
            color: #0f172a;
            margin: 0 0 8px;
        }

        .schedule-header p {
            color: #64748b;
            font-size: 14px;
            margin: 0;
        }

        .schedule-stats {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 18px;
            margin-bottom: 26px;
        }

        .schedule-stat {
            background: #fff;
            padding: 24px;
            border-radius: 16px;
            border: 1px solid #e2e8f0;
            box-shadow: 0 4px 16px rgba(15,23,42,.04);
        }

        .schedule-stat .stat-label {
            color: #64748b;
            font-size: 13px;
            margin-bottom: 12px;
        }

        .schedule-stat .stat-value {
            font-size: 30px;
            font-weight: 750;
            color: #0f766e;
        }

        .schedule-panel {
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 18px;
            overflow: hidden;
            box-shadow: 0 4px 18px rgba(15,23,42,.04);
        }

        .schedule-panel-header {
            padding: 22px 24px;
            border-bottom: 1px solid #e2e8f0;
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 16px;
            flex-wrap: wrap;
        }

        .schedule-panel-header h2 {
            font-size: 19px;
            margin: 0;
            color: #0f172a;
        }

        .schedule-filter {
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .schedule-input {
            padding: 10px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            font-size: 14px;
            outline: none;
        }

        .schedule-input:focus {
            border-color: #0d9488;
        }

        .schedule-btn {
            border: none;
            border-radius: 9px;
            padding: 11px 18px;
            background: #0d9488;
            color: white;
            font-weight: 600;
            cursor: pointer;
        }

        .schedule-btn:hover {
            background: #0f766e;
        }

        .schedule-table-wrap {
            width: 100%;
            overflow-x: auto;
        }

        .schedule-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 580px;
        }

        .schedule-table th {
            background: #f8fafc;
            padding: 16px 20px;
            font-size: 13px;
            font-weight: 650;
            color: #475569;
            text-align: left;
            border-bottom: 1px solid #e2e8f0;
        }

        .schedule-table td {
            padding: 17px 20px;
            border-bottom: 1px solid #f1f5f9;
            font-size: 14px;
        }

        .schedule-table tr:hover td {
            background: #f8fafc;
        }

        .schedule-time {
            color: #0f766e;
            font-weight: 650;
        }

        .schedule-empty {
            padding: 35px 20px;
            text-align: center;
            color: #64748b;
        }
        
        .schedule-btn-reset {
            background: #f1f5f9;
            color: #334155;
            border: 1px solid #cbd5e1;
        }

        .schedule-btn-reset:hover {
            background: #e2e8f0;
        }
        /* AJAX Loading */
        .schedule-loading-overlay {
            position: fixed;
            inset: 0;
            z-index: 99999;
            background: rgba(20, 45, 60, 0.15);
            backdrop-filter: blur(2px);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .schedule-loading-box {
            background: #fff;
            padding: 28px 40px;
            border-radius: 16px;
            text-align: center;
            box-shadow: 0 10px 40px rgba(0, 0, 0, 0.1);
            max-width: 90%;
            box-sizing: border-box;
        }

        .schedule-spinner {
            width: 42px;
            height: 42px;
            border: 4px solid #e0f2ed;
            border-top-color: #159b83;
            border-radius: 50%;
            margin: 0 auto 16px;
            animation: scheduleSpin 0.8s linear infinite;
        }

        .schedule-loading-box h4 {
            margin: 0 0 8px;
            color: #193b53;
            font-size: 16px;
        }

        .schedule-loading-box p {
            margin: 0;
            color: #788b9d;
            font-size: 13px;
        }

        @keyframes scheduleSpin {
            to {
                transform: rotate(360deg);
            }
        }


        @media (max-width: 768px) {
            .schedule-page {
                padding: 18px 12px;
            }

            .schedule-header h1 {
                font-size: 23px;
            }

            .schedule-stats {
                grid-template-columns: 1fr;
                gap: 12px;
            }

            .schedule-stat {
                padding: 18px;
            }

            .schedule-panel-header {
                padding: 18px;
            }

            .schedule-filter {
                width: 100%;
                flex-wrap: wrap;
            }

            .schedule-input {
                flex: 1;
                min-width: 140px;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">
     <asp:UpdatePanel
        ID="upLichLamViec"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

    <div class="schedule-page">

        <div class="schedule-header">
            <h1>Lịch làm việc của tôi</h1>
            <p>
                Theo dõi các ca làm việc và thời gian khám
                được phân công.
            </p>
        </div>

        <!-- THỐNG KÊ -->
        <div class="schedule-stats">

            <div class="schedule-stat">
                <div class="stat-label">Tổng ca làm việc</div>
                <div class="stat-value">
                    <asp:Label ID="lblTongCa"
                        runat="server" Text="0" />
                </div>
            </div>

            <div class="schedule-stat">
                <div class="stat-label">Ca làm hôm nay</div>
                <div class="stat-value">
                    <asp:Label ID="lblCaHomNay"
                        runat="server" Text="0" />
                </div>
            </div>

            <div class="schedule-stat">
                <div class="stat-label">Ca làm sắp tới</div>
                <div class="stat-value">
                    <asp:Label ID="lblCaSapToi"
                        runat="server" Text="0" />
                </div>
            </div>

        </div>

        <!-- DANH SÁCH LỊCH -->
        <div class="schedule-panel">

            <div class="schedule-panel-header">

                <h2>Danh sách lịch làm việc</h2>

                <div class="schedule-filter">

                    <asp:TextBox
                        ID="txtNgayLoc"
                        runat="server"
                        TextMode="Date"
                        CssClass="schedule-input" />

                    <asp:Button
                        ID="btnLoc"
                        runat="server"
                        Text="Lọc lịch"
                        CssClass="schedule-btn"
                        CausesValidation="false"
                        OnClick="btnLoc_Click" />
                    
                    <asp:Button
                        ID="btnXemTatCa"
                        runat="server"
                        Text="Xem tất cả"
                        CssClass="schedule-btn schedule-btn-reset"
                        CausesValidation="false"
                        OnClick="btnXemTatCa_Click" />


                </div>

            </div>

            <div class="schedule-table-wrap">

                <asp:GridView
                    ID="gvLichLamViec"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="schedule-table"
                    GridLines="None"
                    ShowHeaderWhenEmpty="True"
                    EmptyDataText="Không có lịch làm việc."
                    UseAccessibleHeader="True">

                    <Columns>

                        <asp:BoundField
                            DataField="NgayLam"
                            HeaderText="Ngày làm việc"
                            DataFormatString="{0:dd/MM/yyyy}" />

                        <asp:TemplateField HeaderText="Giờ bắt đầu">
                            <ItemTemplate>
                                <span class="schedule-time">
                                    <%# ((TimeSpan)Eval("GioBatDau")).ToString(@"hh\:mm") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Giờ kết thúc">
                            <ItemTemplate>
                                <span class="schedule-time">
                                    <%# ((TimeSpan)Eval("GioKetThuc")).ToString(@"hh\:mm") %>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                    <EmptyDataRowStyle CssClass="schedule-empty" />

                </asp:GridView>

            </div>

        </div>

    </div>
            </ContentTemplate>

    </asp:UpdatePanel>

    <asp:UpdateProgress
    ID="upLoadingLichLamViec"
    runat="server"
    AssociatedUpdatePanelID="upLichLamViec"
    DisplayAfter="300"
    DynamicLayout="true">

    <ProgressTemplate>

        <div class="schedule-loading-overlay"
            role="status"
            aria-live="polite">

            <div class="schedule-loading-box">

                <div class="schedule-spinner"></div>

                <h4>Đang tải lịch làm việc...</h4>

                <p>Vui lòng chờ trong giây lát</p>

            </div>

        </div>

    </ProgressTemplate>

</asp:UpdateProgress>
</asp:Content>
