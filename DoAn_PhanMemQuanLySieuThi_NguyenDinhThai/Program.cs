using OfficeOpenXml;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Thiết lập license context cho EPPlus (dùng cho mục đích phi thương mại)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new FormDangNhap());
        }
    }
}