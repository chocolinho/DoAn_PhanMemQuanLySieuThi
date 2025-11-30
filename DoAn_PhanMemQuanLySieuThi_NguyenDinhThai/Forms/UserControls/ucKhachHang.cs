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

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    public partial class ucKhachHang : UserControl
    {
        public ucKhachHang()
        {
            InitializeComponent();
           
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
        int currentRowIndex = 0;

        private void ucKhachHang_Load(object sender, EventArgs e)

        {

            LoadDataKhachHang();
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
        private void LoadDataKhachHang()
        {
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    string sql = @"SELECT 
                            MaKH , 
                            TenKH , 
                            DiaChi , 
                            SoDT, 
                            ThanhVien
                       FROM KhachHang";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dataGridView1.AllowUserToAddRows = false;
                        dataGridView1.ReadOnly = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtTimMaKH.Clear();
            txtTimTenKH.Clear();
            LoadDataKhachHang();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string maKH = txtTimMaKH.Text.Trim();
            string tenKH = txtTimTenKH.Text.Trim();
            string thanhVien = cboTimThanhVien.SelectedItem?.ToString(); 

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();

                string sql = "SELECT MaKH, TenKH, DiaChi, SoDT, ThanhVien FROM KhachHang WHERE 1=1";

                if (!string.IsNullOrEmpty(maKH))
                    sql += " AND MaKH LIKE @MaKH";

                if (!string.IsNullOrEmpty(tenKH))
                    sql += " AND TenKH LIKE @TenKH";

                if (!string.IsNullOrEmpty(thanhVien) && thanhVien != "Tất cả")
                    sql += " AND ThanhVien = @ThanhVien";

                SqlCommand cmd = new SqlCommand(sql, conn);

                if (!string.IsNullOrEmpty(maKH))
                    cmd.Parameters.AddWithValue("@MaKH", "%" + maKH + "%");
                if (!string.IsNullOrEmpty(tenKH))
                    cmd.Parameters.AddWithValue("@TenKH", "%" + tenKH + "%");
                if (!string.IsNullOrEmpty(thanhVien) && thanhVien != "Tất cả")
                    cmd.Parameters.AddWithValue("@ThanhVien", thanhVien);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void txtTimTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenKH.Text.Trim();
            string soDT = txtSoDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string thanhVien = cboThanhVien.SelectedItem?.ToString();

            if (maKH == "" || tenKH == "" || soDT == "" || diaChi == "" || thanhVien == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!");
                return;
            }

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO KhachHang (MaKH, TenKH, SoDT, DiaChi, ThanhVien) VALUES (@MaKH, @TenKH, @SoDT, @DiaChi, @ThanhVien)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                cmd.Parameters.AddWithValue("@TenKH", tenKH);
                cmd.Parameters.AddWithValue("@SoDT", soDT);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@ThanhVien", thanhVien);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm khách hàng thành công!");
                    LoadDataKhachHang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thêm khách hàng: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenKH.Text.Trim();
            string soDT = txtSoDT.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();
            string thanhVien = cboThanhVien.SelectedItem?.ToString();

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE KhachHang SET TenKH = @TenKH, SoDT = @SoDT, DiaChi = @DiaChi, ThanhVien = @ThanhVien WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                cmd.Parameters.AddWithValue("@TenKH", tenKH);
                cmd.Parameters.AddWithValue("@SoDT", soDT);
                cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                cmd.Parameters.AddWithValue("@ThanhVien", thanhVien);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật khách hàng thành công!");
                    LoadDataKhachHang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                }
            }
        }

        private void Xoá_Click(object sender, EventArgs e)
        {
            string maKH = txtMaKH.Text.Trim();
            if (maKH == "")
            {
                MessageBox.Show("Vui lòng chọn khách hàng để xóa.");
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.No) return;

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM KhachHang WHERE MaKH = @MaKH";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xóa thành công!");
                    LoadDataKhachHang();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }

        private void Thoát_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }

        private void CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
                txtTenKH.Text = row.Cells["TenKH"].Value.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtSoDT.Text = row.Cells["SoDT"].Value.ToString();
                cboThanhVien.SelectedItem = row.Cells["ThanhVien"].Value.ToString();

                
                currentRowIndex = e.RowIndex;

               
                UpdatePageInfo();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            SelectRow(0);
            CellClick(dataGridView1, new DataGridViewCellEventArgs(0, 0));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SelectRow(currentRowIndex - 1);
            CellClick(dataGridView1, new DataGridViewCellEventArgs(0, currentRowIndex));

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SelectRow(currentRowIndex + 1);
            CellClick(dataGridView1, new DataGridViewCellEventArgs(0, currentRowIndex));

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SelectRow(dataGridView1.Rows.Count - 1);
            CellClick(dataGridView1, new DataGridViewCellEventArgs(0, currentRowIndex));

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            txtDiaChi.Text = "";
            txtSoDT.Text = "";
            cboThanhVien.SelectedIndex = -1;
            txtTimMaKH.Text = "";
            txtTimTenKH.Text = "";
            LoadDataKhachHang(); 
            txtMaKH.Focus();
        }
    }
}
