namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    partial class FormThemCTHD
    {

        private System.Windows.Forms.Label lblMaHD;
        private System.Windows.Forms.TextBox txtMaHD;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.TextBox txtMaSP;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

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
            lblMaHD = new Label();
            txtMaHD = new TextBox();
            lblMaSP = new Label();
            txtMaSP = new TextBox();
            lblSoLuong = new Label();
            txtSoLuong = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(30, 20);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(94, 20);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "Mã Hóa Đơn";
            // 
            // txtMaHD
            // 
            txtMaHD.Location = new Point(150, 17);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.Size = new Size(200, 27);
            txtMaHD.TabIndex = 1;
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Location = new Point(30, 60);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(99, 20);
            lblMaSP.TabIndex = 2;
            lblMaSP.Text = "Mã Sản Phẩm";
            // 
            // txtMaSP
            // 
            txtMaSP.Location = new Point(150, 57);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(200, 27);
            txtMaSP.TabIndex = 3;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(30, 100);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(72, 20);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Số Lượng";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(150, 97);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(200, 27);
            txtSoLuong.TabIndex = 5;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(30, 140);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(63, 20);
            lblDonGia.TabIndex = 6;
            lblDonGia.Text = "Đơn Giá";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(150, 137);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(200, 27);
            txtDonGia.TabIndex = 7;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(80, 190);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(90, 35);
            btnLuu.TabIndex = 8;
            btnLuu.Text = " Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(200, 190);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(90, 35);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // FormThemCTHD
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 250);
            Controls.Add(lblMaHD);
            Controls.Add(txtMaHD);
            Controls.Add(lblMaSP);
            Controls.Add(txtMaSP);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            Name = "FormThemCTHD";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm Chi Tiết Hóa Đơn";
            Load += FormThemCTHD_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}