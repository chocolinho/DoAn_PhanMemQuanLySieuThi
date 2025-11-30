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
    public partial class ucSanPham : UserControl
    {
        public ucSanPham()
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

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ucSanPham_Load(object sender, EventArgs e)
        {
            LoadComboBoxMaSPVaMaNCC();
            LoadSanPham();
        }
        private void LoadSanPham()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT MaSP, TenSP, SLTon, DonViTinh, MaLoaiSP, MaNCC FROM SanPham";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void LoadComboBoxMaSPVaMaNCC()
        {

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();


                string sqlSP = "SELECT MaLoaiSP FROM LoaiSanPham";
                using (SqlCommand cmdSP = new SqlCommand(sqlSP, conn))
                {
                    using (SqlDataReader readerSP = cmdSP.ExecuteReader())
                    {
                        cboLoaiSP.Items.Clear();
                        while (readerSP.Read())
                        {
                            cboLoaiSP.Items.Add(readerSP["MaLoaiSP"].ToString());
                        }
                    }
                }

                string sqlNCC = "SELECT MaNCC FROM NhaCungCap";
                using (SqlCommand cmdNCC = new SqlCommand(sqlNCC, conn))
                {
                    using (SqlDataReader readerNCC = cmdNCC.ExecuteReader())
                    {
                        cboNCC.Items.Clear();
                        while (readerNCC.Read())
                        {
                            cboNCC.Items.Add(readerNCC["MaNCC"].ToString());
                        }
                    }
                }
            }


        }

      
        private void btnThem_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO SanPham (MaSP, TenSP, SLTon, DonViTinh, MaLoaiSP, MaNCC) 
                       VALUES (@MaSP, @TenSP, @SLTon, @DonViTinh, @MaLoaiSP, @MaNCC)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                cmd.Parameters.AddWithValue("@SLTon", int.Parse(txtSoLuongTon.Text));
                cmd.Parameters.AddWithValue("@DonViTinh", cboDonViTinh.Text);
                cmd.Parameters.AddWithValue("@MaLoaiSP", cboLoaiSP.Text);
                cmd.Parameters.AddWithValue("@MaNCC", cboNCC.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Thêm sản phẩm thành công!");
                LoadSanPham();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE SanPham 
                       SET TenSP = @TenSP, SLTon = @SLTon, DonViTinh = @DonViTinh, 
                           MaLoaiSP = @MaLoaiSP, MaNCC = @MaNCC 
                       WHERE MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                cmd.Parameters.AddWithValue("@SLTon", int.Parse(txtSoLuongTon.Text));
                cmd.Parameters.AddWithValue("@DonViTinh", cboDonViTinh.Text);
                cmd.Parameters.AddWithValue("@MaLoaiSP", cboLoaiSP.Text);
                cmd.Parameters.AddWithValue("@MaNCC", cboNCC.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Cập nhật thành công!");
                LoadSanPham();
            }
        }

        private void Xoá_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM SanPham WHERE MaSP = @MaSP";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Xóa thành công!");
                    LoadSanPham();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtSoLuongTon.Clear();
            cboDonViTinh.SelectedIndex = -1;
            cboLoaiSP.SelectedIndex = -1;
            cboNCC.SelectedIndex = -1;
            txtMaSP.Focus();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM SanPham WHERE MaSP LIKE @MaSP AND TenSP LIKE @TenSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSP", "%" + txtTimMaSP.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@TenSP", "%" + txtTimTenSP.Text.Trim() + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnKhongLoc_Click(object sender, EventArgs e)
        {
            txtTimMaSP.Clear();
            txtTimTenSP.Clear();
            LoadSanPham();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
                txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();
                txtSoLuongTon.Text = row.Cells["SLTon"].Value?.ToString();
                cboDonViTinh.Text = row.Cells["DonViTinh"].Value?.ToString();
                cboLoaiSP.Text = row.Cells["MaLoaiSP"].Value?.ToString();
                cboNCC.Text = row.Cells["MaNCC"].Value?.ToString();
            }
            currentRowIndex = e.RowIndex;
            UpdatePageInfo();
        }
        int currentRowIndex = 0;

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

        private void button2_Click(object sender, EventArgs e)
        {
            SelectRow(0);
            dataGridView1_CellClick(dataGridView1, new DataGridViewCellEventArgs(0, currentRowIndex));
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

        private void Thoát_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }
    }

}
