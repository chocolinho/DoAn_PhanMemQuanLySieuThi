namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    partial class FormSuaCTPN
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMaPN = new Label();
            lblMaSP = new Label();
            lblSoLuong = new Label();
            lblDonGia = new Label();
            cboMaPN = new ComboBox();
            cboMaSP = new ComboBox();
            txtSoLuong = new TextBox();
            txtDonGia = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblMaPN
            // 
            lblMaPN.AutoSize = true;
            lblMaPN.Location = new Point(30, 30);
            lblMaPN.Name = "lblMaPN";
            lblMaPN.Size = new Size(66, 23);
            lblMaPN.TabIndex = 0;
            lblMaPN.Text = "Mã PN:";
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Location = new Point(30, 70);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(62, 23);
            lblMaSP.TabIndex = 2;
            lblMaSP.Text = "Mã SP:";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(30, 110);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(82, 23);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Số lượng:";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(30, 150);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(74, 23);
            lblDonGia.TabIndex = 6;
            lblDonGia.Text = "Đơn giá:";
            // 
            // cboMaPN
            // 
            cboMaPN.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaPN.Enabled = false;
            cboMaPN.Location = new Point(120, 26);
            cboMaPN.Name = "cboMaPN";
            cboMaPN.Size = new Size(200, 31);
            cboMaPN.TabIndex = 1;
            // 
            // cboMaSP
            // 
            cboMaSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMaSP.Enabled = false;
            cboMaSP.Location = new Point(120, 66);
            cboMaSP.Name = "cboMaSP";
            cboMaSP.Size = new Size(200, 31);
            cboMaSP.TabIndex = 3;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(120, 106);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(200, 30);
            txtSoLuong.TabIndex = 5;
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(120, 146);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(200, 30);
            txtDonGia.TabIndex = 7;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(60, 200);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(100, 35);
            btnLuu.TabIndex = 8;
            btnLuu.Text = "Lưu";
            btnLuu.Click += btnLuu_Click_1;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(180, 200);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(100, 35);
            btnHuy.TabIndex = 9;
            btnHuy.Text = " Hủy";
            btnHuy.Click += btnHuy_Click_1;
            // 
            // FormSuaCTPN
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 270);
            Controls.Add(lblMaPN);
            Controls.Add(cboMaPN);
            Controls.Add(lblMaSP);
            Controls.Add(cboMaSP);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(btnLuu);
            Controls.Add(btnHuy);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSuaCTPN";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sửa Chi Tiết Phiếu Nhập";
            Load += FormSuaCTPN_Load;
            ResumeLayout(false);
            PerformLayout();
        }


        private System.Windows.Forms.ComboBox cboMaPN;
        private System.Windows.Forms.ComboBox cboMaSP;
        private System.Windows.Forms.TextBox txtSoLuong;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label lblMaPN;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
