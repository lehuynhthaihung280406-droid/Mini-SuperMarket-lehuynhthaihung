using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới gọi được các API trong Controller này
    public class CategoriesController : ControllerBase {
        // Dữ liệu mẫu lưu trong bộ nhớ (In-Memory) như Buổi 1
        private static readonly List<Category> _categories = new() {
            new Category { CategoryId = 1, CategoryName = "Đồ uống", Description = "Nước ngọt, nước suối, trà, cà phê" },
            new Category { CategoryId = 2, CategoryName = "Bánh kẹo", Description = "Bánh, kẹo, snack" },
            new Category { CategoryId = 3, CategoryName = "Gia vị", Description = "Nước mắm, muối, đường, tiêu" }
        };

        // 1. GET: api/categories
        [HttpGet]
        public IActionResult GetAll() => Ok(_categories);

        // 2. GET: api/categories/{id}
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id) {
            var item = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (item == null) return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
            return Ok(item);
        }

        // 3. GET: api/categories/search?keyword=abc
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? keyword) {
            var result = string.IsNullOrWhiteSpace(keyword)
                ? _categories
                : _categories.Where(c => c.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            return Ok(result);
        }

        // 4. POST: api/categories
        [HttpPost]
        public IActionResult Create([FromBody] Category category) {
            category.CategoryId = _categories.Count == 0 ? 1 : _categories.Max(c => c.CategoryId) + 1;
            _categories.Add(category);
            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }

        // 5. PUT: api/categories/{id}
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Category category) {
            var item = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (item == null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            item.CategoryName = category.CategoryName;
            item.Description = category.Description;
            return Ok(item);
        }

        // 6. DELETE: api/categories/{id}
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id) {
            var item = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (item == null) return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            _categories.Remove(item);
            return NoContent();
        }

        // 7. Kiểm tra quyền Admin (Chỉ tài khoản có Role = Admin mới được gọi)
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard() {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });
        }

        // 8. Kiểm tra quyền chung cho nhân viên (Cả Admin và Cashier đều gọi được)
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos() {
            return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
        }
    }
}
