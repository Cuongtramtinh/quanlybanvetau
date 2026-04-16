using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataAccessLayer
{
    public class GaDAL
    {
        DBConnection db = new DBConnection();

        public DataTable GetAllGa()
        {
            string query = "SELECT MaGa, TenGa, DiaChiGa FROM gatau";

            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }

}
