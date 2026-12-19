using System.Net;
using System.Text;
using System.Text.Json;

namespace MiniSupermarket.WinForms {
    // DTO nhóm hàng (khớp với Category của API)
    public class CategoryDto {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    // DTO khách hàng (khớp với Customer của API)
    public class CustomerDto {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }

    // DTO sản phẩm (khớp với ProductResponse của API)
    public class ProductDto {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    // Một dòng hàng trong giỏ hàng POS
    public class CartItemDto {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int MaxStock { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    // Kết quả thanh toán trả về từ API
    public class CheckoutResultDto {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public int PointsEarned { get; set; }
    }

    // DTO tài khoản nhân viên
    public class UserDto {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    // DTO báo cáo doanh thu nhanh
    public class ReportDto {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string? BestSeller { get; set; }
        public int BestSellerQuantity { get; set; }
    }

    // Đọc thông báo lỗi dễ hiểu từ phản hồi HTTP (401 / 403 / 400 / ...)
    public static class ApiErrorHelper {
        public static async Task<string> ReadErrorAsync(HttpResponseMessage response) {
            switch (response.StatusCode) {
                case HttpStatusCode.Unauthorized:
                    return "401 - Phiên làm việc hết hạn hoặc chưa đăng nhập!";
                case HttpStatusCode.Forbidden:
                    return "403 - Bạn không có quyền thực hiện thao tác này!";
            }

            string body = await response.Content.ReadAsStringAsync();
            try {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                // Lỗi 400 từ Data Annotations: { "errors": { "PhoneNumber": ["..."] } }
                if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("errors", out var errors)
                    && errors.ValueKind == JsonValueKind.Object) {
                    var sb = new StringBuilder();
                    foreach (var field in errors.EnumerateObject()) {
                        foreach (var msg in field.Value.EnumerateArray()) {
                            sb.AppendLine("- " + msg.GetString());
                        }
                    }
                    return $"{(int)response.StatusCode} - Dữ liệu không hợp lệ:\n{sb}";
                }

                if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("message", out var message)) {
                    return $"{(int)response.StatusCode} - {message.GetString()}";
                }
            } catch (JsonException) {
                // Không phải JSON: dùng mã lỗi chung bên dưới
            }
            return $"Lỗi {(int)response.StatusCode}: {response.ReasonPhrase}";
        }
    }
}
