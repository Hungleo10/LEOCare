<%@ Page Title="Trang chủ Admin" Language="C#" MasterPageFile="~/Admin/SiteAdmin.master" AutoEventWireup="true" CodeBehind="TrangChuAdmin.aspx.cs" Inherits="QLPhongKham.Admin.TrangChuAdmin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .dashboard {
            max-width: 1600px;
            margin: auto;
            color: #243247;
        }

        .dashboard * {
            box-sizing: border-box;
        }

        /* BANNER */
        .welcome-banner {
            position: relative;
            overflow: hidden;
            padding: 36px 40px;
            min-height: 225px;
            border-radius: 22px;
            background: linear-gradient(120deg, #102d50, #126b83 65%, #16a6a0);
            color: white;
            display: flex;
            align-items: center;
            justify-content: space-between;
            box-shadow: 0 12px 30px rgba(18, 76, 110, .18);
            margin-bottom: 28px;
        }

        .welcome-banner::before {
            content: "";
            position: absolute;
            width: 330px;
            height: 330px;
            border: 1px solid rgba(255,255,255,.13);
            border-radius: 50%;
            right: 100px;
            top: -170px;
        }

        .welcome-banner::after {
            content: "";
            position: absolute;
            width: 260px;
            height: 260px;
            border: 1px solid rgba(255,255,255,.13);
            border-radius: 50%;
            right: -40px;
            bottom: -170px;
        }

        .welcome-content {
            position: relative;
            z-index: 2;
            max-width: 650px;
        }

        .welcome-label {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 7px 13px;
            border-radius: 30px;
            background: rgba(255,255,255,.14);
            color: #d9ffff;
            font-size: 12px;
            font-weight: 700;
            letter-spacing: 1px;
            text-transform: uppercase;
            margin-bottom: 17px;
        }

        .welcome-content h1 {
            font-size: 31px;
            line-height: 1.3;
            margin: 0 0 12px;
            font-weight: 750;
            color: white;
        }

        .welcome-content p {
            color: #d9edf3;
            margin: 0;
            font-size: 15px;
            line-height: 1.7;
        }

        .welcome-admin {
            color: #a7fff0;
        }

        .banner-art {
            position: relative;
            z-index: 2;
            width: 185px;
            height: 160px;
            margin-right: 55px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 110px;
            color: rgba(255,255,255,.9);
        }

        .banner-art .plus {
            position: absolute;
            top: 0;
            right: 0;
            font-size: 42px;
            color: #8fffe3;
        }

        /* SECTION TITLE */
        .section-heading {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin: 30px 0 17px;
        }

        .section-heading h2 {
            font-size: 19px;
            font-weight: 750;
            margin: 0;
            color: #193653;
        }

        .section-heading p {
            margin: 5px 0 0;
            font-size: 13px;
            color: #8190a3;
        }

        .today-label {
            padding: 8px 13px;
            background: #e9f7f6;
            color: #078b82;
            border-radius: 30px;
            font-size: 12px;
            font-weight: 700;
        }

        /* STATISTICS */
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 18px;
        }

        .stat-card {
            background: white;
            padding: 22px;
            border-radius: 16px;
            border: 1px solid #edf1f5;
            box-shadow: 0 5px 18px rgba(30, 60, 90, .045);
            position: relative;
            overflow: hidden;
            transition: transform .25s, box-shadow .25s;
        }

        .stat-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 25px rgba(30, 60, 90, .09);
        }

        .stat-top {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 20px;
        }

        .stat-icon {
            width: 48px;
            height: 48px;
            border-radius: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 21px;
        }

        .icon-blue { background: #e9f1ff; color: #3676df; }
        .icon-green { background: #e6f8f1; color: #10a477; }
        .icon-orange { background: #fff2e5; color: #ef963b; }
        .icon-purple { background: #f1eaff; color: #8a62dc; }

        .stat-caption {
            color: #8592a3;
            font-size: 13px;
            font-weight: 600;
        }

        .stat-number {
            display: block;
            font-size: 34px;
            line-height: 1.2;
            font-weight: 800;
            color: #203b59;
            margin-top: 8px;
        }

        .stat-bottom {
            border-top: 1px solid #f0f2f5;
            margin-top: 17px;
            padding-top: 13px;
            font-size: 12px;
            color: #8794a4;
        }

        /* QUICK ACCESS */
        .quick-grid {
            display: grid;
            grid-template-columns: repeat(4, minmax(0, 1fr));
            gap: 16px;
        }

        .quick-card {
            background: white;
            border: 1px solid #edf1f5;
            border-radius: 15px;
            padding: 20px;
            text-decoration: none;
            color: inherit;
            display: flex;
            align-items: center;
            gap: 15px;
            transition: all .25s;
            box-shadow: 0 4px 14px rgba(30,60,90,.035);
        }

        .quick-card:hover {
            transform: translateY(-4px);
            border-color: #b8d8e8;
            box-shadow: 0 10px 22px rgba(30,60,90,.08);
        }

        .quick-icon {
            width: 46px;
            height: 46px;
            min-width: 46px;
            border-radius: 13px;
            background: #edf7fb;
            color: #16839c;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 19px;
        }

        .quick-info strong {
            display: block;
            font-size: 14px;
            color: #29435e;
            margin-bottom: 5px;
        }

        .quick-info span {
            font-size: 12px;
            color: #8a98a8;
        }

        .quick-arrow {
            margin-left: auto;
            color: #aab7c5;
        }

        /* WORKFLOW */
        .overview-panel {
            background: white;
            border: 1px solid #edf1f5;
            border-radius: 17px;
            padding: 25px;
            box-shadow: 0 5px 18px rgba(30,60,90,.04);
        }

        .workflow {
            display: grid;
            grid-template-columns: repeat(5, minmax(0, 1fr));
            gap: 12px;
            margin-top: 23px;
        }

        .workflow-item {
            position: relative;
            text-align: center;
            padding: 18px 10px;
            border-radius: 13px;
            background: #f7fafc;
        }

        .workflow-item:not(:last-child)::after {
            content: "→";
            position: absolute;
            right: -14px;
            top: 31px;
            z-index: 2;
            color: #8ca9bc;
            font-size: 20px;
            font-weight: bold;
        }

        .workflow-icon {
            width: 48px;
            height: 48px;
            margin: 0 auto 12px;
            border-radius: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e6f2f8;
            color: #167b9b;
            font-size: 20px;
        }

        .workflow-item strong {
            display: block;
            color: #29435e;
            font-size: 13px;
        }

        .workflow-item span {
            display: block;
            color: #8a98a8;
            font-size: 11px;
            margin-top: 6px;
        }

        .dashboard-footer {
            text-align: center;
            color: #9aa6b4;
            font-size: 12px;
            padding: 25px 0 5px;
        }

        @media (max-width: 1100px) {
            .stats-grid, .quick-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }

            .banner-art {
                margin-right: 10px;
            }
        }

        @media (max-width: 650px) {
            .welcome-banner {
                padding: 27px 23px;
                min-height: 190px;
            }

            .welcome-content h1 {
                font-size: 24px;
            }

            .banner-art {
                display: none;
            }

            .stats-grid, .quick-grid {
                grid-template-columns: 1fr;
            }

            .section-heading {
                align-items: flex-start;
                gap: 10px;
            }

            .workflow {
                grid-template-columns: 1fr;
            }

            .workflow-item:not(:last-child)::after {
                content: "↓";
                right: 50%;
                top: auto;
                bottom: -19px;
            }
        }
    </style>

<div class="dashboard">
    
    <!-- BANNER CHÀO MỪNG -->
        <section class="welcome-banner">
            <div class="welcome-content">
                <div class="welcome-label">
                    <i class="fa-solid fa-heart-pulse"></i>
                    MEDICAL MANAGEMENT SYSTEM
                </div>

                <h1>
                    Xin chào,
                    <span class="welcome-admin">
                        <asp:Label ID="lblTenAdmin" runat="server" />
                    </span>
                    !
                </h1>

                <p>
                    Chào mừng bạn đến với hệ thống quản lý phòng khám.
                    Chúc bạn một ngày làm việc hiệu quả và thuận lợi.
                </p>
            </div>

            <div class="banner-art">
                <i class="fa-solid fa-hospital"></i>
                <i class="fa-solid fa-plus plus"></i>
            </div>
        </section>

        <!-- THỐNG KÊ -->
        <div class="section-heading">
            <div>
                <h2>Tổng quan hệ thống</h2>
                <p>Các chỉ số hoạt động chính của phòng khám</p>
            </div>

            <div class="today-label">
                <i class="fa-regular fa-calendar"></i>
                HÔM NAY
            </div>
        </div>

        <div class="stats-grid">

            <div class="stat-card">
                <div class="stat-top">
                    <div class="stat-icon icon-blue">
                        <i class="fa-solid fa-users"></i>
                    </div>
                    <span class="stat-caption">BỆNH NHÂN</span>
                </div>

                <span class="stat-caption">Tổng số bệnh nhân</span>
                <asp:Label ID="lblBenhNhan" runat="server"
                    CssClass="stat-number" Text="0" />

                <div class="stat-bottom">
                    <i class="fa-solid fa-chart-simple"></i>
                    Dữ liệu bệnh nhân toàn hệ thống
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-top">
                    <div class="stat-icon icon-green">
                        <i class="fa-solid fa-user-doctor"></i>
                    </div>
                    <span class="stat-caption">ĐỘI NGŨ Y TẾ</span>
                </div>

                <span class="stat-caption">Tổng số bác sĩ</span>
                <asp:Label ID="lblBacSi" runat="server"
                    CssClass="stat-number" Text="0" />

                <div class="stat-bottom">
                    <i class="fa-solid fa-stethoscope"></i>
                    Đội ngũ bác sĩ phòng khám
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-top">
                    <div class="stat-icon icon-orange">
                        <i class="fa-solid fa-calendar-check"></i>
                    </div>
                    <span class="stat-caption">LỊCH HẸN</span>
                </div>

                <span class="stat-caption">Lịch hẹn trong hôm nay</span>
                <asp:Label ID="lblLichHen" runat="server"
                    CssClass="stat-number" Text="0" />

                <div class="stat-bottom">
                    <i class="fa-regular fa-clock"></i>
                    Số lịch hẹn theo ngày hiện tại
                </div>
            </div>

            <div class="stat-card">
                <div class="stat-top">
                    <div class="stat-icon icon-purple">
                        <i class="fa-solid fa-file-medical"></i>
                    </div>
                    <span class="stat-caption">LƯỢT KHÁM</span>
                </div>

                <span class="stat-caption">Lượt khám trong hôm nay</span>
                <asp:Label ID="lblLuotKham" runat="server"
                    CssClass="stat-number" Text="0" />

                <div class="stat-bottom">
                    <i class="fa-solid fa-heart-pulse"></i>
                    Hoạt động khám bệnh hôm nay
                </div>
            </div>

        </div>

        <!-- TRUY CẬP NHANH -->
        <div class="section-heading">
            <div>
                <h2>Truy cập nhanh</h2>
                <p>Các chức năng quản lý thường sử dụng</p>
            </div>
        </div>

        <div class="quick-grid">

            <a href="QuanLyLichHen.aspx" class="quick-card">
                <div class="quick-icon">
                    <i class="fa-solid fa-calendar-days"></i>
                </div>
                <div class="quick-info">
                    <strong>Quản lý lịch hẹn</strong>
                    <span>Theo dõi lịch khám</span>
                </div>
                <i class="fa-solid fa-chevron-right quick-arrow"></i>
            </a>

            <a href="QuanLyBenhNhan.aspx" class="quick-card">
                <div class="quick-icon">
                    <i class="fa-solid fa-user-group"></i>
                </div>
                <div class="quick-info">
                    <strong>Quản lý bệnh nhân</strong>
                    <span>Hồ sơ bệnh nhân</span>
                </div>
                <i class="fa-solid fa-chevron-right quick-arrow"></i>
            </a>

            <a href="QuanLyBacSi.aspx" class="quick-card">
                <div class="quick-icon">
                    <i class="fa-solid fa-user-doctor"></i>
                </div>
                <div class="quick-info">
                    <strong>Quản lý bác sĩ</strong>
                    <span>Thông tin đội ngũ y tế</span>
                </div>
                <i class="fa-solid fa-chevron-right quick-arrow"></i>
            </a>

            <a href="QuanLyThuoc.aspx" class="quick-card">
                <div class="quick-icon">
                    <i class="fa-solid fa-pills"></i>
                </div>
                <div class="quick-info">
                    <strong>Quản lý thuốc</strong>
                    <span>Danh mục thuốc</span>
                </div>
                <i class="fa-solid fa-chevron-right quick-arrow"></i>
            </a>

        </div>

        <!-- QUY TRÌNH HOẠT ĐỘNG -->
        <div class="section-heading">
            <div>
                <h2>Quy trình hoạt động phòng khám</h2>
                <p>Sơ đồ tổng quan các bước trong quá trình phục vụ bệnh nhân</p>
            </div>
        </div>

        <div class="overview-panel">
            <div class="workflow">

                <div class="workflow-item">
                    <div class="workflow-icon">
                        <i class="fa-solid fa-user-plus"></i>
                    </div>
                    <strong>Tiếp nhận</strong>
                    <span>Thông tin bệnh nhân</span>
                </div>

                <div class="workflow-item">
                    <div class="workflow-icon">
                        <i class="fa-solid fa-calendar-check"></i>
                    </div>
                    <strong>Đặt lịch</strong>
                    <span>Đăng ký lịch khám</span>
                </div>

                <div class="workflow-item">
                    <div class="workflow-icon">
                        <i class="fa-solid fa-stethoscope"></i>
                    </div>
                    <strong>Khám bệnh</strong>
                    <span>Bác sĩ thăm khám</span>
                </div>

                <div class="workflow-item">
                    <div class="workflow-icon">
                        <i class="fa-solid fa-prescription"></i>
                    </div>
                    <strong>Kê đơn</strong>
                    <span>Chỉ định thuốc</span>
                </div>

                <div class="workflow-item">
                    <div class="workflow-icon">
                        <i class="fa-solid fa-folder-open"></i>
                    </div>
                    <strong>Lưu hồ sơ</strong>
                    <span>Quản lý phiếu khám</span>
                </div>

            </div>
        </div>

        <div class="dashboard-footer">
            HỆ THỐNG QUẢN LÝ PHÒNG KHÁM
            <br />
            Medical Management System
        </div>

    </div>
</asp:Content>