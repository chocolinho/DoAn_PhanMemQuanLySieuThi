using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormSuaCTHD : Form
    {
        private string maHD;
        private string maSP;
        private int soLuongCu;

        public FormSuaCTHD(DataGridViewRow row)
        {
            InitializeComponent();

            if (row != null)
            {
                // Gán vào textbox
                txtMaHD.Text = row.Cells["MaHD"].Value?.ToString();
                txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();

                // Gán vào biến toàn cục
                maHD = txtMaHD.Text;
                maSP = txtMaSP.Text;
                soLuongCu = Convert.ToInt32(txtSoLuong.Text);

                // Không cho chỉnh mã HĐ và mã SP
                txtMaHD.Enabled = false;
                txtMaSP.Enabled = false;
            }
        }

        private void FormSuaCTHD_Load(object sender, EventArgs e)
        {
            // Không cần xử lý gì thêm ở đây nếu không cần
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            int soLuongMoi = Convert.ToInt32(txtSoLuong.Text);
            decimal donGiaMoi = Convert.ToDecimal(txtDonGia.Text);
            int chenhlech = soLuongMoi - soLuongCu;

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1. Cập nhật chi tiết hóa đơn
                    string sqlUpdate = "UPDATE CTHoaDon SET SoLuong = @SoLuong, DonGia = @DonGia WHERE MaHD = @MaHD AND MaSP = @MaSP";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuongMoi);
                    cmdUpdate.Parameters.AddWithValue("@DonGia", donGiaMoi);
                    cmdUpdate.Parameters.AddWithValue("@MaHD", maHD);
                    cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                    cmdUpdate.ExecuteNonQuery();

                    // 2. Cập nhật tồn kho
                    string sqlTon = "UPDATE SanPham SET SLTon = SLTon - @Chenhlech WHERE MaSP = @MaSP";
                    SqlCommand cmdTon = new SqlCommand(sqlTon, conn, tran);
                    cmdTon.Parameters.AddWithValue("@Chenhlech", chenhlech);
                    cmdTon.Parameters.AddWithValue("@MaSP", maSP);
                    cmdTon.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Đã cập nhật chi tiết hóa đơn.", "Thành công");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
