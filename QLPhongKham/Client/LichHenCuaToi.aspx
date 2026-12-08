<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="LichHenCuaToi.aspx.cs" Inherits="QLPhongKham.Client.LichHenCuaToi" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .appointment-page {
            min-height: 650px;
            background: #f3f8fc;
            padding: 45px 20px 75px;
            font-family: 'Be Vietnam Pro', sans-serif;
        }

        .appointment-container {
            max-width: 1180px;
            margin: 0 auto;
        }

        .appointment-heading {
            margin-bottom: 28px;
        }

        .appointment-heading span {
            color: #087cae;
            font-size: 12px;
            font-weight: 600;
        }

        .appointment-heading h1 {
            color: #193b50;
            font-size: 30px;
            margin: 12px 0 8px;
        }

        .appointment-heading p {
            color: #8193a1;
            font-size: 14px;
        }

        .appointment-summary {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 18px;
            margin-bottom: 25px;
        }

        .appointment-stat {
            background: #fff;
            border: 1px solid #e6eef4;
            border-radius: 16px;
            padding: 22px;
            box-shadow: 0 6px 25px rgba(20,80,120,.04);
        }

        .appointment-stat i {
            color: #087cae;
            font-size: 21px;
            margin-bottom: 15px;
        }

        .appointment-stat strong {
            display: block;
            font-size: 27px;
            color: #193b50;
            margin-bottom: 7px;
        }

        .appointment-stat span {
            font-size: 12px;
            color: #8193a1;
        }

        .appointment-card {
            background: white;
            border: 1px solid #e6eef4;
            border-radius: 18px;
            padding: 28px;
            box-shadow: 0 8px 30px rgba(20,80,120,.04);
        }

        .appointment-card-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            margin-bottom: 24px;
        }

        .appointment-card-header h2 {
            color: #193b50;
            font-size: 19px;
            margin: 0;
        }

        .appointment-table-wrap {
            overflow-x: auto;
        }

        .appointment-table {
            width: 100%;
            border-collapse: collapse;
            min-width: 760px;
        }

        .appointment-table th {
            background: #f4f9fc;
            color: #587184;
            padding: 15px;
            font-size: 12px;
            text-align: left;
            white-space: nowrap;
        }

        .appointment-table td {
            padding: 17px 15px;
            border-bottom: 1px solid #edf2f6;
            color: #36566a;
            font-size: 13px;
            vertical-align: middle;
        }

        .appointment-table tr:hover td {
            background: #fafcfe;
        }

        .appointment-table .doctor-name {
            font-weight: 700;
            color: #193b50;
        }

        .appointment-table .appointment-code {
            color: #087cae;
            font-weight: 700;
        }

        .appointment-status {
            display: inline-block;
            padding: 8px 12px;
            border-radius: 20px;
            font-size: 11px;
            font-weight: 700;
            white-space: nowrap;
            background: #eef3f7;
            color: #587184;
        }

        .status-pending {
            background: #fff4df;
            color: #b47a17;
        }

        .status-confirmed {
            background: #e7f5ff;
            color: #087cae;
        }

        .status-completed {
            background: #e8f8f0;
            color: #16835b;
        }

        .status-cancelled {
            background: #fff0f0;
            color: #c84a4a;
        }

        .appointment-empty {
            padding: 55px 20px;
            text-align: center;
            color: #8193a1;
        }

        .appointment-empty i {
            display: block;
            font-size: 42px;
            color: #b7dce9;
            margin-bottom: 18px;
        }

        .appointment-empty h3 {
            color: #193b50;
            font-size: 18px;
            margin-bottom: 10px;
        }
        .appointment-alert.alert-success {
            background: #eaf8ef;
            border: 1px solid #b7e4c7;
            color: #18794e;
        }

        /* Thông báo thất bại */
        .appointment-alert.alert-error {
            background: #fff0f0;
            border: 1px solid #f4b8b8;
            color: #c0392b;
        }

        /* Biểu tượng thông báo */
        .appointment-alert i {
            margin-right: 8px;
            font-size: 17px;
        }
        .appointment-alert {
            padding: 15px;
            background: #fff3e8;
            border: 1px solid #f5d9bd;
            border-radius: 10px;
            color: #a65d24;
            font-size: 13px;
            margin-bottom: 20px;
        }

        @media (max-width: 768px) {
            .appointment-page {
                padding: 25px 12px 50px;
            }

            .appointment-heading h1 {
                font-size: 24px;
            }

            .appointment-summary {
                grid-template-columns: 1fr;
                gap: 12px;
            }

            .appointment-stat {
                padding: 17px;
            }

            .appointment-card {
                padding: 18px 12px;
            }

            .appointment-card-header {
                flex-direction: column;
                align-items: flex-start;
            }
        }
        
