namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    partial class FormSuaCTHD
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
            lblMaHD = new Label();
            txtMaHD = new TextBox();
            lblMaSP = new Label();
            txtMaSP = new TextBox();
            lblSoLuong = new Label();
            txtSoLuong = new TextBox();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            btnCapNhat = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaHD.Location = new Point(30, 25);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(111, 23);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "Mã Hóa Đơn";
            // 
            // txtMaHD
            // 
            txtMaHD.Font = new Font("Segoe UI", 10F);
            txtMaHD.Location = new Point(160, 22);
            txtMaHD.Name = "txtMaHD";
            txtMaHD.ReadOnly = true;
            txtMaHD.Size = new Size(220, 30);
            txtMaHD.TabIndex = 1;
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaSP.Location = new Point(30, 65);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(119, 23);
            lblMaSP.TabIndex = 2;
            lblMaSP.Text = "Mã Sản Phẩm";
            // 
            // txtMaSP
            // 
            txtMaSP.Font = new Font("Segoe UI", 10F);
            txtMaSP.Location = new Point(160, 62);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.ReadOnly = true;
            txtMaSP.Size = new Size(220, 30);
            txtMaSP.TabIndex = 3;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoLuong.Location = new Point(30, 105);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(87, 23);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Số Lượng";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 10F);
            txtSoLuong.Location = new Point(160, 102);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(220, 30);
            txtSoLuong.TabIndex = 5;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDonGia.Location = new Point(30, 145);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(75, 23);
            lblDonGia.TabIndex = 6;
            lblDonGia.Text = "Đơn Giá";
            // 
            // txtDonGia
            // 
            txtDonGia.Font = new Font("Segoe UI", 10F);
            txtDonGia.Location = new Point(160, 142);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(220, 30);
            txtDonGia.TabIndex = 7;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.LightGreen;
            btnCapNhat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCapNhat.Location = new Point(80, 200);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(130, 38);
            btnCapNhat.TabIndex = 8;
            btnCapNhat.Text = " Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.LightCoral;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.Location = new Point(220, 200);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(130, 38);
            btnHuy.TabIndex = 9;
            btnHuy.Text = " Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // FormSuaCTHD
            // 
            ClientSize = new Size(420, 270);
            Controls.Add(lblMaHD);
            Controls.Add(txtMaHD);
            Controls.Add(lblMaSP);
            Controls.Add(txtMaSP);
            Controls.Add(lblSoLuong);
            Controls.Add(txtSoLuong);
            Controls.Add(lblDonGia);
            Controls.Add(txtDonGia);
            Controls.Add(btnCapNhat);
            Controls.Add(btnHuy);
            Name = "FormSuaCTHD";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sửa Chi Tiết Hóa Đơn";
            Load += FormSuaCTHD_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblMaHD, lblMaSP, lblSoLuong, lblDonGia;
        private TextBox txtMaHD, txtMaSP, txtSoLuong, txtDonGia;
        private Button btnCapNhat, btnHuy;

        #endregion
    }
}
