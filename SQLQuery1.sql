USE master;
GO

ALTER DATABASE website SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE IF EXISTS website;
GO

CREATE DATABASE website;
GO

USE website;
GO

-- =========================================
-- 1. TẠO BẢNG CHUDE
-- =========================================
CREATE TABLE TAIKHOAN (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TaiKhoan NVARCHAR(100) NOT NULL,
    MatKhau NVARCHAR(100) NOT NULL,
	Email NVARCHAR(100) NOT NULL,
    LoaiTK INT NOT NULL,   -- 1 = Ứng viên, 2 = Nhà tuyển dụng
    MaUV INT NULL,
    MaCT INT NULL
);

CREATE TABLE CHUDE (
    MaChuDe INT IDENTITY(1,1) PRIMARY KEY,
    TenChuDe NVARCHAR(200) NOT NULL,
	HinhAnh NVARCHAR(255) NULL
);

CREATE TABLE CONGTY (
    MaCT INT IDENTITY(1,1) PRIMARY KEY,
    TenCT NVARCHAR(255) NOT NULL,
    DiaChi NVARCHAR(300),
    Email NVARCHAR(255),
    SDT VARCHAR(20),
    Logo NVARCHAR(255),
    MoTa NVARCHAR(MAX),
	Website NVARCHAR(255),
    LuotXem INT NOT NULL DEFAULT 0,
	DichVu NVARCHAR(100) NULL
);

CREATE TABLE UNGVIEN (
    MaUV INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(255) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    SDT VARCHAR(20),
    DiaChi NVARCHAR(255),
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    HocVan NVARCHAR(255),
    KinhNghiem NVARCHAR(MAX),
    KyNang NVARCHAR(MAX),
    CV NVARCHAR(255),
    NgayTao DATETIME DEFAULT GETDATE(),
	DichVu NVARCHAR(100) NULL
);

CREATE TABLE VIECLAM (
    MaVL INT IDENTITY(1,1) PRIMARY KEY,
    TieuDe NVARCHAR(255) NOT NULL,
    MaCT INT NOT NULL,
    MaChuDe INT NOT NULL,
    DiaDiem NVARCHAR(255),
    Luong NVARCHAR(100),
    Mota NVARCHAR(MAX),
    YeuCau NVARCHAR(MAX),
    HanNop DATE,
    NgayDang DATETIME DEFAULT GETDATE(),
    IsHot BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_VIECLAM_CONGTY FOREIGN KEY (MaCT) REFERENCES CONGTY(MaCT),
    CONSTRAINT FK_VIECLAM_CHUDE FOREIGN KEY (MaChuDe) REFERENCES CHUDE(MaChuDe)
);

CREATE TABLE NOPHOSO (
    MaNop INT IDENTITY(1,1) PRIMARY KEY,
    MaUV INT NOT NULL,
    MaVL INT NOT NULL,
    NgayNop DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(50) DEFAULT N'Chờ duyệt',
    CONSTRAINT FK_NOPHOSO_UNGVIEN FOREIGN KEY (MaUV) REFERENCES UNGVIEN(MaUV),
    CONSTRAINT FK_NOPHOSO_VIECLAM FOREIGN KEY (MaVL) REFERENCES VIECLAM(MaVL)
);

CREATE TABLE TINTUC (
    MaTin INT IDENTITY(1,1) PRIMARY KEY,
    TieuDe NVARCHAR(255) NOT NULL,
    HinhAnh NVARCHAR(255),
    NoiDung NVARCHAR(MAX),
    NgayDang DATETIME DEFAULT GETDATE(),
	LinkBaiViet NVARCHAR(500) NULL
);

CREATE TABLE DICHVU
(
    MaDichVu INT IDENTITY(1,1) PRIMARY KEY,
    TenGoi NVARCHAR(100) NOT NULL,
    GiaUngVien DECIMAL(18,0) NOT NULL,
    GiaNhaTuyenDung DECIMAL(18,0) NOT NULL,
    MoTa NVARCHAR(500) NULL
);

CREATE TABLE ADMINS (
    AdminId INT IDENTITY PRIMARY KEY,
    UserName NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL
);
CREATE TABLE VisitLog (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    AccessTime DATETIME NOT NULL,
    IPAddress NVARCHAR(255) NULL,
    UserAgent NVARCHAR(MAX) NULL
);

