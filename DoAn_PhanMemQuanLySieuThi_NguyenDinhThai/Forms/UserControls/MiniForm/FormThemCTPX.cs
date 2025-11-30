using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormThemCTPX : Form
    {
        public FormThemCTPX()
        {
            InitializeComponent();
        }

        private void FormThemCTPX_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();

                // Load MaPX từ bảng PhieuXuat
                string sqlPX = "SELECT MaPX FROM PhieuXuat";
                SqlDataAdapter daPX = new SqlDataAdapter(sqlPX, conn);
                DataTable dtPX = new DataTable();
                daPX.Fill(dtPX);
                cboMaPX.DataSource = dtPX;
                cboMaPX.DisplayMember = "MaPX";
                cboMaPX.ValueMember = "MaPX";

                // Load MaSP từ bảng SanPham
                string sqlSP = "SELECT MaSP FROM SanPham";
                SqlDataAdapter daSP = new SqlDataAdapter(sqlSP, conn);
                DataTable dtSP = new DataTable();
                daSP.Fill(dtSP);
                cboMaSP.DataSource = dtSP;
                cboMaSP.DisplayMember = "MaSP";
                cboMaSP.ValueMember = "MaSP";
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu
            if (cboMaPX.SelectedValue == null || cboMaSP.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtDonGia.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá phải là số dương.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maPX = cboMaPX.SelectedValue.ToString();
            string maSP = cboMaSP.SelectedValue.ToString();

            // Kiểm tra trùng MaPX + MaSP
            if (ChiTietPhieuXuatDaTonTai(maPX, maSP))
            {
                MessageBox.Show("Chi tiết phiếu xuất này đã tồn tại!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();
                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        // Kiểm tra tồn kho
                        string sqlCheckTon = "SELECT ISNULL(SLTon, 0) FROM SanPham WHERE MaSP = @MaSP";
                        SqlCommand cmdCheck = new SqlCommand(sqlCheckTon, conn, tran);
                        cmdCheck.Parameters.AddWithValue("@MaSP", maSP);
                        int slTon = Convert.ToInt32(cmdCheck.ExecuteScalar());

                        if (soLuong > slTon)
                        {
                            MessageBox.Show($"Số lượng xuất ({soLuong}) vượt quá tồn kho hiện tại ({slTon})!", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            tran.Rollback();
                            return;
                        }

                        // Thêm chi tiết phiếu xuất
                        string sqlInsert = @"
INSERT INTO CTPhieuXuat (MaPX, MaSP, SoLuong, DonGia)
VALUES (@MaPX, @MaSP, @SoLuong, @DonGia);";

                        SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn, tran);
                        cmdInsert.Parameters.AddWithValue("@MaPX", maPX);
                        cmdInsert.Parameters.AddWithValue("@MaSP", maSP);
                        cmdInsert.Parameters.AddWithValue("@SoLuong", soLuong);
                        cmdInsert.Parameters.AddWithValue("@DonGia", donGia);
                        cmdInsert.ExecuteNonQuery();

                        // Trừ SLTon
                        string sqlUpdate = @"
UPDATE SanPham
SET SLTon = SLTon - @SoLuong
WHERE MaSP = @MaSP;";

                        SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran);
                        cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                        cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                        cmdUpdate.ExecuteNonQuery();

                        tran.Commit();

                        MessageBox.Show("Thêm chi tiết phiếu xuất thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lỗi khi thêm chi tiết phiếu xuất:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối hoặc dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ChiTietPhieuXuatDaTonTai(string maPX, string maSP)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM CTPhieuXuat WHERE MaPX = @MaPX AND MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPX", maPX);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormThemCTPX_Load_1(object sender, EventArgs e)
        {
            LoadComboBoxes();
        }
    }
}
