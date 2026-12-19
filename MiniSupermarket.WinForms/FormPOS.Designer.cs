namespace MiniSupermarket.WinForms {
    partial class FormPOS {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.lblCustTitle = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.lblCashTitle = new System.Windows.Forms.Label();
            this.txtCashReceived = new System.Windows.Forms.TextBox();
            this.lblChangeTitle = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.btnCheckout = new System.Windows.Forms.Button();
            this.btnClearCart = new System.Windows.Forms.Button();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlLeft (khu vực giỏ hàng)
            //
            this.pnlLeft.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLeft.Controls.Add(this.lblBarcode);
            this.pnlLeft.Controls.Add(this.txtBarcode);
            this.pnlLeft.Controls.Add(this.dgvCart);
            this.pnlLeft.Location = new System.Drawing.Point(16, 16);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(640, 628);
            //
            // lblBarcode
            //
            this.lblBarcode.AutoSize = true;
            this.lblBarcode.Location = new System.Drawing.Point(16, 14);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Text = "Quét mã vạch hoặc nhập mã rồi nhấn Enter:";
            //
            // txtBarcode
            //
            this.txtBarcode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBarcode.Location = new System.Drawing.Point(16, 42);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(608, 34);
            this.txtBarcode.TabIndex = 0;
            this.txtBarcode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtBarcode_KeyDown);
            //
            // dgvCart
            //
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCart.Location = new System.Drawing.Point(16, 88);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(608, 524);
            this.dgvCart.TabIndex = 1;
            this.dgvCart.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCart_KeyDown);
            //
            // pnlRight (thông tin khách hàng và thanh toán)
            //
            this.pnlRight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRight.Controls.Add(this.lblCustTitle);
            this.pnlRight.Controls.Add(this.txtCustomerPhone);
            this.pnlRight.Controls.Add(this.lblCustomerName);
            this.pnlRight.Controls.Add(this.lblTotalTitle);
            this.pnlRight.Controls.Add(this.lblTotalAmount);
            this.pnlRight.Controls.Add(this.lblCashTitle);
            this.pnlRight.Controls.Add(this.txtCashReceived);
            this.pnlRight.Controls.Add(this.lblChangeTitle);
            this.pnlRight.Controls.Add(this.lblChange);
            this.pnlRight.Controls.Add(this.btnCheckout);
            this.pnlRight.Controls.Add(this.btnClearCart);
            this.pnlRight.Location = new System.Drawing.Point(672, 16);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Size = new System.Drawing.Size(362, 628);
            //
            // lblCustTitle
            //
            this.lblCustTitle.AutoSize = true;
            this.lblCustTitle.Location = new System.Drawing.Point(20, 16);
            this.lblCustTitle.Name = "lblCustTitle";
            this.lblCustTitle.Text = "SĐT khách hàng thân thiết (Enter để tra cứu):";
            //
            // txtCustomerPhone
            //
            this.txtCustomerPhone.Location = new System.Drawing.Point(20, 44);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.Size = new System.Drawing.Size(322, 30);
            this.txtCustomerPhone.TabIndex = 2;
            this.txtCustomerPhone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCustomerPhone_KeyDown);
            this.txtCustomerPhone.Leave += new System.EventHandler(this.txtCustomerPhone_Leave);
            //
            // lblCustomerName
            //
            this.lblCustomerName.Location = new System.Drawing.Point(20, 82);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(322, 44);
            this.lblCustomerName.Text = "Khách vãng lai";
            //
            // lblTotalTitle
            //
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Location = new System.Drawing.Point(20, 140);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Text = "TỔNG TIỀN CẦN THANH TOÁN";
            //
            // lblTotalAmount
            //
            this.lblTotalAmount.Location = new System.Drawing.Point(20, 166);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(322, 64);
            this.lblTotalAmount.Text = "0 đ";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCashTitle
            //
            this.lblCashTitle.AutoSize = true;
            this.lblCashTitle.Location = new System.Drawing.Point(20, 246);
            this.lblCashTitle.Name = "lblCashTitle";
            this.lblCashTitle.Text = "Tiền khách đưa (đ):";
            //
            // txtCashReceived
            //
            this.txtCashReceived.Location = new System.Drawing.Point(20, 274);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.Size = new System.Drawing.Size(322, 30);
            this.txtCashReceived.TabIndex = 3;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);
            //
            // lblChangeTitle
            //
            this.lblChangeTitle.AutoSize = true;
            this.lblChangeTitle.Location = new System.Drawing.Point(20, 324);
            this.lblChangeTitle.Name = "lblChangeTitle";
            this.lblChangeTitle.Text = "Tiền thừa trả lại khách:";
            //
            // lblChange
            //
            this.lblChange.Location = new System.Drawing.Point(20, 350);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(322, 40);
            this.lblChange.Text = "0 đ";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnCheckout
            //
            this.btnCheckout.Location = new System.Drawing.Point(20, 420);
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(322, 60);
            this.btnCheckout.TabIndex = 4;
            this.btnCheckout.Text = "THANH TOÁN (F9)";
            this.btnCheckout.UseVisualStyleBackColor = true;
            this.btnCheckout.Click += new System.EventHandler(this.btnCheckout_Click);
            //
            // btnClearCart
            //
            this.btnClearCart.Location = new System.Drawing.Point(20, 494);
            this.btnClearCart.Name = "btnClearCart";
            this.btnClearCart.Size = new System.Drawing.Size(322, 46);
            this.btnClearCart.TabIndex = 5;
            this.btnClearCart.Text = "HỦY GIỎ HÀNG";
            this.btnClearCart.UseVisualStyleBackColor = true;
            this.btnClearCart.Click += new System.EventHandler(this.btnClearCart_Click);
            //
            // FormPOS
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlLeft);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormPOS";
            this.Text = "Bán hàng (POS)";
            this.Load += new System.EventHandler(this.FormPOS_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormPOS_KeyDown);
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.pnlRight.ResumeLayout(false);
            this.pnlRight.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Label lblCustTitle;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Label lblCashTitle;
        private System.Windows.Forms.TextBox txtCashReceived;
        private System.Windows.Forms.Label lblChangeTitle;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Button btnCheckout;
        private System.Windows.Forms.Button btnClearCart;
    }
}
