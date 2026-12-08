<%@ Page Title="Quản lý chuyên khoa" Language="C#" MasterPageFile="~/Admin/SiteAdmin.master" AutoEventWireup="true" CodeBehind="QuanLyChuyenKhoa.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyChuyenKhoa" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />

    <style>
        .page-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 20px;
        }

        .page-title {
            margin: 0;
            color: #1e293b;
            font-size: 24px;
            font-weight: 700;
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .page-title i {
            color: #3b82f6;
        }

        .card {
            background: #ffffff;
            border-radius: 10px;
            box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.05), 0 2px 4px -1px rgba(0, 0, 0, 0.03);
            padding: 24px;
            margin-bottom: 25px;
            border: 1px solid #e2e8f0;
        }

        .card-title {
            font-size: 16px;
            font-weight: 600;
            color: #475569;
            margin-top: 0;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 1px solid #f1f5f9;
        }

        .form-group {
            margin-bottom: 18px;
        }

        .form-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: 600;
            color: #334155;
            font-size: 14px;
        }

        .form-control {
            width: 100%;
            box-sizing: border-box;
            padding: 10px 14px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            font-size: 14px;
            transition: all 0.2s;
            background-color: #f8fafc;
        }

        .form-control:focus {
            outline: none;
            border-color: #3b82f6;
            background-color: #fff;
            box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.15);
        }

        .id-badge {
            display: inline-block;
            background: #eff6ff;
            color: #1d4ed8;
            padding: 6px 12px;
            border-radius: 6px;
            font-weight: 600;
            font-size: 14px;
            border: 1px solid #bfdbfe;
        }

        .btn-action-group {
            display: flex;
            flex-wrap: wrap;
            gap: 10px;
            margin-top: 20px;
        }

        .btn {
            padding: 10px 18px;
            border: none;
            border-radius: 6px;
            color: white;
            cursor: pointer;
            font-weight: 600;
            font-size: 14px;
            display: inline-flex;
            align-items: center;
            gap: 8px;
            transition: all 0.2s;
            box-shadow: 0 1px 2px rgba(0, 0, 0, 0.05);
        }

        .btn:hover {
            transform: translateY(-1px);
            opacity: 0.95;
        }

        .btn-add { background: #10b981; }
        .btn-update { background: #3b82f6; }
        .btn-delete { background: #ef4444; }
        .btn-clear { background: #64748b; }
        .btn-search { background: #3b82f6; }

        .message {
            display: block;
            margin: 15px 0;
            padding: 10px 14px;
            border-radius: 6px;
            font-size: 14px;
            font-weight: 500;
        }

        /* Thanh tìm kiếm */
        .search-box {
            display: flex;
            gap: 10px;
            margin-bottom: 20px;
        }

        .search-box .form-control {
            max-width: 350px;
        }

        /* Bảng dữ liệu */
        .table-responsive {
            overflow-x: auto;
        }

        .table {
            width: 100%;
            border-collapse: collapse;
            background: white;
            font-size: 14px;
            text-align: left;
        }

        .table th, .table td {
            padding: 12px 16px;
            border-bottom: 1px solid #f1f5f9;
        }

        .table th {
            background: #f8fafc;
            color: #334155;
            font-weight: 700;
            border-bottom: 2px solid #e2e8f0;
        }

        .table tr:hover td {
            background-color: #f8fafc;
        }

        .table a {
            color: #3b82f6;
            text-decoration: none;
            font-weight: 600;
            padding: 6px 12px;
            background: #eff6ff;
            border-radius: 4px;
            transition: background 0.2s;
        }

        .table a:hover {
            background: #dbeafe;
        }

        /* Phân trang GridView chuẩn hiện đại */
        .pagination-ys {
            background: transparent !important;
            border: none !important;
        }

        .pagination-ys tr {
            background: transparent !important;
            border: none !important;
        }

        .pagination-ys td {
            border: none !important;
            padding: 4px !important;
            background: transparent !important;
        }

        .pagination-ys table {
            border: none !important;
            box-shadow: none !important;
            margin: 0;
        }

        .pagination-ys a, .pagination-ys span {
            display: inline-block;
            padding: 6px 12px;
            text-decoration: none;
            color: #3b82f6;
            background-color: #fff;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            font-weight: 600;
            font-size: 13px;
            transition: all 0.2s;
        }

        .pagination-ys span {
            color: #fff;
            background-color: #3b82f6;
            border-color: #3b82f6;
        }

        .pagination-ys a:hover {
            color: #1d4ed8;
            background-color: #f1f5f9;
            border-color: #94a3b8;
        }
    </style>

    <div class="page-header">
        <h2 class="page-title">
            <i class="fa-solid fa-stethoscope"></i> Quản lý chuyên khoa
        </h2>
    </div>

    <!-- Khung Form Nhập Liệu -->
    <div class="card">
        <div class="card-title">Thông tin chuyên khoa</div>

        <div class="form-group">
            <asp:Label ID="lblMaChuyenKhoa"
                runat="server"
                Text="Mã chuyên khoa: Chưa chọn"
                CssClass="id-badge" />
        </div>

        <div class="form-group">
            <asp:Label ID="Label1"
                runat="server"
                Text="Tên chuyên khoa:" />

            <asp:TextBox ID="txtTenChuyenKhoa"
                runat="server"
                CssClass="form-control"
                MaxLength="100"
                placeholder="Nhập tên chuyên khoa (VD: Nội tổng quát)..." />
        </div>

        <div class="form-group">
            <asp:Label ID="Label2"
                runat="server"
                Text="Mô tả:" />

            <asp:TextBox ID="txtMoTa"
                runat="server"
                CssClass="form-control"
                TextMode="MultiLine"
                Rows="3"
                placeholder="Nhập mô tả chi tiết về chuyên khoa..." />
        </div>

        <div class="btn-action-group">
            <asp:Button ID="btnThem"
                runat="server"
                Text="Thêm mới"
                CssClass="btn btn-add"
                OnClick="btnThem_Click" />

            <asp:Button ID="btnCapNhat"
                runat="server"
                Text="Cập nhật"
                CssClass="btn btn-update"
                OnClick="btnCapNhat_Click" />

            <asp:Button ID="btnXoa"
                runat="server"
                Text="Xóa"
                CssClass="btn btn-delete"
                OnClick="btnXoa_Click"
                OnClientClick="return confirm('Bạn có chắc chắn muốn xóa chuyên khoa này?');" />

            <asp:Button ID="btnLamMoi"
                runat="server"
                Text="Làm mới"
                CssClass="btn btn-clear"
                OnClick="btnLamMoi_Click"
                CausesValidation="false" />
        </div>

        <asp:Label ID="lblThongBao"
            runat="server"
            CssClass="message" />
    </div>

    <!-- Khung Danh Sách kèm Tìm kiếm -->
    <div class="card">
        <div class="card-title">Danh sách chuyên khoa</div>

        <!-- Ô tìm kiếm -->
        <div class="search-box">
            <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control" placeholder="Nhập tên chuyên khoa cần tìm..." />
            <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm" CssClass="btn btn-search" OnClick="btnTimKiem_Click" CausesValidation="false" />
            <asp:Button ID="btnResetTimKiem" runat="server" Text="Tất cả" CssClass="btn btn-clear" OnClick="btnResetTimKiem_Click" CausesValidation="false" />
        </div>

        <div class="table-responsive">
            <asp:GridView ID="gvChuyenKhoa"
                runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="MaChuyenKhoa"
                CssClass="table"
                EmptyDataText="Không tìm thấy chuyên khoa nào phù hợp."
                AllowPaging="True"
                PageSize="5"
                OnPageIndexChanging="gvChuyenKhoa_PageIndexChanging"
                OnSelectedIndexChanged="gvChuyenKhoa_SelectedIndexChanged">

                <Columns>
                    <asp:BoundField DataField="MaChuyenKhoa" HeaderText="Mã CK" />
                    <asp:BoundField DataField="TenChuyenKhoa" HeaderText="Tên chuyên khoa" />
                    <asp:BoundField DataField="MoTa" HeaderText="Mô tả" />
                    <asp:CommandField ShowSelectButton="True" SelectText="Chọn" />
                </Columns>

                <PagerStyle CssClass="pagination-ys" HorizontalAlign="Right" />
            </asp:GridView>
        </div>
    </div>

</asp:Content>