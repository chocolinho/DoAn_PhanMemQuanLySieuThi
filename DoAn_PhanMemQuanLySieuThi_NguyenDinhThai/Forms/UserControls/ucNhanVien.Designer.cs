namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    partial class ucNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucNhanVien));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            btnCuoi = new Button();
            btnSau = new Button();
            btnTruoc = new Button();
            txtPageInfo = new TextBox();
            groupBox3 = new GroupBox();
            btnDau = new Button();
            button1 = new Button();
            imageList1 = new ImageList(components);
            Thoát = new Button();
            groupBox2 = new GroupBox();
            cboGioiTinh = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            dtpNgayVaoLam = new DateTimePicker();
            cboQuyenHan = new ComboBox();
            txtDiaChi = new TextBox();
            label10 = new Label();
            txtDienThoai = new TextBox();
            label11 = new Label();
            label12 = new Label();
            Xoá = new Button();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            txtMaNV = new TextBox();
            label4 = new Label();
            btnThem = new Button();
            btnSua = new Button();
            txtTenNV = new TextBox();
            label5 = new Label();
            txtTimMaNV = new TextBox();
            groupBox1 = new GroupBox();
            cboTimGioiTinh = new ComboBox();
            label9 = new Label();
            btnKhongLoc = new Button();
            btnTimKiem = new Button();
            label3 = new Label();
            txtTimTenNV = new TextBox();
            label2 = new Label();
            dgvNhanVien = new DataGridView();
            label1 = new Label();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // btnCuoi
            // 
            btnCuoi.BackColor = Color.Green;
            btnCuoi.ForeColor = Color.Transparent;
            btnCuoi.Location = new Point(447, 29);
            btnCuoi.Name = "btnCuoi";
            btnCuoi.Size = new Size(94, 38);
            btnCuoi.TabIndex = 10;
            btnCuoi.Text = ">>";
            btnCuoi.UseVisualStyleBackColor = false;
            btnCuoi.Click += btnCuoi_Click;
            // 
            // btnSau
            // 
            btnSau.BackColor = Color.Green;
            btnSau.ForeColor = Color.Transparent;
            btnSau.Location = new Point(347, 29);
            btnSau.Name = "btnSau";
            btnSau.Size = new Size(94, 38);
            btnSau.TabIndex = 9;
            btnSau.Text = ">";
            btnSau.UseVisualStyleBackColor = false;
            btnSau.Click += btnSau_Click;
            // 
            // btnTruoc
            // 
            btnTruoc.BackColor = Color.Green;
            btnTruoc.ForeColor = Color.Transparent;
            btnTruoc.Location = new Point(110, 29);
            btnTruoc.Name = "btnTruoc";
            btnTruoc.Size = new Size(94, 38);
            btnTruoc.TabIndex = 8;
            btnTruoc.Text = "<";
            btnTruoc.UseVisualStyleBackColor = false;
            btnTruoc.Click += btnTruoc_Click;
            // 
            // txtPageInfo
            // 
            txtPageInfo.Font = new Font("Microsoft Sans Serif", 12F);
            txtPageInfo.Location = new Point(238, 29);
            txtPageInfo.Margin = new Padding(4);
            txtPageInfo.Multiline = true;
            txtPageInfo.Name = "txtPageInfo";
            txtPageInfo.Size = new Size(75, 38);
            txtPageInfo.TabIndex = 6;
            txtPageInfo.TextAlign = HorizontalAlignment.Center;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnCuoi);
            groupBox3.Controls.Add(btnSau);
            groupBox3.Controls.Add(btnTruoc);
            groupBox3.Controls.Add(btnDau);
            groupBox3.Controls.Add(txtPageInfo);
            groupBox3.Location = new Point(269, 732);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(548, 90);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            // 
            // btnDau
            // 
            btnDau.BackColor = Color.Green;
            btnDau.ForeColor = Color.Transparent;
            btnDau.Location = new Point(10, 29);
            btnDau.Name = "btnDau";
            btnDau.Size = new Size(94, 38);
            btnDau.TabIndex = 7;
            btnDau.Text = "<<";
            btnDau.UseVisualStyleBackColor = false;
            btnDau.Click += btnDau_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ImageKey = "reload.png";
            button1.ImageList = imageList1;
            button1.Location = new Point(41, 643);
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
            Thoát.Location = new Point(201, 643);
            Thoát.Margin = new Padding(4);
            Thoát.Name = "Thoát";
            Thoát.Size = new Size(123, 48);
            Thoát.TabIndex = 17;
            Thoát.Text = "Thoát";
            Thoát.TextImageRelation = TextImageRelation.ImageBeforeText;
            Thoát.UseVisualStyleBackColor = true;
            Thoát.Click += Thoát_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cboGioiTinh);
            groupBox2.Controls.Add(dtpNgaySinh);
            groupBox2.Controls.Add(dtpNgayVaoLam);
            groupBox2.Controls.Add(cboQuyenHan);
            groupBox2.Controls.Add(txtDiaChi);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(txtDienThoai);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(Thoát);
            groupBox2.Controls.Add(Xoá);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtMaNV);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(txtTenNV);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(1029, 108);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(529, 714);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông Tin Nhân Viên";
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.Font = new Font("Microsoft Sans Serif", 12F);
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboGioiTinh.Location = new Point(201, 150);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(257, 33);
            cboGioiTinh.TabIndex = 30;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Font = new Font("Arial Narrow", 10.8F);
            dtpNgaySinh.Location = new Point(201, 208);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(257, 28);
            dtpNgaySinh.TabIndex = 29;
            dtpNgaySinh.Value = new DateTime(2025, 7, 22, 0, 0, 0, 0);
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.Font = new Font("Arial Narrow", 10.8F);
            dtpNgayVaoLam.Location = new Point(201, 411);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.Size = new Size(257, 28);
            dtpNgayVaoLam.TabIndex = 28;
            dtpNgayVaoLam.Value = new DateTime(2025, 7, 22, 0, 0, 0, 0);
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.Font = new Font("Microsoft Sans Serif", 12F);
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboQuyenHan.Location = new Point(201, 464);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(257, 33);
            cboQuyenHan.TabIndex = 27;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Microsoft Sans Serif", 12F);
            txtDiaChi.Location = new Point(201, 259);
            txtDiaChi.Margin = new Padding(4);
            txtDiaChi.Multiline = true;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(257, 76);
            txtDiaChi.TabIndex = 26;
            txtDiaChi.TextChanged += textBox4_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label10.Location = new Point(54, 475);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(108, 23);
            label10.TabIndex = 25;
            label10.Text = "Quyền hạn:";
            // 
            // txtDienThoai
            // 
            txtDienThoai.Font = new Font("Microsoft Sans Serif", 12F);
            txtDienThoai.Location = new Point(201, 361);
            txtDienThoai.Margin = new Padding(4);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(257, 30);
            txtDienThoai.TabIndex = 22;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label11.Location = new Point(53, 369);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(103, 23);
            label11.TabIndex = 23;
            label11.Text = "Điện thoại:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label12.Location = new Point(54, 422);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(131, 23);
            label12.TabIndex = 21;
            label12.Text = "Ngày vào làm:";
            // 
            // Xoá
            // 
            Xoá.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Xoá.ImageKey = "trash.png";
            Xoá.ImageList = imageList1;
            Xoá.Location = new Point(350, 568);
            Xoá.Margin = new Padding(4);
            Xoá.Name = "Xoá";
            Xoá.Size = new Size(127, 50);
            Xoá.TabIndex = 16;
            Xoá.Text = "Xoá";
            Xoá.TextImageRelation = TextImageRelation.ImageBeforeText;
            Xoá.UseVisualStyleBackColor = true;
            Xoá.Click += Xoá_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label8.Location = new Point(54, 264);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(75, 23);
            label8.TabIndex = 15;
            label8.Text = "Địa chỉ:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.Location = new Point(54, 208);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(99, 23);
            label7.TabIndex = 13;
            label7.Text = "Ngày sinh:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.Location = new Point(54, 157);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(92, 23);
            label6.TabIndex = 11;
            label6.Text = "Giới tính:";
            // 
            // txtMaNV
            // 
            txtMaNV.Font = new Font("Microsoft Sans Serif", 12F);
            txtMaNV.Location = new Point(201, 43);
            txtMaNV.Margin = new Padding(4);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(257, 30);
            txtMaNV.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.Location = new Point(53, 51);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(129, 23);
            label4.TabIndex = 9;
            label4.Text = "Mã nhân viên:";
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ImageKey = "circle1.png";
            btnThem.ImageList = imageList1;
            btnThem.Location = new Point(41, 567);
            btnThem.Margin = new Padding(4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(127, 50);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSua.ImageKey = "edit2.png";
            btnSua.ImageList = imageList1;
            btnSua.Location = new Point(201, 567);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(127, 50);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // txtTenNV
            // 
            txtTenNV.Font = new Font("Microsoft Sans Serif", 12F);
            txtTenNV.Location = new Point(201, 97);
            txtTenNV.Margin = new Padding(4);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(257, 30);
            txtTenNV.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.Location = new Point(54, 104);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(138, 23);
            label5.TabIndex = 7;
            label5.Text = "Tên nhân viên: ";
            // 
            // txtTimMaNV
            // 
            txtTimMaNV.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimMaNV.Location = new Point(179, 35);
            txtTimMaNV.Margin = new Padding(4);
            txtTimMaNV.Name = "txtTimMaNV";
            txtTimMaNV.Size = new Size(223, 30);
            txtTimMaNV.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboTimGioiTinh);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(btnKhongLoc);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTimTenNV);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTimMaNV);
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(167, 141);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(673, 188);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm Kiếm";
            // 
            // cboTimGioiTinh
            // 
            cboTimGioiTinh.Font = new Font("Microsoft Sans Serif", 12F);
            cboTimGioiTinh.FormattingEnabled = true;
            cboTimGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboTimGioiTinh.Location = new Point(179, 135);
            cboTimGioiTinh.Margin = new Padding(4);
            cboTimGioiTinh.Name = "cboTimGioiTinh";
            cboTimGioiTinh.Size = new Size(223, 33);
            cboTimGioiTinh.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.Location = new Point(48, 146);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(92, 23);
            label9.TabIndex = 7;
            label9.Text = "Giới tính:";
            // 
            // btnKhongLoc
            // 
            btnKhongLoc.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKhongLoc.ImageKey = "filter1.png";
            btnKhongLoc.ImageList = imageList1;
            btnKhongLoc.Location = new Point(481, 109);
            btnKhongLoc.Margin = new Padding(4);
            btnKhongLoc.Name = "btnKhongLoc";
            btnKhongLoc.Size = new Size(136, 59);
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
            btnTimKiem.Location = new Point(481, 36);
            btnTimKiem.Margin = new Padding(4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(136, 59);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "   Lọc";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.Location = new Point(48, 95);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(80, 23);
            label3.TabIndex = 3;
            label3.Text = "Tên NV:";
            // 
            // txtTimTenNV
            // 
            txtTimTenNV.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimTenNV.Location = new Point(179, 90);
            txtTimTenNV.Margin = new Padding(4);
            txtTimTenNV.Name = "txtTimTenNV";
            txtTimTenNV.Size = new Size(223, 30);
            txtTimTenNV.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.Location = new Point(52, 36);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(76, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã NV:";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(39, 356);
            dgvNhanVien.Margin = new Padding(4);
            dgvNhanVien.Name = "dgvNhanVien";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvNhanVien.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.Size = new Size(969, 369);
            dgvNhanVien.TabIndex = 6;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaGreen;
            label1.Location = new Point(599, 17);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(476, 60);
            label1.TabIndex = 5;
            label1.Text = "QUẢN LÝ NHÂN VIÊN";
            // 
            // ucNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvNhanVien);
            Controls.Add(label1);
            Name = "ucNhanVien";
            RightToLeft = RightToLeft.No;
            Size = new Size(1698, 866);
            Load += ucNhanVien_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCuoi;
        private Button btnSau;
        private Button btnTruoc;
        private TextBox txtPageInfo;
        private GroupBox groupBox3;
        private Button btnDau;
        private Button button1;
        private ImageList imageList1;
        private Button Thoát;
        private GroupBox groupBox2;
        private Button Xoá;
        private Label label8;
        private Label label7;
        private Button btnThem;
        public Button btnSua;
        public TextBox txtTimMaNV;
        public GroupBox groupBox1;
        public ComboBox cboTimGioiTinh;
        private Label label9;
        private Button btnKhongLoc;
        private Button btnTimKiem;
        private Label label3;
        public TextBox txtTimTenNV;
        private Label label2;
        public DataGridView dgvNhanVien;
        private Label label1;
        private Label label10;
        public TextBox txtDienThoai;
        private Label label11;
        private Label label12;
        public TextBox txtSoDT;
        private Label label6;
        public TextBox txtMaNV;
        private Label label4;
        public TextBox txtTenNV;
        private Label label5;
        public TextBox txtDiaChi;
        public DateTimePicker dtpNgayVaoLam;
        public ComboBox cboQuyenHan;
        public DateTimePicker dtpNgaySinh;
        public ComboBox cboGioiTinh;
    }
}
