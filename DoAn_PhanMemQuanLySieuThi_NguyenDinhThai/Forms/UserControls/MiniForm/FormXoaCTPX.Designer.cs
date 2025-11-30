namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    partial class FormXoaCTPX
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
            lblTitle = new Label();
            label1 = new Label();
            lblMaPX = new Label();
            label2 = new Label();
            lblMaSP = new Label();
            label3 = new Label();
            lblSoLuong = new Label();
            label4 = new Label();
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
            lblTitle.Location = new Point(47, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(318, 32);
            lblTitle.TabIndex = 11;
            lblTitle.Text = "XÓA CHI TIẾT PHIẾU XUẤT";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 73);
            label1.Name = "label1";
            label1.Size = new Size(107, 20);
            label1.TabIndex = 12;
            label1.Text = "Mã Phiếu Xuất:";
            // 
            // lblMaPX
            // 
            lblMaPX.AutoSize = true;
            lblMaPX.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaPX.Location = new Point(177, 73);
            lblMaPX.Name = "lblMaPX";
            lblMaPX.Size = new Size(0, 23);
            lblMaPX.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 103);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 14;
            label2.Text = "Mã Sản Phẩm:";
            // 
            // lblMaSP
            // 
            lblMaSP.AutoSize = true;
            lblMaSP.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMaSP.Location = new Point(177, 103);
            lblMaSP.Name = "lblMaSP";
            lblMaSP.Size = new Size(0, 23);
            lblMaSP.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 133);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 16;
            label3.Text = "Số Lượng:";
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoLuong.Location = new Point(177, 133);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(0, 23);
            lblSoLuong.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 163);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 18;
            label4.Text = "Đơn Giá:";
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDonGia.Location = new Point(177, 163);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(0, 23);
            lblDonGia.TabIndex = 19;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Red;
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(77, 213);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(80, 35);
            btnXoa.TabIndex = 20;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(177, 213);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(80, 35);
            btnHuy.TabIndex = 21;
            btnHuy.Text = "Huỷ";
            btnHuy.Click += btnHuy_Click;
            // 
            // FormXoaCTPX
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 269);
            Controls.Add(lblTitle);
            Controls.Add(label1);
            Controls.Add(lblMaPX);
            Controls.Add(label2);
            Controls.Add(lblMaSP);
            Controls.Add(label3);
            Controls.Add(lblSoLuong);
            Controls.Add(label4);
            Controls.Add(lblDonGia);
            Controls.Add(btnXoa);
            Controls.Add(btnHuy);
            Name = "FormXoaCTPX";
            Text = "FormXoaCTPX";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label label1;
        private Label lblMaPX;
        private Label label2;
        private Label lblMaSP;
        private Label label3;
        private Label lblSoLuong;
        private Label label4;
        private Label lblDonGia;
        private Button btnXoa;
        private Button btnHuy;
    }
}