namespace MiniSupermarket.WinForms {
    partial class FormUserManagement {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnToggleLock = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.pnlInput.SuspendLayout();
            this.SuspendLayout();
            //
            // dgvUsers
            //
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.Location = new System.Drawing.Point(16, 16);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(680, 628);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);
            //
            // pnlInput
            //
            this.pnlInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlInput.Controls.Add(this.lblUsername);
            this.pnlInput.Controls.Add(this.txtUsername);
            this.pnlInput.Controls.Add(this.lblFullName);
            this.pnlInput.Controls.Add(this.txtFullName);
            this.pnlInput.Controls.Add(this.lblPassword);
            this.pnlInput.Controls.Add(this.txtPassword);
            this.pnlInput.Controls.Add(this.lblRole);
            this.pnlInput.Controls.Add(this.cboRole);
            this.pnlInput.Controls.Add(this.btnAddUser);
            this.pnlInput.Controls.Add(this.btnResetPassword);
            this.pnlInput.Controls.Add(this.btnToggleLock);
            this.pnlInput.Controls.Add(this.lblHint);
            this.pnlInput.Location = new System.Drawing.Point(712, 16);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new System.Drawing.Size(322, 628);
            //
            // Các ô nhập liệu
            //
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(16, 18);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Text = "Tên đăng nhập:";
            this.txtUsername.Location = new System.Drawing.Point(16, 44);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(290, 30);
            this.txtUsername.TabIndex = 1;
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(16, 88);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Text = "Họ và tên nhân viên:";
            this.txtFullName.Location = new System.Drawing.Point(16, 114);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(290, 30);
            this.txtFullName.TabIndex = 2;
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(16, 158);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Mật khẩu:";
            this.txtPassword.Location = new System.Drawing.Point(16, 184);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(290, 30);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(16, 228);
            this.lblRole.Name = "lblRole";
            this.lblRole.Text = "Vai trò:";
            this.cboRole.Location = new System.Drawing.Point(16, 254);
            this.cboRole.Name = "cboRole";
            this.cboRole.Size = new System.Drawing.Size(290, 30);
            this.cboRole.TabIndex = 4;
            //
            // Các nút chức năng
            //
            this.btnAddUser.Location = new System.Drawing.Point(16, 308);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(290, 42);
            this.btnAddUser.TabIndex = 5;
            this.btnAddUser.Text = "Thêm tài khoản";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            this.btnResetPassword.Location = new System.Drawing.Point(16, 360);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(290, 42);
            this.btnResetPassword.TabIndex = 6;
            this.btnResetPassword.Text = "Đặt lại mật khẩu";
            this.btnResetPassword.UseVisualStyleBackColor = true;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            this.btnToggleLock.Location = new System.Drawing.Point(16, 412);
            this.btnToggleLock.Name = "btnToggleLock";
            this.btnToggleLock.Size = new System.Drawing.Size(290, 42);
            this.btnToggleLock.TabIndex = 7;
            this.btnToggleLock.Text = "Khóa / Mở khóa";
            this.btnToggleLock.UseVisualStyleBackColor = true;
            this.btnToggleLock.Click += new System.EventHandler(this.btnToggleLock_Click);
            this.lblHint.Location = new System.Drawing.Point(16, 470);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(290, 80);
            this.lblHint.Text = "Chọn một dòng trên lưới để đặt lại mật khẩu hoặc khóa tài khoản. Để trống ô mật khẩu khi đặt lại thì mật khẩu về 123456.";
            //
            // FormUserManagement
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 660);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.dgvUsers);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormUserManagement";
            this.Text = "Quản trị Tài khoản";
            this.Load += new System.EventHandler(this.FormUserManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnToggleLock;
        private System.Windows.Forms.Label lblHint;
    }
}
