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
