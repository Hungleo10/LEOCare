<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="ChiTietBacSi.aspx.cs" Inherits="QLPhongKham.Client.ChiTietBacSi" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .doctor-detail-page {
            background: #f4f9fc;
            padding: 55px 20px 80px;
            min-height: 75vh;
        }

        .doctor-detail-container {
            max-width: 1100px;
            margin: 0 auto;
        }

        .doctor-detail-breadcrumb {
            margin-bottom: 25px;
            color: #718391;
            font-size: 13px;
        }

        .doctor-detail-breadcrumb a {
            color: #087cae;
            text-decoration: none;
        }

        .doctor-profile-card {
            display: grid;
            grid-template-columns: 300px minmax(0, 1fr);
            gap: 35px;
            padding: 35px;
            background: white;
            border: 1px solid #e1edf5;
            border-radius: 18px;
            box-shadow: 0 12px 35px rgba(20, 65, 90, 0.05);
        }

        .doctor-profile-image {
            width: 100%;
            height: 350px;
            object-fit: contain;
            background: #f4f9fc;
            border-radius: 14px;
        }

        .doctor-profile-label {
            color: #119e9c;
            font-size: 12px;
            font-weight: 800;
            letter-spacing: 1px;
        }

        .doctor-profile-info h1 {
            margin: 12px 0 18px;
            color: #193b50;
            font-size: 32px;
        }

        .doctor-profile-info p {
            margin: 12px 0;
            color: #64748b;
            font-size: 14px;
            line-height: 1.8;
        }

        .doctor-profile-info strong {
            color: #304d60;
        }

        .doctor-detail-book {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 9px;
            margin-top: 22px;
            padding: 14px 25px;
            border-radius: 9px;
            background: #087cae;
            color: white;
            text-decoration: none;
            font-size: 14px;
            font-weight: 700;
            transition: 0.25s;
        }

        .doctor-detail-book:hover {
            background: #06658e;
            color: white;
            transform: translateY(-2px);
        }

        .doctor-detail-section {
            margin-top: 28px;
            padding: 30px 35px;
            background: white;
            border: 1px solid #e1edf5;
            border-radius: 16px;
        }

        .doctor-detail-section h2 {
            margin-bottom: 18px;
            color: #193b50;
            font-size: 22px;
        }

        .doctor-detail-section p {
            color: #64748b;
            font-size: 14px;
            line-height: 1.9;
            white-space: pre-line;
        }

        @media (max-width: 800px) {
            .doctor-profile-card {
                grid-template-columns: 1fr;
            }

            .doctor-profile-image {
                max-width: 350px;
                margin: 0 auto;
            }
        }

        @media (max-width: 600px) {
            .doctor-detail-page {
                padding: 30px 14px 55px;
            }

            .doctor-profile-card {
                padding: 20px;
                gap: 22px;
            }

            .doctor-profile-info h1 {
                font-size: 26px;
            }

            .doctor-detail-section {
                padding: 22px 20px;
            }

            .doctor-detail-book {
                width: 100%;
                box-sizing: border-box;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="doctor-detail-page">
        <div class="doctor-detail-container">

            <!-- ĐƯỜNG DẪN -->
            <div class="doctor-detail-breadcrumb">
                <a href='<%= ResolveUrl("~/Client/TrangChuBenhNhan.aspx") %>'>
                    Trang chủ
                </a>
                /
                <a href='<%= ResolveUrl("~/Client/DanhSachBacSi.aspx") %>'>
                    Danh sách bác sĩ
                </a>
                / Chi tiết bác sĩ
            </div>

            <!-- THÔNG TIN BÁC SĨ -->
            <div class="doctor-profile-card">

                <div>
                    <asp:Image ID="imgBacSi"
                        runat="server"
                        CssClass="doctor-profile-image"
                        AlternateText="Ảnh bác sĩ" />
                </div>

                <div class="doctor-profile-info">

                    <span class="doctor-profile-label">
                        HỒ SƠ BÁC SĨ
                    </span>

                    <h1>
                        <asp:Literal ID="litHoTen" runat="server" />
                    </h1>

                    <p>
                        <strong>Chuyên khoa:</strong>
                        <asp:Literal ID="litChuyenKhoa" runat="server" />
                    </p>

                    <p>
                        <strong>Học vị:</strong>
                        <asp:Literal ID="litHocVi" runat="server" />
                    </p>

                    <p>
                        <strong>Kinh nghiệm:</strong>
                        <asp:Literal ID="litKinhNghiem" runat="server" />
                    </p>

                    <asp:HyperLink ID="lnkDatLich"
                        runat="server"
                        CssClass="doctor-detail-book">

                        <i class="fa-regular fa-calendar-check"></i>
                        Đặt lịch khám

                    </asp:HyperLink>

                </div>
            </div>

            <!-- GIỚI THIỆU -->
            <div class="doctor-detail-section">
                <h2>
                    <i class="fa-regular fa-address-card"></i>
                    Giới thiệu bác sĩ
                </h2>

                <p>
                    <asp:Literal ID="litGioiThieu" runat="server" />
                </p>
            </div>

            <!-- QUÁ TRÌNH CÔNG TÁC -->
            <div class="doctor-detail-section">
                <h2>
                    <i class="fa-solid fa-briefcase-medical"></i>
                    Quá trình công tác
                </h2>

                <p>
                    <asp:Literal ID="litQuaTrinhCongTac" runat="server" />
                </p>
            </div>

        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
