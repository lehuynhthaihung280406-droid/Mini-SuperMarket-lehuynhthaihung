using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context) {
            _context = context;
        }

        // POST: api/orders/checkout - Thanh toán giỏ hàng tại quầy POS (Admin, Cashier)
        [HttpPost("checkout")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request) {
            if (request.Items == null || request.Items.Count == 0) {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }
            if (request.Items.Any(i => i.Quantity <= 0)) {
                return BadRequest(new { message = "Số lượng phải lớn hơn 0!" });
            }

            // Gộp các dòng trùng sản phẩm và nạp sản phẩm từ CSDL (dùng giá trong CSDL, không tin giá Client gửi)
            var grouped = request.Items.GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) }).ToList();
            var ids = grouped.Select(g => g.ProductId).ToList();
            var products = await _context.Products.Where(p => ids.Contains(p.ProductId)).ToDictionaryAsync(p => p.ProductId);

            var order = new Order {
                OrderDate = DateTime.Now,
                CashierUsername = User.Identity?.Name ?? request.CashierUsername ?? string.Empty
            };

            foreach (var line in grouped) {
                if (!products.TryGetValue(line.ProductId, out var product)) {
                    return BadRequest(new { message = $"Sản phẩm mã {line.ProductId} không tồn tại!" });
                }
                if (product.StockQuantity < line.Quantity) {
                    return BadRequest(new { message = $"Sản phẩm \"{product.ProductName}\" chỉ còn {product.StockQuantity} trong kho!" });
                }
                product.StockQuantity -= line.Quantity; // Trừ tồn kho
                order.OrderDetails.Add(new OrderDetail { ProductId = product.ProductId, Quantity = line.Quantity, UnitPrice = product.Price });
            }
            order.TotalAmount = order.OrderDetails.Sum(d => d.UnitPrice * d.Quantity);

            // Tích điểm: 1 điểm cho mỗi 10.000đ khi có số điện thoại khách hàng thân thiết
            int pointsEarned = 0;
            if (!string.IsNullOrWhiteSpace(request.CustomerPhone)) {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == request.CustomerPhone.Trim());
                if (customer != null) {
                    order.CustomerId = customer.CustomerId;
                    pointsEarned = (int)(order.TotalAmount / 10000m);
                    customer.RewardPoints += pointsEarned;
                }
            }

            // Một lần SaveChanges chạy trong một transaction: hoặc lưu hết, hoặc không lưu gì
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return Ok(new { order.OrderId, order.TotalAmount, PointsEarned = pointsEarned });
        }

        // GET: api/orders/report?date=2026-12-19 - Báo cáo doanh thu nhanh (chỉ Admin)
        [HttpGet("report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Report([FromQuery] DateTime? date) {
            var day = (date ?? DateTime.Today).Date;
            var next = day.AddDays(1);

            var orders = _context.Orders.AsNoTracking().Where(o => o.OrderDate >= day && o.OrderDate < next);
            int totalOrders = await orders.CountAsync();
            decimal totalRevenue = totalOrders == 0 ? 0 : await orders.SumAsync(o => o.TotalAmount);

            var best = await _context.OrderDetails.AsNoTracking()
                .Where(d => d.Order!.OrderDate >= day && d.Order.OrderDate < next)
                .GroupBy(d => d.Product!.ProductName)
                .Select(g => new { Name = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .FirstOrDefaultAsync();

            return Ok(new {
                Date = day,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = best?.Name,
                BestSellerQuantity = best?.Quantity ?? 0
            });
        }
    }

    public class CheckoutRequest {
        public string? CashierUsername { get; set; }
        public string? CustomerPhone { get; set; }
        public List<CheckoutItem> Items { get; set; } = new();
    }

    public class CheckoutItem {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
