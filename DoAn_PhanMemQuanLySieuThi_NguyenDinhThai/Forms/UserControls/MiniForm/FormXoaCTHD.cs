using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormXoaCTHD : Form
    {
        private string maHD;
        private string maSP;
        private int soLuong;

        public FormXoaCTHD(DataGridViewRow row)
        {
            InitializeComponent();

            maHD = row.Cells["MaHD"].Value?.ToString();
            maSP = row.Cells["MaSP"].Value?.ToString();
            soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);

            lblMaHD.Text = maHD;
            lblMaSP.Text = maSP;
            lblSoLuong.Text = soLuong.ToString();
            lblDonGia.Text = row.Cells["DonGia"].Value?.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = KiemTraKetNoi.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1. Xoá chi tiết hoá đơn
                    string sqlDel = "DELETE FROM CTHoaDon WHERE MaHD = @MaHD AND MaSP = @MaSP";
                    SqlCommand cmdDel = new SqlCommand(sqlDel, conn, tran);
                    cmdDel.Parameters.AddWithValue("@MaHD", maHD);
                    cmdDel.Parameters.AddWithValue("@MaSP", maSP);
                    cmdDel.ExecuteNonQuery();

                    // 2. Cộng lại số lượng tồn
                    string sqlTon = "UPDATE SanPham SET SLTon = SLTon + @SoLuong WHERE MaSP = @MaSP";
                    SqlCommand cmdTon = new SqlCommand(sqlTon, conn, tran);
                    cmdTon.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdTon.Parameters.AddWithValue("@MaSP", maSP);
                    cmdTon.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Đã xoá chi tiết hoá đơn.", "Thành công");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi xoá: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormXoaCTHD_Load(object sender, EventArgs e)
        {

        }

        private void FormXoaCTHD_Load_1(object sender, EventArgs e)
        {

        }
    }
}
