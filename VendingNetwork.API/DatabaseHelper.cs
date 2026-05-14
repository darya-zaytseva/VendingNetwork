using MySql.Data.MySqlClient;
namespace VendingNetwork.API
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Server=localhost;Database=VendingNetwork;User ID=root;Password=yynao-YAY22;";
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}