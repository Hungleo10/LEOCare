<%@ Page Title="Tổng quan bác sĩ"
    Language="C#"
    MasterPageFile="~/BacSi/BacSi.Master"
    AutoEventWireup="true"
    CodeBehind="TrangChuBacSi.aspx.cs"
    Inherits="QLPhongKham.BacSi.TrangChuBacSi" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .db-page {
            width: 100%;
            min-width: 0;
        }

        .db-page * {
            box-sizing: border-box;
        }

        /* BANNER */

        .db-welcome {
            background: linear-gradient(
                120deg,
                #123b55,
                #178f87
            );

            border-radius: 18px;
            padding: 32px;
            color: white;
            margin-bottom: 28px;
        }

        .db-welcome h2 {
            margin: 0 0 10px;
            font-size: 27px;
            font-weight: 700;
        }

        .db-welcome p {
            margin: 0;
            color: #e2f5f2;
            line-height: 1.7;
        }

        .db-date {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            margin-top: 18px;
            padding: 9px 14px;
            background: rgba(255, 255, 255, 0.14);
            border-radius: 8px;
            font-size: 13px;
        }

        /* TIÊU ĐỀ */

        .db-section {
            margin-bottom: 28px;
        }

        .db-section-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            flex-wrap: wrap;
            gap: 15px;
            margin-bottom: 18px;
        }

        .db-section-header h3 {
            color: #173b50;
            font-size: 20px;
            margin: 0 0 6px;
        }

        .db-section-header p {
            margin: 0;
            color: #718296;
            font-size: 13px;
        }

        /* THẺ THỐNG KÊ */

        .db-grid {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 18px;
        }

        .db-card {
            background: #ffffff;
            border: 1px solid #e8edf2;
            border-radius: 14px;
            padding: 22px;
            min-width: 0;
            box-shadow: 0 3px 12px rgba(15, 45, 65, 0.04);
            transition: transform 0.2s, box-shadow 0.2s;
        }

        .db-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 8px 20px rgba(15, 45, 65, 0.08);
        }

        .db-icon {
            width: 46px;
            height: 46px;
            border-radius: 12px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 20px;
            margin-bottom: 15px;
        }

        .db-blue {
            background: #eaf2ff;
            color: #2563eb;
        }

        .db-orange {
            background: #fff4df;
            color: #d97706;
        }

        .db-green {
            background: #e5f8f1;
            color: #059669;
        }

        .db-purple {
            background: #f1eafe;
            color: #7c3aed;
        }

        .db-number {
            display: block;
            font-size: 30px;
            font-weight: 700;
            color: #173b50;
            margin-bottom: 7px;
        }

        .db-caption {
            display: block;
            font-size: 14px;
            color: #64748b;
            line-height: 1.5;
        }

        .db-note {
            display: block;
            font-size: 12px;
            color: #94a3b8;
            margin-top: 7px;
        }

        /* BỘ LỌC */

        .db-filter {
            min-width: 145px;
            padding: 11px 16px;
            background: white;
            border: 1px solid #dce5eb;
            border-radius: 9px;
            color: #173b50;
            font-size: 14px;
            outline: none;
            cursor: pointer;
        }

        .db-filter:focus {
            border-color: #178f87;
        }

        .db-period {
            display: block;
            margin: 14px 0 18px;
            color: #64748b;
            font-size: 13px;
        }

        /* BIỂU ĐỒ */

        .db-chart-grid {
            display: grid;
            grid-template-columns: minmax(0, 1.5fr) minmax(0, 1fr);
            gap: 20px;
            margin-top: 22px;
        }

        .db-chart-card {
            background: white;
            border: 1px solid #e8edf2;
            border-radius: 15px;
            padding: 24px;
            min-width: 0;
        }

        .db-chart-card h3 {
            margin: 0 0 8px;
            color: #173b50;
            font-size: 17px;
        }

        .db-chart-card p {
            color: #718296;
            font-size: 13px;
            margin: 0 0 20px;
        }

        .db-chart-area {
            position: relative;
            width: 100%;
            height: 290px;
        }

        .db-chart-area canvas {
            display: block;
            max-width: 100%;
        }

        .db-chart-warning {
            color: #b45309;
            font-size: 13px;
            margin-top: 12px;
        }

        /* TRUY CẬP NHANH */

        .db-quick-grid {
            display: grid;
            grid-template-columns: repeat(5, minmax(0, 1fr));
            gap: 15px;
        }

        .db-quick-link {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            gap: 12px;
            min-height: 115px;
            padding: 18px 12px;
            background: #ffffff;
            border: 1px solid #e0ebe9;
            border-radius: 12px;
            text-decoration: none;
            text-align: center;
            color: #176b68;
            font-size: 14px;
            font-weight: 600;
            transition: all 0.2s;
        }

        .db-quick-link i {
            font-size: 24px;
        }

        .db-quick-link:hover {
            background: #eaf8f5;
            border-color: #178f87;
            transform: translateY(-3px);
            text-decoration: none;
            color: #176b68;
        }

        /* THÔNG BÁO */

        .db-message {
            display: block;
            color: #dc2626;
            font-size: 14px;
            margin-bottom: 12px;
        }

        /* LOADING */

        .db-loading-overlay {
            position: fixed;
            inset: 0;
            background: rgba(15, 23, 42, 0.18);
            z-index: 9999;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .db-loading-box {
            display: flex;
            align-items: center;
            gap: 12px;
            background: white;
            color: #173b50;
            padding: 20px 26px;
            border-radius: 12px;
            box-shadow: 0 8px 25px rgba(0, 0, 0, 0.12);
            font-size: 14px;
        }

        .db-spinner {
            width: 25px;
            height: 25px;
            border: 3px solid #dcefeb;
            border-top-color: #178f87;
            border-radius: 50%;
            animation: dbSpin 0.8s linear infinite;
        }

        @keyframes dbSpin {
            to {
                transform: rotate(360deg);
            }
        }

        /* RESPONSIVE */

        @media (max-width: 1200px) {
            .db-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .db-quick-grid {
                grid-template-columns: repeat(3, minmax(0, 1fr));
            }
        }

        @media (max-width: 900px) {
            .db-chart-grid {
                grid-template-columns: minmax(0, 1fr);
            }
        }

        @media (max-width: 600px) {
            .db-welcome {
                padding: 24px 20px;
            }

            .db-welcome h2 {
                font-size: 21px;
            }

            .db-grid {
                gap: 12px;
            }

            .db-card {
                padding: 16px;
            }

            .db-number {
                font-size: 25px;
            }

            .db-caption {
                font-size: 12px;
            }

            .db-chart-card {
                padding: 16px;
            }

            .db-chart-area {
                height: 250px;
            }

            .db-quick-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .db-section-header h3 {
                font-size: 18px;
            }
        }

        @media (max-width: 360px) {
            .db-grid {
                grid-template-columns: minmax(0, 1fr);
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <!-- BANNER CHÀO MỪNG -->

    <div class="db-page">

        <section class="db-welcome">

            <h2>
                Xin chào,
                <asp:Label ID="lblChaoBacSi"
                    runat="server" />!
            </h2>

            <p>
                Chào mừng bạn đến với hệ thống quản lý
                công việc dành cho bác sĩ tại LEOCare.
            </p>

            <div class="db-date">
                <i class="fa-solid fa-calendar-days"></i>

                <asp:Label ID="lblNgayHienTai"
                    runat="server" />
            </div>

        </section>

        <!-- UPDATE PANEL -->

        <asp:UpdatePanel ID="upDashboard"
            runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

            <ContentTemplate>

                <asp:Label ID="lblThongBao"
                    runat="server"
                    CssClass="db-message" />

                <!-- CÔNG VIỆC HÔM NAY -->

                <section class="db-section">

                    <div class="db-section-header">
                        <div>
                            <h3>Tổng quan công việc</h3>

                            <p>
                                Theo dõi lịch hẹn hôm nay
                                và công việc cần xử lý.
                            </p>
                        </div>
                    </div>

                    <div class="db-grid">

                        <div class="db-card">

                            <div class="db-icon db-blue">
                                <i class="fa-solid fa-calendar-days"></i>
                            </div>

                            <asp:Label ID="lblLichHenHomNay"
                                runat="server"
                                CssClass="db-number"
                                Text="0" />

                            <span class="db-caption">
                                Lịch hẹn hôm nay
                            </span>

                        </div>

                        <div class="db-card">

                            <div class="db-icon db-orange">
                                <i class="fa-solid fa-clock"></i>
                            </div>

                            <asp:Label ID="lblChoXacNhan"
                                runat="server"
                                CssClass="db-number"
                                Text="0" />

                            <span class="db-caption">
                                Chờ xác nhận hôm nay
                            </span>

                        </div>

                        <div class="db-card">

                            <div class="db-icon db-green">
                                <i class="fa-solid fa-circle-check"></i>
                            </div>

                            <asp:Label ID="lblHoanThanh"
                                runat="server"
                                CssClass="db-number"
                                Text="0" />

                            <span class="db-caption">
                                Lịch hẹn hoàn thành hôm nay
                            </span>

                        </div>

                        <div class="db-card">

                            <div class="db-icon db-purple">
                                <i class="fa-solid fa-file-medical"></i>
                            </div>

                            <asp:Label ID="lblChuaKeDon"
                                runat="server"
                                CssClass="db-number"
                                Text="0" />

                            <span class="db-caption">
                                Phiếu khám chưa có đơn
                            </span>

                            <span class="db-note">
                                Tất cả thời gian
                            </span>

                        </div>

                    </div>

                </section>

                <!-- THỐNG KÊ HOẠT ĐỘNG -->

                <section class="db-section">

                    <div class="db-section-header">

                        <div>
                            <h3>Thống kê hoạt động</h3>

                            <p>
                                Theo dõi hoạt động khám bệnh
                                theo từng khoảng thời gian.
                            </p>
                        </div>

                        <asp:DropDownList ID="ddlThoiGian"
                            runat="server"
                            CssClass="db-filter"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlThoiGian_SelectedIndexChanged">

                            <asp:ListItem Text="Tuần này"
                                Value="Tuan" />

                            <asp:ListItem Text="Tháng này"
                                Value="Thang"
                                Selected="True" />

                            <asp:ListItem Text="Năm nay"
                                Value="Nam" />

                        </asp:DropDownList>

                    </div>

                    <asp:Label ID="lblKhoangThoiGian"
                        runat="server"
                        CssClass="db-period" />

                    <div class="db-grid">

                        <div class="db-card">

                            <div class="db-icon db-blue">
                                <i class="fa-solid fa-stethoscope"></i>
                            </div>

                            <asp:Label ID="lblLuotKham"
                                runat="server"
                                CssClass="db-number"
                                Text="0" />

                            <span class="db-caption">
                                Tổng lượt khám
                            </span>

                        </div>

                        <div class="db-card">

                            <div class="db-icon db-green">
                                <i class="fa-solid fa-users"></i>
                            </div>

                            <asp:Label ID="lblBenhNhan"
                                runat="server"
                                CssClass="db-number"
                                Text="0" />

                            <span class="db-caption">
                                Bệnh nhân đã khám
                            </span>

                        </div>

                        <div class="db-card">

                            <div class="db-icon db-purple">
                                <i class="fa-solid fa-prescription-bottle-medical"></i>
                            </div>

                            <asp:Label ID="lblDonThuoc"
                                runat="server"
                                CssClass="db-number"
                                Text="0" />

                            <span class="db-caption">
                                Đơn thuốc hoàn tất
                            </span>

                        </div>

                        <div class="db-card">

                            <div class="db-icon db-orange">
                                <i class="fa-solid fa-chart-pie"></i>
                            </div>

                            <asp:Label ID="lblTyLe"
                                runat="server"
                                CssClass="db-number"
                                Text="--" />

                            <span class="db-caption">
                                Tỷ lệ hoàn thành lịch hẹn
                            </span>

                        </div>

                    </div>

                    <!-- BIỂU ĐỒ -->

                    <div class="db-chart-grid">

                        <div class="db-chart-card">

                            <h3>
                                <i class="fa-solid fa-chart-column"></i>
                                Thống kê lượt khám
                            </h3>

                            <p>
                                Số lượt khám theo thời gian
                            </p>

                            <div class="db-chart-area">
                                <canvas id="dbVisits"></canvas>
                            </div>

                        </div>

                        <div class="db-chart-card">

                            <h3>
                                <i class="fa-solid fa-chart-pie"></i>
                                Trạng thái lịch hẹn
                            </h3>

                            <p>
                                Phân bố lịch hẹn theo trạng thái
                            </p>

                            <div class="db-chart-area">
                                <canvas id="dbStatus"></canvas>
                            </div>

                        </div>

                    </div>

                    <div id="dbChartWarning"
                        class="db-chart-warning"
                        role="status">
                    </div>

                    <asp:HiddenField ID="hfDashboardData"
                        runat="server"
                        ClientIDMode="Static"
                        EnableViewState="false" />

                </section>

            </ContentTemplate>

        </asp:UpdatePanel>

        <!-- TRUY CẬP NHANH -->

        <section class="db-section">

            <div class="db-section-header">
                <div>
                    <h3>Truy cập nhanh</h3>

                    <p>
                        Các chức năng quản lý công việc thường dùng.
                    </p>
                </div>
            </div>

            <div class="db-quick-grid">

                <a class="db-quick-link"
                    href='<%= ResolveUrl("~/BacSi/LichLamViec.aspx") %>'>

                    <i class="fa-solid fa-calendar-days"></i>
                    <span>Lịch làm việc</span>

                </a>

                <a class="db-quick-link"
                    href='<%= ResolveUrl("~/BacSi/LichHenKham.aspx") %>'>

                    <i class="fa-solid fa-calendar-check"></i>
                    <span>Lịch hẹn khám</span>

                </a>

                <a class="db-quick-link"
                    href='<%= ResolveUrl("~/BacSi/QuanLyBuoiKham.aspx") %>'>

                    <i class="fa-solid fa-stethoscope"></i>
                    <span>Quản lý buổi khám</span>

                </a>

                <a class="db-quick-link"
                    href='<%= ResolveUrl("~/BacSi/KeDonThuoc.aspx") %>'>

                    <i class="fa-solid fa-file-prescription"></i>
                    <span>Kê đơn thuốc</span>

                </a>

                <a class="db-quick-link"
                    href='<%= ResolveUrl("~/BacSi/QuanLyBenhNhan.aspx") %>'>

                    <i class="fa-solid fa-users"></i>
                    <span>Quản lý bệnh nhân</span>

                </a>

            </div>

        </section>

    </div>

    <!-- LOADING -->

    <asp:UpdateProgress ID="progressDashboard"
        runat="server"
        AssociatedUpdatePanelID="upDashboard"
        DisplayAfter="300">

        <ProgressTemplate>

            <div class="db-loading-overlay">

                <div class="db-loading-box">

                    <div class="db-spinner"></div>

                    <span>Đang tải dữ liệu thống kê...</span>

                </div>

            </div>

        </ProgressTemplate>

    </asp:UpdateProgress>

    <!-- THƯ VIỆN CHART.JS -->

    <script defer
        src="https://cdn.jsdelivr.net/npm/chart.js@4.4.9/dist/chart.umd.min.js">
    </script>

    <!-- JAVASCRIPT DASHBOARD -->

    <script defer
        src='<%= ResolveUrl("~/BacSi/scripts/dashboard-bacsi.js") %>'>
    </script>

</asp:Content>