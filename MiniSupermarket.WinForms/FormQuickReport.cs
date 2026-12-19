using System.Net.Http.Json;

namespace MiniSupermarket.WinForms {
    // Báo cáo doanh thu nhanh (chỉ Admin) - bài tập mở rộng Buổi 4
    public partial class FormQuickReport : Form {
        public FormQuickReport() {
            InitializeComponent();
            Theme.StyleForm(this);
            Theme.StyleCard(pnlFilter);
            Theme.StyleLabels(lblDate);
            Theme.StyleButton(btnRunReport, Theme.Primary);
            Theme.StyleKpiCard(pnlOrders, lblOrdersCaption, lblTotalOrders, Theme.Info);
            Theme.StyleKpiCard(pnlRevenue, lblRevenueCaption, lblTotalRevenue, Theme.Primary);
            Theme.StyleKpiCard(pnlBest, lblBestCaption, lblBestSeller, Theme.Warning);
            lblBestSeller.Font = new Font("Segoe UI", 16F, FontStyle.Bold); // tên sản phẩm dài nên dùng chữ nhỏ hơn
            dtpReportDate.Value = DateTime.Today;
        }

        private async void FormQuickReport_Load(object sender, EventArgs e) {
            await RunReportAsync();
        }

        private async void btnRunReport_Click(object sender, EventArgs e) {
            await RunReportAsync();
        }

        private async Task RunReportAsync() {
            // Lớp bảo vệ thứ hai: chặn ngay tại sự kiện, ngoài việc đã ẩn nút ở Sidebar
            if (SessionManager.CurrentRole != "Admin") {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try {
                string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var report = await ApiClientService.Client.GetFromJsonAsync<ReportDto>($"orders/report?date={date}");
                if (report == null) return;

                lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                lblBestSeller.Text = string.IsNullOrEmpty(report.BestSeller)
                    ? "Chưa có dữ liệu"
                    : $"{report.BestSeller} ({report.BestSellerQuantity} sp)";
            } catch (Exception ex) {
                MessageBox.Show("Lỗi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
