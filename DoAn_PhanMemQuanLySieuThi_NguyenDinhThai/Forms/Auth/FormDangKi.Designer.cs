namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    partial class FormDangKi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDangKi));
            button1 = new Button();
            btnThoat = new Button();
            label2 = new Label();
            txtMatKhau = new TextBox();
            label1 = new Label();
            txtTenDangNhap = new TextBox();
            panel1 = new Panel();
            label3 = new Label();
            label4 = new Label();
            txtNhapLaiMK = new TextBox();
            label5 = new Label();
            txtMaNhanVien = new TextBox();
            cboChucVu = new ComboBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            button1.Location = new Point(52, 531);
            button1.Name = "button1";
            button1.Size = new Size(148, 44);
            button1.TabIndex = 14;
            button1.Text = "Đăng Kí";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnDangKi1_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnThoat.Location = new Point(257, 531);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(148, 44);
            btnThoat.TabIndex = 13;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(28, 335);
            label2.Name = "label2";
            label2.Size = new Size(98, 25);
            label2.TabIndex = 12;
            label2.Text = "Mật khẩu:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(213, 338);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(208, 27);
            txtMatKhau.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(28, 290);
            label1.Name = "label1";
            label1.Size = new Size(143, 25);
            label1.TabIndex = 10;
            label1.Text = "Tên đăng nhập:";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(213, 288);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(208, 27);
            txtTenDangNhap.TabIndex = 9;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(438, 253);
            panel1.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(28, 432);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 18;
            label3.Text = "Chức vụ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(28, 385);
            label4.Name = "label4";
            label4.Size = new Size(173, 25);
            label4.TabIndex = 16;
            label4.Text = "Nhập lại mật khẩu:";
            // 
            // txtNhapLaiMK
            // 
            txtNhapLaiMK.Location = new Point(213, 383);
            txtNhapLaiMK.Name = "txtNhapLaiMK";
            txtNhapLaiMK.Size = new Size(208, 27);
            txtNhapLaiMK.TabIndex = 15;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(28, 479);
            label5.Name = "label5";
            label5.Size = new Size(133, 25);
            label5.TabIndex = 20;
            label5.Text = "Mã nhân viên:";
            // 
            // txtMaNhanVien
            // 
            txtMaNhanVien.Location = new Point(213, 480);
            txtMaNhanVien.Name = "txtMaNhanVien";
            txtMaNhanVien.Size = new Size(208, 27);
            txtMaNhanVien.TabIndex = 19;
            // 
            // cboChucVu
            // 
            cboChucVu.FormattingEnabled = true;
            cboChucVu.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboChucVu.Location = new Point(213, 434);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(208, 28);
            cboChucVu.TabIndex = 21;
            // 
            // FormDangKi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(460, 602);
            Controls.Add(cboChucVu);
            Controls.Add(label5);
            Controls.Add(txtMaNhanVien);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(txtNhapLaiMK);
            Controls.Add(button1);
            Controls.Add(btnThoat);
            Controls.Add(label2);
            Controls.Add(txtMatKhau);
            Controls.Add(label1);
            Controls.Add(txtTenDangNhap);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FormDangKi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DangKi";
            Load += DangKi_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button btnThoat;
        private Label label2;
        private TextBox txtMatKhau;
        private Label label1;
        private TextBox txtTenDangNhap;
        private Panel panel1;
        private Label label3;
        private Label label4;
        private TextBox txtNhapLaiMK;
        private Label label5;
        private TextBox txtMaNhanVien;
        private ComboBox cboChucVu;
    }
}