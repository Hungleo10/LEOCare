<%@ Page Title="" Language="C#" MasterPageFile="~/Client/Client.Master" AutoEventWireup="true" CodeBehind="TrangChuBenhNhan.aspx.cs" Inherits="QLPhongKham.Client.TrangChuBenhNhan" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta name="description" content="MEDICARE - Chăm sóc sức khỏe toàn diện, tận tâm và chuyên nghiệp." />
    <style>
      

        .section-padding {
            padding: 85px 0;
        }

        .section-label {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            color: var(--primary);
            font-size: 11px;
            font-weight: 800;
            letter-spacing: 1.2px;
        }

        .hero-section {
            position: relative;
            overflow: hidden;
            padding: 75px 0 85px;
            background: linear-gradient(115deg, #f0f9fd 0%, #ffffff 65%, #e9f7f7 100%);
        }

        .hero-container {
            display: grid;
            grid-template-columns: 1fr 0.95fr;
            align-items: center;
            gap: 55px;
        }

        .hero-content h1 {
            margin: 22px 0;
            color: #193b50;
            font-size: clamp(34px, 4.2vw, 54px);
            line-height: 1.3;
            font-weight: 800;
            letter-spacing: -1.5px;
        }

        .hero-content h1 span {
            color: var(--primary);
        }

        .hero-content > p {
            max-width: 520px;
            color: var(--muted);
            font-size: 14px;
            line-height: 2;
        }

        .hero-actions {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 25px;
            margin-top: 30px;
        }

        .hero-button {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 12px;
            padding: 15px 23px;
            color: white;
            background: linear-gradient(135deg, var(--primary), var(--secondary));
            border-radius: 9px;
            font-size: 13px;
            font-weight: 700;
            box-shadow: 0 8px 20px rgba(8, 124, 174, 0.2);
            transition: 0.25s ease;
        }

        .hero-button:hover {
            color: white;
            transform: translateY(-3px);
            box-shadow: 0 12px 25px rgba(8, 124, 174, 0.28);
        }

        .hero-secondary {
            display: inline-flex;
            align-items: center;
            gap: 9px;
            color: #40596a;
            font-size: 13px;
            font-weight: 600;
        }

        .hero-secondary i {
            color: var(--primary);
            font-size: 22px;
        }

        .hero-trust {
            display: flex;
            align-items: center;
            gap: 13px;
            margin-top: 42px;
        }

        .trust-icon {
            width: 45px;
            height: 45px;
            display: grid;
            place-items: center;
            color: var(--secondary);
            background: #e1f5f1;
            border-radius: 12px;
            font-size: 20px;
        }

        .hero-trust div:last-child {
            display: flex;
            flex-direction: column;
        }

        .hero-trust strong {
            font-size: 12px;
        }

        .hero-trust small {
            color: var(--muted);
            font-size: 11px;
        }

        .hero-image {
            position: relative;
            min-width: 0;
            padding: 0 15px 20px 0;
        }

        .hero-image > img {
            position: relative;
            z-index: 1;
            width: 100%;
            height: 440px;
            display: block;
            object-fit: cover;
            object-position: center 25%;
            border-radius: 22px;
            box-shadow: 0 20px 45px rgba(23, 74, 100, 0.16);
        }

        .hero-image-decoration {
            position: absolute;
            right: 0;
            bottom: 0;
            width: 65%;
            height: 65%;
            background: #bde9e3;
            border-radius: 22px;
        }

        .hero-floating-card {
            position: absolute;
            z-index: 2;
            left: -35px;
            bottom: 50px;
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 16px 20px;
            background: white;
            border-radius: 13px;
            box-shadow: var(--shadow);
        }

        .floating-icon {
            width: 42px;
            height: 42px;
            display: grid;
            place-items: center;
            color: var(--primary);
            background: var(--primary-light);
            border-radius: 10px;
            font-size: 19px;
        }

        .hero-floating-card div:last-child {
            display: flex;
            flex-direction: column;
        }

        .hero-floating-card strong {
            font-size: 12px;
        }

        .hero-floating-card small {
            color: var(--muted);
            font-size: 10px;
        }

       

        .stats-section {
            position: relative;
            z-index: 3;
            margin-top: -1px;
            background: white;
            border-bottom: 1px solid var(--border);
        }

        .stats-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            padding: 27px 0;
        }

        .stat-item {
            display: flex;
            align-items: center;
            justify-content: center;
            gap: 14px;
            padding: 8px 15px;
            border-right: 1px solid var(--border);
        }

        .stat-item:last-child {
            border-right: 0;
        }

        .stat-icon {
            width: 47px;
            height: 47px;
            display: grid;
            place-items: center;
            color: var(--primary);
            background: var(--primary-light);
            border-radius: 13px;
            font-size: 19px;
        }

        .stat-item div:last-child {
            display: flex;
            flex-direction: column;
        }

        .stat-item strong {
            color: #173d53;
            font-size: 23px;
            font-weight: 800;
        }

        .stat-item span {
            color: var(--muted);
            font-size: 11px;
        }


        .section-heading {
            display: flex;
            align-items: flex-end;
            justify-content: space-between;
            gap: 25px;
            margin-bottom: 38px;
        }

        .section-heading h2,
        .about-content h2 {
            margin: 10px 0;
            color: #193b50;
            font-size: clamp(25px, 3vw, 34px);
            font-weight: 800;
            line-height: 1.4;
            letter-spacing: -0.7px;
        }

        .section-heading p {
            color: var(--muted);
            font-size: 13px;
        }

        .view-all {
            display: inline-flex;
            align-items: center;
            gap: 9px;
            flex-shrink: 0;
            padding-bottom: 5px;
            color: var(--primary);
            font-size: 12px;
            font-weight: 700;
        }

        .view-all:hover,
        .text-link:hover,
        .news-link:hover {
            color: var(--secondary);
        }

     

        .about-grid {
            display: grid;
            grid-template-columns: 0.95fr 1.05fr;
            align-items: center;
            gap: 75px;
        }

        .about-image {
            position: relative;
            padding: 0 20px 20px 0;
        }

        .about-image > img {
            width: 100%;
            height: 420px;
            display: block;
            object-fit: cover;
            border-radius: 20px;
        }

        .about-image::after {
            position: absolute;
            content: "";
            left: 20px;
            bottom: 0;
            z-index: -1;
            width: 75%;
            height: 75%;
            background: #d9f2ee;
            border-radius: 20px;
        }

        .about-experience {
            position: absolute;
            right: -15px;
            bottom: 45px;
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 18px;
            color: white;
            background: var(--primary);
            border-radius: 13px;
            box-shadow: var(--shadow);
        }

        .about-experience strong {
            font-size: 33px;
            font-weight: 800;
        }

        .about-experience span {
            font-size: 11px;
            line-height: 1.6;
        }

        .about-content > p {
            margin-top: 15px;
            color: var(--muted);
            font-size: 13px;
            line-height: 2;
        }

        .about-features {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 16px 12px;
            margin: 25px 0;
        }

        .about-features div {
            display: flex;
            align-items: center;
            gap: 9px;
            color: #405667;
            font-size: 11px;
            font-weight: 600;
        }

        .about-features i {
            color: var(--secondary);
            font-size: 15px;
        }

        .text-link {
            display: inline-flex;
            align-items: center;
            gap: 10px;
            color: var(--primary);
            font-size: 13px;
            font-weight: 700;
        }

        

        .specialty-section {
            background: #f5fafc;
        }

        .specialty-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 20px;
        }

        .specialty-card {
            padding: 27px;
            background: white;
            border: 1px solid #edf2f5;
            border-radius: 15px;
            transition: 0.25s ease;
        }

        .specialty-card:hover {
            transform: translateY(-6px);
            border-color: #c4e5f1;
            box-shadow: var(--shadow);
        }

        .specialty-icon {
            width: 55px;
            height: 55px;
            display: grid;
            place-items: center;
            margin-bottom: 20px;
            border-radius: 15px;
            font-size: 23px;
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

        .specialty-card h3 {
            margin-bottom: 8px;
            color: #23465b;
            font-size: 15px;
        }

        .specialty-card p {
            min-height: 45px;
            margin-bottom: 17px;
            color: var(--muted);
            font-size: 11px;
            line-height: 1.8;
        }

        .specialty-card > span {
            color: var(--primary);
            font-size: 11px;
            font-weight: 700;
        }

        .specialty-card > span i {
            margin-left: 5px;
        }

        
        .doctor-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 22px;
        }

        .doctor-card {
            overflow: hidden;
            background: white;
            border: 1px solid var(--border);
            border-radius: 15px;
            transition: 0.25s ease;
        }

        .doctor-card:hover {
            transform: translateY(-5px);
            box-shadow: var(--shadow);
        }

        .doctor-image {
            height: 260px;
            overflow: hidden;
            background: var(--primary-light);
        }

        .doctor-image img {
            width: 100%;
            height: 100%;
            display: block;
            object-fit: cover;
            transition: transform 0.4s ease;
        }

        .doctor-card:hover .doctor-image img {
            transform: scale(1.04);
        }

        .doctor-info {
            padding: 22px;
        }

        .doctor-info > span {
            color: var(--secondary);
            font-size: 10px;
            font-weight: 800;
            letter-spacing: 1px;
        }

        .doctor-info h3 {
            margin: 8px 0;
            color: #23465b;
            font-size: 15px;
        }

        .doctor-info p {
            margin-bottom: 16px;
            color: var(--muted);
            font-size: 11px;
        }

        .doctor-info a {
            color: var(--primary);
            font-size: 11px;
            font-weight: 700;
        }

        

        .process-section {
            background: linear-gradient(135deg, #eff8fc, #f4fbfa);
        }

        .section-heading.centered {
            justify-content: center;
            text-align: center;
        }

        .process-grid {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 22px;
        }

        .process-item {
            position: relative;
            padding: 30px 18px;
            text-align: center;
            background: white;
            border: 1px solid #e9f0f4;
            border-radius: 15px;
        }

        .process-number {
            position: absolute;
            top: 13px;
            right: 16px;
            color: #dcecf3;
            font-size: 27px;
            font-weight: 800;
        }

        .process-icon {
            width: 64px;
            height: 64px;
            display: grid;
            place-items: center;
            margin: 0 auto 18px;
            color: var(--primary);
            background: var(--primary-light);
            border-radius: 50%;
            font-size: 23px;
        }

        .process-item h3 {
            margin-bottom: 8px;
            color: #23465b;
            font-size: 14px;
        }

        .process-item p {
            color: var(--muted);
            font-size: 11px;
            line-height: 1.8;
        }

        .process-action {
            margin-top: 32px;
            text-align: center;
        }

       

        .news-grid {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 22px;
        }

        .news-card {
            overflow: hidden;
            background: white;
            border: 1px solid var(--border);
            border-radius: 14px;
            transition: 0.25s ease;
        }

        .news-card:hover {
            transform: translateY(-5px);
            box-shadow: var(--shadow);
        }

        .news-image {
            height: 210px;
            display: block;
            overflow: hidden;
            background: var(--primary-light);
        }

        .news-image img {
            width: 100%;
            height: 100%;
            display: block;
            object-fit: cover;
            transition: transform 0.4s ease;
        }

        .news-card:hover .news-image img {
            transform: scale(1.05);
        }

        .news-info {
            padding: 22px;
        }

        .news-category {
            color: var(--secondary);
            font-size: 10px;
            font-weight: 800;
            letter-spacing: 1px;
        }

        .news-info h3 {
            margin: 10px 0;
            color: #23465b;
            font-size: 14px;
            line-height: 1.7;
        }

        .news-info h3 a:hover {
            color: var(--primary);
        }

        .news-info p {
            margin-bottom: 17px;
            color: var(--muted);
            font-size: 11px;
            line-height: 1.9;
        }

        .news-link {
            color: var(--primary);
            font-size: 11px;
            font-weight: 700;
        }

       
        .cta-section {
            margin: 0 0 10px;
            padding: 48px 0;
            color: white;
            background: linear-gradient(120deg, #087cae, #119e9c);
        }

        .cta-inner {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 30px;
        }

        .cta-inner > div > span {
            color: #b9eeea;
            font-size: 10px;
            font-weight: 800;
            letter-spacing: 1.2px;
        }

        .cta-inner h2 {
            margin: 10px 0;
            font-size: clamp(21px, 3vw, 30px);
            font-weight: 800;
        }

        .cta-inner p {
            color: rgba(255, 255, 255, 0.85);
            font-size: 12px;
        }

        .cta-button {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 10px;
            flex-shrink: 0;
            padding: 15px 22px;
            color: var(--primary-dark);
            background: white;
            border-radius: 9px;
            font-size: 12px;
            font-weight: 800;
            transition: 0.2s ease;
        }

        .cta-button:hover {
            color: var(--primary);
            transform: translateY(-3px);
        }

       

        @media (max-width: 900px) {
            .hero-container {
                gap: 30px;
            }

            .hero-image > img {
                height: 370px;
            }

            .hero-floating-card {
                left: -15px;
            }

            .about-grid {
                gap: 40px;
            }

            .stats-grid {
                grid-template-columns: repeat(2, 1fr);
                row-gap: 18px;
            }

            .stat-item:nth-child(2) {
                border-right: 0;
            }

            .specialty-grid {
                grid-template-columns: repeat(2, 1fr);
            }

            .process-grid {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 650px) {
            .section-padding {
                padding: 58px 0;
            }

            .hero-section {
                padding: 50px 0 60px;
            }

            .hero-container,
            .about-grid {
                grid-template-columns: 1fr;
                gap: 35px;
            }

            .hero-content h1 {
                font-size: 36px;
            }

            .hero-image {
                margin-left: 15px;
            }

            .hero-image > img {
                height: 350px;
            }

            .hero-floating-card {
                left: -15px;
                bottom: 35px;
            }

            .hero-trust {
                margin-top: 28px;
            }

            .stats-grid {
                padding: 20px 0;
            }

            .stat-item {
                justify-content: flex-start;
                padding: 8px 5px;
                border-right: 0;
            }

            .stat-icon {
                width: 39px;
                height: 39px;
                font-size: 16px;
            }

            .stat-item strong {
                font-size: 19px;
            }

            .stat-item span {
                font-size: 10px;
            }

            .about-image > img {
                height: 320px;
            }

            .about-experience {
                right: -5px;
                bottom: 35px;
            }

            .about-features {
                grid-template-columns: 1fr;
            }

            .section-heading {
                align-items: flex-start;
                flex-direction: column;
                gap: 12px;
                margin-bottom: 28px;
            }

            .specialty-grid,
            .doctor-grid,
            .news-grid {
                grid-template-columns: 1fr;
            }

            .doctor-image {
                height: 300px;
            }

            .news-image {
                height: 220px;
            }

            .process-grid {
                grid-template-columns: repeat(2, 1fr);
                gap: 12px;
            }

            .process-item {
                padding: 25px 12px;
            }

            .cta-inner {
                align-items: flex-start;
                flex-direction: column;
            }
        }

        @media (max-width: 380px) {
            .process-grid {
                grid-template-columns: 1fr;
            }

            .hero-content h1 {
                font-size: 31px;
            }
        }
        
        /* ===== BÁC SĨ NỔI BẬT ===== */

        /* Ảnh bác sĩ */
        .doctors-section .doctor-image {
            height: 300px;
            overflow: hidden;
            background: #eef6fa;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .doctors-section .doctor-image img {
            width: 100%;
            height: 100%;
            object-fit: contain;
            object-position: center center;
            transition: transform 0.3s ease;
        }

        .doctors-section .doctor-card:hover .doctor-image img {
            transform: scale(1.02);
        }

        /* Thông tin bác sĩ */
        .doctors-section .doctor-info {
            padding: 26px;
        }

        .doctors-section .doctor-specialty {
            display: inline-block;
            color: #009e9b;
            font-size: 13px;
            font-weight: 700;
            text-transform: uppercase;
            margin-bottom: 12px;
        }

        .doctors-section .doctor-info h3 {
            color: #193b50;
            font-size: 21px;
            font-weight: 700;
            margin: 0 0 16px;
        }

        /* Học vị và kinh nghiệm */
        .doctors-section .doctor-degree,
        .doctors-section .doctor-experience {
            display: flex;
            align-items: center;
            gap: 9px;
            color: #64748b;
            font-size: 14px;
            line-height: 1.6;
            margin: 8px 0;
        }

        .doctors-section .doctor-degree i,
        .doctors-section .doctor-experience i {
            color: #009e9b;
            width: 18px;
            flex-shrink: 0;
        }

        /* Hai nút thao tác */
        .doctors-section .doctor-card-actions {
            display: flex;
            gap: 10px;
            margin-top: 22px;
        }

        .doctors-section .doctor-card-actions a {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 7px;
            flex: 1;
            min-width: 0;
            padding: 12px 10px;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            text-decoration: none;
            transition: all 0.25s ease;
        }

        .doctors-section .doctor-btn-detail {
            color: #007bb5;
            background: #eaf6fc;
            border: 1px solid #c7e6f5;
        }

        .doctors-section .doctor-btn-detail:hover {
            color: #005f8d;
            background: #d6edf9;
        }

        .doctors-section .doctor-btn-book {
            color: #fff;
            background: #008cba;
            border: 1px solid #008cba;
        }

        .doctors-section .doctor-btn-book:hover {
            color: #fff;
            background: #006f96;
        }

        /* Responsive */
        @media (max-width: 768px) {
            .doctors-section .doctor-image {
                height: 280px;
            }

            .doctors-section .doctor-info {
                padding: 20px;
            }
        }

        @media (max-width: 480px) {
            .doctors-section .doctor-image {
                height: 300px;
            }

            .doctors-section .doctor-card-actions {
                flex-wrap: wrap;
            }

            .doctors-section .doctor-card-actions a {
                flex-basis: 100%;
            }
        }
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- HERO BANNER -->
    <section class="hero-section" id="home">
        <div class="container hero-container">
            <div class="hero-content">
                <span class="section-label">
                    <i class="fa-solid fa-heart-pulse"></i>
                    CHĂM SÓC SỨC KHỎE TOÀN DIỆN
                </span>

                <h1>
                    Sức khỏe của bạn<br />
                    là <span>ưu tiên</span> của chúng tôi
                </h1>

                <p>
                    Đội ngũ bác sĩ tận tâm, trang thiết bị hiện đại và dịch vụ
                    chăm sóc chuyên nghiệp. LEOCARE luôn đồng hành cùng bạn
                    trên hành trình bảo vệ sức khỏe.
                </p>

                <div class="hero-actions">
                    <a href="<%= ResolveUrl("~/Client/DatLichKham.aspx") %>" class="hero-button">
                        Đặt lịch khám ngay
                        <i class="fa-solid fa-arrow-right"></i>
                    </a>

                    <a href="#about" class="hero-secondary">
                        <i class="fa-regular fa-circle-play"></i>
                        Tìm hiểu thêm
                    </a>
                </div>

                <div class="hero-trust">
                    <div class="trust-icon">
                        <i class="fa-solid fa-shield-heart"></i>
                    </div>
                    <div>
                        <strong>Chăm sóc tận tâm</strong>
                        <small>Đặt sức khỏe bệnh nhân lên hàng đầu</small>
                    </div>
                </div>
            </div>

            <div class="hero-image">
                <img src="../img/Images/Pic5.jpg" />
                
               

                <div class="hero-floating-card">
                    <div class="floating-icon">
                        <i class="fa-solid fa-user-doctor"></i>
                    </div>
                    <div>
                        <strong>Đội ngũ chuyên môn</strong>
                        <small>Tận tâm và giàu kinh nghiệm</small>
                    </div>
                </div>

                <div class="hero-image-decoration"></div>
            </div>
        </div>
    </section>

    <!-- THỐNG KÊ -->
    <section class="stats-section">
        <div class="container stats-grid">
            <div class="stat-item">
                <div class="stat-icon"><i class="fa-solid fa-user-doctor"></i></div>
                <div>
                    <strong><%= SoLuongBacSi %></strong>
                    <span>Bác sĩ chuyên môn</span>
                </div>
            </div>

            <div class="stat-item">
                <div class="stat-icon"><i class="fa-solid fa-stethoscope"></i></div>
                <div>
                    <strong><%= SoLuongChuyenKhoa %></strong>
                    <span>Chuyên khoa</span>
                </div>
            </div>

            <div class="stat-item">
                <div class="stat-icon"><i class="fa-solid fa-users"></i></div>
                <div>
                    <strong><%= SoLuongBenhNhan %></strong>
                    <span>Hồ sơ bệnh nhân</span>
                </div>
            </div>

            <div class="stat-item">
                <div class="stat-icon"><i class="fa-solid fa-award"></i></div>
                <div>
                    <strong><%= SoLuongLichHen %></strong>
                    <span>Lịch hẹn chưa hủy</span>
                </div>
            </div>
        </div>
    </section>

    <!-- GIỚI THIỆU -->
    <section class="about-section section-padding" id="about">
        <div class="container about-grid">
            <div class="about-image">
                <img src="../img/Images/Pic2.jpg" />
                

                <div class="about-experience">
                    <strong>10+</strong>
                    <span>Năm đồng hành<br />cùng sức khỏe</span>
                </div>
            </div>

            <div class="about-content">
                <span class="section-label">VỀ CHÚNG TÔI</span>

                <h2>
                    Nơi gửi gắm niềm tin<br />
                    và sức khỏe của bạn
                </h2>

                <p>
                    LEOCARE hướng đến mô hình phòng khám hiện đại, mang đến
                    trải nghiệm chăm sóc sức khỏe thuận tiện và thân thiện
                    cho mọi bệnh nhân.
                </p>

                <p>
                    Chúng tôi chú trọng chất lượng chuyên môn, sự tận tâm
                    trong phục vụ và không ngừng cải thiện chất lượng dịch vụ.
                </p>

                <div class="about-features">
                    <div>
                        <i class="fa-solid fa-circle-check"></i>
                        Đội ngũ bác sĩ tận tâm
                    </div>
                    <div>
                        <i class="fa-solid fa-circle-check"></i>
                        Trang thiết bị hiện đại
                    </div>
                    <div>
                        <i class="fa-solid fa-circle-check"></i>
                        Quy trình khám thuận tiện
                    </div>
                    <div>
                        <i class="fa-solid fa-circle-check"></i>
                        Thông tin bệnh nhân được bảo mật
                    </div>
                </div>

                <a href="#specialties" class="text-link">
                    Khám phá chuyên khoa
                    <i class="fa-solid fa-arrow-right"></i>
                </a>
            </div>
        </div>
    </section>

    <!-- CHUYÊN KHOA -->
  
    <section class="specialty-section section-padding" id="specialties">
        <div class="container">

            <div class="section-heading">
                <div>
                    <span class="section-label">DỊCH VỤ Y TẾ</span>
                    <h2>Chuyên khoa nổi bật</h2>
                    <p>Đa dạng chuyên khoa, đáp ứng nhu cầu chăm sóc sức khỏe.</p>
                </div>

                <a href="<%= ResolveUrl("~/Client/ChuyenKhoa.aspx") %>"
                    class="view-all">
                    Xem tất cả
                    <i class="fa-solid fa-arrow-right"></i>
                </a>
            </div>

            <div class="specialty-grid">

                <asp:Repeater ID="rptChuyenKhoa" runat="server">
                    <ItemTemplate>

                       <a href='<%# ResolveUrl("~/Client/ChiTietChuyenKhoa.aspx?id=" + Eval("MaChuyenKhoa")) %>'
                                class="specialty-card">
                          

                            <div class='<%# LayClassIcon(Convert.ToString(Eval("TenChuyenKhoa"))) %>'>
                                <i class='<%# LayClassFontAwesome(Convert.ToString(Eval("TenChuyenKhoa"))) %>'></i>
                            </div>

                            <h3><%#: Eval("TenChuyenKhoa") %></h3>

                            

                            <span>
                                Khám phá
                                <i class="fa-solid fa-arrow-right"></i>
                            </span>

                        </a>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

        </div>
    </section>

    <!-- BÁC SĨ -->
    
    <section class="doctors-section section-padding" id="doctors">
        <div class="container">

            <div class="section-heading">
                <div>
                    <span class="section-label">
                        ĐỘI NGŨ CHUYÊN MÔN
                    </span>

                    <h2>Bác sĩ nổi bật</h2>

                    <p>
                        Gặp gỡ những bác sĩ giàu kinh nghiệm,
                        tận tâm đồng hành cùng sức khỏe của bạn.
                    </p>
                </div>

                <a href="<%= ResolveUrl("~/Client/DanhSachBacSi.aspx") %>"
                   class="view-all">
                    Xem tất cả bác sĩ
                    <i class="fa-solid fa-arrow-right"></i>
                </a>
            </div>

            <div class="doctor-grid">

                <asp:Repeater
                    ID="rptBacSiNoiBat"
                    runat="server">

                    <ItemTemplate>

                        <div class="doctor-card">

                            <!-- Ảnh đại diện -->
                            <div class="doctor-image">
                                <img
                                    src='<%#: ResolveUrl(QLPhongKham.Client.AnhBacSi.LayDuongDan(
                                        Server, Convert.ToString(Eval("AnhDaiDien")))) %>'
                                    alt='<%# "Ảnh bác sĩ " +
                                        Server.HtmlEncode(
                                            Convert.ToString(Eval("HoTen"))) %>' />
                            </div>

                            <!-- Thông tin bác sĩ -->
                            <div class="doctor-info">

                                <span class="doctor-specialty">
                                    <%#: Eval("TenChuyenKhoa") %>
                                </span>

                                <h3>
                                    <%#: Eval("HoTen") %>
                                </h3>

                                <p class="doctor-degree">
                                    <i class="fa-solid fa-user-doctor"></i>

                                    <%# string.IsNullOrWhiteSpace(
                                        Convert.ToString(Eval("HocVi")))
                                        ? "Bác sĩ"
                                        : Server.HtmlEncode(
                                            Convert.ToString(Eval("HocVi"))) %>
                                </p>

                                <p class="doctor-experience">
                                    <i class="fa-solid fa-award"></i>

                                    <%# Eval("SoNamKinhNghiem") == null
                                        ? "Thông tin kinh nghiệm đang cập nhật"
                                        : Eval("SoNamKinhNghiem") +
                                          " năm kinh nghiệm" %>
                                </p>

                                <!-- Hai nút thao tác -->
                                <div class="doctor-card-actions">

                                    <a href='<%# ResolveUrl(
                                        "~/Client/ChiTietBacSi.aspx?MaBacSi=" +
                                        Eval("MaBacSi")) %>'
                                       class="doctor-btn-detail">
                                        Chi tiết
                                    </a>

                                    <a href='<%# ResolveUrl(
                                        "~/Client/DatLichKham.aspx?MaBacSi=" +
                                        Eval("MaBacSi")) %>'
                                       class="doctor-btn-book">
                                        <i class="fa-regular fa-calendar-check"></i>
                                        Đặt lịch
                                    </a>

                                </div>

                            </div>

                        </div>

                    </ItemTemplate>

                </asp:Repeater>

            </div>
        </div>
    </section>


    <!-- QUY TRÌNH ĐẶT LỊCH -->
    <section class="process-section section-padding">
        <div class="container">
            <div class="section-heading centered">
                <div>
                    <span class="section-label">QUY TRÌNH ĐƠN GIẢN</span>
                    <h2>Đặt lịch khám dễ dàng</h2>
                    <p>Chỉ với vài bước đơn giản, bạn đã có thể chủ động lịch khám của mình.</p>
                </div>
            </div>

            <div class="process-grid">
                <div class="process-item">
                    <div class="process-number">01</div>
                    <div class="process-icon"><i class="fa-solid fa-user"></i></div>
                    <h3>Đăng nhập</h3>
                    <p>Truy cập tài khoản bệnh nhân của bạn.</p>
                </div>

                <div class="process-item">
                    <div class="process-number">02</div>
                    <div class="process-icon"><i class="fa-solid fa-stethoscope"></i></div>
                    <h3>Chọn chuyên khoa</h3>
                    <p>Lựa chọn chuyên khoa và bác sĩ phù hợp.</p>
                </div>

                <div class="process-item">
                    <div class="process-number">03</div>
                    <div class="process-icon"><i class="fa-regular fa-calendar-days"></i></div>
                    <h3>Chọn lịch khám</h3>
                    <p>Lựa chọn ngày và khung giờ mong muốn.</p>
                </div>

                <div class="process-item">
                    <div class="process-number">04</div>
                    <div class="process-icon"><i class="fa-solid fa-circle-check"></i></div>
                    <h3>Xác nhận</h3>
                    <p>Gửi yêu cầu và theo dõi trạng thái lịch hẹn.</p>
                </div>
            </div>

            <div class="process-action">
                <a href="<%= ResolveUrl("~/Client/DatLichKham.aspx") %>" class="hero-button">
                    Bắt đầu đặt lịch <i class="fa-solid fa-arrow-right"></i>
                </a>
            </div>
        </div>
    </section>

    
    
    <!-- TIN TỨC -->
    <section class="news-section section-padding" id="news">
        <div class="container">

            <div class="section-heading">
                <div>
                    <span class="section-label">
                        KIẾN THỨC SỨC KHỎE
                    </span>

                    <h2>Tin tức và tư vấn</h2>

                    <p>
                        Cập nhật thông tin hữu ích để chủ động
                        chăm sóc sức khỏe mỗi ngày.
                    </p>
                </div>

                <a href="<%= ResolveUrl("~/Client/TinTuc.aspx") %>"
                    class="view-all">
                    Xem tất cả
                    <i class="fa-solid fa-arrow-right"></i>
                </a>
            </div>

            <div class="news-grid">

                <asp:Repeater
                    ID="rptTinTucMoiNhat"
                    runat="server">

                    <ItemTemplate>

                        <article class="news-card">

                            <!-- Ảnh đại diện -->
                            <a href='<%# ResolveUrl(
                                "~/Client/ChiTietTinTuc.aspx?id=" +
                                Eval("MaTinTuc")) %>'
                                class="news-image">

                                <img
                                    src='<%# ResolveUrl(
                                        string.IsNullOrWhiteSpace(
                                            Convert.ToString(Eval("AnhDaiDien")))
                                        ? "~/img/Images/SucKhoe.jpg"
                                        : Convert.ToString(
                                            Eval("AnhDaiDien"))) %>'
                                    alt='<%# Server.HtmlEncode(
                                        Convert.ToString(Eval("TieuDe"))) %>' />

                            </a>

                            <!-- Thông tin bài viết -->
                            <div class="news-info">

                                <span class="news-category">
                                    <%#: Eval("DanhMuc") %>
                                </span>

                                <h3>
                                    <a href='<%# ResolveUrl(
                                        "~/Client/ChiTietTinTuc.aspx?id=" +
                                        Eval("MaTinTuc")) %>'>

                                        <%#: Eval("TieuDe") %>

                                    </a>
                                </h3>

                                <p>
                                    <%#: Eval("TomTat") %>
                                </p>

                                <a href='<%# ResolveUrl(
                                    "~/Client/ChiTietTinTuc.aspx?id=" +
                                    Eval("MaTinTuc")) %>'
                                    class="news-link">

                                    Đọc thêm
                                    <i class="fa-solid fa-arrow-right"></i>

                                </a>

                            </div>

                        </article>

                    </ItemTemplate>

                </asp:Repeater>

            </div>

            <asp:Panel
                ID="pnlKhongCoTinTrangChu"
                runat="server"
                Visible="false">

                <p style="text-align:center; padding:30px 0; color:#64748b;">
                    Hiện chưa có bài viết được xuất bản.
                </p>

            </asp:Panel>

        </div>
    </section>


            <!-- CTA -->
            <section class="cta-section" id="contact">
                <div class="container cta-inner">
                    <div>
                        <span>LEOCARE - ĐỒNG HÀNH CÙNG SỨC KHỎE</span>
                        <h2>Đừng chờ đến khi sức khỏe lên tiếng</h2>
                        <p>Chủ động đặt lịch khám và chăm sóc sức khỏe ngay hôm nay.</p>
                    </div>

                    <a href="<%= ResolveUrl("~/Client/DatLichKham.aspx") %>" class="cta-button">
                        <i class="fa-regular fa-calendar-check"></i>
                        Đặt lịch khám ngay
                    </a>
                </div>
            </section>
    
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">

</asp:Content>
