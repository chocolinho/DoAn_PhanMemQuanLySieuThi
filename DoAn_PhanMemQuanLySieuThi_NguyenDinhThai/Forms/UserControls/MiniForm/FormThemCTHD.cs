using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System.ComponentModel;
using System;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormThemCTHD : Form
    {
        private string maHD;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool TiepTucThem { get; set; } = false;

        public FormThemCTHD(string maHD)
        {
            InitializeComponent();
            this.maHD = maHD;
        }

        private void FormThemCTHD_Load(object sender, EventArgs e)
        {
            txtMaHD.Text = maHD;
            txtMaHD.ReadOnly = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSP.Focus();
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong))
            {
                MessageBox.Show("Số lượng không hợp lệ. Vui lòng chỉ nhập số.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoLuong.Focus();
                return;
            }

            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoLuong.Focus();
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia))
            {
                MessageBox.Show("Đơn giá không hợp lệ. Vui lòng chỉ nhập số.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDonGia.Focus();
                return;
            }

            string maSP = txtMaSP.Text.Trim();

            // --- BƯỚC 2: THỰC HIỆN GIAO DỊCH VỚI DATABASE ---
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1. Kiểm tra tồn kho
                    string sqlCheck = "SELECT SLTon FROM SanPham WHERE MaSP = @MaSP";
                    SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tran);
                    cmdCheck.Parameters.AddWithValue("@MaSP", maSP);

                    object result = cmdCheck.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("Mã sản phẩm không tồn tại.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        tran.Rollback(); // Hủy transaction vì không cần thực hiện nữa
                        return;
                    }

                    int slTon = Convert.ToInt32(result);
                    if (slTon < soLuong)
                    {
                        MessageBox.Show($"Số lượng tồn kho không đủ. Chỉ còn {slTon} sản phẩm.", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tran.Rollback();
                        return;
                    }

                    // 2. Thêm chi tiết hóa đơn
                    string sqlInsert = "INSERT INTO CTHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, @MaSP, @SoLuong, @DonGia)";
                    SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn, tran);
                    cmdInsert.Parameters.AddWithValue("@MaHD", maHD);
                    cmdInsert.Parameters.AddWithValue("@MaSP", maSP);
                    cmdInsert.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdInsert.Parameters.AddWithValue("@DonGia", donGia);
                    cmdInsert.ExecuteNonQuery();

                    // 3. Cập nhật tồn kho
                    string sqlUpdate = "UPDATE SanPham SET SLTon = SLTon - @SoLuong WHERE MaSP = @MaSP";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                    cmdUpdate.ExecuteNonQuery();

                    tran.Commit(); // Hoàn tất giao dịch thành công
                    MessageBox.Show("Đã thêm chi tiết hóa đơn thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // --- BƯỚC 3: HỎI NGƯỜI DÙNG VÀ TRẢ VỀ KẾT QUẢ ---
                    DialogResult dlg = MessageBox.Show("Bạn có muốn thêm sản phẩm khác không?",
                                                       "Tiếp tục?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dlg == DialogResult.Yes)
                    {
                        // Giữ form mở, chỉ xóa nội dung để người dùng nhập sản phẩm tiếp theo
                        LamMoiSanPham();
                    }
                    else
                    {
                        // ✅ SỬA LỖI CHÍNH: Báo hiệu "Thành Công" cho form cha
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    tran.Rollback(); // Hoàn tác lại mọi thay đổi nếu có lỗi xảy ra
                    MessageBox.Show("Đã có lỗi xảy ra trong quá trình lưu:\n" + ex.Message, "Lỗi nghiêm trọng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            TiepTucThem = false;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void LamMoiSanPham()
        {
            txtMaSP.Text = "";
            txtSoLuong.Text = "";
            txtDonGia.Text = "";
            txtMaSP.Focus();
        }
    }
}
