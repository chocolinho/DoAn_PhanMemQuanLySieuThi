using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    public partial class ucPhieuXuat : UserControl
    {
        public ucPhieuXuat()
        {
            InitializeComponent();
            LoadNhanVien(); // Tải lại danh sách nhân viên mỗi khi chọn phiếu xuất
            LoadPhieuXuat();
            if (dgvPhieuXuat.Rows.Count > 0)
            {
                dgvPhieuXuat.ClearSelection();
                dgvPhieuXuat.Rows[0].Selected = true;
                dgvPhieuXuat_CellClick(dgvPhieuXuat, new DataGridViewCellEventArgs(0, 0)); // giả lập click dòng đầu
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        private void LoadPhieuXuat()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT MaPX, NgayXuat, GhiChu, MaNV, NoiNhanHang FROM PhieuXuat";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPhieuXuat.DataSource = dt;
            }
        }

        private void LoadChiTietPhieuXuat()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT MaPX, MaSP, SoLuong, DonGia FROM CTPhieuXuat";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChiTietPX.DataSource = dt;
            }
        }

        private void dgvPhieuXuat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // --- BƯỚC 1: Kiểm tra dữ liệu đầu vào ---
            string maPX = txtMaPX.Text.Trim();
            if (string.IsNullOrEmpty(maPX))
            {
                MessageBox.Show("Vui lòng nhập Mã phiếu xuất.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaPX.Focus();
                return;
            }
            if (cboMaNV.SelectedValue == null || string.IsNullOrEmpty(cboMaNV.SelectedValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- BƯỚC 2: Kiểm tra mã phiếu xuất đã tồn tại chưa ---
            if (PhieuXuatDaTonTai(maPX))
            {
                MessageBox.Show("Mã phiếu xuất này đã tồn tại. Vui lòng nhập mã khác.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- BƯỚC 3: Thêm vào CSDL ---
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO PhieuXuat (MaPX, NgayXuat, GhiChu, MaNV, NoiNhanHang) VALUES (@MaPX, @NgayXuat, @GhiChu, @MaNV, @NoiNhanHang)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaPX", maPX);
                    cmd.Parameters.AddWithValue("@NgayXuat", dtpNgayXuat.Value);
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.SelectedValue);
                    cmd.Parameters.AddWithValue("@NoiNhanHang", txtNoiNhanHang.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Thêm phiếu xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieuXuat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phiếu xuất: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool PhieuXuatDaTonTai(string maPX)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM PhieuXuat WHERE MaPX = @MaPX";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPX", maPX);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            // --- Kiểm tra dữ liệu đầu vào ---
            string maPX = txtMaPX.Text.Trim();
            if (string.IsNullOrEmpty(maPX))
            {
                MessageBox.Show("Vui lòng chọn một phiếu xuất để sửa.", "Chưa chọn phiếu xuất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboMaNV.SelectedValue == null || string.IsNullOrEmpty(cboMaNV.SelectedValue.ToString()))
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- Cập nhật vào CSDL ---
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE PhieuXuat SET NgayXuat=@NgayXuat, GhiChu=@GhiChu, MaNV=@MaNV, NoiNhanHang=@NoiNhanHang WHERE MaPX=@MaPX";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaPX", maPX);
                    cmd.Parameters.AddWithValue("@NgayXuat", dtpNgayXuat.Value);
                    cmd.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());
                    cmd.Parameters.AddWithValue("@MaNV", cboMaNV.SelectedValue);
                    cmd.Parameters.AddWithValue("@NoiNhanHang", txtNoiNhanHang.Text.Trim());
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật phiếu xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy phiếu xuất để cập nhật. Có thể đã bị xóa.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LoadPhieuXuat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật phiếu xuất: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            string maPX = txtMaPX.Text.Trim();
            if (string.IsNullOrEmpty(maPX))
            {
                MessageBox.Show("Vui lòng chọn một phiếu xuất để xóa.", "Chưa chọn phiếu xuất", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa phiếu xuất '{maPX}' không?\nHành động này sẽ hoàn trả lại số lượng sản phẩm vào kho.",
                                                 "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    // Bắt đầu một giao dịch để đảm bảo an toàn dữ liệu
                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        // BƯỚC 1: Lấy danh sách chi tiết sản phẩm sẽ bị xóa để biết số lượng cần hoàn trả
                        string sqlGetDetails = "SELECT MaSP, SoLuongXuat FROM CTPhieuXuat WHERE MaPX = @MaPX";
                        SqlDataAdapter da = new SqlDataAdapter(sqlGetDetails, conn);
                        da.SelectCommand.Parameters.AddWithValue("@MaPX", maPX);
                        da.SelectCommand.Transaction = tran; // Quan trọng: Gán transaction cho command
                        DataTable dtDetails = new DataTable();
                        da.Fill(dtDetails);

                        // BƯỚC 2: Lặp qua danh sách và CỘNG TRẢ lại số lượng tồn kho
                        foreach (DataRow row in dtDetails.Rows)
                        {
                            string maSP = row["MaSP"].ToString();
                            int soLuongXuat = Convert.ToInt32(row["SoLuongXuat"]);

                            string sqlUpdateStock = "UPDATE SanPham SET SLTon = ISNULL(SLTon, 0) + @SoLuongXuat WHERE MaSP = @MaSP";
                            SqlCommand cmdUpdate = new SqlCommand(sqlUpdateStock, conn, tran);
                            cmdUpdate.Parameters.AddWithValue("@SoLuongXuat", soLuongXuat);
                            cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                            cmdUpdate.ExecuteNonQuery();
                        }

                        // BƯỚC 3: Xóa các dòng chi tiết trong CTPhieuXuat
                        string sqlDeleteDetails = "DELETE FROM CTPhieuXuat WHERE MaPX=@MaPX";
                        SqlCommand cmdDetails = new SqlCommand(sqlDeleteDetails, conn, tran);
                        cmdDetails.Parameters.AddWithValue("@MaPX", maPX);
                        cmdDetails.ExecuteNonQuery();

                        // BƯỚC 4: Xóa phiếu xuất trong PhieuXuat
                        string sqlDeleteHeader = "DELETE FROM PhieuXuat WHERE MaPX=@MaPX";
                        SqlCommand cmdHeader = new SqlCommand(sqlDeleteHeader, conn, tran);
                        cmdHeader.Parameters.AddWithValue("@MaPX", maPX);
                        int rowsAffected = cmdHeader.ExecuteNonQuery();

                        // BƯỚC 5: Nếu mọi thứ thành công, xác nhận giao dịch
                        tran.Commit();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa phiếu xuất và cập nhật lại tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy phiếu xuất để xóa.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }

                        LoadPhieuXuat(); // Tải lại danh sách
                    }
                    catch (Exception ex)
                    {
                        // Nếu có bất kỳ lỗi nào, hoàn tác lại toàn bộ giao dịch
                        tran.Rollback();
                        MessageBox.Show("Lỗi khi xóa phiếu xuất: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            } 
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPX.Text))
            {
                MessageBox.Show("Vui lòng chọn mã phiếu xuất!", "Thông báo");
                return;
            }

            decimal tongTien = 0;
            string chiTiet = "";

            foreach (DataGridViewRow row in dgvChiTietPX.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["MaPX"].Value.ToString() == txtMaPX.Text)
                {
                    int sl = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    decimal dg = Convert.ToDecimal(row.Cells["DonGia"].Value);
                    decimal thanhTien = sl * dg;
                    tongTien += thanhTien;

                    chiTiet += $"- {row.Cells["MaSP"].Value}: SL={sl}, ĐG={dg}, Thành Tiền={thanhTien:N0}\n";
                }
            }

            MessageBox.Show($"CHI TIẾT TỔNG TIỀN cho Phiếu Xuất {txtMaPX.Text}:\n\n{chiTiet}\nTỔNG: {tongTien:N0} VNĐ",
                "Tổng Tiền", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMaPX.Clear();
            txtGhiChu.Clear();
            txtNoiNhanHang.Clear();
            cboMaNV.SelectedIndex = 0;
            dtpNgayXuat.Value = DateTime.Now;
            LoadPhieuXuat();
            LoadChiTietPhieuXuat();
        }
        int currentRowIndex = 0;

        private void FillPhieuXuatFieldsFromRow(int rowIndex)
        {
            DataGridViewRow row = dgvPhieuXuat.Rows[rowIndex];
            txtMaPX.Text = row.Cells["MaPX"].Value.ToString();
            dtpNgayXuat.Value = Convert.ToDateTime(row.Cells["NgayXuat"].Value);
            txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
            cboMaNV.SelectedValue = row.Cells["MaNV"].Value.ToString();
            txtNoiNhanHang.Text = row.Cells["NoiNhanHang"].Value.ToString();
        }

        private void LoadChiTietPhieuXuatTheoMaPX(string maPX)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT MaPX, MaSP, SoLuong, DonGia FROM CTPhieuXuat WHERE MaPX = @MaPX";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPX", maPX);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChiTietPX.DataSource = dt;
            }
        }

        private void dgvPhieuXuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvPhieuXuat.Rows.Count)
            {

                FillPhieuXuatFieldsFromRow(e.RowIndex);
                currentRowIndex = e.RowIndex;
                UpdatePageInfo();
                LoadChiTietPhieuXuatTheoMaPX(txtMaPX.Text);

            }
        }

        private void LoadNhanVien()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT MaNV FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboMaNV.DataSource = dt;
                cboMaNV.DisplayMember = "MaNV";  // Hiển thị MaNV trong ComboBox
                cboMaNV.ValueMember = "MaNV";    // Giá trị cũng là MaNV
            }
        }

        private void UpdatePageInfo()
        {
            int total = dgvPhieuXuat.Rows.Count;
            if (total == 0)
            {
                txtPageInfo.Text = "0 / 0";
                return;
            }


            txtPageInfo.Text = (currentRowIndex + 1).ToString() + " / " + total.ToString();
        }

        private void SelectRow(int rowIndex)
        {
            int total = dgvPhieuXuat.Rows.Count;
            if (total == 0) return;

            if (rowIndex < 0) rowIndex = 0;
            if (rowIndex >= total) rowIndex = total - 1;

            dgvPhieuXuat.ClearSelection();
            dgvPhieuXuat.Rows[rowIndex].Selected = true;
            dgvPhieuXuat.CurrentCell = dgvPhieuXuat.Rows[rowIndex].Cells[0];

            currentRowIndex = rowIndex;
            FillPhieuXuatFieldsFromRow(rowIndex);
            UpdatePageInfo();
        }

        private void FillPhieuXuatFeildsFormRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvPhieuXuat.Rows.Count) return;
            DataGridViewRow row = dgvPhieuXuat.Rows[rowIndex];
            txtMaPX.Text = row.Cells["MaPX"].Value.ToString();
            dtpNgayXuat.Value = Convert.ToDateTime(row.Cells["NgayXuat"].Value);
            txtGhiChu.Text = row.Cells["GhiChu"].Value.ToString();
            cboMaNV.SelectedValue = row.Cells["MaNV"].Value.ToString();
            txtNoiNhanHang.Text = row.Cells["NoiNhanHang"].Value.ToString();
        }

        private void ucPhieuXuat_Load(object sender, EventArgs e)
        {
            dgvChiTietPX.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietPX.MultiSelect = false;

            dgvPhieuXuat.BackgroundColor = Color.Honeydew;
            dgvPhieuXuat.RowsDefaultCellStyle.BackColor = Color.White;
            dgvPhieuXuat.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvPhieuXuat.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvPhieuXuat.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvPhieuXuat.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dgvPhieuXuat.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dgvPhieuXuat.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dgvPhieuXuat.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhieuXuat.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPhieuXuat.EnableHeadersVisualStyles = false;
            dgvPhieuXuat.GridColor = Color.DarkSeaGreen;
            dgvPhieuXuat.DefaultCellStyle.Font = new Font("Segoe UI", 10);



            dgvChiTietPX.BackgroundColor = Color.Honeydew;
            dgvChiTietPX.RowsDefaultCellStyle.BackColor = Color.White;
            dgvChiTietPX.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvChiTietPX.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvChiTietPX.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvChiTietPX.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dgvChiTietPX.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dgvChiTietPX.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dgvChiTietPX.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTietPX.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvChiTietPX.EnableHeadersVisualStyles = false;
            dgvChiTietPX.GridColor = Color.DarkSeaGreen;
            dgvChiTietPX.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {


            string maPX = txtTimMaPX.Text.Trim();
            DateTime ngayXuat = dtpNgayXuat.Value.Date;

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM PhieuXuat WHERE 1=1";

                if (!string.IsNullOrEmpty(maPX))
                {
                    query += " AND MaPX LIKE @MaPX";
                }

                if (dtpNgayXuat.Checked)
                {
                    query += " AND CAST(NgayXuat AS DATE) = @NgayXuat";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(maPX))
                        cmd.Parameters.AddWithValue("@MaPX", "%" + maPX + "%");

                    if (dtpNgayXuat.Checked)
                        cmd.Parameters.AddWithValue("@NgayXuat", ngayXuat);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPhieuXuat.DataSource = dt;
                }
            }

            // Nếu có kết quả thì tự động chọn dòng đầu và load chi tiết
            if (dgvPhieuXuat.Rows.Count > 0 && dgvPhieuXuat.Rows[0].Cells[0].Value != null)
            {
                dgvPhieuXuat.ClearSelection();
                dgvPhieuXuat.Rows[0].Selected = true;
                string maPX_selected = dgvPhieuXuat.Rows[0].Cells[0].Value.ToString();
                LoadChiTietPhieuXuatTheoMaPX(maPX_selected);
            }
            else
            {
                dgvChiTietPX.DataSource = null;
            }
        }

        private void btnKhongLoc_Click(object sender, EventArgs e)
        {
            txtTimMaPX.Clear();
            dtpNgayXuat.Value = DateTime.Now;
            dtpNgayXuat.Checked = false;

            LoadPhieuXuat();

            if (dgvPhieuXuat.Rows.Count > 0 && dgvPhieuXuat.Rows[0].Cells[0].Value != null)
            {
                dgvPhieuXuat.ClearSelection();
                dgvPhieuXuat.Rows[0].Selected = true;
                string maPX_selected = dgvPhieuXuat.Rows[0].Cells[0].Value.ToString();
                LoadChiTietPhieuXuatTheoMaPX(maPX_selected);
            }
            else
            {
                dgvChiTietPX.DataSource = null;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string maPX = txtMaPX.Text.Trim();
            if (string.IsNullOrEmpty(maPX))
            {
                MessageBox.Show("Vui lòng chọn một phiếu xuất để tạo file Excel!", "Cảnh báo");
                return;
            }

            // 1. Gọi hàm lấy dữ liệu tập trung
            PhieuXuatReportData data = LayDuLieuBaoCaoPX(maPX);
            if (data == null) return;

            string ngayXuat = dtpNgayXuat.Value.ToString("ddMMyy");
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = $"PhieuXuat_{maPX}_{ngayXuat}.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                        using (var package = new ExcelPackage(new FileInfo(sfd.FileName)))
                        {
                            // 2. Tạo một trang tính duy nhất
                            var ws = package.Workbook.Worksheets.Add("PhieuXuatKho");

                            // --- Bắt đầu định dạng file Excel ---

                            // Header cửa hàng và tiêu đề phiếu
                            ws.Cells["A1:E1"].Merge = true;
                            ws.Cells["A1"].Value = "BÁCH HÓA XANH";
                            ws.Cells["A1"].Style.Font.Size = 18;
                            ws.Cells["A1"].Style.Font.Bold = true;
                            ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            ws.Cells["A2:E2"].Merge = true;
                            ws.Cells["A2"].Value = "Địa chỉ: 123 Đường Trần Hưng Đạo, TP. Nam Định";
                            ws.Cells["A2"].Style.Font.Italic = true;
                            ws.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            ws.Cells["A4:E4"].Merge = true;
                            ws.Cells["A4"].Value = "PHIẾU XUẤT KHO";
                            ws.Cells["A4"].Style.Font.Size = 16;
                            ws.Cells["A4"].Style.Font.Bold = true;
                            ws.Cells["A4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            // Thông tin chung của phiếu
                            ws.Cells["A6"].Value = "Mã Phiếu Xuất:";
                            ws.Cells["B6"].Value = data.MaPX;
                            ws.Cells["A7"].Value = "Nơi Nhận Hàng:";
                            ws.Cells["B7"].Value = data.NoiNhanHang;

                            ws.Cells["D6"].Value = "Ngày Xuất:";
                            ws.Cells["E6"].Value = data.NgayXuat;
                            ws.Cells["D7"].Value = "Người Lập Phiếu:";
                            ws.Cells["E7"].Value = data.TenNhanVien;

                            // Bảng chi tiết sản phẩm
                            ws.Cells["A9"].Value = "STT";
                            ws.Cells["B9"].Value = "Mã Sản Phẩm";
                            ws.Cells["C9"].Value = "Tên Sản Phẩm";
                            ws.Cells["D9"].Value = "Số Lượng";
                            ws.Cells["A9:D9"].Style.Font.Bold = true;

                            int rowIndex = 10;
                            int stt = 1;
                            foreach (DataRow row in data.ChiTietPhieuXuat.Rows)
                            {
                                ws.Cells[rowIndex, 1].Value = stt++;
                                ws.Cells[rowIndex, 2].Value = row["MaSP"];
                                ws.Cells[rowIndex, 3].Value = row["TenSP"];
                                ws.Cells[rowIndex, 4].Value = row["Số Lượng"];
                                rowIndex++;
                            }

                            // Kẻ bảng và định dạng
                            var tableRange = ws.Cells[9, 1, rowIndex - 1, 4];
                            tableRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                            tableRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                            tableRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                            tableRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                            ws.Column(4).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            // Phần tổng kết và ký tên
                            int lastRow = rowIndex + 1;
                            ws.Cells[lastRow, 3].Value = "Tổng số lượng:";
                            ws.Cells[lastRow, 3].Style.Font.Bold = true;
                            ws.Cells[lastRow, 4].Value = data.TongSoLuong;
                            ws.Cells[lastRow, 4].Style.Font.Bold = true;

                            lastRow += 3;
                            ws.Cells[lastRow, 1].Value = "Người lập phiếu";
                            ws.Cells[lastRow, 3].Value = "Thủ kho";
                            ws.Cells[lastRow, 4].Value = "Người nhận hàng";
                            ws.Cells[lastRow, 1, lastRow, 4].Style.Font.Bold = true;
                            ws.Cells[lastRow, 1, lastRow, 4].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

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

        private void button7_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtMaPX.Text))
            {
                MessageBox.Show("Vui lòng chọn một phiếu xuất để in!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += PhieuXuat_PrintPage; // Gán hàm vẽ

            PrintPreviewDialog previewDialog = new PrintPreviewDialog
            {
                Document = pd,
                WindowState = FormWindowState.Maximized
            };
            previewDialog.ShowDialog();
        }
        public class PhieuXuatReportData
        {
            public string MaPX { get; set; }
            public string NgayXuat { get; set; }
            public string GhiChu { get; set; }
            public string TenNhanVien { get; set; }
            public string NoiNhanHang { get; set; }
            public int TongSoLuong { get; set; }
            public DataTable ChiTietPhieuXuat { get; set; } = new DataTable();
        }


        private PhieuXuatReportData LayDuLieuBaoCaoPX(string maPX)
        {
            var data = new PhieuXuatReportData { MaPX = maPX };
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                    // Lấy thông tin chung của phiếu xuất và tên nhân viên
                    string sqlHeader = @"
                SELECT px.NgayXuat, px.GhiChu, px.NoiNhanHang, nv.TenNV 
                FROM PhieuXuat px
                LEFT JOIN NhanVien nv ON px.MaNV = nv.MaNV
                WHERE px.MaPX = @MaPX";

                    SqlCommand cmdHeader = new SqlCommand(sqlHeader, conn);
                    cmdHeader.Parameters.AddWithValue("@MaPX", maPX);
                    using (SqlDataReader reader = cmdHeader.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Không tìm thấy phiếu xuất này.", "Lỗi");
                            return null;
                        }
                        data.NgayXuat = Convert.ToDateTime(reader["NgayXuat"]).ToString("dd/MM/yyyy");
                        data.GhiChu = reader["GhiChu"]?.ToString();
                        data.NoiNhanHang = reader["NoiNhanHang"]?.ToString();
                        data.TenNhanVien = reader["TenNV"]?.ToString() ?? "N/A";
                    }

                    // Lấy chi tiết các sản phẩm trong phiếu xuất
                    string sqlDetails = @"
                SELECT ct.MaSP, sp.TenSP, ct.SoLuong AS 'Số Lượng'
                FROM CTPhieuXuat ct
                JOIN SanPham sp ON ct.MaSP = sp.MaSP
                WHERE ct.MaPX = @MaPX";
                    SqlDataAdapter daDetails = new SqlDataAdapter(sqlDetails, conn);
                    daDetails.SelectCommand.Parameters.AddWithValue("@MaPX", maPX);
                    daDetails.Fill(data.ChiTietPhieuXuat);

                    // Tính tổng số lượng
                    data.TongSoLuong = data.ChiTietPhieuXuat.AsEnumerable().Sum(row => row.Field<int?>("Số Lượng") ?? 0);
                }
                return data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu báo cáo: " + ex.Message, "Lỗi");
                return null;
            }
        }
        private void PhieuXuat_PrintPage(object sender, PrintPageEventArgs e)
        {
            // 1. Lấy dữ liệu bằng hàm dùng chung
            PhieuXuatReportData data = LayDuLieuBaoCaoPX(txtMaPX.Text);
            if (data == null) return;

            // 2. Chuẩn bị các đối tượng để vẽ
            Graphics g = e.Graphics;
            Font fontTieuDe = new Font("Arial", 18, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 14, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 11);
            Font fontTable = new Font("Consolas", 10);
            SolidBrush brush = new SolidBrush(Color.Black);
            StringFormat canGiua = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat canPhai = new StringFormat { Alignment = StringAlignment.Far };

            float y = 40;
            float xLeft = 50;
            float pageWidth = e.PageBounds.Width - (xLeft * 2);

            try
            {
                // --- 3. Bắt đầu vẽ ---

                // Header cửa hàng và tiêu đề phiếu
                g.DrawString("BÁCH HÓA XANH", fontTieuDe, brush, new RectangleF(xLeft, y, pageWidth, 40), canGiua); y += 30;
                g.DrawString("Địa chỉ: 123 Đường Trần Hưng Đạo, TP. Nam Định", new Font("Arial", 9, FontStyle.Italic), brush, new RectangleF(xLeft, y, pageWidth, 20), canGiua); y += 40;
                g.DrawString("PHIẾU XUẤT KHO", fontHeader, brush, new RectangleF(xLeft, y, pageWidth, 30), canGiua); y += 40;

                // Thông tin chung của phiếu
                g.DrawString($"Mã Phiếu: {data.MaPX}", fontNormal, brush, xLeft, y);
                g.DrawString($"Ngày Xuất: {data.NgayXuat}", fontNormal, brush, new RectangleF(xLeft, y, pageWidth, 25), canPhai); y += 25;
                g.DrawString($"Nơi Nhận Hàng: {data.NoiNhanHang}", fontNormal, brush, xLeft, y); y += 25;
                g.DrawString($"Người Lập Phiếu: {data.TenNhanVien}", fontNormal, brush, xLeft, y); y += 35;

                g.DrawLine(Pens.Black, xLeft, y, xLeft + pageWidth, y); y += 10;

                // Tiêu đề bảng chi tiết
                float colSTT = xLeft, colMaSP = xLeft + 50, colTenSP = xLeft + 150, colSoLuong = xLeft + 650;
                g.DrawString("STT", fontNormal, brush, colSTT, y);
                g.DrawString("Mã SP", fontNormal, brush, colMaSP, y);
                g.DrawString("Tên Sản Phẩm", fontNormal, brush, colTenSP, y);
                g.DrawString("Số Lượng", fontNormal, brush, new RectangleF(colSoLuong - 50, y, 100, 25), canPhai); y += 25;
                g.DrawLine(Pens.Black, xLeft, y, xLeft + pageWidth, y); y += 10;

                // Dữ liệu bảng chi tiết
                int stt = 1;
                foreach (DataRow row in data.ChiTietPhieuXuat.Rows)
                {
                    g.DrawString((stt++).ToString(), fontTable, brush, colSTT, y);
                    g.DrawString(row["MaSP"].ToString(), fontTable, brush, colMaSP, y);
                    g.DrawString(row["TenSP"].ToString(), fontTable, brush, new RectangleF(colTenSP, y, 450, 40)); // Cho phép tên SP xuống dòng
                    g.DrawString(row["Số Lượng"].ToString(), fontTable, brush, new RectangleF(colSoLuong - 50, y, 100, 25), canPhai);
                    y += 25;
                }

                // Phần tổng kết và ký tên
                y += 10;
                g.DrawLine(Pens.Black, xLeft + 500, y, xLeft + pageWidth, y); y += 10;
                g.DrawString("Tổng số lượng:", fontHeader, brush, xLeft + 500, y);
                g.DrawString(data.TongSoLuong.ToString(), fontHeader, brush, new RectangleF(xLeft, y, pageWidth, 30), canPhai); y += 60;

                g.DrawString("Người Lập Phiếu", fontNormal, brush, new RectangleF(xLeft, y, 200, 30), canGiua);
                g.DrawString("Thủ Kho", fontNormal, brush, new RectangleF(xLeft + 250, y, 200, 30), canGiua);
                g.DrawString("Người Nhận Hàng", fontNormal, brush, new RectangleF(xLeft + 500, y, 200, 30), canGiua);
            }
            finally
            {
                // Luôn giải phóng tài nguyên sau khi vẽ xong
                fontTieuDe.Dispose(); fontHeader.Dispose(); fontNormal.Dispose(); fontTable.Dispose();
                brush.Dispose(); canGiua.Dispose(); canPhai.Dispose();
            }
        }

        private void Thoát_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }

        private void btnThemCTPX_Click(object sender, EventArgs e)
        {
            var frm = new FormThemCTPX();
            frm.ShowDialog();
            LoadChiTietPhieuXuat();
        }

        private void btnSuaCTPX_Click(object sender, EventArgs e)
        {
            if (dgvChiTietPX.CurrentRow != null && !dgvChiTietPX.CurrentRow.IsNewRow)
            {
                FormSuaCTPX form = new FormSuaCTPX(dgvChiTietPX.CurrentRow);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadChiTietPhieuXuat(); // Refresh lại grid
                }
            }
        }

        private void btnXoaCTPX_Click(object sender, EventArgs e)
        {
            if (dgvChiTietPX.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xoá.");
                return;
            }

            DataGridViewRow row = dgvChiTietPX.SelectedRows[0];

            var formXoa = new FormXoaCTPX(row);
            if (formXoa.ShowDialog() == DialogResult.OK)
            {
                LoadChiTietPhieuXuat();
            }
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
            SelectRow(dgvPhieuXuat.Rows.Count - 1);
        }
    }
}


 
