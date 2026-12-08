<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="GioiThieu.aspx.cs" Inherits="QLPhongKham.Client.GioiThieu" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .about-page {
            color: #193b50;
            background: #fff;
        }

        .about-page .about-container {
            width: min(1140px, 92%);
            margin: 0 auto;
        }

        .about-page .about-section {
            padding: 85px 0;
        }

        .about-page .about-label {
            display: inline-block;
            color: #008fa8;
            font-size: 13px;
            font-weight: 700;
            letter-spacing: 1.5px;
            text-transform: uppercase;
            margin-bottom: 14px;
        }

        .about-page h1,
        .about-page h2,
        .about-page h3 {
            line-height: 1.3;
        }

        .about-page h2 {
            font-size: clamp(28px, 3vw, 38px);
            margin: 0 0 20px;
        }

        .about-page p {
            color: #64748b;
            line-height: 1.85;
        }

        /* Banner */
        .about-hero {
            padding: 105px 0;
            background: linear-gradient(
                120deg, #eaf7fc, #effaf8);
        }

        .about-hero-content {
            max-width: 750px;
        }

        .about-hero h1 {
            font-size: clamp(34px, 5vw, 54px);
            margin: 0 0 22px;
            font-weight: 800;
        }

        .about-hero h1 span {
            color: #0099a8;
        }

        .about-hero p {
            font-size: 17px;
            max-width: 650px;
        }

        .about-hero-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 14px;
            margin-top: 30px;
        }

        .about-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 9px;
            padding: 14px 24px;
            border-radius: 9px;
            font-weight: 700;
            text-decoration: none;
            transition: .25s ease;
        }

        .about-btn-primary {
            background: #008cba;
            color: #fff;
        }

        .about-btn-primary:hover {
            background: #006e96;
            color: #fff;
            transform: translateY(-2px);
        }

        .about-btn-outline {
            border: 1px solid #008cba;
            color: #008cba;
        }

        .about-btn-outline:hover {
            background: #e1f4fb;
            color: #006e96;
        }

        /* Về LEOCare */
        .about-intro-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 60px;
            align-items: center;
        }

        .about-visual {
            min-height: 370px;
            border-radius: 22px;
            background: linear-gradient(
                145deg, #d9f3f8, #b9e9e6);
            display: flex;
            align-items: center;
            justify-content: center;
            position: relative;
            overflow: hidden;
        }

        .about-visual::before,
        .about-visual::after {
            content: "";
            position: absolute;
            border-radius: 50%;
            background: rgba(255,255,255,.35);
        }

        .about-visual::before {
            width: 260px;
            height: 260px;
            top: -100px;
            right: -80px;
        }

        .about-visual::after {
            width: 180px;
            height: 180px;
            bottom: -70px;
            left: -50px;
        }

        .about-visual-inner {
            position: relative;
            z-index: 1;
            text-align: center;
            padding: 35px;
        }

        .about-visual-inner i {
            font-size: 85px;
            color: #008cba;
            margin-bottom: 22px;
        }

        .about-visual-inner h3 {
            font-size: 36px;
            margin: 0;
        }

        .about-visual-inner p {
            color: #376879;
            margin-bottom: 0;
        }

        /* Sứ mệnh */
        .about-mission {
            background: #f5f9fc;
        }

        .about-section-heading {
            text-align: center;
            max-width: 720px;
            margin: 0 auto 45px;
        }

        .about-values-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 24px;
        }

        .about-value-card {
            background: #fff;
            border: 1px solid #e2edf3;
            border-radius: 16px;
            padding: 32px 26px;
            transition: .3s ease;
        }

        .about-value-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 14px 30px rgba(0,0,0,.06);
        }

        .about-value-icon {
            width: 64px;
            height: 64px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 16px;
            background: #e6f7fa;
            color: #0099a8;
            font-size: 27px;
            margin-bottom: 22px;
        }

        .about-value-card h3 {
            font-size: 21px;
            margin: 0 0 12px;
        }

        /* Điểm nổi bật */
        .about-features-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 22px;
        }

        .about-feature {
            display: flex;
            gap: 18px;
            align-items: flex-start;
            padding: 25px;
            border: 1px solid #e2edf3;
            border-radius: 14px;
            background: #fff;
        }

        .about-feature i {
            font-size: 25px;
            color: #0099a8;
            flex-shrink: 0;
            margin-top: 5px;
        }

        .about-feature h3 {
            margin: 0 0 8px;
            font-size: 19px;
        }

        .about-feature p {
            margin: 0;
        }

        /* Kêu gọi đặt lịch */
        .about-cta {
            padding: 75px 0;
            background: linear-gradient(
                120deg, #007ba8, #009d9a);
            text-align: center;
        }

        .about-cta h2 {
            color: #fff;
            margin-bottom: 15px;
        }

        .about-cta p {
            color: #e6f7fb;
            max-width: 650px;
            margin: 0 auto 25px;
        }

        .about-cta .about-btn {
            background: #fff;
            color: #007ba8;
        }

        .about-cta .about-btn:hover {
            background: #eaf7fc;
        }

        /* Responsive */
        @media (max-width: 900px) {
            .about-intro-grid {
                grid-template-columns: 1fr;
                gap: 35px;
            }

            .about-values-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 600px) {
            .about-page .about-section {
                padding: 55px 0;
            }

            .about-hero {
                padding: 70px 0;
            }

            .about-hero p {
                font-size: 15px;
            }

            .about-hero-actions {
                flex-direction: column;
            }

            .about-btn {
                width: 100%;
                box-sizing: border-box;
            }

            .about-visual {
                min-height: 280px;
            }

            .about-values-grid,
            .about-features-grid {
                grid-template-columns: 1fr;
            }

            .about-value-card {
                padding: 25px;
            }

            .about-cta {
                padding: 55px 0;
            }
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="about-page">

        <!-- 1. Banner giới thiệu -->
        <section class="about-hero">
            <div class="about-container">
                <div class="about-hero-content">

                    <span class="about-label">
                        CHÀO MỪNG ĐẾN VỚI LEOCARE
                    </span>

                    <h1>
                        Chăm sóc sức khỏe
                        <span>thuận tiện hơn</span>
                        cùng LEOCare
                    </h1>

                    <p>
                        LEOCare mang đến giải pháp đặt lịch
                        khám trực tuyến, giúp bạn dễ dàng
                        tìm kiếm bác sĩ, lựa chọn chuyên khoa
                        và chủ động quản lý lịch khám.
                    </p>

                    <div class="about-hero-actions">
                        <a href='<%= ResolveUrl("~/Client/DanhSachBacSi.aspx") %>'
                           class="about-btn about-btn-primary">
                            <i class="fa-solid fa-user-doctor"></i>
                            Khám phá đội ngũ bác sĩ
                        </a>

                        <a href='<%= ResolveUrl("~/Client/ChuyenKhoa.aspx") %>'
                           class="about-btn about-btn-outline">
                            <i class="fa-solid fa-stethoscope"></i>
                            Xem chuyên khoa
                        </a>
                    </div>

                </div>
            </div>
        </section>

        <!-- 2. Về LEOCare -->
        <section class="about-section">
            <div class="about-container about-intro-grid">

                <div class="about-visual">
                    <div class="about-visual-inner">
                        <i class="fa-solid fa-heart-pulse"></i>
                        <h3>LEOCare</h3>
                        <p>Đồng hành cùng sức khỏe của bạn</p>
                    </div>
                </div>

                <div>
                    <span class="about-label">
                        VỀ CHÚNG TÔI
                    </span>

                    <h2>LEOCare là gì?</h2>

                    <p>
                        LEOCare là hệ thống website quản lý
                        và đặt lịch khám, được xây dựng nhằm
                        hỗ trợ bệnh nhân tiếp cận thông tin
                        khám chữa bệnh một cách thuận tiện.
                    </p>

                    <p>
                        Thông qua LEOCare, người dùng có thể
                        tìm hiểu chuyên khoa, xem hồ sơ bác sĩ,
                        đăng ký lịch khám và theo dõi
                        các lịch hẹn của mình.
                    </p>

                    <p>
                        Chúng tôi hướng tới trải nghiệm
                        đơn giản, rõ ràng và dễ sử dụng
                        trên máy tính, máy tính bảng
                        cũng như điện thoại.
                    </p>
                </div>

            </div>
        </section>

        <!-- 3. Sứ mệnh và giá trị -->
        <section class="about-section about-mission">
            <div class="about-container">

                <div class="about-section-heading">
                    <span class="about-label">
                        GIÁ TRỊ CỐT LÕI
                    </span>
                    <h2>Điều LEOCare hướng tới</h2>
                    <p>
                        Xây dựng trải nghiệm đặt lịch khám
                        thuận tiện, minh bạch và lấy
                        người bệnh làm trung tâm.
                    </p>
                </div>

                <div class="about-values-grid">

                    <div class="about-value-card">
                        <div class="about-value-icon">
                            <i class="fa-solid fa-heart"></i>
                        </div>
                        <h3>Tận tâm</h3>
                        <p>
                            Đặt nhu cầu của bệnh nhân làm
                            trọng tâm trong quá trình
                            thiết kế và phát triển hệ thống.
                        </p>
                    </div>

                    <div class="about-value-card">
                        <div class="about-value-icon">
                            <i class="fa-solid fa-shield-heart"></i>
                        </div>
                        <h3>Tin cậy</h3>
                        <p>
                            Hướng tới việc cung cấp thông tin
                            rõ ràng, giúp người dùng
                            chủ động khi đặt lịch khám.
                        </p>
                    </div>

                    <div class="about-value-card">
                        <div class="about-value-icon">
                            <i class="fa-solid fa-bolt"></i>
                        </div>
                        <h3>Thuận tiện</h3>
                        <p>
                            Đơn giản hóa thao tác tìm bác sĩ,
                            lựa chọn lịch khám và
                            theo dõi lịch hẹn trực tuyến.
                        </p>
                    </div>

                </div>
            </div>
        </section>

        <!-- 4. Điểm nổi bật -->
        <section class="about-section">
            <div class="about-container">

                <div class="about-section-heading">
                    <span class="about-label">
                        TRẢI NGHIỆM LEOCARE
                    </span>
                    <h2>Những tiện ích dành cho bạn</h2>
                    <p>
                        Các chức năng được thiết kế
                        để hỗ trợ người dùng
                        trong quá trình đặt lịch khám.
                    </p>
                </div>

                <div class="about-features-grid">

                    <div class="about-feature">
                        <i class="fa-solid fa-calendar-check"></i>
                        <div>
                            <h3>Đặt lịch khám trực tuyến</h3>
                            <p>
                                Lựa chọn bác sĩ và lịch khám
                                phù hợp mà không cần
                                thực hiện nhiều thao tác.
                            </p>
                        </div>
                    </div>

                    <div class="about-feature">
                        <i class="fa-solid fa-user-doctor"></i>
                        <div>
                            <h3>Thông tin bác sĩ</h3>
                            <p>
                                Tìm hiểu chuyên khoa, học vị,
                                kinh nghiệm và hồ sơ
                                của từng bác sĩ.
                            </p>
                        </div>
                    </div>

                    <div class="about-feature">
                        <i class="fa-solid fa-clock-rotate-left"></i>
                        <div>
                            <h3>Theo dõi lịch hẹn</h3>
                            <p>
                                Xem thông tin lịch khám
                                và quản lý các lịch hẹn
                                đã đăng ký.
                            </p>
                        </div>
                    </div>

                    <div class="about-feature">
                        <i class="fa-solid fa-mobile-screen-button"></i>
                        <div>
                            <h3>Trải nghiệm đa thiết bị</h3>
                            <p>
                                Giao diện thân thiện,
                                hỗ trợ sử dụng trên
                                điện thoại, tablet và máy tính.
                            </p>
                        </div>
                    </div>

                </div>
            </div>
        </section>

        <!-- 5. Kêu gọi hành động -->
        <section class="about-cta">
            <div class="about-container">

                <h2>Sẵn sàng chăm sóc sức khỏe của bạn?</h2>

                <p>
                    Khám phá đội ngũ bác sĩ tại LEOCare
                    và lựa chọn lịch khám phù hợp
                    với nhu cầu của bạn.
                </p>

                <a href='<%= ResolveUrl("~/Client/DanhSachBacSi.aspx") %>'
                   class="about-btn">
                    <i class="fa-solid fa-arrow-right"></i>
                    Tìm bác sĩ và đặt lịch
                </a>

            </div>
        </section>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
