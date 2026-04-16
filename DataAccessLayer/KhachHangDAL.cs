using DataTransferObjectLayer;
using MySqlConnector;
using System;
using System.Data;

namespace DataAccessLayer
{
    public class KhachHangDAL
    {
        DBConnection db = new DBConnection();

        // =========================
        // 1. LẤY TẤT CẢ KHÁCH HÀNG
        // =========================
        public DataTable GetAllKhachHang()
        {
            string query = @"
                SELECT MaKH, MaTK, HoVaTen, NgaySinh, Email, SoDienThoai, DiaChi, CanCuoc
                FROM khachhang";

            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // =========================
        // 2. LẤY THEO ID
        // =========================
        public DataRow GetById(int maKH)
        {
            string query = "SELECT * FROM khachhang WHERE MaKH = @MaKH";

            using (MySqlConnection conn = db.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaKH", maKH);

                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                    return dt.Rows[0];

                return null;
            }
        }

        // =========================
        // 3. THÊM
        // =========================
        public bool ThemKhachHang(KhachHangDTO kh)
        {
            string query = @"
                INSERT INTO khachhang
                (MaTK, HoVaTen, NgaySinh, Email, SoDienThoai, DiaChi, CanCuoc)
                VALUES
                (@MaTK, @HoVaTen, @NgaySinh, @Email, @SoDienThoai, @DiaChi, @CanCuoc)";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTK", kh.MaTK);
                cmd.Parameters.AddWithValue("@HoVaTen", kh.HoVaTen);
                cmd.Parameters.AddWithValue("@NgaySinh", kh.NgaySinh);
                cmd.Parameters.AddWithValue("@Email", kh.Email);
                cmd.Parameters.AddWithValue("@SoDienThoai", kh.SoDienThoai);
                cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
                cmd.Parameters.AddWithValue("@CanCuoc", kh.CanCuoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // =========================
        // 4. CẬP NHẬT
        // =========================
        public bool CapNhatKhachHang(KhachHangDTO kh)
        {
            string query = @"
                UPDATE khachhang
                SET MaTK=@MaTK,
                    HoVaTen=@HoVaTen,
                    NgaySinh=@NgaySinh,
                    Email=@Email,
                    SoDienThoai=@SoDienThoai,
                    DiaChi=@DiaChi,
                    CanCuoc=@CanCuoc
                WHERE MaKH=@MaKH";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
                cmd.Parameters.AddWithValue("@MaTK", kh.MaTK);
                cmd.Parameters.AddWithValue("@HoVaTen", kh.HoVaTen);
                cmd.Parameters.AddWithValue("@NgaySinh", kh.NgaySinh);
                cmd.Parameters.AddWithValue("@Email", kh.Email);
                cmd.Parameters.AddWithValue("@SoDienThoai", kh.SoDienThoai);
                cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
                cmd.Parameters.AddWithValue("@CanCuoc", kh.CanCuoc);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // =========================
        // 5. XÓA
        // =========================
        public bool XoaKhachHang(int maKH)
        {
            string query = "DELETE FROM khachhang WHERE MaKH=@MaKH";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaKH", maKH);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}