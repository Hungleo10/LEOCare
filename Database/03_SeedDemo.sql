-- Run after 02_Schema.sql, with the query context set to QLPhongKham_Demo.
-- All rows are fictional. The demo credentials are for local use only.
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
    THROW 51020, N'Select QLPhongKham_Demo before running this script.', 1;
IF @@TRANCOUNT <> 0 OR (@@OPTIONS & 2) = 2
    THROW 51021, N'Run with autocommit and no open transaction.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @LockResult int;
    EXEC @LockResult = sys.sp_getapplock
        @Resource = N'LEOCareDemoInstall', @LockMode = N'Exclusive',
        @LockOwner = N'Transaction', @LockTimeout = 0;
    IF @LockResult < 0
        THROW 51022, N'Another demo installation step is in progress.', 1;

    IF NOT EXISTS (
        SELECT 1 FROM sys.extended_properties
        WHERE class = 0 AND name = N'LEOCareDemoInstallStage'
          AND CONVERT(nvarchar(32), value) = N'SchemaReady'
    )
        THROW 51023, N'Expected the completed demo schema with no prior seed.', 1;

    IF (
        SELECT COUNT(*) FROM sys.tables AS t
        INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
        WHERE s.name = N'dbo' AND t.name IN (
            N'BacSi', N'BenhNhan', N'ChiTietDonThuoc', N'ChuyenKhoa',
            N'DonThuoc', N'LichHen', N'LichLamViec', N'LienHe', N'OTPRateLimit',
            N'PhieuKham', N'TaiKhoan', N'Thuoc', N'TinTuc', N'YeuCauOTP'
        )
    ) <> 14
        THROW 51024, N'The demo schema is incomplete.', 1;

    IF EXISTS (SELECT 1 FROM dbo.TaiKhoan WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.ChuyenKhoa WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.BacSi WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.BenhNhan WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.LichLamViec WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.LichHen WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.PhieuKham WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.Thuoc WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.DonThuoc WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.ChiTietDonThuoc WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.TinTuc WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.LienHe WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.OTPRateLimit WITH (TABLOCKX, HOLDLOCK))
       OR EXISTS (SELECT 1 FROM dbo.YeuCauOTP WITH (TABLOCKX, HOLDLOCK))
        THROW 51025, N'The demo database already contains data.', 1;

    DECLARE @Today date = CONVERT(date, GETDATE());

    SET IDENTITY_INSERT dbo.TaiKhoan ON;
    INSERT INTO dbo.TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, Salt, VaiTro, TrangThai, DaXoa, PhienBanPhien)
    VALUES
        (1001, N'demo_admin', N'546335ccbd29dab18384312fae2dae953f9e235f32a0b87c98b8dce7d7b4d74e', N'pbkdf2-sha256$v1$600000$AJABkjE_cmuxyh-nTYIO8A', N'Admin', 1, 0, 0),
        (1002, N'demo_benhnhan', N'e75171a277f5a319ce517f3d8df227977743c34803cc4a003ce7052716928ca2', N'pbkdf2-sha256$v1$600000$POL_iDN2faxNYWHok3HdbQ', N'BenhNhan', 1, 0, 0),
        (1003, N'demo_benhnhan_02', N'd17f2ee93173b50451eca0e70f7df867c39bf1be75e7da25801467854dc1da4b', N'pbkdf2-sha256$v1$600000$ulJTuedOVrHRUFAwkA-BFA', N'BenhNhan', 0, 0, 0),
        (1004, N'demo_benhnhan_03', N'89ce24fafebf67d6867a84bd8daaf5a895f6b36e2349f13eb09d83e3828a4e45', N'pbkdf2-sha256$v1$600000$y5XaCgcGVJvBHziGpt7dZw', N'BenhNhan', 0, 0, 0),
        (1005, N'demo_bacsi', N'877bbda2d00ce5496cb2b17d09eca1f336e38aa0b7a4581191d336965bd8fb04', N'pbkdf2-sha256$v1$600000$zmIxEWo-ufMTQV3pJH2yTw', N'BacSi', 1, 0, 0),
        (1006, N'demo_bacsi_02', N'8c4b19202dbd7eaf2e4a0e3625ec13e5d33cadd17d472445af80ebdbc679f87a', N'pbkdf2-sha256$v1$600000$-zpWgeNk6tvSstlc2KDmmw', N'BacSi', 0, 0, 0),
        (1007, N'demo_bacsi_03', N'aaa357aa922f3c1d25854d453b1b5183bf730d05162af1103bad64f9436db977', N'pbkdf2-sha256$v1$600000$M0S4UiCGgiAC5AAw-hxeyQ', N'BacSi', 0, 0, 0),
        (1008, N'demo_bacsi_04', N'd29b13a148cfb6532858f62b672f9875ab76cdf8a75f2395820270ffa552548f', N'pbkdf2-sha256$v1$600000$Xl6rwi-lHbMQ9SkBfEFgBw', N'BacSi', 0, 0, 0),
        (1009, N'demo_bacsi_05', N'4c0b339754bf7ce632e2217bfa2667361ee9ab80af7c70005a5d8b7044291680', N'pbkdf2-sha256$v1$600000$5WiVJCyog4SwXV1kFD2oQQ', N'BacSi', 0, 0, 0),
        (1010, N'demo_benhnhan_04', N'943dff0223a89079bc8bc0982e2e5b2a2cb40a5cad4b42bd70e5162dfd2ffee1', N'pbkdf2-sha256$v1$600000$Pf0FSYt4yKD5wm6hw0mOWg', N'BenhNhan', 0, 0, 0),
        (1011, N'demo_benhnhan_05', N'd911e5db1939bfe87d9e66a302c93c7357c5e8bc0f8ea7f72f28944a12cefbd2', N'pbkdf2-sha256$v1$600000$XD7WtlTab6ka44FP4BUVRA', N'BenhNhan', 0, 0, 0);
    SET IDENTITY_INSERT dbo.TaiKhoan OFF;

    SET IDENTITY_INSERT dbo.ChuyenKhoa ON;
    INSERT INTO dbo.ChuyenKhoa (MaChuyenKhoa, TenChuyenKhoa, MoTa)
    VALUES
        (1, N'Nội tổng quát', N'Quy trình khám và theo dõi sức khỏe tổng quát.'),
        (2, N'Nhi khoa', N'Dịch vụ khám sức khỏe dành cho trẻ em.'),
        (3, N'Da liễu', N'Khám và theo dõi các vấn đề về da.'),
        (4, N'Tai Mũi Họng', N'Tiếp nhận các nhu cầu khám tai, mũi và họng.'),
        (5, N'Răng Hàm Mặt', N'Khám và chăm sóc sức khỏe răng miệng.'),
        (7, N'Khoa Ngoại', N'Tiếp nhận và tư vấn các nhu cầu khám ngoại khoa.'),
        (9, N'Khoa thần kinh', N'Khám và theo dõi sức khỏe thần kinh.');
    SET IDENTITY_INSERT dbo.ChuyenKhoa OFF;

    SET IDENTITY_INSERT dbo.BacSi ON;
    INSERT INTO dbo.BacSi (MaBacSi, MaTaiKhoan, HoTen, MaChuyenKhoa, Email, AnhDaiDien, HocVi, SoNamKinhNghiem, GioiThieu, QuaTrinhCongTac)
    VALUES
        (2001, 1006, N'Bác sĩ Minh Họa 01', 1, N'bacsi01@example.com', N'~/img/Doctor_Pic/demo/doctor-01.png', N'Bác sĩ CKI', 4, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Nội tổng quát.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2002, 1007, N'Bác sĩ Minh Họa 02', 4, N'bacsi02@example.com', N'~/img/Doctor_Pic/demo/doctor-02.png', N'Bác sĩ CKII', 5, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Tai Mũi Họng.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2003, 1008, N'Bác sĩ Minh Họa 03', 1, N'bacsi03@example.com', N'~/img/Doctor_Pic/demo/doctor-03.png', N'Bác sĩ', 6, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Nội tổng quát.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2004, 1009, N'Bác sĩ Minh Họa 04', 2, N'bacsi04@example.com', N'~/img/Doctor_Pic/demo/doctor-04.png', N'Bác sĩ CKI', 7, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Nhi khoa.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2005, NULL, N'Bác sĩ Minh Họa 05', 3, N'bacsi05@example.com', N'~/img/Doctor_Pic/demo/doctor-05.png', N'Bác sĩ CKII', 8, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Da liễu.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2006, NULL, N'Bác sĩ Minh Họa 06', 4, N'bacsi06@example.com', N'~/img/Doctor_Pic/demo/doctor-06.png', N'Bác sĩ', 9, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Tai Mũi Họng.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2007, NULL, N'Bác sĩ Minh Họa 07', 5, N'bacsi07@example.com', N'~/img/Doctor_Pic/demo/doctor-07.png', N'Bác sĩ CKI', 10, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Răng Hàm Mặt.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2008, 1005, N'Bác sĩ Minh Họa 08', 7, N'bacsi08@example.com', N'~/img/Doctor_Pic/demo/doctor-08.png', N'Bác sĩ CKII', 11, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Khoa Ngoại.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2009, NULL, N'Bác sĩ Minh Họa 09', 9, N'bacsi09@example.com', N'~/img/Doctor_Pic/demo/doctor-09.png', N'Bác sĩ', 12, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Khoa thần kinh.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2010, NULL, N'Bác sĩ Minh Họa 10', 1, N'bacsi10@example.com', N'~/img/Doctor_Pic/demo/doctor-10.png', N'Bác sĩ CKI', 13, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Nội tổng quát.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.'),
        (2011, NULL, N'Bác sĩ Minh Họa 11', 9, N'bacsi11@example.com', N'~/img/Doctor_Pic/demo/doctor-11.png', N'Bác sĩ CKII', 14, N'Hồ sơ giả lập của bác sĩ thuộc chuyên khoa Khoa thần kinh.', N'Thông tin minh họa cho danh bạ và quy trình khám tại LEOCare Demo.');
    SET IDENTITY_INSERT dbo.BacSi OFF;

    SET IDENTITY_INSERT dbo.BenhNhan ON;
    INSERT INTO dbo.BenhNhan (MaBenhNhan, MaTaiKhoan, HoTen, NgaySinh, Email, DiaChi)
    VALUES
        (3001, 1002, N'Bệnh nhân Minh Họa 01', DATEFROMPARTS(1976, 2, 10), N'benhnhan01@example.com', N'Khu phố giả lập 01'),
        (3002, NULL, N'Bệnh nhân Minh Họa 02', DATEFROMPARTS(1977, 3, 10), N'benhnhan02@example.com', N'Khu phố giả lập 02'),
        (3003, 1010, N'Bệnh nhân Minh Họa 03', DATEFROMPARTS(1978, 4, 10), N'benhnhan03@example.com', N'Khu phố giả lập 03'),
        (3004, NULL, N'Bệnh nhân Minh Họa 04', DATEFROMPARTS(1979, 5, 10), N'benhnhan04@example.com', N'Khu phố giả lập 04'),
        (3005, NULL, N'Bệnh nhân Minh Họa 05', DATEFROMPARTS(1980, 6, 10), N'benhnhan05@example.com', N'Khu phố giả lập 05'),
        (3006, NULL, N'Bệnh nhân Minh Họa 06', DATEFROMPARTS(1981, 7, 10), N'benhnhan06@example.com', N'Khu phố giả lập 06'),
        (3007, NULL, N'Bệnh nhân Minh Họa 07', DATEFROMPARTS(1982, 8, 10), N'benhnhan07@example.com', N'Khu phố giả lập 07'),
        (3008, NULL, N'Bệnh nhân Minh Họa 08', DATEFROMPARTS(1983, 9, 10), N'benhnhan08@example.com', N'Khu phố giả lập 08'),
        (3009, NULL, N'Bệnh nhân Minh Họa 09', DATEFROMPARTS(1984, 10, 10), N'benhnhan09@example.com', N'Khu phố giả lập 09'),
        (3010, NULL, N'Bệnh nhân Minh Họa 10', DATEFROMPARTS(1985, 11, 10), N'benhnhan10@example.com', N'Khu phố giả lập 10'),
        (3011, NULL, N'Bệnh nhân Minh Họa 11', DATEFROMPARTS(1986, 12, 10), N'benhnhan11@example.com', N'Khu phố giả lập 11'),
        (3012, NULL, N'Bệnh nhân Minh Họa 12', DATEFROMPARTS(1987, 1, 10), N'benhnhan12@example.com', N'Khu phố giả lập 12'),
        (3013, NULL, N'Bệnh nhân Minh Họa 13', DATEFROMPARTS(1988, 2, 10), N'benhnhan13@example.com', N'Khu phố giả lập 13'),
        (3014, NULL, N'Bệnh nhân Minh Họa 14', DATEFROMPARTS(1989, 3, 10), N'benhnhan14@example.com', N'Khu phố giả lập 14'),
        (3015, NULL, N'Bệnh nhân Minh Họa 15', DATEFROMPARTS(1990, 4, 10), N'benhnhan15@example.com', N'Khu phố giả lập 15'),
        (3016, NULL, N'Bệnh nhân Minh Họa 16', DATEFROMPARTS(1991, 5, 10), N'benhnhan16@example.com', N'Khu phố giả lập 16'),
        (3017, NULL, N'Bệnh nhân Minh Họa 17', DATEFROMPARTS(1992, 6, 10), N'benhnhan17@example.com', N'Khu phố giả lập 17'),
        (3018, NULL, N'Bệnh nhân Minh Họa 18', DATEFROMPARTS(1993, 7, 10), N'benhnhan18@example.com', N'Khu phố giả lập 18'),
        (3019, NULL, N'Bệnh nhân Minh Họa 19', DATEFROMPARTS(1994, 8, 10), N'benhnhan19@example.com', N'Khu phố giả lập 19'),
        (3020, NULL, N'Bệnh nhân Minh Họa 20', DATEFROMPARTS(1995, 9, 10), N'benhnhan20@example.com', N'Khu phố giả lập 20'),
        (3021, 1003, N'Bệnh nhân Minh Họa 21', DATEFROMPARTS(1996, 10, 10), N'benhnhan21@example.com', N'Khu phố giả lập 21'),
        (3022, 1004, N'Bệnh nhân Minh Họa 22', DATEFROMPARTS(1997, 11, 10), N'benhnhan22@example.com', N'Khu phố giả lập 22'),
        (3023, 1011, N'Bệnh nhân Minh Họa 23', DATEFROMPARTS(1998, 12, 10), N'benhnhan23@example.com', N'Khu phố giả lập 23');
    SET IDENTITY_INSERT dbo.BenhNhan OFF;

    SET IDENTITY_INSERT dbo.LichLamViec ON;
    INSERT INTO dbo.LichLamViec (MaLichLamViec, MaBacSi, NgayLam, GioBatDau, GioKetThuc)
    VALUES
        (4001, 2002, DATEADD(day, -4, @Today), N'08:00', N'12:00'),
        (4002, 2001, DATEADD(day, 4, @Today), N'08:00', N'12:00'),
        (4003, 2003, DATEADD(day, -2, @Today), N'08:00', N'12:00'),
        (4004, 2002, DATEADD(day, 3, @Today), N'08:00', N'12:00'),
        (4005, 2001, DATEADD(day, -3, @Today), N'08:00', N'12:00');
    SET IDENTITY_INSERT dbo.LichLamViec OFF;

    SET IDENTITY_INSERT dbo.LichHen ON;
    INSERT INTO dbo.LichHen (MaLichHen, MaBenhNhan, MaBacSi, NgayKham, GioKham, LyDoKham, TrangThai)
    VALUES
        (5001, 3005, 2003, DATEADD(day, -2, @Today), CONVERT(time, DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, -2, @Today)))), N'Khám tổng quát giả lập', N'Đã hoàn thành'),
        (5002, 3021, 2001, DATEADD(day, -3, @Today), CONVERT(time, DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, -3, @Today)))), N'Cuộc hẹn minh họa trên hệ thống demo', N'Đã hủy'),
        (5003, 3021, 2001, DATEADD(day, -3, @Today), CONVERT(time, DATEADD(minute, 570, CONVERT(datetime, DATEADD(day, -3, @Today)))), N'Theo dõi sức khỏe giả lập', N'Đã hoàn thành'),
        (5004, 3022, 2002, DATEADD(day, -4, @Today), CONVERT(time, DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, -4, @Today)))), N'Tái khám theo lịch mẫu', N'Đã hoàn thành'),
        (5005, 3022, 2002, DATEADD(day, 3, @Today), CONVERT(time, DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, 3, @Today)))), N'Cuộc hẹn minh họa trên hệ thống demo', N'Đã xác nhận'),
        (5006, 3022, 2001, DATEADD(day, 4, @Today), CONVERT(time, DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, 4, @Today)))), N'Cuộc hẹn minh họa trên hệ thống demo', N'Chờ xác nhận');
    SET IDENTITY_INSERT dbo.LichHen OFF;

    SET IDENTITY_INSERT dbo.PhieuKham ON;
    INSERT INTO dbo.PhieuKham (MaPhieuKham, MaLichHen, TrieuChung, ChanDoan, GhiChu, NgayKham)
    VALUES
        (6001, 5001, N'Buổi đánh giá thể trạng mô phỏng.', N'Kết quả khám tổng quát giả lập.', N'Dữ liệu diễn tập, không dùng làm hồ sơ y tế.', DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, -2, @Today)))),
        (6002, 5003, N'Tình huống theo dõi sức khỏe mô phỏng.', N'Kết quả tái khám giả lập.', N'Dữ liệu diễn tập, không dùng làm hồ sơ y tế.', DATEADD(minute, 570, CONVERT(datetime, DATEADD(day, -3, @Today)))),
        (6003, 5004, N'Buổi tư vấn theo dõi sinh hoạt mô phỏng.', N'Kết quả tư vấn giả lập.', N'Dữ liệu diễn tập, không dùng làm hồ sơ y tế.', DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, -4, @Today))));
    SET IDENTITY_INSERT dbo.PhieuKham OFF;

    SET IDENTITY_INSERT dbo.Thuoc ON;
    INSERT INTO dbo.Thuoc (MaThuoc, TenThuoc, DonViTinh, Gia, SoLuongTon, MoTa)
    VALUES
        (2, N'Paracetamol 500mg', N'Viên', 0, 500, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (3, N'Efferalgan 500mg', N'Viên sủi', 0, 200, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (4, N'Panadol Extra', N'Viên', 0, 300, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (5, N'Ibuprofen 200mg', N'Viên', 0, 245, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (6, N'Cetirizine 10mg', N'Viên', 0, 290, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (7, N'Loratadine 10mg', N'Viên', 0, 250, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (8, N'Omeprazole 20mg', N'Viên', 0, 190, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (9, N'Gaviscon', N'Gói', 0, 147, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (10, N'Berberin 100mg', N'Viên', 0, 195, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (11, N'Natri Clorid 0.9%', N'Chai 500ml', 0, 100, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (12, N'Natri Clorid 0.9%', N'Lọ 10ml', 0, 300, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (13, N'Povidone Iodine 10%', N'Chai 20ml', 0, 100, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (14, N'Vitamin C 500mg', N'Viên', 0, 296, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (15, N'Vitamin B1 100mg', N'Viên', 0, 200, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (16, N'Calcium D3', N'Viên', 0, 150, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (17, N'Acetylcysteine 200mg', N'Gói', 0, 200, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (18, N'Dextromethorphan 15mg', N'Viên', 0, 150, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (19, N'Alpha Choay', N'Viên', 0, 145, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (20, N'Oresol', N'Gói', 0, 250, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.'),
        (21, N'Siro ho Prospan', N'Chai 100ml', 0, 50, N'Mặt hàng minh họa dữ liệu quản lý kho; không phải hướng dẫn sử dụng.');
    SET IDENTITY_INSERT dbo.Thuoc OFF;

    SET IDENTITY_INSERT dbo.DonThuoc ON;
    INSERT INTO dbo.DonThuoc (MaDonThuoc, MaPhieuKham, NgayKeDon, GhiChu, TrangThai)
    VALUES
        (7001, 6001, DATEADD(minute, 15, DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, -2, @Today)))), N'Đơn thuốc minh họa, không dùng để điều trị.', N'BanNhap'),
        (7002, 6002, DATEADD(minute, 15, DATEADD(minute, 570, CONVERT(datetime, DATEADD(day, -3, @Today)))), N'Đơn thuốc minh họa, không dùng để điều trị.', N'BanNhap'),
        (7003, 6003, DATEADD(minute, 15, DATEADD(minute, 540, CONVERT(datetime, DATEADD(day, -4, @Today)))), N'Đơn thuốc minh họa, không dùng để điều trị.', N'HoanTat');
    SET IDENTITY_INSERT dbo.DonThuoc OFF;

    SET IDENTITY_INSERT dbo.ChiTietDonThuoc ON;
    INSERT INTO dbo.ChiTietDonThuoc (MaChiTiet, MaDonThuoc, MaThuoc, SoLuong, CachDung, DonGia)
    VALUES
        (8001, 7002, 4, 2, N'Không áp dụng: dòng đơn thuốc mô phỏng.', 0),
        (8002, 7003, 9, 3, N'Không áp dụng: dòng đơn thuốc mô phỏng.', 0),
        (8003, 7003, 14, 4, N'Không áp dụng: dòng đơn thuốc mô phỏng.', 0),
        (8004, 7003, 19, 5, N'Không áp dụng: dòng đơn thuốc mô phỏng.', 0);
    SET IDENTITY_INSERT dbo.ChiTietDonThuoc OFF;

    SET IDENTITY_INSERT dbo.TinTuc ON;
    INSERT INTO dbo.TinTuc (MaTinTuc, TieuDe, TomTat, NoiDung, AnhDaiDien, DanhMuc, NgayDang, TrangThai)
    VALUES
        (1, N'Chuẩn bị trước buổi khám', N'Chuẩn bị danh sách câu hỏi và những thông tin muốn trao đổi. Xem lại giờ hẹn và chuyên khoa trước khi đến.', N'<h2>Chuẩn bị trước buổi khám</h2><p>Chuẩn bị danh sách câu hỏi và những thông tin muốn trao đổi. Xem lại giờ hẹn và chuyên khoa trước khi đến.</p><p>Bài viết minh họa cho chuyên mục Kiến thức sức khỏe của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-01.jpg', N'Kiến thức sức khỏe', DATEADD(day, -1, CONVERT(datetime, @Today)), 1),
        (2, N'Đọc lịch hẹn trên cổng bệnh nhân', N'Mở mục lịch hẹn của tôi để nhận biết ngày, giờ và trạng thái từng cuộc hẹn. Khi cần thay đổi, hãy kiểm tra các thao tác còn khả dụng.', N'<h2>Đọc lịch hẹn trên cổng bệnh nhân</h2><p>Mở mục lịch hẹn của tôi để nhận biết ngày, giờ và trạng thái từng cuộc hẹn. Khi cần thay đổi, hãy kiểm tra các thao tác còn khả dụng.</p><p>Bài viết minh họa cho chuyên mục Kiến thức sức khỏe của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-02.jpg', N'Kiến thức sức khỏe', DATEADD(day, -2, CONVERT(datetime, @Today)), 1),
        (3, N'Lên kế hoạch cho bữa ăn', N'Thử lập thực đơn theo tổng số người và nguyên liệu có sẵn. Chuẩn bị danh sách mua sắm trước khi đi.', N'<h2>Lên kế hoạch cho bữa ăn</h2><p>Thử lập thực đơn theo tổng số người và nguyên liệu có sẵn. Chuẩn bị danh sách mua sắm trước khi đi.</p><p>Bài viết minh họa cho chuyên mục Dinh dưỡng của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-03.jpg', N'Dinh dưỡng', DATEADD(day, -3, CONVERT(datetime, @Today)), 1),
        (4, N'Ghi chép thói quen ăn uống', N'Ghi lại giờ ăn và các món trong tuần để nhận biết thói quen của mình. Mang ghi chép tới buổi tư vấn nếu phù hợp.', N'<h2>Ghi chép thói quen ăn uống</h2><p>Ghi lại giờ ăn và các món trong tuần để nhận biết thói quen của mình. Mang ghi chép tới buổi tư vấn nếu phù hợp.</p><p>Bài viết minh họa cho chuyên mục Dinh dưỡng của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-04.jpg', N'Dinh dưỡng', DATEADD(day, -4, CONVERT(datetime, @Today)), 1),
        (5, N'Chuẩn bị cho mùa mưa', N'Theo dõi thông báo thời tiết và chuẩn bị áo mưa trước khi di chuyển. Dành thêm thời gian để đến cơ sở đúng giờ.', N'<h2>Chuẩn bị cho mùa mưa</h2><p>Theo dõi thông báo thời tiết và chuẩn bị áo mưa trước khi di chuyển. Dành thêm thời gian để đến cơ sở đúng giờ.</p><p>Bài viết minh họa cho chuyên mục Phòng bệnh của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-05.jpg', N'Phòng bệnh', DATEADD(day, -5, CONVERT(datetime, @Today)), 1),
        (6, N'Thói quen vệ sinh nơi làm việc', N'Sắp xếp chỗ làm, vệ sinh bề mặt dùng chung và rửa tay sau khi sử dụng các khu vực công cộng.', N'<h2>Thói quen vệ sinh nơi làm việc</h2><p>Sắp xếp chỗ làm, vệ sinh bề mặt dùng chung và rửa tay sau khi sử dụng các khu vực công cộng.</p><p>Bài viết minh họa cho chuyên mục Phòng bệnh của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-06.jpg', N'Phòng bệnh', DATEADD(day, -6, CONVERT(datetime, @Today)), 1),
        (7, N'Theo dõi sức khỏe hằng ngày', N'Một bản ghi ngắn về giấc ngủ, vận động và sinh hoạt có thể giúp bạn có thông tin để trao đổi trong buổi tư vấn.', N'<h2>Theo dõi sức khỏe hằng ngày</h2><p>Một bản ghi ngắn về giấc ngủ, vận động và sinh hoạt có thể giúp bạn có thông tin để trao đổi trong buổi tư vấn.</p><p>Bài viết minh họa cho chuyên mục Kiến thức sức khỏe của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-07.jpg', N'Kiến thức sức khỏe', DATEADD(day, -7, CONVERT(datetime, @Today)), 1),
        (8, N'Giới thiệu LEOCare Demo', N'Bản demo gồm ba vai trò và dữ liệu minh họa đặt lịch, khám, kê đơn và quản lý tin tức. Tất cả hồ sơ trên bản demo là dữ liệu giả lập.', N'<h2>Giới thiệu LEOCare Demo</h2><p>Bản demo gồm ba vai trò và dữ liệu minh họa đặt lịch, khám, kê đơn và quản lý tin tức. Tất cả hồ sơ trên bản demo là dữ liệu giả lập.</p><p>Bài viết minh họa cho chuyên mục Tin tức LEOCare của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-08.jpg', N'Tin tức LEOCare', DATEADD(day, -8, CONVERT(datetime, @Today)), 1),
        (9, N'Khám phá các chuyên khoa', N'Danh mục chuyên khoa cho phép người xem tìm bác sĩ theo nhóm dịch vụ và kiểm tra các khung giờ còn trống.', N'<h2>Khám phá các chuyên khoa</h2><p>Danh mục chuyên khoa cho phép người xem tìm bác sĩ theo nhóm dịch vụ và kiểm tra các khung giờ còn trống.</p><p>Bài viết minh họa cho chuyên mục Tin tức LEOCare của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-09.jpg', N'Tin tức LEOCare', DATEADD(day, -9, CONVERT(datetime, @Today)), 1),
        (10, N'Cách gửi yêu cầu hỗ trợ', N'Trang liên hệ cho phép gửi câu hỏi và theo dõi quá trình tiếp nhận trong khu vực quản trị. Vui lòng không nhập dữ liệu thật trên bản demo.', N'<h2>Cách gửi yêu cầu hỗ trợ</h2><p>Trang liên hệ cho phép gửi câu hỏi và theo dõi quá trình tiếp nhận trong khu vực quản trị. Vui lòng không nhập dữ liệu thật trên bản demo.</p><p>Bài viết minh họa cho chuyên mục Tin tức LEOCare của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-10.jpg', N'Tin tức LEOCare', DATEADD(day, -10, CONVERT(datetime, @Today)), 0),
        (11, N'Theo dõi các buổi khám đã qua', N'Khi một buổi khám đã hoàn thành, người dùng demo có thể xem lịch sử tương ứng và phân biệt thông tin đã hoàn tất với các mục còn chờ xử lý.', N'<h2>Theo dõi các buổi khám đã qua</h2><p>Khi một buổi khám đã hoàn thành, người dùng demo có thể xem lịch sử tương ứng và phân biệt thông tin đã hoàn tất với các mục còn chờ xử lý.</p><p>Bài viết minh họa cho chuyên mục Tin tức LEOCare của LEOCare Demo.</p>', N'~/img/Images/demo-news/news-11.jpg', N'Tin tức LEOCare', DATEADD(day, -11, CONVERT(datetime, @Today)), 0);
    SET IDENTITY_INSERT dbo.TinTuc OFF;

    SET IDENTITY_INSERT dbo.LienHe ON;
    INSERT INTO dbo.LienHe (MaLienHe, HoTen, Email, ChuDe, NoiDung, NgayGui, TrangThai)
    VALUES
        (9001, N'Khách liên hệ Minh Họa', N'lienhe@example.com', N'Hỏi về quy trình đặt lịch', N'Liên hệ giả lập dùng để minh họa cách tiếp nhận yêu cầu.', DATEADD(day, -1, CONVERT(datetime, @Today)), 0);
    SET IDENTITY_INSERT dbo.LienHe OFF;

    EXEC sys.sp_updateextendedproperty
        @name = N'LEOCareDemoInstallStage', @value = N'Seeded';
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