/* Bộ lọc trạng thái lịch hẹn */

        .appointment-filter {
            min-width: 200px;
            max-width: 100%;
            padding: 11px 14px;
            border: 1px solid #dce7ef;
            border-radius: 9px;
            background: #f9fcfe;
            color: #36566a;
            font-family: inherit;
            font-size: 13px;
            cursor: pointer;
            outline: none;
        }

        .appointment-filter:focus {
            border-color: #087cae;
            box-shadow: 0 0 0 3px rgba(8, 124, 174, 0.1);
        }

        @media (max-width: 768px) {
            .appointment-filter {
                width: 100%;
            }
        }
        
/* Nút xem chi tiết */

.appointment-detail-btn {
    display: inline-flex;
    align-items: center;
    gap: 7px;
    padding: 9px 13px;
    border-radius: 8px;
    background: #e8f5fb;
    color: #087cae;
    text-decoration: none;
    font-size: 12px;
    font-weight: 700;
    white-space: nowrap;
}

.appointment-detail-btn:hover {
    background: #d6edf8;
    color: #05658e;
}

/* Khung chi tiết */

.appointment-detail-panel {
    margin-top: 25px;
    border: 1px solid #dcebf3;
    border-radius: 14px;
    background: #f9fcfe;
    padding: 24px;
}

.appointment-detail-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    gap: 12px;
    padding-bottom: 18px;
    border-bottom: 1px solid #e3edf4;
}

.appointment-detail-header h3 {
    margin: 0;
    color: #193b50;
    font-size: 18px;
}

.appointment-detail-header h3 i {
    color: #087cae;
    margin-right: 8px;
}

.appointment-detail-close {
    display: inline-flex;
    align-items: center;
    justify-content: center;
    width: 34px;
    height: 34px;
    border-radius: 8px;
    background: #edf2f6;
    color: #587184;
    text-decoration: none;
}

.appointment-detail-grid {
    display: grid;
    grid-template-columns: repeat(2, minmax(0, 1fr));
    gap: 16px;
    margin-top: 22px;
}

.appointment-detail-item {
    padding: 15px;
    background: white;
    border: 1px solid #e9f0f5;
    border-radius: 10px;
    min-width: 0;
}

.appointment-detail-item span {
    display: block;
    color: #8193a1;
    font-size: 12px;
    margin-bottom: 9px;
}

.appointment-detail-item strong {
    display: block;
    color: #25465c;
    font-size: 14px;
    overflow-wrap: anywhere;
}

.appointment-detail-full {
    grid-column: 1 / -1;
}

@media (max-width: 600px) {
    .appointment-detail-panel {
        padding: 16px;
    }

    .appointment-detail-grid {
        grid-template-columns: 1fr;
    }

    .appointment-detail-full {
        grid-column: auto;
    }
}


/* Khu vực các nút thao tác */

.appointment-actions {
    display: flex;
    align-items: center;
    gap: 9px;
    flex-wrap: wrap;
}

/* Nút hủy lịch */

.appointment-cancel-btn {
    display: inline-flex;
    align-items: center;
    gap: 7px;
    padding: 9px 13px;
    border-radius: 8px;
    background: #fff0f0;
    color: #d34c4c;
    text-decoration: none;
    font-size: 12px;
    font-weight: 700;
    white-space: nowrap;
    transition: 0.2s;
}

