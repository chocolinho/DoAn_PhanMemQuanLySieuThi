namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    partial class ucPhieuXuat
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucPhieuXuat));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            dtpTimNgay = new DateTimePicker();
            btnKhongLoc = new Button();
            imageList1 = new ImageList(components);
            btnTimKiem = new Button();
            label3 = new Label();
            label2 = new Label();
            txtTimMaPX = new TextBox();
            dgvPhieuXuat = new DataGridView();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtNoiNhanHang = new TextBox();
            button11 = new Button();
            txtGhiChu = new TextBox();
            label7 = new Label();
            dtpNgayXuat = new DateTimePicker();
            button7 = new Button();
            button6 = new Button();
            label9 = new Label();
            cboMaNV = new ComboBox();
            label8 = new Label();
            txtMaPX = new TextBox();
            button1 = new Button();
            Thoát = new Button();
            Xoa = new Button();
            label4 = new Label();
            btnThem = new Button();
            btnSua = new Button();
            label5 = new Label();
            btnSuaCTPX = new Button();
            groupBox4 = new GroupBox();
            btnXoaCTPX = new Button();
            btnThemCTPX = new Button();
            label10 = new Label();
            dgvChiTietPX = new DataGridView();
            label13 = new Label();
            groupBox3 = new GroupBox();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            txtPageInfo = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuXuat).BeginInit();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPX).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpTimNgay);
            groupBox1.Controls.Add(btnKhongLoc);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTimMaPX);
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
            // dtpTimNgay
            // 
            dtpTimNgay.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTimNgay.Location = new Point(179, 102);
            dtpTimNgay.Name = "dtpTimNgay";
            dtpTimNgay.ShowCheckBox = true;
            dtpTimNgay.Size = new Size(236, 27);
            dtpTimNgay.TabIndex = 6;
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
            label3.Size = new Size(103, 23);
            label3.TabIndex = 3;
            label3.Text = "Ngày xuất:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(32, 54);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(137, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã phiếu xuất:";
            // 
            // txtTimMaPX
            // 
            txtTimMaPX.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimMaPX.Location = new Point(179, 50);
            txtTimMaPX.Margin = new Padding(4);
            txtTimMaPX.Name = "txtTimMaPX";
            txtTimMaPX.Size = new Size(236, 30);
            txtTimMaPX.TabIndex = 0;
            // 
            // dgvPhieuXuat
            // 
            dgvPhieuXuat.AllowUserToAddRows = false;
            dgvPhieuXuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuXuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieuXuat.Location = new Point(130, 130);
            dgvPhieuXuat.Margin = new Padding(4);
            dgvPhieuXuat.Name = "dgvPhieuXuat";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPhieuXuat.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhieuXuat.RowHeadersWidth = 51;
            dgvPhieuXuat.Size = new Size(672, 212);
            dgvPhieuXuat.TabIndex = 25;
            dgvPhieuXuat.CellClick += dgvPhieuXuat_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaGreen;
            label1.Location = new Point(555, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(488, 60);
            label1.TabIndex = 24;
            label1.Text = "QUẢN LÝ PHIẾU XUẤT";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtNoiNhanHang);
            groupBox2.Controls.Add(button11);
            groupBox2.Controls.Add(txtGhiChu);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(dtpNgayXuat);
            groupBox2.Controls.Add(button7);
            groupBox2.Controls.Add(button6);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(cboMaNV);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(txtMaPX);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(Thoát);
            groupBox2.Controls.Add(Xoa);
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
            groupBox2.Enter += groupBox2_Enter;
            // 
            // txtNoiNhanHang
            // 
            txtNoiNhanHang.Font = new Font("Microsoft Sans Serif", 12F);
            txtNoiNhanHang.Location = new Point(288, 313);
            txtNoiNhanHang.Margin = new Padding(4);
            txtNoiNhanHang.Multiline = true;
            txtNoiNhanHang.Name = "txtNoiNhanHang";
            txtNoiNhanHang.Size = new Size(240, 34);
            txtNoiNhanHang.TabIndex = 33;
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
            // txtGhiChu
            // 
            txtGhiChu.Font = new Font("Microsoft Sans Serif", 12F);
            txtGhiChu.Location = new Point(288, 169);
            txtGhiChu.Margin = new Padding(4);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(240, 67);
            txtGhiChu.TabIndex = 31;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(114, 182);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(83, 23);
            label7.TabIndex = 32;
            label7.Text = "Ghi chú:";
            // 
            // dtpNgayXuat
            // 
            dtpNgayXuat.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpNgayXuat.Location = new Point(288, 120);
            dtpNgayXuat.Name = "dtpNgayXuat";
            dtpNgayXuat.Size = new Size(240, 27);
            dtpNgayXuat.TabIndex = 7;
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
            button7.Click += button7_Click;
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
            button6.Click += button6_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(115, 324);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(137, 23);
            label9.TabIndex = 28;
            label9.Text = "Nơi nhận hàng:";
            // 
            // cboMaNV
            // 
            cboMaNV.Font = new Font("Microsoft Sans Serif", 12F);
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(288, 256);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(240, 33);
            cboMaNV.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(115, 271);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(129, 23);
            label8.TabIndex = 26;
            label8.Text = "Mã nhân viên:";
            // 
            // txtMaPX
            // 
            txtMaPX.Font = new Font("Microsoft Sans Serif", 12F);
            txtMaPX.Location = new Point(288, 64);
            txtMaPX.Margin = new Padding(4);
            txtMaPX.Multiline = true;
            txtMaPX.Name = "txtMaPX";
            txtMaPX.Size = new Size(240, 34);
            txtMaPX.TabIndex = 24;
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
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(109, 67);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(137, 23);
            label4.TabIndex = 9;
            label4.Text = "Mã phiếu xuất:";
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
            label5.Size = new Size(103, 23);
            label5.TabIndex = 7;
            label5.Text = "Ngày xuất:";
            // 
            // btnSuaCTPX
            // 
            btnSuaCTPX.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSuaCTPX.ForeColor = Color.Black;
            btnSuaCTPX.ImageKey = "edit2.png";
            btnSuaCTPX.ImageList = imageList1;
            btnSuaCTPX.Location = new Point(209, 37);
            btnSuaCTPX.Margin = new Padding(4);
            btnSuaCTPX.Name = "btnSuaCTPX";
            btnSuaCTPX.Size = new Size(135, 40);
            btnSuaCTPX.TabIndex = 17;
            btnSuaCTPX.Text = "Sửa";
            btnSuaCTPX.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSuaCTPX.UseVisualStyleBackColor = true;
            btnSuaCTPX.Click += btnSuaCTPX_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnXoaCTPX);
            groupBox4.Controls.Add(btnThemCTPX);
            groupBox4.Controls.Add(btnSuaCTPX);
            groupBox4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(129, 677);
            groupBox4.Margin = new Padding(4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(4);
            groupBox4.Size = new Size(540, 99);
            groupBox4.TabIndex = 31;
            groupBox4.TabStop = false;
            groupBox4.Text = "Thao Tác Chi Tiết Phiếu Xuất";
            // 
            // btnXoaCTPX
            // 
            btnXoaCTPX.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaCTPX.ForeColor = Color.Black;
            btnXoaCTPX.ImageKey = "trash.png";
            btnXoaCTPX.ImageList = imageList1;
            btnXoaCTPX.Location = new Point(381, 37);
            btnXoaCTPX.Margin = new Padding(4);
            btnXoaCTPX.Name = "btnXoaCTPX";
            btnXoaCTPX.Size = new Size(135, 40);
            btnXoaCTPX.TabIndex = 19;
            btnXoaCTPX.Text = "Xoá";
            btnXoaCTPX.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnXoaCTPX.UseVisualStyleBackColor = true;
            btnXoaCTPX.Click += btnXoaCTPX_Click;
            // 
            // btnThemCTPX
            // 
            btnThemCTPX.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThemCTPX.ForeColor = Color.Black;
            btnThemCTPX.ImageKey = "circle1.png";
            btnThemCTPX.ImageList = imageList1;
            btnThemCTPX.Location = new Point(45, 37);
            btnThemCTPX.Margin = new Padding(4);
            btnThemCTPX.Name = "btnThemCTPX";
            btnThemCTPX.Size = new Size(135, 40);
            btnThemCTPX.TabIndex = 18;
            btnThemCTPX.Text = "Thêm";
            btnThemCTPX.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThemCTPX.UseVisualStyleBackColor = true;
            btnThemCTPX.Click += btnThemCTPX_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(0, 192, 0);
            label10.Location = new Point(362, 446);
            label10.Name = "label10";
            label10.Size = new Size(186, 28);
            label10.TabIndex = 30;
            label10.Text = "Chi Tiết Phiếu Xuất";
            // 
            // dgvChiTietPX
            // 
            dgvChiTietPX.AllowUserToAddRows = false;
            dgvChiTietPX.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietPX.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietPX.Location = new Point(130, 478);
            dgvChiTietPX.Margin = new Padding(4);
            dgvChiTietPX.Name = "dgvChiTietPX";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChiTietPX.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTietPX.RowHeadersWidth = 51;
            dgvChiTietPX.Size = new Size(672, 182);
            dgvChiTietPX.TabIndex = 29;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(0, 192, 0);
            label13.Location = new Point(363, 98);
            label13.Name = "label13";
            label13.Size = new Size(213, 28);
            label13.TabIndex = 32;
            label13.Text = "Danh Sách Phiếu Xuất";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button5);
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(button3);
            groupBox3.Controls.Add(button2);
            groupBox3.Controls.Add(txtPageInfo);
            groupBox3.Location = new Point(175, 349);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(548, 83);
            groupBox3.TabIndex = 28;
            groupBox3.TabStop = false;
            // 
            // button5
            // 
            button5.BackColor = Color.Green;
            button5.ForeColor = Color.Transparent;
            button5.Location = new Point(444, 24);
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
            button4.Location = new Point(344, 24);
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
            button3.Location = new Point(107, 24);
            button3.Name = "button3";
            button3.Size = new Size(94, 38);
            button3.TabIndex = 8;
            button3.Text = "<";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Green;
            button2.ForeColor = Color.Transparent;
            button2.Location = new Point(7, 24);
            button2.Name = "button2";
            button2.Size = new Size(94, 38);
            button2.TabIndex = 7;
            button2.Text = "<<";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtPageInfo
            // 
            txtPageInfo.Font = new Font("Microsoft Sans Serif", 12F);
            txtPageInfo.Location = new Point(235, 24);
            txtPageInfo.Margin = new Padding(4);
            txtPageInfo.Multiline = true;
            txtPageInfo.Name = "txtPageInfo";
            txtPageInfo.Size = new Size(75, 38);
            txtPageInfo.TabIndex = 6;
            txtPageInfo.TextAlign = HorizontalAlignment.Center;
            // 
            // ucPhieuXuat
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(groupBox1);
            Controls.Add(dgvPhieuXuat);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox4);
            Controls.Add(label10);
            Controls.Add(dgvChiTietPX);
            Controls.Add(label13);
            Controls.Add(groupBox3);
            Name = "ucPhieuXuat";
            Size = new Size(1698, 872);
            Load += ucPhieuXuat_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuXuat).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPX).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpTimNgay;
        private Button btnKhongLoc;
        private ImageList imageList1;
        private Button btnTimKiem;
        private Label label3;
        private Label label2;
        private TextBox txtTimMaPX;
        private DataGridView dgvPhieuXuat;
        private Label label1;
        private GroupBox groupBox2;
        private Button button11;
        private TextBox txtGhiChu;
        private Label label7;
        private DateTimePicker dtpNgayXuat;
        private Button button7;
        private Button button6;
        private Label label9;
        private ComboBox cboMaNV;
        private Label label8;
        private TextBox txtMaPX;
        private Button button1;
        private Button Thoát;
        private Button Xoa;
        private Label label4;
        private Button btnThem;
        private Button btnSua;
        private Label label5;
        private Button btnSuaCTPX;
        private GroupBox groupBox4;
        private Button btnXoaCTPX;
        private Button btnThemCTPX;
        private Label label10;
        private DataGridView dgvChiTietPX;
        private Label label13;
        private GroupBox groupBox3;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private TextBox txtPageInfo;
        private TextBox txtNoiNhanHang;
    }
}
