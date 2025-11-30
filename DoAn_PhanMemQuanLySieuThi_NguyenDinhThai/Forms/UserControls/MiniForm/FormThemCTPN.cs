using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormThemCTPN : Form
    {
      
        private readonly string _maPN;

       
        public FormThemCTPN(string maPhieuNhap)
        {
            InitializeComponent();
            _maPN = maPhieuNhap; 
        }

        private void FormThemCTPN_Load(object sender, EventArgs e)
        {
           
            txtMaPN.Text = _maPN;
            txtMaPN.ReadOnly = true;

            LoadProductComboBox();
        }

        /// <summary>
        /// ✅ CẢI TIẾN: Nạp ComboBox sản phẩm để hiển thị Tên thay vì Mã
        /// </summary>
        private void LoadProductComboBox()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sqlSP = "SELECT MaSP, TenSP FROM SanPham";
                SqlDataAdapter daSP = new SqlDataAdapter(sqlSP, conn);
                DataTable dtSP = new DataTable();
                daSP.Fill(dtSP);

                DataRow row = dtSP.NewRow();
                row["MaSP"] = DBNull.Value;
                row["MaSP"] = "-- Chọn sản phẩm --";
                dtSP.Rows.InsertAt(row, 0);

                cboMaSP.DataSource = dtSP;
                cboMaSP.DisplayMember = "MaSP";
                cboMaSP.ValueMember = "MaSP";
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // === CÁC BƯỚC KIỂM TRA DỮ LIỆU ĐẦU VÀO GIỮ NGUYÊN ===
            if (cboMaSP.SelectedIndex <= 0 ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) || string.IsNullOrWhiteSpace(txtDonGia.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm và nhập đầy đủ thông tin.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            string maPN = _maPN;
            string maSP = cboMaSP.SelectedValue.ToString();

            if (ChiTietPhieuNhapDaTonTai(maPN, maSP))
            {
                MessageBox.Show("Sản phẩm này đã tồn tại trong phiếu nhập!", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // === LOGIC LƯU DỮ LIỆU VÀ HỎI NGƯỜI DÙNG ===
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlInsert = "INSERT INTO CTPhieuNhap (MaPN, MaSP, SoLuong, DonGia) VALUES (@MaPN, @MaSP, @SoLuong, @DonGia);";
                    SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn, tran);
                    cmdInsert.Parameters.AddWithValue("@MaPN", maPN);
                    cmdInsert.Parameters.AddWithValue("@MaSP", maSP);
                    cmdInsert.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdInsert.Parameters.AddWithValue("@DonGia", donGia);
                    cmdInsert.ExecuteNonQuery();

                    string sqlUpdate = "UPDATE SanPham SET SLTon = ISNULL(SLTon, 0) + @SoLuong WHERE MaSP = @MaSP;";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran);
                    cmdUpdate.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@MaSP", maSP);
                    cmdUpdate.ExecuteNonQuery();

                    tran.Commit();

                    // SỬA LỖI: Luôn đặt DialogResult là OK sau mỗi lần lưu thành công
                    // Điều này đảm bảo form cha sẽ luôn cập nhật lại grid ngay cả khi form này chưa đóng.
                    this.DialogResult = DialogResult.OK;

                    MessageBox.Show("Thêm chi tiết thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    //  THAY ĐỔI: Hỏi người dùng có muốn tiếp tục không
                    DialogResult result = MessageBox.Show("Bạn có muốn thêm chi tiết sản phẩm khác không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Nếu có, chỉ làm mới các ô nhập liệu sản phẩm
                        LamMoiChiTiet();
                    }
                    else
                    {
                        // Nếu không, đóng form
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi thêm chi tiết phiếu nhập:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LamMoiChiTiet()
        {
            cboMaSP.SelectedIndex = 0;
            txtSoLuong.Clear();
            txtDonGia.Clear();
            cboMaSP.Focus();
        }

        private bool ChiTietPhieuNhapDaTonTai(string maPN, string maSP)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM CTPhieuNhap WHERE MaPN = @MaPN AND MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", maPN);
                cmd.Parameters.AddWithValue("@MaSP", maSP);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}