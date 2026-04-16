using DataAccessLayer;
using DataTransferObjectLayer;
using MySqlConnector;
using System;

namespace DAL
{
    public class DangNhapDAL
    {
        DBConnection db = new DBConnection();

        public string KiemTraDangNhap(DangNhapDTO dto)
        {
            string user = null;

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT TenDangNhap
                    FROM taikhoan
                    WHERE TenDangNhap = @tk
                    AND MatKhau = @mk
                    LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@tk", dto.TenDangNhap);
                    cmd.Parameters.AddWithValue("@mk", dto.MatKhau);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        user = result.ToString();
                    }
                }
            }

            return user;
        }
    }
}