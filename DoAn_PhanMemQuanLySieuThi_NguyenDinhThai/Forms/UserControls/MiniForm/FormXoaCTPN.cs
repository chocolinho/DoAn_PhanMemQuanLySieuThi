using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.MiniForm
{
    public partial class FormXoaCTPN : Form
    {
        private string maPN;
        private string maSP;
        private int soLuong;

        public FormXoaCTPN(DataGridViewRow row)
        {
            InitializeComponent();

            maPN = row.Cells["MaPN"].Value?.ToString();
            maSP = row.Cells["MaSP"].Value?.ToString();
            soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);

            lblMaPN.Text = maPN;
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
                    // 1. Xoá chi tiết phiếu nhập
                    string sqlDel = "DELETE FROM CTPhieuNhap WHERE MaPN=@MaPN AND MaSP=@MaSP";
                    SqlCommand cmdDel = new SqlCommand(sqlDel, conn, tran);
                    cmdDel.Parameters.AddWithValue("@MaPN", maPN);
                    cmdDel.Parameters.AddWithValue("@MaSP", maSP);
                    cmdDel.ExecuteNonQuery();

                    // 2. Trừ SLTon của sản phẩm
                    string sqlTon = "UPDATE SanPham SET SLTon = SLTon - @SoLuong WHERE MaSP = @MaSP";
                    SqlCommand cmdTon = new SqlCommand(sqlTon, conn, tran);
                    cmdTon.Parameters.AddWithValue("@SoLuong", soLuong);
                    cmdTon.Parameters.AddWithValue("@MaSP", maSP);
                    cmdTon.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Đã xoá chi tiết phiếu nhập.", "Thành công");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi xoá: " + ex.Message, "Lỗi");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormXoaCTPN_Load(object sender, EventArgs e)
        {

        }
    }

}
