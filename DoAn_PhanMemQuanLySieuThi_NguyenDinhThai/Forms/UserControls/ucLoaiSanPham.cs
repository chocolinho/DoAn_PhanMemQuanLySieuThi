using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    public partial class ucLoaiSanPham : UserControl
    {
        int currentRowIndex = 0;
        public ucLoaiSanPham()
        {
            InitializeComponent();
            LoadData();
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
            dataGridView1.EnableHeadersVisualStyles = false; // để header nhận màu


            dataGridView1.GridColor = Color.DarkSeaGreen;


            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);

        }

        private void ucLoaiSanPHam_Load(object sender, EventArgs e)
        {

        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    string sql = "SELECT * FROM LoaiSanPham";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string ma = txtTimMaLoaiSP.Text.Trim();
            string ten = txtTimTenLoaiSP.Text.Trim();

            string query = "SELECT * FROM LoaiSanPham WHERE 1=1";
            if (!string.IsNullOrEmpty(ma))
                query += " AND MaLoaiSP LIKE @Ma";
            if (!string.IsNullOrEmpty(ten))
                query += " AND TenLoaiSP LIKE @Ten";

            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    if (!string.IsNullOrEmpty(ma)) cmd.Parameters.AddWithValue("@Ma", "%" + ma + "%");
                    if (!string.IsNullOrEmpty(ten)) cmd.Parameters.AddWithValue("@Ten", "%" + ten + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        private void btnKhongLoc_Click(object sender, EventArgs e)
        {
            txtTimMaLoaiSP.Clear();
            txtTimTenLoaiSP.Clear();
            LoadData();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma = txtMaLoaiSP.Text.Trim();
            string ten = txtTenLoaiSP.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim();


            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO LoaiSanPham (MaLoaiSP, TenLoaiSP, GhiChu) VALUES (@Ma, @Ten, @GhiChu)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    cmd.Parameters.AddWithValue("@Ten", ten);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma = txtMaLoaiSP.Text.Trim();
            string ten = txtTenLoaiSP.Text.Trim();
            string ghiChu = txtGhiChu.Text.Trim();

            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE LoaiSanPham SET TenLoaiSP = @Ten, GhiChu = @GhiChu WHERE MaLoaiSP = @Ma";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@Ma", ma);
                    cmd.Parameters.AddWithValue("@Ten", ten);
                    cmd.Parameters.AddWithValue("@GhiChu", ghiChu);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Cập nhật thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }

        private void Xoá_Click(object sender, EventArgs e)
        {
            string ma = txtMaLoaiSP.Text.Trim();

            if (MessageBox.Show("Bạn có chắc muốn xoá không?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                    {
                        conn.Open();
                        string sql = "DELETE FROM LoaiSanPham WHERE MaLoaiSP = @Ma";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@Ma", ma);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Xoá thành công!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xoá: " + ex.Message);
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMaLoaiSP.Clear();
            txtTenLoaiSP.Clear();
            txtGhiChu.Clear();
            LoadData();
            txtMaLoaiSP.Focus();
        }

        private void Thoát_Click(object sender, EventArgs e)
        {

        }

        private void txtSoDT_TextChanged(object sender, EventArgs e)
        {

        }

        private void Thoát_Click_1(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtMaLoaiSP.Text = row.Cells["MaLoaiSP"].Value?.ToString();
                txtTenLoaiSP.Text = row.Cells["TenLoaiSP"].Value?.ToString();
                txtGhiChu.Text = row.Cells["GhiChu"].Value?.ToString();
            }
            currentRowIndex = e.RowIndex;
            UpdatePageInfo();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SelectRow(0);
            dataGridView1_CellClick(dataGridView1, new DataGridViewCellEventArgs(0, 0));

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
    }
}
