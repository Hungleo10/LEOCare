
<%@ Page Title="Dịch vụ y tế - LEOCare"
    Language="C#"
    MasterPageFile="~/Client/Client.Master"
    AutoEventWireup="true"
    CodeBehind="DichVuYTe.aspx.cs"
    Inherits="QLPhongKham.Client.DichVuYTe" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .medical-hero {
            padding: 85px 20px;
            text-align: center;
            background: linear-gradient(
                120deg, #eaf7fc, #effaf8);
        }

        .medical-hero h1 {
            color: #193b50;
            font-size: clamp(30px, 4vw, 46px);
            font-weight: 800;
            margin-bottom: 18px;
        }

        .medical-hero h1 span {
            color: #0789b4;
        }

        .medical-hero p {
            max-width: 650px;
            margin: auto;
            color: #64748b;
            font-size: 15px;
            line-height: 1.9;
        }

        .medical-section {
            padding: 75px 0;
        }

        .medical-heading {
            text-align: center;
            margin-bottom: 42px;
        }

        .medical-heading span {
            color: #009e9b;
            font-size: 12px;
            font-weight: 800;
            letter-spacing: 1px;
        }

        .medical-heading h2 {
            color: #193b50;
            font-size: clamp(25px, 3vw, 34px);
            margin: 12px 0;
        }

        .medical-heading p {
            color: #64748b;
            font-size: 14px;
        }

        .medical-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 24px;
        }

        .medical-card {
            padding: 35px;
            background: #fff;
            border: 1px solid #e5edf2;
            border-radius: 18px;
            transition: 0.3s;
        }

        .medical-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 15px 35px
                rgba(18, 74, 103, 0.09);
        }

        .medical-icon {
            width: 65px;
            height: 65px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #e8f7fa;
            color: #0789b4;
            border-radius: 16px;
            font-size: 26px;
            margin-bottom: 23px;
        }

        .medical-card h3 {
            color: #193b50;
            font-size: 20px;
            margin-bottom: 12px;
        }

        .medical-card p {
            color: #64748b;
            font-size: 14px;
            line-height: 1.9;
        }

        .medical-process {
            background: #f4fafc;
        }

        .medical-steps {
            display: grid;
            grid-template-columns: repeat(4, 1fr);
            gap: 20px;
        }

        .medical-step {
            background: #fff;
            border: 1px solid #e5edf2;
            border-radius: 16px;
            padding: 28px 20px;
            text-align: center;
        }

        .medical-step .number {
            color: #009e9b;
            font-size: 30px;
            font-weight: 800;
            margin-bottom: 15px;
        }

        .medical-step h3 {
            color: #193b50;
            font-size: 16px;
            margin-bottom: 10px;
        }

        .medical-step p {
            color: #64748b;
            font-size: 13px;
            line-height: 1.8;
        }

        .medical-cta {
            padding: 65px 20px;
            background: linear-gradient(
                120deg, #087cae, #119e9c);
            text-align: center;
            color: white;
        }

        .medical-cta h2 {
            font-size: clamp(24px, 3vw, 32px);
            margin-bottom: 15px;
        }

        .medical-cta p {
            font-size: 14px;
            margin-bottom: 28px;
            opacity: 0.9;
        }

        .medical-actions {
            display: flex;
            justify-content: center;
            flex-wrap: wrap;
            gap: 15px;
        }

        .medical-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 10px;
            padding: 14px 25px;
            border-radius: 9px;
            font-size: 14px;
            font-weight: 700;
            text-decoration: none;
            transition: 0.25s;
        }

        .medical-btn-primary {
            color: #087cae;
            background: white;
        }

        .medical-btn-secondary {
            color: white;
            border: 1px solid rgba(255,255,255,0.7);
        }

        .medical-btn:hover {
            transform: translateY(-3px);
        }

        .medical-btn-primary:hover {
            color: #087cae;
        }

        .medical-btn-secondary:hover {
            color: white;
            background: rgba(255,255,255,0.12);
        }

        @media (max-width: 900px) {
            .medical-steps {
                grid-template-columns: repeat(2, 1fr);
            }
        }

        @media (max-width: 650px) {
            .medical-hero {
                padding: 60px 18px;
            }

            .medical-section {
                padding: 55px 0;
            }

            .medical-grid,
            .medical-steps {
                grid-template-columns: 1fr;
            }

            .medical-card {
                padding: 25px;
            }

            .medical-actions {
                flex-direction: column;
                align-items: center;
            }

            .medical-btn {
                width: 100%;
                max-width: 300px;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <!-- BANNER -->
    <section class="medical-hero">
        <div class="container">
            <h1>
                Dịch vụ y tế tại
                <span>LEOCare</span>
            </h1>

            <p>
                Khám phá các dịch vụ và tiện ích
                hỗ trợ chăm sóc sức khỏe tại LEOCare.
                Chúng tôi hướng đến trải nghiệm
                khám bệnh thuận tiện, rõ ràng
                và thân thiện với mọi bệnh nhân.
            </p>
        </div>
    </section>

    <!-- DỊCH VỤ -->
    <section class="medical-section">
        <div class="container">

            <div class="medical-heading">
                <span>DỊCH VỤ CỦA CHÚNG TÔI</span>
                <h2>Chăm sóc sức khỏe thuận tiện</h2>
                <p>
                    Tìm hiểu các hình thức khám
                    và hỗ trợ dành cho bệnh nhân.
                </p>
            </div>

            <div class="medical-grid">

                <div class="medical-card">
                    <div class="medical-icon">
                        <i class="fa-solid fa-stethoscope"></i>
                    </div>

                    <h3>Khám sức khỏe tổng quát</h3>

                    <p>
                        Tìm hiểu và đăng ký khám tổng quát
                        để được bác sĩ đánh giá tình trạng
                        sức khỏe, tư vấn và hướng dẫn
                        chăm sóc phù hợp.
                    </p>
                </div>

                <div class="medical-card">
                    <div class="medical-icon">
                        <i class="fa-solid fa-user-doctor"></i>
                    </div>

                    <h3>Khám theo chuyên khoa</h3>

                    <p>
                        Khám phá danh sách chuyên khoa
                        và đội ngũ bác sĩ tại LEOCare.
                        Lựa chọn bác sĩ phù hợp
                        với nhu cầu thăm khám.
                    </p>
                </div>

                <div class="medical-card">
                    <div class="medical-icon">
                        <i class="fa-solid fa-comments"></i>
                    </div>

                    <h3>Hỗ trợ tư vấn sức khỏe</h3>

                    <p>
                        Tìm hiểu thông tin sức khỏe,
                        chuyên khoa và hướng dẫn
                        đặt lịch thông qua trợ lý
                        LEOCare AI.
                        Nội dung AI chỉ mang tính tham khảo,
                        không thay thế bác sĩ.
                    </p>
                </div>

                <div class="medical-card">
                    <div class="medical-icon">
                        <i class="fa-regular fa-calendar-check"></i>
                    </div>

                    <h3>Đặt lịch khám trực tuyến</h3>

                    <p>
                        Chủ động lựa chọn chuyên khoa,
                        bác sĩ, ngày và khung giờ
                        còn trống để gửi yêu cầu
                        đặt lịch khám trực tuyến.
                    </p>
                </div>

            </div>
        </div>
    </section>

    <!-- QUY TRÌNH -->
    <section class="medical-section medical-process">
        <div class="container">

            <div class="medical-heading">
                <span>QUY TRÌNH THUẬN TIỆN</span>
                <h2>Đăng ký khám trong 4 bước</h2>
            </div>

            <div class="medical-steps">

                <div class="medical-step">
                    <div class="number">01</div>
                    <h3>Đăng nhập</h3>
                    <p>
                        Truy cập tài khoản bệnh nhân.
                    </p>
                </div>

                <div class="medical-step">
                    <div class="number">02</div>
                    <h3>Chọn bác sĩ</h3>
                    <p>
                        Lựa chọn chuyên khoa
                        và bác sĩ mong muốn.
                    </p>
                </div>

                <div class="medical-step">
                    <div class="number">03</div>
                    <h3>Chọn lịch khám</h3>
                    <p>
                        Chọn ngày và khung giờ
                        còn trống.
                    </p>
                </div>

                <div class="medical-step">
                    <div class="number">04</div>
                    <h3>Xác nhận</h3>
                    <p>
                        Gửi yêu cầu và theo dõi
                        trạng thái lịch hẹn.
                    </p>
                </div>

            </div>
        </div>
    </section>

    <!-- CTA -->
    <section class="medical-cta">
        <div class="container">

            <h2>
                Sẵn sàng chăm sóc sức khỏe của bạn?
            </h2>

            <p>
                Tìm hiểu bác sĩ phù hợp
                và chủ động đặt lịch khám tại LEOCare.
            </p>

            <div class="medical-actions">

                <a href='<%= ResolveUrl("~/Client/DatLichKham.aspx") %>'
                   class="medical-btn medical-btn-primary">

                    <i class="fa-regular fa-calendar-check"></i>
                    Đặt lịch khám
                </a>

                <a href='<%= ResolveUrl("~/Client/DanhSachBacSi.aspx") %>'
                   class="medical-btn medical-btn-secondary">

                    <i class="fa-solid fa-user-doctor"></i>
                    Xem danh sách bác sĩ
                </a>

            </div>
        </div>
    </section>

</asp:Content>

<asp:Content ID="Content3"
    ContentPlaceHolderID="scripts"
    runat="server">
</asp:Content>
