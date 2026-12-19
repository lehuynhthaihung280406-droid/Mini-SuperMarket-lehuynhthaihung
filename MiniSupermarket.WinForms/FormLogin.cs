using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms {
    public partial class FormLogin : Form {
        // Khởi tạo HttpClient trỏ đến địa chỉ của Web API Backend (Kiểm tra lại Port)
        private static readonly HttpClient _client = new HttpClient {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        public FormLogin() {
            InitializeComponent();
            ApplyTheme();
        }

        // Làm đẹp giao diện đăng nhập
        private void ApplyTheme() {
            Theme.StyleForm(this);

            pnlHeader.BackColor = Theme.Primary;
            lblBrand.BackColor = Color.Transparent;
            lblBrand.ForeColor = Color.White;
            lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSlogan.BackColor = Color.Transparent;
            lblSlogan.ForeColor = Color.FromArgb(200, 230, 201);
            lblSlogan.Font = new Font("Segoe UI", 9.5F);

            Theme.StyleLabels(lblUser, lblPass);
            lblHint.ForeColor = Theme.TextMuted;
            lblHint.Font = new Font("Segoe UI", 9F);
            txtUser.Font = new Font("Segoe UI", 11F);
            txtPass.Font = new Font("Segoe UI", 11F);
            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            chkShowPass.ForeColor = Theme.TextMuted;
            chkShowPass.Cursor = Cursors.Hand;
            Theme.StyleButton(btnLogin, Theme.Primary);
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        }

        // Hiện / ẩn mật khẩu
        private void chkShowPass_CheckedChanged(object sender, EventArgs e) {
            txtPass.UseSystemPasswordChar = !chkShowPass.Checked;
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e) {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try {
                // Đóng gói dữ liệu gửi lên endpoint POST /api/auth/login
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode) {
                    // Đọc chuỗi JSON trả về từ Server khi đăng nhập thành công
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    // Trích xuất Token và Role lưu vào lớp tĩnh SessionManager dùng chung toàn ứng dụng
                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = username;

                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở khung điều khiển trung tâm (FormMainShell) và ẩn Form đăng nhập đi
                    FormMainShell mainForm = new FormMainShell();
                    this.Hide();
                    mainForm.ShowDialog();

                    if (mainForm.LoggedOut) {
                        // Người dùng bấm Đăng xuất -> hiện lại màn hình đăng nhập
                        txtPass.Clear();
                        chkShowPass.Checked = false;
                        txtUser.Focus();
                        this.Show();
                    } else {
                        this.Close(); // Đóng hẳn ứng dụng khi form chính tắt
                    }
                } else {
                    // Lấy thông báo cụ thể từ API (sai mật khẩu hoặc tài khoản bị khóa)
                    string message = "Sai tài khoản hoặc mật khẩu!";
                    try {
                        using var errDoc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                        if (errDoc.RootElement.TryGetProperty("message", out var m)) message = m.GetString() ?? message;
                    } catch (JsonException) { }
                    MessageBox.Show(message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
