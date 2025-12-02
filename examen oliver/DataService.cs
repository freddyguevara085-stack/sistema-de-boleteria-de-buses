using System;
using System.Configuration;
using System.Data.SqlClient;

namespace ExamenOliver
{
    public class DataService
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["RegistroEstudiantesDB"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
