using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormXoaCTPX : Form
    {
        private string maPX;
        private string maSP;
        private int soLuong;

        public FormXoaCTPX(DataGridViewRow row)
        {
            InitializeComponent();

            maPX = row.Cells["MaPX"].Value?.ToString();
            maSP = row.Cells["MaSP"].Value?.ToString();
            soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);

            lblMaPX.Text = maPX;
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
                    // 1. Xoá chi tiết phiếu xuất
                    string sqlDel = "DELETE FROM CTPhieuXuat WHERE MaPX=@MaPX AND MaSP=@MaSP";
                    SqlCommand cmdDel = new SqlCommand(sqlDel, conn, tran);
                    cmdDel.Parameters.AddWithValue("@MaPX", maPX);
                    cmdDel.Parameters.AddWithValue("@MaSP", maSP);
                    cmdDel.ExecuteNonQuery();

                    // 2. Cộng lại tồn kho
                    string sqlTon = "UPDATE SanPham SET SLTon = SLTon + @SoLuong WHERE MaSP = @MaSP";
                    SqlCommand cmdTon = new SqlCommand(sqlTon, conn, tran);
                    cmdTon.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdTon.Parameters.AddWithValue("@MaSP", maSP);
                    cmdTon.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Đã xoá chi tiết phiếu xuất.", "Thành công");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi xoá: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
