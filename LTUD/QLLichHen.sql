CREATE DATABASE QLLichHen;
GO
USE QLLichHen;
GO

CREATE TABLE tblTaiKhoan (
    TenDN       NVARCHAR(20)   NOT NULL PRIMARY KEY,
    MatKhau     NVARCHAR(20)   NOT NULL,
    HoTen       NVARCHAR(50),
    VaiTro      NVARCHAR(20)
);

CREATE TABLE tblBacSi (
    MaBS        NCHAR(10)      NOT NULL PRIMARY KEY,
    TenBS       NVARCHAR(50),
    GioiTinh    NVARCHAR(5),
    ChuyenKhoa  NVARCHAR(50),
    Dienthoai   NCHAR(10)
);

CREATE TABLE tblBenhNhan (
    MaBN        NCHAR(10)      NOT NULL PRIMARY KEY,
    TenBN       NVARCHAR(50),
    NamSinh     INT,
    GioiTinh    NVARCHAR(5),
    Diachi      NVARCHAR(100),
    Dienthoai   NCHAR(10)
);

CREATE TABLE tblLichHen (
    MaLH        NCHAR(10)      NOT NULL PRIMARY KEY,
    MaBN        NCHAR(10)      REFERENCES tblBenhNhan(MaBN),
    MaBS        NCHAR(10)      REFERENCES tblBacSi(MaBS),
    NgayKham    DATETIME,
    GioKham     NVARCHAR(5),
    LyDo        NVARCHAR(200),
    TrangThai   NVARCHAR(20)
);
GO

INSERT INTO tblTaiKhoan VALUES (N'admin', N'123', N'Quản trị viên', N'Quản trị');
INSERT INTO tblTaiKhoan VALUES (N'letan', N'123', N'Nhân viên lễ tân', N'Lễ tân');

INSERT INTO tblBacSi VALUES (N'BS001', N'Nguyễn Văn Hùng', N'Nam', N'Nội tổng quát', N'0912345678');
INSERT INTO tblBacSi VALUES (N'BS002', N'Trần Thị Mai', N'Nữ', N'Nhi', N'0913456789');
INSERT INTO tblBacSi VALUES (N'BS003', N'Lê Minh Tuấn', N'Nam', N'Tai mũi họng', N'0914567890');
INSERT INTO tblBacSi VALUES (N'BS004', N'Phạm Thu Hà', N'Nữ', N'Răng hàm mặt', N'0915678901');

INSERT INTO tblBenhNhan VALUES (N'BN001', N'Huỳnh Thị Lan', 1995, N'Nữ', N'TP. Trà Vinh', N'0901111222');
INSERT INTO tblBenhNhan VALUES (N'BN002', N'Đặng Văn Nam', 1968, N'Nam', N'Châu Thành - Trà Vinh', N'0902222333');
INSERT INTO tblBenhNhan VALUES (N'BN003', N'Nguyễn Gia Huy', 2019, N'Nam', N'Càng Long - Trà Vinh', N'0903333444');
INSERT INTO tblBenhNhan VALUES (N'BN004', N'Lý Ngọc Hân', 2001, N'Nữ', N'Cầu Kè - Trà Vinh', N'0904444555');
INSERT INTO tblBenhNhan VALUES (N'BN005', N'Trương Minh Khoa', 1987, N'Nam', N'Tiểu Cần - Trà Vinh', N'0905555666');

INSERT INTO tblLichHen VALUES (N'LH001', N'BN002', N'BS001', '2026-12-10', N'08:00', N'Tái khám huyết áp', N'Chờ khám');
INSERT INTO tblLichHen VALUES (N'LH002', N'BN003', N'BS002', '2026-12-10', N'09:00', N'Ho, sốt nhẹ', N'Chờ khám');
INSERT INTO tblLichHen VALUES (N'LH003', N'BN004', N'BS003', '2026-12-08', N'14:00', N'Nghẹt mũi', N'Đã khám');
INSERT INTO tblLichHen VALUES (N'LH004', N'BN001', N'BS004', '2026-12-07', N'15:00', N'Đau răng', N'Đã hủy');
GO

SELECT * FROM tblLichHen;