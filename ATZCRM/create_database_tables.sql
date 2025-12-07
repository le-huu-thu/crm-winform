-- ============================================
-- Script tạo lại cơ sở dữ liệu ATZCRM
-- Database: atzcrm_winform
-- ============================================

-- Tạo database nếu chưa tồn tại
CREATE DATABASE IF NOT EXISTS atzcrm_winform CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE atzcrm_winform;

-- ============================================
-- 1. Bảng users (Người dùng/Đăng nhập)
-- ============================================
CREATE TABLE IF NOT EXISTS users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(255) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL COMMENT 'SHA256 hashed password',
    email VARCHAR(320) NOT NULL UNIQUE COMMENT 'Email address (RFC 5321 max length: 320 chars)',
    is_admin TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0 = user, 1 = admin',
    ngay_tao DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    ngay_cap_nhat DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_username (username),
    INDEX idx_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 2. Bảng nhan_vien (Nhân viên)
-- ============================================
CREATE TABLE IF NOT EXISTS nhan_vien (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    ho_ten VARCHAR(255) NOT NULL,
    ma_nhan_vien VARCHAR(50) NOT NULL UNIQUE,
    dia_chi VARCHAR(500) NULL,
    so_dien_thoai VARCHAR(20) NULL,
    ngan_hang VARCHAR(255) NULL,
    so_tai_khoan VARCHAR(50) NULL,
    doanh_thu DECIMAL(15, 2) NOT NULL DEFAULT 0,
    ngay_tao DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    ngay_cap_nhat DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT chk_doanh_thu_positive CHECK (doanh_thu >= 0),
    INDEX idx_user_id (user_id),
    INDEX idx_ma_nhan_vien (ma_nhan_vien)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 3. Bảng kich_co (Kích cỡ sản phẩm)
-- ============================================
CREATE TABLE IF NOT EXISTS kich_co (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kich_co VARCHAR(50) NOT NULL UNIQUE,
    INDEX idx_kich_co (kich_co)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 4. Bảng mau_sac (Màu sắc sản phẩm)
-- ============================================
CREATE TABLE IF NOT EXISTS mau_sac (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ten_mau VARCHAR(100) NOT NULL,
    ma_mau VARCHAR(7) NOT NULL COMMENT 'Hex color code, e.g., #FF0000',
    INDEX idx_ten_mau (ten_mau)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 5. Bảng danh_muc (Danh mục)
-- ============================================
CREATE TABLE IF NOT EXISTS danh_muc (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ten_danh_muc VARCHAR(255) NOT NULL UNIQUE,
    INDEX idx_ten_danh_muc (ten_danh_muc)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 6. Bảng san_pham (Sản phẩm)
-- ============================================
CREATE TABLE IF NOT EXISTS san_pham (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ma_san_pham VARCHAR(100) NOT NULL UNIQUE COMMENT 'Product code (unique identifier)',
    ten_san_pham VARCHAR(255) NOT NULL,
    image_url VARCHAR(500) NULL COMMENT 'Image URL path (relative to Application.StartupPath)',
    mo_ta TEXT NULL COMMENT 'Description',
    danh_muc_id INT NULL COMMENT 'ID danh mục (Foreign key đến bảng danh_muc)',
    ngay_tao DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    ngay_cap_nhat DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted TINYINT(1) NOT NULL DEFAULT 0 COMMENT 'Đánh dấu xóa (0 = chưa xóa, 1 = đã xóa)',
    FOREIGN KEY (danh_muc_id) REFERENCES danh_muc(id) ON DELETE SET NULL,
    INDEX idx_ma_san_pham (ma_san_pham),
    INDEX idx_ten_san_pham (ten_san_pham),
    INDEX idx_ngay_tao (ngay_tao),
    INDEX idx_danh_muc_id (danh_muc_id),
    INDEX idx_is_deleted (is_deleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 7. Bảng chi_tiet_san_pham (Chi tiết sản phẩm)
-- ============================================
CREATE TABLE IF NOT EXISTS chi_tiet_san_pham (
    id INT AUTO_INCREMENT PRIMARY KEY,
    san_pham_id INT NOT NULL,
    kich_co_id INT NOT NULL,
    mau_sac_id INT NOT NULL,
    gia_tien DECIMAL(15, 2) NOT NULL DEFAULT 0,
    so_luong INT NOT NULL DEFAULT 0,
    FOREIGN KEY (san_pham_id) REFERENCES san_pham(id) ON DELETE CASCADE,
    FOREIGN KEY (kich_co_id) REFERENCES kich_co(id) ON DELETE RESTRICT,
    FOREIGN KEY (mau_sac_id) REFERENCES mau_sac(id) ON DELETE RESTRICT,
    UNIQUE KEY unique_variant (san_pham_id, kich_co_id, mau_sac_id),
    CONSTRAINT chk_gia_tien_positive CHECK (gia_tien >= 0),
    CONSTRAINT chk_so_luong_positive CHECK (so_luong >= 0),
    INDEX idx_san_pham_id (san_pham_id),
    INDEX idx_kich_co_id (kich_co_id),
    INDEX idx_mau_sac_id (mau_sac_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 8. Bảng khach_hang (Khách hàng)
-- ============================================
CREATE TABLE IF NOT EXISTS khach_hang (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ma_khach_hang VARCHAR(100) NOT NULL UNIQUE COMMENT 'Customer code (unique identifier)',
    ho_ten VARCHAR(255) NOT NULL,
    so_dien_thoai VARCHAR(20) NULL,
    email VARCHAR(320) NULL COMMENT 'Email address (RFC 5321 max length: 320 chars)',
    gioi_tinh ENUM('Nam', 'Nữ', 'Khác') NULL COMMENT 'Giới tính: Nam, Nữ, hoặc Khác',
    ngay_sinh DATE NULL COMMENT 'Ngày sinh của khách hàng',
    dia_chi VARCHAR(500) NULL,
    trang_thai ENUM('Hoạt động', 'Tạm ngưng', 'Ngừng giao dịch', 'Tiềm năng', 'Đã giao dịch', 'Mới') NULL COMMENT 'Trạng thái khách hàng',
    diem_tich_luy INT NOT NULL DEFAULT 0 COMMENT 'Điểm tích lũy của khách hàng',
    ngay_tao DATETIME NULL DEFAULT CURRENT_TIMESTAMP,
    ngay_cap_nhat DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    is_deleted TINYINT(1) NOT NULL DEFAULT 0 COMMENT 'Đánh dấu xóa (0 = chưa xóa, 1 = đã xóa)',
    CONSTRAINT chk_diem_tich_luy_positive CHECK (diem_tich_luy >= 0),
    INDEX idx_ma_khach_hang (ma_khach_hang),
    INDEX idx_ho_ten (ho_ten),
    INDEX idx_so_dien_thoai (so_dien_thoai),
    INDEX idx_email (email),
    INDEX idx_trang_thai (trang_thai),
    INDEX idx_ngay_tao (ngay_tao),
    INDEX idx_is_deleted (is_deleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 9. Bảng hoa_don (Hóa đơn)
-- ============================================
CREATE TABLE IF NOT EXISTS hoa_don (
    id INT AUTO_INCREMENT PRIMARY KEY,
    ma_hoa_don VARCHAR(320) NOT NULL UNIQUE COMMENT 'Mã hóa đơn (unique identifier)',
    trang_thai ENUM('Chờ thanh toán', 'Đã thanh toán', 'Đã hủy', 'Đang xử lý', 'Hoàn thành') NOT NULL COMMENT 'Trạng thái hóa đơn',
    ghi_chu VARCHAR(500) NULL COMMENT 'Ghi chú về hóa đơn',
    ngay_tao DATETIME NULL DEFAULT CURRENT_TIMESTAMP COMMENT 'Ngày tạo hóa đơn',
    ngay_cap_nhat DATETIME NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT 'Ngày cập nhật hóa đơn',
    khach_hang_id INT NULL COMMENT 'ID khách hàng (Foreign key đến bảng khach_hang)',
    nhan_vien_id INT NULL COMMENT 'ID nhân viên tạo hóa đơn (Foreign key đến bảng nhan_vien)',
    tong_tien DECIMAL(15, 2) NOT NULL DEFAULT 0 COMMENT 'Tổng tiền của hóa đơn',
    is_deleted TINYINT(1) NOT NULL DEFAULT 0 COMMENT 'Đánh dấu xóa (0 = chưa xóa, 1 = đã xóa)',
    FOREIGN KEY (khach_hang_id) REFERENCES khach_hang(id) ON DELETE SET NULL,
    FOREIGN KEY (nhan_vien_id) REFERENCES nhan_vien(id) ON DELETE SET NULL,
    CONSTRAINT chk_tong_tien_positive CHECK (tong_tien >= 0),
    INDEX idx_ma_hoa_don (ma_hoa_don),
    INDEX idx_khach_hang_id (khach_hang_id),
    INDEX idx_nhan_vien_id (nhan_vien_id),
    INDEX idx_ngay_tao (ngay_tao),
    INDEX idx_trang_thai (trang_thai),
    INDEX idx_is_deleted (is_deleted)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- 10. Bảng chi_tiet_hoa_don (Chi tiết hóa đơn)
-- ============================================
CREATE TABLE IF NOT EXISTS chi_tiet_hoa_don (
    id INT AUTO_INCREMENT PRIMARY KEY,
    hoa_don_id INT NOT NULL COMMENT 'ID hóa đơn (Foreign key đến bảng hoa_don) - Để biết chi tiết này thuộc hóa đơn nào',
    gia_tien_tai_thoi_diem_do DECIMAL(15, 2) NOT NULL DEFAULT 0 COMMENT 'Giá tiền của sản phẩm tại thời điểm bán (lưu lại để đảm bảo tính chính xác khi giá thay đổi)',
    san_pham_id INT NOT NULL COMMENT 'ID sản phẩm (Foreign key đến bảng san_pham) - Để biết sản phẩm nào được bán',
    chi_tiet_san_pham_id INT NULL COMMENT 'ID chi tiết sản phẩm (Foreign key đến bảng chi_tiet_san_pham) - Để biết chính xác variant (màu, size) được bán',
    so_luong INT NOT NULL COMMENT 'Số lượng sản phẩm được bán',
    thanh_tien DECIMAL(15, 2) NOT NULL DEFAULT 0 COMMENT 'Thành tiền = số lượng × giá tiền tại thời điểm đó',
    FOREIGN KEY (hoa_don_id) REFERENCES hoa_don(id) ON DELETE CASCADE,
    FOREIGN KEY (san_pham_id) REFERENCES san_pham(id) ON DELETE RESTRICT,
    FOREIGN KEY (chi_tiet_san_pham_id) REFERENCES chi_tiet_san_pham(id) ON DELETE RESTRICT,
    CONSTRAINT chk_gia_tien_hd_positive CHECK (gia_tien_tai_thoi_diem_do >= 0),
    CONSTRAINT chk_so_luong_hd_positive CHECK (so_luong >= 0),
    CONSTRAINT chk_thanh_tien_positive CHECK (thanh_tien >= 0),
    INDEX idx_hoa_don_id (hoa_don_id),
    INDEX idx_san_pham_id (san_pham_id),
    INDEX idx_chi_tiet_san_pham_id (chi_tiet_san_pham_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ============================================
-- CẬP NHẬT BẢNG ĐÃ TỒN TẠI (Nếu đã tạo bảng trước đó)
-- Chạy các lệnh sau để tăng độ dài cột email:
-- ============================================
-- ALTER TABLE users MODIFY COLUMN email VARCHAR(320) NOT NULL;
-- ALTER TABLE khach_hang MODIFY COLUMN email VARCHAR(320) NULL;

-- ============================================
-- DỮ LIỆU MẪU (SAMPLE DATA)
-- ============================================

-- Xóa dữ liệu cũ nếu có (tùy chọn)
-- DELETE FROM chi_tiet_hoa_don;
-- DELETE FROM hoa_don;
-- DELETE FROM chi_tiet_san_pham;
-- DELETE FROM san_pham;
-- DELETE FROM khach_hang;
-- DELETE FROM nhan_vien;
-- DELETE FROM users;
-- DELETE FROM danh_muc;
-- DELETE FROM mau_sac;
-- DELETE FROM kich_co;

-- ============================================
-- 1. Dữ liệu mẫu cho bảng kich_co (Kích cỡ)
-- ============================================
INSERT INTO kich_co (kich_co) VALUES
('XS'),
('S'),
('M'),
('L'),
('XL'),
('XXL'),
('28'),
('30'),
('32'),
('34'),
('36'),
('38'),
('40'),
('42');

-- ============================================
-- 2. Dữ liệu mẫu cho bảng mau_sac (Màu sắc)
-- ============================================
INSERT INTO mau_sac (ten_mau, ma_mau) VALUES
('Đỏ', '#FF0000'),
('Xanh dương', '#0000FF'),
('Xanh lá', '#00FF00'),
('Vàng', '#FFFF00'),
('Đen', '#000000'),
('Trắng', '#FFFFFF'),
('Hồng', '#FFC0CB'),
('Tím', '#800080'),
('Cam', '#FFA500'),
('Xám', '#808080'),
('Nâu', '#A52A2A'),
('Xanh navy', '#000080'),
('Be', '#F5F5DC'),
('Kem', '#FFFDD0');

-- ============================================
-- 3. Dữ liệu mẫu cho bảng users (Người dùng)
-- Password: "admin" = SHA256 hash
-- Password: "123456" = SHA256 hash
-- Password: "password" = SHA256 hash
-- LƯU Ý: Không thêm dữ liệu mẫu cho users và nhan_vien
-- ============================================

-- ============================================
-- 4. Dữ liệu mẫu cho bảng nhan_vien (Nhân viên)
-- Sử dụng subquery để lấy user_id từ username
-- LƯU Ý: Không thêm dữ liệu mẫu cho users và nhan_vien
-- ============================================

-- ============================================
-- 5. Dữ liệu mẫu cho bảng danh_muc (Danh mục)
-- LƯU Ý: Không thêm dữ liệu mẫu cho danh_muc (có thể thêm sau nếu cần)
-- ============================================

-- ============================================
-- 6. Dữ liệu mẫu cho bảng san_pham (Sản phẩm)
-- ============================================
INSERT INTO san_pham (ma_san_pham, ten_san_pham, mo_ta, ngay_tao) VALUES
('SP001', 'Áo thun nam cổ tròn', 'Áo thun nam chất liệu cotton 100%, thoáng mát, thấm hút mồ hôi tốt. Phù hợp cho mùa hè.', NOW()),
('SP002', 'Quần jean nam', 'Quần jean nam form slim, chất liệu denim cao cấp, bền màu, không bai giãn.', NOW()),
('SP003', 'Áo sơ mi nữ', 'Áo sơ mi nữ form rộng, chất liệu vải cotton mềm mại, dễ phối đồ.', NOW()),
('SP004', 'Váy liền thân', 'Váy liền thân nữ thiết kế thanh lịch, phù hợp cho văn phòng và dự tiệc.', NOW()),
('SP005', 'Áo khoác gió', 'Áo khoác gió unisex chống nước, chống gió, có mũ trùm đầu.', NOW()),
('SP006', 'Giày thể thao', 'Giày thể thao nam/nữ đế cao su, êm chân, phù hợp cho chạy bộ và tập gym.', NOW());

-- ============================================
-- 7. Dữ liệu mẫu cho bảng chi_tiet_san_pham (Chi tiết sản phẩm)
-- Sử dụng subquery để lấy ID từ mã sản phẩm, kích cỡ và màu sắc
-- ============================================
-- SP001 - Áo thun nam: S, M, L, XL - Đỏ, Đen, Trắng
INSERT INTO chi_tiet_san_pham (san_pham_id, kich_co_id, mau_sac_id, gia_tien, so_luong) VALUES
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đỏ' LIMIT 1), 150000, 50),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đỏ' LIMIT 1), 150000, 45),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đỏ' LIMIT 1), 150000, 40),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'XL' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đỏ' LIMIT 1), 150000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 150000, 60),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 150000, 55),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 150000, 50),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'XL' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 150000, 45),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 150000, 70),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 150000, 65),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 150000, 60),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP001' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'XL' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 150000, 55);

-- SP002 - Quần jean nam: 28, 30, 32, 34, 36 - Xanh dương, Đen
INSERT INTO chi_tiet_san_pham (san_pham_id, kich_co_id, mau_sac_id, gia_tien, so_luong) VALUES
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '28' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 450000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '30' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 450000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '32' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 450000, 40),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '34' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 450000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '36' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 450000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '28' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 450000, 25),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '30' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 450000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '32' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 450000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '34' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 450000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP002' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '36' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 450000, 25);

-- SP003 - Áo sơ mi nữ: S, M, L - Trắng, Hồng, Xanh dương
INSERT INTO chi_tiet_san_pham (san_pham_id, kich_co_id, mau_sac_id, gia_tien, so_luong) VALUES
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 280000, 40),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 280000, 45),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 280000, 40),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Hồng' LIMIT 1), 280000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Hồng' LIMIT 1), 280000, 40),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Hồng' LIMIT 1), 280000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 280000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 280000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP003' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh dương' LIMIT 1), 280000, 30);

