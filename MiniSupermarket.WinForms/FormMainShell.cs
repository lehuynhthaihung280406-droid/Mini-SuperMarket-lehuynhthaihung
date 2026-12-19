namespace MiniSupermarket.WinForms {
    // Khung điều khiển trung tâm (Single-Form Shell): Sidebar bên trái + Header trên + vùng nhúng Form con
    public partial class FormMainShell : Form {
        private static readonly Color SidebarColor = Color.FromArgb(24, 30, 48);
        private static readonly Color ActiveColor = Color.FromArgb(41, 100, 180);

        // Biến lưu trữ Form con đang được kích hoạt hiển thị
        private Form? _activeForm = null;

        // = true khi người dùng bấm Đăng xuất (FormLogin dựa vào đây để hiện lại màn hình đăng nhập)
        public bool LoggedOut { get; private set; }

        public FormMainShell() {
            InitializeComponent();
            StyleSidebar();
        }

        // Định dạng các nút điều hướng bên Sidebar (nền xanh đen, chữ trắng, căn trái)
        private void StyleSidebar() {
            Font = new Font("Segoe UI", 10F);
            panelUserFooter.BackColor = SidebarColor;
            lblLogo.BackColor = Color.Transparent;
            foreach (var btn in new[] { btnPOS, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage, btnLogout }) {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 46, 72);
                btn.FlatAppearance.MouseDownBackColor = ActiveColor;
                btn.BackColor = SidebarColor;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 10.5F);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(18, 0, 0, 0);
                btn.Cursor = Cursors.Hand;
                btn.UseVisualStyleBackColor = false;
            }
            btnLogout.ForeColor = Color.FromArgb(255, 171, 145);
        }

        private void FormMainShell_Load(object sender, EventArgs e) {
            // 1. Hiển thị thông tin phiên người dùng đăng nhập
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access)
            ApplyRolePermissions(SessionManager.CurrentRole);
            if (LoggedOut) return; // vai trò không hợp lệ: đã đóng form

            // 3. Mở màn hình mặc định tương ứng với vai trò
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton) {
            // Đóng form con cũ nếu đang mở để giải phóng bộ nhớ
            if (_activeForm != null) {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;                       // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền và thanh điều khiển Windows
            childForm.Dock = DockStyle.Fill;                  // Tràn toàn bộ vùng panelMainContent
            panelMainContent.Controls.Clear();                // Dọn dẹp màn hình cũ
            panelMainContent.Controls.Add(childForm);         // Thêm form mới vào vùng chứa
            panelMainContent.Tag = childForm;
            lblTitle.Text = screenTitle;                      // Đồng bộ tên màn hình trên Header
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton) {
            foreach (Control ctrl in panelSidebar.Controls) {
                if (ctrl is Button btn && btn != btnLogout) {
                    btn.BackColor = SidebarColor; // Màu gốc
                }
            }
            activeButton.BackColor = ActiveColor; // Màu xanh active
        }

        /// <summary>
        /// Kiểm tra quyền ở cấp hành động (lớp bảo vệ thứ hai, ngoài việc ẩn nút trên Sidebar)
        /// </summary>
        private bool HasRole(params string[] allowedRoles) {
            if (allowedRoles.Contains(SessionManager.CurrentRole, StringComparer.OrdinalIgnoreCase)) return true;
            MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        /// <summary>
        /// Phân định quyền truy cập hiển thị theo vai trò người dùng
        /// </summary>
        private void ApplyRolePermissions(string role) {
            switch (role.ToUpper()) {
                case "ADMIN":
                    // Quản trị viên: Có toàn quyền sử dụng tất cả các nút
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;
                case "CASHIER":
                    // Thu ngân: Chỉ truy cập màn hình Bán hàng (POS) và Khách hàng
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;
                case "WAREHOUSE":
                    // Thủ kho: Chỉ quản lý Danh mục nhóm hàng và Sản phẩm tồn kho
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;
                default:
                    // Vai trò không xác định: Khóa toàn bộ
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SessionManager.Logout();
                    LoggedOut = true;
                    this.Close();
                    return;
            }

            // Xếp lại các nút đang hiện sát nhau (không để khoảng trống ở nút bị ẩn)
            int top = 80;
            foreach (var btn in new[] { btnPOS, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage }) {
                if (btn.Visible) {
                    btn.Top = top;
                    top += btn.Height + 2;
                }
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò
        /// </summary>
        private void OpenDefaultScreenByRole(string role) {
            switch (role.ToUpper()) {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        // ===== Các sự kiện bấm nút trên Sidebar =====

        // 1. Quản lý Danh mục (Admin & Warehouse)
        private void btnCategory_Click(object sender, EventArgs e) {
            if (!HasRole("Admin", "Warehouse")) return;
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        // 2. Bán hàng POS (Admin & Cashier)
        private void btnPOS_Click(object sender, EventArgs e) {
            if (!HasRole("Admin", "Cashier")) return;
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        // 3. Quản lý Sản phẩm (Admin & Warehouse)
        private void btnProduct_Click(object sender, EventArgs e) {
            if (!HasRole("Admin", "Warehouse")) return;
            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        // 4. Quản lý Khách hàng (Admin & Cashier)
        private void btnCustomer_Click(object sender, EventArgs e) {
            if (!HasRole("Admin", "Cashier")) return;
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        // 5. Báo cáo Doanh thu (Chỉ Admin) - bảo vệ cấp Action
        private void btnReports_Click(object sender, EventArgs e) {
            if (SessionManager.CurrentRole != "Admin") {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
        }

        // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
        private void btnUserManage_Click(object sender, EventArgs e) {
            if (!HasRole("Admin")) return;
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object sender, EventArgs e) {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes) {
                SessionManager.Logout(); // Xóa sạch Token, tên đăng nhập và vai trò
                LoggedOut = true;
                this.Close();            // FormLogin sẽ hiện lại
            }
        }
    }
}
