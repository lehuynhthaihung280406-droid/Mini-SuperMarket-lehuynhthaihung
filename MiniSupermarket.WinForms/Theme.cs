namespace MiniSupermarket.WinForms {
    // Bảng màu và hàm tạo kiểu dùng chung cho toàn bộ giao diện
    internal static class Theme {
        public static readonly Color Primary = Color.FromArgb(46, 125, 50);     // Xanh lá siêu thị
        public static readonly Color PrimaryDark = Color.FromArgb(27, 94, 32);
        public static readonly Color PrimaryLight = Color.FromArgb(232, 245, 233);
        public static readonly Color Background = Color.FromArgb(243, 246, 244);
        public static readonly Color Info = Color.FromArgb(21, 101, 192);       // Xanh dương (Sửa)
        public static readonly Color Danger = Color.FromArgb(198, 40, 40);      // Đỏ (Xóa)
        public static readonly Color Warning = Color.FromArgb(239, 108, 0);     // Cam (Chuyển màn hình)
        public static readonly Color Neutral = Color.FromArgb(96, 125, 139);    // Xám xanh (Tải lại)
        public static readonly Color Border = Color.FromArgb(222, 226, 230);
        public static readonly Color TextDark = Color.FromArgb(33, 37, 41);
        public static readonly Color TextMuted = Color.FromArgb(90, 98, 106);

        private const string FontName = "Segoe UI";

        public static void StyleForm(Form form) {
            form.BackColor = Background;
            form.ForeColor = TextDark;
            form.Font = new Font(FontName, 10F);
        }

        // Thanh tiêu đề màu xanh phía trên cùng
        public static void StyleHeader(Panel header, Label title, Label subtitle, Label userInfo, Button logout) {
            header.BackColor = Primary;
            title.BackColor = Color.Transparent;
            title.ForeColor = Color.White;
            title.Font = new Font(FontName, 16F, FontStyle.Bold);
            subtitle.BackColor = Color.Transparent;
            subtitle.ForeColor = Color.FromArgb(200, 230, 201);
            subtitle.Font = new Font(FontName, 9F);
            userInfo.BackColor = Color.Transparent;
            userInfo.ForeColor = Color.White;
            userInfo.Font = new Font(FontName, 10F);
            StyleOutlineButton(logout);
        }

        // Khung trắng bo viền nhẹ chứa các ô nhập liệu
        public static void StyleCard(Panel card) {
            card.BackColor = Color.White;
            card.Paint += (s, e) => {
                using var pen = new Pen(Border);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
        }

        public static void StyleLabels(params Label[] labels) {
            foreach (var l in labels) {
                l.ForeColor = TextMuted;
                l.BackColor = Color.Transparent;
            }
        }

        public static void StyleInputs(params TextBox[] boxes) {
            foreach (var t in boxes) {
                t.BorderStyle = BorderStyle.FixedSingle;
                t.Font = new Font(FontName, 10.5F);
                if (t.ReadOnly) t.BackColor = Color.FromArgb(238, 241, 243);
            }
        }

        public static void StyleCombos(params ComboBox[] boxes) {
            foreach (var c in boxes) {
                c.DropDownStyle = ComboBoxStyle.DropDownList;
                c.FlatStyle = FlatStyle.Flat;
                c.BackColor = Color.White;
                c.Font = new Font(FontName, 10.5F);
            }
        }

        public static void StyleNumerics(params NumericUpDown[] boxes) {
            foreach (var n in boxes) {
                n.BorderStyle = BorderStyle.FixedSingle;
                n.Font = new Font(FontName, 10.5F);
                n.ThousandsSeparator = true;
                n.TextAlign = HorizontalAlignment.Right;
            }
        }

        // Thẻ thống kê (KPI) nền màu, chữ trắng
        public static void StyleKpiCard(Panel card, Label caption, Label value, Color color) {
            card.BackColor = color;
            caption.BackColor = Color.Transparent;
            caption.ForeColor = Color.FromArgb(235, 245, 235);
            caption.Font = new Font(FontName, 10.5F);
            value.BackColor = Color.Transparent;
            value.ForeColor = Color.White;
            value.Font = new Font(FontName, 22F, FontStyle.Bold);
        }

        // Nút đặc (nền màu, chữ trắng)
        public static void StyleButton(Button b, Color color) {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(color, 0.08F);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(color, 0.2F);
            b.UseVisualStyleBackColor = false;
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.Font = new Font(FontName, 10F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            // Khi nút bị khóa (ví dụ Cashier không được xóa) thì chuyển sang màu xám
            b.EnabledChanged += (s, e) => {
                if (b.Enabled) {
                    b.BackColor = color;
                    b.ForeColor = Color.White;
                    b.Cursor = Cursors.Hand;
                } else {
                    b.BackColor = Color.FromArgb(224, 224, 224);
                    b.ForeColor = Color.FromArgb(120, 120, 120);
                    b.Cursor = Cursors.No;
                }
            };
        }

        // Nút viền (nền trắng, chữ xanh) dùng trên thanh tiêu đề
        public static void StyleOutlineButton(Button b) {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = PrimaryLight;
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 230, 201);
            b.UseVisualStyleBackColor = false;
            b.BackColor = Color.White;
            b.ForeColor = PrimaryDark;
            b.Font = new Font(FontName, 10F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
        }

        // Bảng dữ liệu: tiêu đề xanh, dòng xen kẽ, chọn dòng màu xanh nhạt, đổi tên cột sang tiếng Việt
        public static void StyleGrid(DataGridView g, Dictionary<string, (string Header, float Weight)> columns) {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Color.White;
            g.GridColor = Border;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.RowHeadersVisible = false;
            g.AllowUserToResizeRows = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 40;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(FontName, 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            g.RowTemplate.Height = 34;
            g.DefaultCellStyle.Font = new Font(FontName, 10F);
            g.DefaultCellStyle.ForeColor = TextDark;
            g.DefaultCellStyle.BackColor = Color.White;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 201);
            g.DefaultCellStyle.SelectionForeColor = TextDark;
            g.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 247);

            g.DataBindingComplete += (s, e) => {
                foreach (DataGridViewColumn c in g.Columns) {
                    if (columns.TryGetValue(c.DataPropertyName, out var info)) {
                        c.HeaderText = info.Header;
                        c.FillWeight = info.Weight;
                    }
                }
                g.ClearSelection();
            };
        }
    }
}
