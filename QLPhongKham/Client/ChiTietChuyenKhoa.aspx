<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="ChiTietChuyenKhoa.aspx.cs" Inherits="QLPhongKham.Client.ChiTietChuyenKhoa" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .detail-page {
            min-height: 65vh;
            padding: 70px 0;
            background: #f5fafc;
        }

        .detail-box {
            padding: 35px;
            background: white;
            border: 1px solid #e5edf2;
            border-radius: 18px;
        }

        .detail-box h1 {
            margin-bottom: 15px;
            color: #193b50;
            font-size: clamp(26px, 4vw, 38px);
        }

        .detail-box p {
            color: #64748b;
            font-size: 14px;
            line-height: 1.8;
        }

        .detail-back {
            display: inline-block;
            margin-bottom: 22px;
            color: #087cae;
            font-size: 13px;
            font-weight: 700;
        }
        .detail-label {
            display: inline-block;
            margin-bottom: 15px;
            color: #087cae;
            font-size: 12px;
            font-weight: 800;
            letter-spacing: 1.2px;
        }

        .detail-box p {
            white-space: pre-line;
        }
        .detail-doctors {
            margin-top: 45px;
        }

        .detail-doctors h2 {
            color: #193b50;
            font-size: 27px;
            margin-bottom: 10px;
        }

        .detail-doctors-subtitle {
            color: #64748b;
            font-size: 14px;
            margin-bottom: 28px;
        }

        .detail-doctor-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 24px;
        }

        .detail-doctor-card {
            background: white;
            border: 1px solid #e5edf2;
            border-radius: 17px;
            padding: 30px;
            text-align: center;
            transition: 0.25s ease;
        }

        .detail-doctor-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 30px rgba(25, 59, 80, 0.08);
        }

        .detail-doctor-avatar {
            width: 120px;
            height: 120px;
            margin: 0 auto 20px;
            overflow: hidden;
            border-radius: 50%;
            background: #e8f5fc;
            border: 3px solid #e1f0f8;
        }

        .detail-doctor-avatar img {
            width: 100%;
            height: 100%;
            display: block;
            object-fit: contain;
            object-position: center;
        }

        .detail-doctor-card h3 {
            color: #193b50;
            font-size: 18px;
            margin-bottom: 10px;
        }

        .detail-doctor-card p {
            color: #64748b;
            font-size: 13px;
        }

        .detail-doctor-empty {
            padding: 25px;
            background: white;
            border: 1px solid #e5edf2;
            border-radius: 12px;
            color: #64748b;
            text-align: center;
        }

        .detail-doctor-book {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            margin-top: 20px;
            padding: 12px 22px;
            background: #087cae;
            color: white;
            border-radius: 9px;
            text-decoration: none;
            font-size: 13px;
            font-weight: 700;
            transition: 0.25s ease;
        }

        .detail-doctor-book:hover {
            background: #06658e;
            color: white;
            transform: translateY(-2px);
        }

        /* Khu vực hai nút thao tác bác sĩ */
        .detail-doctor-actions {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 10px;
            margin-top: 20px;
            flex-wrap: wrap;
        }

        /* Nút chi tiết bác sĩ */
        .detail-doctor-detail {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 8px;
            padding: 12px 18px;
            background: #eaf6fc;
            color: #087cae;
            border: 1px solid #b8dfee;
            border-radius: 9px;
            text-decoration: none;
            font-size: 13px;
            font-weight: 700;
            transition: 0.25s ease;
        }

        .detail-doctor-detail:hover {
            background: #d7eef9;
            color: #06658e;
            transform: translateY(-2px);
        }

        /* Điều chỉnh nút đặt lịch khi nằm cạnh nút chi tiết */
        .detail-doctor-actions .detail-doctor-book {
            margin-top: 0;
            padding: 12px 18px;
        }

        /* Responsive trên điện thoại */
        @media (max-width: 480px) {
            .detail-doctor-actions {
                flex-direction: column;
                align-items: stretch;
            }

            .detail-doctor-actions a {
                width: 100%;
                box-sizing: border-box;
            }
        }


        @media (max-width: 900px) {
            .detail-doctor-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 650px) {
            .detail-doctor-grid {
                grid-template-columns: 1fr;
            }

            .detail-doctors h2 {
                font-size: 23px;
            }
        }
        @media (max-width: 650px) {
            .detail-page {
                padding: 45px 0;
            }

            .detail-box {
                padding: 24px;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="detail-page">
        <div class="container">

            <a href="<%= ResolveUrl("~/Client/ChuyenKhoa.aspx") %>"
               class="detail-back">
                <i class="fa-solid fa-arrow-left"></i>
                Quay lại danh sách chuyên khoa
            </a>

            <div class="detail-box">

                <span class="detail-label">
                    CHUYÊN KHOA LEOCARE
                </span>

                <h1>
                    <asp:Literal
                        ID="litTenChuyenKhoa"
                        runat="server"
                        Mode="Encode" />
                </h1>

                <p>
                    <asp:Literal
                        ID="litMoTa"
                        runat="server"
                        Mode="Encode" />
                </p>

            </div>
            <div class="detail-doctors">

                <h2>Đội ngũ bác sĩ</h2>

                <p class="detail-doctors-subtitle">
                    Các bác sĩ thuộc chuyên khoa bạn đang tìm hiểu.
                </p>

                <div class="detail-doctor-grid">

                    <asp:Repeater ID="rptBacSi" runat="server">
                        <ItemTemplate>

                            <div class="detail-doctor-card">

                                <div class="detail-doctor-avatar">

                                    <img
                                        src='<%#: ResolveUrl(QLPhongKham.Client.AnhBacSi.LayDuongDan(
                                            Server, Convert.ToString(Eval("AnhDaiDien")))) %>'
                                        alt='<%# "Ảnh bác sĩ " + Server.HtmlEncode(Convert.ToString(Eval("HoTen"))) %>' />

                                </div>

                                <h3>
                                    <%#: Eval("HoTen") %>
                                </h3>

                                <p>
                                    Bác sĩ chuyên khoa
                                </p>
                                <div class="detail-doctor-actions">

                                    <!-- Xem chi tiết bác sĩ -->
                                    <a href='<%# ResolveUrl("~/Client/ChiTietBacSi.aspx?MaBacSi=" + Eval("MaBacSi")) %>'
                                       class="detail-doctor-detail">

                                        <i class="fa-regular fa-address-card"></i>
                                        Chi tiết bác sĩ

                                    </a>

                                    <!-- Đặt lịch khám -->
                                    <a href='<%# ResolveUrl("~/Client/DatLichKham.aspx?MaBacSi=" + Eval("MaBacSi")) %>'
                                       class="detail-doctor-book">

                                        <i class="fa-regular fa-calendar-check"></i>
                                        Đặt lịch khám

                                    </a>

                                </div>
                            </div>

                        </ItemTemplate>
                    </asp:Repeater>

                </div>

                <asp:Panel
                    ID="pnlKhongCoBacSi"
                    runat="server"
                    Visible="false"
                    CssClass="detail-doctor-empty">

                    Hiện chưa có thông tin bác sĩ thuộc chuyên khoa này.

                </asp:Panel>

            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
