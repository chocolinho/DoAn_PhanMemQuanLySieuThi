using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess; // Assuming this contains KiemTraKetNoi
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormSuaCTPN : Form
    {
        private string maPN;
        private string maSP;
        private int soLuongCu; // để tính toán tồn kho

        public FormSuaCTPN(DataGridViewRow row)
        {
            InitializeComponent();

            // Validate row and cell values to prevent NullReferenceExceptions
            if (row == null)
            {
                MessageBox.Show("Dữ liệu dòng không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Safely get data from the selected row
            maPN = row.Cells["MaPN"].Value?.ToString();
            maSP = row.Cells["MaSP"].Value?.ToString();

            // Use TryParse for initial data loading to be robust
            if (row.Cells["SoLuong"].Value != null && int.TryParse(row.Cells["SoLuong"].Value.ToString(), out int currentSoLuong))
            {
                txtSoLuong.Text = currentSoLuong.ToString();
                soLuongCu = currentSoLuong; // Store old quantity
            }
            else
            {
                txtSoLuong.Text = "0"; // Default or handle error
                soLuongCu = 0;
            }

            if (row.Cells["DonGia"].Value != null && decimal.TryParse(row.Cells["DonGia"].Value.ToString(), out decimal currentDonGia))
            {
                txtDonGia.Text = currentDonGia.ToString();
            }
            else
            {
                txtDonGia.Text = "0"; // Default or handle error
            }

            // Populate ComboBoxes (assuming they are ComboBox controls)
            // It's good practice to clear them first, though in this case they are new.
            cboMaPN.Items.Clear();
            cboMaSP.Items.Clear();

            cboMaPN.Items.Add(maPN);
            cboMaSP.Items.Add(maSP);
            cboMaPN.SelectedIndex = 0;
            cboMaSP.SelectedIndex = 0;

            // Disable ComboBoxes as their values are not meant to be changed
            cboMaPN.Enabled = false;
            cboMaSP.Enabled = false;
        }

        private void FormSuaCTPN_Load(object sender, EventArgs e)
        {
            // Set initial focus to the quantity textbox for user convenience
            txtSoLuong.Focus();
        }

        private void btnLuu_Click_1(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(txtSoLuong.Text))
            {
                MessageBox.Show("Số lượng không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }
            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuongMoi) || soLuongMoi <= 0)
            {
                MessageBox.Show("Số lượng phải là một số nguyên dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                txtSoLuong.SelectAll();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDonGia.Text))
            {
                MessageBox.Show("Đơn giá không được để trống.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }
            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGiaMoi) || donGiaMoi <= 0)
            {
                MessageBox.Show("Đơn giá phải là một số dương.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                txtDonGia.SelectAll();
                return;
            }

            // Confirm with user before saving
            if (MessageBox.Show("Bạn có chắc chắn muốn cập nhật chi tiết phiếu nhập này?", "Xác nhận cập nhật", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            using (SqlConnection conn = KiemTraKetNoi.GetConnection()) // Assuming GetConnection returns an un-opened connection
            {
                SqlTransaction tran = null;
                try
                {
                    conn.Open(); // Open connection here
                    tran = conn.BeginTransaction();

                    // 1. Cập nhật CTPhieuNhap
                    string sqlUpdateCTPN = @"
                        UPDATE CTPhieuNhap
                        SET SoLuong = @SoLuong, DonGia = @DonGia
                        WHERE MaPN = @MaPN AND MaSP = @MaSP";
                    using (SqlCommand cmdUpdateCTPN = new SqlCommand(sqlUpdateCTPN, conn, tran))
                    {
                        cmdUpdateCTPN.Parameters.AddWithValue("@SoLuong", soLuongMoi);
                        cmdUpdateCTPN.Parameters.AddWithValue("@DonGia", donGiaMoi);
                        cmdUpdateCTPN.Parameters.AddWithValue("@MaPN", maPN);
                        cmdUpdateCTPN.Parameters.AddWithValue("@MaSP", maSP);
                        cmdUpdateCTPN.ExecuteNonQuery();
                    }

                    // 2. Cập nhật SLTon trong SanPham
                    int chenhLech = soLuongMoi - soLuongCu;
                    string sqlUpdateSLTon = @"
                        UPDATE SanPham
                        SET SLTon = SLTon + @ChenhLech
                        WHERE MaSP = @MaSP";
                    using (SqlCommand cmdUpdateSLTon = new SqlCommand(sqlUpdateSLTon, conn, tran))
                    {
                        cmdUpdateSLTon.Parameters.AddWithValue("@ChenhLech", chenhLech);
                        cmdUpdateSLTon.Parameters.AddWithValue("@MaSP", maSP);
                        cmdUpdateSLTon.ExecuteNonQuery();
                    }

                    tran.Commit(); // Commit the transaction if all operations succeed
                    MessageBox.Show("Cập nhật chi tiết phiếu nhập thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; // Indicate success to the calling form
                    this.Close();
                }
                catch (SqlException sqlex)
                {
                    tran?.Rollback(); // Rollback if transaction exists and an error occurred
                    // Log the full SQL exception details for debugging
                    Console.WriteLine("SQL Exception: " + sqlex.ToString());
                    MessageBox.Show($"Lỗi cơ sở dữ liệu khi cập nhật: {sqlex.Message}\n" +
                                    "Vui lòng kiểm tra lại kết nối hoặc dữ liệu.", "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    tran?.Rollback(); // Rollback for general exceptions too
                    // Log the full exception details
                    Console.WriteLine("General Exception: " + ex.ToString());
                    MessageBox.Show($"Đã xảy ra lỗi không mong muốn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuy_Click_1(object sender, EventArgs e)
        {
            this.Close(); // Simply close the form
        }

        // Original empty handlers - can be removed or left if no specific logic is needed
        private void btnLuu_Click(object sender, EventArgs e) { /* Redundant, logic moved to btnLuu_Click_1 */ }
        private void btnHuy_Click(object sender, EventArgs e) { /* Redundant, logic moved to btnHuy_Click_1 */ }
    }
}