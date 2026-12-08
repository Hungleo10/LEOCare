<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="DatLichKham.aspx.cs" Inherits="QLPhongKham.Client.DatLichKham" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .booking-page {
            background: #f3f8fc;
            padding: 55px 20px 80px;
            min-height: 75vh;
        }

        .booking-container {
            max-width: 1050px;
            margin: 0 auto;
        }

        .booking-heading {
            text-align: center;
            margin-bottom: 35px;
        }

        .booking-heading h1 {
            color: #153b54;
            font-size: 34px;
            margin-bottom: 12px;
        }

        .booking-heading p {
            color: #7890a1;
            font-size: 16px;
        }

        .booking-card {
            background: #fff;
            padding: 38px;
            border-radius: 20px;
            border: 1px solid #e1edf5;
            box-shadow: 0 12px 35px rgba(20, 65, 90, 0.05);
        }

        .booking-card h2 {
            color: #163d56;
            font-size: 22px;
            margin: 0 0 28px;
        }

        .booking-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 24px;
        }

        .booking-field {
            display: flex;
            flex-direction: column;
            gap: 9px;
            min-width: 0;
        }

        .booking-field label {
            color: #304d60;
            font-weight: 600;
            font-size: 14px;
        }

        .booking-input {
            width: 100%;
            min-height: 48px;
            padding: 12px 14px;
            border: 1px solid #d7e5ee;
            border-radius: 10px;
            background: #fff;
            color: #23465b;
            font-size: 14px;
            box-sizing: border-box;
            outline: none;
            transition: 0.2s;
        }

        .booking-input:focus {
            border-color: #0794c4;
            box-shadow: 0 0 0 3px rgba(7, 148, 196, 0.1);
        }

        .booking-full {
            grid-column: 1 / -1;
        }

        .booking-note {
            margin-top: 25px;
            padding: 16px 18px;
            border-radius: 10px;
            background: #eef8fc;
            color: #43748a;
            font-size: 14px;
            line-height: 1.7;
        }

        .booking-actions {
            margin-top: 30px;
            display: flex;
            justify-content: flex-end;
        }

        .booking-submit {
            background: linear-gradient(135deg, #078bbd, #06a5b8);
            color: white;
            border: none;
            border-radius: 10px;
            padding: 15px 30px;
            font-size: 15px;
            font-weight: 700;
            cursor: pointer;
            transition: 0.2s;
        }

        .booking-submit:hover {
            filter: brightness(0.95);
            transform: translateY(-1px);
        }

        .booking-submit:disabled {
            opacity: 0.6;
            cursor: not-allowed;
            transform: none;
        }

        @media (max-width: 700px) {
            .booking-page {
                padding: 30px 14px 55px;
            }

            .booking-heading h1 {
                font-size: 27px;
            }

            .booking-card {
                padding: 22px 18px;
            }

            .booking-grid {
                grid-template-columns: 1fr;
                gap: 18px;
            }

            .booking-full {
                grid-column: auto;
            }

            .booking-submit {
                width: 100%;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="booking-page">
        <div class="booking-container">

            <div class="booking-heading">
                <h1>
                    <i class="fa-regular fa-calendar-check"></i>
                    Đặt lịch khám
                </h1>
                <p>Chọn bác sĩ và thời gian khám phù hợp với bạn.</p>
            </div>

            <div class="booking-card">

                <h2>Thông tin lịch khám</h2>

                <div class="booking-grid">

                    <!-- Chuyên khoa -->
                    <div class="booking-field">
                        <label>Chuyên khoa</label>

                        
                    <asp:DropDownList
                        ID="ddlChuyenKhoa"
                        runat="server"
                        CssClass="booking-input"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlChuyenKhoa_SelectedIndexChanged">
                        <asp:ListItem Value="">-- Chọn chuyên khoa --</asp:ListItem>
                    </asp:DropDownList>

                    </div>

                    <!-- Bác sĩ -->
                    
                    <div class="booking-field">
                        <label>Bác sĩ</label>

                        <asp:UpdatePanel
                            ID="updBacSi"
                            runat="server"
                            UpdateMode="Conditional">

                            <ContentTemplate>

                                <asp:DropDownList
                                    ID="ddlBacSi"
                                    runat="server"
                                    CssClass="booking-input"
                                    AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlBacSi_SelectedIndexChanged">

                                    <asp:ListItem Value="">-- Chọn bác sĩ --</asp:ListItem>

                                </asp:DropDownList>

                            </ContentTemplate>

                            <Triggers>
                                <asp:AsyncPostBackTrigger
                                    ControlID="ddlChuyenKhoa"
                                    EventName="SelectedIndexChanged" />
                            </Triggers>

                        </asp:UpdatePanel>
                    </div>


                    <!-- Ngày khám -->
                    <div class="booking-field">
                        <label>Ngày khám</label>

                        <asp:TextBox
                            ID="txtNgayKham"
                            runat="server"
                            TextMode="Date"
                            CssClass="booking-input"
                            AutoPostBack="true"
                            OnTextChanged="txtNgayKham_TextChanged" />
                    </div>

                    <!-- Giờ khám -->
                    
                    <div class="booking-field">
                        <label>Giờ khám còn trống</label>

                        <asp:UpdatePanel
                            ID="updGioKham"
                            runat="server"
                            UpdateMode="Conditional">

                            <ContentTemplate>

                                <asp:DropDownList
                                    ID="ddlGioKham"
                                    runat="server"
                                    CssClass="booking-input">

                                    <asp:ListItem Value="">
                                        -- Chọn bác sĩ và ngày khám --
                                    </asp:ListItem>

                                </asp:DropDownList>

                            </ContentTemplate>

                            <Triggers>

                                <asp:AsyncPostBackTrigger
                                    ControlID="ddlBacSi"
                                    EventName="SelectedIndexChanged" />

                                <asp:AsyncPostBackTrigger
                                    ControlID="txtNgayKham"
                                    EventName="TextChanged" />

                                <asp:AsyncPostBackTrigger
                                    ControlID="ddlChuyenKhoa"
                                    EventName="SelectedIndexChanged" />

                            </Triggers>

                        </asp:UpdatePanel>
                    </div>

                    <!-- Lý do khám -->
                    <div class="booking-field booking-full">
                        <label>Lý do khám</label>

                        <asp:TextBox
                            ID="txtLyDoKham"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="4"
                            CssClass="booking-input"
                            placeholder="Nhập triệu chứng hoặc lý do bạn muốn khám..." />
                    </div>

                </div>

                <div class="booking-note">
                    <i class="fa-solid fa-circle-info"></i>
                    Lịch khám cần nằm trong thời gian làm việc của bác sĩ.
                    Sau khi gửi yêu cầu, phòng khám sẽ xác nhận lịch hẹn.
                </div>

                <div class="booking-actions">
                    <asp:Button
                        ID="btnDatLich"
                        runat="server"
                        Text="Xác nhận đặt lịch"
                        CssClass="booking-submit"
                        OnClick="btnDatLich_Click"
                        Enabled="true" />
                </div>

            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
