using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DoAn_PhanMemQuanLySieuThi_NguyenDinhThai.Forms.DataAccess
{
    public class KiemTraKetNoi
    {
        public static string connectionString = @"Data Source=DTHAIS\MSSQLSERVER04;Initial Catalog=QLSieuThi;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[] param = null)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (param != null)
                        {
                            cmd.Parameters.AddRange(param);
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }
                catch (Exception ex)
                {
                    // Bạn có thể hiển thị MessageBox ở đây nếu muốn thông báo lỗi
                    throw new Exception("Lỗi truy vấn dữ liệu: " + ex.Message);
                }
            }

            return dt;
        }
    }
}
