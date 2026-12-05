# Mini-SuperMarket-lehuynhthaihung

Hệ thống quản lý siêu thị mini: **Web API (ASP.NET Core)** + **WinForms Client**.
Môn: Lập trình Ứng dụng .NET Core – Cao đẳng Công Thương TP.HCM.

## Chức năng Buổi 1
- CRUD Nhóm hàng (Categories) và Khách hàng thân thiết (Customers) với dữ liệu In-Memory.
- Giao diện WinForms gọi Web API bằng HttpClient.

## Chức năng bảo mật Buổi 2 (JWT)
- **AuthController**: `POST /api/auth/login` cấp JWT (HS256, hạn 2 giờ).
  Tài khoản mẫu: `admin / 123456` (Admin), `cashier / 123456` (Cashier).
- **Program.cs**: cấu hình JwtBearer, `UseAuthentication()` trước `UseAuthorization()`, Swagger có nút **Authorize**.
- **[Authorize]** trên `CategoriesController`; endpoint `admin-dashboard` (Admin) và `staff-pos` (Admin, Cashier).
- **Customers**: Data Annotations (Required, StringLength, RegularExpression, Range) → lỗi 400 tự động;
  `[Authorize(Roles = "Admin,Cashier")]` cho cả controller, riêng `Delete` chỉ **Admin**.
- **WinForms**: `FormLogin`, `SessionManager` (lưu token và role), `GetAuthenticatedClient()` đính kèm Bearer Token,
  khóa nút **Xóa** khi đăng nhập bằng Cashier.

## Chạy thử
1. Mở `Mini-SuperMarket-lehuynhthaihung.sln` bằng Visual Studio 2022 (cần .NET 8 SDK).
2. Chạy API (https://localhost:7123) trước, sau đó chạy WinForms (Multiple startup projects).
