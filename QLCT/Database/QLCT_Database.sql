-- =============================================
-- HE THONG QUAN LY CAY TRONG (QLCT)
-- Script tong hop: Tao Database, Tables va Du lieu mau
-- =============================================

-- =============================================
-- PHAN 1: TAO DATABASE
-- =============================================
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'QLCT')
BEGIN
    CREATE DATABASE QLCT
END
GO

USE QLCT
GO

PRINT N'[1/4] Database QLCT da duoc tao!'
GO

-- =============================================
-- PHAN 2: TAO CAC BANG QUAN TRI HE THONG (8 BANG)
-- =============================================

-- 1. CapHanhChinh
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CapHanhChinh]') AND type in (N'U'))
CREATE TABLE [dbo].[CapHanhChinh]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ten] NVARCHAR(100) NOT NULL
)
GO

-- 2. DonVi
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DonVi]') AND type in (N'U'))
CREATE TABLE [dbo].[DonVi]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ten] NVARCHAR(200) NOT NULL,
    [HanhChinhID] INT NULL,
    [TructhuocID] INT NULL,
    CONSTRAINT [FK_DonVi_CapHanhChinh] FOREIGN KEY ([HanhChinhID]) REFERENCES [dbo].[CapHanhChinh]([ID]),
    CONSTRAINT [FK_DonVi_DonViCha] FOREIGN KEY ([TructhuocID]) REFERENCES [dbo].[DonVi]([ID])
)
GO

-- 3. HoSo
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HoSo]') AND type in (N'U'))
CREATE TABLE [dbo].[HoSo]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [HoTen] NVARCHAR(150) NOT NULL,
    [NgaySinh] DATE NULL,
    [DonViID] INT NULL,
    [Email] NVARCHAR(150) NULL,
    [ChucNang] NVARCHAR(100) NULL,
    [Exit] BIT DEFAULT 1,
    CONSTRAINT [FK_HoSo_DonVi] FOREIGN KEY ([DonViID]) REFERENCES [dbo].[DonVi]([ID])
)
GO

-- 4. TaiKhoan
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TaiKhoan]') AND type in (N'U'))
CREATE TABLE [dbo].[TaiKhoan]
(
    [TenDangNhap] NVARCHAR(100) PRIMARY KEY,
    [MatKhau] NVARCHAR(255) NOT NULL,
    [TrangThai] INT DEFAULT 1,
    [HoSoID] INT NULL,
    CONSTRAINT [FK_TaiKhoan_HoSo] FOREIGN KEY ([HoSoID]) REFERENCES [dbo].[HoSo]([ID])
)
GO

-- 5. Quyen
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Quyen]') AND type in (N'U'))
CREATE TABLE [dbo].[Quyen]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Them] BIT DEFAULT 0,
    [Xoa] BIT DEFAULT 0,
    [Sua] BIT DEFAULT 0,
    [XemLichSu] BIT DEFAULT 0,
    [Exit] BIT DEFAULT 1
)
GO

-- 6. Quyen_TaiKhoan
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Quyen_TaiKhoan]') AND type in (N'U'))
CREATE TABLE [dbo].[Quyen_TaiKhoan]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [TaiKhoanID] NVARCHAR(100) NOT NULL,
    [QuyenID] INT NOT NULL,
    CONSTRAINT [FK_QuyenTaiKhoan_TaiKhoan] FOREIGN KEY ([TaiKhoanID]) REFERENCES [dbo].[TaiKhoan]([TenDangNhap]),
    CONSTRAINT [FK_QuyenTaiKhoan_Quyen] FOREIGN KEY ([QuyenID]) REFERENCES [dbo].[Quyen]([ID]),
    CONSTRAINT [UQ_QuyenTaiKhoan] UNIQUE ([TaiKhoanID], [QuyenID])
)
GO

