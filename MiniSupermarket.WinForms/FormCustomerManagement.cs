using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms {
    public partial class FormCustomerManagement : Form {
        // = true khi người dùng bấm Đăng xuất
        public bool LoggedOut { get; private set; }

        public FormCustomerManagement() {
            InitializeComponent();
            ApplyTheme();
        }

        // Làm đẹp giao diện: màu sắc, nút bấm, bảng dữ liệu
        private void ApplyTheme() {
            Theme.StyleForm(this);
            Theme.StyleHeader(pnlHeader, lblTitle, lblSubtitle, lblUserInfo, btnLogout);
            Theme.StyleCard(pnlInput);
            Theme.StyleLabels(lblId, lblName, lblPhone, lblAddress, lblPoints, lblRank);
            Theme.StyleInputs(txtCustomerId, txtCustomerName, txtPhoneNumber, txtAddress, txtRewardPoints, txtMembershipRank, txtSearch);

            Theme.StyleButton(btnAdd, Theme.Primary);
            Theme.StyleButton(btnUpdate, Theme.Info);
            Theme.StyleButton(btnDelete, Theme.Danger);
            Theme.StyleButton(btnSearch, Theme.PrimaryDark);
            Theme.StyleButton(btnLoad, Theme.Neutral);

            Theme.StyleGrid(dgvCustomers, new Dictionary<string, (string Header, float Weight)> {
                ["CustomerId"] = ("Mã KH", 20),
                ["CustomerName"] = ("Họ và tên", 45),
                ["PhoneNumber"] = ("Điện thoại", 30),
                ["Address"] = ("Địa chỉ", 50),
                ["RewardPoints"] = ("Điểm tích lũy", 25),
                ["MembershipRank"] = ("Hạng", 20)
            });
        }

        // Cấu hình HttpClient có gắn kèm Token bảo mật (giống FormCategoryManagement)
        private HttpClient GetAuthenticatedClient() {
            var client = new HttpClient {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };
            if (!string.IsNullOrEmpty(SessionManager.JwtToken)) {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        private async void FormCustomerManagement_Load(object sender, EventArgs e) {
            // Khi được nhúng vào FormMainShell thì dùng thanh tiêu đề của Shell
            if (!this.TopLevel) EnterEmbeddedMode();

            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (SessionManager.CurrentRole != "Admin") {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            lblUserInfo.Text = $"Xin chào, {SessionManager.CurrentUsername} ({SessionManager.CurrentRole})";
            await LoadCustomersAsync();
        }

        // Ẩn thanh tiêu đề riêng (đã có Header của FormMainShell), kéo nội dung lên
        private void EnterEmbeddedMode() {
            int dy = pnlHeader.Height;
            pnlHeader.Visible = false;
            pnlInput.Top -= dy;
            dgvCustomers.Top -= dy;
            dgvCustomers.Height += dy;
        }

        private async Task LoadCustomersAsync() {
            try {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs() {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            txtRewardPoints.Text = "0";
            txtMembershipRank.Text = "Chuẩn";
        }

        // Đọc dữ liệu từ các ô nhập thành DTO (điểm không phải số -> -1 để API trả 400)
        private CustomerDto ReadInputs() {
            int.TryParse(txtCustomerId.Text, out int id);
            int points = int.TryParse(txtRewardPoints.Text.Trim(), out int p) ? p : -1;
            return new CustomerDto {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(txtMembershipRank.Text) ? "Chuẩn" : txtMembershipRank.Text.Trim()
            };
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0) return;
            if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is CustomerDto c) {
                txtCustomerId.Text = c.CustomerId.ToString();
                txtCustomerName.Text = c.CustomerName;
                txtPhoneNumber.Text = c.PhoneNumber;
                txtAddress.Text = c.Address ?? string.Empty;
                txtRewardPoints.Text = c.RewardPoints.ToString();
                txtMembershipRank.Text = c.MembershipRank;
            }
        }

        // THÊM
        private async void btnAdd_Click(object sender, EventArgs e) {
            try {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", ReadInputs());
                if (response.IsSuccessStatusCode) {
                    ClearInputs();
                    await LoadCustomersAsync();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(response), "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // SỬA
        private async void btnUpdate_Click(object sender, EventArgs e) {
            if (!int.TryParse(txtCustomerId.Text, out int id)) {
                MessageBox.Show("Hãy chọn một khách hàng trên lưới để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", ReadInputs());
                if (response.IsSuccessStatusCode) {
                    await LoadCustomersAsync();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(response), "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XÓA (chỉ Admin; Cashier bị khóa nút và API cũng trả 403)
        private async void btnDelete_Click(object sender, EventArgs e) {
            if (!int.TryParse(txtCustomerId.Text, out int id)) {
                MessageBox.Show("Hãy chọn một khách hàng trên lưới để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                return;
            }
            try {
                using var client = GetAuthenticatedClient();
                var response = await client.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode) {
                    ClearInputs();
                    await LoadCustomersAsync();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(response), "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // TÌM KIẾM (theo tên hoặc số điện thoại)
        private async void btnSearch_Click(object sender, EventArgs e) {
            // API trả 400 khi từ khóa rỗng, nên ô tìm kiếm trống thì tải lại toàn bộ danh sách
            if (string.IsNullOrWhiteSpace(txtSearch.Text)) {
                await LoadCustomersAsync();
                return;
            }
            try {
                using var client = GetAuthenticatedClient();
                string keyword = Uri.EscapeDataString(txtSearch.Text.Trim());
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={keyword}");
                dgvCustomers.DataSource = customers;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e) {
            txtSearch.Clear();
            await LoadCustomersAsync();
        }

        // ĐĂNG XUẤT
        private void btnLogout_Click(object sender, EventArgs e) {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) {
                return;
            }
            SessionManager.Logout();
            LoggedOut = true;
            this.Close();
        }
    }
}
