# QuanLyDiem - Ứng dụng quản lý điểm sinh viên

Ứng dụng desktop WPF hỗ trợ quản lý hồ sơ sinh viên, môn học, điểm thành phần, nhật ký chỉnh sửa điểm và thống kê kết quả học tập. Dữ liệu được lưu lâu dài trong SQL Server; người dùng thao tác qua giao diện, không cần truy vấn SQL trực tiếp.

## Mục lục

- [Mục tiêu và phạm vi](#mục-tiêu-và-phạm-vi)
- [Cấu trúc ứng dụng](#cấu-trúc-ứng-dụng)
- [Luồng nghiệp vụ](#luồng-nghiệp-vụ)
- [Cách tính điểm và cảnh báo](#cách-tính-điểm-và-cảnh-báo)
- [Cơ sở dữ liệu](#cơ-sở-dữ-liệu)
- [Cài đặt và chạy](#cài-đặt-và-chạy)
- [Kiểm thử](#kiểm-thử)

## Mục tiêu và phạm vi

Ứng dụng phục vụ quy trình quản lý kết quả học tập cơ bản:

1. Lưu hồ sơ sinh viên và danh mục môn học.
2. Ghi nhận điểm quá trình, điểm thi theo sinh viên, môn học và học kỳ.
3. Tính điểm tổng kết, điểm chữ, GPA, tín chỉ đạt/nợ và xếp loại.
4. Lưu dấu vết khi điểm đã ghi nhận bị thay đổi để có thể tra cứu lại.
5. Tổng hợp kết quả, phát hiện trường hợp cần cảnh báo và xuất CSV.

Đây là ứng dụng WPF chạy trên Windows, kết nối trực tiếp tới SQL Server. Ứng dụng không phải website hay dịch vụ web; việc đọc/ghi dữ liệu diễn ra giữa máy chạy ứng dụng và SQL Server đã cấu hình.

## Cấu trúc ứng dụng

- **UI**: giao diện WPF, các tab, hộp thoại nhập liệu và xử lý thao tác của người dùng.
- **Core**: model dữ liệu, repository truy cập dữ liệu, quy tắc tính điểm/GPA, nghiệp vụ thống kê và nhập/xuất CSV.
- **Test**: các kiểm thử xUnit cho công thức điểm, GPA, nhập CSV, thống kê và nhật ký sửa điểm.
- **SQL Server**: lưu hồ sơ sinh viên, môn học, điểm và nhật ký sửa điểm. Entity Framework Core (EF Core) ánh xạ các model trong Core thành các bảng dữ liệu.

Luồng chung: **người dùng thao tác trên UI → ViewModel kiểm tra/điều phối nghiệp vụ → repository và service trong Core xử lý → EF Core đọc/ghi SQL Server → kết quả được nạp lại lên giao diện**.

## Luồng nghiệp vụ

### 1. Khởi động ứng dụng

1. Ứng dụng đọc cấu hình kết nối SQL Server.
2. EF Core chạy các migration để tạo hoặc cập nhật schema database.
3. Nếu không kết nối được cơ sở dữ liệu hoặc migration thất bại, ứng dụng báo lỗi và dừng thay vì mở giao diện với dữ liệu giả.
4. Khi kết nối thành công, cửa sổ quản lý được mở và tải sinh viên, môn học, điểm, nhật ký cùng dữ liệu thống kê.

### 2. Quản lý sinh viên

Trong tab **Sinh viên**, người dùng có thể:

- **Thêm** sinh viên với mã SV, họ tên, lớp và ngày sinh tùy chọn.
- **Sửa** thông tin hồ sơ; mã SV được giữ cố định để không làm thay đổi khóa liên kết với điểm.
- **Xóa** sinh viên sau khi xác nhận. Vì điểm gắn với sinh viên, các điểm liên quan cũng bị xóa theo quan hệ cascade trong database.
- **Nhập CSV** để thêm nhiều sinh viên. Các cột theo thứ tự: mã SV, họ tên, lớp, ngày sinh (không bắt buộc). Dùng dấu phẩy hoặc chấm phẩy; trường có dấu phân cách, dấu ngoặc kép hoặc xuống dòng phải đặt trong dấu ngoặc kép theo quy tắc CSV (ngoặc kép bên trong được viết thành hai ngoặc kép). Dấu phân cách được chọn từ các dấu xuất hiện ngoài vùng ngoặc kép của bản ghi CSV đầu tiên. Ngày sinh chấp nhận `dd/MM/yyyy` hoặc `yyyy-MM-dd`, không phụ thuộc thiết lập vùng của Windows. Mã trùng trong file, mã đã có trong database hoặc dòng sai định dạng sẽ được báo/bỏ qua theo kết quả nhập.
- **Tìm và lọc** theo một phần mã SV hoặc họ tên, theo lớp và theo khoảng GPA. Bảng hiển thị GPA hiện tính từ các điểm của sinh viên.
- Chọn một sinh viên để xem bảng điểm chi tiết bên cạnh; bảng điểm có bộ lọc học kỳ, môn và trạng thái đạt/trượt.

### 3. Quản lý môn học

Trong tab **Môn học**, người dùng có thể thêm, sửa tên/số tín chỉ và xóa môn học. Mã môn là khóa định danh; khi sửa, mã được giữ nguyên. Xóa môn học yêu cầu xác nhận và sẽ xóa các điểm thuộc môn đó theo quan hệ cascade.

### Quy tắc học lại

Mỗi lần học được lưu thành một bản ghi riêng theo học kỳ. **GPA** tính trên tất cả các lần học đã lưu, nên điểm F cũ vẫn ảnh hưởng GPA sau khi học lại. **Tổng tín chỉ hiện tại, tín chỉ đạt và tín chỉ nợ** chỉ xét lần học có học kỳ mới nhất của mỗi môn: nếu lần mới nhất đạt thì môn không còn bị tính nợ; nếu lần mới nhất vẫn F thì tín chỉ môn đó được tính nợ đúng một lần. Đây là cách tính tín chỉ hiện tại; thống kê lượt học theo môn vẫn tính từng lần học.

### 4. Tạo dữ liệu mẫu

Nút **Tạo dữ liệu mẫu** ở tab Sinh viên thêm một bộ dữ liệu minh họa gồm tối đa:

- 12 sinh viên thuộc 4 lớp;
- 8 môn học với số tín chỉ khác nhau;
- 96 bộ điểm (mỗi sinh viên có thể có điểm cho 8 môn, chia giữa học kỳ 1 và 2).

Điểm mẫu được bố trí đa dạng, gồm kết quả tốt, trung bình và chưa đạt để minh họa GPA, xếp loại, thống kê môn và cảnh báo. Có thể bấm nút nhiều lần: chương trình chỉ thêm sinh viên, môn hoặc cặp điểm-học kỳ mẫu chưa tồn tại, không chủ động ghi đè dữ liệu hiện có. Các mã mẫu có tiền tố `DEMO` và `MH_MAU_` để dễ nhận biết.

### 5. Nhập và cập nhật điểm

Trong tab **Điểm & Nhật ký sửa điểm**:

1. Ở ô **Sinh viên**, nhập một phần mã SV hoặc họ tên rồi chọn sinh viên từ danh sách gợi ý.
2. Chọn môn học và nhập học kỳ.
3. Nhập điểm quá trình và điểm thi trong khoảng 0–10. Nếu đã có điểm cho đúng sinh viên, môn và học kỳ, biểu mẫu nạp điểm hiện tại; nếu chưa có thì tạo bộ điểm mới.
4. Nhập lý do khi sửa (nếu để trống, nhật ký dùng lý do mặc định **Cập nhật điểm**) rồi bấm **Lưu điểm**.
5. Khi tạo điểm mới, hệ thống chỉ lưu điểm. Khi cập nhật điểm đã có, hệ thống tạo bản ghi nhật ký gồm điểm cũ, điểm mới, sinh viên, môn, học kỳ, thời gian, lý do và tài khoản Windows đang chạy ứng dụng — nhưng chỉ khi giá trị điểm thực sự thay đổi.

Khóa của một bộ điểm là **mã sinh viên + mã môn + học kỳ**. Vì vậy mỗi sinh viên chỉ có một bộ điểm cho cùng một môn trong cùng một học kỳ; bộ điểm đó được cập nhật khi nhập lại.

### 6. Nhật ký sửa điểm

Bảng nhật ký hiển thị thời điểm chỉnh sửa, mã SV, mã môn, học kỳ, điểm trước/sau, người sửa và lý do. Người sửa được lấy từ tài khoản Windows đang chạy ứng dụng (`DOMAIN\username`); ứng dụng hiện chưa có đăng nhập riêng nên đây là tài khoản máy tính, không phải xác thực danh tính trong ứng dụng. Ô lọc cho phép tìm theo mã SV, mã môn, người sửa hoặc nội dung lý do. Nhật ký chỉ ghi các lần thay đổi điểm đã tồn tại, không ghi lần nhập điểm đầu tiên hoặc thao tác lưu không làm đổi điểm. Bản ghi nhật ký cũ trước khi bổ sung cột người sửa được gán nhãn “Không xác định (bản ghi cũ)”. Bảng nhật ký không có khóa ngoại tới sinh viên/môn học và được giữ nguyên khi hồ sơ liên quan bị xóa; do đó mã SV hoặc mã môn trong lịch sử có thể không còn bản ghi tương ứng trong các bảng hiện tại. Đây là chủ ý để bảo toàn dấu vết kiểm toán.

### 7. Thống kê và báo cáo

Tab **Thống kê & Báo cáo** cung cấp:

- Lọc kết quả theo lớp.
- Chỉnh ngưỡng GPA và số tín chỉ nợ để xác định cảnh báo; có thể chỉ hiển thị sinh viên bị cảnh báo.
- Bảng kết quả sinh viên gồm tổng tín chỉ, tín chỉ đạt/nợ, GPA, xếp loại, trạng thái và lý do cảnh báo.
- Bảng thống kê theo môn gồm số lượt học, số đạt/trượt, tỷ lệ đạt và điểm trung bình.
- Xuất CSV tổng hợp. Ngoài ra, tab Sinh viên có thể xuất bảng điểm CSV cho sinh viên đang chọn. File xuất dùng UTF-8 BOM để thuận tiện mở bằng các phần mềm bảng tính phổ biến.

## Cách tính điểm và cảnh báo

- **Điểm tổng kết** = điểm quá trình × 40% + điểm thi × 60%, làm tròn 2 chữ số thập phân.
- **Điểm chữ**: A+ (từ 9.0), A (8.5–dưới 9.0), B+ (8.0–dưới 8.5), B (7.0–dưới 8.0), C+ (6.5–dưới 7.0), C (5.5–dưới 6.5), D+ (5.0–dưới 5.5), D (4.0–dưới 5.0), F (dưới 4.0).
- **GPA thang 4 có trọng số tín chỉ** = tổng (điểm quy đổi thang 4 × số tín chỉ) / tổng số tín chỉ. GPA tổng hợp tất cả các lần học đã lưu của sinh viên.
- Tín chỉ hiện tại xét lần học mới nhất theo học kỳ của từng môn; điểm F mới nhất được tính là tín chỉ nợ, các mức khác là tín chỉ đạt. Thống kê lượt học môn vẫn giữ từng bản ghi/lần học.
- Xếp loại GPA: Xuất sắc (≥ 3.60), Giỏi (≥ 3.20), Khá (≥ 2.50), Trung bình (≥ 2.00), Yếu (≥ 1.00), dưới 1.00 là Kém.
- Mặc định cảnh báo khi GPA dưới 2.0 hoặc tín chỉ nợ từ 8 trở lên. Người dùng có thể thay đổi các ngưỡng trong tab Thống kê. GPA không phải số trong khoảng 0–4 hoặc tín chỉ nợ không phải số nguyên không âm sẽ hiện thông báo lỗi và dừng cập nhật bảng thống kê, không âm thầm thay bằng giá trị mặc định.

## Cơ sở dữ liệu

Ứng dụng mặc định kết nối SQL Server named instance `MSSQLSERVER01` trên máy local (`.\MSSQLSERVER01`), dùng Windows Authentication và database `quanlydiem`. Nếu tên instance/database trên máy bạn khác, đặt `QLD_SQLSERVER` **trước khi chạy app**. Ví dụ trong PowerShell:

```powershell
$env:QLD_SQLSERVER = "Server=localhost\TEN_INSTANCE;Database=quanlydiem;Trusted_Connection=True;TrustServerCertificate=True;"
```

Biến `$env:` chỉ có hiệu lực trong cửa sổ PowerShell hiện tại và các tiến trình được khởi chạy từ đó. Để chạy từ Visual Studio, đặt biến trong Windows **Environment Variables** rồi khởi động lại Visual Studio, hoặc mở solution/app từ cùng cửa sổ PowerShell đã đặt biến. Nếu instance đúng là `MSSQLSERVER01`, dùng `Server=.\MSSQLSERVER01` thay cho `Server=localhost\TEN_INSTANCE`.

Các bảng nghiệp vụ chính:

- `SinhVien`: hồ sơ sinh viên, khóa chính là mã SV.
- `MonHoc`: danh mục môn và số tín chỉ, khóa chính là mã môn.
- `Diem`: điểm thành phần, khóa ghép mã SV + mã môn + học kỳ.
- `LichSuSuaDiem`: các lần thay đổi điểm đã lưu.

Khi ứng dụng khởi động, `App.xaml.cs` gọi EF Core `Migrate()` để áp dụng migration. Đảm bảo SQL Server đang chạy, database/user có quyền tạo hoặc cập nhật schema. Cấu hình được đọc từ `Core/Data/DbConfig.cs`; mặc định dùng provider SQL Server. Có thể chọn MySQL bằng `QLD_PROVIDER=mysql` và cấu hình `QLD_MYSQL` nếu môi trường đã được chuẩn bị phù hợp.

Khi thay đổi model, tạo migration mới trong Package Manager Console:

```powershell
Add-Migration TenMigration -Project Core -StartupProject UI
```

## Cài đặt và chạy

1. Cài Visual Studio với workload **.NET desktop development** và SDK .NET 8.
2. Cài/chạy SQL Server named instance `MSSQLSERVER01` trên local. Nếu máy dùng tên instance khác, đặt biến môi trường `QLD_SQLSERVER` theo đúng chuỗi kết nối của máy.
3. Mở `QuanLyDiem.sln` trong Visual Studio và chờ restore NuGet.
4. Đặt project **UI** làm Startup Project.
5. Nhấn **F5** để chạy. Lần đầu, ứng dụng sẽ kết nối database và áp dụng migration.

## Kiểm thử

Có thể build và chạy bộ kiểm thử xUnit từ terminal tại thư mục repository:

```powershell
dotnet build .\QuanLyDiem.sln
dotnet test .\Test\Test.csproj
```
