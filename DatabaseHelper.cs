using System.Data.SqlClient;

namespace SinemaOtomasyon
{
    public static class DatabaseHelper
    {
        // Bağlantı dizesi - Senin sunucu adın ile
        private static string connectionString = @"Server=.\SQLEXPRESS01;Database=SinemaDB;Trusted_Connection=True;";

        /// <summary>
        /// Yeni bir SQL bağlantısı oluşturur
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        /// <summary>
        /// Bağlantıyı test eder
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı bağlantı hatası:\n{ex.Message}", "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// SELECT sorgusu çalıştırır ve SqlDataReader döndürür
        /// </summary>
        public static SqlDataReader ExecuteReader(string query, SqlConnection conn, params SqlParameter[] parameters)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            if (parameters != null)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteReader();
        }

        /// <summary>
        /// INSERT, UPDATE, DELETE sorguları için
        /// </summary>
        public static int ExecuteNonQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Tek bir değer döndüren sorgular için (COUNT, MAX, vb.)
        /// </summary>
        public static object? ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                return cmd.ExecuteScalar();
            }
        }
    }
}
