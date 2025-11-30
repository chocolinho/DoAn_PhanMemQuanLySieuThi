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
using static System.Net.Mime.MediaTypeNames;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    public partial class FormDangKi : Form
    {
        public FormDangKi()
        {
            InitializeComponent();
        }

        private void DangKi_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnDangKi1_Click(object sender, EventArgs e)
        {
            string tenTK = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();
            string nhapLaiMK = txtNhapLaiMK.Text.Trim();
            string chucVu = cboChucVu.SelectedItem?.ToString();
            string maNV = txtMaNhanVien.Text.Trim();

            if (string.IsNullOrEmpty(tenTK) || string.IsNullOrEmpty(matKhau) ||
                string.IsNullOrEmpty(nhapLaiMK) || string.IsNullOrEmpty(chucVu) || string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhau != nhapLaiMK)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                    // Kiểm tra mã nhân viên có tồn tại không + lấy QuyenHan thực tế
                    string quyenThucTe = "";
                    string checkMaNV = "SELECT QuyenHan FROM NhanVien WHERE MaNV = @MaNV";
                    using (SqlCommand cmdCheck = new SqlCommand(checkMaNV, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@MaNV", maNV);
                        object result = cmdCheck.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show("Mã nhân viên không tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        quyenThucTe = result.ToString().Trim();
                    }

                    // So sánh quyền thực tế và quyền được chọn
                    if (!string.Equals(quyenThucTe, chucVu, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Không thể đăng ký tài khoản với thông tin đã nhập. Vui lòng kiểm tra lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Kiểm tra tên tài khoản đã tồn tại chưa
                    string checkTK = "SELECT COUNT(*) FROM TaiKhoan WHERE TenTK = @TenTK";
                    using (SqlCommand cmdCheckUser = new SqlCommand(checkTK, conn))
                    {
                        cmdCheckUser.Parameters.AddWithValue("@TenTK", tenTK);
                        int userExists = (int)cmdCheckUser.ExecuteScalar();
                        if (userExists > 0)
                        {
                            MessageBox.Show("Tên tài khoản đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Kiểm tra MaNV đã có tài khoản chưa
                    string checkMaNV_TK = "SELECT COUNT(*) FROM TaiKhoan WHERE MaNV = @MaNV";
                    using (SqlCommand cmdCheckMaNV_TK = new SqlCommand(checkMaNV_TK, conn))
                    {
                        cmdCheckMaNV_TK.Parameters.AddWithValue("@MaNV", maNV);
                        int maNVExists = (int)cmdCheckMaNV_TK.ExecuteScalar();
                        if (maNVExists > 0)
                        {
                            MessageBox.Show("Nhân viên này đã có tài khoản.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Thêm tài khoản
                    string insert = @"INSERT INTO TaiKhoan (TenTK, MatKhau, QuyenHan, MaNV) 
                              VALUES (@TenTK, @MatKhau, @QuyenHan, @MaNV)";
                    using (SqlCommand cmdInsert = new SqlCommand(insert, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@TenTK", tenTK);
                        cmdInsert.Parameters.AddWithValue("@MatKhau", matKhau); // Có thể mã hóa nếu cần
                        cmdInsert.Parameters.AddWithValue("@QuyenHan", chucVu);
                        cmdInsert.Parameters.AddWithValue("@MaNV", maNV);
                        cmdInsert.ExecuteNonQuery();
                    }

                    MessageBox.Show("Đăng ký tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
        
            this.Close();
        }
    }
}
