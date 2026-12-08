<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="TinTuc.aspx.cs" Inherits="QLPhongKham.Client.TinTuc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .news-page {
            background: #f8fafc;
            padding-bottom: 70px;
            color: #1e293b;
        }

        .news-hero {
            padding: 65px 20px;
            text-align: center;
            background: linear-gradient(120deg, #eaf7fc, #effaf8);
        }

        .news-hero h1 {
            font-size: clamp(28px, 4vw, 42px);
            color: #193b50;
            font-weight: 800;
            margin: 0 0 15px;
        }

        .news-hero p {
            color: #64748b;
            font-size: 16px;
            max-width: 650px;
            margin: auto;
            line-height: 1.8;
        }

        .news-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 40px 20px 0;
        }

        .news-filter {
            display: flex;
            gap: 12px;
            flex-wrap: wrap;
            background: white;
            padding: 22px;
            border-radius: 16px;
            margin-bottom: 32px;
            box-shadow: 0 5px 25px rgba(15,23,42,.05);
        }

        .news-input {
            padding: 13px 15px;
            border: 1px solid #cbd5e1;
            border-radius: 9px;
            font-size: 14px;
            min-width: 0;
        }

        .news-search {
            flex: 1;
            min-width: 200px;
        }

        .news-button {
            background: #0284c7;
            color: white;
            padding: 13px 22px;
            border: none;
            border-radius: 9px;
            font-weight: 600;
            cursor: pointer;
        }

        .news-reset {
            background: #e2e8f0;
            color: #334155;
        }

        .news-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 25px;
        }

        .news-card {
            background: white;
            border-radius: 16px;
            overflow: hidden;
            box-shadow: 0 6px 24px rgba(15,23,42,.06);
            transition: transform .2s, box-shadow .2s;
            min-width: 0;
        }

        .news-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 30px rgba(15,23,42,.1);
        }

        .news-card-image {
            width: 100%;
            height: 210px;
            object-fit: cover;
            display: block;
        }

        .news-image-placeholder {
            height: 210px;
            background: #e0f2fe;
            color: #0284c7;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 45px;
        }

        .news-card-body {
            padding: 22px;
        }

        .news-category {
            display: inline-block;
            padding: 6px 11px;
            border-radius: 20px;
            background: #e0f2fe;
            color: #0369a1;
            font-size: 12px;
            font-weight: 700;
            margin-bottom: 13px;
        }

        .news-date {
            display: block;
            color: #94a3b8;
            font-size: 13px;
            margin-bottom: 12px;
        }

        .news-card-title {
            font-size: 19px;
            line-height: 1.5;
            font-weight: 700;
            color: #193b50;
            margin: 0 0 12px;
            overflow-wrap: anywhere;
        }

        .news-summary {
            color: #64748b;
            font-size: 14px;
            line-height: 1.8;
            margin-bottom: 20px;
            overflow-wrap: anywhere;
        }

        .news-read-more {
            color: #0284c7;
            font-weight: 700;
            text-decoration: none;
        }

        .news-read-more:hover {
            text-decoration: underline;
        }

        .news-empty {
            text-align: center;
            background: white;
            padding: 55px 20px;
            border-radius: 15px;
            color: #64748b;
        }

        .news-pagination {
            display: flex;
            justify-content: center;
            align-items: center;
            gap: 16px;
            margin-top: 35px;
        }

        .news-page-info {
            color: #64748b;
            font-size: 14px;
        }

        @media (max-width: 992px) {
            .news-grid {
                grid-template-columns: repeat(2, minmax(0, 1fr));
            }
        }

        @media (max-width: 600px) {
            .news-hero {
                padding: 45px 18px;
            }

            .news-container {
                padding: 25px 15px 0;
            }

            .news-grid {
                grid-template-columns: 1fr;
            }

            .news-filter {
                flex-direction: column;
                padding: 16px;
            }

            .news-filter .news-input,
            .news-filter .news-button {
                width: 100%;
            }

            .news-pagination {
                flex-wrap: wrap;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="news-page">

        <section class="news-hero">
            <h1>Tin tức &amp; Kiến thức sức khỏe</h1>
            <p>
                Cập nhật thông tin y tế, kiến thức chăm sóc sức khỏe
                và những hoạt động mới nhất từ LEOCare.
            </p>
        </section>

        <div class="news-container">
            <asp:UpdatePanel
                ID="upTinTuc"
                runat="server"
                UpdateMode="Conditional"
                ChildrenAsTriggers="true">

             <ContentTemplate>
            <div class="news-filter">

                <asp:TextBox
                    ID="txtTimKiem"
                    runat="server"
                    CssClass="news-input news-search"
                    placeholder="Tìm kiếm bài viết..." />

                <asp:DropDownList
                    ID="ddlDanhMuc"
                    runat="server"
                    CssClass="news-input" />

                <asp:Button
                    ID="btnTimKiem"
                    runat="server"
                    Text="Tìm kiếm"
                    CssClass="news-button"
                    OnClick="btnTimKiem_Click" />

                <asp:Button
                    ID="btnLamMoi"
                    runat="server"
                    Text="Làm mới"
                    CssClass="news-button news-reset"
                    OnClick="btnLamMoi_Click" />

            </div>

            <div class="news-grid">

                <asp:Repeater ID="rptTinTuc" runat="server">
                    <ItemTemplate>

                        <article class="news-card">

                            <asp:Image
                                runat="server"
                                CssClass="news-card-image"
                                AlternateText="Ảnh đại diện bài viết"
                                Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("AnhDaiDien"))) %>'
                                ImageUrl='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("AnhDaiDien"))) ? "" : ResolveUrl(Convert.ToString(Eval("AnhDaiDien"))) %>' />

                            <asp:Panel
                                runat="server"
                                CssClass="news-image-placeholder"
                                Visible='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("AnhDaiDien"))) %>'>
                                <i class="fa-regular fa-image"></i>
                            </asp:Panel>

                            <div class="news-card-body">

                                <span class="news-category">
                                    <%#: Eval("DanhMuc") %>
                                </span>

                                <span class="news-date">
                                    <%#: Eval("NgayDang", "{0:dd/MM/yyyy}") %>
                                </span>

                                <h2 class="news-card-title">
                                    <%#: Eval("TieuDe") %>
                                </h2>

                                <p class="news-summary">
                                    <%#: Eval("TomTat") %>
                                </p>

                                <a class="news-read-more"
                                   href='<%# ResolveUrl("~/Client/ChiTietTinTuc.aspx?id=" + Eval("MaTinTuc")) %>'>
                                    Đọc tiếp &rarr;
                                </a>

                            </div>

                        </article>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

            <asp:Panel
                ID="pnlKhongCoTin"
                runat="server"
                Visible="false"
                CssClass="news-empty">
                Hiện chưa có bài viết phù hợp.
            </asp:Panel>

            <asp:Panel
                ID="pnlPhanTrang"
                runat="server"
                CssClass="news-pagination">

                <asp:Button
                    ID="btnTrangTruoc"
                    runat="server"
                    Text="Trước"
                    CssClass="news-button"
                    OnClick="btnTrangTruoc_Click" />

                <asp:Label
                    ID="lblTrang"
                    runat="server"
                    CssClass="news-page-info" />

                <asp:Button
                    ID="btnTrangSau"
                    runat="server"
                    Text="Sau"
                    CssClass="news-button"
                    OnClick="btnTrangSau_Click" />

            </asp:Panel>
                 </ContentTemplate>

            </asp:UpdatePanel>

        </div>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
