using Microsoft.Data.SqlClient;

namespace WinForms.DAL
{
    public static class Db
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=StudyPlannerDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection Open()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }
    }
}