.appointment-cancel-btn:hover {
    background: #ffe0e0;
    color: #b83232;
}

@media (max-width: 600px) {
    .appointment-actions {
        gap: 7px;
    }
}


    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="appointment-page">
        <div class="appointment-container">

            <div class="appointment-heading">
                <span>
                    <i class="fa-solid fa-house"></i>
                    / Lịch hẹn của tôi
                </span>
                <h1>Lịch hẹn của tôi</h1>
                <p>Theo dõi các lịch hẹn khám bệnh của bạn tại LEOCare.</p>
            </div>

            <asp:UpdatePanel ID="updThongBao"
                runat="server"
                UpdateMode="Conditional">

                <ContentTemplate>

                    <asp:Panel ID="pnlThongBao"
                        runat="server"
                        Visible="false"
                        CssClass="appointment-alert">

                        <asp:Label ID="lblThongBao" runat="server" />

                    </asp:Panel>

                </ContentTemplate>

            </asp:UpdatePanel>

            
            <asp:UpdatePanel ID="updThongKe"
                runat="server"
                UpdateMode="Conditional">

                <ContentTemplate>

                    <div class="appointment-summary">

                        <div class="appointment-stat">
                            <i class="fa-regular fa-calendar"></i>
                            <strong>
                                <asp:Label ID="lblTongLichHen"
                                    runat="server" Text="0" />
                            </strong>
                            <span>Tổng lịch hẹn</span>
                        </div>

                        <div class="appointment-stat">
                            <i class="fa-regular fa-clock"></i>
                            <strong>
                                <asp:Label ID="lblChoXacNhan"
                                    runat="server" Text="0" />
                            </strong>
                            <span>Chờ xác nhận</span>
                        </div>

                        <div class="appointment-stat">
                            <i class="fa-solid fa-circle-check"></i>
                            <strong>
                                <asp:Label ID="lblDaHoanThanh"
                                    runat="server" Text="0" />
                            </strong>
                            <span>Đã hoàn thành</span>
                        </div>

                    </div>

                </ContentTemplate>

            </asp:UpdatePanel>


            <div class="appointment-card">

                
                <div class="appointment-card-header">
                    <h2>Danh sách lịch hẹn</h2>

                    <asp:DropDownList
                        ID="ddlTrangThai"
                        runat="server"
                        CssClass="appointment-filter"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlTrangThai_SelectedIndexChanged">

                        <asp:ListItem Text="Tất cả trạng thái" Value="TatCa" />
                        <asp:ListItem Text="Chờ xác nhận" Value="Chờ xác nhận" />
                        <asp:ListItem Text="Đã xác nhận" Value="Đã xác nhận" />
                        <asp:ListItem Text="Đã hoàn thành" Value="Đã hoàn thành" />
                        <asp:ListItem Text="Đã hủy" Value="Đã hủy" />

                    </asp:DropDownList>
                </div>

                <asp:UpdatePanel ID="updLichHen"
                        runat="server"
                        UpdateMode="Conditional">

                        <ContentTemplate>
                <div class="appointment-table-wrap">

                    <asp:GridView ID="gvLichHen"
                        runat="server"
                        AutoGenerateColumns="false"
                        CssClass="appointment-table"
                        GridLines="None"
                        ShowHeaderWhenEmpty="true"
                        EmptyDataText="Bạn chưa có lịch hẹn nào.">

                        <Columns>

                            <asp:BoundField DataField="MaLichHen"
                                HeaderText="Mã lịch hẹn" />

                            <asp:BoundField DataField="TenBacSi"
                                HeaderText="Bác sĩ" />

                            <asp:TemplateField HeaderText="Ngày khám">
                                <ItemTemplate>
                                    <%# Eval("NgayKham", "{0:dd/MM/yyyy}") %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Giờ khám">
                                <ItemTemplate>
                                    <%# Eval("GioKham") %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="LyDoKham"
                                HeaderText="Lý do khám" />

                            <asp:TemplateField HeaderText="Trạng thái">
                                <ItemTemplate>
                                    <span class='appointment-status <%# LayCssTrangThai(Eval("TrangThai")) %>'>
                                        <%#: Eval("TrangThai") %>
                                    </span>
                                </ItemTemplate>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="Thao tác">
                                <ItemTemplate>
                                    <asp:LinkButton
                                        ID="btnXemChiTiet"
                                        runat="server"
                                        CssClass="appointment-detail-btn"
                                        CommandArgument='<%# Eval("MaLichHen") %>'
                                        OnClick="btnXemChiTiet_Click"
                                        CausesValidation="false">

                                        <i class="fa-regular fa-eye"></i>
                                        Xem chi tiết

                                    </asp:LinkButton>

                                    <asp:LinkButton
                                        ID="btnHuyLich"
                                        runat="server"
                                        CssClass="appointment-cancel-btn"
                                        CommandArgument='<%# Eval("MaLichHen") %>'
                                        OnClick="btnHuyLich_Click"
                                        OnClientClick="return confirm('Bạn có chắc chắn muốn hủy lịch hẹn này không?');"
                                        CausesValidation="false"
                                        Visible='<%# DuocHuyLich(Eval("TrangThai"), Eval("NgayKham"), Eval("GioKham")) %>'>

                                        <i class="fa-regular fa-circle-xmark"></i>
                                        Hủy lịch

                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>


                        </Columns>

                    </asp:GridView>

                </div>
                    
