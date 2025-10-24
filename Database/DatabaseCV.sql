CREATE DATABASE CVManager;     
GO 
USE CVManager;
 
-- Tạo bảng Users
CREATE TABLE Users (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL,
    Role NVARCHAR(20) NOT NULL, -- 'user' hoặc 'admin'
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- Tạo bảng CVs
CREATE TABLE CVs (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    Avatar NVARCHAR(500) NULL, -- Đường dẫn ảnh đại diện
    FullName NVARCHAR(100) NOT NULL,
    BirthDate DATE NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    LinkedIn NVARCHAR(200) NULL,
    GitHub NVARCHAR(200) NULL,
    Facebook NVARCHAR(200) NULL,
    Zalo NVARCHAR(200) NULL,
    CareerObjective NVARCHAR(MAX) NULL,
    Education NVARCHAR(MAX) NULL,
    Skills NVARCHAR(MAX) NULL,
    Experience NVARCHAR(MAX) NULL,
    Projects NVARCHAR(MAX) NULL,
    Certifications NVARCHAR(MAX) NULL,
    Status NVARCHAR(50) NULL,
    Notification NVARCHAR(MAX) NULL,
    Selected BIT DEFAULT 0,
    CreatedDate DATETIME DEFAULT GETDATE()
);


INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Trần Minh Huy', '1998-11-15', 'minhhuy98@gmail.com', '0987654321', N'https://linkedin.com/in/minhhuy98', 
N'https://github.com/minhhuy98', N'https://facebook.com/minhhuy98',  N'https://zalo.com/minhhuy98',
N'Trở thành Tech Lead trong lĩnh vực AI & Data Science.', 
N'Đại học Bách Khoa TP.HCM', N'Python, MySQL, Redis', 
N'3 năm làm việc tại Công ty XYZ, phát triển hệ thống AI dự đoán tài chính.', 
N'Hệ thống AI phân tích dữ liệu tài chính, chatbot hỗ trợ khách hàng bằng NLP.', 
N'Chứng chỉ TensorFlow Developer, Google Cloud ML Engineer', NULL, '2024-11-07');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Nguyễn Thị Lan', '1997-07-22', 'lannt97@gmail.com', '0911223344', N'https://linkedin.com/in/nguyenthilann', 
N'https://github.com/nguyenthilann', N'https://facebook.com/nguyenthilann', N'https://zalo.com/nguyenthilann',
N'Phát triển các ứng dụng web tối ưu hiệu suất và UX/UI.', 
N'Đại học Công nghệ Thông tin - ĐHQG', N'JavaScript, React.js, MySQL', 
N'4 năm làm việc tại Công ty EFG, xây dựng ứng dụng web quản lý nhân sự.', 
N'Ứng dụng quản lý nhân sự bằng MERN Stack, hệ thống blog cá nhân bằng Next.js.', 
N'Chứng chỉ AWS Solution Architect, Google UX Design', NULL, '2024-11-13');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Phạm Quốc Bảo', '1995-04-18', 'quocbao95@gmail.com', '0909988776', N'https://linkedin.com/in/phamquocbao',
N'https://github.com/phamquocbao', N'https://facebook.com/phamquocbao', N'https://zalo.com/phamquocbao',
N'Trở thành kỹ sư phần mềm chuyên về bảo mật và DevOps.', 
N'Đại học Sư phạm Kỹ thuật TP.HCM', N'C, C++, Oracle', 
N'5 năm làm việc tại Công ty HIJ, triển khai hệ thống CI/CD và bảo mật.', 
N'Hệ thống CI/CD với Jenkins & Kubernetes, bảo mật ứng dụng web với OWASP.', 
N'Chứng chỉ Certified Kubernetes Administrator (CKA), AWS Security', NULL, '2024-11-25');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Lê Hoàng Nam', '1996-09-30', 'hoangnam96@gmail.com', '0977554433', N'https://linkedin.com/in/lehoangnam',
N'https://github.com/lehoangnam', N'https://facebook.com/lehoangnam', N'https://zalo.com/lehoangnam',
N'Xây dựng phần mềm tài chính hiệu suất cao với Big Data.', 
N'Đại học Kinh tế - Luật', N'Java, MySQL, Apache Kafka', 
N'4 năm làm việc tại Công ty LMN, phát triển ứng dụng tài chính.', 
N'Hệ thống quản lý giao dịch ngân hàng bằng Java Spring Boot, xử lý dữ liệu lớn với Apache Spark.', 
N'Chứng chỉ Oracle Certified Java Developer, Cloudera Big Data Certification', NULL, '2024-12-17');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Đặng Hồng Phúc', '1999-01-12', 'hongphuc99@gmail.com', '0933445566', N'https://linkedin.com/in/danghongphuc',
N'https://github.com/danghongphuc', N'https://facebook.com/danghongphuc', N'https://zalo.com/danghongphuc',
N'Phát triển game đa nền tảng sử dụng Unity và Unreal Engine.', 
N'Đại học FPT', N'C#, Unity, MySQL', 
N'3 năm làm việc tại Công ty GHI, xây dựng game mobile và VR/AR.', 
N'Game bắn súng FPS trên Unity, ứng dụng thực tế ảo VR/AR bằng Unreal Engine.', 
N'Chứng chỉ Unity Certified Developer, Unreal Engine Blueprint Certification', NULL, '2024-12-24');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Vũ Đức Thịnh', '2000-06-25', 'ducthinh00@gmail.com', '0922334455', N'https://linkedin.com/in/vuducthinh',
N'https://github.com/vuducthinh', N'https://facebook.com/vuducthinh', N'https://zalo.com/vuducthinh',
N'Trở thành chuyên gia Blockchain và Smart Contract.', 
N'Đại học RMIT Việt Nam', N'Python, MySQL, MongoDB', 
N'2 năm làm việc tại startup Blockchain XYZ, phát triển DApps và hợp đồng thông minh.', 
N'Ứng dụng tài chính phi tập trung (DeFi) trên Ethereum, hệ thống quản lý danh tính số trên Blockchain.', 
N'Chứng chỉ Ethereum Developer, Certified Blockchain Solution Architect', NULL, '2024-12-25');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Ngô Thanh Tùng', '1994-12-05', 'thanh.tung94@gmail.com', '0908123456', N'https://linkedin.com/in/ngothanhtung',
N'https://github.com/ngothanhtung', N'https://facebook.com/ngothanhtung', N'https://zalo.com/ngothanhtung',
N'Trở thành kỹ sư phần mềm chuyên về hệ thống phân tán.', 
N'Đại học Bách Khoa Hà Nội', N'C++, Redis, MySQL', 
N'6 năm làm việc tại Công ty ABC, phát triển hệ thống backend chịu tải cao.', 
N'Hệ thống xử lý giao dịch tài chính với Redis Cache, tối ưu truy vấn MySQL.', 
N'Chứng chỉ Oracle Database Administrator, AWS Advanced Networking', NULL, '2024-12-29');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Trịnh Phương Anh', '1998-08-17', 'phuonganh98@gmail.com', '0966778899', N'https://linkedin.com/in/trinhphuonganh',
N'https://github.com/trinhphuonganh', N'https://facebook.com/trinhphuonganh', N'https://zalo.com/trinhphuonganh',
N'Xây dựng hệ thống web tối ưu UX/UI và hiệu suất.', 
N'Đại học Hoa Sen', N'JavaScript, React.js, MongoDB', 
N'3 năm làm việc tại startup DEF, phát triển website thương mại điện tử.', 
N'Hệ thống bán hàng online sử dụng MERN Stack, tối ưu hiệu suất React.', 
N'Chứng chỉ Google Mobile Web Specialist, AWS Certified Developer', NULL, '2024-12-31');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Lý Hoàng Sơn', '1996-03-22', 'hoangson96@gmail.com', '0912665544', N'https://linkedin.com/in/lyhoangson',
N'https://github.com/lyhoangson', N'https://facebook.com/lyhoangson', N'https://zalo.com/lyhoangson',
N'Chuyên gia phát triển ứng dụng di động đa nền tảng.', 
N'Đại học Cần Thơ', N'Kotlin, Swift, Flutter', 
N'5 năm làm việc tại Công ty MNO, phát triển ứng dụng mobile.', 
N'Ứng dụng đặt vé máy bay trên Android và iOS bằng Flutter.', 
N'Chứng chỉ Google Associate Android Developer, Apple iOS Developer', NULL, '2025-01-01');

