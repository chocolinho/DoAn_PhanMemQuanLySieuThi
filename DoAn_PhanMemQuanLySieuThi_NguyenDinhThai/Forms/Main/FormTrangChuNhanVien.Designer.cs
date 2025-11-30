namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    partial class FormTrangChuNhanVien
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTrangChuNhanVien));
            panel2 = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            btnHoaDon = new Button();
            imageList1 = new ImageList(components);
            btnDangXuat = new Button();
            btnPhieuXuat = new Button();
            btnPhieuNhap = new Button();
            button8 = new Button();
            button4 = new Button();
            button2 = new Button();
            btnDoiMK = new Button();
            panel3 = new Panel();
            panelMain = new Panel();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.SeaGreen;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(255, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1669, 148);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(674, 41);
            label1.Name = "label1";
            label1.Size = new Size(488, 62);
            label1.TabIndex = 0;
            label1.Text = "HỆ THỐNG QUẢN LÝ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.UseWaitCursor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(1, 136, 70);
            panel1.Controls.Add(btnHoaDon);
            panel1.Controls.Add(btnDangXuat);
            panel1.Controls.Add(btnPhieuXuat);
            panel1.Controls.Add(btnPhieuNhap);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnDoiMK);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(255, 1031);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackgroundImageLayout = ImageLayout.Stretch;
            btnHoaDon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.ImageIndex = 8;
            btnHoaDon.ImageList = imageList1;
            btnHoaDon.Location = new Point(29, 187);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(194, 51);
            btnHoaDon.TabIndex = 9;
            btnHoaDon.Text = "   HOÁ ĐƠN";
            btnHoaDon.TextAlign = ContentAlignment.MiddleRight;
            btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHoaDon.UseVisualStyleBackColor = true;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "reset-password.png");
            imageList1.Images.SetKeyName(1, "customer.png");
            imageList1.Images.SetKeyName(2, "supplier.png");
            imageList1.Images.SetKeyName(3, "best-product.png");
            imageList1.Images.SetKeyName(4, "box.png");
            imageList1.Images.SetKeyName(5, "inventory.png");
            imageList1.Images.SetKeyName(6, "dispatch-note.png");
            imageList1.Images.SetKeyName(7, "question.png");
            imageList1.Images.SetKeyName(8, "invoice.png");
            imageList1.Images.SetKeyName(9, "switch.png");
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackgroundImageLayout = ImageLayout.Stretch;
            btnDangXuat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.ImageIndex = 9;
            btnDangXuat.ImageList = imageList1;
            btnDangXuat.Location = new Point(29, 586);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(194, 51);
            btnDangXuat.TabIndex = 10;
            btnDangXuat.Text = "  ĐĂNG XUẤT";
            btnDangXuat.TextAlign = ContentAlignment.MiddleRight;
            btnDangXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnPhieuXuat
            // 
            btnPhieuXuat.BackgroundImageLayout = ImageLayout.Stretch;
            btnPhieuXuat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPhieuXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhieuXuat.ImageIndex = 6;
            btnPhieuXuat.ImageList = imageList1;
            btnPhieuXuat.Location = new Point(29, 472);
            btnPhieuXuat.Name = "btnPhieuXuat";
            btnPhieuXuat.Size = new Size(194, 51);
            btnPhieuXuat.TabIndex = 7;
            btnPhieuXuat.Text = "  PHIẾU XUẤT";
            btnPhieuXuat.TextAlign = ContentAlignment.MiddleRight;
            btnPhieuXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhieuXuat.UseVisualStyleBackColor = true;
            btnPhieuXuat.Click += btnPhieuXuat_Click;
            // 
            // btnPhieuNhap
            // 
            btnPhieuNhap.BackgroundImageLayout = ImageLayout.Stretch;
            btnPhieuNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPhieuNhap.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhieuNhap.ImageIndex = 5;
            btnPhieuNhap.ImageList = imageList1;
            btnPhieuNhap.Location = new Point(29, 415);
            btnPhieuNhap.Name = "btnPhieuNhap";
            btnPhieuNhap.Size = new Size(194, 51);
            btnPhieuNhap.TabIndex = 6;
            btnPhieuNhap.Text = " PHIẾU NHẬP";
            btnPhieuNhap.TextAlign = ContentAlignment.MiddleRight;
            btnPhieuNhap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhieuNhap.UseVisualStyleBackColor = true;
            btnPhieuNhap.Click += btnPhieuNhap_Click;
            // 
            // button8
            // 
            button8.BackgroundImageLayout = ImageLayout.Stretch;
            button8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ImageAlign = ContentAlignment.MiddleLeft;
            button8.ImageIndex = 4;
            button8.ImageList = imageList1;
            button8.Location = new Point(29, 358);
            button8.Name = "button8";
            button8.Size = new Size(194, 51);
            button8.TabIndex = 5;
            button8.Text = "    SẢN PHẨM";
            button8.TextAlign = ContentAlignment.MiddleRight;
            button8.TextImageRelation = TextImageRelation.ImageBeforeText;
            button8.UseVisualStyleBackColor = true;
            button8.Click += btnSanPham_Click;
            // 
            // button4
            // 
            button4.BackgroundImageLayout = ImageLayout.Stretch;
            button4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ImageAlign = ContentAlignment.MiddleLeft;
            button4.ImageIndex = 3;
            button4.ImageList = imageList1;
            button4.Location = new Point(29, 301);
            button4.Name = "button4";
            button4.Size = new Size(194, 51);
            button4.TabIndex = 4;
            button4.Text = "LOẠI SẢN PHẨM";
            button4.TextAlign = ContentAlignment.MiddleRight;
            button4.TextImageRelation = TextImageRelation.ImageBeforeText;
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnLoaiSanPham_Click;
            // 
            // button2
            // 
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.ImageIndex = 1;
            button2.ImageList = imageList1;
            button2.Location = new Point(29, 244);
            button2.Name = "button2";
            button2.Size = new Size(194, 51);
            button2.TabIndex = 2;
            button2.Text = "  KHÁCH HÀNG";
            button2.TextAlign = ContentAlignment.MiddleRight;
            button2.TextImageRelation = TextImageRelation.ImageBeforeText;
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnKhachHang_Click;
            // 
            // btnDoiMK
            // 
            btnDoiMK.BackgroundImageLayout = ImageLayout.Stretch;
            btnDoiMK.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDoiMK.ImageAlign = ContentAlignment.MiddleLeft;
            btnDoiMK.ImageIndex = 0;
            btnDoiMK.ImageList = imageList1;
            btnDoiMK.Location = new Point(29, 529);
            btnDoiMK.Name = "btnDoiMK";
            btnDoiMK.Size = new Size(194, 51);
            btnDoiMK.TabIndex = 1;
            btnDoiMK.Text = " ĐỔI MẬT KHẨU";
            btnDoiMK.TextAlign = ContentAlignment.MiddleRight;
            btnDoiMK.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDoiMK.UseVisualStyleBackColor = true;
            btnDoiMK.Click += btnDoiMK_Click;
            // 
            // panel3
            // 
            panel3.BackgroundImage = (Image)resources.GetObject("panel3.BackgroundImage");
            panel3.BackgroundImageLayout = ImageLayout.Stretch;
            panel3.Location = new Point(3, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(252, 151);
            panel3.TabIndex = 0;
            // 
            // panelMain
            // 
            panelMain.BackgroundImage = (Image)resources.GetObject("panelMain.BackgroundImage");
            panelMain.BackgroundImageLayout = ImageLayout.Stretch;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(255, 148);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1669, 883);
            panelMain.TabIndex = 2;
            // 
            // FormTrangChuNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(1924, 1031);
            Controls.Add(panelMain);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormTrangChuNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang Chu Nhan Vien";
            WindowState = FormWindowState.Maximized;
            Load += FormTrangChuNhanVien_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel panel1;
        private Label label1;
        private Panel panel3;
        private Button btnDoiMK;
        private ImageList imageList1;
        private Button btnPhieuXuat;
        private Button btnPhieuNhap;
        private Button button8;
        private Button button4;
        private Button button2;
        private Button btnDangXuat;
        private Button btnHoaDon;
        private Panel panelMain;
    }
}