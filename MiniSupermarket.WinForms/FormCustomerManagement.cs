using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms {
    public partial class FormCustomerManagement : Form {
        public FormCustomerManagement() {
            InitializeComponent();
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
            // Phân quyền giao diện: Chỉ Admin mới được phép thao tác nút Xóa khách hàng
            if (SessionManager.CurrentRole != "Admin") {
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Chỉ Admin)";
            }

            // Hiển thị thông tin vai trò đang đăng nhập trên tiêu đề Form
            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadCustomersAsync();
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
            txtPhone.Clear();
            txtAddress.Clear();
            txtPoints.Text = "0";
            txtRank.Text = "Chuẩn";
        }

        // Đọc dữ liệu từ các ô nhập thành DTO (điểm không phải số -> -1 để API trả 400)
        private CustomerDto ReadInputs() {
            int.TryParse(txtCustomerId.Text, out int id);
            int points = int.TryParse(txtPoints.Text.Trim(), out int p) ? p : -1;
            return new CustomerDto {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(txtRank.Text) ? "Chuẩn" : txtRank.Text.Trim()
            };
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex < 0) return;
            if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is CustomerDto c) {
                txtCustomerId.Text = c.CustomerId.ToString();
                txtCustomerName.Text = c.CustomerName;
                txtPhone.Text = c.PhoneNumber;
                txtAddress.Text = c.Address ?? string.Empty;
                txtPoints.Text = c.RewardPoints.ToString();
                txtRank.Text = c.MembershipRank;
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
            try {
                using var client = GetAuthenticatedClient();
                string keyword = Uri.EscapeDataString(txtSearch.Text.Trim());
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={keyword}");
                dgvCustomers.DataSource = customers;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnReload_Click(object sender, EventArgs e) {
            txtSearch.Clear();
            await LoadCustomersAsync();
        }
    }
}
