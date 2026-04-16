using MySqlConnector;

namespace DataAccessLayer
{
    public class DBConnection
    {
        private string connStr = "Server=localhost;Port=3306;Database=qlybanvetau;Uid=root;Pwd=123456;Charset=utf8;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connStr);
        }
    }
}