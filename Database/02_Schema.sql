-- Run after 01_CreateDatabase.sql, with the query context set to QLPhongKham_Demo.
-- Business DDL matches both final schema exports, including the account recovery migration.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF DB_NAME() <> N'QLPhongKham_Demo'
    THROW 51010, N'Select QLPhongKham_Demo before running this script.', 1;
IF @@TRANCOUNT <> 0 OR (@@OPTIONS & 2) = 2
    THROW 51011, N'Run with autocommit and no open transaction.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @LockResult int;
    EXEC @LockResult = sys.sp_getapplock
        @Resource = N'LEOCareDemoInstall', @LockMode = N'Exclusive',
        @LockOwner = N'Transaction', @LockTimeout = 0;
    IF @LockResult < 0
        THROW 51012, N'Another demo installation step is in progress.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.extended_properties
        WHERE class = 0 AND name = N'LEOCareDemoInstallStage'
          AND CONVERT(nvarchar(32), value) = N'Created'
    )
        THROW 51013, N'Expected a new database created by 01_CreateDatabase.sql.', 1;
    IF EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
        THROW 51014, N'The demo database already contains tables.', 1;

CREATE TABLE [dbo].[BacSi](
	[MaBacSi] [int] IDENTITY(1,1) NOT NULL,
	[MaTaiKhoan] [int] NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[NgaySinh] [date] NULL,
	[GioiTinh] [nvarchar](10) NULL,
	[SoDienThoai] [varchar](15) NULL,
	[Email] [varchar](100) NULL,
	[MaChuyenKhoa] [int] NOT NULL,
	[AnhDaiDien] [nvarchar](255) NULL,
	[HocVi] [nvarchar](100) NULL,
	[SoNamKinhNghiem] [int] NULL,
	[GioiThieu] [nvarchar](max) NULL,
	[QuaTrinhCongTac] [nvarchar](max) NULL,
	[EmailDaXacMinh] [nvarchar](100) NULL,
	[EmailXacMinhLuc] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaBacSi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

--  Table [dbo].[BenhNhan]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[BenhNhan](
	[MaBenhNhan] [int] IDENTITY(1,1) NOT NULL,
	[MaTaiKhoan] [int] NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[NgaySinh] [date] NULL,
	[GioiTinh] [nvarchar](10) NULL,
	[SoDienThoai] [varchar](15) NULL,
	[Email] [varchar](100) NULL,
	[DiaChi] [nvarchar](200) NULL,
	[EmailDaXacMinh] [nvarchar](100) NULL,
	[EmailXacMinhLuc] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaBenhNhan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[ChiTietDonThuoc]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[ChiTietDonThuoc](
	[MaChiTiet] [int] IDENTITY(1,1) NOT NULL,
	[MaDonThuoc] [int] NOT NULL,
	[MaThuoc] [int] NOT NULL,
	[SoLuong] [int] NOT NULL,
	[CachDung] [nvarchar](500) NULL,
	[DonGia] [decimal](18, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaChiTiet] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[ChuyenKhoa]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[ChuyenKhoa](
	[MaChuyenKhoa] [int] IDENTITY(1,1) NOT NULL,
	[TenChuyenKhoa] [nvarchar](100) NOT NULL,
	[MoTa] [nvarchar](max) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaChuyenKhoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[TenChuyenKhoa] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

--  Table [dbo].[DonThuoc]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[DonThuoc](
	[MaDonThuoc] [int] IDENTITY(1,1) NOT NULL,
	[MaPhieuKham] [int] NOT NULL,
	[NgayKeDon] [datetime] NOT NULL,
	[GhiChu] [nvarchar](500) NULL,
	[TrangThai] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaDonThuoc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_DonThuoc_MaPhieuKham] UNIQUE NONCLUSTERED 
(
	[MaPhieuKham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[LichHen]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[LichHen](
	[MaLichHen] [int] IDENTITY(1,1) NOT NULL,
	[MaBenhNhan] [int] NOT NULL,
	[MaBacSi] [int] NOT NULL,
	[NgayKham] [date] NOT NULL,
	[GioKham] [time](7) NOT NULL,
	[LyDoKham] [nvarchar](500) NULL,
	[TrangThai] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLichHen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_LichHen_BacSi_Ngay_Gio] UNIQUE NONCLUSTERED 
(
	[MaBacSi] ASC,
	[NgayKham] ASC,
	[GioKham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[LichLamViec]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[LichLamViec](
	[MaLichLamViec] [int] IDENTITY(1,1) NOT NULL,
	[MaBacSi] [int] NOT NULL,
	[NgayLam] [date] NOT NULL,
	[GioBatDau] [time](7) NOT NULL,
	[GioKetThuc] [time](7) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLichLamViec] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[LienHe]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[LienHe](
	[MaLienHe] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](150) NOT NULL,
	[SoDienThoai] [varchar](15) NULL,
	[ChuDe] [nvarchar](200) NOT NULL,
	[NoiDung] [nvarchar](max) NOT NULL,
	[NgayGui] [datetime] NOT NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLienHe] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

--  Table [dbo].[OTPRateLimit]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[OTPRateLimit](
	[KhoaLoai] [varchar](20) NOT NULL,
	[KhoaHash] [varbinary](32) NOT NULL,
	[CuaSo] [varchar](10) NOT NULL,
	[BatDauLuc] [datetime2](0) NOT NULL,
	[SoLan] [int] NOT NULL,
	[HetHanLuc] [datetime2](0) NOT NULL,
 CONSTRAINT [PK_OTPRateLimit] PRIMARY KEY CLUSTERED 
(
	[KhoaLoai] ASC,
	[KhoaHash] ASC,
	[CuaSo] ASC,
	[BatDauLuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[PhieuKham]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[PhieuKham](
	[MaPhieuKham] [int] IDENTITY(1,1) NOT NULL,
	[MaLichHen] [int] NOT NULL,
	[TrieuChung] [nvarchar](1000) NULL,
	[ChanDoan] [nvarchar](1000) NULL,
	[GhiChu] [nvarchar](1000) NULL,
	[NgayKham] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaPhieuKham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[TaiKhoan]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[TaiKhoan](
	[MaTaiKhoan] [int] IDENTITY(1,1) NOT NULL,
	[TenDangNhap] [varchar](50) NOT NULL,
	[MatKhau] [varchar](255) NOT NULL,
	[VaiTro] [varchar](20) NOT NULL,
	[TrangThai] [bit] NOT NULL,
	[Salt] [varchar](64) NULL,
	[DaXoa] [bit] NOT NULL,
	[PhienBanPhien] [bigint] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaTaiKhoan] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[TenDangNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[Thuoc]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[Thuoc](
	[MaThuoc] [int] IDENTITY(1,1) NOT NULL,
	[TenThuoc] [nvarchar](200) NOT NULL,
	[DonViTinh] [nvarchar](50) NOT NULL,
	[Gia] [decimal](18, 2) NOT NULL,
	[SoLuongTon] [int] NOT NULL,
	[MoTa] [nvarchar](500) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaThuoc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

--  Table [dbo].[TinTuc]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[TinTuc](
	[MaTinTuc] [int] IDENTITY(1,1) NOT NULL,
	[TieuDe] [nvarchar](250) NOT NULL,
	[TomTat] [nvarchar](500) NOT NULL,
	[NoiDung] [nvarchar](max) NOT NULL,
	[AnhDaiDien] [nvarchar](500) NULL,
	[DanhMuc] [nvarchar](100) NOT NULL,
	[NgayDang] [datetime] NOT NULL,
	[TrangThai] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaTinTuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY];

--  Table [dbo].[YeuCauOTP]
SET ANSI_NULLS ON;

SET QUOTED_IDENTIFIER ON;

CREATE TABLE [dbo].[YeuCauOTP](
	[MaYeuCau] [uniqueidentifier] NOT NULL,
	[MaTaiKhoan] [int] NOT NULL,
	[MaBenhNhan] [int] NULL,
	[MucDich] [varchar](20) NOT NULL,
	[EmailNhan] [nvarchar](100) NOT NULL,
	[MaBamOTP] [varbinary](32) NOT NULL,
	[SaltOTP] [varbinary](16) NOT NULL,
	[PhienBanTaiKhoan] [bigint] NOT NULL,
	[SoLanNhapSai] [tinyint] NOT NULL,
	[LanGuiCuoi] [datetime2](0) NOT NULL,
	[HetHanLuc] [datetime2](0) NOT NULL,
	[DaXacThuc] [bit] NOT NULL,
	[DaSuDung] [bit] NOT NULL,
	[DaHuy] [bit] NOT NULL,
	[NgayTao] [datetime2](0) NOT NULL,
	[VaiTro] [nvarchar](20) NOT NULL,
	[MaBacSi] [int] NULL,
 CONSTRAINT [PK_YeuCauOTP] PRIMARY KEY CLUSTERED 
(
	[MaYeuCau] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [IX_BacSi_EmailDaXacMinh]
CREATE NONCLUSTERED INDEX [IX_BacSi_EmailDaXacMinh] ON [dbo].[BacSi]
(
	[EmailDaXacMinh] ASC
)
WHERE ([EmailDaXacMinh] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [IX_BenhNhan_EmailDaXacMinh]
CREATE NONCLUSTERED INDEX [IX_BenhNhan_EmailDaXacMinh] ON [dbo].[BenhNhan]
(
	[EmailDaXacMinh] ASC
)
WHERE ([EmailDaXacMinh] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [UX_BenhNhan_EmailDaXacMinh]
CREATE UNIQUE NONCLUSTERED INDEX [UX_BenhNhan_EmailDaXacMinh] ON [dbo].[BenhNhan]
(
	[EmailDaXacMinh] ASC
)
WHERE ([EmailDaXacMinh] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

--  Index [IX_OTPRateLimit_HetHanLuc]
CREATE NONCLUSTERED INDEX [IX_OTPRateLimit_HetHanLuc] ON [dbo].[OTPRateLimit]
(
	[HetHanLuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

--  Index [UX_PhieuKham_MaLichHen]
CREATE UNIQUE NONCLUSTERED INDEX [UX_PhieuKham_MaLichHen] ON [dbo].[PhieuKham]
(
	[MaLichHen] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [IX_YeuCauOTP_BacSi]
CREATE NONCLUSTERED INDEX [IX_YeuCauOTP_BacSi] ON [dbo].[YeuCauOTP]
(
	[MaBacSi] ASC,
	[MucDich] ASC,
	[LanGuiCuoi] DESC
)
WHERE ([MaBacSi] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [IX_YeuCauOTP_BenhNhan]
CREATE NONCLUSTERED INDEX [IX_YeuCauOTP_BenhNhan] ON [dbo].[YeuCauOTP]
(
	[MaBenhNhan] ASC,
	[MucDich] ASC,
	[LanGuiCuoi] DESC
)
WHERE ([MaBenhNhan] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

--  Index [IX_YeuCauOTP_HetHanLuc]
CREATE NONCLUSTERED INDEX [IX_YeuCauOTP_HetHanLuc] ON [dbo].[YeuCauOTP]
(
	[HetHanLuc] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [IX_YeuCauOTP_TaiKhoan_MucDich_LanGuiCuoi]
CREATE NONCLUSTERED INDEX [IX_YeuCauOTP_TaiKhoan_MucDich_LanGuiCuoi] ON [dbo].[YeuCauOTP]
(
	[MaTaiKhoan] ASC,
	[MucDich] ASC,
	[LanGuiCuoi] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [IX_YeuCauOTP_TaiKhoan_MucDich_NgayTao]
CREATE NONCLUSTERED INDEX [IX_YeuCauOTP_TaiKhoan_MucDich_NgayTao] ON [dbo].[YeuCauOTP]
(
	[MaTaiKhoan] ASC,
	[MucDich] ASC,
	[NgayTao] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [IX_YeuCauOTP_VerifiedUnused]
CREATE NONCLUSTERED INDEX [IX_YeuCauOTP_VerifiedUnused] ON [dbo].[YeuCauOTP]
(
	[MaTaiKhoan] ASC,
	[MucDich] ASC,
	[HetHanLuc] ASC
)
WHERE ([DaXacThuc]=(1) AND [DaSuDung]=(0) AND [DaHuy]=(0))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [UX_YeuCauOTP_Active]
CREATE UNIQUE NONCLUSTERED INDEX [UX_YeuCauOTP_Active] ON [dbo].[YeuCauOTP]
(
	[MaTaiKhoan] ASC,
	[MucDich] ASC
)
WHERE ([MaTaiKhoan] IS NOT NULL AND [DaSuDung]=(0) AND [DaHuy]=(0))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

SET ANSI_PADDING ON;

--  Index [UX_YeuCauOTP_ActiveChuaXacThuc]
CREATE UNIQUE NONCLUSTERED INDEX [UX_YeuCauOTP_ActiveChuaXacThuc] ON [dbo].[YeuCauOTP]
(
	[MaTaiKhoan] ASC,
	[MucDich] ASC
)
WHERE ([DaSuDung]=(0) AND [DaHuy]=(0) AND [DaXacThuc]=(0))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY];

ALTER TABLE [dbo].[DonThuoc] ADD  DEFAULT (getdate()) FOR [NgayKeDon];

ALTER TABLE [dbo].[DonThuoc] ADD  CONSTRAINT [DF_DonThuoc_TrangThai]  DEFAULT (N'BanNhap') FOR [TrangThai];

ALTER TABLE [dbo].[LichHen] ADD  DEFAULT (N'Chờ xác nhận') FOR [TrangThai];

ALTER TABLE [dbo].[LienHe] ADD  CONSTRAINT [DF_LienHe_NgayGui]  DEFAULT (getdate()) FOR [NgayGui];

ALTER TABLE [dbo].[LienHe] ADD  CONSTRAINT [DF_LienHe_TrangThai]  DEFAULT ((0)) FOR [TrangThai];

ALTER TABLE [dbo].[PhieuKham] ADD  DEFAULT (getdate()) FOR [NgayKham];

ALTER TABLE [dbo].[TaiKhoan] ADD  DEFAULT ((1)) FOR [TrangThai];

ALTER TABLE [dbo].[TaiKhoan] ADD  CONSTRAINT [DF_TaiKhoan_DaXoa]  DEFAULT ((0)) FOR [DaXoa];

ALTER TABLE [dbo].[TaiKhoan] ADD  CONSTRAINT [DF_TaiKhoan_PhienBanPhien]  DEFAULT ((0)) FOR [PhienBanPhien];

ALTER TABLE [dbo].[Thuoc] ADD  DEFAULT ((0)) FOR [SoLuongTon];

ALTER TABLE [dbo].[TinTuc] ADD  CONSTRAINT [DF_TinTuc_NgayDang]  DEFAULT (getdate()) FOR [NgayDang];

ALTER TABLE [dbo].[TinTuc] ADD  CONSTRAINT [DF_TinTuc_TrangThai]  DEFAULT ((0)) FOR [TrangThai];

ALTER TABLE [dbo].[YeuCauOTP] ADD  CONSTRAINT [DF_YeuCauOTP_MaYeuCau]  DEFAULT (newid()) FOR [MaYeuCau];

ALTER TABLE [dbo].[YeuCauOTP] ADD  CONSTRAINT [DF_YeuCauOTP_SoLanNhapSai]  DEFAULT ((0)) FOR [SoLanNhapSai];

ALTER TABLE [dbo].[YeuCauOTP] ADD  CONSTRAINT [DF_YeuCauOTP_DaXacThuc]  DEFAULT ((0)) FOR [DaXacThuc];

ALTER TABLE [dbo].[YeuCauOTP] ADD  CONSTRAINT [DF_YeuCauOTP_DaSuDung]  DEFAULT ((0)) FOR [DaSuDung];

ALTER TABLE [dbo].[YeuCauOTP] ADD  CONSTRAINT [DF_YeuCauOTP_DaHuy]  DEFAULT ((0)) FOR [DaHuy];

ALTER TABLE [dbo].[YeuCauOTP] ADD  CONSTRAINT [DF_YeuCauOTP_NgayTao]  DEFAULT (sysutcdatetime()) FOR [NgayTao];

ALTER TABLE [dbo].[YeuCauOTP] ADD  CONSTRAINT [DF_YeuCauOTP_VaiTro]  DEFAULT (N'BenhNhan') FOR [VaiTro];

ALTER TABLE [dbo].[BacSi]  WITH CHECK ADD  CONSTRAINT [FK_BacSi_ChuyenKhoa] FOREIGN KEY([MaChuyenKhoa])
REFERENCES [dbo].[ChuyenKhoa] ([MaChuyenKhoa]);

ALTER TABLE [dbo].[BacSi] CHECK CONSTRAINT [FK_BacSi_ChuyenKhoa];

ALTER TABLE [dbo].[BacSi]  WITH CHECK ADD  CONSTRAINT [FK_BacSi_TaiKhoan] FOREIGN KEY([MaTaiKhoan])
REFERENCES [dbo].[TaiKhoan] ([MaTaiKhoan]);

ALTER TABLE [dbo].[BacSi] CHECK CONSTRAINT [FK_BacSi_TaiKhoan];

ALTER TABLE [dbo].[BenhNhan]  WITH CHECK ADD  CONSTRAINT [FK_BenhNhan_TaiKhoan] FOREIGN KEY([MaTaiKhoan])
REFERENCES [dbo].[TaiKhoan] ([MaTaiKhoan]);

ALTER TABLE [dbo].[BenhNhan] CHECK CONSTRAINT [FK_BenhNhan_TaiKhoan];

ALTER TABLE [dbo].[ChiTietDonThuoc]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDonThuoc_DonThuoc] FOREIGN KEY([MaDonThuoc])
REFERENCES [dbo].[DonThuoc] ([MaDonThuoc]);

ALTER TABLE [dbo].[ChiTietDonThuoc] CHECK CONSTRAINT [FK_ChiTietDonThuoc_DonThuoc];

ALTER TABLE [dbo].[ChiTietDonThuoc]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietDonThuoc_Thuoc] FOREIGN KEY([MaThuoc])
REFERENCES [dbo].[Thuoc] ([MaThuoc]);

ALTER TABLE [dbo].[ChiTietDonThuoc] CHECK CONSTRAINT [FK_ChiTietDonThuoc_Thuoc];

ALTER TABLE [dbo].[DonThuoc]  WITH CHECK ADD  CONSTRAINT [FK_DonThuoc_PhieuKham] FOREIGN KEY([MaPhieuKham])
REFERENCES [dbo].[PhieuKham] ([MaPhieuKham]);

ALTER TABLE [dbo].[DonThuoc] CHECK CONSTRAINT [FK_DonThuoc_PhieuKham];

ALTER TABLE [dbo].[LichHen]  WITH CHECK ADD  CONSTRAINT [FK_LichHen_BacSi] FOREIGN KEY([MaBacSi])
REFERENCES [dbo].[BacSi] ([MaBacSi]);

ALTER TABLE [dbo].[LichHen] CHECK CONSTRAINT [FK_LichHen_BacSi];

ALTER TABLE [dbo].[LichHen]  WITH CHECK ADD  CONSTRAINT [FK_LichHen_BenhNhan] FOREIGN KEY([MaBenhNhan])
REFERENCES [dbo].[BenhNhan] ([MaBenhNhan]);

ALTER TABLE [dbo].[LichHen] CHECK CONSTRAINT [FK_LichHen_BenhNhan];

ALTER TABLE [dbo].[LichLamViec]  WITH CHECK ADD  CONSTRAINT [FK_LichLamViec_BacSi] FOREIGN KEY([MaBacSi])
REFERENCES [dbo].[BacSi] ([MaBacSi]);

ALTER TABLE [dbo].[LichLamViec] CHECK CONSTRAINT [FK_LichLamViec_BacSi];

ALTER TABLE [dbo].[PhieuKham]  WITH CHECK ADD  CONSTRAINT [FK_PhieuKham_LichHen] FOREIGN KEY([MaLichHen])
REFERENCES [dbo].[LichHen] ([MaLichHen]);

ALTER TABLE [dbo].[PhieuKham] CHECK CONSTRAINT [FK_PhieuKham_LichHen];

ALTER TABLE [dbo].[YeuCauOTP]  WITH CHECK ADD  CONSTRAINT [FK_YeuCauOTP_TaiKhoan] FOREIGN KEY([MaTaiKhoan])
REFERENCES [dbo].[TaiKhoan] ([MaTaiKhoan])
ON DELETE CASCADE;

ALTER TABLE [dbo].[YeuCauOTP] CHECK CONSTRAINT [FK_YeuCauOTP_TaiKhoan];

ALTER TABLE [dbo].[ChiTietDonThuoc]  WITH CHECK ADD CHECK  (([DonGia]>=(0)));

ALTER TABLE [dbo].[ChiTietDonThuoc]  WITH CHECK ADD  CONSTRAINT [CK_ChiTietDonThuoc_SoLuong] CHECK  (([SoLuong]>(0)));

ALTER TABLE [dbo].[ChiTietDonThuoc] CHECK CONSTRAINT [CK_ChiTietDonThuoc_SoLuong];

ALTER TABLE [dbo].[DonThuoc]  WITH CHECK ADD  CONSTRAINT [CK_DonThuoc_TrangThai] CHECK  (([TrangThai]=N'HoanTat' OR [TrangThai]=N'BanNhap'));

ALTER TABLE [dbo].[DonThuoc] CHECK CONSTRAINT [CK_DonThuoc_TrangThai];

ALTER TABLE [dbo].[LichLamViec]  WITH CHECK ADD  CONSTRAINT [CK_LichLamViec_Gio] CHECK  (([GioKetThuc]>[GioBatDau]));

ALTER TABLE [dbo].[LichLamViec] CHECK CONSTRAINT [CK_LichLamViec_Gio];

ALTER TABLE [dbo].[OTPRateLimit]  WITH CHECK ADD  CONSTRAINT [CK_OTPRateLimit_CuaSo] CHECK  (([CuaSo]='Day' OR [CuaSo]='Hour'));

ALTER TABLE [dbo].[OTPRateLimit] CHECK CONSTRAINT [CK_OTPRateLimit_CuaSo];

ALTER TABLE [dbo].[OTPRateLimit]  WITH CHECK ADD  CONSTRAINT [CK_OTPRateLimit_KhoaLoai] CHECK  (([KhoaLoai]='IP' OR [KhoaLoai]='Email' OR [KhoaLoai]='Username'));

ALTER TABLE [dbo].[OTPRateLimit] CHECK CONSTRAINT [CK_OTPRateLimit_KhoaLoai];

ALTER TABLE [dbo].[OTPRateLimit]  WITH CHECK ADD  CONSTRAINT [CK_OTPRateLimit_SoLan] CHECK  (([SoLan]>=(0)));

ALTER TABLE [dbo].[OTPRateLimit] CHECK CONSTRAINT [CK_OTPRateLimit_SoLan];

ALTER TABLE [dbo].[TaiKhoan]  WITH CHECK ADD  CONSTRAINT [CK_TaiKhoan_VaiTro] CHECK  (([VaiTro]='BenhNhan' OR [VaiTro]='BacSi' OR [VaiTro]='Admin'));

ALTER TABLE [dbo].[TaiKhoan] CHECK CONSTRAINT [CK_TaiKhoan_VaiTro];

ALTER TABLE [dbo].[Thuoc]  WITH CHECK ADD  CONSTRAINT [CK_Thuoc_SoLuongTon] CHECK  (([SoLuongTon]>=(0)));

ALTER TABLE [dbo].[Thuoc] CHECK CONSTRAINT [CK_Thuoc_SoLuongTon];

ALTER TABLE [dbo].[YeuCauOTP]  WITH CHECK ADD  CONSTRAINT [CK_YeuCauOTP_ChuThe] CHECK  (([VaiTro]=N'BenhNhan' AND [MaBenhNhan] IS NOT NULL AND [MaBenhNhan]>(0) AND [MaBacSi] IS NULL OR [VaiTro]=N'BacSi' AND [MaBacSi] IS NOT NULL AND [MaBacSi]>(0) AND [MaBenhNhan] IS NULL));

ALTER TABLE [dbo].[YeuCauOTP] CHECK CONSTRAINT [CK_YeuCauOTP_ChuThe];

ALTER TABLE [dbo].[YeuCauOTP]  WITH CHECK ADD  CONSTRAINT [CK_YeuCauOTP_MucDich] CHECK  (([MucDich]='KhoiPhucTenDangNhap' OR [MucDich]='DatLaiMatKhau' OR [MucDich]='XacMinhEmail'));

ALTER TABLE [dbo].[YeuCauOTP] CHECK CONSTRAINT [CK_YeuCauOTP_MucDich];

ALTER TABLE [dbo].[YeuCauOTP]  WITH CHECK ADD  CONSTRAINT [CK_YeuCauOTP_SoLanNhapSai] CHECK  (([SoLanNhapSai]>=(0) AND [SoLanNhapSai]<=(5)));

ALTER TABLE [dbo].[YeuCauOTP] CHECK CONSTRAINT [CK_YeuCauOTP_SoLanNhapSai];

ALTER TABLE [dbo].[YeuCauOTP]  WITH CHECK ADD  CONSTRAINT [CK_YeuCauOTP_VaiTro] CHECK  (([VaiTro]=N'BacSi' OR [VaiTro]=N'BenhNhan'));

ALTER TABLE [dbo].[YeuCauOTP] CHECK CONSTRAINT [CK_YeuCauOTP_VaiTro];

    EXEC sys.sp_updateextendedproperty
        @name = N'LEOCareDemoInstallStage', @value = N'SchemaReady';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
