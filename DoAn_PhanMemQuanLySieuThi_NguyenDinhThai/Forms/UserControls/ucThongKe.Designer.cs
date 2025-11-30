namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    partial class ucThongKe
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            label1 = new Label();
            cboLoaiThongKe = new ComboBox();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            btnThongKe = new Button();
            label4 = new Label();
            chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label5 = new Label();
            dgvThongKe = new DataGridView();
            button1 = new Button();
            labelTongTien = new Label();
            ((System.ComponentModel.ISupportInitialize)chartDoanhThu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SeaGreen;
            label1.Location = new Point(540, 15);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(455, 60);
            label1.TabIndex = 1;
            label1.Text = "BÁO CÁO THỐNG KÊ";
            // 
            // cboLoaiThongKe
            // 
            cboLoaiThongKe.FormattingEnabled = true;
            cboLoaiThongKe.Items.AddRange(new object[] { "Doanh thu theo ngày", "Doanh thu theo tháng", "Sản phẩm bán chạy" });
            cboLoaiThongKe.Location = new Point(914, 128);
            cboLoaiThongKe.Name = "cboLoaiThongKe";
            cboLoaiThongKe.Size = new Size(256, 28);
            cboLoaiThongKe.TabIndex = 2;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Location = new Point(466, 136);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(266, 27);
            dtpTuNgay.TabIndex = 3;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Location = new Point(475, 179);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(266, 27);
            dtpDenNgay.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(387, 141);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 5;
            label2.Text = "Từ ngày";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(377, 184);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 6;
            label3.Text = "Đến ngày";
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(0, 192, 0);
            btnThongKe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThongKe.ForeColor = SystemColors.ButtonFace;
            btnThongKe.Location = new Point(1217, 126);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(151, 60);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "Thống Kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.Location = new Point(774, 178);
            label4.Name = "label4";
            label4.Size = new Size(121, 20);
            label4.TabIndex = 8;
            label4.Text = "Tổng doanh thu";
            // 
            // chartDoanhThu
            // 
            chartDoanhThu.BorderlineColor = SystemColors.Window;
            chartArea1.Name = "ChartArea1";
            chartDoanhThu.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartDoanhThu.Legends.Add(legend1);
            chartDoanhThu.Location = new Point(82, 226);
            chartDoanhThu.Name = "chartDoanhThu";
            chartDoanhThu.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartDoanhThu.Series.Add(series1);
            chartDoanhThu.Size = new Size(962, 590);
            chartDoanhThu.TabIndex = 11;
            chartDoanhThu.Text = "chart1";
            title1.Name = "Title1";
            chartDoanhThu.Titles.Add(title1);
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.Location = new Point(776, 136);
            label5.Name = "label5";
            label5.Size = new Size(110, 20);
            label5.TabIndex = 12;
            label5.Text = "Thống kê theo";
            // 
            // dgvThongKe
            // 
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThongKe.Location = new Point(1112, 226);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.RowHeadersWidth = 51;
            dgvThongKe.Size = new Size(511, 590);
            dgvThongKe.TabIndex = 13;
            dgvThongKe.CellContentClick += dgvThongKe_CellContentClick;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 192, 0);
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(1420, 128);
            button1.Name = "button1";
            button1.Size = new Size(151, 60);
            button1.TabIndex = 14;
            button1.Text = "Xuất Excel";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // labelTongTien
            // 
            labelTongTien.AutoSize = true;
            labelTongTien.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTongTien.Location = new Point(914, 178);
            labelTongTien.Name = "labelTongTien";
            labelTongTien.Size = new Size(39, 20);
            labelTongTien.TabIndex = 15;
            labelTongTien.Text = "N/A";
            // 
            // ucThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(labelTongTien);
            Controls.Add(button1);
            Controls.Add(dgvThongKe);
            Controls.Add(label5);
            Controls.Add(chartDoanhThu);
            Controls.Add(label4);
            Controls.Add(btnThongKe);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dtpDenNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(cboLoaiThongKe);
            Controls.Add(label1);
            Name = "ucThongKe";
            Size = new Size(1698, 866);
            Load += ucThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)chartDoanhThu).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboLoaiThongKe;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private Label label2;
        private Label label3;
        private Button btnThongKe;
        private Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private Label label5;
        private DataGridView dgvThongKe;
        private Button button1;
        private Label labelTongTien;
    }
}
