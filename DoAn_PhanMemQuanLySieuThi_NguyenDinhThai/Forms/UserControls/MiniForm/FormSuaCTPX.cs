using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormSuaCTPX : Form
    {
        private string maPX;
        private string maSP;
        private int soLuongCu;

        public FormSuaCTPX(DataGridViewRow row)
        {
            InitializeComponent();

            // Lấy dữ liệu từ dòng được chọn
            maPX = row.Cells["MaPX"].Value?.ToString();
            maSP = row.Cells["MaSP"].Value?.ToString();
            txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
            txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();

            cboMaPX.Items.Add(maPX);
            cboMaSP.Items.Add(maSP);
            cboMaPX.SelectedIndex = 0;
            cboMaSP.SelectedIndex = 0;

            cboMaPX.Enabled = false;
            cboMaSP.Enabled = false;

            soLuongCu = int.Parse(txtSoLuong.Text);
        }

        private void FormSuaCTPX_Load(object sender, EventArgs e)
        {
            // Không cần xử lý gì thêm ở đây
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuongMoi) || soLuongMoi <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGiaMoi) || donGiaMoi <= 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Cập nhật CTPhieuXuat
                    string sqlUpdate = @"
UPDATE CTPhieuXuat
SET SoLuong = @SoLuong, DonGia = @DonGia
WHERE MaPX = @MaPX AND MaSP = @MaSP";
                    SqlCommand cmd = new SqlCommand(sqlUpdate, conn, tran);
                    cmd.Parameters.AddWithValue("@SoLuong", soLuongMoi);
                    cmd.Parameters.AddWithValue("@DonGia", donGiaMoi);
                    cmd.Parameters.AddWithValue("@MaPX", maPX);
                    cmd.Parameters.AddWithValue("@MaSP", maSP);
                    cmd.ExecuteNonQuery();

                    // 2. Cập nhật tồn kho sản phẩm
                    int chenhLech = soLuongCu - soLuongMoi; // vì phiếu xuất => giảm tồn kho
                    string sqlTon = @"
UPDATE SanPham
SET SLTon = SLTon + @ChenhLech
WHERE MaSP = @MaSP";
                    SqlCommand cmdTon = new SqlCommand(sqlTon, conn, tran);
                    cmdTon.Parameters.AddWithValue("@ChenhLech", chenhLech);
                    cmdTon.Parameters.AddWithValue("@MaSP", maSP);
                    cmdTon.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Cập nhật thành công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
