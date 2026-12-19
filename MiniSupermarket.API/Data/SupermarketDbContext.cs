using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;
using MiniSupermarket.API.Security;

namespace MiniSupermarket.API.Data {
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model (mô hình 6 bảng của đồ án)
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            // ---------- Quan hệ và hành vi xóa ----------
            // Không cho xóa nhóm hàng còn sản phẩm, không cho xóa sản phẩm đã có trong hóa đơn
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category).WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product).WithMany()
                .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
            // Xóa khách hàng thì hóa đơn cũ giữ lại nhưng bỏ liên kết khách
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer).WithMany()
                .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.SetNull);

            // Tên đăng nhập không được trùng
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            // Nạp sẵn 5 danh mục ban đầu vào SQL Server ngay khi tạo bảng
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
                new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
                new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
            );

            // Giá trị mặc định của bảng Customers: RewardPoints = 0, MembershipRank = 'Chuẩn'
            modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
            modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");

            // Nạp sẵn 3 khách hàng mẫu
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );

            // Nạp sẵn sản phẩm mẫu để thử POS ngay (mã vạch 893xxxxxxxx)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8930000000011", ProductName = "Snack khoai tây vị tự nhiên", Price = 12000m, StockQuantity = 100, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8930000000028", ProductName = "Nước suối 500ml", Price = 5000m, StockQuantity = 200, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8930000000035", ProductName = "Sữa tươi tiệt trùng 1 lít", Price = 32000m, StockQuantity = 80, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8930000000042", ProductName = "Mì gói hương vị tôm", Price = 4500m, StockQuantity = 300, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8930000000059", ProductName = "Nước mắm 500ml", Price = 38000m, StockQuantity = 60, CategoryId = 5 }
            );

            // Bộ 15 tài khoản mẫu phân quyền (mật khẩu ban đầu 123456, được băm trước khi lưu)
            var accounts = new (string User, string Name, string Role)[] {
                ("admin01", "Nguyễn Quản Trị", "Admin"),
                ("admin02", "Trần Giám Đốc", "Admin"),
                ("cashier01", "Lê Thu Ngân", "Cashier"),
                ("cashier02", "Phạm Bán Hàng", "Cashier"),
                ("cashier03", "Hoàng Thu Ngân", "Cashier"),
                ("cashier04", "Vũ Thị Quầy", "Cashier"),
                ("cashier05", "Đỗ Bán Lẻ", "Cashier"),
                ("ware01", "Ngô Quản Kho", "Warehouse"),
                ("ware02", "Bùi Kiểm Kê", "Warehouse"),
                ("ware03", "Dương Thủ Kho", "Warehouse"),
                ("ware04", "Lý Nhập Hàng", "Warehouse"),
                ("admin_backup", "Đặng Hỗ Trợ", "Admin"),
                ("cashier06", "Hồ Ca Chiều", "Cashier"),
                ("ware05", "Trương Vận Chuyển", "Warehouse"),
                ("supervisor", "Mai Giám Sát", "Admin")
            };
            var users = new List<User>();
            for (int i = 0; i < accounts.Length; i++) {
                users.Add(new User {
                    UserId = i + 1,
                    Username = accounts[i].User,
                    FullName = accounts[i].Name,
                    Role = accounts[i].Role,
                    PasswordHash = PasswordHasher.Hash(accounts[i].User, "123456"),
                    IsActive = true
                });
            }
            modelBuilder.Entity<User>().HasData(users);
        }
    }
}
