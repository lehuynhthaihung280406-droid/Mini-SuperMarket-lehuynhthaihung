using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models {
    // Tài khoản nhân viên (bảng Users trong mô hình 6 bảng của đồ án)
    [Table("Users")]
    public class User {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        // Admin / Cashier / Warehouse
        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;
    }
}
