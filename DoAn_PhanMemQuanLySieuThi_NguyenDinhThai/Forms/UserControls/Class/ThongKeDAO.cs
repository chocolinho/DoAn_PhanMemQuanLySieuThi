using DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.UserControls.statistics
{
    public class ThongKeDAO
    {
        // Thống kê doanh thu theo ngày - Chỉ hiển thị 2 cột: Ngày và Tổng tiền
        public static DataTable ThongKeTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
        SELECT 
            CONVERT(date, hd.NgayMH) AS Ngay, 
            SUM(ct.SoLuong * ct.DonGia) AS TongTien,
            COUNT(DISTINCT hd.MaHD) AS SoLuongHoaDon,
            SUM(ct.SoLuong) AS TongSoLuongSP
        FROM HoaDon hd
        JOIN CTHoaDon ct ON hd.MaHD = ct.MaHD
        WHERE hd.NgayMH BETWEEN @TuNgay AND @DenNgay
        GROUP BY CONVERT(date, hd.NgayMH)
        ORDER BY Ngay";

            SqlParameter[] parameters = {
        new SqlParameter("@TuNgay", tuNgay),
        new SqlParameter("@DenNgay", denNgay.AddDays(1).AddSeconds(-1))
    };

            return KiemTraKetNoi.ExecuteQuery(query, parameters);
        }

        // Thống kê doanh thu theo tháng - Hiển thị đủ 4 cột
        public static DataTable ThongKeTheoThang(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    FORMAT(hd.NgayMH, 'yyyy-MM') AS Thang,
                    SUM(ct.SoLuong * ct.DonGia) AS TongTien,
                    COUNT(DISTINCT hd.MaHD) AS SoLuongHoaDon,
                    SUM(ct.SoLuong) AS TongSoLuongSP
                FROM HoaDon hd
                JOIN CTHoaDon ct ON hd.MaHD = ct.MaHD
                WHERE hd.NgayMH BETWEEN @TuNgay AND @DenNgay
                GROUP BY FORMAT(hd.NgayMH, 'yyyy-MM')
                ORDER BY Thang";

            SqlParameter[] parameters = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay.AddDays(1).AddSeconds(-1))
            };

            return KiemTraKetNoi.ExecuteQuery(query, parameters);
        }

        // Thống kê sản phẩm bán chạy - Sắp xếp theo số lượng bán giảm dần
        public static DataTable SanPhamBanChay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT TOP 20
                    sp.TenSP, 
                    SUM(ct.SoLuong) AS SoLuongBan
                FROM HoaDon hd
                JOIN CTHoaDon ct ON hd.MaHD = ct.MaHD
                JOIN SanPham sp ON sp.MaSP = ct.MaSP
                WHERE hd.NgayMH BETWEEN @TuNgay AND @DenNgay
                GROUP BY sp.TenSP
                ORDER BY SoLuongBan DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay.AddDays(1).AddSeconds(-1))
            };

            return KiemTraKetNoi.ExecuteQuery(query, parameters);
        }

        // Tổng số lượng sản phẩm bán theo ngày
        public static DataTable SoLuongSanPhamBanTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    CONVERT(date, hd.NgayMH) AS Ngay, 
                    SUM(ct.SoLuong) AS SoLuong
                FROM HoaDon hd
                JOIN CTHoaDon ct ON hd.MaHD = ct.MaHD
                WHERE hd.NgayMH BETWEEN @TuNgay AND @DenNgay
                GROUP BY CONVERT(date, hd.NgayMH)
                ORDER BY Ngay";

            SqlParameter[] parameters = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay.AddDays(1).AddSeconds(-1))
            };

            return KiemTraKetNoi.ExecuteQuery(query, parameters);
        }

        // Số lượng hóa đơn theo ngày
        public static DataTable SoLuongHoaDonTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    CONVERT(date, NgayMH) AS Ngay, 
                    COUNT(*) AS SoLuongHD
                FROM HoaDon
                WHERE NgayMH BETWEEN @TuNgay AND @DenNgay
                GROUP BY CONVERT(date, NgayMH)
                ORDER BY Ngay";

            SqlParameter[] parameters = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay.AddDays(1).AddSeconds(-1))
            };

            return KiemTraKetNoi.ExecuteQuery(query, parameters);
        }

        // Thống kê tổng quan theo khoảng thời gian
        public static DataTable ThongKeTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    COUNT(DISTINCT hd.MaHD) as TongSoHoaDon,
                    SUM(ct.SoLuong) as TongSoLuongSP,
                    SUM(ct.SoLuong * ct.DonGia) as TongDoanhThu,
                    AVG(ct.SoLuong * ct.DonGia) as DoanhThuTrungBinh
                FROM HoaDon hd
                JOIN CTHoaDon ct ON hd.MaHD = ct.MaHD
                WHERE hd.NgayMH BETWEEN @TuNgay AND @DenNgay";

            SqlParameter[] parameters = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay.AddDays(1).AddSeconds(-1))
            };

            return KiemTraKetNoi.ExecuteQuery(query, parameters);
        }

        // Thống kê doanh thu theo danh mục sản phẩm
        public static DataTable DoanhThuTheoDanhMuc(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    dm.TenDanhMuc,
                    SUM(ct.SoLuong) as SoLuongBan,
                    SUM(ct.SoLuong * ct.DonGia) as DoanhThu,
                    COUNT(DISTINCT hd.MaHD) as SoHoaDon
                FROM HoaDon hd
                JOIN CTHoaDon ct ON hd.MaHD = ct.MaHD
                JOIN SanPham sp ON sp.MaSP = ct.MaSP
                JOIN DanhMuc dm ON dm.MaDanhMuc = sp.MaDanhMuc
                WHERE hd.NgayMH BETWEEN @TuNgay AND @DenNgay
                GROUP BY dm.TenDanhMuc
                ORDER BY DoanhThu DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay.AddDays(1).AddSeconds(-1))
            };

            return KiemTraKetNoi.ExecuteQuery(query, parameters);
        }
    }
}