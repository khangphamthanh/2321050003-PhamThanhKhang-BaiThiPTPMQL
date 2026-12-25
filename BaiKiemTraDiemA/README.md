# HUMG - Quản lý chuẩn đầu ra ngoại ngữ

Ứng dụng ASP.NET Core MVC (.NET 11), EF Core với MySQL qua Pomelo và giao diện Bootstrap 5.

## Chạy ứng dụng

1. Cài .NET 11 SDK và MySQL 8.0 trở lên.
2. Tạo/sửa `ConnectionStrings:DefaultConnection` trong `appsettings.json` theo tài khoản MySQL cục bộ.
3. Chạy `dotnet restore`, sau đó `dotnet run` trong thư mục project. Ứng dụng tạo schema và dữ liệu mẫu khi khởi động lần đầu.

Không dùng `EnsureCreated` nếu database đã được quản lý bằng migrations; khi thay đổi schema sau lần seed đầu, hãy tạo và áp dụng EF Core migrations.

## Tài khoản mẫu

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| SinhVien | `220001` | `HUMG@123` |
| CanBo | `canbo` | `HUMG@123` |
| GiangVien | `giangvien` | `HUMG@123` |
| QuanTri | `admin` | `HUMG@123` |

Đổi mật khẩu mẫu trước khi triển khai thật.

## Import sinh viên

Tải file mẫu từ màn hình danh sách sinh viên. Dòng đầu Excel phải có các cột `MaSV`, `HoTen`, `Lop`, `Khoa`, `KhoaHoc`, `Nganh`, `HeDaoTao`. Import chỉ thêm mới; mã trùng hoặc dòng thiếu dữ liệu sẽ bị từ chối toàn bộ file. Tệp `.xlsx` tối đa 10 MB.
