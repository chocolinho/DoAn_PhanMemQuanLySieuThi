using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    public partial class ucNhanVien : UserControl
    {
        public ucNhanVien()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void LoadData()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();

                string query = "SELECT MaNV, TenNV, GioiTinh, NgaySinh, DiaChi, DienThoai, NgayVaoLam, QuyenHan FROM NhanVien";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvNhanVien.DataSource = dt;

                // Tùy chỉnh tiêu đề cột (nếu muốn)
                dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
                dgvNhanVien.Columns["TenNV"].HeaderText = "Tên NV";
                dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvNhanVien.Columns["DiaChi"].HeaderText = "Địa chỉ";
                dgvNhanVien.Columns["DienThoai"].HeaderText = "Điện thoại";
                dgvNhanVien.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
                dgvNhanVien.Columns["QuyenHan"].HeaderText = "Quyền hạn";
            }
        }


        private void ucNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.BackgroundColor = Color.Honeydew;
            dgvNhanVien.RowsDefaultCellStyle.BackColor = Color.White;
            dgvNhanVien.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvNhanVien.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvNhanVien.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dgvNhanVien.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.GridColor = Color.DarkSeaGreen;
            dgvNhanVien.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        }

        int currentRowIndex = 0;
        private void UpdatePageInfo()
        {
            int total = dgvNhanVien.Rows.Count;
            if (total == 0)
            {
                txtPageInfo.Text = "0 / 0";
                return;
            }


            txtPageInfo.Text = (currentRowIndex + 1).ToString() + " / " + total.ToString();
        }

        private void SelectRow(int rowIndex)
        {
            int total = dgvNhanVien.Rows.Count;
            if (total == 0) return;

            if (rowIndex < 0) rowIndex = 0;
            if (rowIndex >= total) rowIndex = total - 1;

            dgvNhanVien.ClearSelection();
            dgvNhanVien.Rows[rowIndex].Selected = true;
            dgvNhanVien.CurrentCell = dgvNhanVien.Rows[rowIndex].Cells[0];

            currentRowIndex = rowIndex;
            UpdatePageInfo();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtTenNV.Text = row.Cells["TenNV"].Value.ToString();
                cboGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value.ToString();
                dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
                cboQuyenHan.Text = row.Cells["QuyenHan"].Value.ToString();
            }


            currentRowIndex = e.RowIndex;

            UpdatePageInfo();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();

                string query = "SELECT MaNV, TenNV, GioiTinh, NgaySinh, DiaChi, DienThoai, NgayVaoLam, QuyenHan FROM NhanVien WHERE 1=1";
                List<SqlParameter> parameters = new List<SqlParameter>();

                // Lọc theo Mã NV
                if (!string.IsNullOrWhiteSpace(txtTimMaNV.Text))
                {
                    query += " AND MaNV LIKE @MaNV";
                    parameters.Add(new SqlParameter("@MaNV", "%" + txtTimMaNV.Text.Trim() + "%"));
                }

                // Lọc theo Tên NV
                if (!string.IsNullOrWhiteSpace(txtTimTenNV.Text))
                {
                    query += " AND TenNV LIKE @TenNV";
                    parameters.Add(new SqlParameter("@TenNV", "%" + txtTimTenNV.Text.Trim() + "%"));
                }

                // Lọc theo Giới tính (đã sửa lại để tránh lỗi và kiểm tra kỹ hơn)
                if (cboTimGioiTinh.SelectedItem != null && cboTimGioiTinh.SelectedItem.ToString() != "Tất cả")
                {
                    query += " AND GioiTinh = @GioiTinh";
                    parameters.Add(new SqlParameter("@GioiTinh", cboTimGioiTinh.SelectedItem.ToString()));
                }

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                foreach (var p in parameters)
                    da.SelectCommand.Parameters.Add(p);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvNhanVien.DataSource = dt;

                txtPageInfo.Text = $"1 / 1";
            }

        }


        private void btnKhongLoc_Click(object sender, EventArgs e)
        {
            txtTimMaNV.Clear();
            txtTimTenNV.Clear();
            cboTimGioiTinh.SelectedIndex = 0;

            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text) ||
     string.IsNullOrWhiteSpace(txtTenNV.Text) ||
     string.IsNullOrWhiteSpace(cboGioiTinh.Text) ||
     string.IsNullOrWhiteSpace(txtDiaChi.Text) ||
     string.IsNullOrWhiteSpace(txtDienThoai.Text) ||
     string.IsNullOrWhiteSpace(cboQuyenHan.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                    string insertQuery = "INSERT INTO NhanVien (MaNV, TenNV, GioiTinh, NgaySinh, DiaChi, DienThoai, NgayVaoLam, QuyenHan) " +
                                         "VALUES (@MaNV, @TenNV, @GioiTinh, @NgaySinh, @DiaChi, @DienThoai, @NgayVaoLam, @QuyenHan)";
                    SqlCommand cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text.Trim());
                    cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text.Trim());
                    cmd.Parameters.AddWithValue("@NgayVaoLam", dtpNgayVaoLam.Value);
                    cmd.Parameters.AddWithValue("@QuyenHan", cboQuyenHan.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
            catch (SqlException ex)
            {
                // Gợi ý: dùng log nội bộ hoặc ghi log file để kiểm tra lỗi thật
                MessageBox.Show("Có lỗi xảy ra khi lưu dữ liệu. Vui lòng kiểm tra lại thông tin nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi không xác định. Vui lòng thử lại sau!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để sửa.");
                return;
            }

            string maNV = txtMaNV.Text.Trim();

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string updateQuery = "UPDATE NhanVien SET TenNV=@TenNV, GioiTinh=@GioiTinh, NgaySinh=@NgaySinh, DiaChi=@DiaChi, DienThoai=@DienThoai, NgayVaoLam=@NgayVaoLam, QuyenHan=@QuyenHan WHERE MaNV=@MaNV";
                SqlCommand cmd = new SqlCommand(updateQuery, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                cmd.Parameters.AddWithValue("@GioiTinh", cboGioiTinh.Text);
                cmd.Parameters.AddWithValue("@NgaySinh", dtpNgaySinh.Value);
                cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text.Trim());
                cmd.Parameters.AddWithValue("@DienThoai", txtDienThoai.Text.Trim());
                cmd.Parameters.AddWithValue("@NgayVaoLam", dtpNgayVaoLam.Value);
                cmd.Parameters.AddWithValue("@QuyenHan", cboQuyenHan.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Cập nhật thông tin nhân viên thành công!");
                LoadData();
            }
        }

        private void Xoá_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xoá.");
                return;
            }

            string maNV = txtMaNV.Text.Trim();

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xoá nhân viên này không?", "Xác nhận xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string deleteQuery = "DELETE FROM NhanVien WHERE MaNV=@MaNV";
                    SqlCommand cmd = new SqlCommand(deleteQuery, conn);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xoá nhân viên thành công!");
                    LoadData();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            cboGioiTinh.SelectedIndex = -1;
            cboQuyenHan.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;
            dtpNgayVaoLam.Value = DateTime.Now;

            // Reset tìm kiếm nếu có
            txtTimMaNV.Clear();
            txtTimTenNV.Clear();
            cboTimGioiTinh.SelectedIndex = -1;
        }

        private void btnDau_Click(object sender, EventArgs e)
        {
            SelectRow(0);
            dgvNhanVien_CellClick(dgvNhanVien, new DataGridViewCellEventArgs(0, 0));
        }

        private void btnTruoc_Click(object sender, EventArgs e)
        {
            SelectRow(currentRowIndex - 1);
            dgvNhanVien_CellClick(dgvNhanVien, new DataGridViewCellEventArgs(0, currentRowIndex));
        }

        private void btnSau_Click(object sender, EventArgs e)
        {
            SelectRow(currentRowIndex + 1);
            dgvNhanVien_CellClick(dgvNhanVien, new DataGridViewCellEventArgs(0, currentRowIndex));
        }

        private void btnCuoi_Click(object sender, EventArgs e)
        {
            SelectRow(dgvNhanVien.Rows.Count - 1);
            dgvNhanVien_CellClick(dgvNhanVien, new DataGridViewCellEventArgs(0, currentRowIndex));
        }

        private void Thoát_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }
    }
}