-- Tạo bảng Review
CREATE TABLE Reviews (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    Rating INT NOT NULL,
    Comment NVARCHAR(MAX) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

-- ========================
-- 3. CHÈN DỮ LIỆU MẪU
-- ========================

-- CHUDE
INSERT INTO CHUDE (TenChuDe, HinhAnh) VALUES
(N'CNTT - Phần mềm', N'it.jpg'),
(N'Kinh doanh - Bán hàng', N'kinhdoanh.jpg'),
(N'Marketing - Truyền thông', N'marketing.jpg'),
(N'Kế toán - Tài chính', N'ketoan.jpg'),
(N'Ngân hàng', N'nganhang.jpg'),
(N'Logistics - Xuất nhập khẩu', N'logictic.jpg'),
(N'Kỹ thuật - Cơ khí', N'kythuat.jpg'),
(N'Xây dựng', N'xaydung.jpg'),
(N'Nhân sự', N'nhansu.jpg'),
(N'Giáo dục - Đào tạo', N'giaoduc.jpg'),
(N'Thiết kế - Đồ họa', N'dohoa.jpg'),
(N'Nội thất - Kiến trúc', N'noithat.jpg'),
(N'QA - QC', N'qaqc.jpg'),
(N'Chăm sóc khách hàng', N'chamsockhachhang.jpg'),
(N'Sản xuất - Công nghiệp', N'sxcn.jpg'),
(N'Bảo trì - Sửa chữa', N'baotri.jpg'),
(N'Du lịch - Nhà hàng - KS', N'dulich.jpg'),
(N'Nông nghiệp', N'nongnghiep.jpg'),
(N'Y tế - Sức khỏe', N'yte.jpg'),
(N'Luật - Pháp chế', N'luat.jpg');

-- CONGTY
INSERT INTO CONGTY (TenCT, DiaChi, Email, SDT, Logo, MoTa, Website) VALUES
(N'Công ty TNHH Phần mềm Sao Việt', N'Quận 1, TP.HCM', 'contact@saovietsoft.com', '0901123456', N'saoviet.jpg', N'Phát triển phần mềm doanh nghiệp.', N'https://saovietgroup.com.vn/'),
(N'Tập đoàn Hòa Bình', N'Quận Bình Thạnh, TP.HCM', 'info@hoabinh.com', '0902987654', N'hoabinh.jpg', N'Tập đoàn xây dựng hàng đầu Việt Nam.', N'https://hbcg.vn/'),
(N'Công ty TNHH Minh Khang', N'TP. Thủ Dầu Một, Bình Dương', 'hr@minhkhang.vn', '0968452311', N'minhkhang.jpg', N'Dịch vụ thương mại và logistics.', N'https://minhkhang.com.vn/'), -- Đã thay Cầu Giấy, Hà Nội
(N'Ngân hàng Á Châu (ACB)', N'Quận 3, TP.HCM', 'tuyendung@acb.com.vn', '02838247247', N'acb.jpg', N'Ngân hàng TMCP hàng đầu.', N'https://acb.com.vn/'),
(N'Công ty FPT Software', N'Quận 7, TP.HCM', 'fsoft@fpt.com', '02873009988', N'fpt.jpg', N'Gia công phần mềm toàn cầu.', N'https://fptsoftware.com/'),
(N'Viettel Group', N'TP. Biên Hòa, Đồng Nai', 'contact@viettel.com.vn', '18008098', N'viettel.jpg', N'Tập đoàn viễn thông lớn nhất VN.', N'https://viettel.com.vn/vi/'), -- Đã thay Hà Đông, Hà Nội
(N'PNJ', N'Tân Bình, TP.HCM', 'jobs@pnj.com.vn', '02839951703', N'pnj.jpg', N'Chuỗi bán lẻ trang sức.', N'https://www.pnj.com.vn/'),
(N'VinaCapital', N'Quận 1, TP.HCM', 'contact@vinacapital.vn', '02839111111', N'vina.jpg', N'Quỹ đầu tư uy tín.', N'https://vinacapital.com/vi/'),
(N'Grab Việt Nam', N'Quận 10, TP.HCM', 'vn.hr@grab.com', '02871087575', N'grab.jpg', N'Công nghệ giao vận.', N'https://www.grab.com/vn/'),
(N'Tiki Corporation', N'Quận Bình Thạnh, TP.HCM', 'hr@tiki.vn', '02873082222', N'tiki.jpg', N'TMĐT Việt Nam.', N'https://tiki.vn/'),
(N'Shopee Việt Nam', N'Quận 7, TP.HCM', 'careers@shopee.vn', '02873008833', N'shopee.jpg', N'Sàn TMĐT lớn khu vực.', N'https://shopee.vn/'),
(N'Circle K Vietnam', N'Quận 1, TP.HCM', 'hr@circlek.com', '02839252500', N'circlek.jpg', N'Hệ thống cửa hàng tiện lợi.', N'https://www.circlek.com.vn/vi/'),
(N'Công ty Khang Điền', N'Quận 2, TP.HCM', 'info@khangdien.com', '02836367222', N'khangdien.jpg', N'Bất động sản.', N'https://www.khangdien.com.vn/'),
(N'VNPT', N'Quận Ninh Kiều, Cần Thơ', 'contact@vnpt.vn', '18001166', N'vnpt.jpg', N'Tập đoàn viễn thông VN.', N'https://vnpt.com.vn/vi'), -- Đã thay Ba Đình, Hà Nội
(N'Samsung Vietnam', N'KCN Biên Hòa, Đồng Nai', 'jobs@samsung.com', '02223891234', N'samsung.jpg', N'Tập đoàn điện tử.', N'https://www.samsung.com/vn/'), -- Đã thay Bắc Ninh
(N'LG Display Vietnam', N'KCN Phú Mỹ, Vũng Tàu', 'contact@lgdisplay.com', '02253998855', N'lg.jpg', N'Sản xuất màn hình.', N'https://www.lg.com/vn/'), -- Đã thay Hải Phòng
(N'Highlands Coffee', N'Quận 3, TP.HCM', 'career@highlands.vn', '02839309944', N'highlands.jpg', N'Chuỗi cà phê.', N'https://www.highlandscoffee.com.vn/'),
(N'Vinamilk', N'Bình Thạnh, TP.HCM', 'info@vinamilk.com.vn', '02834567890', N'vinamilk.jpg', N'Tập đoàn sữa.', N'https://www.vinamilk.com.vn/'),
(N'Sabre Vietnam', N'Quận 12, TP.HCM', 'hr@sabre.com.vn', '02862521111', N'sabre.jpg', N'Phần mềm hàng không.', N'https://sabretn.vn/'),
(N'CIENCO 4', N'Quận Bình Tân, TP.HCM', 'contact@cienco4.vn', '02437661122', N'cienco.jpg', N'Hạ tầng giao thông.', N'https://cienco4.vn/'); -- Đã thay Cầu Giấy, Hà Nội

-- UNGVIEN
INSERT INTO UNGVIEN (HoTen, Email, SDT, DiaChi, NgaySinh, GioiTinh, HocVan, KinhNghiem, KyNang, CV)
VALUES
(N'Phạm Minh Tuấn', 'tuan.pham@gmail.com', '0978123456', N'TP.HCM', '1997-03-21', N'Nam', N'Đại học CNTT', N'3 năm lập trình Java', N'Java, Spring Boot, SQL', 'tuan_cv.pdf'),
(N'Đỗ Thùy Trang', 'trang.do@gmail.com', '0934558899', N'Hà Nội', '1999-07-11', N'Nữ', N'Đại học Kinh tế', N'2 năm sale BĐS', N'Giao tiếp, Đàm phán', 'trang_cv.pdf'),
(N'Võ Quốc Cường', 'cuong.vo@gmail.com', '0909773322', N'Đà Nẵng', '1995-12-02', N'Nam', N'Đại học Điện tử', N'4 năm kỹ sư mạng', N'CCNA, Routing', 'cuong_cv.pdf'),
(N'Huỳnh Ngọc Minh', 'minh.huynh@gmail.com', '0987651122', N'Cần Thơ', '2000-05-20', N'Nam', N'Đại học Kiến trúc', N'1 năm thiết kế nội thất', N'AutoCAD, SketchUp', 'minh_cv.pdf'),
(N'Lê Thị Thu Hà', 'ha.le@gmail.com', '0912345678', N'Hải Phòng', '1998-10-03', N'Nữ', N'Đại học Kế toán', N'2 năm kế toán DN', N'Excel, MISA', 'ha_cv.pdf'),
(N'Nguyễn Trọng Nghĩa', 'nghia.nguyen@gmail.com', '0978884455', N'Bình Dương', '1996-08-15', N'Nam', N'Đại học Cơ khí', N'3 năm bảo trì', N'Cơ điện, PLC', 'nghia_cv.pdf'),
(N'Trần Mai Phương', 'phuong.tran@gmail.com', '0966338899', N'Quảng Ninh', '2001-02-09', N'Nữ', N'Cao đẳng Marketing', N'6 tháng quảng cáo', N'Facebook Ads, Canva', 'phuong_cv.pdf'),
(N'Hoàng Gia Huy', 'huy.gia@gmail.com', '0905112233', N'TP.HCM', '1997-11-30', N'Nam', N'Đại học Logistic', N'2 năm điều phối kho', N'SAP, Giao nhận', 'huygia_cv.pdf'),
(N'Nguyễn Thị Hồng Nhung', 'nhung.nguyen@gmail.com', '0934119900', N'Hà Nội', '1999-04-18', N'Nữ', N'Đại học Ngân hàng', N'1 năm giao dịch viên', N'Kỹ năng tài chính', 'nhung_cv.pdf'),
(N'Lâm Chấn Phong', 'phong.lam@gmail.com', '0987001122', N'TP.HCM', '1995-07-27', N'Nam', N'Đại học Công nghiệp', N'5 năm QC/QA', N'ISO, Kiểm định', 'phong_cv.pdf');

-- VIECLAM
INSERT INTO VIECLAM (TieuDe, MaCT, MaChuDe, DiaDiem, Luong, Mota, YeuCau, HanNop) VALUES
(N'Lập trình viên .NET', 1, 1, N'TP.HCM', N'15-25 triệu', N'Phát triển hệ thống .NET', N'Từ 1 năm kinh nghiệm', '2025-12-30'),
(N'Kỹ sư xây dựng công trình', 2, 8, N'Đồng Nai', N'18-30 triệu', N'Giám sát thi công', N'Tốt nghiệp xây dựng', '2025-12-20'), -- Đã thay Hà Nội
(N'Nhân viên Logistics', 3, 6, N'TP.HCM', N'10-15 triệu', N'Quản lý kho', N'Biết xuất nhập khẩu', '2025-12-25'),
(N'Giao dịch viên ngân hàng', 4, 5, N'Cần Thơ', N'12-18 triệu', N'Giao dịch khách hàng', N'Ngoại hình dễ nhìn', '2025-12-18'), -- Đã thay Hà Nội
(N'QA Tester', 5, 1, N'TP.HCM', N'12-22 triệu', N'Test phần mềm', N'Kinh nghiệm 1 năm', '2025-12-29'),
(N'Kỹ thuật viên mạng', 6, 1, N'Bình Dương', N'10-20 triệu', N'Xử lý sự cố mạng', N'Hiểu mạng máy tính', '2025-12-31'), -- Đã thay Hà Nội
(N'Nhân viên bán hàng', 7, 2, N'TP.HCM', N'8-12 triệu', N'Tư vấn sản phẩm', N'Giao tiếp tốt', '2025-12-22'),
(N'Chuyên viên đầu tư', 8, 4, N'TP.HCM', N'20-35 triệu', N'Phân tích tài chính', N'Biết phân tích kỹ thuật', '2025-12-24'),
(N'Tài xế giao hàng', 9, 14, N'Đồng Nai', N'12-16 triệu', N'Giao hàng', N'Bằng lái A2/B1', '2025-12-28'), -- Đã thay Hà Nội
(N'Nhân viên kho TMĐT', 10, 15, N'TP.HCM', N'9-13 triệu', N'Đóng gói hàng', N'Chăm chỉ', '2025-12-30'),
(N'Chuyên viên CSKH', 11, 14, N'TP.HCM', N'10-14 triệu', N'Hỗ trợ khách hàng', N'Giao tiếp tốt', '2025-12-21'),
(N'Nhân viên thu ngân', 12, 14, N'TP.HCM', N'7-10 triệu', N'Thu ngân', N'Ca xoay', '2025-12-26'),
(N'Nhân viên kinh doanh BĐS', 13, 2, N'TP.Thủ Đức', N'15-50 triệu', N'Tư vấn dự án', N'Áp lực doanh số', '2025-12-27'),
(N'Kỹ sư viễn thông', 14, 7, N'Cần Thơ', N'18-25 triệu', N'Làm hệ thống viễn thông', N'Tốt nghiệp điện tử', '2025-12-19'), -- Đã thay Hà Nội
(N'Công nhân sản xuất', 15, 15, N'Đồng Nai', N'8-12 triệu', N'Sản xuất linh kiện', N'Làm ca', '2025-12-30'), -- Đã thay Bắc Ninh
(N'KTV kiểm tra màn hình', 16, 13, N'Bà Rịa - Vũng Tàu', N'9-14 triệu', N'Kiểm tra chất lượng', N'Tỉ mỉ', '2025-12-17'), -- Đã thay Hải Phòng
(N'Nhân viên pha chế', 17, 17, N'TP.HCM', N'7-10 triệu', N'Pha chế', N'Không yêu cầu KN', '2025-12-31'),
(N'Nhân viên QC', 18, 13, N'Bình Dương', N'10-16 triệu', N'QC tại xưởng', N'Tỉ mỉ', '2025-12-23'),
(N'Kỹ sư phần mềm Java', 19, 1, N'TP.HCM', N'18-28 triệu', N'Java Spring Boot', N'Kinh nghiệm 1 năm', '2025-12-20'),
(N'Giám sát công trình', 20, 8, N'Bình Dương', N'25-40 triệu', N'Giám sát giao thông', N'Kinh nghiệm 2 năm', '2025-12-29'); -- Đã thay Hà Nội

-- NOPHOSO
INSERT INTO NOPHOSO (MaUV, MaVL) VALUES
(1, 1),
(2, 7),
(3, 14),
(1, 5);

-- TINTUC
INSERT INTO TINTUC (TieuDe, HinhAnh, NoiDung, LinkBaiViet) VALUES
(N'Xu hướng tuyển dụng 2025', N'xuhuongtuyendung2025.jpg', N'Thị trường lao động biến động mạnh.', N'https://dantri.com.vn/giao-duc/xu-huong-tim-viec-nam-2025-20250217152104195.htm'),
(N'Mức lương IT tăng mạnh', N'mucluongITtangmanh.jpg', N'Lương ngành CNTT tiếp tục cao.', N'https://dantri.com.vn/lao-dong-viec-lam/muc-luong-nhan-su-it-nhieu-mang-cao-vuot-troi-tang-50-20241007231446329.htm'),
(N'Thanh niên thích freelancer', N'thanhnienVietNamthichlamfreelancer.jpg', N'Số lượng freelancer tăng.', N'https://thanhnien.vn/nguoi-tre-chon-viec-freelancer-tu-do-nhung-phai-tu-lo-1851509996.htm'),
(N'Tuyển dụng ngân hàng ổn định', N'tuyendungnganhangondinh.jpg', N'Nhiều ngân hàng tuyển dụng.', N'https://ub.edu.vn/blog/phan-tich-tuyen-dung-ngan-hang-2025/'),
(N'Cơ hội cho sinh viên mới ra trường', N'Cohoichosinhvienmoiratruong.jpg', N'Nhiều chương trình fresher mở rộng.', N'https://ibtc.com.vn/sinh-vien-viec-lam/sinh-vien/co-hoi-va-thach-thuc-trong-buoc-dau-su-nghiep-cua-sinh-vien-moi-ra-truong-1128.html'),
(N'Quy trình tuyển dụng nhân sự', N'quytrinhtuyendung.jpg', N'Bộ tài liệu mẫu quy trình tuyển dụng nhân sự cho mọi phòng ban.', N'https://base.vn/blog/quy-trinh-tuyen-dung/'),
(N'Quy trình đào tạo nhân sự', N'daotaonhansu.jpg', N'5 bước xây dựng quy trình đào tạo nội bộ', N'https://1office.vn/quy-trinh-dao-tao'),
(N'Trung Quốc rơi vào bối cảnh tỷ lệ thất nghiệp ở mức cao kỷ lục', N'thatnghiep.jpg', N'Thi công chức là lối thoát cho "thế hệ thất nghiệp" ở Trung Quốc?', N'https://diendandoanhnghiep.vn/that-nghiep-noi-lo-dai-dang-cua-kinh-te-trung-quoc-10141101.html'),
(N'Công nghệ AI bùng nổ', N'congngheaithaydoituyendung.jpg', N'Công nghệ AI phát triển khiến việc tuyển dụng thay đổi chóng mặt', N'https://phongvu.vn/cong-nghe/cong-nghe-ai-2024-bung-no-voi-thanh-tich-lon/'),
(N'Du học và việc làm quốc tế', N'duhocvavieclamquocte.jpg', N'Cơ hội cho nguồn nhân lực du học nước ngoài và việc làm thế giới', N'https://prepedu.com/vi/blog/thuc-trang-du-hoc-hien-nay'),
(N'Kỹ sư điện tử được săn đón', N'kysudientuduocsandon.jpg', N'Ngành kỹ sư điện tử đang được săn đón rộng rãi', N'https://kfocusheadhunter.com/blog-detail/nhu-cau-tuyen-dung-ky-su-hien-nay-va-nhung-viec-lam-ky-su-duoc-san-don-nhat'),
(N'Ngành Marketing lên ngôi', N'marketingkythuatsolenngoi.jpg', N'Ngành marketing áp dụng ký thuật số phát triển và vươn lên', N'https://www.chidoanh.com/blog/digital-marketing/xu-huong-digital-marketing-len-ngoi-nam-2024'),
(N'Ngành dịch vụ phục hồi mạnh', N'nganhdichvuphuchoimanh.jpg', N'Ngành dịch vụ phát triển, phục hồi nhanh chóng trong thời đại số', N'https://hanoionline.vn/nhieu-nganh-dich-vu-phuc-hoi-hieu-qua-161428.htm'),
(N'Ngành xây dựng khát nhân lực', N'nganhxaydungkhatnhanluc.jpg', N'Ngành xây dựng đang rơi vào hoàn cảnh thiếu nguồn nhân lực trầm trọng', N'https://tapchiqptd.vn/vi/nghien-cuu-trao-doi/ve-phat-trien-nguon-nhan-luc-nganh-xay-dung-dap-ung-yeu-cau-xay-dung-va-bao-ve-to-quoc/23019.html'),
(N'Chăm sóc khách hàng phát triển', N'nghechamsockhachhangphattrien.jpg', N'Nghề chăm sóc khách hàng đang được chú ý', N'https://simplepage.vn/blog/chien-luoc-cham-soc-khach-hang/'),
(N'Nghề QA ngày càng hot', N'ngheqangaycanghot.jpg', N'Nghề QA dấn thân vào hướng số hóa và ngày càng hot', N'https://123job.vn/bai-viet/nghe-qa-quality-assurance-co-hoi-thach-thuc-va-dinh-huong-phat-trien-580.html'),
(N'Tin vui cho sinh viên ngành công nghệ thông tin', N'tinvuichosinhviencntt.jpg', N'Ngành công nghệ thông tin là một trong những ngành đi đầu trong thời đại số hóa', N'https://kenhsinhvien.vn/t/loi-ich-cua-cong-nghe-doi-voi-sinh-vien.910349/'),
(N'Thống kê tuyển dụng kế toán tăng nhẹ', N'tuyendungketoantangnhe.jpg', N'Ngành kế toán có dấu hiệu tăng nhẹ trong những năm gần đây', N'https://thanhnien.vn/nhieu-doanh-nghiep-chua-co-nhu-cau-tuyen-dung-ke-toan-kiem-toan-trong-nam-2024-185240712115318511.htm'),
(N'Ngành cơ khí có dấu hiệu tăng', N'Tuyendungnganhcokhitang.jpg', N'Tuyển dụng ngành cơ khí có dấu hiệu tăng trở lại khi các công ty đang tuyển dụng các kỹ sư cơ khí những năm gần đây', N'https://doanhnghiepvathuongmai.vn/bai-viet/nganh-co-khi-viet-nam-dat-nhieu-ky-vong-truoc-nhung-co-hoi-lon.phtml'),
(N'Thị trường bất động sản quay trở lại', N'thitruongbatdongsanphuchoi.jpg', N'Sau đợt khủng hoảng và chuyển đổi số hóa, thị trường bất động sản đang dần quay lại vị trí', N'https://thoibaotaichinhvietnam.vn/nha-dau-tu-quay-tro-lai-thi-truong-bat-dong-san-ruc-rich-don-song-158435.html'),
(N'Thị trường nhân sự 2025 đầy biến động', N'thitruongnhansu2025daycanhtranh.jpg', N'Thị trường nhân sự bùng nổ và cạnh tranh gay gắt', N'https://cafef.vn/5-xu-huong-nhan-su-dinh-hinh-thi-truong-lao-dong-viet-nam-nam-2025-188251203151346361.chn'),
(N'Ứng viên cần có kỹ năng số', N'ungviencankynangso.jpg', N'Ứng viên cần có kỹ năng số để bắt kịp xu hướng thiết yếu', N'https://vinalink.edu.vn/thu-vien-kien-thuc/ky-nang-so.html'),
(N'Việc làm Logistics bùng nổ', N'vieclamlogisticsbungno.jpg', N'Nhu cầu nguồn nhân lực ngành xuất khẩu hàng hóa - logistics tăng cao', N'https://tuoitre.vn/logistics-viet-bung-no-chua-tung-co-hut-von-ngoai-20250202224328968.htm');

INSERT INTO DICHVU (TenGoi, GiaUngVien, GiaNhaTuyenDung, MoTa)
VALUES 
(N'Cơ bản', 50000, 50000, N'Trải nghiệm website dài lâu hơn'),
(N'Nâng cao', 75000, 100000, N'Trải nghiệm website nâng cao'),
(N'Cao cấp', 100000, 200000, N'Trải nghiệm gói website cao cấp nhất');

INSERT INTO ADMINS(UserName, Password) VALUES ('admin', '12345');

SELECT * FROM TAIKHOAN;
GO
-- Lấy danh sách tất cả chủ đề
SELECT * FROM CHUDE;
GO

-- Lấy danh sách tất cả công ty
SELECT * FROM CONGTY;
GO

-- Lấy danh sách tất cả ứng viên
SELECT * FROM UNGVIEN;
GO

-- Lấy danh sách tất cả việc làm
SELECT * FROM VIECLAM;
GO

-- Lấy danh sách việc làm kèm thông tin công ty và chủ đề tương ứng
SELECT 
    V.MaVL,            -- Mã việc làm
    V.TieuDe,          -- Tiêu đề việc làm
    C.TenCT,           -- Tên công ty
    CD.TenChuDe,       -- Tên chủ đề ngành nghề
    V.DiaDiem,         -- Địa điểm làm việc
    V.Luong,           -- Mức lương
    V.HanNop,          -- Hạn nộp hồ sơ
    V.NgayDang         -- Ngày đăng việc
FROM VIECLAM V
JOIN CONGTY C ON V.MaCT = C.MaCT
JOIN CHUDE CD ON V.MaChuDe = CD.MaChuDe
ORDER BY V.NgayDang DESC;
GO

-- Lấy danh sách ứng viên đã nộp hồ sơ cho một việc làm cụ thể
DECLARE @MaVL INT = 1;  -- Thay số 1 bằng mã việc làm bạn muốn truy vấn
SELECT 
    N.MaNop,           -- Mã nộp hồ sơ
    U.HoTen,           -- Họ tên ứng viên
    U.Email,           -- Email ứng viên
    U.SDT,             -- Số điện thoại ứng viên
    U.KinhNghiem,      -- Kinh nghiệm làm việc
    U.KyNang,          -- Kỹ năng
    N.NgayNop,         -- Ngày nộp hồ sơ
    N.TrangThai        -- Trạng thái hồ sơ (Chờ duyệt, Đã duyệt,...)
FROM NOPHOSO N
JOIN UNGVIEN U ON N.MaUV = U.MaUV
WHERE N.MaVL = @MaVL
ORDER BY N.NgayNop DESC;
GO

-- Lấy danh sách tất cả tin tức
SELECT * FROM TINTUC
ORDER BY NgayDang DESC;
GO

SELECT * FROM DICHVU;
GO

SELECT * FROM ADMINS;
GO

SELECT * FROM VisitLog;
GO

SELECT * FROM Reviews;
GO