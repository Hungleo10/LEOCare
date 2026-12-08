<%@ Page Title="Kê đơn thuốc" Language="C#" MasterPageFile="~/BacSi/BacSi.master" AutoEventWireup="true" CodeBehind="KeDonThuoc.aspx.cs" Inherits="QLPhongKham.BacSi.KeDonThuoc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .rx-page { max-width:1400px; margin:0 auto; }
        .rx-heading { display:flex; justify-content:space-between; align-items:center; gap:16px; margin-bottom:25px; flex-wrap:wrap; }
        .rx-heading h2 { margin:0 0 8px; color:#17354d; font-size:26px; }
        .rx-heading p { margin:0; color:#788b9d; font-size:14px; }
        .rx-heading-icon { width:54px; height:54px; border-radius:15px; background:#e0f7f1; color:#159b83; display:flex; align-items:center; justify-content:center; font-size:24px; }
        .rx-stats { display:grid; grid-template-columns:repeat(3,minmax(0,1fr)); gap:18px; margin-bottom:25px; }
        .rx-stat,.rx-card { background:#fff; border:1px solid #e7edf3; border-radius:16px; box-shadow:0 5px 20px rgba(16,45,70,.04); }
        .rx-stat { padding:22px; }
        .rx-stat-label { color:#7a8b9c; font-size:13px; margin-bottom:10px; }
        .rx-stat-value { font-size:30px; font-weight:700; color:#183b54; }
        .rx-stat:nth-child(2) .rx-stat-value { color:#159b83; }
        .rx-stat:nth-child(3) .rx-stat-value { color:#d49a30; }
        .rx-card { overflow:hidden; margin-bottom:24px; }
        .rx-card-header { padding:20px 24px; border-bottom:1px solid #edf1f5; display:flex; justify-content:space-between; align-items:center; gap:12px; flex-wrap:wrap; }
        .rx-card-header h3 { margin:0; font-size:17px; color:#193b53; }
        .rx-card-body { padding:24px; }
        .rx-grid { display:grid; grid-template-columns:repeat(2,minmax(0,1fr)); gap:20px; }
        .rx-field { margin-bottom:18px; }
        .rx-field label { display:block; margin-bottom:8px; font-weight:600; font-size:13px; color:#344c60; }
        .rx-input { box-sizing:border-box; width:100%; padding:12px 14px; border:1px solid #dce5ed; border-radius:10px; background:#fff; color:#263e51; font:inherit; font-size:14px; }
        .rx-input:focus { outline:none; border-color:#24b69d; box-shadow:0 0 0 3px rgba(36,182,157,.12); }
        textarea.rx-input { min-height:105px; resize:vertical; }
        .rx-button { display:inline-flex; align-items:center; justify-content:center; gap:8px; border:0; border-radius:10px; padding:12px 18px; background:#159b83; color:#fff; font-weight:600; font-size:14px; cursor:pointer; text-decoration:none; }
        .rx-button:hover { background:#117e6c; }
        .rx-button-secondary { background:#edf5f8; color:#28546c; }
        .rx-button-secondary:hover { background:#dcecf2; }
        .rx-button:disabled,.rx-button[disabled] { opacity:.55; cursor:not-allowed; }
        .rx-table-wrap { width:100%; overflow-x:auto; }
        .rx-table { width:100%; border-collapse:collapse; min-width:650px; }
        .rx-table th { background:#f5f8fb; padding:14px; text-align:left; font-size:12px; color:#64798c; }
        .rx-table td { padding:15px 14px; border-bottom:1px solid #edf1f5; font-size:13px; color:#344b5e; }
        .rx-empty { padding:35px 15px; text-align:center; color:#8a9aab; font-size:14px; }
        .rx-empty i { display:block; font-size:30px; margin-bottom:12px; color:#a8c3ce; }
        .rx-actions { display:flex; justify-content:flex-end; gap:10px; flex-wrap:wrap; }
        .rx-note { padding:13px 16px; border-radius:10px; background:#f2f8fb; color:#557185; font-size:13px; margin-bottom:18px; }
        .rx-selected { padding:14px 18px; background:#e9f8f4; color:#137c6b; font-weight:600; border-radius:10px; margin-bottom:18px; }
        .rx-review { background:#f7fafc; border:1px solid #e7edf3; border-radius:12px; padding:18px; margin-bottom:18px; color:#344c60; }
        .rx-review h4 { margin:0 0 10px; color:#193b53; }
        .rx-review p { margin:7px 0; font-size:14px; }
        /* AJAX Loading */
        .rx-loading-overlay {
            position: fixed;
            inset: 0;
            z-index: 99999;
            background: rgba(20, 45, 60, 0.15);
            backdrop-filter: blur(2px);
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .rx-loading-box {
            background: #fff;
            padding: 28px 40px;
            border-radius: 16px;
            text-align: center;
            box-shadow: 0 10px 40px rgba(0, 0, 0, 0.1);
            max-width: 90%;
            box-sizing: border-box;
        }

        .rx-spinner {
            width: 42px;
            height: 42px;
            border: 4px solid #e0f2ed;
            border-top-color: #159b83;
            border-radius: 50%;
            margin: 0 auto 16px;
            animation: rxSpin 0.8s linear infinite;
        }

        .rx-loading-box h4 {
            margin: 0 0 8px;
            color: #193b53;
            font-size: 16px;
        }

        .rx-loading-box p {
            margin: 0;
            color: #788b9d;
            font-size: 13px;
        }

        @keyframes rxSpin {
            to {
                transform: rotate(360deg);
            }
        }
        @media(max-width:900px) { .rx-stats { grid-template-columns:repeat(2,minmax(0,1fr)); } .rx-grid { grid-template-columns:1fr; } }
        @media(max-width:600px) {
            .rx-heading h2 {
                font-size: 21px;
            }

            .rx-stats {
                grid-template-columns: 1fr;
                gap: 12px;
            }

            .rx-stat {
                padding: 17px;
            }

            .rx-card-header, .rx-card-body {
                padding: 17px;
            }

            .rx-actions {
                justify-content: stretch;
            }

                .rx-actions .rx-button {
                    width: 100%;
                }
        }
    .rx-danger { background:#fce8e8; color:#b52e3b; }
        .rx-danger:hover { background:#f8d5d5; }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel
        ID="upKeDonThuoc"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>
    <div class="rx-page">
        <div class="rx-heading">
            <div><h2>Kê đơn thuốc</h2><p>Quản lý đơn thuốc và thuốc điều trị cho bệnh nhân</p></div>
            <div class="rx-heading-icon"><i class="fa-solid fa-prescription-bottle-medical"></i></div>
        </div>

        
        <div class="rx-stats">
            <div class="rx-stat"><div class="rx-stat-label">Tổng đơn thuốc</div><div class="rx-stat-value"><asp:Label ID="lblTongDon" runat="server" Text="0" /></div></div>
            <div class="rx-stat"><div class="rx-stat-label">Đơn đã kê</div><div class="rx-stat-value"><asp:Label ID="lblDaKe" runat="server" Text="0" /></div></div>
            <div class="rx-stat"><div class="rx-stat-label">Phiếu khám chờ kê đơn</div><div class="rx-stat-value"><asp:Label ID="lblChoKe" runat="server" Text="0" /></div></div>
        </div>

        <!-- Dùng chung cho cả ba View, tránh mất thông báo khi đổi View -->
        <asp:HiddenField ID="hfMaDonThuoc" runat="server" />
        <asp:Label ID="lblThongBao" runat="server" EnableViewState="false" Visible="false"
            Style="display:block;margin-bottom:12px;" />

        <div class="rx-card">
            <div class="rx-card-header">
                <h3><i class="fa-solid fa-list-check"></i> <asp:Label ID="lblTieuDe" runat="server" Text="Kê đơn mới" /></h3>
            </div>
            <div class="rx-card-body">
                <asp:MultiView ID="mvKeDonThuoc" runat="server" ActiveViewIndex="0">
                    <!-- BƯỚC 1: TẠO ĐƠN -->
                    <asp:View ID="viewTaoDon" runat="server">
                        <div class="rx-note">Chọn bệnh nhân đã khám xong để bắt đầu kê đơn.</div>
                        <div class="rx-field">
                            <label>Chọn bệnh nhân</label>
                            <asp:DropDownList ID="ddlPhieuKham" runat="server" CssClass="rx-input">
                                <asp:ListItem Text="-- Chọn phiếu khám chưa kê đơn --" Value="" />
                            </asp:DropDownList>
                        </div>
                        <div class="rx-field">
                            <label>Ghi chú đơn thuốc</label>
                            <asp:TextBox ID="txtGhiChu" runat="server" CssClass="rx-input"
                                TextMode="MultiLine" MaxLength="500" placeholder="Nhập ghi chú nếu cần..." />
                        </div>
                        <div class="rx-actions">
                            
                            <asp:Button
                                ID="btnTaoDon"
                                runat="server"
                                Text="Bắt đầu kê đơn"
                                CssClass="rx-button"
                                OnClick="btnTaoDon_Click"
                                CausesValidation="false" />

                        </div>
                    </asp:View>

                    <!-- BƯỚC 2: KÊ THUỐC -->
                    <asp:View ID="viewKeThuoc" runat="server">
                        <asp:Panel ID="pnlDonDangChon" runat="server" Visible="false" CssClass="rx-selected">
                            <i class="fa-solid fa-file-prescription"></i>
                            Thông tin kê đơn: <asp:Label ID="lblMaDonDangChon" runat="server" />
                        <div style="margin-top:8px"><asp:Label ID="lblSoThuoc" runat="server" /></div></asp:Panel>
                        <div class="rx-grid">
                            <div class="rx-field">
                                <label>Thuốc</label>
                                <asp:DropDownList ID="ddlThuoc" runat="server" CssClass="rx-input">
                                    <asp:ListItem Text="-- Chọn thuốc --" Value="" />
                                </asp:DropDownList>
                            </div>
                            <div class="rx-field">
                                <label>Số lượng</label>
                                <asp:TextBox ID="txtSoLuong" runat="server" CssClass="rx-input"
                                    TextMode="Number" placeholder="Nhập số lượng" />
                            </div>
                        </div>
                        <div class="rx-field">
                            <label>Cách dùng</label>
                            <asp:TextBox ID="txtCachDung" runat="server" CssClass="rx-input"
                                TextMode="MultiLine" MaxLength="1000" placeholder="Nhập hướng dẫn sử dụng thuốc..." />
                        </div>
                        <div class="rx-actions">
                            
                            <asp:Button
                                ID="btnThemThuoc"
                                runat="server"
                                Text="Thêm thuốc vào đơn"
                                CssClass="rx-button"
                                OnClick="btnThemThuoc_Click"
                                CausesValidation="false"
                                Enabled="true" />

                            <asp:Button ID="btnHuySua" runat="server" Text="Hủy sửa dòng" CssClass="rx-button rx-button-secondary" OnClick="btnHuySua_Click" CausesValidation="false" Visible="false" />
                            <asp:Button
                                ID="btnDenKiemTra"
                                runat="server"
                                Text="Kiểm tra và hoàn tất"
                                CssClass="rx-button rx-button-secondary"
                                OnClick="btnDenKiemTra_Click"
                                CausesValidation="false"
                                Enabled="false" />
                        </div>
                        
                    </asp:View>

                    <!-- BƯỚC 3: KIỂM TRA VÀ HOÀN TẤT -->
                    
                    <asp:View ID="viewHoanTat" runat="server">

                        <div id="pnlHuongDan" runat="server" class="rx-note">
                            Kiểm tra lại thông tin đơn và danh sách thuốc
                            trước khi xác nhận.
                        </div>

                        <div class="rx-review">
                            <h4>
                                <i class="fa-solid fa-file-medical"></i>
                                Thông tin đơn thuốc
                            </h4>

                            <p>
                                <strong>Mã đơn thuốc:</strong>
                                <asp:Label ID="lblReviewMaDon" runat="server" />
                            </p>
                            <p>
                                <strong>Tên bệnh nhân:</strong>
                                <asp:Label ID="lblReviewTenBenhNhan"
                                    runat="server"
                                    Style="color:#159b83;font-weight:600;" />
                            </p>
                            <p>
                                <strong>Mã phiếu khám:</strong>
                                <asp:Label ID="lblReviewMaPhieu" runat="server" />
                            </p>

                            <p>
                                <strong>Ngày kê đơn:</strong>
                                <asp:Label ID="lblReviewNgayKe" runat="server" />
                            </p>

                            <p>
                                <strong>Ghi chú:</strong>
                                <asp:Label ID="lblReviewGhiChu" runat="server" />
                            </p>

                            <p>
                                <strong>Trạng thái:</strong>
                                <asp:Label ID="lblReviewTrangThai" runat="server" />
                            </p>
                        </div>

                        <div class="rx-review">
                            <h4>
                                <i class="fa-solid fa-pills"></i>
                                Danh sách thuốc đã kê
                            </h4>

                            <div class="rx-table-wrap">

                                <asp:GridView
                                    ID="gvChiTietDonThuoc" OnRowCommand="gvChiTietDonThuoc_RowCommand"
                                    runat="server"
                                    AutoGenerateColumns="false"
                                    CssClass="rx-table"
                                    GridLines="None"
                                    DataKeyNames="MaChiTiet"
                                    ShowHeaderWhenEmpty="true"
                                    EmptyDataText="Chưa có thuốc nào trong đơn.">

                                    <Columns>

                                        <asp:BoundField
                                            DataField="TenThuoc"
                                            HeaderText="Thuốc" />

                                        <asp:BoundField
                                            DataField="DonViTinh"
                                            HeaderText="Đơn vị" />

                                        <asp:BoundField
                                            DataField="SoLuong"
                                            HeaderText="Số lượng" />

                                        <asp:BoundField
                                            DataField="CachDung"
                                            HeaderText="Cách dùng" />

                                    <asp:TemplateField HeaderText="Thao tác" Visible="false">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnSuaDong" runat="server" Text="Sửa" CssClass="rx-button rx-button-secondary" CommandName="SuaThuoc" CommandArgument='<%# Eval("MaChiTiet") %>' CausesValidation="false" />
                                                <asp:LinkButton ID="btnXoaDong" runat="server" Text="Xóa" CssClass="rx-button rx-danger" CommandName="XoaThuoc" CommandArgument='<%# Eval("MaChiTiet") %>' CausesValidation="false" OnClientClick="return confirm('Xóa thuốc này khỏi đơn?');" />
                                            </ItemTemplate>
                                    </asp:TemplateField>
                                        <asp:BoundField DataField="DonGia" HeaderText="Đơn giá"
                                            NullDisplayText="Chưa có giá lịch sử" DataFormatString="{0:N2} đ" />
                                    </Columns>

                                </asp:GridView>

                            </div>
                        </div>

                        <div class="rx-actions">

                            <asp:Button ID="btnMoLaiDon" runat="server" Text="Chỉnh sửa đơn thuốc" CssClass="rx-button" OnClick="btnMoLaiDon_Click" CausesValidation="false" Visible="false" OnClientClick="return confirm('Đơn sẽ tạm ẩn với bệnh nhân cho đến khi xác nhận lại. Tiếp tục?');" />
                            <asp:Button ID="btnKeDonMoi" runat="server" Text="Kê đơn mới" CssClass="rx-button rx-button-secondary" OnClick="btnKeDonMoi_Click" CausesValidation="false" />
                            <asp:Button
                                ID="btnQuayLaiKeThuoc"
                                runat="server"
                                Text="Quay lại kê thuốc"
                                CssClass="rx-button rx-button-secondary"
                                OnClick="btnQuayLaiKeThuoc_Click"
                                CausesValidation="false" />

                            <asp:Button
                                ID="btnXacNhanHoanTat"
                                runat="server"
                                Text="Xác nhận hoàn tất"
                                CssClass="rx-button"
                                OnClick="btnXacNhanHoanTat_Click"
                                CausesValidation="false" />

                        </div>

                    </asp:View>

                </asp:MultiView>
            </div>
        </div>

        
        <div class="rx-card">
            <div class="rx-card-header">
                <h3><i class="fa-solid fa-clipboard-list"></i> Danh sách đơn thuốc</h3>
            </div>
            <div class="rx-table-wrap">
                <asp:GridView ID="gvDonThuoc" runat="server" AutoGenerateColumns="False"
                    CssClass="rx-table" GridLines="None" ShowHeaderWhenEmpty="true"
                    EmptyDataText="Chưa có đơn thuốc nào." DataKeyNames="MaDonThuoc"
                    OnRowCommand="gvDonThuoc_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="MaDonThuoc" HeaderText="Mã đơn" />
                        <asp:BoundField
                            DataField="TenBenhNhan"
                            HeaderText="Tên bệnh nhân"
                            HtmlEncode="true" />
                        <asp:BoundField DataField="MaPhieuKham" HeaderText="Mã phiếu khám" />
                        <asp:BoundField DataField="NgayKeDon" HeaderText="Ngày kê" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                        <asp:BoundField DataField="GhiChu" HeaderText="Ghi chú" HtmlEncode="true" />
                        <asp:TemplateField HeaderText="Trạng thái"><ItemTemplate><%# Convert.ToString(Eval("TrangThai")) == "HoanTat" ? "Đã kê đơn" : "Đang kê đơn" %></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnXemChiTiet" runat="server"
                                    CssClass="rx-button rx-button-secondary"
                                    CommandName="XemChiTiet" CommandArgument='<%# Eval("MaDonThuoc") %>'
                                    CausesValidation="false">
                                    <%# Convert.ToString(Eval("TrangThai")) == "HoanTat" ? "Xem đơn" : "Tiếp tục" %>
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
                </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdateProgress
        ID="upLoadingKeDonThuoc"
        runat="server"
        AssociatedUpdatePanelID="upKeDonThuoc"
        DisplayAfter="300"
        DynamicLayout="true">

        <ProgressTemplate>
            <div class="rx-loading-overlay"
                role="status"
                aria-live="polite">

                <div class="rx-loading-box">

                    <div class="rx-spinner"></div>

                    <h4>Đang xử lý...</h4>

                    <p>Vui lòng chờ trong giây lát</p>

                </div>

            </div>
        </ProgressTemplate>

    </asp:UpdateProgress>

    <script>
        (function () {
            function dangKyDonDuLieuKhiLoi() {
                var ajax = window.Sys && window.Sys.WebForms;
                if (!ajax) return;

                ajax.PageRequestManager.getInstance().add_endRequest(function (sender, args) {
                    if (!args.get_error()) return;
                    var panel = document.getElementById("<%= upKeDonThuoc.ClientID %>");
                    if (panel) {
                        panel.textContent = "Không thể tải dữ liệu kê đơn. Nếu vừa lưu, hãy kiểm tra đơn thuốc trước khi thao tác lại.";
                    }
                });
            }

            if (document.readyState === "loading")
                document.addEventListener("DOMContentLoaded", dangKyDonDuLieuKhiLoi);
            else
                dangKyDonDuLieuKhiLoi();
        })();
    </script>
</asp:Content>
