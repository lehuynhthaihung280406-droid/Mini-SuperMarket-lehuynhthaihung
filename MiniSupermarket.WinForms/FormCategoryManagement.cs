using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms {
    public partial class FormCategoryManagement : Form {
        // = true khi người dùng bấm Đăng xuất (FormLogin dựa vào đây để hiện lại màn hình đăng nhập)
        public bool LoggedOut { get; private set; }

        public FormCategoryManagement() {
            InitializeComponent();
            ApplyTheme();
        }

        // Làm đẹp giao diện: màu sắc, nút bấm, bảng dữ liệu
        private void ApplyTheme() {
            Theme.StyleForm(this);
            Theme.StyleHeader(pnlHeader, lblTitle, lblSubtitle, lblUserInfo, btnLogout);
            Theme.StyleCard(pnlInput);
            Theme.StyleLabels(lblId, lblName, lblDesc, lblSearch);
            Theme.StyleInputs(txtCategoryId, txtCategoryName, txtDescription, txtSearch);

            Theme.StyleButton(btnAdd, Theme.Primary);
            Theme.StyleButton(btnUpdate, Theme.Info);
            Theme.StyleButton(btnDelete, Theme.Danger);
            Theme.StyleButton(btnSearch, Theme.PrimaryDark);
            Theme.StyleButton(btnReload, Theme.Neutral);
            Theme.StyleButton(btnCustomers, Theme.Warning);

            Theme.StyleGrid(dgvCategories, new Dictionary<string, (string Header, float Weight)> {
                ["CategoryId"] = ("Mã nhóm", 25),
                ["CategoryName"] = ("Tên nhóm hàng", 45),
                ["Description"] = ("Mô tả", 70)
            });
        }

        // Cấu hình HttpClient có gắn kèm Token bảo mật
        private HttpClient GetAuthenticatedClient() {
            var client = new HttpClient {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };

            // Đính kèm Token vào Header theo chuẩn Bearer Authentication
            if (!string.IsNullOrEmpty(SessionManager.JwtToken)) {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        private async void FormCategoryManagement_Load(object sender, EventArgs e) {
            // Khi được nhúng vào FormMainShell thì dùng thanh tiêu đề của Shell
            if (!this.TopLevel) EnterEmbeddedMode();

            // Phân quyền giao diện: Chỉ Admin và Warehouse mới được phép xóa nhóm hàng
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Warehouse") {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Admin/Kho)";
            }

            this.Text = $"Quản lý Nhóm hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            lblUserInfo.Text = $"Xin chào, {SessionManager.CurrentUsername} ({SessionManager.CurrentRole})";
            await LoadDataAsync();
        }

        // Ẩn thanh tiêu đề riêng và nút chuyển màn hình (đã có Sidebar của FormMainShell), kéo nội dung lên
        private void EnterEmbeddedMode() {
            int dy = pnlHeader.Height;
            pnlHeader.Visible = false;
            btnCustomers.Visible = false;
            pnlInput.Top -= dy;
            dgvCategories.Top -= dy;
            dgvCategories.Height += dy;
        }

        // Tải toàn bộ danh sách nhóm hàng
        private async Task LoadDataAsync() {
            try {
                using var client = GetAuthenticatedClient(); // Sử dụng client đã gắn Bearer Token
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs() {
            txtCategoryId.Clear();
            txtCategoryName.Clear();
            txtDescription.Clear();
        }

        // Click vào dòng trên lưới -> đổ dữ liệu lên các ô nhập
        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0) return;
            if (dgvCategories.Rows[e.RowIndex].DataBoundItem is CategoryDto item) {
                txtCategoryId.Text = item.CategoryId.ToString();
                txtCategoryName.Text = item.CategoryName;
                txtDescription.Text = item.Description ?? string.Empty;
            }
        }

        // THÊM
        private async void btnAdd_Click(object sender, EventArgs e) {
            try {
                using var client = GetAuthenticatedClient();
                var dto = new CategoryDto {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };
                var response = await client.PostAsJsonAsync("categories", dto);
                if (response.IsSuccessStatusCode) {
                    ClearInputs();
                    await LoadDataAsync();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(response), "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SỬA
        private async void btnUpdate_Click(object sender, EventArgs e) {
            if (!int.TryParse(txtCategoryId.Text, out int id)) {
                MessageBox.Show("Hãy chọn một nhóm hàng trên lưới để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try {
                using var client = GetAuthenticatedClient();
                var dto = new CategoryDto {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };
                var response = await client.PutAsJsonAsync($"categories/{id}", dto);
                if (response.IsSuccessStatusCode) {
                    await LoadDataAsync();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(response), "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XÓA
        private async void btnDelete_Click(object sender, EventArgs e) {
            if (!int.TryParse(txtCategoryId.Text, out int id)) {
                MessageBox.Show("Hãy chọn một nhóm hàng trên lưới để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa nhóm hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                return;
            }
            try {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"categories/{id}");
                if (response.IsSuccessStatusCode) {
                    ClearInputs();
                    await LoadDataAsync();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(response), "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // TÌM KIẾM
        private async void btnSearch_Click(object sender, EventArgs e) {
            // API trả 400 khi từ khóa rỗng, nên ô tìm kiếm trống thì tải lại toàn bộ danh sách
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) {
                await LoadDataAsync();
                return;
            }
            try {
                using var client = GetAuthenticatedClient();
                string keyword = Uri.EscapeDataString(txtSearch.Text.Trim());
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={keyword}");
                dgvCategories.DataSource = categories;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnReload_Click(object sender, EventArgs e) {
            txtSearch.Clear();
            await LoadDataAsync();
        }

        // Mở màn hình quản lý khách hàng (bài tập mở rộng Buổi 2)
        private void btnCustomers_Click(object sender, EventArgs e) {
            using var form = new FormCustomerManagement();
            form.ShowDialog();

            // Nếu đã đăng xuất ở form khách hàng thì đóng luôn form này
            if (form.LoggedOut) {
                LoggedOut = true;
                this.Close();
            }
        }

        // ĐĂNG XUẤT
        private void btnLogout_Click(object sender, EventArgs e) {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                return;
            }
            SessionManager.Logout(); // Xóa Token và Role
            LoggedOut = true;
            this.Close();            // FormLogin sẽ hiện lại
        }
    }
}
