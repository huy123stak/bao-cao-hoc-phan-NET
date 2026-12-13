# QuanLyDiem - Quản lý điểm sinh viên (WPF + SQL Server)

Cấu trúc: Core (nghiệp vụ + EF Core/SQL Server), UI (WPF), Test (xUnit).

## 1. Cấu hình kết nối

Mặc định ứng dụng kết nối tới SQL Server instance `.\MSSQLSERVER01`, dùng Windows Authentication và database `quanlydiem`. Có thể ghi đè bằng biến môi trường `QLD_SQLSERVER`:

```powershell
$env:QLD_SQLSERVER = "Server=.\MSSQLSERVER01;Database=quanlydiem;Trusted_Connection=True;TrustServerCertificate=True;"
```

## 2. Database và migration

Khi chạy UI, `App.xaml.cs` gọi `Database.Migrate()` để tạo hoặc cập nhật database và bảng. Migration `InitialCreate` được sinh cho SQL Server trong `Core/Migrations`.

Khi thay đổi model, tạo migration mới bằng Package Manager Console:

```powershell
Add-Migration TenMigration -Project Core -StartupProject UI
```

## 3. Các thành phần Core

- `SinhVienRepo`, `MonHocRepo`, `DiemRepo` cung cấp các thao tác dữ liệu tương ứng.
- `DiemCalculator` và `GpaCalculator` xử lý tính điểm tổng kết, điểm chữ và GPA.
- `CsvImporter.ImportSinhVienCsv` đọc danh sách sinh viên từ CSV với các cột mã SV, họ tên, lớp và ngày sinh tùy chọn.

## 4. Chạy

Đảm bảo SQL Server instance đang chạy, đặt **UI** làm Startup Project, nhấn F5.