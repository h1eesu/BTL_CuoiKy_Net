-- SQL Server | reconstructed from report section 2.4 (12 tables)
-- Run using SSMS. Creates a new database; does not drop or overwrite existing tables.
IF DB_ID(N'CoffeeStoreManagementSystem') IS NULL
    CREATE DATABASE CoffeeStoreManagementSystem;
GO
USE CoffeeStoreManagementSystem;
GO
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.tblLoai', N'U') IS NOT NULL
BEGIN
    PRINT N'Cơ sở dữ liệu đã được khởi tạo. Không ghi đè.';
    RETURN;
END;
BEGIN TRY
BEGIN TRANSACTION;
CREATE TABLE dbo.tblLoai (
    MaLoai varchar(10) PRIMARY KEY,
    TenLoai nvarchar(50) NOT NULL
);

CREATE TABLE dbo.tblQue (
    MaQue varchar(10) PRIMARY KEY,
    TenQue nvarchar(100) NOT NULL
);

CREATE TABLE dbo.tblCongDung (
    MaCongDung varchar(10) PRIMARY KEY,
    TenCongDung nvarchar(50) NOT NULL
);

CREATE TABLE dbo.tblKhachhang (
    MaKH varchar(10) PRIMARY KEY,
    TenKH nvarchar(50) NOT NULL,
    DiaChi nvarchar(100) NOT NULL,
    SDT varchar(15) NOT NULL
);

CREATE TABLE dbo.tblNhacungcap (
    MaNCC varchar(10) PRIMARY KEY,
    TenNCC nvarchar(100) NOT NULL,
    DiaChi nvarchar(100) NOT NULL,
    SDT varchar(15) NOT NULL
);

CREATE TABLE dbo.tblNhanvien (
    MaNV varchar(10) PRIMARY KEY,
    TenNV nvarchar(50) NOT NULL,
    NgaySinh date NOT NULL,
    GioiTinh nvarchar(5) NOT NULL,
    SDT varchar(15) NOT NULL,
    MaQue varchar(10) NOT NULL REFERENCES dbo.tblQue(MaQue),
    DiaChi nvarchar(100) NOT NULL
);

CREATE TABLE dbo.tblSanpham (
    MaSP varchar(10) PRIMARY KEY,
    TenSP nvarchar(50) NOT NULL,
    MaLoai varchar(10) NOT NULL REFERENCES dbo.tblLoai(MaLoai),
    GiaNhap decimal(18,2) NOT NULL DEFAULT 0 CHECK (GiaNhap >= 0),
    GiaBan decimal(18,2) NOT NULL DEFAULT 0 CHECK (GiaBan >= 0),
    SoLuong int NOT NULL DEFAULT 0 CHECK (SoLuong >= 0),
    MaCongDung varchar(10) NOT NULL REFERENCES dbo.tblCongDung(MaCongDung),
    HinhAnh nvarchar(1024) NOT NULL DEFAULT N''
);

CREATE TABLE dbo.tblHoaDonBan (
    MaHDB varchar(15) PRIMARY KEY,
    NgayBan date NOT NULL,
    MaNV varchar(10) NOT NULL REFERENCES dbo.tblNhanvien(MaNV),
    MaKH varchar(10) NOT NULL REFERENCES dbo.tblKhachhang(MaKH),
    TongTien decimal(18,2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0)
);

CREATE TABLE dbo.tblHoaDonNhap (
    MaHDN varchar(15) PRIMARY KEY,
    NgayNhap date NOT NULL,
    MaNV varchar(10) NOT NULL REFERENCES dbo.tblNhanvien(MaNV),
    MaNCC varchar(10) NOT NULL REFERENCES dbo.tblNhacungcap(MaNCC),
    TongTien decimal(18,2) NOT NULL DEFAULT 0 CHECK (TongTien >= 0)
);

