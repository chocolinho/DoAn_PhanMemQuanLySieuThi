namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    partial class FormThemCTPX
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
            lblMaSP = new Label();
            lblSoLuong = new Label();
            txtSoLuong = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            cboMaPX = new ComboBox();
            cboMaSP = new ComboBox();
            SuspendLayout();
            // 
            // lblMaPN
            // 
            lblMaPN.AutoSize = true;
            lblMaPN.Location = new Point(32, 32);
            lblMaPN.Name = "lblMaPN";
            lblMaPN.Size = new Size(107, 20);
            lblMaPN.TabIndex = 10;
            lblMaPN.Text = "Mã Phiếu Xuất:";
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Location = new Point(32, 72);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(102, 20);
            lblMaSP.TabIndex = 12;
            lblMaSP.Text = "Mã Sản Phẩm:";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(32, 112);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(75, 20);
            lblSoLuong.TabIndex = 14;
            lblSoLuong.Text = "Số Lượng:";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(152, 109);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(250, 27);
            txtSoLuong.TabIndex = 15;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(32, 152);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(66, 20);
            lblDonGia.TabIndex = 16;
            lblDonGia.Text = "Đơn Giá:";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(152, 149);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(250, 27);
            txtDonGia.TabIndex = 17;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(102, 202);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(100, 30);
            btnLuu.TabIndex = 18;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(222, 202);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 30);
            btnHuy.TabIndex = 19;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // cboMaPX
            // 
            cboMaPX.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaPX.Location = new Point(152, 24);
            cboMaPX.Name = "cboMaPX";
            cboMaPX.Size = new Size(250, 28);
            cboMaPX.TabIndex = 20;
            // 
            // cboMaSP
            // 
            cboMaSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaSP.Location = new Point(152, 64);
            cboMaSP.Name = "cboMaSP";
            cboMaSP.Size = new Size(250, 28);
            cboMaSP.TabIndex = 21;
            // 
            // FormThemCTPX
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(439, 251);
            Controls.Add(cboMaPX);
            Controls.Add(cboMaSP);
            Controls.Add(lblMaPN);
            Controls.Add(lblMaSP);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            Name = "FormThemCTPX";
            Text = "FormThemCTPX";
            Load += FormThemCTPX_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaPN;
        private Label lblMaSP;
        private Label lblSoLuong;
        private TextBox txtSoLuong;
        private Label lblDonGia;
        private TextBox txtDonGia;
        private Button btnLuu;
        private Button btnHuy;
        private ComboBox cboMaPX;
        private ComboBox cboMaSP;
    }
}