-- 7. LichSuDangNhap
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LichSuDangNhap]') AND type in (N'U'))
CREATE TABLE [dbo].[LichSuDangNhap]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [TaiKhoanID] NVARCHAR(100) NOT NULL,
    [ThoiDiemDN] DATETIME NOT NULL,
    [ThoiDiemDX] DATETIME NULL,
    CONSTRAINT [FK_LichSuDangNhap_TaiKhoan] FOREIGN KEY ([TaiKhoanID]) REFERENCES [dbo].[TaiKhoan]([TenDangNhap])
)
GO

-- 8. LichSuThaoTac
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LichSuThaoTac]') AND type in (N'U'))
CREATE TABLE [dbo].[LichSuThaoTac]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [TaiKhoanID] NVARCHAR(100) NOT NULL,
    [ThaoTac] NVARCHAR(100) NOT NULL,
    [GiaTriCu] NVARCHAR(MAX) NULL,
    [GiaTriMoi] NVARCHAR(MAX) NULL,
    [LichSuID] INT NULL,
    CONSTRAINT [FK_LichSuThaoTac_TaiKhoan] FOREIGN KEY ([TaiKhoanID]) REFERENCES [dbo].[TaiKhoan]([TenDangNhap]),
    CONSTRAINT [FK_LichSuThaoTac_LichSuDangNhap] FOREIGN KEY ([LichSuID]) REFERENCES [dbo].[LichSuDangNhap]([ID])
)
GO

PRINT N'[2/4] Da tao 8 bang Quan tri he thong!'
GO

-- =============================================
-- PHAN 3: TAO CAC BANG TRONG TROT (10 BANG)
-- =============================================

-- 9. VungTrong
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[VungTrong]') AND type in (N'U'))
CREATE TABLE [dbo].[VungTrong]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ten] NVARCHAR(200) NOT NULL,
    [DiaChi] NVARCHAR(500) NULL,
    [LienHe] NVARCHAR(100) NULL,
    [QuyMo] NVARCHAR(100) NULL
)
GO

-- 10. LoaiCoSo
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LoaiCoSo]') AND type in (N'U'))
CREATE TABLE [dbo].[LoaiCoSo]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [LoaiHinh] NVARCHAR(200) NOT NULL
)
GO

-- 11. DonViCoSo
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DonViCoSo]') AND type in (N'U'))
CREATE TABLE [dbo].[DonViCoSo]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ten] NVARCHAR(200) NOT NULL,
    [TieuChuan] NVARCHAR(200) NULL,
    [VungTrongID] INT NULL,
    [ToaDo] NVARCHAR(100) NULL,
    CONSTRAINT [FK_DonViCoSo_VungTrong] FOREIGN KEY ([VungTrongID]) REFERENCES [dbo].[VungTrong]([ID])
)
GO

-- 12. ChucNangCoSo (Bang trung gian: LoaiCoSo - DonViCoSo)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ChucNangCoSo]') AND type in (N'U'))
CREATE TABLE [dbo].[ChucNangCoSo]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [LoaiHinhID] INT NOT NULL,
    [DonViCoSoID] INT NOT NULL,
    CONSTRAINT [FK_ChucNangCoSo_LoaiCoSo] FOREIGN KEY ([LoaiHinhID]) REFERENCES [dbo].[LoaiCoSo]([ID]),
    CONSTRAINT [FK_ChucNangCoSo_DonViCoSo] FOREIGN KEY ([DonViCoSoID]) REFERENCES [dbo].[DonViCoSo]([ID])
)
GO

-- 13. SinhVatGayHai
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SinhVatGayHai]') AND type in (N'U'))
CREATE TABLE [dbo].[SinhVatGayHai]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ten] NVARCHAR(200) NOT NULL,
    [MoTa] NVARCHAR(MAX) NULL
)
GO

-- 14. TuoiSauCapDo
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[TuoiSauCapDo]') AND type in (N'U'))
CREATE TABLE [dbo].[TuoiSauCapDo]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Loai] NVARCHAR(100) NULL,
    [VongDoi] NVARCHAR(100) NULL,
    [MoTa] NVARCHAR(MAX) NULL,
    [SinhVatID] INT NULL,
    CONSTRAINT [FK_TuoiSauCapDo_SinhVat] FOREIGN KEY ([SinhVatID]) REFERENCES [dbo].[SinhVatGayHai]([ID])
)
GO

