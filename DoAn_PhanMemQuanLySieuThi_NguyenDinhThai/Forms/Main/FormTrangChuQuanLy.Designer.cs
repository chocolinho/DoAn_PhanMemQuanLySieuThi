namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    partial class FormTrangChuQuanLy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTrangChuQuanLy));
            panel2 = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            btnThongKe = new Button();
            imageList1 = new ImageList(components);
            btnDangXuat = new Button();
            btnHoaDon = new Button();
            btnNhanVien = new Button();
            btnPhieuXuat = new Button();
            button7 = new Button();
            button8 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            btnDoiMK = new Button();
            panel3 = new Panel();
            imageList2 = new ImageList(components);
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
            panel2.Size = new Size(1669, 151);
            panel2.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(630, 41);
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
            panel1.Controls.Add(btnThongKe);
            panel1.Controls.Add(btnDangXuat);
            panel1.Controls.Add(btnHoaDon);
            panel1.Controls.Add(btnNhanVien);
            panel1.Controls.Add(btnPhieuXuat);
            panel1.Controls.Add(button7);
            panel1.Controls.Add(button8);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnDoiMK);
            panel1.Controls.Add(panel3);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(255, 918);
            panel1.TabIndex = 2;
            // 
            // btnThongKe
            // 
            btnThongKe.BackgroundImageLayout = ImageLayout.Stretch;
            btnThongKe.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThongKe.ImageAlign = ContentAlignment.MiddleLeft;
            btnThongKe.ImageIndex = 12;
            btnThongKe.ImageList = imageList1;
            btnThongKe.Location = new Point(30, 636);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(194, 51);
            btnThongKe.TabIndex = 13;
            btnThongKe.Text = "  THỐNG KÊ";
            btnThongKe.TextAlign = ContentAlignment.MiddleRight;
            btnThongKe.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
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
            imageList1.Images.SetKeyName(8, "employee.png");
            imageList1.Images.SetKeyName(9, "invoice.png");
            imageList1.Images.SetKeyName(10, "switch.png");
            imageList1.Images.SetKeyName(11, "store.png");
            imageList1.Images.SetKeyName(12, "bar-graph.png");
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackgroundImageLayout = ImageLayout.Stretch;
            btnDangXuat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.ImageIndex = 10;
            btnDangXuat.ImageList = imageList1;
            btnDangXuat.Location = new Point(30, 750);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(194, 51);
            btnDangXuat.TabIndex = 12;
            btnDangXuat.Text = "  ĐĂNG XUẤT";
            btnDangXuat.TextAlign = ContentAlignment.MiddleRight;
            btnDangXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackgroundImageLayout = ImageLayout.Stretch;
            btnHoaDon.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.ImageIndex = 9;
            btnHoaDon.ImageList = imageList1;
            btnHoaDon.Location = new Point(30, 180);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(194, 51);
            btnHoaDon.TabIndex = 11;
            btnHoaDon.Text = "   HOÁ ĐƠN";
            btnHoaDon.TextAlign = ContentAlignment.MiddleRight;
            btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHoaDon.UseVisualStyleBackColor = true;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackgroundImageLayout = ImageLayout.Stretch;
            btnNhanVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNhanVien.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.ImageIndex = 8;
            btnNhanVien.ImageList = imageList1;
            btnNhanVien.Location = new Point(30, 237);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(194, 51);
            btnNhanVien.TabIndex = 9;
            btnNhanVien.Text = "   NHÂN VIÊN";
            btnNhanVien.TextAlign = ContentAlignment.MiddleRight;
            btnNhanVien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnPhieuXuat
            // 
            btnPhieuXuat.BackgroundImageLayout = ImageLayout.Stretch;
            btnPhieuXuat.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPhieuXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnPhieuXuat.ImageIndex = 6;
            btnPhieuXuat.ImageList = imageList1;
            btnPhieuXuat.Location = new Point(30, 579);
            btnPhieuXuat.Name = "btnPhieuXuat";
            btnPhieuXuat.Size = new Size(194, 51);
            btnPhieuXuat.TabIndex = 7;
            btnPhieuXuat.Text = "  PHIẾU XUẤT";
            btnPhieuXuat.TextAlign = ContentAlignment.MiddleRight;
            btnPhieuXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnPhieuXuat.UseVisualStyleBackColor = true;
            btnPhieuXuat.Click += btnPhieuXuat_Click;
            // 
            // button7
            // 
            button7.BackgroundImageLayout = ImageLayout.Stretch;
            button7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ImageAlign = ContentAlignment.MiddleLeft;
            button7.ImageIndex = 5;
            button7.ImageList = imageList1;
            button7.Location = new Point(30, 522);
            button7.Name = "button7";
            button7.Size = new Size(194, 51);
            button7.TabIndex = 6;
            button7.Text = " PHIẾU NHẬP";
            button7.TextAlign = ContentAlignment.MiddleRight;
            button7.TextImageRelation = TextImageRelation.ImageBeforeText;
            button7.UseVisualStyleBackColor = true;
            button7.Click += btnPhieuNhap_Click;
            // 
            // button8
            // 
            button8.BackgroundImageLayout = ImageLayout.Stretch;
            button8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ImageAlign = ContentAlignment.MiddleLeft;
            button8.ImageIndex = 4;
            button8.ImageList = imageList1;
            button8.Location = new Point(30, 465);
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
            button4.Location = new Point(30, 408);
            button4.Name = "button4";
            button4.Size = new Size(194, 51);
            button4.TabIndex = 4;
            button4.Text = "LOẠI SẢN PHẨM";
            button4.TextAlign = ContentAlignment.MiddleRight;
            button4.TextImageRelation = TextImageRelation.ImageBeforeText;
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnLoaiSanPham_Click;
            // 
            // button3
            // 
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ImageAlign = ContentAlignment.MiddleLeft;
            button3.ImageIndex = 2;
            button3.ImageList = imageList1;
            button3.Location = new Point(30, 351);
            button3.Name = "button3";
            button3.Size = new Size(194, 51);
            button3.TabIndex = 3;
            button3.Text = " NHÀ CUNG CẤP";
            button3.TextAlign = ContentAlignment.MiddleRight;
            button3.TextImageRelation = TextImageRelation.ImageBeforeText;
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnNhaCungCap_Click;
            // 
            // button2
            // 
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ImageAlign = ContentAlignment.MiddleLeft;
            button2.ImageIndex = 1;
            button2.ImageList = imageList1;
            button2.Location = new Point(30, 294);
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
            btnDoiMK.Location = new Point(30, 693);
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
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth32Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "reset-password.png");
            imageList2.Images.SetKeyName(1, "customer.png");
            imageList2.Images.SetKeyName(2, "supplier.png");
            imageList2.Images.SetKeyName(3, "best-product.png");
            imageList2.Images.SetKeyName(4, "box.png");
            imageList2.Images.SetKeyName(5, "inventory.png");
            imageList2.Images.SetKeyName(6, "dispatch-note.png");
            imageList2.Images.SetKeyName(7, "question.png");
            imageList2.Images.SetKeyName(8, "invoice.png");
            imageList2.Images.SetKeyName(9, "switch.png");
            // 
            // panelMain
            // 
            panelMain.BackgroundImage = (Image)resources.GetObject("panelMain.BackgroundImage");
            panelMain.BackgroundImageLayout = ImageLayout.Stretch;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(255, 151);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1669, 767);
            panelMain.TabIndex = 4;
            // 
            // FormTrangChuQuanLy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 918);
            Controls.Add(panelMain);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormTrangChuQuanLy";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Trang Chu";
            WindowState = FormWindowState.Maximized;
            Load += FormTrangChuQuanLy_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private Label label1;
        private Panel panel1;
        private ImageList imageList1;
        private Button button7;
        private Button button8;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button btnDoiMK;
        private Panel panel3;
        private Button btnNhanVien;
        private ImageList imageList2;
        private Panel panelMain;
        private Button btnThongKe;
        private Button btnDangXuat;
        private Button btnHoaDon;
        private Button btnPhieuXuat;
    }
}