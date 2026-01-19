using System.Data.SqlClient;

namespace StudentManagementSystem.DAL
{
    public static class DbConnection
    {
        // Connection string points to your new Event database
        private static readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=Event;Integrated Security=True;MultipleActiveResultSets=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
