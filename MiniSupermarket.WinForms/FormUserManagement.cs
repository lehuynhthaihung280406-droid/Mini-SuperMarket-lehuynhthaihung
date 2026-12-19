using System.Net.Http.Json;

namespace MiniSupermarket.WinForms {
    // Quản lý tài khoản và phân quyền (dành riêng cho Admin)
    public partial class FormUserManagement : Form {
        public FormUserManagement() {
            InitializeComponent();
            ApplyTheme();
            SetupGrid();

            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
        }

        private void ApplyTheme() {
            Theme.StyleForm(this);
            Theme.StyleCard(pnlInput);
            Theme.StyleLabels(lblUsername, lblFullName, lblPassword, lblRole, lblHint);
            Theme.StyleInputs(txtUsername, txtFullName, txtPassword);
            Theme.StyleCombos(cboRole);
            Theme.StyleButton(btnAddUser, Theme.Primary);
            Theme.StyleButton(btnResetPassword, Theme.Info);
            Theme.StyleButton(btnToggleLock, Theme.Warning);
            lblHint.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        }

        private void SetupGrid() {
            Theme.StyleGrid(dgvUsers, new Dictionary<string, (string Header, float Weight)> {
                ["Id"] = ("Mã", 10),
                ["Username"] = ("Tên đăng nhập", 28),
                ["FullName"] = ("Họ và tên", 34),
                ["Role"] = ("Vai trò", 18),
                ["IsActive"] = ("Hoạt động", 14)
            });
        }

        private async void FormUserManagement_Load(object sender, EventArgs e) {
            await LoadUsersAsync();
        }

        private async Task LoadUsersAsync() {
            try {
                var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private UserDto? SelectedUser() {
            return dgvUsers.CurrentRow?.DataBoundItem as UserDto;
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0 && dgvUsers.Rows[e.RowIndex].DataBoundItem is UserDto u) {
                txtUsername.Text = u.Username;
                txtFullName.Text = u.FullName;
                cboRole.SelectedItem = u.Role;
                txtPassword.Clear();
                btnToggleLock.Text = u.IsActive ? "Khóa tài khoản" : "Mở khóa tài khoản";
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e) {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text)) {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };

            try {
                var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
                if (res.IsSuccessStatusCode) {
                    MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtFullName.Clear();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(res), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Đặt lại mật khẩu: dùng mật khẩu nhập trong ô, nếu để trống thì về 123456
        private async void btnResetPassword_Click(object sender, EventArgs e) {
            var user = SelectedUser();
            if (user == null) {
                MessageBox.Show("Hãy chọn một tài khoản trên lưới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string newPassword = string.IsNullOrWhiteSpace(txtPassword.Text) ? "123456" : txtPassword.Text.Trim();
            if (MessageBox.Show($"Đặt lại mật khẩu của \"{user.Username}\" thành \"{newPassword}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                return;
            }
            try {
                var res = await ApiClientService.Client.PutAsJsonAsync($"users/{user.Id}/reset-password", new { NewPassword = newPassword });
                if (res.IsSuccessStatusCode) {
                    MessageBox.Show("Đã đặt lại mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPassword.Clear();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(res), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khóa / Mở khóa tài khoản
        private async void btnToggleLock_Click(object sender, EventArgs e) {
            var user = SelectedUser();
            if (user == null) {
                MessageBox.Show("Hãy chọn một tài khoản trên lưới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try {
                var res = await ApiClientService.Client.PutAsync($"users/{user.Id}/toggle-lock", null);
                if (res.IsSuccessStatusCode) {
                    await LoadUsersAsync();
                    btnToggleLock.Text = "Khóa / Mở khóa";
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(res), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
