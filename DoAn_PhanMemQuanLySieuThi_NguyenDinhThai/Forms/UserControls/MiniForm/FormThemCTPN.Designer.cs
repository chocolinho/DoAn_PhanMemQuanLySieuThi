namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm

{

    partial class FormThemCTPN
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
        private System.Windows.Forms.Label lblMaPN;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.ComboBox cboMaSP;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;

        private void InitializeComponent()
        {
            lblMaPN = new Label();
            lblMaSP = new Label();
            cboMaSP = new ComboBox();
            lblSoLuong = new Label();
            txtSoLuong = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            txtMaPN = new TextBox();
            SuspendLayout();
            // 
            // lblMaPN
            // 
            lblMaPN.AutoSize = true;
            lblMaPN.Location = new Point(30, 30);
            lblMaPN.Name = "lblMaPN";
            lblMaPN.Size = new Size(113, 20);
            lblMaPN.TabIndex = 0;
            lblMaPN.Text = "Mã Phiếu Nhập:";
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Location = new Point(30, 70);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(102, 20);
            lblMaSP.TabIndex = 2;
            lblMaSP.Text = "Mã Sản Phẩm:";
            // 
            // cboMaSP
            // 
            cboMaSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaSP.Location = new Point(150, 67);
            cboMaSP.Name = "cboMaSP";
            cboMaSP.Size = new Size(250, 28);
            cboMaSP.TabIndex = 3;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(30, 110);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(75, 20);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Số Lượng:";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(150, 107);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(250, 27);
            txtSoLuong.TabIndex = 5;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(30, 150);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(66, 20);
            lblDonGia.TabIndex = 6;
            lblDonGia.Text = "Đơn Giá:";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(150, 147);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(250, 27);
            txtDonGia.TabIndex = 7;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(100, 200);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(100, 30);
            btnLuu.TabIndex = 8;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(220, 200);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 30);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // txtMaPN
            // 
            txtMaPN.Location = new Point(150, 27);
            txtMaPN.Name = "txtMaPN";
            txtMaPN.Size = new Size(250, 27);
            txtMaPN.TabIndex = 10;
            // 
            // FormThemCTPN
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 270);
            Controls.Add(txtMaPN);
            Controls.Add(lblMaPN);
            Controls.Add(lblMaSP);
            Controls.Add(cboMaSP);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormThemCTPN";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm Chi Tiết Phiếu Nhập";
            Load += FormThemCTPN_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMaPN;
    }
}