using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public static class DatabaseHelper
    {
        // Ваш путь к базе данных
        private static string dbPath = @"C:\Users\Lenovo\Desktop\курсовая и практика\AIS_ZhilKomUchet\AIS_ZhilKomUchet\ZhilKomUchetDB.mdf";

        // Строка подключения
        private static string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={dbPath};Integrated Security=True;Connect Timeout=5";

        public static DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        public static object ExecuteScalar(string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                        return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static void ExecuteNonQuery(string query)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                        cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выполнения запроса:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // История изменений
        public static void LogChange(string username, string action, string table)
        {
            try
            {
                ExecuteNonQuery(@"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ChangeLog')
                    CREATE TABLE ChangeLog (
                        Id INT IDENTITY(1,1),
                        Username NVARCHAR(100),
                        Action NVARCHAR(200),
                        TableName NVARCHAR(100),
                        ChangeTime DATETIME DEFAULT GETDATE())");

                ExecuteNonQuery($"INSERT INTO ChangeLog (Username, Action, TableName) VALUES (N'{username.Replace("'", "''")}', N'{action.Replace("'", "''")}', N'{table}')");
            }
            catch { }
        }

        // Проверка должников
        public static int GetDebtorsCount()
        {
            object result = ExecuteScalar(@"SELECT COUNT(DISTINCT ApartmentId) FROM Charges WHERE IsPaid = 0 OR IsPaid IS NULL");
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}