-- SP004 - Váy liền thân: S, M, L - Đen, Đỏ, Tím
INSERT INTO chi_tiet_san_pham (san_pham_id, kich_co_id, mau_sac_id, gia_tien, so_luong) VALUES
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 550000, 25),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 550000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 550000, 25),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đỏ' LIMIT 1), 550000, 20),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đỏ' LIMIT 1), 550000, 25),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đỏ' LIMIT 1), 550000, 20),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'S' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Tím' LIMIT 1), 550000, 15),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Tím' LIMIT 1), 550000, 20),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP004' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Tím' LIMIT 1), 550000, 15);

-- SP005 - Áo khoác gió: M, L, XL - Đen, Xám, Xanh navy
INSERT INTO chi_tiet_san_pham (san_pham_id, kich_co_id, mau_sac_id, gia_tien, so_luong) VALUES
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 650000, 20),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 650000, 25),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'XL' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 650000, 20),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xám' LIMIT 1), 650000, 18),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xám' LIMIT 1), 650000, 22),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'XL' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xám' LIMIT 1), 650000, 18),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'M' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh navy' LIMIT 1), 650000, 15),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'L' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh navy' LIMIT 1), 650000, 20),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP005' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = 'XL' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xanh navy' LIMIT 1), 650000, 15);

