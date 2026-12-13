# QuanLyDiem - Quản lý điểm sinh viên (WPF + MySQL)

Cấu trúc: Core (nghiệp vụ + EF Core/MySQL), UI (WPF), Test (xUnit).

## 1. Tạo database trên MySQL (chạy một lần)

````sql
CREATE DATABASE quanlydiem CHARACTER SET utf8mb4;
````

## 2. Cấu hình kết nối

Ứng dụng đọc chuỗi kết nối từ biến môi trường `QLD_MYSQL`. Nếu không đặt, mặc định dùng local MySQL với user `root` và mật khẩu rỗng. Đặt mật khẩu qua biến môi trường thay vì lưu trong source code:

````
$env:QLD_MYSQL = "server=localhost;port=3306;database=quanlydiem;user=root;password=your-password;"
````

## 3. Database và migration

Migration `InitialCreate` đã có trong `Core/Migrations`. Khi chạy UI, `App.xaml.cs` gọi `Database.Migrate()` để tạo hoặc cập nhật bảng.

Khi thay đổi model, tạo migration mới bằng Package Manager Console:

````
Add-Migration TenMigration -Project Core -StartupProject UI
````

## 4. Các thành phần Core

- `SinhVienRepo`, `MonHocRepo`, `DiemRepo` cung cấp các thao tác dữ liệu tương ứng.
- `DiemCalculator` và `GpaCalculator` xử lý tính điểm tổng kết, điểm chữ và GPA.
- `CsvImporter.ImportSinhVienCsv` đọc danh sách sinh viên từ CSV với các cột mã SV, họ tên, lớp và ngày sinh tùy chọn.

## 5. Chạy

Đặt **UI** làm Startup Project, nhấn F5.

## Ghi chú
- Yêu cầu MySQL 8.0.16 trở lên (hỗ trợ ràng buộc CHECK).
- Nếu đổi phiên bản MySQL, sửa `new Version(8, 0, 36)` trong `Core/Data/AppDbContextFactory.cs`.