-- 15. SinhVatGayHai_VungTrong (Bang trung gian)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SinhVatGayHai_VungTrong]') AND type in (N'U'))
CREATE TABLE [dbo].[SinhVatGayHai_VungTrong]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [SinhVatID] INT NOT NULL,
    [VungTrongID] INT NOT NULL,
    CONSTRAINT [FK_SVGH_VT_SinhVat] FOREIGN KEY ([SinhVatID]) REFERENCES [dbo].[SinhVatGayHai]([ID]),
    CONSTRAINT [FK_SVGH_VT_VungTrong] FOREIGN KEY ([VungTrongID]) REFERENCES [dbo].[VungTrong]([ID])
)
GO

-- 16. LoaiSanPham
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LoaiSanPham]') AND type in (N'U'))
CREATE TABLE [dbo].[LoaiSanPham]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ten] NVARCHAR(200) NOT NULL
)
GO

-- 17. SanPham
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SanPham]') AND type in (N'U'))
CREATE TABLE [dbo].[SanPham]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [Ten] NVARCHAR(200) NOT NULL,
    [LoaiSanPhamID] INT NULL,
    CONSTRAINT [FK_SanPham_LoaiSanPham] FOREIGN KEY ([LoaiSanPhamID]) REFERENCES [dbo].[LoaiSanPham]([ID])
)
GO

-- 18. SanPham_CoSo (Bang trung gian: DonViCoSo - LoaiSanPham)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SanPham_CoSo]') AND type in (N'U'))
CREATE TABLE [dbo].[SanPham_CoSo]
(
    [ID] INT IDENTITY(1,1) PRIMARY KEY,
    [DonViCoSoID] INT NOT NULL,
    [LoaiSanPhamID] INT NOT NULL,
    CONSTRAINT [FK_SanPhamCoSo_DonViCoSo] FOREIGN KEY ([DonViCoSoID]) REFERENCES [dbo].[DonViCoSo]([ID]),
    CONSTRAINT [FK_SanPhamCoSo_LoaiSanPham] FOREIGN KEY ([LoaiSanPhamID]) REFERENCES [dbo].[LoaiSanPham]([ID])
)
GO

PRINT N'[3/4] Da tao 10 bang Trong trot!'
GO

-- =============================================
-- PHAN 4: DU LIEU MAU
-- =============================================

-- Cap hanh chinh
INSERT INTO [dbo].[CapHanhChinh] ([Ten]) VALUES
(N'Tinh/Thanh pho'), (N'Quan/Huyen'), (N'Phuong/Xa')
GO

-- Don vi - Cap Tinh
INSERT INTO [dbo].[DonVi] ([Ten], [HanhChinhID], [TructhuocID]) VALUES
(N'Tinh Dak Lak', 1, NULL), (N'Tinh Gia Lai', 1, NULL), (N'Tinh Lam Dong', 1, NULL)
GO

-- Don vi - Cap Huyen
INSERT INTO [dbo].[DonVi] ([Ten], [HanhChinhID], [TructhuocID]) VALUES
(N'TP. Buon Ma Thuot', 2, 1), (N'Huyen Krong Pak', 2, 1), (N'Huyen Ea Kar', 2, 1),
(N'TP. Pleiku', 2, 2), (N'Huyen Chu Se', 2, 2),
(N'TP. Da Lat', 2, 3), (N'Huyen Lac Duong', 2, 3)
GO

-- Don vi - Cap Xa
INSERT INTO [dbo].[DonVi] ([Ten], [HanhChinhID], [TructhuocID]) VALUES
(N'Phuong Tan Loi', 3, 4), (N'Phuong Thanh Cong', 3, 4), (N'Phuong Tan An', 3, 4),
(N'Xa Ea Kly', 3, 5), (N'Xa Ea Phe', 3, 5), (N'Xa Ea Sar', 3, 6),
(N'Phuong Yen Do', 3, 7), (N'Xa Ia Blang', 3, 8),
(N'Phuong 1', 3, 9), (N'Phuong 2', 3, 9), (N'Xa Lat', 3, 10)
GO

