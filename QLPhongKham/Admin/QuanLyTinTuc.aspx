<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyTinTuc.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyTinTuc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .news-admin {
            color: #1e293b;
        }

        .news-admin .page-heading {
            margin-bottom: 25px;
        }

        .news-admin .page-heading h2 {
            font-size: 26px;
            font-weight: 700;
            margin: 0 0 8px;
        }

        .news-admin .page-heading p {
            margin: 0;
            color: #64748b;
            font-size: 14px;
            line-height: 1.7;
        }

        .news-admin .stats-grid {
            display: grid;
            grid-template-columns: repeat(3, minmax(0, 1fr));
            gap: 20px;
            margin-bottom: 25px;
        }

        .news-admin .stat-card {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 14px;
            padding: 24px;
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 12px;
        }

        .news-admin .stat-card h3 {
            font-size: 14px;
            color: #64748b;
            margin: 0 0 12px;
            font-weight: 600;
        }

        .news-admin .stat-number {
            font-size: 30px;
            font-weight: 800;
        }

        .news-admin .stat-icon {
            width: 55px;
            height: 55px;
            flex-shrink: 0;
            border-radius: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 23px;
        }

        .news-admin .stat-blue {
            background: #e0f2fe;
            color: #0284c7;
        }

        .news-admin .stat-green {
            background: #dcfce7;
            color: #16a34a;
        }

        .news-admin .stat-orange {
            background: #fff7ed;
            color: #ea580c;
        }

        /* Tablet */
        @media (max-width: 1100px) {
            .news-admin .stats-grid {
                grid-template-columns: 1fr;
            }
        }

        /* Mobile */
        @media (max-width: 600px) {
            .news-admin .stat-card {
                padding: 18px;
            }

            .news-admin .stat-number {
                font-size: 26px;
            }
        }


        @media (max-width: 600px) {
            .news-admin .page-heading h2 {
                font-size: 23px;
            }

        }
        


        .news-admin .admin-card {
            background: #fff;
            border: 1px solid #e2e8f0;
            border-radius: 14px;
            padding: 25px;
            margin-bottom: 25px;
        }

        .news-admin .card-title {
            font-size: 19px;
            font-weight: 700;
            margin: 0 0 20px;
        }

        .news-admin .table-responsive {
            width: 100%;
            overflow-x: auto;
        }

        .news-admin .news-table {
            width: 100%;
            min-width: 760px;
            border-collapse: collapse;
        }

        .news-admin .news-table th {
            padding: 14px;
            background: #f1f5f9;
            color: #334155;
            text-align: left;
            font-size: 13px;
            white-space: nowrap;
        }

        .news-admin .news-table td {
            padding: 14px;
            border-bottom: 1px solid #e2e8f0;
            font-size: 14px;
            vertical-align: middle;
        }

        .news-admin .news-table tr:hover td {
            background: #f8fafc;
        }

        .news-admin .status-badge {
            display: inline-block;
            padding: 6px 11px;
            border-radius: 20px;
            font-size: 12px;
            font-weight: 700;
            white-space: nowrap;
        }

        .news-admin .status-published {
            background: #dcfce7;
            color: #15803d;
        }

        .news-admin .status-draft {
            background: #fff7ed;
            color: #c2410c;
        }

        .news-admin .news-title {
            font-weight: 600;
            color: #1e293b;
            overflow-wrap: anywhere;
        }

        .news-admin .pager {
            padding: 14px;
        }

        .news-admin .pager table {
            margin: 0 auto;
        }

        .news-admin .pager a,
        .news-admin .pager span {
            display: inline-block;
            padding: 6px 10px;
            border-radius: 6px;
        }

        .news-admin .pager a {
            color: #0284c7;
        }

        .news-admin .pager span {
            background: #0284c7;
            color: #fff;
        }

        @media (max-width: 600px) {
            .news-admin .admin-card {
                padding: 16px;
            }
        }
        
