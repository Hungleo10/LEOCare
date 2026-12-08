<%@ Page Title="Quản lý bác sĩ" Language="C#" MasterPageFile="~/Admin/SiteAdmin.Master" AutoEventWireup="true" CodeBehind="QuanLyBacSi.aspx.cs" Inherits="QLPhongKham.Admin.QuanLyBacSi" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <style>
        .management-container {
            background: #f4f7f6;
            padding: 25px;
            border-radius: 12px;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        .page-title {
            color: #2c3e50;
            font-weight: 700;
            font-size: 26px;
            margin-bottom: 20px;
            border-left: 5px solid #0d6efd;
            padding-left: 12px;
        }

        .selected-id-badge {
            display: inline-block;
            background: #e7f1ff;
            color: #0d6efd;
            padding: 8px 16px;
            border-radius: 20px;
            font-weight: 600;
            font-size: 14px;
            margin-bottom: 20px;
            box-shadow: 0 2px 5px rgba(13, 110, 253, 0.1);
        }

        .form-grid {
            display: grid;
            grid-template-columns: repeat(2, 1fr);
            gap: 20px;
            background: #ffffff;
            padding: 25px;
            border-radius: 10px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            margin-bottom: 20px;
        }

        .form-group {
            margin-bottom: 0;
        }

        .form-group-full {
            grid-column: span 2;
        }

        .form-group label {
            display: block;
            font-weight: 600;
            color: #34495e;
            margin-bottom: 8px;
            font-size: 14px;
        }

        .form-control {
            width: 100%;
            padding: 10px 14px;
            border: 1px solid #dcedc8;
            border-radius: 6px;
            background-color: #fafbfc;
            font-size: 14px;
            transition: all 0.3s ease;
            box-sizing: border-box;
        }

        .form-control:focus {
            border-color: #0d6efd;
            background-color: #fff;
            box-shadow: 0 0 0 4px rgba(13, 110, 253, 0.15);
            outline: none;
        }

        .action-buttons {
            background: #ffffff;
            padding: 20px 25px;
            border-radius: 10px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            margin-bottom: 20px;
            display: flex;
            align-items: center;
            gap: 12px;
            flex-wrap: wrap;
        }

        .btn {
            padding: 10px 20px;
            font-weight: 600;
            border-radius: 6px;
            border: none;
            cursor: pointer;
            transition: all 0.2s ease-in-out;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }

        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 4px 8px rgba(0,0,0,0.15);
        }

        .btn-add { background: #198754; color: white; }
        .btn-edit { background: #0d6efd; color: white; }
        .btn-delete { background: #dc3545; color: white; }
        .btn-reset { background: #6c757d; color: white; }
        .btn-search { background: #0dcaf0; color: #212529; }

        .message {
            font-weight: 600;
            padding: 10px 15px;
            border-radius: 6px;
            margin: 15px 0;
            display: block;
        }

        .search-container {
            background: #ffffff;
            padding: 20px 25px;
            border-radius: 10px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            display: flex;
            gap: 12px;
            align-items: center;
            margin-bottom: 20px;
        }

        .search-container .form-control {
            max-width: 350px;
        }

        .table-wrap {
            background: #ffffff;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.05);
            overflow-x: auto;
        }

        .table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
        }

        .table th {
            background: #2c3e50;
            color: white;
            padding: 14px 12px;
            font-weight: 600;
            text-align: left;
            border: none;
        }

        .table th:first-child { border-top-left-radius: 8px; }
        .table th:last-child { border-top-right-radius: 8px; }

        .table td {
            padding: 12px;
            vertical-align: middle;
            border-bottom: 1px solid #edf2f7;
            color: #4a5568;
            font-size: 14px;
        }

        .table tr:hover {
            background-color: #f8fafc;
        }

        .doctor-image {
            width: 60px;
            height: 60px;
            object-fit: cover;
            border-radius: 50%;
            border: 2px solid #e2e8f0;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }

        .preview-image {
            width: 100px;
            height: 100px;
            object-fit: cover;
            border-radius: 8px;
            border: 2px solid #cbd5e1;
            margin-top: 10px;
            box-shadow: 0 2px 6px rgba(0,0,0,0.1);
        }

        .btn-select {
            background: #0d6efd;
            color: white;
            padding: 6px 14px;
            font-size: 13px;
            font-weight: 600;
            border-radius: 20px;
            text-decoration: none;
            display: inline-block;
            transition: all 0.2s;
            box-shadow: 0 2px 4px rgba(13, 110, 253, 0.2);
        }

        .btn-select:hover {
            background: #0b5ed7;
            color: white;
            transform: scale(1.05);
        }

        .gridview-pager {
            padding: 15px;
            text-align: center;
            background: transparent;
        }
        .gridview-pager table {
            margin: 0 auto;
        }
        .gridview-pager td {
            padding: 0 4px;
            border: none;
        }
        .gridview-pager a {
            color: #0d6efd;
            text-decoration: none;
            padding: 6px 12px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            background: #fff;
            font-weight: 600;
        }
        .gridview-pager a:hover {
            background-color: #e2e8f0;
        }
        .gridview-pager span {
            background-color: #0d6efd;
            color: white;
            padding: 6px 12px;
            border: 1px solid #0d6efd;
            border-radius: 6px;
            font-weight: bold;
        }
        /* Các trường hồ sơ chuyên môn bác sĩ */
        .doctor-textarea {
            min-height: 120px;
            resize: vertical;
            line-height: 1.6;
        }

        .doctor-section-title {
            grid-column: 1 / -1;
            margin: 10px 0 0;
            padding-bottom: 12px;
            border-bottom: 1px solid #e2e8f0;
            color: #193b50;
            font-size: 18px;
            font-weight: 700;
        }

        /* Responsive cho form quản lý bác sĩ */
        @media (max-width: 768px) {
            .management-container {
                padding: 15px;
            }

            .form-grid {
                grid-template-columns: 1fr;
                padding: 18px;
                gap: 16px;
            }

            .form-group-full,
            .doctor-section-title {
                grid-column: 1 / -1;
            }

            .search-container {
                flex-wrap: wrap;
            }

            .search-container .form-control {
                max-width: none;
            }
        }
    </style>

    <!-- UpdatePanel bao bọc toàn bộ giao diện để chạy AJAX ngầm -->
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div class="management-container">

                <h2 class="page-title">Quản lý bác sĩ</h2>

                <div>
                    <asp:Label ID="lblMaBacSi"
                        runat="server"
                        Text="Mã bác sĩ: Chưa chọn"
                        CssClass="selected-id-badge" />
                </div>

                <!-- Khung nhập liệu lưới 2 cột -->
                <div class="form-grid">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Họ và tên:" />
                        <asp:TextBox ID="txtHoTen" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" Text="Ngày sinh:" />
                        <asp:TextBox ID="txtNgaySinh" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label3" runat="server" Text="Giới tính:" />
                        <asp:DropDownList ID="ddlGioiTinh" runat="server" CssClass="form-control">
                            <asp:ListItem Value="">-- Chọn giới tính --</asp:ListItem>
                            <asp:ListItem Value="Nam">Nam</asp:ListItem>
                            <asp:ListItem Value="Nữ">Nữ</asp:ListItem>
                            <asp:ListItem Value="Khác">Khác</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label4" runat="server" Text="Số điện thoại:" />
                        <asp:TextBox ID="txtSoDienThoai" runat="server" CssClass="form-control" MaxLength="15" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label5" runat="server" Text="Email:" />
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" MaxLength="100" TextMode="Email" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label6" runat="server" Text="Chuyên khoa:" />
                        <asp:DropDownList ID="ddlChuyenKhoa" runat="server" CssClass="form-control" />
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label7" runat="server" Text="Mã tài khoản (không bắt buộc):" />
                        <asp:TextBox ID="txtMaTaiKhoan" runat="server" CssClass="form-control" />
                    </div>
                    <!-- Thông tin hồ sơ chuyên môn -->
                    <h3 class="doctor-section-title">
                        Thông tin hồ sơ chuyên môn
                    </h3>

                    <!-- Học vị -->
                    <div class="form-group">
                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtHocVi"
                            Text="Học vị / Chức danh:" />

                        <asp:TextBox
                            ID="txtHocVi"
                            runat="server"
                            CssClass="form-control"
                            MaxLength="100"
                            placeholder="Ví dụ: Thạc sĩ, Bác sĩ chuyên khoa II..." />
                    </div>

                    <!-- Số năm kinh nghiệm -->
                    <div class="form-group">
                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtSoNamKinhNghiem"
                            Text="Số năm kinh nghiệm:" />

                        <asp:TextBox
                            ID="txtSoNamKinhNghiem"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Number"
                            placeholder="Ví dụ: 10" />
                    </div>

                    <!-- Giới thiệu -->
                    <div class="form-group form-group-full">
                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtGioiThieu"
                            Text="Giới thiệu bác sĩ:" />

                        <asp:TextBox
                            ID="txtGioiThieu"
                            runat="server"
                            CssClass="form-control doctor-textarea"
                            TextMode="MultiLine"
                            Rows="5"
                            placeholder="Nhập thông tin giới thiệu về bác sĩ..." />
                    </div>

                    <!-- Quá trình công tác -->
                    <div class="form-group form-group-full">
                        <asp:Label
                            runat="server"
                            AssociatedControlID="txtQuaTrinhCongTac"
                            Text="Quá trình công tác:" />

                        <asp:TextBox
                            ID="txtQuaTrinhCongTac"
                            runat="server"
                            CssClass="form-control doctor-textarea"
                            TextMode="MultiLine"
                            Rows="6"
                            placeholder="Nhập quá trình công tác và kinh nghiệm chuyên môn..." />
                    </div>

                    <div class="form-group form-group-full">
                        <asp:Label ID="Label8" runat="server" Text="Ảnh đại diện bác sĩ:" />
                        <asp:FileUpload ID="fuAnhDaiDien" runat="server" CssClass="form-control" style="padding: 6px;" />
                        <asp:Label ID="lblAnhDaiDien" runat="server" Text="Chỉ chọn ảnh JPG, JPEG, PNG hoặc WEBP; tối đa 5 MB." style="font-size: 12px; color: #64748b; margin-top: 4px; display: block;" />
                        
                        <asp:Image ID="imgAnhDaiDien" runat="server" CssClass="preview-image" AlternateText="Ảnh đại diện bác sĩ" Visible="false" />
                        <asp:HiddenField ID="hfAnhDaiDienCu" runat="server" />
                    </div>
                </div>

                <!-- Các nút thao tác -->
                <div class="action-buttons">
                    <asp:Button ID="btnThem" runat="server" Text="Thêm" CssClass="btn btn-add" OnClick="btnThem_Click" />
                    <asp:Button ID="btnCapNhat" runat="server" Text="Cập nhật" CssClass="btn btn-edit" OnClick="btnCapNhat_Click" />
                    <asp:Button ID="btnXoa" runat="server" Text="Xóa" CssClass="btn btn-delete" OnClick="btnXoa_Click" OnClientClick="return confirm('Bạn có chắc chắn muốn xóa bác sĩ này?');" />
                    <asp:Button ID="btnLamMoi" runat="server" Text="Làm mới" CssClass="btn btn-reset" CausesValidation="false" OnClick="btnLamMoi_Click" />
                </div>

                <asp:Label ID="lblThongBao" runat="server" CssClass="message" />

                <!-- Khu vực Tìm kiếm -->
                <div class="search-container">
                    <asp:TextBox ID="txtTimKiem" runat="server" CssClass="form-control" placeholder="Nhập tên hoặc SĐT bác sĩ cần tìm..."></asp:TextBox>
                    <asp:Button ID="btnTimKiem" runat="server" Text="Tìm kiếm" CssClass="btn btn-search" CausesValidation="false" OnClick="btnTimKiem_Click" />
                    <asp:Button ID="btnTatCa" runat="server" Text="Tất cả" CssClass="btn btn-reset" CausesValidation="false" OnClick="btnTatCa_Click" />
                </div>

                <!-- Bảng hiển thị danh sách -->
                <div class="table-wrap">
                    <asp:GridView ID="gvBacSi"
                        runat="server"
                        AutoGenerateColumns="False"
                        DataKeyNames="MaBacSi"
                        CssClass="table"
                        AllowPaging="True"
                        PageSize="5"
                        OnPageIndexChanging="gvBacSi_PageIndexChanging"
                        OnSelectedIndexChanged="gvBacSi_SelectedIndexChanged">

                        <Columns>
                            <asp:BoundField DataField="MaBacSi" HeaderText="Mã bác sĩ" />
                            <asp:BoundField DataField="HoTen" HeaderText="Họ và tên" />
                            
                            <asp:TemplateField HeaderText="Ảnh đại diện">
                                <ItemTemplate>
                                    <asp:Image ID="imgBacSi"
                                        runat="server"
                                        CssClass="doctor-image"
                                        ImageUrl='<%# LayDuongDanAnh(Convert.ToString(Eval("AnhDaiDien"))) %>'
                                        Visible="true"
                                        AlternateText="Ảnh bác sĩ" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="NgaySinh" HeaderText="Ngày sinh" DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False" />
                            <asp:BoundField DataField="GioiTinh" HeaderText="Giới tính" />
                            <asp:BoundField DataField="SoDienThoai" HeaderText="Số điện thoại" />
                            <asp:BoundField DataField="Email" HeaderText="Email" />
                            <asp:BoundField DataField="MaChuyenKhoa" HeaderText="Mã chuyên khoa" />

                            <asp:TemplateField HeaderText="Thao tác">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnSelect"
                                        runat="server"
                                        CommandName="Select"
                                        CssClass="btn-select"
                                        Text="Chọn" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <PagerStyle CssClass="gridview-pager" />
                    </asp:GridView>
                </div>

            </div>
        </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnThem" />
            <asp:PostBackTrigger ControlID="btnCapNhat" />
        </Triggers>
    </asp:UpdatePanel>

</asp:Content>