INSERT INTO CVs (UserID, FullName, BirthDate, Email, Phone, LinkedIn, GitHub, Facebook, Zalo, CareerObjective, Education, Skills, Experience, Projects, Certifications, Avatar, CreatedDate)
VALUES 
(0, N'Hồ Bảo Khánh', '1999-11-30', 'baokhanh99@gmail.com', '0933112233', N'https://linkedin.com/in/hobaokhanh',
N'https://github.com/hobaokhanh', N'https://facebook.com/hobaokhanh', N'https://zalo.com/hobaokhanh',
N'Trở thành chuyên gia phát triển ứng dụng desktop hiệu suất cao.', 
N'Đại học FPT', N'C#, WinForms, MySQL', 
N'2 năm làm việc tại Công ty XYZ, phát triển phần mềm quản lý doanh nghiệp.', 
N'Ứng dụng quản lý kho hàng và bán hàng bằng C# WinForms.', 
N'Chứng chỉ Microsoft Certified Solutions Developer (MCSD)', NULL, '2025-01-22');

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (ID, Username, Password, Role)
VALUES (0, 'admin', '123', 'admin');
INSERT INTO Users (ID, Username, Password, Role)
VALUES (1, 'haha', '123', 'hr-chuyenmon');
INSERT INTO Users (ID, Username, Password, Role)
VALUES (2, 'hihi', '123', 'hr-kythuat');
SET IDENTITY_INSERT Users OFF;

