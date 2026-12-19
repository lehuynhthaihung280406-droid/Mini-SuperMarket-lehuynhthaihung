namespace MiniSupermarket.WinForms {
    partial class FormQuickReport {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpReportDate = new System.Windows.Forms.DateTimePicker();
            this.btnRunReport = new System.Windows.Forms.Button();
            this.pnlOrders = new System.Windows.Forms.Panel();
            this.lblOrdersCaption = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.pnlRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueCaption = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.pnlBest = new System.Windows.Forms.Panel();
            this.lblBestCaption = new System.Windows.Forms.Label();
            this.lblBestSeller = new System.Windows.Forms.Label();
            this.pnlFilter.SuspendLayout();
            this.pnlOrders.SuspendLayout();
            this.pnlRevenue.SuspendLayout();
            this.pnlBest.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlFilter
            //
            this.pnlFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFilter.Controls.Add(this.lblDate);
            this.pnlFilter.Controls.Add(this.dtpReportDate);
            this.pnlFilter.Controls.Add(this.btnRunReport);
            this.pnlFilter.Location = new System.Drawing.Point(16, 16);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1018, 72);
            //
            // lblDate
            //
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(20, 24);
            this.lblDate.Name = "lblDate";
            this.lblDate.Text = "Ngày báo cáo:";
            //
            // dtpReportDate
            //
            this.dtpReportDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReportDate.Location = new System.Drawing.Point(140, 20);
            this.dtpReportDate.Name = "dtpReportDate";
            this.dtpReportDate.Size = new System.Drawing.Size(180, 27);
            this.dtpReportDate.TabIndex = 0;
            //
            // btnRunReport
            //
            this.btnRunReport.Location = new System.Drawing.Point(340, 14);
            this.btnRunReport.Name = "btnRunReport";
            this.btnRunReport.Size = new System.Drawing.Size(160, 42);
            this.btnRunReport.TabIndex = 1;
            this.btnRunReport.Text = "Xem báo cáo";
            this.btnRunReport.UseVisualStyleBackColor = true;
            this.btnRunReport.Click += new System.EventHandler(this.btnRunReport_Click);
            //
            // pnlOrders (Tổng số hóa đơn)
            //
            this.pnlOrders.Controls.Add(this.lblOrdersCaption);
            this.pnlOrders.Controls.Add(this.lblTotalOrders);
            this.pnlOrders.Location = new System.Drawing.Point(16, 112);
            this.pnlOrders.Name = "pnlOrders";
            this.pnlOrders.Size = new System.Drawing.Size(326, 160);
            this.lblOrdersCaption.AutoSize = true;
            this.lblOrdersCaption.Location = new System.Drawing.Point(20, 18);
            this.lblOrdersCaption.Name = "lblOrdersCaption";
            this.lblOrdersCaption.Text = "TỔNG SỐ HÓA ĐƠN";
            this.lblTotalOrders.Location = new System.Drawing.Point(20, 62);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(290, 80);
            this.lblTotalOrders.Text = "0";
            this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlRevenue (Tổng doanh thu)
            //
            this.pnlRevenue.Controls.Add(this.lblRevenueCaption);
            this.pnlRevenue.Controls.Add(this.lblTotalRevenue);
            this.pnlRevenue.Location = new System.Drawing.Point(362, 112);
            this.pnlRevenue.Name = "pnlRevenue";
            this.pnlRevenue.Size = new System.Drawing.Size(326, 160);
            this.lblRevenueCaption.AutoSize = true;
            this.lblRevenueCaption.Location = new System.Drawing.Point(20, 18);
            this.lblRevenueCaption.Name = "lblRevenueCaption";
            this.lblRevenueCaption.Text = "TỔNG DOANH THU";
            this.lblTotalRevenue.Location = new System.Drawing.Point(20, 62);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(290, 80);
            this.lblTotalRevenue.Text = "0 đ";
            this.lblTotalRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlBest (Mặt hàng bán chạy nhất)
            //
            this.pnlBest.Controls.Add(this.lblBestCaption);
            this.pnlBest.Controls.Add(this.lblBestSeller);
            this.pnlBest.Location = new System.Drawing.Point(708, 112);
            this.pnlBest.Name = "pnlBest";
            this.pnlBest.Size = new System.Drawing.Size(326, 160);
            this.lblBestCaption.AutoSize = true;
            this.lblBestCaption.Location = new System.Drawing.Point(20, 18);
            this.lblBestCaption.Name = "lblBestCaption";
            this.lblBestCaption.Text = "MẶT HÀNG BÁN CHẠY NHẤT";
            this.lblBestSeller.Location = new System.Drawing.Point(20, 62);
            this.lblBestSeller.Name = "lblBestSeller";
            this.lblBestSeller.Size = new System.Drawing.Size(290, 80);
            this.lblBestSeller.Text = "Chưa có dữ liệu";
            this.lblBestSeller.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // FormQuickReport
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.pnlBest);
            this.Controls.Add(this.pnlRevenue);
            this.Controls.Add(this.pnlOrders);
            this.Controls.Add(this.pnlFilter);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormQuickReport";
            this.Text = "Báo cáo Doanh thu";
            this.Load += new System.EventHandler(this.FormQuickReport_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlOrders.ResumeLayout(false);
            this.pnlOrders.PerformLayout();
            this.pnlRevenue.ResumeLayout(false);
            this.pnlRevenue.PerformLayout();
            this.pnlBest.ResumeLayout(false);
            this.pnlBest.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpReportDate;
        private System.Windows.Forms.Button btnRunReport;
        private System.Windows.Forms.Panel pnlOrders;
        private System.Windows.Forms.Label lblOrdersCaption;
        private System.Windows.Forms.Label lblTotalOrders;
        private System.Windows.Forms.Panel pnlRevenue;
        private System.Windows.Forms.Label lblRevenueCaption;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Panel pnlBest;
        private System.Windows.Forms.Label lblBestCaption;
        private System.Windows.Forms.Label lblBestSeller;
    }
}
