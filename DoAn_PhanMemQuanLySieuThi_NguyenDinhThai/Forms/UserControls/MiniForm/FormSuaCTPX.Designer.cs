namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    partial class FormSuaCTPX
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
            lblMaPN = new Label();
            cboMaPX = new ComboBox();
            lblMaSP = new Label();
            cboMaSP = new ComboBox();
            lblSoLuong = new Label();
            txtSoLuong = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblMaPN
            // 
            lblMaPN.AutoSize = true;
            lblMaPN.Location = new Point(46, 72);
            lblMaPN.Name = "lblMaPN";
            lblMaPN.Size = new Size(54, 20);
            lblMaPN.TabIndex = 10;
            lblMaPN.Text = "Mã PX:";
            // 
            // cboMaPX
            // 
            cboMaPX.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaPX.Enabled = false;
            cboMaPX.Location = new Point(136, 72);
            cboMaPX.Name = "cboMaPX";
            cboMaPX.Size = new Size(200, 28);
            cboMaPX.TabIndex = 11;
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Location = new Point(46, 116);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(53, 20);
            lblMaSP.TabIndex = 12;
            lblMaSP.Text = "Mã SP:";
            // 
            // cboMaSP
            // 
            cboMaSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaSP.Enabled = false;
            cboMaSP.Location = new Point(136, 112);
            cboMaSP.Name = "cboMaSP";
            cboMaSP.Size = new Size(200, 28);
            cboMaSP.TabIndex = 13;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(46, 156);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(72, 20);
            lblSoLuong.TabIndex = 14;
            lblSoLuong.Text = "Số lượng:";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(136, 152);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(200, 27);
            txtSoLuong.TabIndex = 15;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(46, 196);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(65, 20);
            lblDonGia.TabIndex = 16;
            lblDonGia.Text = "Đơn giá:";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(136, 192);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(200, 27);
            txtDonGia.TabIndex = 17;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(76, 246);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(100, 35);
            btnLuu.TabIndex = 18;
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(196, 246);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 35);
            btnHuy.TabIndex = 19;
            btnHuy.Text = " Hủy";
            btnHuy.Click += btnHuy_Click;
            // 
            // FormSuaCTPX
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 353);
            Controls.Add(lblMaPN);
            Controls.Add(cboMaPX);
            Controls.Add(lblMaSP);
            Controls.Add(cboMaSP);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            Name = "FormSuaCTPX";
            Text = "FormSuaCTPX";
            Load += FormSuaCTPX_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaPN;
        private ComboBox cboMaPX;
        private Label lblMaSP;
        private ComboBox cboMaSP;
        private Label lblSoLuong;
        private TextBox txtSoLuong;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Button btnLuu;
        private Button btnHuy;
    }
}