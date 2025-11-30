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
    public partial class ucNhaCungCap : UserControl
    {
        public ucNhaCungCap()
        {
            InitializeComponent();
            LoadData();
        }


        private void ucNhaCungCap_Load(object sender, EventArgs e)
        {
            dataGridView1.BackgroundColor = Color.Honeydew;
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.White;
            dataGridView1.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dataGridView1.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dataGridView1.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dataGridView1.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.DarkSeaGreen;
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT * FROM NhaCungCap";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO NhaCungCap VALUES (@MaNCC, @TenNCC, @DiaChi, @SoDT, @Email)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                    cmd.Parameters.AddWithValue("@TenNCC", txtTenNCC.Text);
                    cmd.Parameters.AddWithValue("@DiaChi", txtSoDT.Text);
                    cmd.Parameters.AddWithValue("@SoDT", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm thành công!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE NhaCungCap SET TenNCC=@TenNCC, DiaChi=@DiaChi, SoDT=@SoDT, Email=@Email WHERE MaNCC=@MaNCC";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                    cmd.Parameters.AddWithValue("@TenNCC", txtTenNCC.Text);
                    cmd.Parameters.AddWithValue("@DiaChi", txtSoDT.Text);
                    cmd.Parameters.AddWithValue("@SoDT", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thành công!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }

        }

        private void Xoá_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                   
                    string checkSanPham = "SELECT COUNT(*) FROM SanPham WHERE MaNCC = @MaNCC";
                    SqlCommand cmdCheckSP = new SqlCommand(checkSanPham, conn);
                    cmdCheckSP.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                    int countSP = (int)cmdCheckSP.ExecuteScalar();

                 
                    string checkPhieuNhap = "SELECT COUNT(*) FROM PhieuNhap WHERE MaNCC = @MaNCC";
                    SqlCommand cmdCheckPN = new SqlCommand(checkPhieuNhap, conn);
                    cmdCheckPN.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                    int countPN = (int)cmdCheckPN.ExecuteScalar();

                  
                    if (countSP > 0 || countPN > 0)
                    {
                        MessageBox.Show("Không thể xóa! Nhà cung cấp đã được sử dụng trong hệ thống (Sản phẩm hoặc Phiếu nhập).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    
                    string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMaNCC.Clear();
            txtTenNCC.Clear();
            txtSoDT.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            LoadData();
            txtMaNCC.Focus();
        }
        int currentRowIndex = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtMaNCC.Text = row.Cells["MaNCC"].Value?.ToString();
                txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString();
                txtSoDT.Text = row.Cells["DiaChi"].Value?.ToString();
                txtDiaChi.Text = row.Cells["SoDT"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
            }

            currentRowIndex = e.RowIndex;
            UpdatePageInfo();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = "SELECT MaNCC, TenNCC, DiaChi, SoDT, Email FROM NhaCungCap WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(txtTimMaNCC.Text))
                        sql += " AND MaNCC LIKE @MaNCC";

                    if (!string.IsNullOrWhiteSpace(txtTimTenNCC.Text))
                        sql += " AND TenNCC LIKE @TenNCC";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    if (!string.IsNullOrWhiteSpace(txtTimMaNCC.Text))
                        cmd.Parameters.AddWithValue("@MaNCC", "%" + txtTimMaNCC.Text.Trim() + "%");

                    if (!string.IsNullOrWhiteSpace(txtTimTenNCC.Text))
                        cmd.Parameters.AddWithValue("@TenNCC", "%" + txtTimTenNCC.Text.Trim() + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy nhà cung cấp phù hợp.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }
        }


        private void btnKhongLoc_Click(object sender, EventArgs e)
        {
            txtTimMaNCC.Clear();
            txtTimTenNCC.Clear();
            LoadData();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }




        private void UpdatePageInfo()
        {
            int total = dataGridView1.Rows.Count;
            if (total == 0)
            {
                txtPageInfo.Text = "0 / 0";
                return;
            }


            txtPageInfo.Text = (currentRowIndex + 1).ToString() + " / " + total.ToString();
        }

        private void SelectRow(int rowIndex)
        {
            int total = dataGridView1.Rows.Count;
            if (total == 0) return;

            if (rowIndex < 0) rowIndex = 0;
            if (rowIndex >= total) rowIndex = total - 1;

            dataGridView1.ClearSelection();
            dataGridView1.Rows[rowIndex].Selected = true;
            dataGridView1.CurrentCell = dataGridView1.Rows[rowIndex].Cells[0];

            currentRowIndex = rowIndex;
            UpdatePageInfo();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            SelectRow(0);
            dataGridView1_CellClick(dataGridView1, new DataGridViewCellEventArgs(0, 0));
        }

        private void Thoát_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }

        private void button3_Click(object sender, EventArgs e)
        {

            SelectRow(currentRowIndex - 1);
            dataGridView1_CellClick(dataGridView1, new DataGridViewCellEventArgs(0, currentRowIndex));
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SelectRow(currentRowIndex + 1);
            dataGridView1_CellClick(dataGridView1, new DataGridViewCellEventArgs(0, currentRowIndex));
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SelectRow(dataGridView1.Rows.Count - 1);
            dataGridView1_CellClick(dataGridView1, new DataGridViewCellEventArgs(0, currentRowIndex));
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO NhaCungCap VALUES (@MaNCC, @TenNCC, @DiaChi, @SoDT, @Email)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaNCC", txtMaNCC.Text);
                    cmd.Parameters.AddWithValue("@TenNCC", txtTenNCC.Text);
                    cmd.Parameters.AddWithValue("@DiaChi", txtSoDT.Text);
                    cmd.Parameters.AddWithValue("@SoDT", txtDiaChi.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm thành công!");
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }
    }

}