<!-- Khu vực chi tiết lịch hẹn -->
                <asp:Panel ID="pnlChiTiet"
                    runat="server"
                    Visible="false"
                    CssClass="appointment-detail-panel">

                    <div class="appointment-detail-header">
                        <h3>
                            <i class="fa-regular fa-calendar-check"></i>
                            Chi tiết lịch hẹn
                        </h3>

                        <asp:LinkButton
                            ID="btnDongChiTiet"
                            runat="server"
                            CssClass="appointment-detail-close"
                            OnClick="btnDongChiTiet_Click"
                            CausesValidation="false">
                            <i class="fa-solid fa-xmark"></i>
                        </asp:LinkButton>
                    </div>

                    <div class="appointment-detail-grid">

                        <div class="appointment-detail-item">
                            <span>Mã lịch hẹn</span>
                            <strong><asp:Label ID="lblCTMaLichHen" runat="server" /></strong>
                        </div>

                        <div class="appointment-detail-item">
                            <span>Bệnh nhân</span>
                            <strong><asp:Label ID="lblCTBenhNhan" runat="server" /></strong>
                        </div>

                        <div class="appointment-detail-item">
                            <span>Bác sĩ</span>
                            <strong><asp:Label ID="lblCTBacSi" runat="server" /></strong>
                        </div>

                        <div class="appointment-detail-item">
                            <span>Ngày khám</span>
                            <strong><asp:Label ID="lblCTNgayKham" runat="server" /></strong>
                        </div>

                        <div class="appointment-detail-item">
                            <span>Giờ khám</span>
                            <strong><asp:Label ID="lblCTGioKham" runat="server" /></strong>
                        </div>

                        <div class="appointment-detail-item">
                            <span>Trạng thái</span>
                            <strong><asp:Label ID="lblCTTrangThai" runat="server" /></strong>
                        </div>

                        <div class="appointment-detail-item appointment-detail-full">
                            <span>Lý do khám</span>
                            <strong><asp:Label ID="lblCTLyDoKham" runat="server" /></strong>
                        </div>

                    </div>
                </asp:Panel>

                    </ContentTemplate>

                    <Triggers>
                        <asp:AsyncPostBackTrigger
                            ControlID="ddlTrangThai"
                            EventName="SelectedIndexChanged" />
                    </Triggers>

                </asp:UpdatePanel>
            </div>

        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
