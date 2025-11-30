using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.Auth;
using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormDangKi frm = new FormDangKi();
            frm.ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public static string MaHoaMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangKi_Click(object sender, EventArgs e)
        {
            this.Hide(); // Ẩn form đăng nhập

            FormDangKi frm = new FormDangKi();
            frm.ShowDialog(); // Hiện form đăng ký (Modal)

            this.Show();


        }

        private void btnDangNhap1_Click_1(object sender, EventArgs e)
        {
            string tenTK = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (tenTK == "" || matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản và mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                    string sql = "SELECT QuyenHan FROM TaiKhoan WHERE TenTK = @TenTK AND MatKhau = @MatKhau";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@TenTK", tenTK);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        string quyen = result.ToString();
                        MessageBox.Show($"Đăng nhập thành công với quyền: {quyen}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Mở form tương ứng với quyền
                        this.Hide(); // Ẩn form đăng nhập
                        if (quyen.ToLower() == "quản lý")
                        {
                            TaiKhoan.TenTK = tenTK;
                            FormTrangChuQuanLy frmQL = new FormTrangChuQuanLy();
                            frmQL.ShowDialog();
                        }
                        else if (quyen.ToLower() == "nhân viên")
                        {
                            TaiKhoan.TenTK = tenTK;
                            FormTrangChuNhanVien frmNV = new FormTrangChuNhanVien();
                            frmNV.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Quyền chưa được hỗ trợ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        this.Show(); // Quay lại form đăng nhập sau khi đóng form con
                    }
                    else
                    {
                        MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
