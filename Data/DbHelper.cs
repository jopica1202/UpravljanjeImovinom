using Microsoft.Data.SqlClient;
using System.Configuration;

namespace UpravljanjeImovinom.Data
{
    public static class DbHelper
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["SamostalniProjekat"]?.ConnectionString
            ?? @"Server=.\SQLEXPRESS;Database=SamostalniProjekat;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
