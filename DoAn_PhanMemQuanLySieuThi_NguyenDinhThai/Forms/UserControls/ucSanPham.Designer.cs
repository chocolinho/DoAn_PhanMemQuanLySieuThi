namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    partial class ucSanPham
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucSanPham));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            groupBox2 = new GroupBox();
            label9 = new Label();
            cboLoaiSP = new ComboBox();
            label8 = new Label();
            cboNCC = new ComboBox();
            txtMaSP = new TextBox();
            txtTenSP = new TextBox();
            cboDonViTinh = new ComboBox();
            label7 = new Label();
            button1 = new Button();
            imageList1 = new ImageList(components);
            Thoát = new Button();
            Xoá = new Button();
            txtSoLuongTon = new TextBox();
            label6 = new Label();
            label4 = new Label();
            btnThem = new Button();
            btnSua = new Button();
            label5 = new Label();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            btnKhongLoc = new Button();
            btnTimKiem = new Button();
            label3 = new Label();
            txtTimTenSP = new TextBox();
            label2 = new Label();
            txtTimMaSP = new TextBox();
            button2 = new Button();
            groupBox3 = new GroupBox();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            txtPageInfo = new TextBox();
            groupBox1 = new GroupBox();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox3.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(cboLoaiSP);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(cboNCC);
            groupBox2.Controls.Add(txtMaSP);
            groupBox2.Controls.Add(txtTenSP);
            groupBox2.Controls.Add(cboDonViTinh);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(Thoát);
            groupBox2.Controls.Add(Xoá);
            groupBox2.Controls.Add(txtSoLuongTon);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(992, 144);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(501, 540);
            groupBox2.TabIndex = 13;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông Tin Sản Phẩm";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.Location = new Point(36, 330);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(151, 23);
            label9.TabIndex = 28;
            label9.Text = "Mã nhà cung cấp";
            // 
            // cboLoaiSP
            // 
            cboLoaiSP.Font = new Font("Microsoft Sans Serif", 12F);
            cboLoaiSP.FormattingEnabled = true;
            cboLoaiSP.Location = new Point(211, 268);
            cboLoaiSP.Name = "cboLoaiSP";
            cboLoaiSP.Size = new Size(230, 33);
            cboLoaiSP.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label8.Location = new Point(36, 281);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(156, 23);
            label8.TabIndex = 26;
            label8.Text = "Mã loại sản phẩm";
            // 
            // cboNCC
            // 
            cboNCC.Font = new Font("Microsoft Sans Serif", 12F);
            cboNCC.FormattingEnabled = true;
            cboNCC.Location = new Point(211, 319);
            cboNCC.Name = "cboNCC";
            cboNCC.Size = new Size(230, 33);
            cboNCC.TabIndex = 25;
            // 
            // txtMaSP
            // 
            txtMaSP.Font = new Font("Microsoft Sans Serif", 12F);
            txtMaSP.Location = new Point(211, 67);
            txtMaSP.Margin = new Padding(4);
            txtMaSP.Multiline = true;
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Size = new Size(230, 34);
            txtMaSP.TabIndex = 24;
            // 
            // txtTenSP
            // 
            txtTenSP.Font = new Font("Microsoft Sans Serif", 12F);
            txtTenSP.Location = new Point(211, 115);
            txtTenSP.Margin = new Padding(4);
            txtTenSP.Multiline = true;
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Size = new Size(230, 34);
            txtTenSP.TabIndex = 23;
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.Font = new Font("Microsoft Sans Serif", 12F);
            cboDonViTinh.FormattingEnabled = true;
            cboDonViTinh.Items.AddRange(new object[] { "Kg", "Gram", "Túi", "Gói", "Hôp", "Cái", "Cuộn", "Bộ" });
            cboDonViTinh.Location = new Point(211, 221);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Size = new Size(230, 33);
            cboDonViTinh.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.Location = new Point(36, 226);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(103, 23);
            label7.TabIndex = 21;
            label7.Text = "Đơn vị tính";
            label7.Click += label7_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ImageKey = "reload.png";
            button1.ImageList = imageList1;
            button1.Location = new Point(32, 473);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(127, 50);
            button1.TabIndex = 19;
            button1.Text = "Làm mới";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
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
            imageList1.Images.SetKeyName(12, "funnel.png");
            imageList1.Images.SetKeyName(13, "plus.png");
            imageList1.Images.SetKeyName(14, "exchange.png");
            imageList1.Images.SetKeyName(15, "delete.png");
            imageList1.Images.SetKeyName(16, "logout.png");
            imageList1.Images.SetKeyName(17, "pen.png");
            imageList1.Images.SetKeyName(18, "search1.png");
            imageList1.Images.SetKeyName(19, "reload.png");
            imageList1.Images.SetKeyName(20, "circle.png");
            imageList1.Images.SetKeyName(21, "filter1.png");
            imageList1.Images.SetKeyName(22, "logout1.png");
            imageList1.Images.SetKeyName(23, "trash.png");
            imageList1.Images.SetKeyName(24, "edit2.png");
            imageList1.Images.SetKeyName(25, "circle1.png");
            // 
            // Thoát
            // 
            Thoát.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Thoát.ImageKey = "logout1.png";
            Thoát.ImageList = imageList1;
            Thoát.Location = new Point(192, 473);
            Thoát.Margin = new Padding(4);
            Thoát.Name = "Thoát";
            Thoát.Size = new Size(123, 50);
            Thoát.TabIndex = 17;
            Thoát.Text = "Thoát";
            Thoát.TextImageRelation = TextImageRelation.ImageBeforeText;
            Thoát.UseVisualStyleBackColor = true;
            Thoát.Click += Thoát_Click;
            // 
            // Xoá
            // 
            Xoá.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Xoá.ImageKey = "trash.png";
            Xoá.ImageList = imageList1;
            Xoá.Location = new Point(341, 398);
            Xoá.Margin = new Padding(4);
            Xoá.Name = "Xoá";
            Xoá.Size = new Size(127, 50);
            Xoá.TabIndex = 16;
            Xoá.Text = "Xoá";
            Xoá.TextImageRelation = TextImageRelation.ImageBeforeText;
            Xoá.UseVisualStyleBackColor = true;
            Xoá.Click += Xoá_Click;
            // 
            // txtSoLuongTon
            // 
            txtSoLuongTon.Font = new Font("Microsoft Sans Serif", 12F);
            txtSoLuongTon.Location = new Point(211, 168);
            txtSoLuongTon.Margin = new Padding(4);
            txtSoLuongTon.Multiline = true;
            txtSoLuongTon.Name = "txtSoLuongTon";
            txtSoLuongTon.Size = new Size(230, 34);
            txtSoLuongTon.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.Location = new Point(35, 179);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(116, 23);
            label6.TabIndex = 11;
            label6.Text = "Số lượng tồn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.Location = new Point(35, 78);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(121, 23);
            label4.TabIndex = 9;
            label4.Text = "Mã sản phẩm";
            label4.Click += label4_Click;
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ImageKey = "circle1.png";
            btnThem.ImageList = imageList1;
            btnThem.Location = new Point(32, 398);
            btnThem.Margin = new Padding(4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(127, 50);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click_1;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ImageKey = "edit2.png";
            btnSua.ImageList = imageList1;
            btnSua.Location = new Point(192, 397);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(127, 50);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.Location = new Point(32, 126);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(125, 23);
            label5.TabIndex = 7;
            label5.Text = "Tên sản phẩm";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(136, 361);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(818, 287);
            dataGridView1.TabIndex = 11;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaGreen;
            label1.Location = new Point(596, 49);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(465, 60);
            label1.TabIndex = 10;
            label1.Text = "QUẢN LÝ SẢN PHẨM";
            // 
            // btnKhongLoc
            // 
            btnKhongLoc.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKhongLoc.ImageKey = "filter1.png";
            btnKhongLoc.ImageList = imageList1;
            btnKhongLoc.Location = new Point(468, 100);
            btnKhongLoc.Margin = new Padding(4);
            btnKhongLoc.Name = "btnKhongLoc";
            btnKhongLoc.Size = new Size(158, 44);
            btnKhongLoc.TabIndex = 5;
            btnKhongLoc.Text = "Không Lọc";
            btnKhongLoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhongLoc.UseVisualStyleBackColor = true;
            btnKhongLoc.Click += btnKhongLoc_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimKiem.ImageKey = "circle.png";
            btnTimKiem.ImageList = imageList1;
            btnTimKiem.Location = new Point(468, 47);
            btnTimKiem.Margin = new Padding(4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(158, 45);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.Location = new Point(43, 116);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(132, 23);
            label3.TabIndex = 3;
            label3.Text = "Tên sản phẩm:";
            // 
            // txtTimTenSP
            // 
            txtTimTenSP.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimTenSP.Location = new Point(209, 114);
            txtTimTenSP.Margin = new Padding(4);
            txtTimTenSP.Name = "txtTimTenSP";
            txtTimTenSP.Size = new Size(183, 30);
            txtTimTenSP.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.Location = new Point(43, 64);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(128, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã sản phẩm:";
            // 
            // txtTimMaSP
            // 
            txtTimMaSP.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimMaSP.Location = new Point(209, 62);
            txtTimMaSP.Margin = new Padding(4);
            txtTimMaSP.Name = "txtTimMaSP";
            txtTimMaSP.Size = new Size(183, 30);
            txtTimMaSP.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.Green;
            button2.ForeColor = Color.Transparent;
            button2.Location = new Point(6, 38);
            button2.Name = "button2";
            button2.Size = new Size(94, 38);
            button2.TabIndex = 7;
            button2.Text = "<<";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button5);
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(button3);
            groupBox3.Controls.Add(button2);
            groupBox3.Controls.Add(txtPageInfo);
            groupBox3.Location = new Point(263, 670);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(548, 103);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            // 
            // button5
            // 
            button5.BackColor = Color.Green;
            button5.ForeColor = Color.Transparent;
            button5.Location = new Point(443, 38);
            button5.Name = "button5";
            button5.Size = new Size(94, 38);
            button5.TabIndex = 10;
            button5.Text = ">>";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Green;
            button4.ForeColor = Color.Transparent;
            button4.Location = new Point(343, 38);
            button4.Name = "button4";
            button4.Size = new Size(94, 38);
            button4.TabIndex = 9;
            button4.Text = ">";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Green;
            button3.ForeColor = Color.Transparent;
            button3.Location = new Point(106, 38);
            button3.Name = "button3";
            button3.Size = new Size(94, 38);
            button3.TabIndex = 8;
            button3.Text = "<";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // txtPageInfo
            // 
            txtPageInfo.Font = new Font("Microsoft Sans Serif", 12F);
            txtPageInfo.Location = new Point(234, 38);
            txtPageInfo.Margin = new Padding(4);
            txtPageInfo.Multiline = true;
            txtPageInfo.Name = "txtPageInfo";
            txtPageInfo.Size = new Size(75, 38);
            txtPageInfo.TabIndex = 6;
            txtPageInfo.TextAlign = HorizontalAlignment.Center;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnKhongLoc);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTimTenSP);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTimMaSP);
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(206, 164);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(673, 171);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm Kiếm";
            // 
            // ucSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Name = "ucSanPham";
            Size = new Size(1698, 823);
            Load += ucSanPham_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox2;
        private Button button1;
        private ImageList imageList1;
        private Button Thoát;
        private Button Xoá;
        private TextBox txtSoLuongTon;
        private Label label6;
        private Label label4;
        private Button btnThem;
        private Button btnSua;
        private Label label5;
        private DataGridView dataGridView1;
        private Label label1;
        private Button btnKhongLoc;
        private Button btnTimKiem;
        private Label label3;
        private TextBox txtTimTenSP;
        private Label label2;
        private TextBox txtTimMaSP;
        private Button button2;
        private GroupBox groupBox3;
        private Button button5;
        private Button button4;
        private Button button3;
        private TextBox txtPageInfo;
        private GroupBox groupBox1;
        private ComboBox cboDonViTinh;
        private Label label7;
        private TextBox txtMaSP;
        private TextBox txtTenSP;
        private ComboBox cboNCC;
        private Label label9;
        private ComboBox cboLoaiSP;
        private Label label8;
    }
}
