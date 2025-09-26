using System;
using System.Data.SqlClient;

namespace CRUDCLIENTES
{
    public class DatabaseConnection
    {
        // Cadena de conexión para tu base de datos
        private static string connectionString = @"Server=LAB1502-024\SQLEXPRESS;Database=Neptuno;User Id=userHugo;Password=user;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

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
                System.Windows.MessageBox.Show($"Error de conexión: {ex.Message}", "Error de Conexión",
                                             System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
                return false;
            }
        }
    }
}