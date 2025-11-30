using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    public partial class ucPhieuNhap : UserControl
    {


        public class PhieuNhapReportData
        {
            public string MaPN { get; set; }
            public string NgayNhap { get; set; }
            public string PTTT { get; set; }
            public string GhiChu { get; set; }
            public string TenNhanVien { get; set; }
            public string TenNhaCungCap { get; set; }
            public string DiaChiNCC { get; set; }
            public string DienThoaiNCC { get; set; }
            public DataTable ChiTietPhieuNhap { get; set; } = new DataTable();
            public decimal TongTien { get; set; }
        }

        public ucPhieuNhap()
        {
            InitializeComponent();


        }

        private void LoadComboBoxes()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();

                // Load Nhân Viên
                SqlDataAdapter daNV = new SqlDataAdapter("SELECT MaNV, TenNV FROM NhanVien", conn);
                DataTable dtNV = new DataTable();
                daNV.Fill(dtNV);
                DataRow rowNV = dtNV.NewRow();
                rowNV["MaNV"] = DBNull.Value;
                rowNV["MaNV"] = "Chọn nhân viên";
                dtNV.Rows.InsertAt(rowNV, 0);

                cboMaNV.DataSource = dtNV;
                cboMaNV.DisplayMember = "TenNV";
                cboMaNV.ValueMember = "MaNV";

                SqlDataAdapter daNCC = new SqlDataAdapter("SELECT MaNCC, TenNCC FROM NhaCungCap", conn);
                DataTable dtNCC = new DataTable();
                daNCC.Fill(dtNCC);
                DataRow rowNCC = dtNCC.NewRow();
                rowNCC["MaNCC"] = DBNull.Value;
                rowNCC["MaNCC"] = "Chọn nhà cung cấp";
                dtNCC.Rows.InsertAt(rowNCC, 0);

                cboMaNCC.DataSource = dtNCC;
                cboMaNCC.DisplayMember = "MaNCC";
                cboMaNCC.ValueMember = "MaNCC";
            }
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }




        private void LoadPhieuNhap()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                string sql = "SELECT MaPN, NgayNhap, PTTT, GhiChu, MaNV, MaNCC FROM PhieuNhap ORDER BY NgayNhap DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPhieuNhap.DataSource = dt;
            }
        }

        private void LoadChiTietPhieuNhapTheoMaPN(string maPN)
        {
            {

                if (string.IsNullOrEmpty(maPN))
                {
                    dgvChiTietPN.DataSource = null;
                    return;
                }
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    string sql = "SELECT MaPN, MaSP, SoLuong, DonGia FROM CTPhieuNhap WHERE MaPN = @MaPN";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@MaPN", maPN);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvChiTietPN.DataSource = dt;
                }
            }
        }
        private void FillPhieuNhapFieldsFromRow(int rowIndex)
        {
            if (rowIndex >= 0 && rowIndex < dgvPhieuNhap.Rows.Count)
            {
                DataGridViewRow row = dgvPhieuNhap.Rows[rowIndex];
                txtMaPN.Text = row.Cells["MaPN"].Value?.ToString();
                if (row.Cells["NgayNhap"].Value != DBNull.Value)
                    dtpNgayNhap.Value = Convert.ToDateTime(row.Cells["NgayNhap"].Value);
                txtPTTT.Text = row.Cells["PTTT"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
                cboMaNV.SelectedValue = row.Cells["MaNV"].Value ?? DBNull.Value;
                cboMaNCC.SelectedValue = row.Cells["MaNCC"].Value ?? DBNull.Value;

                LoadChiTietPhieuNhapTheoMaPN(txtMaPN.Text);
            }
        }

        private void UpdatePageInfo()
        {
            int total = dgvPhieuNhap.Rows.Count;
            txtPageInfo.Text = total == 0 ? "0 / 0" : $"{(currentRowIndex + 1)} / {total}";
        }

        private void SelectRow(int rowIndex)
        {
            int total = dgvPhieuNhap.Rows.Count;
            if (total == 0) return;

            if (rowIndex < 0) rowIndex = 0;
            if (rowIndex >= total) rowIndex = total - 1;

            dgvPhieuNhap.ClearSelection();
            dgvPhieuNhap.Rows[rowIndex].Selected = true;
            dgvPhieuNhap.CurrentCell = dgvPhieuNhap.Rows[rowIndex].Cells[0];

            currentRowIndex = rowIndex;
            FillPhieuNhapFieldsFromRow(rowIndex);
            UpdatePageInfo();
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectRow(e.RowIndex);
            }
        }

        private void ucPhieuNhap_Load(object sender, EventArgs e)
        {
            dgvChiTietPN.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietPN.MultiSelect = false;
            dgvPhieuNhap.MultiSelect = false;

            LoadComboBoxes();
            LoadPhieuNhap();

            if (dgvPhieuNhap.Rows.Count > 0)
            {
                SelectRow(0); // Chọn dòng đầu tiên và cập nhật tất cả thông tin
            }

            dgvPhieuNhap.BackgroundColor = Color.Honeydew;
            dgvPhieuNhap.RowsDefaultCellStyle.BackColor = Color.White;
            dgvPhieuNhap.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvPhieuNhap.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvPhieuNhap.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvPhieuNhap.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dgvPhieuNhap.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPhieuNhap.EnableHeadersVisualStyles = false;
            dgvPhieuNhap.GridColor = Color.DarkSeaGreen;
            dgvPhieuNhap.DefaultCellStyle.Font = new Font("Segoe UI", 10);



            dgvChiTietPN.BackgroundColor = Color.Honeydew;
            dgvChiTietPN.RowsDefaultCellStyle.BackColor = Color.White;
            dgvChiTietPN.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvChiTietPN.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvChiTietPN.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvChiTietPN.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dgvChiTietPN.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dgvChiTietPN.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dgvChiTietPN.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTietPN.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvChiTietPN.EnableHeadersVisualStyles = false;
            dgvChiTietPN.GridColor = Color.DarkSeaGreen;
            dgvChiTietPN.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        }

        int currentRowIndex = 0;

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
        private bool PhieuNhapDaTonTai(string maPN)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM PhieuNhap WHERE MaPN = @MaPN";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", maPN);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // --- BƯỚC 1: Kiểm tra dữ liệu đầu vào ---
            string maPN = txtMaPN.Text.Trim();
            if (string.IsNullOrEmpty(maPN))
            {
                MessageBox.Show("Vui lòng nhập Mã phiếu nhập.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboMaNV.SelectedValue == null || string.IsNullOrEmpty(cboMaNV.SelectedValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboMaNCC.SelectedValue == null || string.IsNullOrEmpty(cboMaNCC.SelectedValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- BƯỚC 2: Kiểm tra xem mã phiếu nhập đã tồn tại chưa ---
            if (PhieuNhapDaTonTai(maPN))
            {
                MessageBox.Show("Mã phiếu nhập này đã tồn tại. Vui lòng nhập mã khác.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- BƯỚC 3: Thêm phiếu nhập vào CSDL ---
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO PhieuNhap (MaPN, NgayNhap, PTTT, GhiChu, MaNV, MaNCC) VALUES (@MaPN, @NgayNhap, @PTTT, @GhiChu, @MaNV, @MaNCC)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaPN", maPN);
                    cmd.Parameters.AddWithValue("@NgayNhap", dtpNgayNhap.Value);
                    cmd.Parameters.AddWithValue("@PTTT", txtPTTT.Text.Trim());
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.SelectedValue);
                    cmd.Parameters.AddWithValue("@MaNCC", cboMaNCC.SelectedValue);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm phiếu nhập thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieuNhap(); // Tải lại danh sách phiếu nhập

                // --- BƯỚC 4: Hỏi người dùng có muốn thêm chi tiết không ---
                DialogResult result = MessageBox.Show("Bạn có muốn thêm chi tiết cho phiếu nhập này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Mở form thêm chi tiết và truyền mã phiếu nhập vừa tạo
                    FormThemCTPN frm = new FormThemCTPN(maPN);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        // Tải lại grid chi tiết sau khi thêm thành công
                        LoadChiTietPhieuNhapTheoMaPN(maPN);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phiếu nhập: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE PhieuNhap SET NgayNhap=@NgayNhap, PTTT=@PTTT, GhiChu=@GhiChu, MaNV=@MaNV, MaNCC=@MaNCC WHERE MaPN=@MaPN";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", txtMaPN.Text);
                cmd.Parameters.AddWithValue("@NgayNhap", dtpNgayNhap.Value);
                cmd.Parameters.AddWithValue("@PTTT", txtPTTT.Text);
                cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                cmd.Parameters.AddWithValue("@MaNV", cboMaNV.SelectedValue);
                cmd.Parameters.AddWithValue("@MaNCC", cboMaNCC.SelectedValue);
                cmd.ExecuteNonQuery();
            }
            LoadPhieuNhap();
        }

        private void Xoá_Click(object sender, EventArgs e)
        {

        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM PhieuNhap WHERE MaPN=@MaPN";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", txtMaPN.Text);
                cmd.ExecuteNonQuery();
            }
            LoadPhieuNhap();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMaPN.Clear();
            txtPTTT.Clear();
            txtGhiChu.Clear();
            dtpNgayNhap.Value = DateTime.Now;
            LoadPhieuNhap();
            LoadChiTietPhieuNhapTheoMaPN(txtMaPN.Text);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string maPN = txtMaPN.Text.Trim();
            if (string.IsNullOrEmpty(maPN))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để xuất file Excel!", "Cảnh báo");
                return;
            }

            PhieuNhapReportData data = LayDuLieuBaoCaoPN(maPN);
            if (data == null) return;

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = $"PhieuNhap_{maPN}.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var package = new ExcelPackage(new FileInfo(sfd.FileName)))
                        {
                            var ws = package.Workbook.Worksheets.Add("PhieuNhapKho");

                            // Thiết lập license context
                            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                            // Header
                            ws.Cells["A1:E1"].Merge = true;
                            ws.Cells["A1"].Value = "PHIẾU NHẬP KHO";
                            ws.Cells["A1"].Style.Font.Size = 20;
                            ws.Cells["A1"].Style.Font.Bold = true;
                            ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            // Thông tin phiếu
                            ws.Cells["A3"].Value = "Mã Phiếu:";
                            ws.Cells["B3"].Value = data.MaPN;
                            ws.Cells["D3"].Value = "Ngày Nhập:";
                            ws.Cells["E3"].Value = data.NgayNhap;

                            ws.Cells["A4"].Value = "Nhà Cung Cấp:";
                            ws.Cells["B4"].Value = data.TenNhaCungCap;
                            ws.Cells["D4"].Value = "Người Lập Phiếu:";
                            ws.Cells["E4"].Value = data.TenNhanVien;

                            // Bảng chi tiết
                            ws.Cells["A6"].LoadFromDataTable(data.ChiTietPhieuNhap, true);
                            var tableRange = ws.Cells[6, 1, 6 + data.ChiTietPhieuNhap.Rows.Count, data.ChiTietPhieuNhap.Columns.Count];
                            var table = ws.Tables.Add(tableRange, "ChiTietPhieuNhap");
                            //  table.TableStyle = TableStyles.Medium2;

                            // Định dạng cột số
                            ws.Column(3).Style.Numberformat.Format = "#,##0";
                            ws.Column(4).Style.Numberformat.Format = "#,##0";
                            ws.Column(5).Style.Numberformat.Format = "#,##0 \"VNĐ\"";

                            // Tổng cộng
                            int lastRow = tableRange.End.Row + 2;
                            ws.Cells[lastRow, 4].Value = "TỔNG CỘNG:";
                            ws.Cells[lastRow, 4].Style.Font.Bold = true;
                            ws.Cells[lastRow, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                            ws.Cells[lastRow, 5].Value = data.TongTien;
                            ws.Cells[lastRow, 5].Style.Numberformat.Format = "#,##0 \"VNĐ\"";
                            ws.Cells[lastRow, 5].Style.Font.Bold = true;

                            ws.Cells.AutoFitColumns();
                            package.Save();
                            MessageBox.Show("Xuất file Excel thành công!", "Thông báo");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu file: " + ex.Message, "Lỗi");
                    }
                }
            }
        }

        private PhieuNhapReportData LayDuLieuBaoCaoPN(string maPN)
        {
            var data = new PhieuNhapReportData { MaPN = maPN };
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                    string sqlHeader = @"
                SELECT pn.NgayNhap, pn.PTTT, pn.GhiChu, 
                       nv.TenNV, ncc.TenNCC, ncc.DiaChi, ncc.SoDT
                FROM PhieuNhap pn
                LEFT JOIN NhanVien nv ON pn.MaNV = nv.MaNV
                LEFT JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                WHERE pn.MaPN = @MaPN";

                    SqlCommand cmdHeader = new SqlCommand(sqlHeader, conn);
                    cmdHeader.Parameters.AddWithValue("@MaPN", maPN);
                    using (SqlDataReader reader = cmdHeader.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Không tìm thấy phiếu nhập này.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return null;
                        }
                        data.NgayNhap = Convert.ToDateTime(reader["NgayNhap"]).ToString("dd/MM/yyyy");
                        data.PTTT = reader["PTTT"]?.ToString();
                        data.GhiChu = reader["GhiChu"]?.ToString();
                        data.TenNhanVien = reader["TenNV"]?.ToString() ?? "N/A";
                        data.TenNhaCungCap = reader["TenNCC"]?.ToString() ?? "N/A";
                        data.DiaChiNCC = reader["DiaChi"]?.ToString();
                        data.DienThoaiNCC = reader["SoDT"]?.ToString(); // Giả sử tên cột là DienThoai
                    }

                    string sqlDetails = @"
                SELECT ct.MaSP, sp.TenSP, ct.SoLuong, ct.DonGia, (ct.SoLuong * ct.DonGia) AS ThanhTien
                FROM CTPhieuNhap ct
                JOIN SanPham sp ON ct.MaSP = sp.MaSP
                WHERE ct.MaPN = @MaPN";
                    SqlDataAdapter daDetails = new SqlDataAdapter(sqlDetails, conn);
                    daDetails.SelectCommand.Parameters.AddWithValue("@MaPN", maPN);
                    daDetails.Fill(data.ChiTietPhieuNhap);

                    // ✅ SỬA LỖI TẠI ĐÂY:
                    // Đọc dữ liệu từ cột 'ThanhTien' dưới dạng double, sau đó ép kiểu sang decimal để tính tổng.
                    data.TongTien = data.ChiTietPhieuNhap.AsEnumerable()
                                       .Sum(row => (decimal)(row.Field<double?>("ThanhTien") ?? 0.0));
                }
                return data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPN.Text))
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để in!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo một đối tượng tài liệu để in
            PrintDocument pd = new PrintDocument();

            // Gán hàm vẽ (PhieuNhap_PrintPage) cho sự kiện PrintPage của tài liệu
            pd.PrintPage += Pd_PrintPage_PrintPage;

            // Tạo và hiển thị cửa sổ xem trước khi in
            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = pd;
            ((Form)previewDialog).WindowState = FormWindowState.Maximized; // Phóng to cửa sổ xem trước
            previewDialog.ShowDialog();

        }



        private void btnKhongLoc_Click(object sender, EventArgs e)
        {
            dtpTimNgay.Format = DateTimePickerFormat.Custom;
            dtpTimNgay.CustomFormat = " ";

            LoadPhieuNhap();
        }






        private void button2_Click(object sender, EventArgs e)
        {
            SelectRow(0);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SelectRow(currentRowIndex - 1);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SelectRow(currentRowIndex + 1);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SelectRow(dgvPhieuNhap.Rows.Count - 1);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Thoát_Click(object sender, EventArgs e)
        {

            this.Parent.Controls.Remove(this);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPN.Text))
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để thêm chi tiết.", "Cảnh báo");
                return;
            }

            // Truyền mã phiếu nhập đang chọn vào form thêm
            var frm = new FormThemCTPN(txtMaPN.Text);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Tải lại chi tiết của phiếu nhập hiện tại
                LoadChiTietPhieuNhapTheoMaPN(txtMaPN.Text);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {

            if (dgvChiTietPN.CurrentRow != null && !dgvChiTietPN.CurrentRow.IsNewRow)
            {
                FormSuaCTPN form = new FormSuaCTPN(dgvChiTietPN.CurrentRow);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Tải lại chi tiết của phiếu nhập hiện tại
                    LoadChiTietPhieuNhapTheoMaPN(txtMaPN.Text);
                }
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string maPN = txtMaPN.Text.Trim();
            if (string.IsNullOrEmpty(maPN))
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để tính tổng!", "Cảnh báo");
                return;
            }

            PhieuNhapReportData data = LayDuLieuBaoCaoPN(maPN);
            if (data == null) return;

            MessageBox.Show($"Tổng tiền cho Phiếu Nhập {data.MaPN} là: {data.TongTien:N0} VNĐ",
                            "Tổng Tiền Phiếu Nhập", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (dgvChiTietPN.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xoá.");
                return;
            }
            DataGridViewRow row = dgvChiTietPN.SelectedRows[0];
            var formXoa = new FormXoaCTPN(row);
            if (formXoa.ShowDialog() == DialogResult.OK)
            {
                // Tải lại chi tiết của phiếu nhập hiện tại
                LoadChiTietPhieuNhapTheoMaPN(txtMaPN.Text);
            }

        }

        private void dgvPhieuNhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Pd_PrintPage_PrintPage(object sender, PrintPageEventArgs e)
        {
            PhieuNhapReportData data = LayDuLieuBaoCaoPN(txtMaPN.Text);
            if (data == null) return;

            Graphics g = e.Graphics;
            Font fontHeader = new Font("Arial", 16, FontStyle.Bold);
            Font fontSubHeader = new Font("Arial", 12, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 10);
            Font fontTable = new Font("Consolas", 9);
            SolidBrush brush = new SolidBrush(Color.Black);

            StringFormat canGiua = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat canPhai = new StringFormat { Alignment = StringAlignment.Far };

            float y = 30;
            float xLeft = 50;
            float pageWidth = e.PageBounds.Width - (xLeft * 2);

            try
            {
                g.DrawString("BÁCH HÓA XANH", new Font("Arial", 18, FontStyle.Bold), brush, new RectangleF(xLeft, y, pageWidth, 40), canGiua); y += 30;
                g.DrawString("Địa chỉ: 123 Đường Trần Hưng Đạo, TP. Nam Định", new Font("Arial", 9, FontStyle.Italic), brush, new RectangleF(xLeft, y, pageWidth, 20), canGiua); y += 40;

                g.DrawString("PHIẾU NHẬP KHO", fontHeader, brush, new RectangleF(xLeft, y, pageWidth, 30), canGiua); y += 40;

                g.DrawString($"Mã Phiếu: {data.MaPN}", fontNormal, brush, xLeft, y);
                g.DrawString($"Ngày Nhập: {data.NgayNhap}", fontNormal, brush, new RectangleF(xLeft, y, pageWidth, 25), canPhai); y += 25;
                g.DrawString($"Nhà Cung Cấp: {data.TenNhaCungCap}", fontNormal, brush, xLeft, y); y += 25;
                g.DrawString($"Người Lập Phiếu: {data.TenNhanVien}", fontNormal, brush, xLeft, y); y += 35;

                g.DrawLine(Pens.Black, xLeft, y, xLeft + pageWidth, y); y += 10;

                // Table Header
                float colTenSP = xLeft, colSL = xLeft + 350, colDonGia = xLeft + 450, colThanhTien = xLeft + 600;
                g.DrawString("Tên Sản Phẩm", fontSubHeader, brush, colTenSP, y);
                g.DrawString("Số Lượng", fontSubHeader, brush, colSL, y);
                g.DrawString("Đơn Giá", fontSubHeader, brush, new RectangleF(colDonGia - 50, y, 100, 20), canPhai);
                g.DrawString("Thành Tiền", fontSubHeader, brush, new RectangleF(colThanhTien - 50, y, 100, 20), canPhai); y += 25;
                g.DrawLine(Pens.Black, xLeft, y, xLeft + pageWidth, y); y += 10;

                // Table Rows
                foreach (DataRow row in data.ChiTietPhieuNhap.Rows)
                {
                    g.DrawString(row["TenSP"].ToString(), fontTable, brush, new RectangleF(colTenSP, y, 340, 40));
                    g.DrawString(Convert.ToInt32(row["SoLuong"]).ToString(), fontTable, brush, colSL, y);
                    g.DrawString(Convert.ToDecimal(row["DonGia"]).ToString("N0"), fontTable, brush, new RectangleF(colDonGia - 50, y, 100, 20), canPhai);
                    g.DrawString(Convert.ToDecimal(row["ThanhTien"]).ToString("N0"), fontTable, brush, new RectangleF(colThanhTien - 50, y, 100, 20), canPhai);
                    y += 25;
                }

                // Summary
                y += 10;
                g.DrawLine(Pens.Black, xLeft + 400, y, xLeft + pageWidth, y); y += 10;
                g.DrawString("TỔNG CỘNG:", fontSubHeader, brush, xLeft + 400, y);
                g.DrawString($"{data.TongTien:N0} VNĐ", fontSubHeader, brush, new RectangleF(xLeft, y, pageWidth, 30), canPhai); y += 50;

                // Signatures
                g.DrawString("Người Lập Phiếu", fontNormal, brush, new RectangleF(xLeft, y, 200, 30), canGiua);
                g.DrawString("Thủ Kho", fontNormal, brush, new RectangleF(xLeft + 250, y, 200, 30), canGiua);
                g.DrawString("Kế Toán", fontNormal, brush, new RectangleF(xLeft + 500, y, 200, 30), canGiua);
            }
            finally
            {
                // Clean up resources
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maPN = txtTimMaPN.Text.Trim();
            DateTime ngayNhap = dtpTimNgay.Value;

            // 2. Xây dựng câu lệnh SQL động
            StringBuilder queryBuilder = new StringBuilder("SELECT * FROM PhieuNhap WHERE 1=1");

            if (!string.IsNullOrEmpty(maPN))
            {
                queryBuilder.Append(" AND MaPN LIKE @MaPN");
            }

            if (dtpTimNgay.Checked)
            {
                queryBuilder.Append(" AND CAST(NgayNhap AS DATE) = @NgayNhap");
            }

            // 3. Thực thi câu lệnh và cập nhật DataGridView
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(queryBuilder.ToString(), conn))
                    {
                        // Thêm các tham số một cách an toàn
                        if (!string.IsNullOrEmpty(maPN))
                        {
                            cmd.Parameters.AddWithValue("@MaPN", "%" + maPN + "%");
                        }
                        if (dtpTimNgay.Checked)
                        {
                            cmd.Parameters.AddWithValue("@NgayNhap", ngayNhap.Date);
                        }

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvPhieuNhap.DataSource = dt;
                    }
                }

                // 4. Cập nhật lại giao diện sau khi lọc
                if (dgvPhieuNhap.Rows.Count > 0 && dgvPhieuNhap.Rows[0].Cells[0].Value != null)
                {
                    SelectRow(0); // Tự động chọn dòng đầu tiên
                }
                else
                {
                    // Nếu không có kết quả, xóa trắng các ô thông tin
                    txtMaPN.Clear();
                    txtPTTT.Clear();
                    txtGhiChu.Clear();
                    cboMaNV.SelectedIndex = 0;
                    cboMaNCC.SelectedIndex = 0;
                    dgvChiTietPN.DataSource = null;
                    UpdatePageInfo();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
