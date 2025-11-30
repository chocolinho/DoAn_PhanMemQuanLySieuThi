using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms;
using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls
{
    public partial class ucHoaDon : UserControl
    {
        public class HoaDonReportData
        {
            public string MaHD { get; set; }
            public string NgayMua { get; set; }
            public string TenKhachHang { get; set; }
            public string TenNhanVien { get; set; }
            public string PTTT { get; set; }
            public DataTable ChiTietSanPham { get; set; } = new DataTable();
            public decimal TongTienHang { get; set; }
            public decimal TienGiam { get; set; }
            public decimal TongThanhToan { get; set; }
            public string MoTaGiamGia { get; set; }
            public int TongSoLuong { get; set; }
        }




        public ucHoaDon()
        {
            InitializeComponent();


            dgvHoaDon.BackgroundColor = Color.Honeydew;
            dgvHoaDon.RowsDefaultCellStyle.BackColor = Color.White;
            dgvHoaDon.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvHoaDon.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvHoaDon.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvHoaDon.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dgvHoaDon.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.GridColor = Color.DarkSeaGreen;
            dgvHoaDon.DefaultCellStyle.Font = new Font("Segoe UI", 10);



            dgvChiTietHoaDon.BackgroundColor = Color.Honeydew;
            dgvChiTietHoaDon.RowsDefaultCellStyle.BackColor = Color.White;
            dgvChiTietHoaDon.RowsDefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvChiTietHoaDon.RowsDefaultCellStyle.SelectionBackColor = Color.LightGreen;
            dgvChiTietHoaDon.RowsDefaultCellStyle.SelectionForeColor = Color.Black;
            dgvChiTietHoaDon.AlternatingRowsDefaultCellStyle.BackColor = Color.Honeydew;
            dgvChiTietHoaDon.AlternatingRowsDefaultCellStyle.ForeColor = Color.DarkOliveGreen;
            dgvChiTietHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumSeaGreen;
            dgvChiTietHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTietHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvChiTietHoaDon.EnableHeadersVisualStyles = false;
            dgvChiTietHoaDon.GridColor = Color.DarkSeaGreen;
            dgvChiTietHoaDon.DefaultCellStyle.Font = new Font("Segoe UI", 10);
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadComboBox()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();


                SqlDataAdapter daNV = new SqlDataAdapter("SELECT MaNV, TenNV FROM NhanVien", conn);
                DataTable dtNV = new DataTable();
                daNV.Fill(dtNV);


                DataRow rowNV = dtNV.NewRow();
                rowNV["MaNV"] = DBNull.Value;
                rowNV["MaNV"] = "Chọn nhân viên";
                dtNV.Rows.InsertAt(rowNV, 0);


                cboMaNV.DataSource = dtNV;
                cboMaNV.DisplayMember = "MaNV";
                cboMaNV.ValueMember = "MaNV";



                SqlDataAdapter daKH = new SqlDataAdapter("SELECT MaKH, TenKH FROM KhachHang", conn);
                DataTable dtKH = new DataTable();
                daKH.Fill(dtKH);


                DataRow rowKH = dtKH.NewRow();
                rowKH["MaKH"] = DBNull.Value;
                rowKH["MaKH"] = "Chọn khách hàng";
                dtKH.Rows.InsertAt(rowKH, 0);

                cboMaKH.DataSource = dtKH;
                cboMaKH.DisplayMember = "MaKH";
                cboMaKH.ValueMember = "MaKH";
            }
        }




        private void ucHoaDon_Load(object sender, EventArgs e)
        {
            dgvChiTietHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.MultiSelect = false;
            dgvChiTietHoaDon.MultiSelect = false;

            LoadHoaDon();
            LoadComboBox();
            dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
        }

       


        void LoadChiTietHoaDon(string maHD)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                string query = "SELECT * FROM CTHoaDon WHERE MaHD = @MaHD";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvChiTietHoaDon.DataSource = dt;
            }
        }

        private void dgvHoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvHoaDon.SelectedRows[0];

                // Kiểm tra xem cột MaHD có tồn tại không
                if (selectedRow.Cells["MaHD"] != null && selectedRow.Cells["MaHD"].Value != null)
                {
                    string maHD = selectedRow.Cells["MaHD"].Value.ToString();
                    LoadChiTietHoaDon(maHD);
                }
                else
                {
                    // Gợi ý debug tên cột nếu lỗi
                    string debugCacCot = string.Join(", ", dgvHoaDon.Columns.Cast<DataGridViewColumn>().Select(c => c.Name));
                    MessageBox.Show("Không tìm thấy cột 'MaHD'. Các cột hiện tại: " + debugCacCot, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maHD = txtTimMaHD.Text.Trim();
            DateTime ngayMua = dtpTimNgayMua.Value.Date;

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();

                string query = "SELECT * FROM HoaDon WHERE 1=1"; // Cho phép thêm điều kiện sau

                if (!string.IsNullOrEmpty(maHD))
                {
                    query += " AND MaHD LIKE @MaHD"; // Tìm theo mã
                }

                if (dtpTimNgayMua.Checked)
                {
                    query += " AND CAST(NgayMH AS DATE) = @NgayMH"; // Tìm chính xác theo ngày
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (!string.IsNullOrEmpty(maHD))
                        cmd.Parameters.AddWithValue("@MaHD", "%" + maHD + "%");

                    if (dtpTimNgayMua.Checked)
                        cmd.Parameters.AddWithValue("@NgayMH", ngayMua);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvHoaDon.DataSource = dt;
                }
            }

            // Chọn dòng đầu và load chi tiết nếu có dữ liệu
            if (dgvHoaDon.Rows.Count > 0 && dgvHoaDon.Rows[0].Cells[0].Value != null)
            {
                dgvHoaDon.ClearSelection();
                dgvHoaDon.Rows[0].Selected = true;

                string maHD_selected = dgvHoaDon.Rows[0].Cells[0].Value.ToString(); // Cells[0] = cột MaHD
                LoadChiTietHoaDon(maHD_selected);
            }
            else
            {
                dgvChiTietHoaDon.DataSource = null; // Xóa bảng chi tiết nếu không có kết quả
            }
        }



        private void btnKhongLoc_Click(object sender, EventArgs e)
        {
            // Xóa giá trị trong TextBox tìm mã hóa đơn
            txtTimMaHD.Clear();

            // Reset ngày về hôm nay và bỏ chọn (Unchecked)
            dtpTimNgayMua.Value = DateTime.Now;
            dtpTimNgayMua.Checked = false; // <<< Quan trọng để hủy lọc theo ngày

            // Load lại toàn bộ danh sách hóa đơn
            LoadHoaDon();

            if (dgvHoaDon.Rows.Count > 0)
            {
                dgvHoaDon.ClearSelection();
                dgvHoaDon.Rows[0].Selected = true;

                string maHD_selected = dgvHoaDon.Rows[0].Cells["MaHD"].Value.ToString();
                LoadChiTietHoaDon(maHD_selected);
            }
            else
            {
                dgvChiTietHoaDon.DataSource = null; // Xóa chi tiết nếu không có hóa đơn
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validation trước khi update
            if (cboMaNV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMaKH.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtPhuongThucTT.Text.Trim()))
            {
                MessageBox.Show("Vui lòng nhập phương thức thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                try
                {
                    conn.Open();

                    // Kiểm tra hóa đơn có tồn tại không
                    string checkSql = "SELECT COUNT(*) FROM HoaDon WHERE MaHD = @mahd";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@mahd", maHD);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Hóa đơn không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Kiểm tra MaNV có tồn tại
                    string checkNVSql = "SELECT COUNT(*) FROM NhanVien WHERE MaNV = @manv";
                    SqlCommand checkNVCmd = new SqlCommand(checkNVSql, conn);
                    checkNVCmd.Parameters.AddWithValue("@manv", cboMaNV.SelectedValue.ToString());
                    int nvCount = (int)checkNVCmd.ExecuteScalar();

                    if (nvCount == 0)
                    {
                        MessageBox.Show("Mã nhân viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Kiểm tra MaKH có tồn tại
                    string checkKHSql = "SELECT COUNT(*) FROM KhachHang WHERE MaKH = @makh";
                    SqlCommand checkKHCmd = new SqlCommand(checkKHSql, conn);
                    checkKHCmd.Parameters.AddWithValue("@makh", cboMaKH.SelectedValue.ToString());
                    int khCount = (int)checkKHCmd.ExecuteScalar();

                    if (khCount == 0)
                    {
                        MessageBox.Show("Mã khách hàng không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Kiểm tra MaGiamGia nếu có nhập
                    string maGiamGia = txtMaGiamGia.Text.Trim();
                    if (!string.IsNullOrEmpty(maGiamGia))
                    {
                        string checkMGSql = "SELECT COUNT(*) FROM MaGiamGia WHERE MaGiam = @magiam";
                        SqlCommand checkMGCmd = new SqlCommand(checkMGSql, conn);
                        checkMGCmd.Parameters.AddWithValue("@magiam", maGiamGia);
                        int mgCount = (int)checkMGCmd.ExecuteScalar();

                        if (mgCount == 0)
                        {
                            MessageBox.Show("Mã giảm giá không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // Kiểm tra mã giảm giá còn hiệu lực không (nếu có cột ngày)
                        string checkDateSql = @"SELECT COUNT(*) FROM MaGiamGia 
                                   WHERE MaGiam = @magiam 
                                   AND NgayBatDau <= @ngay 
                                   AND NgayKetThuc >= @ngay
                                   AND SoLanDung < SoLanDaDung";
                        SqlCommand checkDateCmd = new SqlCommand(checkDateSql, conn);
                        checkDateCmd.Parameters.AddWithValue("@magiam", maGiamGia);
                        checkDateCmd.Parameters.AddWithValue("@ngay", dtpNgayMua.Value.Date);

                        try
                        {
                            int validCount = (int)checkDateCmd.ExecuteScalar();
                            if (validCount == 0)
                            {
                                MessageBox.Show("Mã giảm giá không còn hiệu lực hoặc đã hết lượt sử dụng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                // Có thể return hoặc cho phép tiếp tục tùy business logic
                            }
                        }
                        catch
                        {
                            // Nếu không có cột ngày thì bỏ qua kiểm tra này
                        }
                    }

                    // Thực hiện UPDATE
                    string sql = @"UPDATE HoaDon 
                      SET NgayMH = @ngay, 
                          PTTT = @pttt, 
                       
                          MaNV = @manv, 
                          MaKH = @makh,
                        MaGiam = @magiam
                      WHERE MaHD = @mahd";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@mahd", maHD);
                    cmd.Parameters.AddWithValue("@ngay", dtpNgayMua.Value.Date);
                    cmd.Parameters.AddWithValue("@pttt", txtPhuongThucTT.Text.Trim());

                    // Xử lý MaGiamGia - cho phép NULL
                    if (string.IsNullOrEmpty(maGiamGia))
                    {
                        cmd.Parameters.AddWithValue("@magiam", DBNull.Value);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@magiam", maGiamGia);
                    }

                    cmd.Parameters.AddWithValue("@manv", cboMaNV.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@makh", cboMaKH.SelectedValue.ToString());

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadHoaDon(); // Refresh datagrid

                        // Clear form hoặc load lại dữ liệu hiện tại
                        // ClearForm(); // Nếu muốn clear
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu nào được cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (SqlException sqlEx)
                {
                    string errorMsg = "";

                    // Xử lý các lỗi SQL phổ biến
                    switch (sqlEx.Number)
                    {
                        case 547: // Foreign key constraint
                            errorMsg = "Lỗi ràng buộc dữ liệu: Mã nhân viên, mã khách hàng hoặc mã giảm giá không hợp lệ!";
                            break;
                        case 2: // Timeout
                            errorMsg = "Kết nối database bị timeout!";
                            break;
                        case 18: // Non-fatal error
                            errorMsg = "Lỗi kết nối database!";
                            break;
                        default:
                            errorMsg = "Lỗi SQL: " + sqlEx.Message;
                            break;
                    }

                    MessageBox.Show(errorMsg, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi không xác định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        void LoadHoaDon()
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                string query = "SELECT * FROM HoaDon ";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHoaDon.DataSource = dt;
            }
        }

        private void LamMoiForm()
        {
            txtMaHD.Clear();
            txtPhuongThucTT.Clear();
            txtMaGiamGia.Clear();
            cboMaNV.SelectedIndex = -1;
            cboMaKH.SelectedIndex = -1;
            dtpNgayMua.Value = DateTime.Now;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            string phuongthucTT = txtPhuongThucTT.Text.Trim();
            string maGiamGia = txtMaGiamGia.Text.Trim();
            string maNV = cboMaNV.SelectedValue?.ToString();
            string maKH = cboMaKH.SelectedValue?.ToString();
            DateTime ngayMua = dtpNgayMua.Value;

            if (string.IsNullOrEmpty(maHD) || string.IsNullOrEmpty(phuongthucTT) || string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(maKH))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                SqlTransaction trann = conn.BeginTransaction();
                try
                {
                    //Kiem tra trung ma hoa don
                    string sqlCheckHD = "Select count(*) from HoaDon where MaHD = @MaHD";
                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheckHD, conn, trann))
                    {
                        cmdCheck.Parameters.AddWithValue("@MaHD", maHD);
                        if ((int)cmdCheck.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Mã hoá đơn đã tồn tại, vui lòng nhập mã khác", "Trùng thông tin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            trann.Rollback();
                            return;
                        }
                    }
                    //Kiem tra ma giam gia

                    if (!string.IsNullOrEmpty(maGiamGia))
                    {
                        string sqlCheckGG = "Select NgayBatDau, NgayKetThuc, SoLanDungToiDa,SoLanDaDung from MaGiamGia where  MaGiam = @MaGiam";
                        using (SqlCommand cmdGG = new SqlCommand(sqlCheckGG, conn, trann))
                        {
                            cmdGG.Parameters.AddWithValue("@MaGiam", maGiamGia);
                            using (SqlDataReader reader = cmdGG.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    MessageBox.Show("Mã giảm giá không tồn tại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    trann.Rollback();
                                    return;

                                }

                                //Lay du liệu từ database
                                DateTime ngayBD = Convert.ToDateTime(reader["NgayBatDau"]);
                                DateTime ngayKT = Convert.ToDateTime(reader["NgayKetThuc"]);
                                int toiDa = Convert.ToInt32(reader["SoLanDungToiDa"]);
                                int daDung = Convert.ToInt32(reader["SoLanDaDung"]);

                                //Kiem tra ngay mua còn hieu luc k
                                if (ngayMua.Date < ngayBD.Date || ngayMua.Date > ngayKT)
                                {
                                    MessageBox.Show("Mã giảm giá này chưa có hiệu lực", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    trann.Rollback();
                                    return;

                                }

                                //Kiem tra so lan su dung
                                if (daDung > toiDa)
                                {
                                    MessageBox.Show("Mã giảm giá này đã hết lượt sử dụng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    trann.Rollback();
                                    return;
                                }
                            }
                        }
                    }
                    string sqlInsert = @"INSERT INTO HoaDon (MaHD,NgayMH,PTTT,MaNV,MaKH,MaGiam) VALUES (@mahd, @ngay,@pttt,@manv,@makh,@magiam)";
                    using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn, trann))
                    {
                        cmdInsert.Parameters.AddWithValue("@mahd", maHD);
                        cmdInsert.Parameters.AddWithValue("@ngay", ngayMua);
                        cmdInsert.Parameters.AddWithValue("@pttt", phuongthucTT);
                        cmdInsert.Parameters.AddWithValue("@manv", maNV);
                        cmdInsert.Parameters.AddWithValue("@makh", maKH);
                        cmdInsert.Parameters.AddWithValue("@magiam", string.IsNullOrEmpty(maGiamGia) ? (object)DBNull.Value : maGiamGia);
                        cmdInsert.ExecuteNonQuery();
                    }
                    if (!string.IsNullOrEmpty(maGiamGia))
                    {
                        string sqlUpdateGG = "update MaGiamGia set SoLanDaDung = ISNULL(SoLanDaDung,0) + 1 where MaGiam = @MaGiam";
                        using (SqlCommand cmdUpGG = new SqlCommand(sqlUpdateGG, conn, trann))
                        {
                            cmdUpGG.Parameters.AddWithValue("@MaGiam", maGiamGia);
                            cmdUpGG.ExecuteNonQuery();
                        }
                    }
                    trann.Commit();
                    MessageBox.Show("Thêm hoá đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHoaDon();
                    LamMoiForm();

                    //Gợi ý thêm chi tiết hoá đơn
                    DialogResult result = MessageBox.Show("Bạn có muốn thêm chi tiết hoá đơn cho hoá đơn này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        FormThemCTHD fCTHD = new FormThemCTHD(maHD);
                        if (fCTHD.ShowDialog() == DialogResult.OK)
                        {
                            LoadChiTietHoaDon(maHD);
                        }
                    }
                }
                catch (Exception ex)
                {
                    trann.Rollback();
                    MessageBox.Show("Đã có lỗi xẩy ra " + ex.Message);
                }
             }
        }  

        private void button1_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                try
                {
                    conn.Open();

                    // Kiểm tra hóa đơn có tồn tại không
                    string checkSql = "SELECT COUNT(*) FROM HoaDon WHERE MaHD = @mahd";
                    SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("@mahd", maHD);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show("Hóa đơn không tồn tại hoặc đã bị xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Kiểm tra số lượng chi tiết hóa đơn
                    string countDetailSql = "SELECT COUNT(*) FROM CTHoaDon WHERE MaHD = @mahd";
                    SqlCommand countDetailCmd = new SqlCommand(countDetailSql, conn);
                    countDetailCmd.Parameters.AddWithValue("@mahd", maHD);
                    int detailCount = (int)countDetailCmd.ExecuteScalar();

                    // Tạo thông báo xác nhận chi tiết
                    string confirmMsg = detailCount > 0
                        ? $"Bạn có chắc chắn muốn xóa hóa đơn {maHD} không?\n" +
                          $"Dữ liệu này bao gồm {detailCount} sản phẩm sẽ bị xóa vĩnh viễn!\n\n" +
                          "⚠️ Hành động này không thể hoàn tác!"
                        : $"Bạn có chắc chắn muốn xóa hóa đơn {maHD} không?\n" +
                          "⚠️ Hành động này không thể hoàn tác!";

                    DialogResult result = MessageBox.Show(confirmMsg, "⚠️ Xác nhận xóa",
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Bắt đầu transaction
                        SqlTransaction tran = conn.BeginTransaction();

                        try
                        {
                            int deletedDetails = 0;
                            int deletedInvoice = 0;

                            // Xóa chi tiết hóa đơn trước (nếu có)
                            if (detailCount > 0)
                            {
                                SqlCommand cmdCT = new SqlCommand("DELETE FROM CTHoaDon WHERE MaHD = @mahd", conn, tran);
                                cmdCT.Parameters.AddWithValue("@mahd", maHD);
                                deletedDetails = cmdCT.ExecuteNonQuery();
                            }

                            // Xóa hóa đơn
                            SqlCommand cmdHD = new SqlCommand("DELETE FROM HoaDon WHERE MaHD = @mahd", conn, tran);
                            cmdHD.Parameters.AddWithValue("@mahd", maHD);
                            deletedInvoice = cmdHD.ExecuteNonQuery();

                            // Kiểm tra kết quả
                            if (deletedInvoice == 0)
                            {
                                tran.Rollback();
                                MessageBox.Show("Không thể xóa hóa đơn. Hóa đơn có thể đã bị xóa bởi người khác!",
                                              "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            // Commit transaction
                            tran.Commit();

                            // Thông báo thành công với thông tin chi tiết
                            string successMsg = $"✅ Xóa hóa đơn {maHD} thành công!";
                            if (deletedDetails > 0)
                            {
                                successMsg += $"\n📋 Đã xóa {deletedDetails} chi tiết sản phẩm";
                            }

                            MessageBox.Show(successMsg, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh dữ liệu
                            LoadHoaDon();
                            LamMoiForm();
                        }
                        catch (SqlException sqlEx)
                        {
                            // Rollback nếu có lỗi
                            tran.Rollback();

                            string errorMsg = "";
                            switch (sqlEx.Number)
                            {
                                case 547: // Foreign key constraint
                                    errorMsg = "Không thể xóa hóa đơn vì có dữ liệu liên quan trong hệ thống!\n" +
                                             "Hóa đơn này có thể đang được sử dụng ở nơi khác.";
                                    break;
                                case 2: // Timeout
                                    errorMsg = "Quá trình xóa bị timeout. Vui lòng thử lại!";
                                    break;
                                default:
                                    errorMsg = "Lỗi SQL khi xóa: " + sqlEx.Message;
                                    break;
                            }

                            MessageBox.Show(errorMsg, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        catch (Exception ex)
                        {
                            // Rollback nếu có lỗi không xác định
                            tran.Rollback();
                            MessageBox.Show("Lỗi không xác định khi xóa: " + ex.Message,
                                          "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối database: " + ex.Message,
                                  "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private HoaDonReportData LayDuLieuBaoCao(string maHD)
        {
            var data = new HoaDonReportData { MaHD = maHD };
            try
            {
                using (SqlConnection conn = KiemTraKetNoi.GetConnection())
                {
                    conn.Open();

                    string sqlHeader = @"
                        SELECT hd.NgayMH, hd.PTTT, kh.TenKH, nv.TenNV,
                               mg.LoaiGiam, mg.GiaTri AS GiaTriGiam
                        FROM HoaDon hd
                        LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                        LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                        LEFT JOIN MaGiamGia mg ON hd.MaGiam = mg.MaGiam
                        WHERE hd.MaHD = @mahd";

                    SqlCommand cmdHeader = new SqlCommand(sqlHeader, conn);
                    cmdHeader.Parameters.AddWithValue("@mahd", maHD);
                    using (SqlDataReader reader = cmdHeader.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            MessageBox.Show("Không tìm thấy hóa đơn này.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return null;
                        }

                        data.NgayMua = Convert.ToDateTime(reader["NgayMH"]).ToString("dd/MM/yyyy HH:mm");
                        data.PTTT = reader["PTTT"]?.ToString() ?? "N/A";
                        data.TenKhachHang = reader["TenKH"]?.ToString() ?? "Khách lẻ";
                        data.TenNhanVien = reader["TenNV"]?.ToString() ?? "N/A";

                        string loaiGiam = reader["LoaiGiam"]?.ToString();
                        decimal giaTriGiam = reader["GiaTriGiam"] != DBNull.Value ? Convert.ToDecimal(reader["GiaTriGiam"]) : 0;

                        reader.Close();

                        string sqlDetails = @"
                            SELECT ct.MaSP, sp.TenSP, ct.SoLuong, ct.DonGia, (ct.SoLuong * ct.DonGia) AS ThanhTien
                            FROM CTHoaDon ct
                            JOIN SanPham sp ON ct.MaSP = sp.MaSP
                            WHERE ct.MaHD = @mahd";
                        SqlDataAdapter daDetails = new SqlDataAdapter(sqlDetails, conn);
                        daDetails.SelectCommand.Parameters.AddWithValue("@mahd", maHD);
                        daDetails.Fill(data.ChiTietSanPham);

                        data.TongTienHang = data.ChiTietSanPham.AsEnumerable().Sum(row => row.Field<decimal?>("ThanhTien") ?? 0);
                        data.TongSoLuong = data.ChiTietSanPham.AsEnumerable().Sum(row => row.Field<int?>("SoLuong") ?? 0);

                        if (!string.IsNullOrEmpty(loaiGiam))
                        {
                            if (loaiGiam == "phantram")
                            {
                                data.TienGiam = Math.Round(data.TongTienHang * (giaTriGiam / 100), 0);
                                data.MoTaGiamGia = $"Giảm giá ({giaTriGiam}%)";
                            }
                            else if (loaiGiam == "sotien")
                            {
                                data.TienGiam = giaTriGiam;
                                data.MoTaGiamGia = "Giảm giá trực tiếp";
                            }
                            if (data.TienGiam > data.TongTienHang) data.TienGiam = data.TongTienHang;
                        }
                        else
                        {
                            data.TienGiam = 0;
                            data.MoTaGiamGia = "Không áp dụng";
                        }
                        data.TongThanhToan = data.TongTienHang - data.TienGiam;
                    }
                }
                return data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để tính tổng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HoaDonReportData data = LayDuLieuBaoCao(maHD);
            if (data == null) return; 

           
            string thongBao = $@"📄 Hóa đơn: {data.MaHD}
━━━━━━━━━━━━━━━━━━━━━━
🛒 Số lượng sản phẩm: {data.TongSoLuong}
💰 Tổng tiền hàng: {data.TongTienHang:N0} VNĐ
🏷️ {data.MoTaGiamGia}: -{data.TienGiam:N0} VNĐ
✅ Tổng thanh toán: {data.TongThanhToan:N0} VNĐ
━━━━━━━━━━━━━━━━━━━━━━
🕒 Ngày tính: {DateTime.Now:dd/MM/yyyy HH:mm}";

            MessageBox.Show(thongBao, "💵 Tính Tổng Tiền Hóa Đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }



        private void button6_Click(object sender, EventArgs e)
        {

        }



        private void dgvHoaDon_Click(object sender, EventArgs e)
        {
        }
        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value != null)
            {
                CapNhatThongTinTuDGV();
            }
        }

        private void CapNhatThongTinTuDGV()
        {
            if (dgvHoaDon.CurrentRow == null) return;

            try
            {
                DataGridViewRow row = dgvHoaDon.CurrentRow;

                // Mã hóa đơn
                txtMaHD.Text = row.Cells["MaHD"]?.Value?.ToString() ?? "";

                // Mã khách hàng
                var maKH = row.Cells["MaKH"]?.Value?.ToString();
                if (!string.IsNullOrEmpty(maKH))
                    cboMaKH.SelectedValue = maKH;

                // Mã nhân viên
                var maNV = row.Cells["MaNV"]?.Value?.ToString();
                if (!string.IsNullOrEmpty(maNV))
                    cboMaNV.SelectedValue = maNV;

                // Mã giảm giá
                txtMaGiamGia.Text = row.Cells["MaGiam"]?.Value?.ToString() ?? "";

                // Phương thức thanh toán
                txtPhuongThucTT.Text = row.Cells["PTTT"]?.Value?.ToString() ?? "";

                // Ngày mua hàng
                var ngayMuaStr = row.Cells["NgayMH"]?.Value?.ToString();
                if (DateTime.TryParse(ngayMuaStr, out DateTime ngayMua))
                {
                    dtpNgayMua.Value = ngayMua;
                }
                else
                {
                    dtpNgayMua.Value = DateTime.Now;
                }

                // Load chi tiết hóa đơn
                string maHD = txtMaHD.Text.Trim();
                if (!string.IsNullOrEmpty(maHD))
                {
                    LoadChiTietHoaDon(maHD);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật thông tin từ bảng Hóa Đơn: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemCTHD_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để thêm chi tiết.");
                return;
            }

            string maHD = dgvHoaDon.SelectedRows[0].Cells["MaHD"].Value.ToString();

            FormThemCTHD form = new FormThemCTHD(maHD);
            form.Text = "Thêm Chi Tiết Hóa Đơn";

            // ✅ Code ở đây của bạn đã đúng, nó sẽ hoạt động sau khi sửa FormThemCTHD
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadChiTietHoaDon(maHD); // Reload lại CTHD sau khi thêm
            }
        }

        private void btnSuaCTHD_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa.");
                return;
            }

            DataGridViewRow row = dgvChiTietHoaDon.SelectedRows[0];
            var formSua = new FormSuaCTHD(row);
            if (formSua.ShowDialog() == DialogResult.OK)
            {
                string maHD = row.Cells["MaHD"].Value.ToString();
                LoadChiTietHoaDon(maHD);
            }
        }

        private void btnXoaCTHD_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xoá.");
                return;
            }

            DataGridViewRow row = dgvChiTietHoaDon.SelectedRows[0];

            var formXoa = new FormXoaCTHD(row);
            if (formXoa.ShowDialog() == DialogResult.OK)
            {
                string maHD = dgvChiTietHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
                LoadChiTietHoaDon(maHD); // Gọi lại load chi tiết theo MaHD
            }

        }


        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void dgvChiTietHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void button7_Click(object sender, PrintPageEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
           
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            string maHD = txtMaHD.Text;
            HoaDonReportData data = LayDuLieuBaoCao(maHD);
            if (data == null)
            {
           
                e.Graphics.DrawString("Không thể tải dữ liệu cho hóa đơn " + maHD, new Font("Arial", 12), Brushes.Red, 50, 50);
                return;
            }

        
            Graphics g = e.Graphics;
            Font fontTieuDe = new Font("Arial", 20, FontStyle.Bold);
            Font fontPhu = new Font("Arial", 10, FontStyle.Italic);
            Font fontHeader = new Font("Arial", 14, FontStyle.Bold);
            Font fontNormal = new Font("Arial", 11);
            Font fontTable = new Font("Consolas", 10);
            SolidBrush brush = new SolidBrush(Color.Black);
            StringFormat canGiua = new StringFormat { Alignment = StringAlignment.Center };
            StringFormat canPhai = new StringFormat { Alignment = StringAlignment.Far };
            float y = 30, xLeft = 50, pageWidth = e.PageBounds.Width - (xLeft * 2);

            try
            {
           

                g.DrawString("BÁCH HÓA XANH", fontTieuDe, brush, new RectangleF(xLeft, y, pageWidth, 40), canGiua); y += 35;
                g.DrawString("Địa chỉ: 123 Đường Trần Hưng Đạo, TP. Nam Định", fontPhu, brush, new RectangleF(xLeft, y, pageWidth, 20), canGiua); y += 40;
                g.DrawString("HÓA ĐƠN BÁN HÀNG", fontHeader, brush, new RectangleF(xLeft, y, pageWidth, 30), canGiua); y += 35;

                g.DrawString($"Mã hóa đơn: {data.MaHD}", fontNormal, brush, xLeft, y);
                g.DrawString($"Ngày: {data.NgayMua}", fontNormal, brush, new RectangleF(xLeft, y, pageWidth, 25), canPhai); y += 25;
                g.DrawString($"Khách hàng: {data.TenKhachHang}", fontNormal, brush, xLeft, y); y += 25;
                g.DrawString($"Nhân viên: {data.TenNhanVien}", fontNormal, brush, xLeft, y); y += 35;

                g.DrawLine(Pens.Black, xLeft, y, xLeft + pageWidth, y); y += 10;

                float colTenSP_X = xLeft, colSL_X = xLeft + 400, colDonGia_X = xLeft + 480, colThanhTien_X = xLeft + 630;
                g.DrawString("Tên Sản Phẩm", fontTable, brush, colTenSP_X, y);
                g.DrawString("SL", fontTable, brush, colSL_X, y);
                g.DrawString("Đơn Giá", fontTable, brush, new RectangleF(colDonGia_X - 100, y, 100, 20), canPhai);
                g.DrawString("Thành Tiền", fontTable, brush, new RectangleF(colThanhTien_X - 100, y, 100, 20), canPhai); y += 20;
                g.DrawLine(Pens.Black, xLeft, y, xLeft + pageWidth, y); y += 10;

              
                foreach (DataRow row in data.ChiTietSanPham.Rows)
                {
                    g.DrawString(row["TenSP"].ToString(), fontTable, brush, new RectangleF(colTenSP_X, y, 390, 40));
                    g.DrawString(Convert.ToInt32(row["SoLuong"]).ToString(), fontTable, brush, colSL_X, y);
                    g.DrawString(Convert.ToDecimal(row["DonGia"]).ToString("N0"), fontTable, brush, new RectangleF(colDonGia_X - 100, y, 100, 20), canPhai);
                    g.DrawString(Convert.ToDecimal(row["ThanhTien"]).ToString("N0"), fontTable, brush, new RectangleF(colThanhTien_X - 100, y, 100, 20), canPhai);
                    y += 25;
                }

                
                y += 10;
                g.DrawLine(Pens.Black, xLeft + 350, y, xLeft + pageWidth, y); y += 10;
                g.DrawString("Tổng tiền hàng:", fontNormal, brush, xLeft + 350, y);
                g.DrawString($"{data.TongTienHang:N0} VND", fontNormal, brush, new RectangleF(xLeft, y, pageWidth, 25), canPhai); y += 25;
                g.DrawString($"{data.MoTaGiamGia}:", fontNormal, brush, xLeft + 350, y);
                g.DrawString($"-{data.TienGiam:N0} VND", fontNormal, brush, new RectangleF(xLeft, y, pageWidth, 25), canPhai); y += 25;
                g.DrawString("TỔNG THANH TOÁN:", fontHeader, brush, xLeft + 350, y);
                g.DrawString($"{data.TongThanhToan:N0} VND", fontHeader, brush, new RectangleF(xLeft, y, pageWidth, 30), canPhai); y += 40;

                g.DrawString("🎉 Cảm ơn quý khách đã mua sắm tại Bách Hóa Xanh! Hẹn gặp lại!", fontNormal, brush, new RectangleF(xLeft, y, pageWidth, 30), canGiua);
            }
            finally
            {
               
                fontTieuDe.Dispose(); fontPhu.Dispose(); fontHeader.Dispose(); fontNormal.Dispose();
                fontTable.Dispose(); brush.Dispose(); canGiua.Dispose(); canPhai.Dispose();
            }
        }

        private void Thoát_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xuất file Excel!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HoaDonReportData data = LayDuLieuBaoCao(maHD);
            if (data == null) return;

            string ngay = DateTime.Now.ToString("ddMMyyyy");
            string fileNameMacDinh = $"HoaDon_{data.MaHD}_{ngay}.xlsx";

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx", FileName = fileNameMacDinh, ValidateNames = true })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                       
                        using (var package = new ExcelPackage(new FileInfo(sfd.FileName)))
                        {
                            var ws = package.Workbook.Worksheets.Add("Hóa Đơn");

                            ws.Cells["A1:F1"].Merge = true;
                            ws.Cells["A1"].Value = "BÁCH HÓA XANH";
                            ws.Cells["A1"].Style.Font.Size = 20;
                            ws.Cells["A1"].Style.Font.Bold = true;
                            ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            ws.Cells["A2:F2"].Merge = true;
                            ws.Cells["A2"].Value = "Địa chỉ: 123 Trần Hưng Đạo, TP. Nam Định - Hotline: 1900.123.456";
                            ws.Cells["A2"].Style.Font.Italic = true;
                            ws.Cells["A2"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            ws.Cells["A4:F4"].Merge = true;
                            ws.Cells["A4"].Value = "HÓA ĐƠN BÁN HÀNG";
                            ws.Cells["A4"].Style.Font.Size = 16;
                            ws.Cells["A4"].Style.Font.Bold = true;
                            ws.Cells["A4"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                            ws.Cells["A6"].Value = "Mã HĐ:";
                            ws.Cells["B6"].Value = data.MaHD;
                            ws.Cells["A7"].Value = "Khách hàng:";
                            ws.Cells["B7"].Value = data.TenKhachHang;

                            ws.Cells["D6"].Value = "Ngày mua:";
                            ws.Cells["E6"].Value = data.NgayMua;
                            ws.Cells["D7"].Value = "Nhân viên:";
                            ws.Cells["E7"].Value = data.TenNhanVien;

                            ws.Cells["A9"].LoadFromDataTable(data.ChiTietSanPham, true);

                            var tableRange = ws.Cells[9, 1, 9 + data.ChiTietSanPham.Rows.Count, data.ChiTietSanPham.Columns.Count];
                            var table = ws.Tables.Add(tableRange, "ChiTietHoaDon");
                            table.ShowHeader = true;


                            ws.Column(3).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Column(4).Style.Numberformat.Format = "#,##0";
                            ws.Column(5).Style.Numberformat.Format = "#,##0";

                            int lastRow = tableRange.End.Row + 2;
                            ws.Cells[lastRow, 4].Value = "Tổng tiền hàng:";
                            ws.Cells[lastRow, 5].Value = data.TongTienHang;

                            ws.Cells[lastRow + 1, 4].Value = $"{data.MoTaGiamGia}:";
                            ws.Cells[lastRow + 1, 5].Value = data.TienGiam > 0 ? -data.TienGiam : 0;

                            ws.Cells[lastRow + 2, 4].Value = "Tổng thanh toán:";
                            ws.Cells[lastRow + 2, 5].Value = data.TongThanhToan;

                            var summaryStyle = ws.Cells[lastRow, 4, lastRow + 2, 4].Style;
                            summaryStyle.Font.Bold = true;
                            summaryStyle.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                            ws.Cells[lastRow, 5, lastRow + 2, 5].Style.Numberformat.Format = "#,##0 \"VND\"";
                            ws.Cells[lastRow + 2, 5].Style.Font.Bold = true;
                            ws.Cells[lastRow + 2, 5].Style.Font.Size = 14;

                            ws.Cells.AutoFitColumns();

                            package.Save();
                            MessageBox.Show($"Xuất file Excel thành công!\nĐường dẫn: {sfd.FileName}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi lưu file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnInFile_Click(object sender, EventArgs e)
        {
            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument1;
            preview.ShowDialog();
        }
    }
}

 
