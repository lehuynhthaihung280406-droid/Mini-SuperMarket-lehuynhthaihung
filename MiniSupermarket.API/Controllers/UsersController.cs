using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using MiniSupermarket.API.Security;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin được quản trị tài khoản
    public class UsersController : ControllerBase {
        private static readonly string[] ValidRoles = { "Admin", "Cashier", "Warehouse" };
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context) {
            _context = context;
        }

        // GET: api/users - Danh sách nhân viên (không trả mật khẩu)
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var list = await _context.Users.AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new { Id = u.UserId, u.Username, u.FullName, u.Role, u.IsActive })
                .ToListAsync();
            return Ok(list);
        }

        // POST: api/users - Tạo tài khoản mới
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request) {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password)) {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được trống!" });
            }
            if (!ValidRoles.Contains(request.Role)) {
                return BadRequest(new { message = "Vai trò không hợp lệ (Admin / Cashier / Warehouse)!" });
            }
            var username = request.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username)) {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại!" });
            }
            var user = new User {
                Username = username,
                FullName = string.IsNullOrWhiteSpace(request.FullName) ? username : request.FullName.Trim(),
                Role = request.Role,
                PasswordHash = PasswordHasher.Hash(username, request.Password),
                IsActive = true
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { Id = user.UserId, user.Username, user.FullName, user.Role, user.IsActive });
        }

        // PUT: api/users/{id}/reset-password - Đặt lại mật khẩu (mặc định 123456)
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest request) {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });
            var newPassword = string.IsNullOrWhiteSpace(request.NewPassword) ? "123456" : request.NewPassword;
            user.PasswordHash = PasswordHasher.Hash(user.Username, newPassword);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã đặt lại mật khẩu!" });
        }

        // PUT: api/users/{id}/toggle-lock - Khóa / Mở khóa tài khoản
        [HttpPut("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id) {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy tài khoản!" });
            if (string.Equals(user.Username, User.Identity?.Name, StringComparison.OrdinalIgnoreCase)) {
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });
            }
            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { Id = user.UserId, user.IsActive });
        }
    }

    public class CreateUserRequest {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordRequest {
        public string? NewPassword { get; set; }
    }
}
