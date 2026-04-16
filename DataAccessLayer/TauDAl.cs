using MySqlConnector;
using System.Data;

namespace DataAccessLayer
{
    public class TauDAL
    {
        DBConnection db = new DBConnection();

        public DataTable GetAllTau()
        {
            // SỬA: Đổi TenTau thành LoaiTau (hoặc dùng alias)
            string sql = "SELECT MaTau, LoaiTau as TenTau FROM tau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Thêm phương thức lấy tàu theo mã (nếu cần)
        public DataRow GetTauById(string maTau)
        {
            string sql = "SELECT MaTau, LoaiTau FROM tau WHERE MaTau = @maTau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maTau", maTau);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    return dt.Rows[0];
                return null;
            }
        }
    }
}