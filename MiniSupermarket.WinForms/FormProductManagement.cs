using System.Net.Http.Json;

namespace MiniSupermarket.WinForms {
    // Quản lý Sản phẩm và Kho hàng (dành cho Warehouse, Admin)
    public partial class FormProductManagement : Form {
        public FormProductManagement() {
            InitializeComponent();
            ApplyTheme();
            SetupGrid();
        }

        private void ApplyTheme() {
            Theme.StyleForm(this);
            Theme.StyleCard(pnlTop);
            Theme.StyleCard(pnlDetail);
            Theme.StyleLabels(lblId, lblBarcode, lblName, lblPrice, lblStock, lblCategory);
            Theme.StyleInputs(txtSearchBarcode, txtId, txtBarcode, txtProductName);
            Theme.StyleCombos(cboFilterCategory, cboCategory);
            Theme.StyleNumerics(nudPrice, nudStock);
            Theme.StyleButton(btnSearch, Theme.PrimaryDark);
            Theme.StyleButton(btnAdd, Theme.Primary);
            Theme.StyleButton(btnUpdate, Theme.Info);
            Theme.StyleButton(btnDelete, Theme.Danger);
            Theme.StyleButton(btnLoad, Theme.Neutral);
        }

        private void SetupGrid() {
            Theme.StyleGrid(dgvProducts, new Dictionary<string, (string Header, float Weight)>());
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductId", DataPropertyName = "ProductId", HeaderText = "Mã SP", FillWeight = 10 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Barcode", DataPropertyName = "Barcode", HeaderText = "Mã vạch", FillWeight = 20 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", FillWeight = 36 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "Price", DataPropertyName = "Price", HeaderText = "Đơn giá", FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn {
                Name = "StockQuantity", DataPropertyName = "StockQuantity", HeaderText = "Tồn kho", FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = "Nhóm hàng", FillWeight = 24 });
        }

        private async void FormProductManagement_Load(object sender, EventArgs e) {
            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesToComboAsync() {
            try {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new();

                // Combo nhập liệu: chỉ các nhóm hàng thật
                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                // Combo lọc: thêm mục "Tất cả" ở đầu danh sách
                var filterList = new List<CategoryDto> { new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" } };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            } catch (Exception ex) {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync() {
            try {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products");
                dgvProducts.DataSource = products;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e) {
            if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto p) {
                txtId.Text = p.ProductId.ToString();
                txtBarcode.Text = p.Barcode;
                txtProductName.Text = p.ProductName;
                nudPrice.Value = Math.Min(p.Price, nudPrice.Maximum);
                nudStock.Value = Math.Min(p.StockQuantity, (int)nudStock.Maximum);
                cboCategory.SelectedValue = p.CategoryId;
            }
        }

        // Tìm theo mã vạch và lọc theo nhóm hàng
        private async void btnSearch_Click(object sender, EventArgs e) {
            try {
                string barcode = Uri.EscapeDataString(txtSearchBarcode.Text.Trim());
                int categoryId = cboFilterCategory.SelectedValue is int id ? id : 0;
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>($"products/search?barcode={barcode}&categoryId={categoryId}");
                dgvProducts.DataSource = products;
            } catch (Exception ex) {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object sender, EventArgs e) {
            txtSearchBarcode.Clear();
            cboFilterCategory.SelectedIndex = 0;
            await LoadProductsAsync();
        }

        // Kiểm tra dữ liệu nhập; trả về false nếu thiếu
        private bool ValidateInputs() {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text)) {
                MessageBox.Show("Mã vạch và tên sản phẩm không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cboCategory.SelectedValue is not int) {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnAdd_Click(object sender, EventArgs e) {
            if (!ValidateInputs()) return;
            var newProd = new {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue!
            };
            try {
                var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
                if (res.IsSuccessStatusCode) {
                    MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(res), "Không thể thêm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(txtId.Text)) {
                MessageBox.Show("Hãy chọn một sản phẩm trên lưới để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;
            int id = int.Parse(txtId.Text);
            var updateProd = new {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue!
            };
            try {
                var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
                if (res.IsSuccessStatusCode) {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                } else {
                    MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(res), "Không thể sửa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            } catch (Exception ex) {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e) {
            if (string.IsNullOrEmpty(txtId.Text)) {
                MessageBox.Show("Hãy chọn một sản phẩm trên lưới để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int id = int.Parse(txtId.Text);
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                try {
                    var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                    if (res.IsSuccessStatusCode) {
                        MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadProductsAsync();
                        ClearInputs();
                    } else {
                        MessageBox.Show(await ApiErrorHelper.ReadErrorAsync(res), "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                } catch (Exception ex) {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearInputs() {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
        }
    }
}
