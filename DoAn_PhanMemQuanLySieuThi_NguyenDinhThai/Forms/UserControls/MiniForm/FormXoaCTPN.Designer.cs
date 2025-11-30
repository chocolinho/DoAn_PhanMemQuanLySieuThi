namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    partial class FormXoaCTPN
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            lblMaPN = new Label();
            lblMaSP = new Label();
            lblSoLuong = new Label();
            lblDonGia = new Label();
            btnXoa = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkRed;
            lblTitle.Location = new Point(60, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(323, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "XÓA CHI TIẾT PHIẾU NHẬP";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 70);
            label1.Name = "label1";
            label1.Size = new Size(113, 20);
            label1.TabIndex = 1;
            label1.Text = "Mã Phiếu Nhập:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 100);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 3;
            label2.Text = "Mã Sản Phẩm:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 130);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 5;
            label3.Text = "Số Lượng:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 160);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 7;
            label4.Text = "Đơn Giá:";
            // 
            // lblMaPN
            // 
            lblMaPN.AutoSize = true;
            lblMaPN.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaPN.Location = new Point(150, 70);
            lblMaPN.Name = "lblMaPN";
            lblMaPN.Size = new Size(0, 23);
            lblMaPN.TabIndex = 2;
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaSP.Location = new Point(150, 100);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(0, 23);
            lblMaSP.TabIndex = 4;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoLuong.Location = new Point(150, 130);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(0, 23);
            lblSoLuong.TabIndex = 6;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDonGia.Location = new Point(150, 160);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(0, 23);
            lblDonGia.TabIndex = 8;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(50, 210);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 35);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(150, 210);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(80, 35);
            btnHuy.TabIndex = 10;
            btnHuy.Text = "Huỷ";
            btnHuy.Click += btnHuy_Click;
            // 
            // FormXoaCTPN
            // 
            ClientSize = new Size(395, 280);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Controls.Add(lblMaPN);
            Controls.Add(label2);
            Controls.Add(lblMaSP);
            Controls.Add(label3);
            Controls.Add(lblSoLuong);
            Controls.Add(label4);
            Controls.Add(lblDonGia);
            Controls.Add(btnXoa);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormXoaCTPN";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xoá Chi Tiết Phiếu Nhập";
            Load += FormXoaCTPN_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lblMaPN;
        private Label lblMaSP;
        private Label lblSoLuong;
        private Label lblDonGia;
        private Button btnXoa;
        private Button btnHuy;
    }
}
