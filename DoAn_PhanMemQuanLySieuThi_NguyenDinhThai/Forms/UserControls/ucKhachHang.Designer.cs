namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    partial class ucKhachHang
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucKhachHang));
            label1 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            cboTimThanhVien = new ComboBox();
            label9 = new Label();
            btnKhongLoc = new Button();
            imageList1 = new ImageList(components);
            btnTimKiem = new Button();
            label3 = new Label();
            txtTimTenKH = new TextBox();
            label2 = new Label();
            txtTimMaKH = new TextBox();
            groupBox2 = new GroupBox();
            button1 = new Button();
            cboThanhVien = new ComboBox();
            Thoát = new Button();
            Xoá = new Button();
            label8 = new Label();
            txtDiaChi = new TextBox();
            label7 = new Label();
            txtSoDT = new TextBox();
            label6 = new Label();
            txtMaKH = new TextBox();
            label4 = new Label();
            btnThem = new Button();
            btnSua = new Button();
            txtTenKH = new TextBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            txtPageInfo = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaGreen;
            label1.Location = new Point(605, 19);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(526, 60);
            label1.TabIndex = 0;
            label1.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(120, 361);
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
            dataGridView1.Size = new Size(846, 339);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboTimThanhVien);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(btnKhongLoc);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtTimTenKH);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtTimMaKH);
            groupBox1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(215, 134);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(673, 219);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm Kiếm";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // cboTimThanhVien
            // 
            cboTimThanhVien.Font = new Font("Microsoft Sans Serif", 12F);
            cboTimThanhVien.FormattingEnabled = true;
            cboTimThanhVien.Items.AddRange(new object[] { "Có", "Không" });
            cboTimThanhVien.Location = new Point(209, 162);
            cboTimThanhVien.Margin = new Padding(4);
            cboTimThanhVien.Name = "cboTimThanhVien";
            cboTimThanhVien.Size = new Size(183, 33);
            cboTimThanhVien.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label9.Location = new Point(37, 172);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(109, 23);
            label9.TabIndex = 7;
            label9.Text = "Thành viên:";
            // 
            // btnKhongLoc
            // 
            btnKhongLoc.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKhongLoc.ImageKey = "filter1.png";
            btnKhongLoc.ImageList = imageList1;
            btnKhongLoc.Location = new Point(481, 136);
            btnKhongLoc.Margin = new Padding(4);
            btnKhongLoc.Name = "btnKhongLoc";
            btnKhongLoc.Size = new Size(136, 59);
            btnKhongLoc.TabIndex = 5;
            btnKhongLoc.Text = "Không Lọc";
            btnKhongLoc.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhongLoc.UseVisualStyleBackColor = true;
            btnKhongLoc.Click += button2_Click;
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
            // btnTimKiem
            // 
            btnTimKiem.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTimKiem.ImageKey = "circle.png";
            btnTimKiem.ImageList = imageList1;
            btnTimKiem.Location = new Point(481, 63);
            btnTimKiem.Margin = new Padding(4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(136, 59);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "   Lọc";
            btnTimKiem.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label3.Location = new Point(37, 121);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(83, 23);
            label3.TabIndex = 3;
            label3.Text = "Tên KH:";
            // 
            // txtTimTenKH
            // 
            txtTimTenKH.Font = new Font("Microsoft Sans Serif", 12F);
            txtTimTenKH.Location = new Point(209, 114);
            txtTimTenKH.Margin = new Padding(4);
            txtTimTenKH.Name = "txtTimTenKH";
            txtTimTenKH.Size = new Size(183, 30);
            txtTimTenKH.TabIndex = 2;
            txtTimTenKH.TextChanged += txtTimTen_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.Location = new Point(41, 62);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(79, 23);
            label2.TabIndex = 1;
            label2.Text = "Mã KH:";
            label2.Click += label2_Click;
            // 
            // txtTimMaKH
            // 
            txtTimMaKH.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTimMaKH.Location = new Point(209, 62);
            txtTimMaKH.Margin = new Padding(4);
            txtTimMaKH.Name = "txtTimMaKH";
            txtTimMaKH.Size = new Size(183, 30);
            txtTimMaKH.TabIndex = 0;
            txtTimMaKH.TextChanged += textBox1_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(cboThanhVien);
            groupBox2.Controls.Add(Thoát);
            groupBox2.Controls.Add(Xoá);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(txtDiaChi);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtSoDT);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtMaKH);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(txtTenKH);
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(992, 134);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(501, 504);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông Tin Khách Hàng";
            groupBox2.Enter += groupBox2_Enter;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ImageKey = "reload.png";
            button1.ImageList = imageList1;
            button1.Location = new Point(37, 424);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(127, 50);
            button1.TabIndex = 19;
            button1.Text = "Làm mới";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // cboThanhVien
            // 
            cboThanhVien.Font = new Font("Microsoft Sans Serif", 12F);
            cboThanhVien.FormattingEnabled = true;
            cboThanhVien.Items.AddRange(new object[] { "Có", "Không" });
            cboThanhVien.Location = new Point(211, 283);
            cboThanhVien.Margin = new Padding(4);
            cboThanhVien.Name = "cboThanhVien";
            cboThanhVien.Size = new Size(230, 33);
            cboThanhVien.TabIndex = 18;
            // 
            // Thoát
            // 
            Thoát.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Thoát.ImageKey = "logout1.png";
            Thoát.ImageList = imageList1;
            Thoát.Location = new Point(197, 424);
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
            Xoá.Location = new Point(346, 349);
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
            label8.Location = new Point(34, 293);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(109, 23);
            label8.TabIndex = 15;
            label8.Text = "Thành viên:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Microsoft Sans Serif", 12F);
            txtDiaChi.Location = new Point(211, 227);
            txtDiaChi.Margin = new Padding(4);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(230, 30);
            txtDiaChi.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label7.Location = new Point(34, 234);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(80, 23);
            label7.TabIndex = 13;
            label7.Text = "Địa chỉ: ";
            // 
            // txtSoDT
            // 
            txtSoDT.Font = new Font("Microsoft Sans Serif", 12F);
            txtSoDT.Location = new Point(211, 176);
            txtSoDT.Margin = new Padding(4);
            txtSoDT.Name = "txtSoDT";
            txtSoDT.Size = new Size(230, 30);
            txtSoDT.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label6.Location = new Point(34, 183);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(130, 23);
            label6.TabIndex = 11;
            label6.Text = "Số điện thoại: ";
            // 
            // txtMaKH
            // 
            txtMaKH.Font = new Font("Microsoft Sans Serif", 12F);
            txtMaKH.Location = new Point(211, 70);
            txtMaKH.Margin = new Padding(4);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Size = new Size(230, 30);
            txtMaKH.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label4.Location = new Point(33, 77);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(150, 23);
            label4.TabIndex = 9;
            label4.Text = "Mã khách hàng: ";
            // 
            // btnThem
            // 
            btnThem.Font = new Font("Times New Roman", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThem.ImageKey = "circle1.png";
            btnThem.ImageList = imageList1;
            btnThem.Location = new Point(37, 349);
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
            btnSua.Location = new Point(197, 348);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(127, 50);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // txtTenKH
            // 
            txtTenKH.Font = new Font("Microsoft Sans Serif", 12F);
            txtTenKH.Location = new Point(211, 123);
            txtTenKH.Margin = new Padding(4);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(230, 30);
            txtTenKH.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label5.Location = new Point(34, 130);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(154, 23);
            label5.TabIndex = 7;
            label5.Text = "Tên khách hàng: ";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button5);
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(button3);
            groupBox3.Controls.Add(button2);
            groupBox3.Controls.Add(txtPageInfo);
            groupBox3.Location = new Point(274, 707);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(548, 90);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            // 
            // button5
            // 
            button5.BackColor = Color.Green;
            button5.ForeColor = Color.Transparent;
            button5.Location = new Point(447, 29);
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
            button4.Location = new Point(347, 29);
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
            button3.Location = new Point(110, 29);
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
            button2.Location = new Point(10, 29);
            button2.Name = "button2";
            button2.Size = new Size(94, 38);
            button2.TabIndex = 7;
            button2.Text = "<<";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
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
            // ucKhachHang
            // 
            AutoScaleMode = AutoScaleMode.None;
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Font = new Font("Microsoft Sans Serif", 12F);
            Margin = new Padding(4);
            Name = "ucKhachHang";
            Size = new Size(1698, 866);
            Load += ucKhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label label2;
        private TextBox txtTimMaKH;
        private Label label3;
        private TextBox txtTimTenKH;
        private Button btnTimKiem;
        private Button btnKhongLoc;
        private ImageList imageList1;
        private GroupBox groupBox2;
        private Button btnThem;
        private Button btnSua;
        private TextBox txtTenKH;
        private Label label5;
        private TextBox txtDiaChi;
        private Label label7;
        private TextBox txtSoDT;
        private Label label6;
        private TextBox txtMaKH;
        private Label label4;
        private Label label8;
        private Button Thoát;
        private Button Xoá;
        private ComboBox cboThanhVien;
        private Button button1;
        private GroupBox groupBox3;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private TextBox txtPageInfo;
        private ComboBox cboTimThanhVien;
        private Label label9;
    }
}
