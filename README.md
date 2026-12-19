# Mini-SuperMarket-lehuynhthaihung

Hệ thống quản lý siêu thị mini: **Web API (ASP.NET Core)** + **WinForms Client**.
Môn: Lập trình Ứng dụng .NET Core – Cao đẳng Công Thương TP.HCM.

## Buổi 1 – CRUD cơ bản
- CRUD Nhóm hàng (Categories) và Khách hàng thân thiết (Customers).
- Giao diện WinForms gọi Web API bằng HttpClient.

## Buổi 2 – Bảo mật JWT
- `POST /api/auth/login` cấp JWT (HS256, hạn 2 giờ), `[Authorize]` theo vai trò, nút **Đăng xuất**.

## Buổi 3 – SQL Server và Entity Framework Core Code-First
- Dữ liệu lưu trong **SQL Server**; Model + `SupermarketDbContext`, Data Seeding, Migrations, Dependency Injection.
- `CategoriesController` và `CustomersController` dùng LINQ, `async/await`, `AsNoTracking()`.

## Buổi 4 – Kiến trúc WinForms Shell và phân quyền 3 vai trò
### Kiến trúc `FormMainShell` (Single-Form)
- **Sidebar** bên trái (230px) + **Header** phía trên + vùng **panelMainContent** nhúng động Form con
  (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`); Form cũ được đóng và giải phóng trước khi mở Form mới.
- Nút menu đang chọn được làm nổi bật (`HighlightActiveButton`), tiêu đề màn hình đồng bộ trên Header.
- Nút **Đăng xuất** xóa sạch `SessionManager` rồi quay về `FormLogin`.

### Các Form con nhúng động
| Form | Chức năng |
| --- | --- |
| `FormPOS` | Bán hàng: quét mã vạch (Enter), giỏ hàng, khách hàng thân thiết, tiền thừa, thanh toán (F9) |
| `FormCategoryManagement` | CRUD nhóm hàng |
| `FormProductManagement` | CRUD sản phẩm, tìm theo mã vạch, lọc theo nhóm hàng, chọn nhóm bằng ComboBox |
| `FormCustomerManagement` | CRUD khách hàng thân thiết |
| `FormQuickReport` | Báo cáo doanh thu nhanh theo ngày (số hóa đơn, doanh thu, mặt hàng bán chạy nhất) |
| `FormUserManagement` | Thêm tài khoản, đặt lại mật khẩu, khóa / mở khóa tài khoản |

### Bảng phân quyền (RBAC)
| Vai trò | Form mặc định | Được phép mở | Bị chặn |
| --- | --- | --- | --- |
| **Admin** | Nhóm hàng | Tất cả 6 màn hình | Không |
| **Cashier** | POS | POS, Khách hàng | Kho, giá sản phẩm, báo cáo, tài khoản |
| **Warehouse** | Sản phẩm | Sản phẩm, Nhóm hàng | POS, doanh thu, tài khoản, khách hàng |

**Bảo vệ hai lớp:** (1) ẩn nút ở Sidebar theo vai trò; (2) kiểm tra vai trò ngay trong sự kiện bấm nút ở Client và bằng `[Authorize(Roles = ...)]` ở từng Action của API.

### Backend bổ sung
- Bảng mới: `Users`, `Orders`, `OrderDetails` (cùng `Categories`, `Products`, `Customers` thành mô hình 6 bảng).
- `UsersController` (Admin), `ProductsController`, `OrdersController` (`checkout` trừ tồn kho và cộng điểm tích lũy trong một transaction; `report` chỉ Admin).
- 15 tài khoản mẫu, mật khẩu ban đầu `123456` (băm SHA-256 trước khi lưu): `admin01`, `cashier01`, `ware01`, ...

## Cách chạy
1. Cài **SQL Server** (hoặc dùng LocalDB đi kèm Visual Studio). Chuỗi kết nối nằm trong `MiniSupermarket.API/appsettings.json`.
2. Mở `Mini-SuperMarket-lehuynhthaihung.sln` bằng Visual Studio 2022 (.NET 8 SDK).
3. **Package Manager Console** (Default project = `MiniSupermarket.API`):
   ```
   Add-Migration Buoi4_UsersProductsOrders
   Update-Database
   ```
4. Chạy API (https://localhost:7123) rồi chạy WinForms (Multiple startup projects, API đứng trước).
5. Đăng nhập thử bằng `admin01`, `cashier01`, `ware01` (mật khẩu `123456`).
