namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    partial class FormDangNhap
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDangNhap));
            panel1 = new Panel();
            txtTenDangNhap = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtMatKhau = new TextBox();
            btnDangNhap = new Button();
            btnDangKi = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(438, 253);
            panel1.TabIndex = 0;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(198, 287);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(208, 27);
            txtTenDangNhap.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(29, 289);
            label1.Name = "label1";
            label1.Size = new Size(143, 25);
            label1.TabIndex = 2;
            label1.Text = "Tên đăng nhập:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(29, 334);
            label2.Name = "label2";
            label2.Size = new Size(98, 25);
            label2.TabIndex = 4;
            label2.Text = "Mật khẩu:";
            label2.Click += label2_Click;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(198, 337);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new Size(208, 27);
            txtMatKhau.TabIndex = 3;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDangNhap.Location = new Point(57, 397);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(148, 44);
            btnDangNhap.TabIndex = 7;
            btnDangNhap.Text = "Đăng Nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap1_Click_1;
            // 
            // btnDangKi
            // 
            btnDangKi.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnDangKi.Location = new Point(258, 397);
            btnDangKi.Name = "btnDangKi";
            btnDangKi.Size = new Size(148, 44);
            btnDangKi.TabIndex = 8;
            btnDangKi.Text = "Đăng Kí";
            btnDangKi.UseVisualStyleBackColor = true;
            btnDangKi.Click += btnDangKi_Click;
            // 
            // FormDangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.SeaGreen;
            ClientSize = new Size(460, 470);
            Controls.Add(btnDangKi);
            Controls.Add(btnDangNhap);
            Controls.Add(label2);
            Controls.Add(txtMatKhau);
            Controls.Add(label1);
            Controls.Add(txtTenDangNhap);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dang Nhap";
            Load += DangNhap_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtTenDangNhap;
        private Label label1;
        private Label label2;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnDangKi;
    }
}
