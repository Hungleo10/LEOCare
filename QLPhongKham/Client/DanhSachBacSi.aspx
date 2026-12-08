
<%@ Page Title="Đội ngũ bác sĩ" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="DanhSachBacSi.aspx.cs" Inherits="QLPhongKham.Client.DanhSachBacSi" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .doctor-banner {
            padding: 65px 0;
            text-align: center;
            background: linear-gradient(120deg, #eaf7fc, #effaf8);
        }

        .doctor-banner h1 {
            color: #193b50;
            font-size: 36px;
            font-weight: 800;
            margin-bottom: 12px;
        }

        .doctor-banner p {
            color: #647b89;
            font-size: 14px;
        }

        .doctor-page {
            padding: 65px 0 85px;
        }

        .doctor-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            margin-bottom: 30px;
            flex-wrap: wrap;
        }

        .doctor-search {
            display: flex;
            gap: 10px;
            flex: 1;
            max-width: 480px;
            min-width: 0;
        }

        .doctor-search input[type="text"],
        .doctor-filter select {
            height: 45px;
            border: 1px solid #dce7ed;
            border-radius: 8px;
            padding: 0 14px;
            outline: none;
            color: #40596a;
            background: white;
            width: 100%;
            box-sizing: border-box;
        }

        .doctor-search input[type="text"]:focus,
        .doctor-filter select:focus {
            border-color: #087cae;
        }

        .doctor-search input[type="submit"] {
            height: 45px;
            border: none;
            border-radius: 8px;
            padding: 0 20px;
            color: white;
            background: #087cae;
            cursor: pointer;
            white-space: nowrap;
            font-weight: 600;
            transition: 0.25s ease;
        }

        .doctor-search input[type="submit"]:hover {
            background: #06658e;
        }

        .doctor-filter {
            width: 230px;
        }

        .doctor-list-heading {
            margin-bottom: 22px;
            color: #193b50;
            font-size: 22px;
            font-weight: 800;
        }

        .doctor-grid-client {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 24px;
        }

        .doctor-card-client {
            overflow: hidden;
            background: white;
            border: 1px solid #e6edf1;
            border-radius: 14px;
            transition: 0.25s ease;
        }

        .doctor-card-client:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 30px rgba(25, 59, 80, 0.1);
        }

        .doctor-card-client img {
            width: 100%;
            height: 270px;
            display: block;
            object-fit: contain;
            background: #f4f9fc;
        }

        .doctor-card-body {
            padding: 22px;
        }

        .doctor-specialty {
            color: #119e9c;
            font-size: 10px;
            font-weight: 800;
            letter-spacing: 1px;
        }

        .doctor-card-body h3 {
            color: #23465b;
            font-size: 17px;
            margin: 9px 0;
        }

        .doctor-card-body p {
            color: #718391;
            font-size: 12px;
            margin-bottom: 18px;
        }

        .doctor-card-actions {
            display: flex;
            gap: 10px;
        }

        .doctor-card-actions a {
            flex: 1;
            padding: 11px 8px;
            text-align: center;
            border-radius: 7px;
            font-size: 11px;
            font-weight: 700;
            text-decoration: none;
            transition: 0.25s ease;
        }

        .btn-doctor-detail {
            color: #087cae;
            background: #eaf7fc;
        }

        .btn-doctor-detail:hover {
            background: #d7eef9;
            color: #06658e;
        }

        .btn-doctor-book {
            color: white;
            background: #087cae;
        }

        .btn-doctor-book:hover {
            background: #06658e;
            color: white;
        }

        .doctor-empty {
            padding: 45px 15px;
            text-align: center;
            color: #718391;
            background: #f7fafc;
            border-radius: 12px;
            margin-top: 15px;
        }

        @media (max-width: 900px) {
            .doctor-grid-client {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 600px) {
            .doctor-banner {
                padding: 45px 15px;
            }

            .doctor-banner h1 {
                font-size: 28px;
            }

            .doctor-page {
                padding: 45px 0;
            }

            .doctor-toolbar {
                align-items: stretch;
                flex-direction: column;
            }

            .doctor-search {
                max-width: none;
                width: 100%;
            }

            .doctor-filter {
                width: 100%;
            }

            .doctor-grid-client {
                grid-template-columns: 1fr;
            }
        }

        @media (max-width: 380px) {
            .doctor-search {
                flex-direction: column;
            }

            .doctor-search input[type="submit"] {
                width: 100%;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- BANNER -->
    <section class="doctor-banner">
        <div class="container">

            <span class="section-label">
                ĐỘI NGŨ CHUYÊN MÔN LEOCARE
            </span>

            <h1>Đội ngũ bác sĩ của chúng tôi</h1>

            <p>
                Đội ngũ bác sĩ tận tâm, giàu chuyên môn,
                luôn đồng hành cùng bạn trong hành trình chăm sóc sức khỏe.
            </p>

        </div>
    </section>

    <!-- DANH SÁCH BÁC SĨ -->
    <section class="doctor-page">
        <div class="container">

            <!-- UPDATE PANEL: TÌM KIẾM KHÔNG TẢI LẠI TOÀN TRANG -->
            <asp:UpdatePanel
                ID="upDanhSachBacSi"
                runat="server"
                UpdateMode="Conditional">

                <ContentTemplate>

                    <!-- TÌM KIẾM VÀ LỌC -->
                    <div class="doctor-toolbar">

                        <!-- TÌM KIẾM THEO TÊN -->
                        <div class="doctor-search">

                            <asp:TextBox
                                ID="txtTimKiem"
                                runat="server"
                                placeholder="Nhập tên bác sĩ cần tìm..." />

                            <asp:Button
                                ID="btnTimKiem"
                                runat="server"
                                Text="Tìm kiếm"
                                OnClick="btnTimKiem_Click" />

                        </div>

                        <!-- BỘ LỌC CHUYÊN KHOA -->
                        <!-- Sẽ xử lý ở bước tiếp theo -->
                        <div class="doctor-filter">

                            <asp:DropDownList
                                ID="ddlChuyenKhoa"
                                runat="server"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlChuyenKhoa_SelectedIndexChanged">
                            </asp:DropDownList>

                        </div>

                    </div>

                    <!-- TIÊU ĐỀ DANH SÁCH -->
                    <h2 class="doctor-list-heading">
                        Danh sách bác sĩ
                    </h2>

                    <!-- DANH SÁCH BÁC SĨ TỪ DATABASE -->
                    <div class="doctor-grid-client">

                        <asp:Repeater
                            ID="rptBacSi"
                            runat="server">

                            <ItemTemplate>

                                <div class="doctor-card-client">

                                    
                                    <!-- ẢNH ĐẠI DIỆN -->
                                    <img
                                        src='<%# ResolveUrl(
                                            LayDuongDanAnh(
                                                Convert.ToString(Eval("AnhDaiDien"))
                                            )
                                        ) %>'
                                        alt='<%# "Ảnh bác sĩ " + Server.HtmlEncode(
                                            Convert.ToString(Eval("HoTen"))
                                        ) %>' />

                                    <!-- THÔNG TIN BÁC SĨ -->
                                    <div class="doctor-card-body">

                                        <span class="doctor-specialty">
                                            BÁC SĨ CHUYÊN KHOA
                                        </span>

                                        <h3>
                                            <%#: Eval("HoTen") %>
                                        </h3>

                                        <p>
                                            Chuyên khoa:
                                            <%#: Eval("TenChuyenKhoa") %>
                                        </p>

                                        <!-- HAI NÚT THAO TÁC -->
                                        <div class="doctor-card-actions">

                                            <a href='<%# ResolveUrl("~/Client/ChiTietBacSi.aspx?MaBacSi=" + Eval("MaBacSi")) %>'
                                               class="btn-doctor-detail">
                                                Chi tiết
                                            </a>

                                            <a href='<%# ResolveUrl("~/Client/DatLichKham.aspx?MaBacSi=" + Eval("MaBacSi")) %>'
                                               class="btn-doctor-book">
                                                Đặt lịch khám
                                            </a>

                                        </div>

                                    </div>

                                </div>

                            </ItemTemplate>

                        </asp:Repeater>

                    </div>
                    <!-- KẾT THÚC .doctor-grid-client -->

                    <!-- THÔNG BÁO KHI KHÔNG CÓ KẾT QUẢ -->
                    <asp:Panel
                        ID="pnlKhongCoBacSi"
                        runat="server"
                        Visible="false"
                        CssClass="doctor-empty">

                        Không tìm thấy bác sĩ phù hợp.

                    </asp:Panel>

                </ContentTemplate>

            </asp:UpdatePanel>
            <!-- KẾT THÚC UPDATEPANEL -->

        </div>
        <!-- KẾT THÚC .container -->
    </section>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
