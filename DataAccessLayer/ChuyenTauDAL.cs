using DataTransferObjectLayer;
using MySqlConnector;
using System;
using System.Data;
namespace DataAccessLayer
{
    public class ChuyenTauDAL
    {
        DBConnection db = new DBConnection();

        // ==============================
        // 1. LẤY TẤT CẢ CHUYẾN TÀU
        // Dùng cho ComboBox
        // ==============================
        public DataTable GetAllChuyenTau()
        {
            string query = @"
        SELECT 
    ct.MaChuyenTau,
    ct.MaTau,
    t.LoaiTau,
    ct.MaGaDi,
    g1.TenGa AS GaDi,
    ct.MaGaDen,
    g2.TenGa AS GaDen,
    ct.ThoiGianKhoiHanh,
    ct.ThoiGianDen
FROM chuyentau ct
JOIN tau t ON ct.MaTau = t.MaTau
JOIN gatau g1 ON ct.MaGaDi = g1.MaGa
JOIN gatau g2 ON ct.MaGaDen = g2.MaGa;
    ";

            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ==============================
        // 2. LẤY GIÁ VÉ THEO CHUYẾN
        // Dùng hiển thị txtGiaVe
        // ==============================
        public decimal GetGiaVe(string maChuyenTau)
        {
            string query = @"
                 SELECT GiaVe 
                 FROM veta 
                 WHERE MaChuyenTau = @ma";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maChuyenTau);

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    return 0;

                return Convert.ToDecimal(result);
            }
        }

        // ==============================
        // 3. LẤY CHI TIẾT CHUYẾN TÀU
        // (optional - dùng khi cần full info)
        // ==============================
        public DataRow GetChuyenTauById(string maChuyenTau)
        {
            string query = "SELECT * FROM chuyentau WHERE MaChuyenTau = @ma";

            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@ma", maChuyenTau);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    return dt.Rows[0];

                return null;
            }
        }

        // ==============================
        // 4. KIỂM TRA CHUYẾN TÀU CÓ TỒN TẠI KHÔNG
        // (dùng khi validate)
        // ==============================
        public bool CheckExists(string maChuyenTau)
        {
            string query = "SELECT COUNT(*) FROM chuyentau WHERE MaChuyenTau = @ma";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", maChuyenTau);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }
        // ==============================
        // 5. THÊM CHUYẾN TÀU
        // ==============================
       

public bool ThemChuyenTau(ChuyenTauDTO ct)
    {
        string query = @"INSERT INTO chuyentau
    (MaChuyenTau, MaTau, MaGaDi, MaGaDen, ThoiGianKhoiHanh, ThoiGianDen)
    VALUES (@ma, @matau, @gadi, @gaden, @tgdi, @tgden)";

        using (MySqlConnection conn = db.GetConnection())
        {
            conn.Open();
            MySqlCommand cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@ma", ct.MaChuyenTau);
            cmd.Parameters.AddWithValue("@matau", ct.MaTau);
            cmd.Parameters.AddWithValue("@gadi", ct.MaGaDi);
            cmd.Parameters.AddWithValue("@gaden", ct.MaGaDen);
            cmd.Parameters.AddWithValue("@tgdi", ct.ThoiGianKhoiHanh);
            cmd.Parameters.AddWithValue("@tgden", ct.ThoiGianDen);

            return cmd.ExecuteNonQuery() > 0;
        }
    }

        // ==============================
        // 6. CẬP NHẬT
        // ==============================
        public bool CapNhatChuyenTau(ChuyenTauDTO ct)
        {
            string query = @"UPDATE chuyentau 
SET MaTau=@matau,
    MaGaDi=@gadi,
    MaGaDen=@gaden,
    ThoiGianKhoiHanh=@tgdi,
    ThoiGianDen=@tgden
WHERE MaChuyenTau=@ma";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ma", ct.MaChuyenTau);
                cmd.Parameters.AddWithValue("@matau", ct.MaTau);
                cmd.Parameters.AddWithValue("@gadi", ct.MaGaDi);
                cmd.Parameters.AddWithValue("@gaden", ct.MaGaDen);
                cmd.Parameters.AddWithValue("@tgdi", ct.ThoiGianKhoiHanh);
                cmd.Parameters.AddWithValue("@tgden", ct.ThoiGianDen);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ==============================
        // 7. XOÁ
        // ==============================
        public bool XoaChuyenTau(string ma)
        {
            string query = "DELETE FROM chuyentau WHERE MaChuyenTau=@ma";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ma", ma);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}