<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="LienHe.aspx.cs" Inherits="QLPhongKham.Client.LienHe" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .contact-page {
            color: #193b50;
            background: #fff;
        }

        .contact-page .contact-container {
            width: min(1140px, 92%);
            margin: 0 auto;
        }

        /* Banner */
        .contact-hero {
            padding: 80px 0;
            background: linear-gradient(
                120deg, #eaf7fc, #effaf8);
            text-align: center;
        }

        .contact-hero h1 {
            font-size: clamp(32px, 4vw, 48px);
            font-weight: 800;
            margin: 0 0 18px;
        }

        .contact-hero h1 span {
            color: #0099a8;
        }

        .contact-hero p {
            color: #64748b;
            max-width: 650px;
            margin: 0 auto;
            line-height: 1.8;
        }

        /* Main */
        .contact-main {
            padding: 80px 0;
        }

        .contact-grid {
            display: grid;
            grid-template-columns: 0.85fr 1.15fr;
            gap: 40px;
            align-items: start;
        }

        .contact-section-label {
            display: inline-block;
            color: #008fa8;
            font-size: 13px;
            font-weight: 700;
            letter-spacing: 1.5px;
            margin-bottom: 12px;
        }

        .contact-heading {
            font-size: 30px;
            margin: 0 0 16px;
        }

        .contact-description {
            color: #64748b;
            line-height: 1.8;
            margin-bottom: 30px;
        }

        /* Thông tin liên hệ */
        .contact-info-list {
            display: flex;
            flex-direction: column;
            gap: 20px;
        }

        .contact-info-item {
            display: flex;
            gap: 16px;
            align-items: flex-start;
        }

        .contact-info-icon {
            width: 54px;
            height: 54px;
            flex-shrink: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 14px;
            background: #e6f7fa;
            color: #0099a8;
            font-size: 21px;
        }

        .contact-info-item h3 {
            font-size: 17px;
            margin: 0 0 6px;
        }

        .contact-info-item p {
            margin: 0;
            color: #64748b;
            line-height: 1.7;
            overflow-wrap: anywhere;
        }

        /* Form */
        .contact-form-card {
            padding: 35px;
            border: 1px solid #e2edf3;
            border-radius: 20px;
            box-shadow: 0 12px 40px rgba(0,0,0,.04);
            background: #fff;
        }

        .contact-form-card h2 {
            font-size: 26px;
            margin: 0 0 10px;
        }

        .contact-form-card .form-intro {
            color: #64748b;
            margin-bottom: 28px;
            line-height: 1.7;
        }

        .contact-form-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
        }

        .contact-form-group {
            display: flex;
            flex-direction: column;
            gap: 9px;
            margin-bottom: 20px;
            min-width: 0;
        }

        .contact-form-group label {
            font-size: 14px;
            font-weight: 600;
            color: #334155;
        }

        .contact-form-group label span {
            color: #ef4444;
        }

        .contact-input {
            width: 100%;
            padding: 13px 15px;
            border: 1px solid #dbe5ec;
            border-radius: 9px;
            font: inherit;
            font-size: 14px;
            color: #193b50;
            background: #fff;
            outline: none;
            box-sizing: border-box;
            transition: .2s ease;
        }

        .contact-input:focus {
            border-color: #0099a8;
            box-shadow: 0 0 0 3px rgba(0,153,168,.1);
        }

        .contact-textarea {
            min-height: 145px;
            resize: vertical;
        }

        .contact-submit {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            padding: 14px 30px;
            background: #008cba;
            color: #fff;
            border: none;
            border-radius: 9px;
            font: inherit;
            font-size: 15px;
            font-weight: 700;
            cursor: pointer;
            transition: .25s ease;
        }

        .contact-submit:hover {
            background: #006e96;
            transform: translateY(-2px);
        }

        .contact-message {
            display: block;
            margin-top: 15px;
            font-size: 14px;
            font-weight: 600;
        }

        /* Bản đồ */
        .contact-map-section {
            padding: 70px 0;
            background: #f5f9fc;
        }

        .contact-map-heading {
            text-align: center;
            margin-bottom: 30px;
        }

        .contact-map-heading h2 {
            font-size: 30px;
            margin: 0 0 12px;
        }

        .contact-map-heading p {
            color: #64748b;
        }

        .contact-map-placeholder {
            min-height: 300px;
            border: 1px dashed #b8d7e3;
            border-radius: 18px;
            background: linear-gradient(
                135deg, #e8f5fa, #eaf8f4);
            display: flex;
            align-items: center;
            justify-content: center;
            text-align: center;
            padding: 30px;
            box-sizing: border-box;
        }

        .contact-map-placeholder i {
            font-size: 48px;
            color: #0099a8;
            margin-bottom: 16px;
        }

        .contact-map-placeholder p {
            color: #64748b;
            max-width: 430px;
            line-height: 1.7;
        }

        /* Responsive */
        @media (max-width: 900px) {
            .contact-grid {
                grid-template-columns: 1fr;
                gap: 45px;
            }
        }

        @media (max-width: 600px) {
            .contact-hero {
                padding: 60px 0;
            }

            .contact-main {
                padding: 55px 0;
            }

            .contact-form-card {
                padding: 22px;
            }

            .contact-form-grid {
                grid-template-columns: 1fr;
                gap: 0;
            }

            .contact-submit {
                width: 100%;
            }

            .contact-map-section {
                padding: 55px 0;
            }
        }
        
        /* Google Maps - LEOCare */
        
        /* Google Maps tràn chiều ngang */
        .contact-map-section {
            width: 100%;
            padding: 70px 0 0;
            overflow: hidden;
        }

        .contact-map-heading {
            text-align: center;
            margin-bottom: 35px;
        }

        .contact-map-frame {
            width: 100%;
            max-width: none;
            margin: 0;
            padding: 0;
            border: none;
            border-radius: 0;
            overflow: hidden;
            box-shadow: none;
        }

        .contact-map-frame iframe {
            display: block;
            width: 100%;
            height: 550px;
            border: 0;
        }

        @media (max-width: 768px) {
            .contact-map-section {
                padding-top: 45px;
            }

            .contact-map-frame iframe {
                height: 380px;
            }
        }

        @media (max-width: 576px) {
            .contact-map-frame iframe {
                height: 320px;
            }
        }


    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="contact-page">

        <!-- Banner -->
        <section class="contact-hero">
            <div class="contact-container">

                <h1>
                    Liên hệ với <span>LEOCare</span>
                </h1>

                <p>
                    Bạn có câu hỏi hoặc cần hỗ trợ?
                    Hãy gửi lời nhắn cho chúng tôi.
                    LEOCare luôn sẵn sàng tiếp nhận
                    những ý kiến và góp ý từ bạn.
                </p>

            </div>
        </section>

        <!-- Nội dung chính -->
        <section class="contact-main">
            <div class="contact-container contact-grid">

                <!-- Thông tin liên hệ -->
                <div class="contact-info">

                    <span class="contact-section-label">
                        KẾT NỐI VỚI CHÚNG TÔI
                    </span>

                    <h2 class="contact-heading">
                        Thông tin liên hệ
                    </h2>

                    <p class="contact-description">
                        Bạn có thể liên hệ với LEOCare
                        thông qua các kênh thông tin
                        dưới đây hoặc gửi lời nhắn
                        bằng biểu mẫu bên cạnh.
                    </p>

                    <p><%= QLPhongKham.Services.ThongTinLienHePhongKham.GhiChu %></p>
                    <div class="contact-info-list">

                        <div class="contact-info-item">
                            <div class="contact-info-icon">
                                <i class="fa-solid fa-location-dot"></i>
                            </div>
                            <div>
                                <h3>Địa chỉ</h3>
                                <p><%= QLPhongKham.Services.ThongTinLienHePhongKham.DiaChi %></p>
                            </div>
                        </div>

                        <div class="contact-info-item">
                            <div class="contact-info-icon">
                                <i class="fa-solid fa-phone"></i>
                            </div>
                            <div>
                                <h3>Số điện thoại</h3>
                                <p><%= QLPhongKham.Services.ThongTinLienHePhongKham.DienThoai %></p>
                            </div>
                        </div>

                        <div class="contact-info-item">
                            <div class="contact-info-icon">
                                <i class="fa-solid fa-envelope"></i>
                            </div>
                            <div>
                                <h3>Email</h3>
                                <p><%= QLPhongKham.Services.ThongTinLienHePhongKham.Email %></p>
                            </div>
                        </div>

                        <div class="contact-info-item">
                            <div class="contact-info-icon">
                                <i class="fa-solid fa-clock"></i>
                            </div>
                            <div>
                                <h3>Giờ làm việc</h3>
                                <p><%= QLPhongKham.Services.ThongTinLienHePhongKham.GioLam %></p>
                            </div>
                        </div>

                    </div>
                </div>

                <asp:UpdatePanel
                    ID="upLienHe"
                    runat="server"
                    UpdateMode="Conditional">

                    <ContentTemplate>
                <!-- Form gửi liên hệ -->
                <div class="contact-form-card">

                    <h2>Gửi lời nhắn cho chúng tôi</h2>

                    <p class="form-intro">
                        Điền thông tin bên dưới để
                        gửi câu hỏi hoặc góp ý đến LEOCare.
                    </p>

                    <div class="contact-form-grid">

                        <div class="contact-form-group">
                            <label for="txtHoTen">
                                Họ và tên <span>*</span>
                            </label>
                            <asp:TextBox
                                ID="txtHoTen"
                                runat="server"
                                ClientIDMode="Static"
                                CssClass="contact-input"
                                MaxLength="100"
                                placeholder="Nhập họ và tên" />
                        </div>

                        <div class="contact-form-group">
                            <label for="txtEmail">
                                Email <span>*</span>
                            </label>
                            <asp:TextBox
                                ID="txtEmail"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Email"
                                CssClass="contact-input"
                                MaxLength="150"
                                placeholder="Nhập địa chỉ email" />
                        </div>

                    </div>

                    <div class="contact-form-grid">

                        <div class="contact-form-group">
                            <label for="txtSoDienThoai">
                                Số điện thoại
                            </label>
                            <asp:TextBox
                                ID="txtSoDienThoai"
                                runat="server"
                                ClientIDMode="Static"
                                TextMode="Phone"
                                CssClass="contact-input"
                                MaxLength="15"
                                placeholder="Nhập số điện thoại" />
                        </div>

                        <div class="contact-form-group">
                            <label for="txtChuDe">
                                Chủ đề <span>*</span>
                            </label>
                            <asp:TextBox
                                ID="txtChuDe"
                                runat="server"
                                ClientIDMode="Static"
                                CssClass="contact-input"
                                MaxLength="200"
                                placeholder="Nhập chủ đề liên hệ" />
                        </div>

                    </div>

                    <div class="contact-form-group">
                        <label for="txtNoiDung">
                            Nội dung liên hệ <span>*</span>
                        </label>
                        <asp:TextBox
                            ID="txtNoiDung"
                            runat="server"
                            ClientIDMode="Static"
                            TextMode="MultiLine"
                            Rows="6"
                            CssClass="contact-input contact-textarea"
                            MaxLength="2000"
                            placeholder="Nhập nội dung bạn muốn gửi..." />
                    </div>

                    <asp:Button
                        ID="btnGuiLienHe"
                        runat="server"
                        Text="Gửi lời nhắn"
                        CssClass="contact-submit"
                        OnClick="btnGuiLienHe_Click" />

                    <asp:Label
                        ID="lblThongBao"
                        runat="server"
                        CssClass="contact-message" />

                </div>
                        </ContentTemplate>
                </asp:UpdatePanel>

            </div>

        </section>

       
        <section class="contact-map-section">
            <div class="contact-container">

                <div class="contact-map-heading">
                    <h2>Vị trí minh họa</h2>
                    <p>
                        Bản đồ minh họa khu vực trong dữ liệu giả lập.
                        Bạn có thể phóng to, thu nhỏ hoặc
                        mở bản đồ để xem đường đi.
                    </p>
                </div>

                <div class="contact-map-frame">
                    <iframe
                        title="Bản đồ vị trí LEOCare tại Bắc Yên, Sơn La"
                        src="https://www.google.com/maps?output=embed&amp;q=Vietnam"
                        
                        loading="lazy"
                        allowfullscreen
                        referrerpolicy="strict-origin-when-cross-origin">
                    </iframe>
                </div>

            </div>
        </section>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
