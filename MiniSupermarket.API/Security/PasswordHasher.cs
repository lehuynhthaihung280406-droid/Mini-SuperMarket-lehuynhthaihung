using System.Security.Cryptography;
using System.Text;

namespace MiniSupermarket.API.Security {
    // Băm mật khẩu SHA-256 có "muối" cố định theo tên đăng nhập.
    // Kết quả luôn giống nhau với cùng đầu vào, nên dùng được cho dữ liệu mồi (Data Seeding) của EF Core.
    public static class PasswordHasher {
        public static string Hash(string username, string password) {
            var raw = $"MiniMart|{username.Trim().ToLowerInvariant()}|{password}";
            return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
        }

        public static bool Verify(string username, string password, string hash) {
            return string.Equals(Hash(username, password), hash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