TRUNCATE TABLE CVs;
DBCC CHECKIDENT ('CVs', RESEED, 1);

TRUNCATE TABLE Users;
DBCC CHECKIDENT ('Users', RESEED, 0);

ALTER TABLE CVs
ADD 
    DiemChuyenMon INT NULL,
    NhanXetChuyenMon NVARCHAR(MAX) NULL,
    DiemKyThuat INT NULL,
    NhanXetKyThuat NVARCHAR(MAX) NULL,
    TongDiem AS (ISNULL(DiemChuyenMon, 0) + ISNULL(DiemKyThuat, 0));

ALTER TABLE CVs ADD NguoiChamChuyenMon NVARCHAR(100) NULL;
ALTER TABLE CVs ADD NguoiChamKyThuat NVARCHAR(100) NULL;

ALTER TABLE CVs ADD DiemTrinhBay INT DEFAULT 0;
ALTER TABLE CVs ADD DiemMucTieu INT DEFAULT 0;
ALTER TABLE CVs ADD DiemHocVan INT DEFAULT 0;
ALTER TABLE CVs ADD DiemChungChi INT DEFAULT 0;

ALTER TABLE CVs ADD DiemKyNang INT DEFAULT 0;
ALTER TABLE CVs ADD DiemKinhNghiem INT DEFAULT 0;
ALTER TABLE CVs ADD DiemDuAn INT DEFAULT 0;

SELECT * FROM Users;
SELECT * FROM CVs;

---------------------------------------------------------------------------------

SELECT 
    ID, DiemChuyenMon, DiemKyThuat, TongDiem
FROM CVs;

SELECT Skills FROM CVs WHERE ID = 3;
SELECT ID, FullName, Avatar FROM CVs WHERE ID = 7;
SELECT * FROM CVs WHERE UserID = 2;

SELECT * FROM CVs WHERE ID = 10 -- hoặc ID bạn đang test