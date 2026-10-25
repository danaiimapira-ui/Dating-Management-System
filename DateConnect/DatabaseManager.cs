using Microsoft.Data.SqlClient;

namespace DateConnect.Database
{
    public class DatabaseManager
    {
        private readonly string connectionString = @"Server=localhost;Database=DateConnectDB;Integrated Security=True;TrustServerCertificate=True;";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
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








