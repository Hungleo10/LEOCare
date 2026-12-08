<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyThuoc.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyThuoc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        


        .thuoc-container {
            padding: 28px;
            background: #f4f7fb;
            min-height: 100vh;
            color: #263445;
            font-family: 'Segoe UI', Arial, sans-serif;
            box-sizing: border-box;
        }

        /* TIÊU ĐỀ */

        .thuoc-title {
            font-size: 27px;
            font-weight: 700;
            color: #183b65;
            margin-bottom: 25px;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .thuoc-title::after {
            content: "";
            height: 3px;
            width: 55px;
            background: #2695df;
            border-radius: 10px;
            margin-left: 5px;
        }

        /* CARD */

        .thuoc-card {
            background: #ffffff;
            padding: 26px;
            border-radius: 14px;
            margin-bottom: 24px;
            border: 1px solid #e8eef5;
            box-shadow: 0 4px 18px rgba(31, 61, 94, 0.06);
            transition: box-shadow 0.25s ease;
        }

        .thuoc-card:hover {
            box-shadow: 0 7px 22px rgba(31, 61, 94, 0.09);
        }

        .thuoc-card h3 {
            font-size: 19px;
            font-weight: 700;
            color: #24476d;
            margin: 0 0 22px;
            padding-bottom: 14px;
            border-bottom: 1px solid #edf1f6;
        }

        /* FORM */

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 20px 24px;
        }

        .form-group {
            min-width: 0;
        }

        .form-group label {
            display: block;
            font-size: 14px;
            font-weight: 600;
            color: #40536b;
            margin-bottom: 9px;
        }

        .form-control {
            width: 100%;
            padding: 12px 14px;
            border: 1px solid #dce4ed;
            border-radius: 8px;
            background: #fbfcfe;
            color: #263445;
            font-size: 14px;
            font-family: inherit;
            box-sizing: border-box;
            outline: none;
            transition: all 0.2s ease;
        }

        .form-control:hover {
            border-color: #a9c8e8;
        }

        .form-control:focus {
            border-color: #268bd2;
            background: #ffffff;
            box-shadow: 0 0 0 3px rgba(38, 139, 210, 0.12);
        }

        .form-control::placeholder {
            color: #a1adba;
        }

        textarea.form-control {
            resize: vertical;
            min-height: 95px;
        }

        .form-group.full {
            grid-column: 1 / -1;
        }

        /* BUTTON */

        .btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 7px;
            padding: 11px 19px;
            border: none;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            font-family: inherit;
            cursor: pointer;
            margin-top: 20px;
            margin-right: 8px;
            transition: all 0.2s ease;
        }

        .btn-primary {
            background: linear-gradient(135deg, #248bd2, #1769b0);
            color: #ffffff;
            box-shadow: 0 3px 8px rgba(30, 119, 190, 0.18);
        }

        .btn-primary:hover {
            background: linear-gradient(135deg, #197bc2, #125b9d);
            transform: translateY(-1px);
            box-shadow: 0 5px 12px rgba(30, 119, 190, 0.25);
        }

        .btn-secondary {
            background: #edf2f7;
            color: #52657a;
        }

        .btn-secondary:hover {
            background: #dfe8f1;
            color: #263f5b;
        }

        .btn-danger {
            background: #fff0f0;
            color: #d64545;
        }

        .btn-danger:hover {
            background: #ffe0e0;
        }

        /* SEARCH */

        .search-box {
            display: flex;
            align-items: center;
            flex-wrap: wrap;
            gap: 10px;
            margin-bottom: 20px;
        }

        .search-box .form-control {
            max-width: 390px;
            flex: 1;
            min-width: 200px;
        }

        .search-box .btn {
            margin: 0;
        }

        /* TABLE */

        .table-wrapper {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #e8edf3;
            border-radius: 10px;
        }

        .thuoc-table {
            width: 100%;
            min-width: 850px;
            border-collapse: separate;
            border-spacing: 0;
            background: #ffffff;
        }

        .thuoc-table th {
            background: #edf5fc;
            color: #244b70;
            padding: 16px 13px;
            font-size: 13px;
            font-weight: 700;
            text-align: center;
            white-space: nowrap;
            border-bottom: 1px solid #dce8f3;
        }

        .thuoc-table td {
            padding: 14px 13px;
            font-size: 13px;
            color: #526276;
            text-align: center;
            border-bottom: 1px solid #edf1f5;
            line-height: 1.5;
        }

        .thuoc-table tr:last-child td {
            border-bottom: none;
        }

        .thuoc-table tr:hover td {
            background: #f6faff;
        }

        /* ACTION LINKS */

        .btn-edit,
        .btn-delete {
            display: inline-block;
            padding: 6px 11px;
            border-radius: 6px;
            font-size: 12px;
            font-weight: 600;
            text-decoration: none;
            transition: all 0.2s ease;
        }

        .btn-edit {
            color: #1976c9;
            background: #eaf4ff;
            margin-right: 5px;
        }

        .btn-edit:hover {
            color: #ffffff;
            background: #1976c9;
        }

        .btn-delete {
            color: #d64242;
            background: #fff0f0;
        }

        .btn-delete:hover {
            color: #ffffff;
            background: #d64242;
        }

        /* PAGINATION */

        .thuoc-pager {
            padding: 17px 10px;
            text-align: center;
            background: #ffffff;
        }

        .thuoc-pager a,
        .thuoc-pager span {
            display: inline-block;
            min-width: 32px;
            padding: 8px 11px;
            margin: 2px;
            border-radius: 6px;
            font-size: 13px;
            text-decoration: none;
        }

        .thuoc-pager a {
            color: #247fc0;
            background: #edf5fc;
        }

        .thuoc-pager a:hover {
            background: #247fc0;
            color: #ffffff;
        }

        .thuoc-pager span {
            background: #247fc0;
            color: #ffffff;
            font-weight: 700;
        }

        /* NOTIFICATION */

        .message {
            display: block;
            padding: 12px 16px;
            margin-bottom: 18px;
            border-radius: 8px;
            font-size: 14px;
            font-weight: 600;
            color: #27649b;
            background: #eaf5ff;
            border-left: 4px solid #268bd2;
        }

        /* RESPONSIVE */

        @media (max-width: 768px) {
            .thuoc-container {
                padding: 15px;
            }

            .thuoc-title {
                font-size: 22px;
            }

            .thuoc-card {
                padding: 18px;
            }

            .form-grid {
                grid-template-columns: 1fr;
                gap: 16px;
            }

            .form-group.full {
                grid-column: auto;
            }

            .search-box {
                align-items: stretch;
            }

            .search-box .form-control {
                max-width: none;
                flex-basis: 100%;
            }
        }

        @media (max-width: 480px) {
            .thuoc-container {
                padding: 10px;
            }

            .thuoc-card {
                padding: 15px;
            }

            .btn {
                padding: 10px 13px;
                font-size: 13px;
            }
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="thuoc-container">

        <div class="thuoc-title">💊 Quản lý thuốc</div>

        <asp:UpdatePanel ID="upThuoc" runat="server">
            <ContentTemplate>

                <asp:Label ID="lblThongBao" runat="server"
                    CssClass="message"></asp:Label>

                <!-- FORM THUOC -->
                <div class="thuoc-card">
                    <h3>Thông tin thuốc</h3>

                    <div class="form-grid">

                        <div class="form-group">
                            <label>Tên thuốc</label>
                            <asp:TextBox ID="txtTenThuoc" runat="server"
                                CssClass="form-control" MaxLength="200"></asp:TextBox>
                        </div>

                        <div class="form-group">
                            <label>Đơn vị tính</label>
                            <asp:TextBox ID="txtDonViTinh" runat="server"
                                CssClass="form-control" MaxLength="50"></asp:TextBox>
                        </div>

                        <div class="form-group">
                            <label>Giá thuốc</label>
                            <asp:TextBox ID="txtGia" runat="server"
                                CssClass="form-control" TextMode="Number" step="any"></asp:TextBox>
                        </div>

                        <div class="form-group">
                            <label>Số lượng tồn</label>
                            <asp:TextBox ID="txtSoLuongTon" runat="server"
                                CssClass="form-control" TextMode="Number" min="0"></asp:TextBox>
                            <small>Khi sửa thuốc, dùng “Lưu tồn kiểm kê” để cập nhật số tồn.</small>
                        </div>

                        <div class="form-group full">
                            <label>Mô tả</label>
                            <asp:TextBox ID="txtMoTa" runat="server"
                                CssClass="form-control" TextMode="MultiLine"
                                Rows="3" MaxLength="500"></asp:TextBox>
                        </div>

                    </div>

                    <asp:Button ID="btnThem" runat="server"
                        Text="Thêm thuốc"
                        CssClass="btn btn-primary"
                        OnClick="btnThem_Click" />

                    <asp:Button ID="btnCapNhat" runat="server"
                        Text="Lưu thông tin thuốc"
                        CssClass="btn btn-primary"
                        formnovalidate="formnovalidate"
                        Visible="false"
                        OnClick="btnCapNhat_Click" />

                    <asp:Button ID="btnKiemKeTonKho" runat="server"
                        Text="Lưu tồn kiểm kê"
                        CssClass="btn btn-secondary"
                        formnovalidate="formnovalidate"
                        Visible="false"
                        OnClick="btnKiemKeTonKho_Click" />

                    <asp:Button ID="btnLamMoiForm" runat="server"
                        Text="Làm mới"
                        CssClass="btn btn-secondary"
                        OnClick="btnLamMoiForm_Click" />

                </div>

                <!-- DANH SACH THUOC -->
                <div class="thuoc-card">

                    <h3>Danh sách thuốc</h3>

                    <div class="search-box">

                        <asp:TextBox ID="txtTimKiem" runat="server"
                            CssClass="form-control"
                            placeholder="Nhập tên thuốc hoặc đơn vị tính...">
                        </asp:TextBox>

                        <asp:Button ID="btnTimKiem" runat="server"
                            Text="Tìm kiếm"
                            CssClass="btn btn-primary"
                            OnClick="btnTimKiem_Click" />

                        <asp:Button ID="btnTaiLai" runat="server"
                            Text="Tải lại"
                            CssClass="btn btn-secondary"
                            OnClick="btnTaiLai_Click" />

                    </div>

                    <div class="table-wrapper">

                        <asp:GridView ID="gvThuoc" runat="server"
                            AutoGenerateColumns="False"
                            DataKeyNames="MaThuoc"
                            CssClass="thuoc-table"
                            GridLines="None"
                            EmptyDataText="Chưa có thuốc nào."
                            AllowPaging="True"
                            PageSize="10"
                            PagerStyle-CssClass="thuoc-pager"
                            OnRowCommand="gvThuoc_RowCommand"
                            OnPageIndexChanging="gvThuoc_PageIndexChanging">

                            <Columns>

                                <asp:BoundField DataField="MaThuoc"
                                    HeaderText="Mã thuốc" />

                                <asp:BoundField DataField="TenThuoc"
                                    HeaderText="Tên thuốc" />

                                <asp:BoundField DataField="DonViTinh"
                                    HeaderText="Đơn vị tính" />

                                <asp:BoundField DataField="Gia"
                                    HeaderText="Giá"
                                    DataFormatString="{0:N0}" />

                                <asp:BoundField DataField="SoLuongTon"
                                    HeaderText="Tồn kho" />

                                <asp:BoundField DataField="MoTa"
                                    HeaderText="Mô tả" />

                                <asp:TemplateField HeaderText="Thao tác">
                                    <ItemTemplate>

                                        <asp:LinkButton ID="btnSua" runat="server"
                                            Text="Sửa"
                                            CommandName="SuaThuoc"
                                            CommandArgument='<%# Eval("MaThuoc") %>'
                                            CssClass="btn-edit" />

                                        <asp:LinkButton ID="btnXoa" runat="server"
                                            Text="Xóa"
                                            CommandName="XoaThuoc"
                                            CommandArgument='<%# Eval("MaThuoc") %>'
                                            CssClass="btn-delete"
                                            OnClientClick="return confirm('Bạn có chắc chắn muốn xóa thuốc này không?');" />

                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>

                        </asp:GridView>

                    </div>
                </div>

            </ContentTemplate>
        </asp:UpdatePanel>

    </div>
</asp:Content>
