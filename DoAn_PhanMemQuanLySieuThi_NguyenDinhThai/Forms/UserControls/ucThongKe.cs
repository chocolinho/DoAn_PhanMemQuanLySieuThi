using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.statistics;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.IO;
using System.Windows.Forms;


namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    public partial class ucThongKe : UserControl
    {
        public ucThongKe()
        {
            InitializeComponent();
            SetupDataGridView();
            SetupChart();
        }

        private void SetupDataGridView()
        {
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvThongKe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(70, 130, 180);
            dgvThongKe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvThongKe.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvThongKe.ColumnHeadersHeight = 35;

            dgvThongKe.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvThongKe.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvThongKe.DefaultCellStyle.BackColor = Color.White;
            dgvThongKe.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);

            dgvThongKe.EnableHeadersVisualStyles = false;
            dgvThongKe.BorderStyle = BorderStyle.None;
            dgvThongKe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.RowHeadersVisible = false;
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.AllowUserToDeleteRows = false;
            dgvThongKe.ReadOnly = true;
        }

        private void SetupChart()
        {
            // Chart area settings
            chartDoanhThu.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(200, 200, 200);
            chartDoanhThu.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(200, 200, 200);
            chartDoanhThu.ChartAreas[0].BackColor = Color.White;
            chartDoanhThu.ChartAreas[0].AxisX.LabelStyle.Font = new Font("Segoe UI", 8);
            chartDoanhThu.ChartAreas[0].AxisY.LabelStyle.Font = new Font("Segoe UI", 8);
            chartDoanhThu.ChartAreas[0].AxisX.TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);
            chartDoanhThu.ChartAreas[0].AxisY.TitleFont = new Font("Segoe UI", 9, FontStyle.Bold);

            // Legend settings
            chartDoanhThu.Legends[0].Docking = Docking.Top;
            chartDoanhThu.Legends[0].Alignment = StringAlignment.Center;
            chartDoanhThu.Legends[0].Font = new Font("Segoe UI", 9);
            chartDoanhThu.Legends[0].BackColor = Color.Transparent;

            // Chart background
            chartDoanhThu.BackColor = Color.White;
            chartDoanhThu.BorderlineColor = Color.FromArgb(200, 200, 200);
            chartDoanhThu.BorderlineWidth = 1;
            chartDoanhThu.BorderlineDashStyle = ChartDashStyle.Solid;
        }

        private void ucThongKe_Load(object sender, EventArgs e)
        {
            cboLoaiThongKe.Items.Clear();
            cboLoaiThongKe.Items.Add("Doanh thu theo ngày");
            cboLoaiThongKe.Items.Add("Doanh thu theo tháng");
            cboLoaiThongKe.Items.Add("Sản phẩm bán chạy");
            cboLoaiThongKe.Items.Add("Số lượng sản phẩm bán theo ngày");
            cboLoaiThongKe.Items.Add("Số lượng hóa đơn theo ngày");
            cboLoaiThongKe.SelectedIndex = 0;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (cboLoaiThongKe.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại thống kê!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string loaiThongKe = cboLoaiThongKe.SelectedItem.ToString();
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataTable dt = new DataTable();

                switch (loaiThongKe)
                {
                    case "Doanh thu theo ngày":
                        dt = ThongKeDAO.ThongKeTheoNgay(tuNgay, denNgay);
                        HienThiBieuDoDoanhThuColumn(dt, "Ngay", "TongTien", "Doanh thu theo ngày");
                        HienThiTongTien(dt, "TongTien");
                        FormatDataGridViewColumns(dt, new string[] { "Ngày", "Tổng tiền (VNĐ)", "Số lượng hóa đơn", "Tổng số lượng SP" });
                        break;

                    case "Doanh thu theo tháng":
                        dt = ThongKeDAO.ThongKeTheoThang(tuNgay, denNgay);
                        HienThiBieuDo(dt, "Thang", "TongTien", "Doanh thu theo tháng");
                        HienThiTongTien(dt, "TongTien");
                        FormatDataGridViewColumns(dt, new string[] { "Tháng", "Tổng tiền (VNĐ)", "Số lượng hóa đơn", "Tổng số lượng SP" });
                        break;

                    case "Sản phẩm bán chạy":
                        dt = ThongKeDAO.SanPhamBanChay(tuNgay, denNgay);
                        HienThiBieuDoSanPham(dt, "TenSP", "SoLuongBan", "Top sản phẩm bán chạy");
                        labelTongTien.Text = "N/A";
                        FormatDataGridViewColumns(dt, new string[] { "Tên sản phẩm", "Số lượng bán" });
                        break;

                    case "Số lượng sản phẩm bán theo ngày":
                        dt = ThongKeDAO.SoLuongSanPhamBanTheoNgay(tuNgay, denNgay);
                        HienThiBieuDoSoLuong(dt, "Ngay", "SoLuong", "Số lượng sản phẩm bán theo ngày");
                        labelTongTien.Text = "N/A";
                        FormatDataGridViewColumns(dt, new string[] { "Ngày", "Số lượng" });
                        break;

                    case "Số lượng hóa đơn theo ngày":
                        dt = ThongKeDAO.SoLuongHoaDonTheoNgay(tuNgay, denNgay);
                        HienThiBieuDoSoLuong(dt, "Ngay", "SoLuongHD", "Số lượng hóa đơn theo ngày");
                        labelTongTien.Text = "N/A";
                        FormatDataGridViewColumns(dt, new string[] { "Ngày", "Số lượng hóa đơn" });
                        break;
                }

                dgvThongKe.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu trong khoảng thời gian đã chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra khi thống kê: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridViewColumns(DataTable dt, string[] columnNames)
        {
            if (dgvThongKe.DataSource != null)
            {
                for (int i = 0; i < dgvThongKe.Columns.Count && i < columnNames.Length; i++)
                {
                    dgvThongKe.Columns[i].HeaderText = columnNames[i];

                    // Format tiền tệ cho các cột có chứa "tiền"
                    if (columnNames[i].ToLower().Contains("tiền"))
                    {
                        dgvThongKe.Columns[i].DefaultCellStyle.Format = "N0";
                        dgvThongKe.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                    // Format số lượng
                    else if (columnNames[i].ToLower().Contains("số lượng"))
                    {
                        dgvThongKe.Columns[i].DefaultCellStyle.Format = "N0";
                        dgvThongKe.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    // Format ngày tháng
                    else if (columnNames[i].ToLower().Contains("ngày"))
                    {
                        dgvThongKe.Columns[i].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgvThongKe.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }

                // Disable sorting for all columns after setting up
                foreach (DataGridViewColumn column in dgvThongKe.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
        }

        private void HienThiTongTien(DataTable dt, string cotTien)
        {
            if (!dt.Columns.Contains(cotTien))
            {
                labelTongTien.Text = "N/A";
                return;
            }

            decimal tong = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row[cotTien] != DBNull.Value)
                    tong += Convert.ToDecimal(row[cotTien]);
            }

            labelTongTien.Text = tong.ToString("N0") + " VNĐ";
        }


        private void HienThiBieuDo(DataTable dt, string cotX, string cotY, string tieuDe)
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();

            // Set axis titles
            chartDoanhThu.ChartAreas[0].AxisX.Title = GetAxisTitle(cotX);
            chartDoanhThu.ChartAreas[0].AxisY.Title = "Giá trị (VNĐ)";

            // Cải thiện hiển thị trục X
            chartDoanhThu.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartDoanhThu.ChartAreas[0].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartDoanhThu.ChartAreas[0].AxisX.IsLabelAutoFit = true;
            chartDoanhThu.ChartAreas[0].AxisX.Interval = 1; // Ensure all labels are shown

            // Add title
            Title title = new Title(tieuDe);
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(70, 130, 180);
            chartDoanhThu.Titles.Add(title);

            if (dt.Rows.Count == 0) return;

            // Color palette
            Color[] colors = { Color.FromArgb(70, 130, 180), Color.FromArgb(255, 140, 0), Color.FromArgb(60, 179, 113) };
            int colorIndex = 0;

            // Series for revenue - Doanh thu theo tháng
            if (dt.Columns.Contains("TongTien"))
            {
                Series s1 = new Series("Doanh thu");
                s1.ChartType = SeriesChartType.Column;
                s1.IsValueShownAsLabel = true;
                s1.Color = colors[colorIndex++];
                s1.Font = new Font("Segoe UI", 8);
                s1.LabelFormat = "N0";
                s1["PointWidth"] = "0.6";

                foreach (DataRow row in dt.Rows)
                {
                    string x = FormatXAxisValue(row[cotX], cotX);
                    double y = Convert.ToDouble(row["TongTien"]);
                    s1.Points.AddXY(x, y);
                }
                chartDoanhThu.Series.Add(s1);
            }

            // Series for product quantity - Chỉ có trong thống kê theo tháng
            if (dt.Columns.Contains("TongSoLuongSP"))
            {
                Series s2 = new Series("Số lượng SP");
                s2.ChartType = SeriesChartType.Column;
                s2.IsValueShownAsLabel = true;
                s2.Color = colors[colorIndex++];
                s2.Font = new Font("Segoe UI", 8);
                s2.LabelFormat = "N0";
                s2["PointWidth"] = "0.6";

                foreach (DataRow row in dt.Rows)
                {
                    string x = FormatXAxisValue(row[cotX], cotX);
                    double y = Convert.ToDouble(row["TongSoLuongSP"]);
                    s2.Points.AddXY(x, y);
                }
                chartDoanhThu.Series.Add(s2);
            }

            // Series for invoice count - Chỉ có trong thống kê theo tháng
            if (dt.Columns.Contains("SoLuongHoaDon"))
            {
                Series s3 = new Series("Số hóa đơn");
                s3.ChartType = SeriesChartType.Column;
                s3.IsValueShownAsLabel = true;
                s3.Color = colors[colorIndex++];
                s3.Font = new Font("Segoe UI", 8);
                s3.LabelFormat = "N0";
                s3["PointWidth"] = "0.6";

                foreach (DataRow row in dt.Rows)
                {
                    string x = FormatXAxisValue(row[cotX], cotX);
                    double y = Convert.ToDouble(row["SoLuongHoaDon"]);
                    s3.Points.AddXY(x, y);
                }
                chartDoanhThu.Series.Add(s3);
            }
        }

        // Method mới để hiển thị doanh thu theo ngày dưới dạng cột
        private void HienThiBieuDoDoanhThuColumn(DataTable dt, string cotX, string cotY, string tieuDe)
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
            // Tắt chú thích (Legend) đi vì nó sẽ bị rối khi có quá nhiều series
            chartDoanhThu.Legends[0].Enabled = false;

            // Cấu hình trục
            chartDoanhThu.ChartAreas[0].AxisX.Title = "Ngày";
            chartDoanhThu.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
            chartDoanhThu.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartDoanhThu.ChartAreas[0].AxisX.IsLabelAutoFit = true;
            chartDoanhThu.ChartAreas[0].AxisX.Interval = 1; // Đảm bảo hiển thị tất cả các nhãn

            // Thêm tiêu đề
            Title title = new Title(tieuDe);
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(70, 130, 180);
            chartDoanhThu.Titles.Add(title);

            if (dt.Rows.Count == 0) return;

            // LOGIC MỚI: TẠO MỘT SERIES CHO MỖI DÒNG DỮ LIỆU
            // Sử dụng một màu cơ bản và có thể làm hơi nhạt hoặc đậm hơn một chút cho mỗi cột để tạo sự khác biệt nhỏ nhưng vẫn giữ tông màu
            Random rand = new Random();
            Color baseColor = Color.FromArgb(70, 130, 180); // Màu xanh dương làm màu cơ bản

            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row[cotX]);
                string xLabel = ngay.ToString("dd/MM"); // Định dạng ngày cho trục X
                double yValue = Convert.ToDouble(row[cotY]);

                // Tạo một Series mới cho riêng ngày này
                Series series = new Series(xLabel); // Tên series là ngày để phân biệt
                series.ChartType = SeriesChartType.Column;

                // Tạo màu tương tự baseColor nhưng có thể khác biệt nhẹ
                int r = Math.Min(255, Math.Max(0, baseColor.R + rand.Next(-20, 21)));
                int g = Math.Min(255, Math.Max(0, baseColor.G + rand.Next(-20, 21)));
                int b = Math.Min(255, Math.Max(0, baseColor.B + rand.Next(-20, 21)));
                series.Color = Color.FromArgb(r, g, b);


                series.IsValueShownAsLabel = true;
                series.LabelFormat = "N0"; // Định dạng nhãn giá trị
                series.Font = new Font("Segoe UI", 8, FontStyle.Bold); // In đậm nhãn giá trị
                series.LabelForeColor = Color.Black; // Màu đen cho nhãn giá trị
                series["PointWidth"] = "0.6"; // Chiều rộng của cột, tạo khoảng cách giữa các cột

                // Thêm duy nhất 1 điểm dữ liệu vào series này
                series.Points.AddXY(xLabel, yValue);

                // Thêm series mới vào biểu đồ
                chartDoanhThu.Series.Add(series);
            }
        }

        private void HienThiBieuDoSoLuong(DataTable dt, string cotX, string cotY, string tieuDe)
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
            // Tắt chú thích (Legend)
            chartDoanhThu.Legends[0].Enabled = false;

            // Cấu hình trục
            chartDoanhThu.ChartAreas[0].AxisX.Title = GetAxisTitle(cotX);
            chartDoanhThu.ChartAreas[0].AxisY.Title = "Số lượng";
            chartDoanhThu.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartDoanhThu.ChartAreas[0].AxisX.IsLabelAutoFit = true;
            chartDoanhThu.ChartAreas[0].AxisX.Interval = 1;

            // Thêm tiêu đề
            Title title = new Title(tieuDe);
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(70, 130, 180);
            chartDoanhThu.Titles.Add(title);

            if (dt.Rows.Count == 0) return;

            // LOGIC MỚI: TẠO MỘT SERIES CHO MỖI DÒNG DỮ LIỆU
            Random rand = new Random();
            Color baseColor = Color.FromArgb(60, 179, 113); // Màu xanh lá cây làm màu cơ bản

            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row[cotX]);
                string xLabel = ngay.ToString("dd/MM");
                double yValue = Convert.ToDouble(row[cotY]);

                // Tạo một Series mới cho riêng ngày này
                Series series = new Series(xLabel);
                series.ChartType = SeriesChartType.Column;

                // Tạo màu tương tự baseColor nhưng có thể khác biệt nhẹ
                int r = Math.Min(255, Math.Max(0, baseColor.R + rand.Next(-20, 21)));
                int g = Math.Min(255, Math.Max(0, baseColor.G + rand.Next(-20, 21)));
                int b = Math.Min(255, Math.Max(0, baseColor.B + rand.Next(-20, 21)));
                series.Color = Color.FromArgb(r, g, b);

                series.IsValueShownAsLabel = true;
                series.LabelFormat = "N0";
                series.Font = new Font("Segoe UI", 8);
                series["PointWidth"] = "0.6";

                // Thêm duy nhất 1 điểm dữ liệu vào series này
                series.Points.AddXY(xLabel, yValue);

                // Thêm series mới vào biểu đồ
                chartDoanhThu.Series.Add(series);
            }
        }

        // Phương thức để hiển thị biểu đồ sản phẩm bán chạy
        private void HienThiBieuDoSanPham(DataTable dt, string cotX, string cotY, string tieuDe)
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();

            chartDoanhThu.ChartAreas[0].AxisX.Title = "Sản phẩm";
            chartDoanhThu.ChartAreas[0].AxisY.Title = "Số lượng bán";
            chartDoanhThu.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartDoanhThu.ChartAreas[0].AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
            chartDoanhThu.ChartAreas[0].AxisX.IsLabelAutoFit = true;

            Title title = new Title(tieuDe);
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(70, 130, 180);
            chartDoanhThu.Titles.Add(title);

            if (dt.Rows.Count == 0) return;

            Series series = new Series("Số lượng bán");
            series.ChartType = SeriesChartType.Column;
            series.Color = Color.FromArgb(255, 140, 0);
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "N0";
            series.Font = new Font("Segoe UI", 8);
            series["PointWidth"] = "0.6";

            foreach (DataRow row in dt.Rows)
            {
                string tenSP = row["TenSP"].ToString();
                // Rút ngắn tên sản phẩm nếu quá dài
                if (tenSP.Length > 15)
                {
                    tenSP = tenSP.Substring(0, 12) + "...";
                }
                double soLuong = Convert.ToDouble(row["SoLuongBan"]);
                series.Points.AddXY(tenSP, soLuong);
            }

            chartDoanhThu.Series.Add(series);
        }

        private string FormatXAxisValue(object value, string columnType)
        {
            if (value == null || value == DBNull.Value) return "";

            switch (columnType.ToLower())
            {
                case "ngay":
                    if (DateTime.TryParse(value.ToString(), out DateTime date))
                    {
                        return date.ToString("dd/MM/yyyy");
                    }
                    break;

                case "thang":
                    // Format từ "yyyy-MM" thành "MM/yyyy"
                    if (value.ToString().Contains("-"))
                    {
                        string[] parts = value.ToString().Split('-');
                        if (parts.Length == 2)
                        {
                            return $"{parts[1]}/{parts[0]}";
                        }
                    }
                    break;
            }

            return value.ToString();
        }

        private string GetAxisTitle(string columnName)
        {
            switch (columnName.ToLower())
            {
                case "ngay": return "Ngày";
                case "thang": return "Tháng";
                case "tensp": return "Sản phẩm";
                default: return columnName;
            }
        }

        private void dgvThongKe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvThongKe.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string loaiThongKe = cboLoaiThongKe.SelectedItem?.ToString() ?? "ThongKe";
                string fileTen = loaiThongKe.Replace(" ", "_").Replace("theo", "").Trim();
                fileTen += "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Excel files (*.xlsx)|*.xlsx";
                    saveDialog.FileName = fileTen + ".xlsx";

                    if (saveDialog.ShowDialog() != DialogResult.OK)
                        return;

                    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                    using (ExcelPackage excel = new ExcelPackage())
                    {
                        var worksheet = excel.Workbook.Worksheets.Add("ThongKe");

                        // Ghi header
                        for (int j = 0; j < dgvThongKe.Columns.Count; j++)
                        {
                            var headerCell = worksheet.Cells[1, j + 1];
                            headerCell.Value = dgvThongKe.Columns[j].HeaderText;
                            headerCell.Style.Font.Bold = true;
                            headerCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                            headerCell.Style.Fill.BackgroundColor.SetColor(Color.LightSteelBlue);
                            headerCell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }

                        // Ghi dữ liệu
                        for (int i = 0; i < dgvThongKe.Rows.Count; i++)
                        {
                            for (int j = 0; j < dgvThongKe.Columns.Count; j++)
                            {
                                object value = dgvThongKe.Rows[i].Cells[j].Value;
                                var cell = worksheet.Cells[i + 2, j + 1];
                                string headerText = dgvThongKe.Columns[j].HeaderText.ToLower();

                                if (value == null || value == DBNull.Value)
                                {
                                    cell.Value = "";
                                    continue;
                                }

                                if (headerText.Contains("ngày") && DateTime.TryParse(value.ToString(), out DateTime dt))
                                {
                                    cell.Value = dt;
                                    cell.Style.Numberformat.Format = "dd/MM/yyyy";
                                }
                                else if (headerText.Contains("vnđ") || headerText.Contains("tiền"))
                                {
                                    if (double.TryParse(value.ToString(), out double money))
                                    {
                                        cell.Value = money;
                                        cell.Style.Numberformat.Format = "#,##0\" ₫\"";
                                        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                                    }
                                    else cell.Value = value;
                                }
                                else if (headerText.Contains("số lượng") || headerText.Contains("số hóa đơn"))
                                {
                                    if (double.TryParse(value.ToString(), out double number))
                                    {
                                        cell.Value = number;
                                        cell.Style.Numberformat.Format = "#,##0";
                                        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                    }
                                    else cell.Value = value;
                                }
                                else
                                {
                                    cell.Value = value.ToString();
                                }
                            }
                        }

                        // Tự động giãn cột
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Ghi file
                        FileInfo fi = new FileInfo(saveDialog.FileName);
                        excel.SaveAs(fi);
                    }

                    MessageBox.Show($"Đã xuất Excel thành công!\nĐường dẫn:\n{saveDialog.FileName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}