-- Ho so
INSERT INTO [dbo].[HoSo] ([HoTen], [NgaySinh], [DonViID], [Email], [ChucNang], [Exit]) VALUES
(N'Nguyen Van Admin', '1985-05-15', 4, N'admin@qlct.vn', N'Quan tri vien', 1),
(N'Tran Thi Huong', '1990-08-20', 4, N'huong.tt@qlct.vn', N'Can bo ky thuat', 1),
(N'Le Minh Tuan', '1988-03-10', 5, N'tuan.lm@qlct.vn', N'Can bo ky thuat', 1),
(N'Hoang Duc Anh', '1987-01-30', 4, N'anh.hd@qlct.vn', N'Truong phong', 1)
GO

-- Tai khoan (Password: 123456 - MD5 hash)
INSERT INTO [dbo].[TaiKhoan] ([TenDangNhap], [MatKhau], [TrangThai], [HoSoID]) VALUES
(N'admin', N'e10adc3949ba59abbe56e057f20f883e', 1, 1),
(N'huongtt', N'e10adc3949ba59abbe56e057f20f883e', 1, 2),
(N'tuanlm', N'e10adc3949ba59abbe56e057f20f883e', 1, 3),
(N'anhhd', N'e10adc3949ba59abbe56e057f20f883e', 1, 4)
GO

-- Quyen
INSERT INTO [dbo].[Quyen] ([Them], [Xoa], [Sua], [XemLichSu], [Exit]) VALUES
(1, 1, 1, 1, 1),
(1, 0, 1, 1, 1),
(1, 0, 1, 0, 1)
GO

-- Phan quyen
INSERT INTO [dbo].[Quyen_TaiKhoan] ([TaiKhoanID], [QuyenID]) VALUES
(N'admin', 1), (N'anhhd', 2), (N'huongtt', 3), (N'tuanlm', 3)
GO

-- Lich su Dang nhap
INSERT INTO [dbo].[LichSuDangNhap] ([TaiKhoanID], [ThoiDiemDN], [ThoiDiemDX]) VALUES
(N'admin', '2024-01-15 08:30:00', '2024-01-15 17:30:00'),
(N'admin', '2024-01-17 08:00:00', NULL)
GO

-- Lich su thao tac
INSERT INTO [dbo].[LichSuThaoTac] ([TaiKhoanID], [ThaoTac], [GiaTriCu], [GiaTriMoi], [LichSuID]) VALUES
(N'admin', N'Them moi', NULL, N'{"HoTen":"Tran Thi Huong"}', 1)
GO

-- Vung trong
INSERT INTO [dbo].[VungTrong] ([Ten], [DiaChi], [LienHe], [QuyMo]) VALUES
(N'Vung trong ca phe Buon Ma Thuot', N'TP. Buon Ma Thuot, Dak Lak', N'0262.123.456', N'500 ha'),
(N'Vung trong rau Da Lat', N'TP. Da Lat, Lam Dong', N'0263.789.012', N'200 ha'),
(N'Vung trong ho tieu Chu Se', N'Huyen Chu Se, Gia Lai', N'0269.345.678', N'300 ha'),
(N'Vung trong sau rieng Krong Pak', N'Huyen Krong Pak, Dak Lak', N'0262.456.789', N'150 ha')
GO

-- Loai co so
INSERT INTO [dbo].[LoaiCoSo] ([LoaiHinh]) VALUES
(N'Co so san xuat phan bon'),
(N'Co so buon ban phan bon'),
(N'Co so san xuat thuoc BVTV'),
(N'Co so buon ban thuoc BVTV'),
(N'Co so du dieu kien VietGAP')
GO

