using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Yêu cầu đăng nhập bằng quyền Admin hoặc Cashier
    public class CustomersController : ControllerBase {
        // Dữ liệu mẫu lưu trong bộ nhớ (In-Memory) như Buổi 1
        private static readonly List<Customer> _customers = new() {
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901234567", Address = "Quận 1, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị Bích", PhoneNumber = "0912345678", Address = "Quận 3, TP.HCM", RewardPoints = 450, MembershipRank = "Vàng" },
            new Customer { CustomerId = 3, CustomerName = "Lê Minh Châu", PhoneNumber = "0987654321", Address = "TP. Thủ Đức", RewardPoints = 0, MembershipRank = "Chuẩn" }
        };

        // 1. GET: api/customers
        [HttpGet]
        public IActionResult GetAll() => Ok(_customers);

        // 2. GET: api/customers/{id}
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id) {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null) return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(customer);
        }

        // 3. GET: api/customers/search?keyword=abc (tìm theo tên hoặc số điện thoại)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? keyword) {
            var result = string.IsNullOrWhiteSpace(keyword)
                ? _customers
                : _customers.Where(c =>
                    c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    c.PhoneNumber.Contains(keyword)).ToList();
            return Ok(result);
        }

        // 4. POST: api/customers  ([ApiController] tự trả 400 nếu vi phạm Data Annotations)
        [HttpPost]
        public IActionResult Create([FromBody] Customer customer) {
            customer.CustomerId = _customers.Count == 0 ? 1 : _customers.Max(c => c.CustomerId) + 1;
            _customers.Add(customer);
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        // 5. PUT: api/customers/{id}
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Customer customer) {
            var existing = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            existing.CustomerName = customer.CustomerName;
            existing.PhoneNumber = customer.PhoneNumber;
            existing.Address = customer.Address;
            existing.RewardPoints = customer.RewardPoints;
            existing.MembershipRank = customer.MembershipRank;
            return Ok(existing);
        }

        // 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa khách hàng
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id) {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null) {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }
            _customers.Remove(customer);
            return NoContent();
        }
    }
}
