using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers {
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Mọi vai trò đã đăng nhập đều xem được; ghi dữ liệu chỉ Admin / Warehouse
    public class ProductsController : ControllerBase {
        private readonly SupermarketDbContext _context;

        public ProductsController(SupermarketDbContext context) {
            _context = context;
        }

        // Trả về kèm tên nhóm hàng (phép chiếu Select giúp EF Core JOIN sẵn bảng Categories)
        private static IQueryable<ProductResponse> ProjectToDto(IQueryable<Product> query) {
            return query.Select(p => new ProductResponse {
                ProductId = p.ProductId,
                Barcode = p.Barcode,
                ProductName = p.ProductName,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryId = p.CategoryId,
                CategoryName = p.Category != null ? p.Category.CategoryName : ""
            });
        }

        // GET: api/products
        [HttpGet]
        public async Task<IActionResult> GetAll() {
            var list = await ProjectToDto(_context.Products.AsNoTracking().OrderBy(p => p.ProductId)).ToListAsync();
            return Ok(list);
        }

        // GET: api/products/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id) {
            var item = await ProjectToDto(_context.Products.AsNoTracking().Where(p => p.ProductId == id)).FirstOrDefaultAsync();
            if (item == null) return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            return Ok(item);
        }

        // GET: api/products/barcode/{barcode} - Tra cứu nhanh tại quầy POS
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode) {
            var item = await ProjectToDto(_context.Products.AsNoTracking().Where(p => p.Barcode == barcode)).FirstOrDefaultAsync();
            if (item == null) return NotFound(new { message = "Không tìm thấy sản phẩm có mã vạch này!" });
            return Ok(item);
        }

        // GET: api/products/search?barcode=...&categoryId=... - Tìm theo mã vạch và/hoặc lọc theo nhóm hàng
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? barcode, [FromQuery] int? categoryId) {
            var query = _context.Products.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(barcode)) {
                query = query.Where(p => p.Barcode.Contains(barcode));
            }
            if (categoryId.HasValue && categoryId.Value > 0) {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }
            var list = await ProjectToDto(query.OrderBy(p => p.ProductId)).ToListAsync();
            return Ok(list);
        }

        // POST: api/products
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product newProduct) {
            if (newProduct.Price < 0 || newProduct.StockQuantity < 0) {
                return BadRequest(new { message = "Đơn giá và tồn kho không được âm!" });
            }
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == newProduct.CategoryId)) {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }
            if (await _context.Products.AnyAsync(p => p.Barcode == newProduct.Barcode)) {
                return Conflict(new { message = "Mã vạch đã tồn tại trong hệ thống!" });
            }
            newProduct.Category = null; // chỉ lưu khóa ngoại
            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newProduct.ProductId }, new { newProduct.ProductId });
        }

        // PUT: api/products/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product update) {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
            if (update.Price < 0 || update.StockQuantity < 0) {
                return BadRequest(new { message = "Đơn giá và tồn kho không được âm!" });
            }
            if (!await _context.Categories.AnyAsync(c => c.CategoryId == update.CategoryId)) {
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            }
            if (await _context.Products.AnyAsync(p => p.Barcode == update.Barcode && p.ProductId != id)) {
                return Conflict(new { message = "Mã vạch đã được dùng cho sản phẩm khác!" });
            }
            product.Barcode = update.Barcode;
            product.ProductName = update.ProductName;
            product.Price = update.Price;
            product.StockQuantity = update.StockQuantity;
            product.CategoryId = update.CategoryId;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id) {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
            try {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return NoContent();
            } catch (DbUpdateException) {
                return Conflict(new { message = "Không thể xóa: sản phẩm đã có trong hóa đơn bán hàng!" });
            }
        }
    }

    // DTO trả về cho Client (kèm tên nhóm hàng)
    public class ProductResponse {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