/* ===== BỘ LỌC TIN TỨC ===== */

        .news-admin .filter-bar {
            display: flex;
            gap: 12px;
            flex-wrap: wrap;
            align-items: center;
        }

        .news-admin .input-control {
            padding: 12px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font: inherit;
            font-size: 14px;
            background: #fff;
            min-width: 0;
        }

        .news-admin .search-input {
            flex: 1;
            min-width: 220px;
        }

        .news-admin .input-control:focus {
            outline: none;
            border-color: #0284c7;
            box-shadow: 0 0 0 3px rgba(2,132,199,.1);
        }

        .news-admin .admin-btn {
            padding: 12px 18px;
            border: none;
            border-radius: 8px;
            font-weight: 600;
            font-size: 14px;
            cursor: pointer;
            transition: .2s;
        }

        .news-admin .admin-btn:hover {
            filter: brightness(.93);
        }

        .news-admin .btn-search {
            background: #0284c7;
            color: #fff;
        }

        .news-admin .btn-reset {
            background: #e2e8f0;
            color: #334155;
        }

        @media (max-width: 600px) {
            .news-admin .filter-bar {
                flex-direction: column;
                align-items: stretch;
            }

            .news-admin .search-input {
                min-width: 0;
                width: 100%;
            }

            .news-admin .filter-bar .input-control,
            .news-admin .filter-bar .admin-btn {
                width: 100%;
            }
        }
        
/* ===== FORM THÊM TIN TỨC ===== */

        .news-admin .page-heading-row {
            display: flex;
            justify-content: space-between;
            align-items: center;
            gap: 15px;
            margin-bottom: 25px;
        }

        .news-admin .page-heading-row .page-heading {
            margin-bottom: 0;
        }

        .news-admin .btn-add {
            background: #0284c7;
            color: #fff;
            white-space: nowrap;
        }

        .news-admin .btn-cancel {
            background: #e2e8f0;
            color: #334155;
        }

        .news-admin .form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px;
        }

        .news-admin .form-group {
            min-width: 0;
        }

        .news-admin .form-full {
            grid-column: 1 / -1;
        }

        .news-admin .form-label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            margin-bottom: 8px;
            color: #334155;
        }

        .news-admin .form-control {
            display: block;
            width: 100%;
            padding: 12px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 8px;
            font: inherit;
            font-size: 14px;
            background: #fff;
            min-width: 0;
        }

        .news-admin .form-control:focus {
            outline: none;
            border-color: #0284c7;
            box-shadow: 0 0 0 3px rgba(2,132,199,.1);
        }

        .news-admin textarea.form-control {
            resize: vertical;
            line-height: 1.7;
        }

        .news-admin .form-hint {
            display: block;
            margin-top: 6px;
            font-size: 12px;
            color: #64748b;
        }

        .news-admin .form-actions {
            display: flex;
            gap: 12px;
            margin-top: 24px;
            flex-wrap: wrap;
        }

        .news-admin .btn-save {
            background: #16a34a;
            color: #fff;
        }

        @media (max-width: 768px) {
            .news-admin .page-heading-row {
                align-items: stretch;
                flex-direction: column;
            }

            .news-admin .form-grid {
                grid-template-columns: 1fr;
            }

            .news-admin .form-full {
                grid-column: 1;
            }
        }

        @media (max-width: 600px) {
            .news-admin .form-actions {
                flex-direction: column;
            }

            .news-admin .form-actions .admin-btn,
            .news-admin .page-heading-row .admin-btn {
                width: 100%;
            }
        }
        
/* ===== ẢNH ĐẠI DIỆN TIN TỨC ===== */

    .news-admin .news-thumbnail {
        width: 85px;
        height: 65px;
        object-fit: cover;
        border-radius: 8px;
        border: 1px solid #e2e8f0;
        display: block;
    }

    .news-admin .news-no-image {
        width: 85px;
        height: 65px;
        border-radius: 8px;
        background: #f1f5f9;
        color: #94a3b8;
        display: flex;
        align-items: center;
        justify-content: center;
        font-size: 23px;
    }

    @media (max-width: 600px) {
        .news-admin .news-thumbnail,
        .news-admin .news-no-image {
            width: 65px;
            height: 50px;
        }
    }
    
        
