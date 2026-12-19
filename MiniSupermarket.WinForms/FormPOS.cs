using System.Net;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms {
    // Màn hình bán hàng quầy POS (dành cho Cashier, Admin)
    public partial class FormPOS : Form {
        private readonly List<CartItemDto> _cart = new();
        private bool _customerFound = false;

        public FormPOS() {
            InitializeComponent();
            ApplyTheme();
            SetupCartGrid();
        }

        private void ApplyTheme() {
            Theme.StyleForm(this);
            Theme.StyleCard(pnlLeft);
            Theme.StyleCard(pnlRight);
            Theme.StyleLabels(lblBarcode, lblCustTitle, lblTotalTitle, lblCashTitle, lblChangeTitle);
            Theme.StyleInputs(txtBarcode, txtCustomerPhone, txtCashReceived);
            txtBarcode.Font = new Font("Segoe UI", 12F);
            lblCustomerName.ForeColor = Theme.TextMuted;
            lblCustomerName.Font = new Font("Segoe UI", 10.5F, FontStyle.Italic);
            lblTotalAmount.ForeColor = Theme.Primary;
            lblTotalAmount.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            Theme.StyleButton(btnCheckout, Theme.PrimaryDark);
            btnCheckout.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            Theme.StyleButton(btnClearCart, Theme.Danger);
        }

        private void SetupCartGrid() {
            Theme.StyleGrid(dgvCart, new Dictionary<string, (string Header, float Weight)>());
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", FillWeight = 14 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", FillWeight = 46 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn {
                DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", FillWeight = 20,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn {
                DataPropertyName = "Quantity", HeaderText = "SL", FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn {
                DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", FillWeight = 22,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void FormPOS_Load(object sender, EventArgs e) {
            txtBarcode.Focus();
        }

        // Phím tắt F9 = Thanh toán
        private void FormPOS_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.F9) {
                e.Handled = true;
                btnCheckout.PerformClick();
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text)) {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode) {
            try {
                // Gọi API tra cứu sản phẩm theo Barcode
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (response.StatusCode == HttpStatusCode.NotFound) {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!response.IsSuccessStatusCode) {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(response), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null) {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                int newQty = (existingItem?.Quantity ?? 0) + 1;
                if (newQty > product.StockQuantity) {
                    MessageBox.Show($"Sản phẩm \"{product.ProductName}\" chỉ còn {product.StockQuantity} trong kho!", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existingItem != null) {
                    existingItem.Quantity++;
                } else {
                    _cart.Add(new CartItemDto {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1,
                        MaxStock = product.StockQuantity
                    });
                }
                UpdateCartDisplay();
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartDisplay() {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart;

            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        // Nhấn Delete để bỏ dòng hàng đang chọn khỏi giỏ
        private void dgvCart_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Delete && dgvCart.CurrentRow?.DataBoundItem is CartItemDto item) {
                _cart.Remove(item);
                UpdateCartDisplay();
            }
        }

        private void txtCashReceived_TextChanged(object sender, EventArgs e) {
            CalculateChange();
        }

        private void CalculateChange() {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text.Replace(",", "").Replace(".", ""), out decimal cashReceived)) {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            } else {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        // Tra cứu khách hàng thân thiết theo số điện thoại (nhấn Enter hoặc rời ô nhập)
        private async void txtCustomerPhone_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true;
                await LookupCustomerAsync();
                txtBarcode.Focus();
            }
        }

        private async void txtCustomerPhone_Leave(object sender, EventArgs e) {
            await LookupCustomerAsync();
        }

        private async Task LookupCustomerAsync() {
            string phone = txtCustomerPhone.Text.Trim();
            _customerFound = false;
            if (phone.Length == 0) {
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }
            try {
                var response = await ApiClientService.Client.GetAsync($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                if (response.IsSuccessStatusCode) {
                    var list = await response.Content.ReadFromJsonAsync<List<CustomerDto>>() ?? new();
                    var customer = list.FirstOrDefault(c => c.PhoneNumber == phone);
                    if (customer != null) {
                        _customerFound = true;
                        lblCustomerName.Text = $"{customer.CustomerName} - Hạng {customer.MembershipRank} ({customer.RewardPoints} điểm)";
                        return;
                    }
                }
                lblCustomerName.Text = "Không tìm thấy thành viên - tính như khách vãng lai";
            } catch {
                lblCustomerName.Text = "Không tra cứu được khách hàng";
            }
        }

        private async void btnCheckout_Click(object sender, EventArgs e) {
            if (_cart.Count == 0) {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = _cart.Sum(x => x.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text.Replace(",", "").Replace(".", ""), out decimal cash) && cash < total) {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await LookupCustomerAsync();

            var orderRequest = new {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = _customerFound ? txtCustomerPhone.Text.Trim() : null,
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            try {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode) {
                    var result = await response.Content.ReadFromJsonAsync<CheckoutResultDto>();
                    string extra = result != null && result.PointsEarned > 0 ? $"\nĐiểm tích lũy được cộng: {result.PointsEarned}" : "";
                    MessageBox.Show($"Thanh toán thành công và đã in hóa đơn!\nMã hóa đơn: {result?.OrderId}\nTổng tiền: {result?.TotalAmount:N0} đ{extra}",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetCart();
                } else {
                    MessageBox.Show("Thanh toán thất bại từ máy chủ!\n" + await ApiErrorHelper.ReadErrorAsync(response), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e) {
            if (_cart.Count == 0) return;
            if (MessageBox.Show("Hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                ResetCart();
            }
        }

        private void ResetCart() {
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai";
            _customerFound = false;
            txtBarcode.Focus();
        }
    }
}
