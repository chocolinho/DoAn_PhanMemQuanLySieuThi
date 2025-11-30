namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    partial class ucDoiMatKhau
    {
        private System.ComponentModel.IContainer components = null;

        // Loại bỏ lblTenDN
        private System.Windows.Forms.Label lblMKCu;
        private System.Windows.Forms.Label lblMKMoi;
        private System.Windows.Forms.Label lblXacNhan;
        private System.Windows.Forms.Label lblTitle; // Thêm label cho tiêu đề

        // Loại bỏ txtTenDN
        private System.Windows.Forms.TextBox txtMKCu;
        private System.Windows.Forms.TextBox txtMKMoi;
        private System.Windows.Forms.TextBox txtXacNhan;

        private System.Windows.Forms.Button btnDoiMK;
        private System.Windows.Forms.Button btnHuy;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Required method for Designer support.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMKCu = new Label();
            lblMKMoi = new Label();
            lblXacNhan = new Label();
            txtMKCu = new TextBox();
            txtMKMoi = new TextBox();
            txtXacNhan = new TextBox();
            btnDoiMK = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTitle.ForeColor = Color.SeaGreen;
            lblTitle.Location = new Point(594, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(382, 107);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐỔI MẬT KHẨU";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMKCu
            // 
            lblMKCu.AutoSize = true;
            lblMKCu.Font = new Font("Segoe UI", 14F);
            lblMKCu.ForeColor = Color.DarkGreen;
            lblMKCu.Location = new Point(483, 263);
            lblMKCu.Name = "lblMKCu";
            lblMKCu.Size = new Size(152, 32);
            lblMKCu.TabIndex = 1;
            lblMKCu.Text = "Mật khẩu cũ:";
            // 
            // lblMKMoi
            // 
            lblMKMoi.AutoSize = true;
            lblMKMoi.Font = new Font("Segoe UI", 14F);
            lblMKMoi.ForeColor = Color.DarkGreen;
            lblMKMoi.Location = new Point(483, 354);
            lblMKMoi.Name = "lblMKMoi";
            lblMKMoi.Size = new Size(168, 32);
            lblMKMoi.TabIndex = 3;
            lblMKMoi.Text = "Mật khẩu mới:";
            // 
            // lblXacNhan
            // 
            lblXacNhan.AutoSize = true;
            lblXacNhan.Font = new Font("Segoe UI", 14F);
            lblXacNhan.ForeColor = Color.DarkGreen;
            lblXacNhan.Location = new Point(483, 437);
            lblXacNhan.Name = "lblXacNhan";
            lblXacNhan.Size = new Size(224, 32);
            lblXacNhan.TabIndex = 5;
            lblXacNhan.Text = "Xác nhận mật khẩu:";
            // 
            // txtMKCu
            // 
            txtMKCu.Font = new Font("Segoe UI", 14F);
            txtMKCu.Location = new Point(722, 274);
            txtMKCu.Margin = new Padding(3, 4, 3, 4);
            txtMKCu.Name = "txtMKCu";
            txtMKCu.Size = new Size(342, 39);
            txtMKCu.TabIndex = 2;
            txtMKCu.UseSystemPasswordChar = true;
            // 
            // txtMKMoi
            // 
            txtMKMoi.Font = new Font("Segoe UI", 14F);
            txtMKMoi.Location = new Point(722, 354);
            txtMKMoi.Margin = new Padding(3, 4, 3, 4);
            txtMKMoi.Name = "txtMKMoi";
            txtMKMoi.Size = new Size(342, 39);
            txtMKMoi.TabIndex = 4;
            txtMKMoi.UseSystemPasswordChar = true;
            // 
            // txtXacNhan
            // 
            txtXacNhan.Font = new Font("Segoe UI", 14F);
            txtXacNhan.Location = new Point(722, 434);
            txtXacNhan.Margin = new Padding(3, 4, 3, 4);
            txtXacNhan.Name = "txtXacNhan";
            txtXacNhan.Size = new Size(342, 39);
            txtXacNhan.TabIndex = 6;
            txtXacNhan.UseSystemPasswordChar = true;
            // 
            // btnDoiMK
            // 
            btnDoiMK.BackColor = Color.ForestGreen;
            btnDoiMK.FlatAppearance.BorderSize = 0;
            btnDoiMK.FlatStyle = FlatStyle.Flat;
            btnDoiMK.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnDoiMK.ForeColor = Color.White;
            btnDoiMK.Location = new Point(562, 531);
            btnDoiMK.Margin = new Padding(3, 4, 3, 4);
            btnDoiMK.Name = "btnDoiMK";
            btnDoiMK.Size = new Size(229, 60);
            btnDoiMK.TabIndex = 7;
            btnDoiMK.Text = "Đổi mật khẩu";
            btnDoiMK.UseVisualStyleBackColor = false;
            btnDoiMK.Click += btnDoiMK_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.Gainsboro;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnHuy.ForeColor = Color.DarkSlateGray;
            btnHuy.Location = new Point(814, 531);
            btnHuy.Margin = new Padding(3, 4, 3, 4);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(229, 60);
            btnHuy.TabIndex = 8;
            btnHuy.Text = "Thoát";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // ucDoiMatKhau
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            Controls.Add(lblTitle);
            Controls.Add(lblMKCu);
            Controls.Add(txtMKCu);
            Controls.Add(lblMKMoi);
            Controls.Add(txtMKMoi);
            Controls.Add(lblXacNhan);
            Controls.Add(txtXacNhan);
            Controls.Add(btnDoiMK);
            Controls.Add(btnHuy);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ucDoiMatKhau";
            Size = new Size(1941, 1155);
            Load += ucDoiMatKhau_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}