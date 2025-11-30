namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    partial class ucHoaDon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucHoaDon));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            dtpTimNgayMua = new DateTimePicker();
            btnKhongLoc = new Button();
            imageList1 = new ImageList(components);
            btnTimKiem = new Button();
            label3 = new Label();
            label2 = new Label();
            txtTimMaHD = new TextBox();
            dgvHoaDon = new DataGridView();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtMaGiamGia = new TextBox();
            label7 = new Label();
            button11 = new Button();
            dtpNgayMua = new DateTimePicker();
            button7 = new Button();
            button6 = new Button();
            label9 = new Label();
            cboMaNV = new ComboBox();
            label8 = new Label();
            cboMaKH = new ComboBox();
            txtMaHD = new TextBox();
            button1 = new Button();
            Thoát = new Button();
            Xoa = new Button();
            txtPhuongThucTT = new TextBox();
            label6 = new Label();
            label4 = new Label();
            btnThem = new Button();
            btnSua = new Button();
            label5 = new Label();
            btnSuaCTHD = new Button();
            groupBox4 = new GroupBox();
            btnXoaCTHD = new Button();
            btnThemCTHD = new Button();
            label10 = new Label();
            dgvChiTietHoaDon = new DataGridView();
            label13 = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpTimNgayMua);
            groupBox1.Controls.Add(btnKhongLoc);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTimMaHD);
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(924, 130);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(646, 152);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm Kiếm";
            // 
            // dtpTimNgayMua
            // 
            dtpTimNgayMua.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTimNgayMua.Location = new Point(179, 102);
            dtpTimNgayMua.Name = "dtpTimNgayMua";
            dtpTimNgayMua.ShowCheckBox = true;
            dtpTimNgayMua.Size = new Size(236, 24);
            dtpTimNgayMua.TabIndex = 6;
            // 
            // btnKhongLoc
            // 
            btnKhongLoc.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKhongLoc.ForeColor = Color.Black;
            btnKhongLoc.ImageKey = "filter1.png";
            btnKhongLoc.ImageList = imageList1;
            btnKhongLoc.Location = new Point(455, 88);
            btnKhongLoc.Margin = new Padding(4);
            btnKhongLoc.Name = "btnKhongLoc";
            btnKhongLoc.Size = new Size(158, 44);
            btnKhongLoc.TabIndex = 5;
            btnKhongLoc.Text = "Không Lọc";
            btnKhongLoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhongLoc.UseVisualStyleBackColor = true;
            btnKhongLoc.Click += btnKhongLoc_Click;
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
            imageList1.Images.SetKeyName(26, "printer.png");
            imageList1.Images.SetKeyName(27, "excelpng.png");
            imageList1.Images.SetKeyName(28, "amount.png");
            // 
            // btnTimKiem
            // 
            btnTimKiem.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimKiem.ForeColor = Color.Black;
            btnTimKiem.ImageKey = "circle.png";
            btnTimKiem.ImageList = imageList1;
            btnTimKiem.Location = new Point(455, 35);
            btnTimKiem.Margin = new Padding(4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(158, 45);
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
            label3.ForeColor = Color.Black;
            label3.Location = new Point(32, 106);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(151, 23);
            label3.TabIndex = 3;
            label3.Text = "Ngày mua hàng: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(32, 54);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(116, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã hoá đơn:";
            // 
            // txtTimMaHD
            // 
            txtTimMaHD.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimMaHD.Location = new Point(179, 50);
            txtTimMaHD.Margin = new Padding(4);
            txtTimMaHD.Name = "txtTimMaHD";
            txtTimMaHD.Size = new Size(236, 30);
            txtTimMaHD.TabIndex = 0;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDon.Location = new Point(130, 130);
            dgvHoaDon.Margin = new Padding(4);
            dgvHoaDon.Name = "dgvHoaDon";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvHoaDon.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvHoaDon.RowHeadersWidth = 51;
            dgvHoaDon.Size = new Size(672, 294);
            dgvHoaDon.TabIndex = 25;
            dgvHoaDon.CellClick += dgvHoaDon_CellClick;
            dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
            dgvHoaDon.Click += dgvHoaDon_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaGreen;
            label1.Location = new Point(555, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(438, 60);
            label1.TabIndex = 24;
            label1.Text = "QUẢN LÝ HOÁ ĐƠN";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtMaGiamGia);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(button11);
            groupBox2.Controls.Add(dtpNgayMua);
            groupBox2.Controls.Add(button7);
            groupBox2.Controls.Add(button6);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(cboMaNV);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(cboMaKH);
            groupBox2.Controls.Add(txtMaHD);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(Thoát);
            groupBox2.Controls.Add(Xoa);
            groupBox2.Controls.Add(txtPhuongThucTT);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(924, 309);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(646, 540);
            groupBox2.TabIndex = 27;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông Tin Chi Tiết";
            // 
            // txtMaGiamGia
            // 
            txtMaGiamGia.Font = new Font("Microsoft Sans Serif", 12F);
            txtMaGiamGia.Location = new Point(288, 215);
            txtMaGiamGia.Margin = new Padding(4);
            txtMaGiamGia.Multiline = true;
            txtMaGiamGia.Name = "txtMaGiamGia";
            txtMaGiamGia.Size = new Size(230, 34);
            txtMaGiamGia.TabIndex = 31;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(114, 228);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(113, 23);
            label7.TabIndex = 32;
            label7.Text = "Mã giảm giá";
            // 
            // button11
            // 
            button11.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button11.ForeColor = Color.Black;
            button11.ImageKey = "amount.png";
            button11.ImageList = imageList1;
            button11.Location = new Point(342, 451);
            button11.Margin = new Padding(4);
            button11.Name = "button11";
            button11.Size = new Size(127, 50);
            button11.TabIndex = 20;
            button11.Text = "Tổngtiền";
            button11.TextImageRelation = TextImageRelation.ImageBeforeText;
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // dtpNgayMua
            // 
            dtpNgayMua.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayMua.Location = new Point(288, 120);
            dtpNgayMua.Name = "dtpNgayMua";
            dtpNgayMua.Size = new Size(230, 24);
            dtpNgayMua.TabIndex = 7;
            // 
            // button7
            // 
            button7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.Black;
            button7.ImageKey = "printer.png";
            button7.ImageList = imageList1;
            button7.Location = new Point(198, 451);
            button7.Margin = new Padding(4);
            button7.Name = "button7";
            button7.Size = new Size(127, 50);
            button7.TabIndex = 30;
            button7.Text = "In File";
            button7.TextImageRelation = TextImageRelation.ImageBeforeText;
            button7.UseVisualStyleBackColor = true;
            button7.Click += btnInFile_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.Black;
            button6.ImageKey = "excelpng.png";
            button6.ImageList = imageList1;
            button6.Location = new Point(51, 451);
            button6.Margin = new Padding(4);
            button6.Name = "button6";
            button6.Size = new Size(127, 50);
            button6.TabIndex = 29;
            button6.Text = "Xuất File";
            button6.TextImageRelation = TextImageRelation.ImageBeforeText;
            button6.UseVisualStyleBackColor = true;
            button6.Click += btnXuatExcel_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(115, 332);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(138, 23);
            label9.TabIndex = 28;
            label9.Text = "Mã khách hàng";
            // 
            // cboMaNV
            // 
            cboMaNV.Font = new Font("Microsoft Sans Serif", 12F);
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(288, 268);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(230, 33);
            cboMaNV.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(115, 278);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(122, 23);
            label8.TabIndex = 26;
            label8.Text = "Mã nhân viên";
            // 
            // cboMaKH
            // 
            cboMaKH.Font = new Font("Microsoft Sans Serif", 12F);
            cboMaKH.FormattingEnabled = true;
            cboMaKH.Location = new Point(288, 318);
            cboMaKH.Name = "cboMaKH";
            cboMaKH.Size = new Size(230, 33);
            cboMaKH.TabIndex = 25;
            // 
            // txtMaHD
            // 
            txtMaHD.Font = new Font("Microsoft Sans Serif", 12F);
            txtMaHD.Location = new Point(288, 64);
            txtMaHD.Margin = new Padding(4);
            txtMaHD.Multiline = true;
            txtMaHD.Name = "txtMaHD";
            txtMaHD.Size = new Size(230, 34);
            txtMaHD.TabIndex = 24;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.ImageKey = "reload.png";
            button1.ImageList = imageList1;
            button1.Location = new Point(486, 393);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(127, 50);
            button1.TabIndex = 19;
            button1.Text = "Làm mới";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Thoát
            // 
            Thoát.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Thoát.ForeColor = Color.Black;
            Thoát.ImageKey = "logout1.png";
            Thoát.ImageList = imageList1;
            Thoát.Location = new Point(490, 451);
            Thoát.Margin = new Padding(4);
            Thoát.Name = "Thoát";
            Thoát.Size = new Size(123, 50);
            Thoát.TabIndex = 17;
            Thoát.Text = "Thoát";
            Thoát.TextImageRelation = TextImageRelation.ImageBeforeText;
            Thoát.UseVisualStyleBackColor = true;
            Thoát.Click += Thoát_Click;
            // 
            // Xoa
            // 
            Xoa.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Xoa.ForeColor = Color.Black;
            Xoa.ImageKey = "trash.png";
            Xoa.ImageList = imageList1;
            Xoa.Location = new Point(342, 393);
            Xoa.Margin = new Padding(4);
            Xoa.Name = "Xoa";
            Xoa.Size = new Size(127, 50);
            Xoa.TabIndex = 16;
            Xoa.Text = "Xoá";
            Xoa.TextImageRelation = TextImageRelation.ImageBeforeText;
            Xoa.UseVisualStyleBackColor = true;
            Xoa.Click += Xoa_Click;
            // 
            // txtPhuongThucTT
            // 
            txtPhuongThucTT.Font = new Font("Microsoft Sans Serif", 12F);
            txtPhuongThucTT.Location = new Point(288, 165);
            txtPhuongThucTT.Margin = new Padding(4);
            txtPhuongThucTT.Multiline = true;
            txtPhuongThucTT.Name = "txtPhuongThucTT";
            txtPhuongThucTT.Size = new Size(230, 34);
            txtPhuongThucTT.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(114, 178);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(149, 23);
            label6.TabIndex = 11;
            label6.Text = "Phương thức TT";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(109, 67);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(109, 23);
            label4.TabIndex = 9;
            label4.Text = "Mã hoá đơn";
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ForeColor = Color.Black;
            btnThem.ImageKey = "circle1.png";
            btnThem.ImageList = imageList1;
            btnThem.Location = new Point(51, 393);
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
            btnSua.ForeColor = Color.Black;
            btnSua.ImageKey = "edit2.png";
            btnSua.ImageList = imageList1;
            btnSua.Location = new Point(198, 393);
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
            label5.ForeColor = Color.Black;
            label5.Location = new Point(111, 125);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(139, 23);
            label5.TabIndex = 7;
            label5.Text = "Ngày mua hàng";
            // 
            // btnSuaCTHD
            // 
            btnSuaCTHD.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaCTHD.ForeColor = Color.Black;
            btnSuaCTHD.ImageKey = "edit2.png";
            btnSuaCTHD.ImageList = imageList1;
            btnSuaCTHD.Location = new Point(209, 37);
            btnSuaCTHD.Margin = new Padding(4);
            btnSuaCTHD.Name = "btnSuaCTHD";
            btnSuaCTHD.Size = new Size(135, 40);
            btnSuaCTHD.TabIndex = 17;
            btnSuaCTHD.Text = "Sửa";
            btnSuaCTHD.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSuaCTHD.UseVisualStyleBackColor = true;
            btnSuaCTHD.Click += btnSuaCTHD_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnXoaCTHD);
            groupBox4.Controls.Add(btnThemCTHD);
            groupBox4.Controls.Add(btnSuaCTHD);
            groupBox4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(129, 677);
            groupBox4.Margin = new Padding(4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(4);
            groupBox4.Size = new Size(673, 99);
            groupBox4.TabIndex = 31;
            groupBox4.TabStop = false;
            groupBox4.Text = "Thao tác";
            groupBox4.Enter += groupBox4_Enter;
            // 
            // btnXoaCTHD
            // 
            btnXoaCTHD.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaCTHD.ForeColor = Color.Black;
            btnXoaCTHD.ImageKey = "trash.png";
            btnXoaCTHD.ImageList = imageList1;
            btnXoaCTHD.Location = new Point(377, 37);
            btnXoaCTHD.Margin = new Padding(4);
            btnXoaCTHD.Name = "btnXoaCTHD";
            btnXoaCTHD.Size = new Size(135, 40);
            btnXoaCTHD.TabIndex = 19;
            btnXoaCTHD.Text = "Xoá";
            btnXoaCTHD.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoaCTHD.UseVisualStyleBackColor = true;
            btnXoaCTHD.Click += btnXoaCTHD_Click;
            // 
            // btnThemCTHD
            // 
            btnThemCTHD.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemCTHD.ForeColor = Color.Black;
            btnThemCTHD.ImageKey = "circle1.png";
            btnThemCTHD.ImageList = imageList1;
            btnThemCTHD.Location = new Point(45, 37);
            btnThemCTHD.Margin = new Padding(4);
            btnThemCTHD.Name = "btnThemCTHD";
            btnThemCTHD.Size = new Size(135, 40);
            btnThemCTHD.TabIndex = 18;
            btnThemCTHD.Text = "Thêm";
            btnThemCTHD.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThemCTHD.UseVisualStyleBackColor = true;
            btnThemCTHD.Click += btnThemCTHD_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(362, 446);
            label10.Name = "label10";
            label10.Size = new Size(168, 28);
            label10.TabIndex = 30;
            label10.Text = "Chi Tiết Hoá Đơn";
            // 
            // dgvChiTietHoaDon
            // 
            dgvChiTietHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietHoaDon.Location = new Point(130, 478);
            dgvChiTietHoaDon.Margin = new Padding(4);
            dgvChiTietHoaDon.Name = "dgvChiTietHoaDon";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChiTietHoaDon.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTietHoaDon.RowHeadersWidth = 51;
            dgvChiTietHoaDon.Size = new Size(672, 182);
            dgvChiTietHoaDon.TabIndex = 29;
            dgvChiTietHoaDon.CellContentClick += dgvChiTietHoaDon_CellContentClick;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(363, 98);
            label13.Name = "label13";
            label13.Size = new Size(195, 28);
            label13.TabIndex = 32;
            label13.Text = "Danh Sách Hoá Đơn";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // ucHoaDon
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(dgvHoaDon);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(label10);
            Controls.Add(dgvChiTietHoaDon);
            Controls.Add(label13);
            Name = "ucHoaDon";
            Size = new Size(1698, 872);
            Load += ucHoaDon_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpTimNgayMua;
        private Button btnKhongLoc;
        private ImageList imageList1;
        private Button btnTimKiem;
        private Label label3;
        private Label label2;
        private TextBox txtTimMaHD;
        private DataGridView dgvHoaDon;
        private Label label1;
        private GroupBox groupBox2;
        private Button button11;
        private DateTimePicker dtpNgayMua;
        private Button button7;
        private Button button6;
        private Label label9;
        private ComboBox cboMaNV;
        private Label label8;
        private ComboBox cboMaKH;
        private TextBox txtMaHD;
        private Button button1;
        private Button Thoát;
        private Button Xoa;
        private TextBox txtPhuongThucTT;
        private Label label6;
        private Label label4;
        private Button btnThem;
        private Button btnSua;
        private Label label5;
        private Button btnSuaCTHD;
        private GroupBox groupBox4;
        private Button btnXoaCTHD;
        private Button btnThemCTHD;
        private Label label10;
        private DataGridView dgvChiTietHoaDon;
        private Label label13;
        private TextBox txtMaGiamGia;
        private Label label7;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}