-- Don vi co so
INSERT INTO [dbo].[DonViCoSo] ([Ten], [TieuChuan], [VungTrongID], [ToaDo]) VALUES
(N'Cong ty TNHH Phan bon Dak Lak', N'ISO 9001:2015', 1, N'12.6789, 108.0378'),
(N'HTX Rau sach Da Lat', N'VietGAP', 2, N'11.9404, 108.4583'),
(N'Cua hang Thuoc BVTV Chu Se', N'Du dieu kien', 3, N'13.7123, 108.0821'),
(N'Trang trai Sau rieng Krong Pak', N'GlobalGAP', 4, N'12.8456, 108.2345'),
(N'Cong ty CP Thuoc BVTV Tay Nguyen', N'ISO 14001', 1, N'12.6500, 108.0500')
GO

-- Chuc nang co so
INSERT INTO [dbo].[ChucNangCoSo] ([LoaiHinhID], [DonViCoSoID]) VALUES
(1, 1), (2, 1),
(5, 2),
(4, 3),
(5, 4),
(3, 5), (4, 5)
GO

-- Sinh vat gay hai
INSERT INTO [dbo].[SinhVatGayHai] ([Ten], [MoTa]) VALUES
(N'Rep sap', N'Gay hai tren cay ca phe, ho tieu'),
(N'Sau duc than', N'Gay hai tren cay ca phe, sau rieng'),
(N'Bo tri', N'Gay hai tren rau mau'),
(N'Nam Phytophthora', N'Gay benh thoi re tren ho tieu, sau rieng'),
(N'Sau cuon la', N'Gay hai tren lua, rau')
GO

-- Tuoi sau, cap do
INSERT INTO [dbo].[TuoiSauCapDo] ([Loai], [VongDoi], [MoTa], [SinhVatID]) VALUES
(N'Trung', N'3-5 ngay', N'Giai doan trung', 1),
(N'Au trung', N'7-10 ngay', N'Giai doan au trung gay hai', 1),
(N'Truong thanh', N'15-20 ngay', N'Giai doan sinh san', 1),
(N'Sau non', N'10-15 ngay', N'Giai doan sau non duc than', 2),
(N'Nhong', N'7-10 ngay', N'Giai doan nhong', 2)
GO

-- Sinh vat gay hai - Vung trong
INSERT INTO [dbo].[SinhVatGayHai_VungTrong] ([SinhVatID], [VungTrongID]) VALUES
(1, 1), (2, 1),
(3, 2), (5, 2),
(1, 3), (4, 3),
(2, 4), (4, 4)
GO

-- Loai san pham
INSERT INTO [dbo].[LoaiSanPham] ([Ten]) VALUES
(N'Phan bon huu co'),
(N'Phan bon vo co'),
(N'Thuoc tru sau'),
(N'Thuoc tru benh'),
(N'Thuoc tru co'),
(N'Giong cay trong')
GO

-- San pham
INSERT INTO [dbo].[SanPham] ([Ten], [LoaiSanPhamID]) VALUES
(N'Phan huu co vi sinh', 1),
(N'Phan NPK 16-16-8', 2),
(N'Phan DAP', 2),
(N'Thuoc tru sau Regent', 3),
(N'Thuoc tru benh Ridomil', 4),
(N'Thuoc tru co Gramoxone', 5),
(N'Giong ca phe TR4', 6),
(N'Giong sau rieng Monthong', 6)
GO

-- San pham - Co so
INSERT INTO [dbo].[SanPham_CoSo] ([DonViCoSoID], [LoaiSanPhamID]) VALUES
(1, 1), (1, 2),
(3, 3), (3, 4),
(5, 3), (5, 4), (5, 5)
GO

PRINT N'[4/4] Da chen du lieu mau thanh cong!'
PRINT N''
PRINT N'=========================================='
PRINT N'HOAN TAT!'
PRINT N'- Quan tri he thong: 8 bang'
PRINT N'- Trong trot: 10 bang'
PRINT N'- Tong cong: 18 bang'
PRINT N'- Tai khoan: admin / 123456'
PRINT N'=========================================='
GO