-- SP006 - Giày thể thao: 36, 38, 40, 42 - Trắng, Đen, Xám
INSERT INTO chi_tiet_san_pham (san_pham_id, kich_co_id, mau_sac_id, gia_tien, so_luong) VALUES
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '36' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 850000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '38' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 850000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '40' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 850000, 40),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '42' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Trắng' LIMIT 1), 850000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '36' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 850000, 25),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '38' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 850000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '40' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 850000, 35),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '42' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Đen' LIMIT 1), 850000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '36' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xám' LIMIT 1), 850000, 20),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '38' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xám' LIMIT 1), 850000, 25),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '40' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xám' LIMIT 1), 850000, 30),
((SELECT id FROM san_pham WHERE ma_san_pham = 'SP006' LIMIT 1), (SELECT id FROM kich_co WHERE kich_co = '42' LIMIT 1), (SELECT id FROM mau_sac WHERE ten_mau = 'Xám' LIMIT 1), 850000, 25);

-- ============================================
-- 8. Dữ liệu mẫu cho bảng khach_hang (Khách hàng)
-- ============================================
INSERT INTO khach_hang (ma_khach_hang, ho_ten, so_dien_thoai, email, gioi_tinh, ngay_sinh, dia_chi, trang_thai, diem_tich_luy, ngay_tao) VALUES
('KH001', 'Nguyễn Văn An', '0901234567', 'nguyenvanan@email.com', 'Nam', '1990-01-15', '123 Đường ABC, Quận 1, TP.HCM', 'Hoạt động', 0, NOW()),
('KH002', 'Trần Thị Bình', '0912345678', 'tranthibinh@email.com', 'Nữ', '1992-03-20', '456 Đường XYZ, Quận 2, TP.HCM', 'Hoạt động', 0, NOW()),
('KH003', 'Lê Văn Cường', '0923456789', 'levancuong@email.com', 'Nam', '1988-05-10', '789 Đường DEF, Quận 3, TP.HCM', 'Hoạt động', 0, NOW()),
('KH004', 'Phạm Thị Dung', '0934567890', 'phamthidung@email.com', 'Nữ', '1995-07-25', '321 Đường GHI, Quận 4, TP.HCM', 'Tạm ngưng', 0, NOW()),
('KH005', 'Hoàng Văn Em', '0945678901', 'hoangvanem@email.com', 'Nam', '1991-09-12', '654 Đường JKL, Quận 5, TP.HCM', 'Hoạt động', 0, NOW()),
('KH006', 'Vũ Thị Phương', '0956789012', 'vuthiphuong@email.com', 'Nữ', '1993-11-30', '987 Đường MNO, Quận 6, TP.HCM', 'Hoạt động', 0, NOW()),
('KH007', 'Đặng Văn Giang', '0967890123', 'dangvangiang@email.com', 'Nam', '1989-02-18', '147 Đường PQR, Quận 7, TP.HCM', 'Hoạt động', 0, NOW()),
('KH008', 'Bùi Thị Hoa', '0978901234', 'buithihoa@email.com', 'Nữ', '1994-04-22', '258 Đường STU, Quận 8, TP.HCM', 'Tạm ngưng', 0, NOW()),
('KH009', 'Ngô Văn Hùng', '0989012345', 'ngovanhung@email.com', 'Nam', '1990-06-08', '369 Đường VWX, Quận 9, TP.HCM', 'Hoạt động', 0, NOW()),
('KH010', 'Đỗ Thị Lan', '0990123456', 'dothilan@email.com', 'Nữ', '1992-08-14', '741 Đường YZA, Quận 10, TP.HCM', 'Hoạt động', 0, NOW());

-- ============================================
-- XÓA BẢNG (Nếu cần xóa và tạo lại)
-- Chạy các lệnh sau theo thứ tự ngược lại nếu cần:
-- ============================================
-- DROP TABLE IF EXISTS chi_tiet_hoa_don;
-- DROP TABLE IF EXISTS hoa_don;
-- DROP TABLE IF EXISTS chi_tiet_san_pham;
-- DROP TABLE IF EXISTS san_pham;
-- DROP TABLE IF EXISTS khach_hang;
-- DROP TABLE IF EXISTS nhan_vien;
-- DROP TABLE IF EXISTS danh_muc;
-- DROP TABLE IF EXISTS mau_sac;
-- DROP TABLE IF EXISTS kich_co;
-- DROP TABLE IF EXISTS users;

