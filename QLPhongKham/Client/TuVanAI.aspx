<%@ Page Title="LEOCare AI"
    Language="C#"
    MasterPageFile="~/Client/Client.Master"
    AutoEventWireup="true"
    CodeBehind="TuVanAI.aspx.cs"
    Inherits="QLPhongKham.Client.TuVanAI" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .leo-ai-legacy {
            min-height: 70vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 55px 16px 80px;
            background:
                radial-gradient(circle at 12% 12%, #e0f5ff 0, transparent 34%),
                radial-gradient(circle at 88% 18%, #dff8ef 0, transparent 30%),
                #f5f9fc;
        }

        .leo-ai-legacy-card {
            width: min(620px, 100%);
            padding: 42px 36px;
            text-align: center;
            background: #fff;
            border: 1px solid #e2edf3;
            border-radius: 22px;
            box-shadow: 0 20px 60px rgba(23, 60, 85, .10);
        }

        .leo-ai-legacy-tag {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 8px 16px;
            margin-bottom: 16px;
            color: #087cae;
            background: #e5f5fb;
            border-radius: 30px;
            font-size: 12px;
            font-weight: 700;
        }

        .leo-ai-legacy-card h1 {
            margin: 0 0 12px;
            color: #173c55;
            font-size: clamp(28px, 4vw, 40px);
            font-weight: 800;
        }

        .leo-ai-legacy-card p {
            max-width: 520px;
            margin: 0 auto;
            color: #688091;
            font-size: 14px;
            line-height: 1.9;
        }

        .leo-ai-legacy-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 9px;
            margin-top: 24px;
            padding: 13px 24px;
            border: 0;
            border-radius: 11px;
            color: #fff;
            background: linear-gradient(120deg, #087cae, #08a79d);
            font: inherit;
            font-size: 14px;
            font-weight: 700;
            cursor: pointer;
            box-shadow: 0 8px 22px rgba(8, 124, 174, .22);
            transition: transform .2s ease, box-shadow .2s ease;
        }

            .leo-ai-legacy-btn:hover {
                transform: translateY(-2px);
                box-shadow: 0 12px 28px rgba(8, 124, 174, .30);
            }

        .leo-ai-legacy-note {
            margin-top: 18px !important;
            color: #8a6d3b !important;
            font-size: 11px !important;
        }

        @media (max-width: 600px) {
            .leo-ai-legacy {
                min-height: 62vh;
                padding: 35px 14px 60px;
            }

            .leo-ai-legacy-card {
                padding: 30px 20px;
                border-radius: 18px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="leo-ai-legacy">
        <div class="leo-ai-legacy-card">
            <span class="leo-ai-legacy-tag">
                <i class="fa-solid fa-robot"></i>
                TRỢ LÝ THÔNG MINH
            </span>

            <h1>LEOCare AI</h1>

            <p>
                Trợ lý đã được nâng cấp thành cửa sổ trò chuyện nổi.
                Bạn có thể mở trợ lý ở bất kỳ trang nào trong khu vực
                bệnh nhân mà không cần chuyển trang.
            </p>

            <button type="button"
                    class="leo-ai-legacy-btn"
                    data-leo-ai-open="true">
                <i class="fa-solid fa-comments"></i>
                Mở trợ lý AI
            </button>

            <p class="leo-ai-legacy-note">
                Không nhập họ tên, số điện thoại, mã hồ sơ, giấy tờ
                hoặc thông tin bệnh án.
            </p>
        </div>
    </div>
</asp:Content>
