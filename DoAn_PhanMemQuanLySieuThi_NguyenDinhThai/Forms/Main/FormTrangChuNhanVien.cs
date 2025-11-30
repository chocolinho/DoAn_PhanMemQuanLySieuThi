using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    public partial class FormTrangChuNhanVien : Form
    {
        public FormTrangChuNhanVien()
        {
            InitializeComponent();
        }

        private void FormTrangChuNhanVien_Load(object sender, EventArgs e)
        {

        }



        private void btnSanPham_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ucSanPham uc = new ucSanPham();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }



        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ucKhachHang uc = new ucKhachHang();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ucLoaiSanPham uc = new ucLoaiSanPham();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }


        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {

            panelMain.Controls.Clear();
            ucNhaCungCap uc = new ucNhaCungCap();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }

        private void btnPhieuNhap_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ucPhieuNhap uc = new ucPhieuNhap();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ucHoaDon uc = new ucHoaDon();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide(); 
                FormDangNhap login = new FormDangNhap();
                login.Show();
            }
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ucDoiMatKhau uc = new ucDoiMatKhau();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }

        private void btnPhieuXuat_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            ucPhieuXuat uc = new ucPhieuXuat();
            uc.Dock = DockStyle.Fill;
            panelMain.Controls.Add(uc);
        }
    }
}