/* ===== MODAL XEM CHI TIẾT TIN TỨC ===== */

        .news-admin .news-detail-overlay {
            position: fixed;
            inset: 0;
            z-index: 99999;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
            background: rgba(15, 23, 42, .65);
            backdrop-filter: blur(5px);
        }

        .news-admin .news-detail-modal {
            width: 100%;
            max-width: 820px;
            max-height: 90vh;
            display: flex;
            flex-direction: column;
            overflow: hidden;
            background: #fff;
            border-radius: 20px;
            box-shadow: 0 25px 80px rgba(15, 23, 42, .3);
            animation: newsModalIn .22s ease-out;
        }

        @keyframes newsModalIn {
            from {
                opacity: 0;
                transform: translateY(18px) scale(.98);
            }
            to {
                opacity: 1;
                transform: translateY(0) scale(1);
            }
        }

        .news-admin .news-detail-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 15px;
            padding: 20px 28px;
            border-bottom: 1px solid #e2e8f0;
            background: #fff;
        }

        .news-admin .news-detail-header h3 {
            margin: 0;
            font-size: 17px;
            font-weight: 700;
            color: #0f172a;
        }

        .news-admin .news-detail-close {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 38px;
            height: 38px;
            border: 0;
            border-radius: 10px;
            background: #f1f5f9;
            color: #475569;
            cursor: pointer;
            font-size: 20px;
            text-decoration: none;
            transition: .2s;
        }

        .news-admin .news-detail-close:hover {
            background: #fee2e2;
            color: #dc2626;
        }

        .news-admin .news-detail-body {
            padding: 28px;
            overflow-y: auto;
            overscroll-behavior: contain;
        }

        .news-admin .news-detail-image {
            display: block;
            width: 100%;
            max-height: 340px;
            object-fit: cover;
            border-radius: 14px;
            margin-bottom: 25px;
        }

        .news-admin .news-detail-title {
            font-size: 27px;
            font-weight: 800;
            line-height: 1.4;
            color: #0f172a;
            margin: 0 0 18px;
            overflow-wrap: anywhere;
        }

        .news-admin .news-detail-meta {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 12px 18px;
            padding-bottom: 22px;
            border-bottom: 1px solid #e2e8f0;
            color: #64748b;
            font-size: 13px;
        }

        .news-admin .news-detail-meta span {
            display: inline-flex;
            align-items: center;
            gap: 6px;
        }

        .news-admin .news-detail-section {
            margin-top: 26px;
        }

        .news-admin .news-detail-section h4 {
            font-size: 16px;
            font-weight: 700;
            margin: 0 0 12px;
            color: #0f172a;
        }

        .news-admin .news-detail-text {
            color: #475569;
            font-size: 15px;
            line-height: 1.9;
            white-space: pre-wrap;
            overflow-wrap: anywhere;
        }

        .news-admin .news-detail-summary {
            padding: 18px 20px;
            background: #f0f9ff;
            border-left: 4px solid #0284c7;
            border-radius: 0 12px 12px 0;
        }

        @media (max-width: 600px) {
            .news-admin .news-detail-overlay {
                padding: 10px;
            }

            .news-admin .news-detail-modal {
                max-height: 94vh;
                border-radius: 14px;
            }

            .news-admin .news-detail-header {
                padding: 15px 18px;
            }

            .news-admin .news-detail-body {
                padding: 20px 18px;
            }

            .news-admin .news-detail-title {
                font-size: 22px;
            }

            .news-admin .news-detail-image {
                max-height: 220px;
            }
        }



    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="news-admin">

        
        <div class="page-heading-row">

            <div class="page-heading">
                <h2>Quản lý tin tức</h2>
                <p>
                    Quản lý bài viết, chia sẻ kiến thức
                    sức khỏe và thông tin từ LEOCare.
                </p>
            </div>

            <asp:Button
                ID="btnMoFormThem"
                runat="server"
                Text="+ Thêm bài viết"
                CssClass="admin-btn btn-add"
                OnClick="btnMoFormThem_Click" />

        </div>


        

        <div class="stats-grid">

            <!-- Tổng bài viết -->
            <div class="stat-card">
                <div>
                    <h3>Tổng bài viết</h3>
                    <asp:Label
                        ID="lblTongTinTuc"
                        runat="server"
                        Text="0"
                        CssClass="stat-number" />
                </div>

                <div class="stat-icon stat-blue">
                    <i class="fa-solid fa-newspaper"></i>
                </div>
            </div>

            <!-- Đã xuất bản -->
            <div class="stat-card">
                <div>
                    <h3>Đã xuất bản</h3>
                    <asp:Label
                        ID="lblDaXuatBan"
                        runat="server"
                        Text="0"
                        CssClass="stat-number" />
                </div>

                <div class="stat-icon stat-green">
                    <i class="fa-solid fa-circle-check"></i>
                </div>
            </div>

            <!-- Bản nháp -->
            <div class="stat-card">
                <div>
                    <h3>Bản nháp</h3>
                    <asp:Label
                        ID="lblBanNhap"
                        runat="server"
                        Text="0"
                        CssClass="stat-number" />
                </div>

                <div class="stat-icon stat-orange">
                    <i class="fa-solid fa-file-pen"></i>
                </div>
            </div>

        </div>
        
        <!-- FORM THÊM BÀI VIẾT -->
        <asp:Panel
            ID="pnlThemTinTuc"
            runat="server"
            CssClass="admin-card"
            Visible="false">

            <h3 class="card-title">
                <i class="fa-solid fa-pen-to-square"></i>
                Thêm bài viết mới
            </h3>

            <div class="form-grid">

                <!-- Tiêu đề -->
                <div class="form-group form-full">
                    <label class="form-label">Tiêu đề bài viết *</label>

                    <asp:TextBox
                        ID="txtTieuDe"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="250"
                        placeholder="Nhập tiêu đề bài viết..." />
                </div>

                <!-- Tóm tắt -->
                <div class="form-group form-full">
                    <label class="form-label">Tóm tắt *</label>

                    <asp:TextBox
                        ID="txtTomTat"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="4"
                        placeholder="Nhập mô tả ngắn về bài viết..." />

                    <span class="form-hint">
                        Tối đa 500 ký tự.
                    </span>
                </div>

                <!-- Nội dung -->
                <div class="form-group form-full">
                    <label class="form-label">Nội dung bài viết *</label>

                    <asp:TextBox
                        ID="txtNoiDung"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="10"
                        placeholder="Nhập nội dung chi tiết..." />
                </div>

                <!-- Danh mục -->
                <div class="form-group">
                    <label class="form-label">Danh mục *</label>

                    <asp:DropDownList
                        ID="ddlDanhMucBaiViet"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem Value="">
                            -- Chọn danh mục --
                        </asp:ListItem>

                        <asp:ListItem Value="Kiến thức sức khỏe">
                            Kiến thức sức khỏe
                        </asp:ListItem>

                        <asp:ListItem Value="Dinh dưỡng">
                            Dinh dưỡng
                        </asp:ListItem>

                        <asp:ListItem Value="Phòng bệnh">
                            Phòng bệnh
                        </asp:ListItem>

                        <asp:ListItem Value="Tin tức LEOCare">
                            Tin tức LEOCare
                        </asp:ListItem>

                    </asp:DropDownList>
                </div>

                <!-- Trạng thái -->
                <div class="form-group">
                    <label class="form-label">Trạng thái *</label>

                    <asp:DropDownList
                        ID="ddlTrangThaiBaiViet"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem Value="0">
                            Lưu bản nháp
                        </asp:ListItem>

                        <asp:ListItem Value="1">
                            Xuất bản
                        </asp:ListItem>

                    </asp:DropDownList>
                </div>

                <!-- Ảnh đại diện -->
                <div class="form-group form-full">
                    <label class="form-label">Ảnh đại diện</label>

                    <asp:FileUpload
                        ID="fuAnhDaiDien"
                        runat="server"
                        CssClass="form-control"
                        accept=".jpg,.jpeg,.png" />

                    <span class="form-hint">
                        Hỗ trợ JPG, JPEG, PNG.
                        Dung lượng tối đa 2 MB.
                    </span>
                </div>

            </div>

            <div class="form-actions">

                <asp:Button
                    ID="btnLuuTinTuc"
                    runat="server"
                    Text="Lưu bài viết"
                    CssClass="admin-btn btn-save"
                    OnClick="btnLuuTinTuc_Click" />

                <asp:Button
                    ID="btnHuyThem"
                    runat="server"
                    Text="Hủy"
                    CssClass="admin-btn btn-cancel"
                    CausesValidation="false"
                    OnClick="btnHuyThem_Click" />

            </div>

            <asp:Label
                ID="lblThongBaoForm"
                runat="server"
                EnableViewState="false"
                CssClass="admin-message" />

        </asp:Panel>

        
        <!-- BỘ LỌC TIN TỨC -->
        <div class="admin-card">

            <h3 class="card-title">
                <i class="fa-solid fa-magnifying-glass"></i>
                Tìm kiếm bài viết
            </h3>

            <div class="filter-bar">

                <asp:TextBox
                    ID="txtTimKiem"
                    runat="server"
                    CssClass="input-control search-input"
                    placeholder="Nhập tiêu đề bài viết..." />

                <asp:DropDownList
                    ID="ddlDanhMuc"
                    runat="server"
                    CssClass="input-control">

                    <asp:ListItem Value="">
                        Tất cả danh mục
                    </asp:ListItem>

                </asp:DropDownList>

                <asp:DropDownList
                    ID="ddlTrangThai"
                    runat="server"
                    CssClass="input-control">

                    <asp:ListItem Value="">
                        Tất cả trạng thái
                    </asp:ListItem>

                    <asp:ListItem Value="1">
                        Đã xuất bản
                    </asp:ListItem>

                    <asp:ListItem Value="0">
                        Bản nháp
                    </asp:ListItem>

                </asp:DropDownList>

                <asp:Button
                    ID="btnTimKiem"
                    runat="server"
                    Text="Tìm kiếm"
                    CssClass="admin-btn btn-search"
                    OnClick="btnTimKiem_Click" />

                <asp:Button
                    ID="btnLamMoi"
                    runat="server"
                    Text="Làm mới"
                    CssClass="admin-btn btn-reset"
                    OnClick="btnLamMoi_Click" />

            </div>

        </div>


        
        
        <asp:UpdatePanel ID="upTinTucChiTiet" runat="server"
            UpdateMode="Conditional" ChildrenAsTriggers="true">
            <ContentTemplate>
                <!-- FORM CHỈNH SỬA BÀI VIẾT -->
                <asp:Panel
                    ID="pnlSuaTinTuc"
                    runat="server"
                    Visible="false"
                    CssClass="admin-card"
                    Style="margin-bottom: 24px;">

                    <h3 class="card-title">
                        <i class="fa-solid fa-pen-to-square"></i>
                        Chỉnh sửa bài viết
                    </h3>

                    <div class="form-grid">

                        <div class="form-group">
                            <label class="form-label">Tiêu đề bài viết</label>
                            <asp:TextBox
                                ID="txtTieuDeSua"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="250" />
                        </div>

                        <div class="form-group">
                            <label class="form-label">Danh mục</label>
                            <asp:DropDownList
                                ID="ddlDanhMucSua"
                                runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="form-group">
                            <label class="form-label">Trạng thái</label>
                            <asp:DropDownList
                                ID="ddlTrangThaiSua"
                                runat="server"
                                CssClass="form-control">

                                <asp:ListItem Text="Bản nháp" Value="0" />
                                <asp:ListItem Text="Đã xuất bản" Value="1" />

                            </asp:DropDownList>
                        </div>

                        <div class="form-group">
                            <label class="form-label">Tóm tắt</label>
                            <asp:TextBox
                                ID="txtTomTatSua"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="4"
                                CssClass="form-control" />
                        </div>

                        <div class="form-group">
                            <label class="form-label">Nội dung bài viết</label>
                            <asp:TextBox
                                ID="txtNoiDungSua"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="8"
                                CssClass="form-control" />
                        </div>

                    </div>
                    <!-- ẢNH ĐẠI DIỆN BÀI VIẾT -->
                    <div style="margin-top: 20px; margin-bottom: 20px;">

                        <label class="form-label">
                            Ảnh đại diện hiện tại
                        </label>

                        <div style="margin: 12px 0;">

                            <asp:Image
                                ID="imgAnhHienTaiSua"
                                runat="server"
                                Style="width: 180px;
                                       max-width: 100%;
                                       height: 120px;
                                       object-fit: cover;
                                       border-radius: 10px;" />

                            <asp:Label
                                ID="lblKhongCoAnhSua"
                                runat="server"
                                Text="Bài viết chưa có ảnh đại diện."
                                Visible="false" />

                        </div>

                        <label class="form-label">
                            Thay ảnh đại diện
                        </label>

                        <asp:FileUpload
                            ID="fuAnhSua"
                            runat="server"
                            CssClass="form-control"
                            accept=".jpg,.jpeg,.png" />

                        <small style="display: block; margin-top: 8px; color: #64748b;">
                            Để trống nếu muốn giữ ảnh cũ. Hỗ trợ JPG, JPEG, PNG, tối đa 2 MB.
                        </small>

                    </div>
                    <div style="display: flex; gap: 10px; margin-top: 20px;">

                        <asp:Button
                            ID="btnLuuChinhSua"
                            runat="server"
                            Text="Lưu thay đổi"
                            CssClass="admin-btn btn-search"
                            CausesValidation="false"
                            OnClick="btnLuuChinhSua_Click" />

                        <asp:Button
                            ID="btnHuyChinhSua"
                            runat="server"
                            Text="Hủy"
                            CssClass="admin-btn btn-reset"
                            CausesValidation="false"
                            OnClick="btnHuyChinhSua_Click" />

                    </div>

                    <asp:Label
                        ID="lblThongBaoSua"
                        runat="server" />

                </asp:Panel>
        <!-- DANH SÁCH TIN TỨC -->
        <div class="admin-card">
            <!-- THANH THAO TÁC BÀI VIẾT ĐƯỢC CHỌN -->
            <asp:Panel
                ID="pnlThaoTacTinTuc"
                runat="server"
                Visible="false"
                Style="padding: 16px; margin-bottom: 20px;
                       background: #f0f9ff; border: 1px solid #bae6fd;
                       border-radius: 12px;">

                <div style="display: flex; align-items: center;
                            justify-content: space-between;
                            gap: 12px; flex-wrap: wrap;">

                    <div>
                        <strong>Bài viết đang chọn:</strong>
                        <asp:Label
                            ID="lblBaiVietDangChon"
                            runat="server" />
                    </div>

                    <div style="display: flex; gap: 10px;">

                        <asp:Button
                            ID="btnSuaBaiVietDaChon"
                            runat="server"
                            Text="Sửa"
                            CssClass="admin-btn btn-search"
                            CausesValidation="false"
                            OnClick="btnSuaBaiVietDaChon_Click" />

                        <asp:Button
                            ID="btnXoaBaiVietDaChon"
                            runat="server"
                            Text="Xóa"
                            CssClass="admin-btn"
                            Style="background: #dc2626; color: white;"
                            CausesValidation="false"
                            OnClick="btnXoaBaiVietDaChon_Click"
                            OnClientClick="return confirm('Bạn chắc chắn muốn xóa bài viết đã chọn?');" />

                    </div>
                </div>

            </asp:Panel>

            <h3 class="card-title">
                <i class="fa-solid fa-list"></i>
                Danh sách bài viết
            </h3>

            <div class="table-responsive">

                <asp:GridView
                    ID="gvTinTuc"
                    runat="server"
                    AutoGenerateColumns="False"
                    DataKeyNames="MaTinTuc"
                    CssClass="news-table"
                    AllowPaging="True"
                    PageSize="10"
                    EmptyDataText="Chưa có bài viết nào."
                    OnPageIndexChanging="gvTinTuc_PageIndexChanging">

                    <Columns>
                        
                        <asp:TemplateField HeaderText="Ảnh đại diện">
                            <ItemTemplate>

                                <%-- Có ảnh --%>
                                <asp:Image
                                    ID="imgTinTuc"
                                    runat="server"
                                    CssClass="news-thumbnail"
                                    ImageUrl='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("AnhDaiDien")))
                                        ? ""
                                        : ResolveUrl(Convert.ToString(Eval("AnhDaiDien"))) %>'
                                    AlternateText="Ảnh đại diện bài viết"
                                    Visible='<%# !string.IsNullOrWhiteSpace(Convert.ToString(Eval("AnhDaiDien"))) %>' />

                                <%-- Không có ảnh --%>
                                <asp:Panel
                                    ID="pnlKhongCoAnh"
                                    runat="server"
                                    CssClass="news-no-image"
                                    Visible='<%# string.IsNullOrWhiteSpace(Convert.ToString(Eval("AnhDaiDien"))) %>'>

                                    <i class="fa-regular fa-image"></i>

                                </asp:Panel>

                            </ItemTemplate>
                        </asp:TemplateField>


                        <asp:BoundField
                            DataField="MaTinTuc"
                            HeaderText="Mã" />

                        <asp:TemplateField HeaderText="Tiêu đề">
                            <ItemTemplate>
                                <asp:Label
                                    runat="server"
                                    CssClass="news-title"
                                    Text='<%#: Eval("TieuDe") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField
                            DataField="DanhMuc"
                            HeaderText="Danh mục" />

                        <asp:BoundField
                            DataField="NgayDang"
                            HeaderText="Ngày đăng"
                            DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <asp:Label
                                    runat="server"
                                    CssClass='<%# Convert.ToBoolean(Eval("TrangThai"))
                                        ? "status-badge status-published"
                                        : "status-badge status-draft" %>'
                                    Text='<%# Convert.ToBoolean(Eval("TrangThai"))
                                        ? "Đã xuất bản"
                                        : "Bản nháp" %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>

                                <%-- Nút xem chi tiết --%>
                                <asp:LinkButton
                                    ID="btnXemChiTiet"
                                    runat="server"
                                    Text="Xem"
                                    CssClass="admin-btn btn-search"
                                    CommandArgument='<%# Eval("MaTinTuc") %>'
                                    OnClick="btnXemChiTiet_Click"
                                    CausesValidation="false" />

                                <%-- Nút chỉnh sửa --%>
                                <asp:LinkButton
                                    ID="btnChonTinTuc"
                                    runat="server"
                                    Text="Chọn"
                                    CssClass="admin-btn btn-reset"
                                    CommandArgument='<%# Eval("MaTinTuc") %>'
                                    OnClick="btnChonTinTuc_Click"
                                    CausesValidation="false" />

                            </ItemTemplate>
                        </asp:TemplateField>


                    </Columns>

                    <PagerStyle CssClass="pager" />

                </asp:GridView>

            </div>

        </div>


    <!-- MODAL XEM CHI TIẾT BÀI VIẾT -->
    <asp:Panel
        ID="pnlChiTietTinTuc"
        runat="server"
        CssClass="news-detail-overlay"
        Visible="false">

        <div class="news-detail-modal"
             role="dialog"
             aria-modal="true"
             aria-labelledby="newsDetailHeading">

            <div class="news-detail-header">
                <h3 id="newsDetailHeading">
                    Chi tiết bài viết
                </h3>

                <asp:Button
                    ID="btnDongChiTiet"
                    runat="server"
                    Text="✕"
                    CssClass="news-detail-close"
                    CausesValidation="false"
                    OnClick="btnDongChiTiet_Click"
                    ToolTip="Đóng cửa sổ" />
            </div>

            <div class="news-detail-body">

                <asp:Image
                    ID="imgChiTiet"
                    runat="server"
                    CssClass="news-detail-image"
                    AlternateText="Ảnh đại diện bài viết" />

                <h2 class="news-detail-title">
                    <asp:Literal
                        ID="litTieuDeChiTiet"
                        runat="server"
                        Mode="Encode" />
                </h2>

                <div class="news-detail-meta">
                    <span>
                        <i class="fa-solid fa-folder"></i>
                        <asp:Label
                            ID="lblDanhMucChiTiet"
                            runat="server" />
                    </span>

                    <span>
                        <i class="fa-regular fa-calendar"></i>
                        <asp:Label
                            ID="lblNgayDangChiTiet"
                            runat="server" />
                    </span>

                    <span>
                        <asp:Label
                            ID="lblTrangThaiChiTiet"
                            runat="server" />
                    </span>
                </div>

                <div class="news-detail-section">
                    <h4>Tóm tắt</h4>

                    <div class="news-detail-text news-detail-summary">
                        <asp:Literal
                            ID="litTomTatChiTiet"
                            runat="server"
                            Mode="Encode" />
                    </div>
                </div>

                <div class="news-detail-section">
                    <h4>Nội dung bài viết</h4>

                    <div class="news-detail-text">
                        <asp:Literal
                            ID="litNoiDungChiTiet"
                            runat="server"
                            Mode="Encode" />
                    </div>
                </div>

            </div>
        </div>
    </asp:Panel>

            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnLuuChinhSua" />
            </Triggers>
        </asp:UpdatePanel>
    </div>

</asp:Content>
