using MySqlConnector;

namespace DataAccessLayer
{
    public class DBConnection
    {
        private string connStr = "server=localhost;user=root;password=Cuong22122004@;database=qlybanvetau;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connStr);
        }
    }
}