CREATE TABLE dbo.tblChiTietHDB (
    MaHDB varchar(15) NOT NULL REFERENCES dbo.tblHoaDonBan(MaHDB),
    MaSP varchar(10) NOT NULL REFERENCES dbo.tblSanpham(MaSP),
    SoLuong int NOT NULL CHECK (SoLuong > 0),
    DonGia decimal(18,2) NOT NULL CHECK (DonGia >= 0),
    GiaVon decimal(18,2) NOT NULL CHECK (GiaVon >= 0),
    KhuyenMai decimal(5,2) NOT NULL DEFAULT 0 CHECK (KhuyenMai BETWEEN 0 AND 100),
    ThanhTien AS CONVERT(decimal(18,2), ROUND(SoLuong * DonGia * (1 - KhuyenMai/100.0), 2)) PERSISTED,
    RecordedAt datetime2(7) NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT PK_CTHDB PRIMARY KEY (MaHDB,MaSP)
);

CREATE TABLE dbo.tblChiTietHDN (
    MaHDN varchar(15) NOT NULL REFERENCES dbo.tblHoaDonNhap(MaHDN),
    MaSP varchar(10) NOT NULL REFERENCES dbo.tblSanpham(MaSP),
    SoLuong int NOT NULL CHECK (SoLuong > 0),
    DonGia decimal(18,2) NOT NULL CHECK (DonGia >= 0),
    KhuyenMai decimal(5,2) NOT NULL DEFAULT 0 CHECK (KhuyenMai BETWEEN 0 AND 100),
    ThanhTien AS CONVERT(decimal(18,2), ROUND(SoLuong * DonGia * (1 - KhuyenMai/100.0), 2)) PERSISTED,
    GiaNhapTruoc decimal(18,2) NOT NULL CHECK (GiaNhapTruoc >= 0),
    GiaBanTruoc decimal(18,2) NOT NULL CHECK (GiaBanTruoc >= 0),
    RecordedAt datetime2(7) NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT PK_CTHDN PRIMARY KEY (MaHDN,MaSP)
);

CREATE TABLE dbo.tblTaiKhoan (
    TenTaiKhoan varchar(50) PRIMARY KEY,
    MatKhau varchar(200) NOT NULL
);
CREATE SEQUENCE dbo.SeqHoaDon AS bigint START WITH 1 INCREMENT BY 1 MAXVALUE 999999999999 NO CYCLE;
CREATE INDEX IX_HDB_NgayBan ON dbo.tblHoaDonBan(NgayBan) INCLUDE(TongTien);
CREATE INDEX IX_HDN_NgayNhap ON dbo.tblHoaDonNhap(NgayNhap) INCLUDE(TongTien);
CREATE INDEX IX_CTHDB_MaSP ON dbo.tblChiTietHDB(MaSP,MaHDB);
CREATE INDEX IX_CTHDN_MaSP ON dbo.tblChiTietHDN(MaSP,MaHDN);
-- Minimal, synthetic demo data, not original production records.
INSERT dbo.tblLoai VALUES ('L01',N'Cà phê');
INSERT dbo.tblQue VALUES ('Q01',N'Hà Nội');
INSERT dbo.tblCongDung VALUES ('CD01',N'Đồ uống');
INSERT dbo.tblKhachhang VALUES ('KH01',N'Khách lẻ',N'Hà Nội','0000000000');
INSERT dbo.tblNhacungcap VALUES ('NCC01',N'Nhà cung cấp mẫu',N'Hà Nội','0000000000');
INSERT dbo.tblNhanvien(MaNV,TenNV,NgaySinh,GioiTinh,SDT,MaQue,DiaChi)
VALUES ('NV01',N'Nhân viên mẫu','2000-01-01',N'Nam','0000000000','Q01',N'Hà Nội');
INSERT dbo.tblSanpham(MaSP,TenSP,MaLoai,GiaNhap,GiaBan,SoLuong,MaCongDung,HinhAnh)
VALUES ('SP01',N'Cà phê mẫu','L01',0,0,0,'CD01',N'');
INSERT dbo.tblTaiKhoan VALUES ('demo','120000:u9cNhManjqAN/jiHWCjWuQ==:C+RbrIybl54l5y1mjE8iQBSTbauy5izGkcQvXwjhTWI=');
COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK;
    THROW;
END CATCH;
GO
