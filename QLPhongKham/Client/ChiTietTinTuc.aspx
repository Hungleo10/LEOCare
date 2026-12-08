<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="ChiTietTinTuc.aspx.cs" Inherits="QLPhongKham.Client.ChiTietTinTuc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .article-page {
            background: #f8fafc;
            min-height: 75vh;
            padding: 45px 20px 75px;
        }

        .article-container {
            max-width: 900px;
            margin: 0 auto;
        }

        .article-back {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            color: #0284c7;
            font-weight: 600;
            text-decoration: none;
            margin-bottom: 25px;
        }

        .article-back:hover {
            color: #0369a1;
            text-decoration: underline;
        }

        .article-card {
            background: white;
            border-radius: 20px;
            padding: 42px;
            box-shadow: 0 8px 35px rgba(15, 23, 42, .06);
        }

        .article-category {
            display: inline-block;
            background: #e0f2fe;
            color: #0369a1;
            border-radius: 30px;
            padding: 7px 15px;
            font-size: 13px;
            font-weight: 700;
            margin-bottom: 18px;
        }

        .article-title {
            font-size: clamp(27px, 4vw, 38px);
            line-height: 1.4;
            font-weight: 800;
            color: #193b50;
            margin: 0 0 20px;
            overflow-wrap: anywhere;
        }

        .article-date {
            color: #94a3b8;
            font-size: 14px;
            margin-bottom: 25px;
        }

        .article-summary {
            font-size: 17px;
            line-height: 1.9;
            font-weight: 500;
            color: #475569;
            padding: 20px;
            background: #f0f9ff;
            border-left: 4px solid #0284c7;
            border-radius: 8px;
            margin-bottom: 30px;
            overflow-wrap: anywhere;
        }

        .article-image {
            width: 100%;
            max-height: 470px;
            object-fit: cover;
            border-radius: 14px;
            display: block;
            margin-bottom: 35px;
        }

        .article-content {
            font-size: 16px;
            line-height: 2;
            color: #334155;
            overflow-wrap: anywhere;
            white-space: pre-wrap;
        }

        .article-divider {
            height: 1px;
            background: #e2e8f0;
            margin: 35px 0 25px;
        }

        .article-not-found {
            text-align: center;
            background: white;
            padding: 65px 25px;
            border-radius: 18px;
            box-shadow: 0 8px 30px rgba(15,23,42,.05);
        }

        .article-not-found h2 {
            color: #193b50;
            margin-bottom: 12px;
        }

        .article-not-found p {
            color: #64748b;
            margin-bottom: 25px;
        }

        .article-button {
            display: inline-block;
            padding: 12px 22px;
            background: #0284c7;
            color: white;
            border-radius: 9px;
            text-decoration: none;
            font-weight: 600;
        }

        .article-button:hover {
            background: #0369a1;
            color: white;
        }

        @media (max-width: 600px) {
            .article-page {
                padding: 25px 14px 50px;
            }

            .article-card {
                padding: 23px 18px;
                border-radius: 14px;
            }

            .article-summary {
                font-size: 15px;
                padding: 15px;
            }

            .article-content {
                font-size: 15px;
                line-height: 1.9;
            }

            .article-image {
                max-height: 280px;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <main class="article-page">
        <div class="article-container">

            <a href='<%= ResolveUrl("~/Client/TinTuc.aspx") %>'
               class="article-back">
                &larr; Quay lại danh sách tin tức
            </a>

            <asp:Panel
                ID="pnlBaiViet"
                runat="server"
                Visible="false"
                CssClass="article-card">

                <asp:Label
                    ID="lblDanhMuc"
                    runat="server"
                    CssClass="article-category" />

                <h1 class="article-title">
                    <asp:Literal
                        ID="litTieuDe"
                        runat="server"
                        Mode="Encode" />
                </h1>

                <div class="article-date">
                    Ngày đăng:
                    <asp:Label
                        ID="lblNgayDang"
                        runat="server" />
                </div>

                <div class="article-summary">
                    <asp:Literal
                        ID="litTomTat"
                        runat="server"
                        Mode="Encode" />
                </div>

                <asp:Image
                    ID="imgAnhDaiDien"
                    runat="server"
                    CssClass="article-image"
                    AlternateText="Ảnh đại diện bài viết"
                    Visible="false" />

                <div class="article-content">
                    <asp:Literal
                        ID="litNoiDung"
                        runat="server"
                        Mode="Encode" />
                </div>

                <div class="article-divider"></div>

                <a href='<%= ResolveUrl("~/Client/TinTuc.aspx") %>'
                   class="article-button">
                    Xem thêm tin tức
                </a>

            </asp:Panel>

            <asp:Panel
                ID="pnlKhongTimThay"
                runat="server"
                Visible="false"
                CssClass="article-not-found">

                <h2>Không tìm thấy bài viết</h2>

                <p>
                    Bài viết không tồn tại hoặc hiện chưa được xuất bản.
                </p>

                <a href='<%= ResolveUrl("~/Client/TinTuc.aspx") %>'
                   class="article-button">
                    Quay lại trang Tin tức
                </a>

            </asp:Panel>

        </div>
    </main>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
