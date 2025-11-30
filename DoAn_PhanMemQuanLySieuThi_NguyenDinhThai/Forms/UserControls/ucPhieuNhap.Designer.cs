namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    partial class ucPhieuNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucPhieuNhap));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label9 = new Label();
            cboMaNV = new ComboBox();
            label8 = new Label();
            cboMaNCC = new ComboBox();
            txtMaPN = new TextBox();
            button1 = new Button();
            imageList1 = new ImageList(components);
            txtTimMaPN = new TextBox();
            button2 = new Button();
            groupBox3 = new GroupBox();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            txtPageInfo = new TextBox();
            Thoát = new Button();
            Xoa = new Button();
            txtPTTT = new TextBox();
            label6 = new Label();
            label2 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            dtpTimNgay = new DateTimePicker();
            btnKhongLoc = new Button();
            btnTimKiem = new Button();
            label3 = new Label();
            btnThem = new Button();
            dgvPhieuNhap = new DataGridView();
            label1 = new Label();
            btnSua = new Button();
            label5 = new Label();
            groupBox2 = new GroupBox();
            button11 = new Button();
            txtGhiChu = new TextBox();
            label7 = new Label();
            dtpNgayNhap = new DateTimePicker();
            button7 = new Button();
            button6 = new Button();
            dgvChiTietPN = new DataGridView();
            label10 = new Label();
            groupBox4 = new GroupBox();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            label13 = new Label();
            Pd_PrintPage = new System.Drawing.Printing.PrintDocument();
            groupBox3.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPN).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(114, 328);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(151, 23);
            label9.TabIndex = 28;
            label9.Text = "Mã nhà cung cấp";
            // 
            // cboMaNV
            // 
            cboMaNV.Font = new Font("Microsoft Sans Serif", 12F);
            cboMaNV.FormattingEnabled = true;
            cboMaNV.Location = new Point(288, 265);
            cboMaNV.Name = "cboMaNV";
            cboMaNV.Size = new Size(230, 33);
            cboMaNV.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(114, 279);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(122, 23);
            label8.TabIndex = 26;
            label8.Text = "Mã nhân viên";
            // 
            // cboMaNCC
            // 
            cboMaNCC.Font = new Font("Microsoft Sans Serif", 12F);
            cboMaNCC.FormattingEnabled = true;
            cboMaNCC.Location = new Point(288, 316);
            cboMaNCC.Name = "cboMaNCC";
            cboMaNCC.Size = new Size(230, 33);
            cboMaNCC.TabIndex = 25;
            // 
            // txtMaPN
            // 
            txtMaPN.Font = new Font("Microsoft Sans Serif", 12F);
            txtMaPN.Location = new Point(288, 64);
            txtMaPN.Margin = new Padding(4);
            txtMaPN.Multiline = true;
            txtMaPN.Name = "txtMaPN";
            txtMaPN.Size = new Size(230, 34);
            txtMaPN.TabIndex = 24;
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
            // txtTimMaPN
            // 
            txtTimMaPN.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimMaPN.Location = new Point(179, 50);
            txtTimMaPN.Margin = new Padding(4);
            txtTimMaPN.Name = "txtTimMaPN";
            txtTimMaPN.Size = new Size(236, 30);
            txtTimMaPN.TabIndex = 0;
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
            // groupBox3
            // 
            groupBox3.Controls.Add(button5);
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(button3);
            groupBox3.Controls.Add(button2);
            groupBox3.Controls.Add(txtPageInfo);
            groupBox3.Location = new Point(231, 325);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(548, 83);
            groupBox3.TabIndex = 19;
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
            // txtPTTT
            // 
            txtPTTT.Font = new Font("Microsoft Sans Serif", 12F);
            txtPTTT.Location = new Point(288, 165);
            txtPTTT.Margin = new Padding(4);
            txtPTTT.Multiline = true;
            txtPTTT.Name = "txtPTTT";
            txtPTTT.Size = new Size(230, 34);
            txtPTTT.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(113, 177);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(149, 23);
            label6.TabIndex = 11;
            label6.Text = "Phương thức TT";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(31, 53);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(140, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã phiếu nhập:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(108, 66);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(133, 23);
            label4.TabIndex = 9;
            label4.Text = "Mã phiếu nhập";
            label4.Click += label4_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtpTimNgay);
            groupBox1.Controls.Add(btnKhongLoc);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTimMaPN);
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(980, 106);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(646, 152);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm Kiếm";
            // 
            // dtpTimNgay
            // 
            dtpTimNgay.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTimNgay.Location = new Point(179, 102);
            dtpTimNgay.Name = "dtpTimNgay";
            dtpTimNgay.ShowCheckBox = true;
            dtpTimNgay.Size = new Size(236, 25);
            dtpTimNgay.TabIndex = 6;
            dtpTimNgay.ValueChanged += dateTimePicker1_ValueChanged;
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
            label3.Location = new Point(31, 105);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(106, 23);
            label3.TabIndex = 3;
            label3.Text = "Ngày nhập:";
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
            // dgvPhieuNhap
            // 
            dgvPhieuNhap.AllowUserToAddRows = false;
            dgvPhieuNhap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhieuNhap.Location = new Point(186, 106);
            dgvPhieuNhap.Margin = new Padding(4);
            dgvPhieuNhap.Name = "dgvPhieuNhap";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle1.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPhieuNhap.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhieuNhap.RowHeadersWidth = 51;
            dgvPhieuNhap.Size = new Size(672, 212);
            dgvPhieuNhap.TabIndex = 16;
            dgvPhieuNhap.CellClick += dgvPhieuNhap_CellClick;
            dgvPhieuNhap.CellContentClick += dgvPhieuNhap_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaGreen;
            label1.Location = new Point(611, 0);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(497, 60);
            label1.TabIndex = 15;
            label1.Text = "QUẢN LÝ PHIẾU NHẬP";
            label1.Click += label1_Click;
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
            label5.Location = new Point(110, 124);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(99, 23);
            label5.TabIndex = 7;
            label5.Text = "Ngày nhập";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button11);
            groupBox2.Controls.Add(txtGhiChu);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(dtpNgayNhap);
            groupBox2.Controls.Add(button7);
            groupBox2.Controls.Add(button6);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(cboMaNV);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(cboMaNCC);
            groupBox2.Controls.Add(txtMaPN);
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(Thoát);
            groupBox2.Controls.Add(Xoa);
            groupBox2.Controls.Add(txtPTTT);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(980, 285);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(646, 540);
            groupBox2.TabIndex = 18;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông Tin Chi Tiết";
            groupBox2.Enter += groupBox2_Enter;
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
            txtGhiChu.Location = new Point(288, 207);
            txtGhiChu.Margin = new Padding(4);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(230, 34);
            txtGhiChu.TabIndex = 31;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(113, 219);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(76, 23);
            label7.TabIndex = 32;
            label7.Text = "Ghi chú";
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Font = new Font("Microsoft Sans Serif", 12F);
            dtpNgayNhap.Location = new Point(288, 120);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(230, 30);
            dtpNgayNhap.TabIndex = 7;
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
            // dgvChiTietPN
            // 
            dgvChiTietPN.AllowUserToAddRows = false;
            dgvChiTietPN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietPN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietPN.Location = new Point(186, 454);
            dgvChiTietPN.Margin = new Padding(4);
            dgvChiTietPN.Name = "dgvChiTietPN";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.MediumSpringGreen;
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChiTietPN.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTietPN.RowHeadersWidth = 51;
            dgvChiTietPN.Size = new Size(672, 182);
            dgvChiTietPN.TabIndex = 20;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(418, 422);
            label10.Name = "label10";
            label10.Size = new Size(194, 28);
            label10.TabIndex = 21;
            label10.Text = "Chi Tiết Phiếu Nhập";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(button8);
            groupBox4.Controls.Add(button9);
            groupBox4.Controls.Add(button10);
            groupBox4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox4.Location = new Point(185, 653);
            groupBox4.Margin = new Padding(4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(4);
            groupBox4.Size = new Size(540, 99);
            groupBox4.TabIndex = 22;
            groupBox4.TabStop = false;
            groupBox4.Text = "Chi Tiết Phiếu Nhập";
            // 
            // button8
            // 
            button8.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button8.ForeColor = Color.Black;
            button8.ImageKey = "trash.png";
            button8.ImageList = imageList1;
            button8.Location = new Point(381, 37);
            button8.Margin = new Padding(4);
            button8.Name = "button8";
            button8.Size = new Size(135, 40);
            button8.TabIndex = 19;
            button8.Text = "Xoá";
            button8.TextImageRelation = TextImageRelation.ImageBeforeText;
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button9.ForeColor = Color.Black;
            button9.ImageKey = "circle1.png";
            button9.ImageList = imageList1;
            button9.Location = new Point(45, 37);
            button9.Margin = new Padding(4);
            button9.Name = "button9";
            button9.Size = new Size(135, 40);
            button9.TabIndex = 18;
            button9.Text = "Thêm";
            button9.TextImageRelation = TextImageRelation.ImageBeforeText;
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button10.ForeColor = Color.Black;
            button10.ImageKey = "edit2.png";
            button10.ImageList = imageList1;
            button10.Location = new Point(209, 37);
            button10.Margin = new Padding(4);
            button10.Name = "button10";
            button10.Size = new Size(135, 40);
            button10.TabIndex = 17;
            button10.Text = "Sửa";
            button10.TextImageRelation = TextImageRelation.ImageBeforeText;
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(419, 74);
            label13.Name = "label13";
            label13.Size = new Size(221, 28);
            label13.TabIndex = 23;
            label13.Text = "Danh Sách Phiếu Nhập";
            // 
            // Pd_PrintPage
            // 
            Pd_PrintPage.PrintPage += Pd_PrintPage_PrintPage;
            // 
            // ucPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label13);
            Controls.Add(groupBox4);
            Controls.Add(label10);
            Controls.Add(dgvChiTietPN);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Controls.Add(dgvPhieuNhap);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            ForeColor = Color.SeaGreen;
            Name = "ucPhieuNhap";
            Size = new Size(1698, 872);
            Load += ucPhieuNhap_Load;
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietPN).EndInit();
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label9;
        private ComboBox cboMaNV;
        private Label label8;
        private ComboBox cboMaNCC;
        private TextBox txtMaPN;
        private Button button1;
        private ImageList imageList1;
        private TextBox txtTimMaPN;
        private Button button2;
        private GroupBox groupBox3;
        private Button button5;
        private Button button4;
        private Button button3;
        private TextBox txtPageInfo;
        private Button Thoát;
        private Button Xoa;
        private TextBox txtPTTT;
        private Label label6;
        private Label label2;
        private Label label4;
        private GroupBox groupBox1;
        private Button btnKhongLoc;
        private Button btnTimKiem;
        private Label label3;
        private Button btnThem;
        private DataGridView dgvPhieuNhap;
        private Label label1;
        private Button btnSua;
        private Label label5;
        private GroupBox groupBox2;
        private DataGridView dgvChiTietPN;
        private Label label10;
        private GroupBox groupBox4;
        private Label label13;
        private DateTimePicker dtpTimNgay;
        private Button button7;
        private Button button6;
        private Button button11;
        private Button button8;
        private Button button9;
        private Button button10;
        private TextBox txtGhiChu;
        private Label label7;
        private DateTimePicker dtpNgayNhap;
        private System.Drawing.Printing.PrintDocument Pd_PrintPage;
    }
}
