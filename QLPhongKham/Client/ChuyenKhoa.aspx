<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="ChuyenKhoa.aspx.cs" Inherits="QLPhongKham.Client.ChuyenKhoa" %>
<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .specialty-page {
            padding: 70px 0 90px;
            min-height: 65vh;
            background: #f5fafc;
        }

        .specialty-heading {
            text-align: center;
            margin-bottom: 45px;
        }

        .specialty-heading span {
            display: block;
            margin-bottom: 12px;
            color: #087cae;
            font-size: 12px;
            font-weight: 800;
            letter-spacing: 1.5px;
        }

        .specialty-heading h1 {
            margin-bottom: 15px;
            color: #193b50;
            font-size: clamp(28px, 4vw, 42px);
        }

        .specialty-heading p {
            color: #64748b;
            font-size: 14px;
            line-height: 1.8;
        }

        .specialty-list-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 24px;
        }

        .specialty-list-card {
            display: flex;
            flex-direction: column;
            padding: 30px;
            background: #fff;
            border: 1px solid #e5edf2;
            border-radius: 17px;
            transition: 0.25s ease;
            min-width: 0;
        }

        .specialty-list-card:hover {
            transform: translateY(-5px);
            border-color: #b9dfee;
            box-shadow: 0 12px 30px rgba(25, 59, 80, 0.08);
        }

        .specialty-icon {
            display: grid;
            place-items: center;
            width: 60px;
            height: 60px;
            margin-bottom: 22px;
            border-radius: 16px;
            font-size: 25px;
        }

        .specialty-icon.blue {
            color: #1686c0;
            background: #e8f5fc;
        }

        .specialty-icon.pink {
            color: #d76d98;
            background: #fff0f5;
        }

        .specialty-icon.green {
            color: #229d7c;
            background: #e9f8f2;
        }

        .specialty-icon.orange {
            color: #d98b3b;
            background: #fff4e8;
        }

        .specialty-icon.purple {
            color: #8b75c8;
            background: #f2effc;
        }

        .specialty-icon.cyan {
            color: #269ba9;
            background: #e8f8fa;
        }

        .specialty-list-card h3 {
            margin-bottom: 12px;
            color: #23465b;
            font-size: 18px;
        }

        .specialty-list-card p {
            flex: 1;
            min-height: 55px;
            margin-bottom: 22px;
            color: #64748b;
            font-size: 13px;
            line-height: 1.8;
        }

        .specialty-list-link {
            color: #087cae;
            font-size: 13px;
            font-weight: 700;
        }

        .specialty-list-link i {
            margin-left: 6px;
        }

        @media (max-width: 900px) {
            .specialty-list-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 650px) {
            .specialty-page {
                padding: 50px 0;
            }

            .specialty-list-grid {
                grid-template-columns: 1fr;
                gap: 18px;
            }

            .specialty-list-card {
                padding: 25px;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <section class="specialty-page">
        <div class="container">

            <div class="specialty-heading">
                <span>CHUYÊN KHOA LEOCARE</span>

                <h1>Khám phá các chuyên khoa</h1>

                <p>
                    Tìm hiểu các chuyên khoa tại LEOCare
                    để lựa chọn dịch vụ chăm sóc sức khỏe phù hợp.
                </p>
            </div>

            <div class="specialty-list-grid">

                <asp:Repeater ID="rptChuyenKhoa" runat="server">
                    <ItemTemplate>

                        <div class="specialty-list-card">

                            <div class='<%# LayClassIcon(Convert.ToString(Eval("TenChuyenKhoa"))) %>'>
                                <i class='<%# LayClassFontAwesome(Convert.ToString(Eval("TenChuyenKhoa"))) %>'></i>
                            </div>

                            <h3><%#: Eval("TenChuyenKhoa") %></h3>

                            

                            <a href='<%# ResolveUrl("~/Client/ChiTietChuyenKhoa.aspx?id=" + Eval("MaChuyenKhoa")) %>'
                               class="specialty-list-link">
                                Xem chi tiết
                                <i class="fa-solid fa-arrow-right"></i>
                            </a>

                        </div>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

        </div>
    </section>

</asp:Content>

<asp:Content ID="Content3"
    ContentPlaceHolderID="scripts"
    runat="server">
</asp:Content>
