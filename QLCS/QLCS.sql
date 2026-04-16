use QLCS

-- Xóa dữ liệu các bảng cũ (Nếu có)
delete from TaiKhoan
delete from TacGia
delete from CaSi
delete from Single
delete from Album
delete from Show
delete from AlbumSingle
delete from ShowCaSi

select * from TaiKhoan
select * from TacGia
select * from CaSi
select * from Single
select * from Album
select * from AlbumSingle
select * from Show
select * from ShowCaSi

INSERT INTO TaiKhoan (TaiKhoanId, TenDangNhap, MatKhau, VaiTro, TrangThai) VALUES
('TK0001', 'admin', '123', N'Admin', 1),
('TK0002', 'user', '123', N'User', 1),
('TK0003', 'users', '123', N'User', 0)


INSERT INTO TacGia (TacGiaId, TenTG, SDT, GTinh, NgSinh, DChi) VALUES
('TG0001', N'Trịnh Công Sơn', '0901234567', N'Nam', '1939-02-28', N'Huế'),
('TG0002', N'Phan Huỳnh Điểu', '0912345678', N'Nam', '1924-11-11', N'Đà Nẵng'),
('TG0003', N'Tiên Cookie', '0987654321', N'Nữ', '1994-07-26', N'Hà Nội'),
('TG0004', N'Khắc Hưng', '0933445566', N'Nam', '1992-12-12', N'Yên Bái'),
('TG0005', N'Hứa Kim Tuyền', '0944556677', N'Nam', '1995-01-08', N'TP HCM');

INSERT INTO CaSi (CaSiId, TenCS, GTinh, NgSinh, SDT, DChi, CatXe) VALUES
('CS0001', N'Sơn Tùng M-TP', N'Nam', '1994-07-05', '0900000001', N'Thái Bình', 500000000),
('CS0002', N'Mỹ Tâm', N'Nữ', '1981-01-16', '0900000002', N'Đà Nẵng', 450000000),
('CS0003', N'Đen Vâu', N'Nam', '1989-05-13', '0900000003', N'Quảng Ninh', 300000000),
('CS0004', N'Hoàng Thùy Linh', N'Nữ', '1988-08-11', '0900000004', N'Hà Nội', 350000000),
('CS0005', N'Đức Phúc', N'Nam', '1996-10-15', '0900000005', N'Hà Nội', 250000000);

INSERT INTO Single (BaiHatId, TenBH, CaSiId, TacGiaId, NgPhatHanh, CaSiHoTroId) VALUES
('BH0001', N'Lạc Trôi', 'CS0001', 'TG0003', '2017-01-01', NULL),
('BH0002', N'Hãy Trao Cho Anh', 'CS0001', 'TG0003', '2019-07-01', 'CS0003'), -- Sơn Tùng ft. Đen Vâu (giả định)
('BH0003', N'Muộn Rồi Mà Sao Còn', 'CS0001', 'TG0003', '2021-04-29', NULL),
('BH0004', N'Đừng Hỏi Em', 'CS0002', 'TG0004', '2017-10-15', NULL),
('BH0005', N'Hẹn Ước Từ Hư Vô', 'CS0002', 'TG0005', '2022-03-01', NULL),
('BH0006', N'Người Hãy Quên Em Đi', 'CS0002', 'TG0004', '2017-12-03', 'CS0005'), -- Mỹ Tâm ft. Đức Phúc
('BH0007', N'Trốn Tìm', 'CS0003', 'TG0003', '2021-05-13', NULL),
('BH0008', N'Mang Tiền Về Cho Mẹ', 'CS0003', 'TG0003', '2021-12-29', NULL),
('BH0009', N'Đi Về Nhà', 'CS0003', 'TG0005', '2020-12-18', 'CS0005'), -- Đen Vâu ft. Đức Phúc
('BH0010', N'See Tình', 'CS0004', 'TG0005', '2022-02-20', NULL),
('BH0011', N'Gieo Quẻ', 'CS0004', 'TG0004', '2022-01-01', 'CS0003'), -- Hoàng Thùy Linh ft. Đen Vâu
('BH0012', N'Để Mị Nói Cho Mà Nghe', 'CS0004', 'TG0005', '2019-06-19', NULL),
('BH0013', N'Hơn Cả Yêu', 'CS0005', 'TG0004', '2020-02-11', NULL),
('BH0014', N'Ngày Đầu Tiên', 'CS0005', 'TG0004', '2022-02-11', NULL),
('BH0015', N'Người Ơi Người Ở Đừng Về', 'CS0005', 'TG0005', '2020-09-27', 'CS0004'); -- Đức Phúc ft. Hoàng Thùy Linh

INSERT INTO Album (AlbumId, TenAlbum, CSId, NgPhatHanh, CaSiId) VALUES
('Album0001', N'm-tp M-TP', 'CS0001', '2017-04-01', 'CS0001'),
('Album0002', N'Tâm 9', 'CS0002', '2017-12-03', 'CS0002'),
('Album0003', N'Hoàng', 'CS0004', '2019-10-20', 'CS0004'),
('Album0004', N'22', 'CS0005', '2022-05-01', 'CS0005'),
('Album0005', N'Đông', 'CS0003', '2023-01-01', 'CS0003');

INSERT INTO AlbumSingle (AlbumId, BaiHatId) VALUES
-- Album0001: Tuyển tập Sơn Tùng M-TP (3 bài)
('Album0001', 'BH0001'),
('Album0001', 'BH0002'),
('Album0001', 'BH0003'),
-- Album0002: Tuyển tập Mỹ Tâm (3 bài)
('Album0002', 'BH0004'),
('Album0002', 'BH0005'),
('Album0002', 'BH0006'),
-- Album0003: Tuyển tập Đen Vâu (3 bài)
('Album0003', 'BH0007'),
('Album0003', 'BH0008'),
('Album0003', 'BH0009'),
-- Album0004: Tuyển tập Hoàng Thùy Linh (3 bài)
('Album0004', 'BH0010'),
('Album0004', 'BH0011'),
('Album0004', 'BH0012'),
-- Album0005: Tuyển tập Đức Phúc (3 bài)
('Album0005', 'BH0013'),
('Album0005', 'BH0014'),
('Album0005', 'BH0015');

INSERT INTO Show (ShowId, TenShow, NgDien, GiaVe, SoLuong) VALUES
('Show0001', N'Sky Tour', '2025-05-15', 2000000, 5000),
('Show0002', N'Tri Âm', '2025-06-20', 1500000, 10000),
('Show0003', N'Show của Đen', '2025-07-10', 1000000, 8000),
('Show0004', N'Vietnamese Concert', '2025-08-25', 1800000, 4000),
('Show0005', N'Music Night Hà Nội', '2025-09-12', 500000, 1500)

INSERT INTO ShowCaSi (ShowId, CaSiId, CatXe) VALUES
('Show0001', 'CS0001', 1000000000),
('Show0002', 'CS0002', 900000000),
('Show0003', 'CS0003', 600000000),
('Show0004', 'CS0004', 700000000),
('Show0005', 'CS0005', 400000000),
('Show0001', 'CS0005', 150000000),
('Show0002', 'CS0004', 200000000),
('Show0005', 'CS0003', 180000000),
('Show0003', 'CS0001', 800000000),
('Show0004', 'CS0002', 400000000);