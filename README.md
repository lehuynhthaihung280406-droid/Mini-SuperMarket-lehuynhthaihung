# Mini-SuperMarket-lehuynhthaihung

Hệ thống quản lý siêu thị mini: **Web API (ASP.NET Core)** + **WinForms Client**.
Môn: Lập trình Ứng dụng .NET Core – Cao đẳng Công Thương TP.HCM.

## Buổi 1 – CRUD cơ bản
- CRUD Nhóm hàng (Categories) và Khách hàng thân thiết (Customers).
- Giao diện WinForms gọi Web API bằng HttpClient.

## Buổi 2 – Bảo mật JWT
- `POST /api/auth/login` cấp JWT (HS256, hạn 2 giờ). Tài khoản mẫu: `admin / 123456` (Admin), `cashier / 123456` (Cashier).
- `[Authorize]` trên Controller; Admin mới được **xóa** Nhóm hàng và Khách hàng (Cashier nhận 403, nút Xóa bị khóa trên WinForms).
- WinForms: `FormLogin`, `SessionManager`, nút **Đăng xuất**, giao diện chủ đề xanh lá (`Theme.cs`).

## Buổi 3 – SQL Server và Entity Framework Core Code-First
- Thay dữ liệu In-Memory bằng **SQL Server**: dữ liệu lưu vĩnh viễn, tắt API vẫn còn.
- **Code-First**: Model `Category`, `Product`, `Customer` (Data Annotations) và `SupermarketDbContext` (thư mục `Data`).
- **Data Seeding**: 5 nhóm hàng và 3 khách hàng mẫu.
- **Migrations**: `Add-Migration` / `Update-Database`.
- **Dependency Injection**: `AddDbContext<SupermarketDbContext>` trong `Program.cs`.
- `CategoriesController` và `CustomersController` truy vấn bằng LINQ, `async/await`, `AsNoTracking()`.
- Phân hệ **Khách hàng** (bài tập mở rộng): bảng `Customers`, đủ CRUD + tìm kiếm theo tên hoặc số điện thoại.

## Cách chạy
1. Cài **SQL Server** (hoặc dùng LocalDB đi kèm Visual Studio). Chuỗi kết nối nằm trong `MiniSupermarket.API/appsettings.json`.
2. Mở `Mini-SuperMarket-lehuynhthaihung.sln` bằng Visual Studio 2022 (.NET 8 SDK).
3. Mở **Tools → NuGet Package Manager → Package Manager Console**, chọn *Default project* = `MiniSupermarket.API`, chạy:
   ```
   Add-Migration InitialCreateDatabase
   Update-Database
   ```
4. Chạy API (https://localhost:7123) rồi chạy WinForms (Multiple startup projects, API đứng trước).
