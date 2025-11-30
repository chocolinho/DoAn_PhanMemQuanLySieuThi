using System;
using System.Data;
using System.Windows.Forms;
using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.Auth;
using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    public partial class ucDoiMatKhau : UserControl
    {
        

        public ucDoiMatKhau()
        {
            InitializeComponent();
            
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            string mkCu = txtMKCu.Text.Trim();
            string mkMoi = txtMKMoi.Text.Trim();
            string xacNhan = txtXacNhan.Text.Trim();

            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(xacNhan))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mkMoi != xacNhan)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tenTK = TaiKhoan.TenTK;

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();

                // Kiểm tra mật khẩu cũ
                string checkQuery = "SELECT COUNT(*) FROM TaiKhoan WHERE TenTK = @tk AND MatKhau = @mkcu";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@tk", tenTK);
                checkCmd.Parameters.AddWithValue("@mkcu", mkCu);

                int exists = (int)checkCmd.ExecuteScalar();
                if (exists == 0)
                {
                    MessageBox.Show("Mật khẩu cũ không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật mật khẩu
                string updateQuery = "UPDATE TaiKhoan SET MatKhau = @mkmoi WHERE TenTK = @tk";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@mkmoi", mkMoi);
                updateCmd.Parameters.AddWithValue("@tk", tenTK);
                updateCmd.ExecuteNonQuery();

                MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtMKCu.Clear();
                txtMKMoi.Clear();
                txtXacNhan.Clear();
            }
        }

        private void ucDoiMatKhau_Load(object sender, EventArgs e)
        {

        }
    }
}
