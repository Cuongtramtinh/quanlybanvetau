using DataTransferObjectLayer;
using System;
using System.Data;
using MySqlConnector;

namespace DataAccessLayer
{
    public class VeTauDAL
    {
        DBConnection db = new DBConnection();

        // ================== CHECK TỒN TẠI ==================
        public bool KiemTraTonTai(int maVeTau)
        {
            string sql = "SELECT COUNT(*) FROM vetau WHERE MaVeTau=@MaVeTau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaVeTau", maVeTau);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // ================== CHECK GHẾ TRỐNG ==================
        public bool GheConTrong(int maGhe, int maChuyenTau, int maVeTau = 0)
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM vetau 
                WHERE MaGhe = @ghe 
                AND MaChuyenTau = @chuyen
                AND (@ve = 0 OR MaVeTau <> @ve)";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ghe", maGhe);
                cmd.Parameters.AddWithValue("@chuyen", maChuyenTau);
                cmd.Parameters.AddWithValue("@ve", maVeTau);

                return Convert.ToInt32(cmd.ExecuteScalar()) == 0;
            }
        }
        // ================== TÍNH DOANH THU ==================
        public decimal TinhDoanhThu(DateTime tuNgay, DateTime denNgay, string trangThai)
        {
            string sql = @"
                SELECT COALESCE(SUM(gv.GiaTien), 0)
                FROM vetau vt
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE vt.NgayDatVe BETWEEN @TuNgay AND @DenNgay";

            if (!string.IsNullOrWhiteSpace(trangThai))
                sql += " AND vt.TrangThai = @TrangThai";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.AddDays(1));

                if (!string.IsNullOrWhiteSpace(trangThai))
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                object result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
        }

        // ================== GET VÉ THEO TRẠNG THÁI ==================
        public DataTable GetVeByTrangThai(string trangThai)
        {
            string sql = @"
                SELECT 
                    vt.MaVeTau,
                    vt.MaKH,
                    kh.HoVaTen,
                    kh.SoDienThoai,
                    kh.CanCuoc,
                    vt.MaChuyenTau,
                    vt.MaGhe,
                    vt.NgayDatVe,
                    vt.SoLuong,
                    vt.TrangThai,
                    COALESCE(gv.GiaTien, 0) as GiaTien,
                    g.LoaiGhe,
                    g.TenGhe
                FROM vetau vt
                JOIN khachhang kh ON vt.MaKH = kh.MaKH
                JOIN ghetau g ON vt.MaGhe = g.MaGhe
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE vt.TrangThai = @TrangThai
                ORDER BY vt.NgayDatVe DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TrangThai", trangThai);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== GET VÉ THEO KHÁCH HÀNG VÀ TRẠNG THÁI ==================
        public DataTable GetVeByKhachHangAndTrangThai(int maKH, string trangThai)
        {
            string sql = @"
                SELECT 
                    vt.MaVeTau,
                    vt.MaKH,
                    kh.HoVaTen,
                    kh.SoDienThoai,
                    kh.CanCuoc,
                    vt.MaChuyenTau,
                    vt.MaGhe,
                    vt.NgayDatVe,
                    vt.SoLuong,
                    vt.TrangThai,
                    COALESCE(gv.GiaTien, 0) as GiaTien,
                    g.LoaiGhe,
                    g.TenGhe
                FROM vetau vt
                JOIN khachhang kh ON vt.MaKH = kh.MaKH
                JOIN ghetau g ON vt.MaGhe = g.MaGhe
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE vt.MaKH = @maKH";

            if (!string.IsNullOrWhiteSpace(trangThai))
                sql += " AND vt.TrangThai = @TrangThai";

            sql += " ORDER BY vt.NgayDatVe DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maKH", maKH);
                if (!string.IsNullOrWhiteSpace(trangThai))
                    da.SelectCommand.Parameters.AddWithValue("@TrangThai", trangThai);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== GET VÉ THEO CHUYẾN TÀU ==================
        public DataTable GetVeByChuyenTau(int maChuyenTau)
        {
            string sql = @"
                SELECT 
                    vt.MaVeTau,
                    vt.MaKH,
                    kh.HoVaTen,
                    kh.SoDienThoai,
                    vt.MaGhe,
                    vt.NgayDatVe,
                    vt.TrangThai,
                    COALESCE(gv.GiaTien, 0) as GiaTien,
                    g.LoaiGhe,
                    g.TenGhe
                FROM vetau vt
                JOIN khachhang kh ON vt.MaKH = kh.MaKH
                JOIN ghetau g ON vt.MaGhe = g.MaGhe
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE vt.MaChuyenTau = @maChuyenTau
                ORDER BY vt.NgayDatVe DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maChuyenTau", maChuyenTau);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== TÌM KIẾM VÉ ==================
        public DataTable TimVe(string maChuyenTau, string tenKhachHang)
        {
            string sql = @"
                SELECT 
                    vt.MaVeTau,
                    vt.MaKH,
                    kh.HoVaTen,
                    kh.SoDienThoai,
                    kh.CanCuoc,
                    vt.MaChuyenTau,
                    vt.MaGhe,
                    vt.NgayDatVe,
                    vt.TrangThai,
                    COALESCE(gv.GiaTien, 0) as GiaTien,
                    g.LoaiGhe,
                    g.TenGhe
                FROM vetau vt
                JOIN khachhang kh ON vt.MaKH = kh.MaKH
                JOIN ghetau g ON vt.MaGhe = g.MaGhe
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(maChuyenTau))
                sql += " AND vt.MaChuyenTau LIKE @MaChuyenTau";

            if (!string.IsNullOrWhiteSpace(tenKhachHang))
                sql += " AND kh.HoVaTen LIKE @TenKhachHang";

            sql += " ORDER BY vt.NgayDatVe DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);

                if (!string.IsNullOrWhiteSpace(maChuyenTau))
                    da.SelectCommand.Parameters.AddWithValue("@MaChuyenTau", "%" + maChuyenTau + "%");

                if (!string.IsNullOrWhiteSpace(tenKhachHang))
                    da.SelectCommand.Parameters.AddWithValue("@TenKhachHang", "%" + tenKhachHang + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== TÌM KIẾM VÉ NÂNG CAO ==================
        public DataTable TimVeNangCao(string maChuyenTau, string tenKhachHang, string trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            string sql = @"
                SELECT 
                    vt.MaVeTau,
                    vt.MaKH,
                    kh.HoVaTen,
                    kh.SoDienThoai,
                    kh.CanCuoc,
                    vt.MaChuyenTau,
                    vt.MaGhe,
                    vt.NgayDatVe,
                    vt.TrangThai,
                    COALESCE(gv.GiaTien, 0) as GiaTien,
                    g.LoaiGhe,
                    g.TenGhe
                FROM vetau vt
                JOIN khachhang kh ON vt.MaKH = kh.MaKH
                JOIN ghetau g ON vt.MaGhe = g.MaGhe
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(maChuyenTau))
                sql += " AND vt.MaChuyenTau LIKE @MaChuyenTau";

            if (!string.IsNullOrWhiteSpace(tenKhachHang))
                sql += " AND kh.HoVaTen LIKE @TenKhachHang";

            if (!string.IsNullOrWhiteSpace(trangThai))
                sql += " AND vt.TrangThai = @TrangThai";

            if (tuNgay.HasValue)
                sql += " AND vt.NgayDatVe >= @TuNgay";

            if (denNgay.HasValue)
                sql += " AND vt.NgayDatVe <= @DenNgay";

            sql += " ORDER BY vt.NgayDatVe DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);

                if (!string.IsNullOrWhiteSpace(maChuyenTau))
                    da.SelectCommand.Parameters.AddWithValue("@MaChuyenTau", "%" + maChuyenTau + "%");

                if (!string.IsNullOrWhiteSpace(tenKhachHang))
                    da.SelectCommand.Parameters.AddWithValue("@TenKhachHang", "%" + tenKhachHang + "%");

                if (!string.IsNullOrWhiteSpace(trangThai))
                    da.SelectCommand.Parameters.AddWithValue("@TrangThai", trangThai);

                if (tuNgay.HasValue)
                    da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Value);

                if (denNgay.HasValue)
                    da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Value.AddDays(1));

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== TÍNH DOANH THU THEO CHUYẾN TÀU ==================
        public decimal TinhDoanhThuTheoChuyenTau(int maChuyenTau, string trangThai)
        {
            string sql = @"
                SELECT COALESCE(SUM(gv.GiaTien), 0)
                FROM vetau vt
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE vt.MaChuyenTau = @MaChuyenTau";

            if (!string.IsNullOrWhiteSpace(trangThai))
                sql += " AND vt.TrangThai = @TrangThai";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaChuyenTau", maChuyenTau);

                if (!string.IsNullOrWhiteSpace(trangThai))
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                object result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
        }

        // ================== LẤY BÁO CÁO DOANH THU CHI TIẾT ==================
        public DataTable GetBaoCaoDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT 
                    DATE(vt.NgayDatVe) as Ngay,
                    COUNT(vt.MaVeTau) as SoLuongVe,
                    COALESCE(SUM(gv.GiaTien), 0) as DoanhThu,
                    SUM(CASE WHEN vt.TrangThai = 'Đã đặt' THEN 1 ELSE 0 END) as DaDat,
                    SUM(CASE WHEN vt.TrangThai = 'Đã hủy' THEN 1 ELSE 0 END) as DaHuy,
                    SUM(CASE WHEN vt.TrangThai = 'Đã sử dụng' THEN 1 ELSE 0 END) as DaSuDung
                FROM vetau vt
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE vt.NgayDatVe BETWEEN @TuNgay AND @DenNgay
                GROUP BY DATE(vt.NgayDatVe)
                ORDER BY Ngay DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.AddDays(1));
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== THỐNG KÊ SỐ LƯỢNG VÉ THEO TRẠNG THÁI ==================
        public DataTable ThongKeVeTheoTrangThai()
        {
            string sql = @"
                SELECT 
                    TrangThai,
                    COUNT(*) as SoLuong,
                    COALESCE(SUM(gv.GiaTien), 0) as TongTien
                FROM vetau vt
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                GROUP BY TrangThai";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== LẤY THÔNG TIN VÉ THEO MÃ ==================
        public DataTable GetVeByMa(int maVeTau)
        {
            string sql = @"
                SELECT 
                    vt.MaVeTau,
                    vt.MaKH,
                    kh.HoVaTen,
                    kh.SoDienThoai,
                    vt.MaChuyenTau,
                    vt.MaGhe,
                    vt.NgayDatVe,
                    vt.TrangThai,
                    COALESCE(gv.GiaTien, 0) as GiaTien,
                    g.LoaiGhe,
                    g.TenGhe
                FROM vetau vt
                JOIN khachhang kh ON vt.MaKH = kh.MaKH
                JOIN ghetau g ON vt.MaGhe = g.MaGhe
                LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
                WHERE vt.MaVeTau = @MaVeTau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaVeTau", maVeTau);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== ADD ==================
        public bool ThemVe(VeTauDTO ve)
        {
            string sql = @"
                INSERT INTO vetau 
                (MaKH, MaChuyenTau, MaGhe, NgayDatVe, SoLuong, TrangThai)
                VALUES (@MaKH, @MaChuyenTau, @MaGhe, @NgayDatVe, @SoLuong, @TrangThai)";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaKH", ve.MaKH);
                cmd.Parameters.AddWithValue("@MaChuyenTau", ve.MaChuyenTau);
                cmd.Parameters.AddWithValue("@MaGhe", ve.MaGhe);
                cmd.Parameters.AddWithValue("@NgayDatVe", ve.NgayDatVe);
                cmd.Parameters.AddWithValue("@SoLuong", ve.SoLuong);
                cmd.Parameters.AddWithValue("@TrangThai", ve.TrangThai ?? "Đã đặt");

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ================== UPDATE ==================
        public bool CapNhatVe(VeTauDTO ve)
        {
            string sql = @"
                UPDATE vetau SET
                    MaKH=@MaKH,
                    MaChuyenTau=@MaChuyenTau,
                    MaGhe=@MaGhe,
                    NgayDatVe=@NgayDatVe,
                    SoLuong=@SoLuong,
                    TrangThai=@TrangThai
                WHERE MaVeTau=@MaVeTau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@MaVeTau", ve.MaVeTau);
                cmd.Parameters.AddWithValue("@MaKH", ve.MaKH);
                cmd.Parameters.AddWithValue("@MaChuyenTau", ve.MaChuyenTau);
                cmd.Parameters.AddWithValue("@MaGhe", ve.MaGhe);
                cmd.Parameters.AddWithValue("@NgayDatVe", ve.NgayDatVe);
                cmd.Parameters.AddWithValue("@SoLuong", ve.SoLuong);
                cmd.Parameters.AddWithValue("@TrangThai", ve.TrangThai ?? "Đã đặt");

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ================== UPDATE TRẠNG THÁI VÉ ==================
        public bool CapNhatTrangThaiVe(int maVeTau, string trangThai)
        {
            string sql = "UPDATE vetau SET TrangThai = @TrangThai WHERE MaVeTau = @MaVeTau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@MaVeTau", maVeTau);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // ================== DELETE ==================
        public bool XoaVe(int maVeTau)
        {
            string sql = "DELETE FROM vetau WHERE MaVeTau=@MaVeTau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaVeTau", maVeTau);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
        // ================== GET ALL ==================
        public DataTable GetAllVe()
        {
            string sql = @"
        SELECT 
            vt.MaVeTau,
            vt.MaKH,
            kh.HoVaTen,
            kh.SoDienThoai,
            kh.CanCuoc,
            vt.MaChuyenTau,
            vt.MaGhe,
            vt.NgayDatVe,
            vt.SoLuong,
            vt.TrangThai,
            COALESCE(gv.GiaTien, 0) as GiaTien,
            g.LoaiGhe,
            g.TenGhe,
            tau.LoaiTau,
            gaDi.TenGa as TenGaDi,
            gaDen.TenGa as TenGaDen,
            ct.ThoiGianKhoiHanh,
            ct.ThoiGianDen
        FROM vetau vt
        JOIN khachhang kh ON vt.MaKH = kh.MaKH
        JOIN chuyentau ct ON vt.MaChuyenTau = ct.MaChuyenTau
        JOIN tau ON ct.MaTau = tau.MaTau
        JOIN ghetau g ON vt.MaGhe = g.MaGhe
        JOIN gatau gaDi ON ct.MaGaDi = gaDi.MaGa
        JOIN gatau gaDen ON ct.MaGaDen = gaDen.MaGa
        LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
        ORDER BY vt.NgayDatVe DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== GET VÉ THEO KHÁCH HÀNG ==================
        public DataTable GetVeByKhachHang(int maKH)
        {
            string sql = @"
        SELECT 
            vt.MaVeTau,
            vt.MaKH,
            kh.HoVaTen,
            kh.SoDienThoai,
            kh.CanCuoc,
            vt.MaChuyenTau,
            vt.MaGhe,
            vt.NgayDatVe,
            vt.SoLuong,
            vt.TrangThai,
            COALESCE(gv.GiaTien, 0) as GiaTien,
            g.LoaiGhe,
            g.TenGhe,
            tau.LoaiTau,
            gaDi.TenGa as TenGaDi,
            gaDen.TenGa as TenGaDen,
            ct.ThoiGianKhoiHanh,
            ct.ThoiGianDen
        FROM vetau vt
        JOIN khachhang kh ON vt.MaKH = kh.MaKH
        JOIN chuyentau ct ON vt.MaChuyenTau = ct.MaChuyenTau
        JOIN tau ON ct.MaTau = tau.MaTau
        JOIN ghetau g ON vt.MaGhe = g.MaGhe
        JOIN gatau gaDi ON ct.MaGaDi = gaDi.MaGa
        JOIN gatau gaDen ON ct.MaGaDen = gaDen.MaGa
        LEFT JOIN giave gv ON gv.MaChuyenTau = vt.MaChuyenTau AND gv.MaGhe = vt.MaGhe
        WHERE vt.MaKH = @maKH
        ORDER BY vt.NgayDatVe DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maKH", maKH);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        // ================== GET GIÁ VÉ THEO MÃ GHẾ ==================
        public decimal GetGiaVe(int maChuyenTau, int maGhe)
        {
            string sql = @"
                SELECT GiaTien 
                FROM giave 
                WHERE MaChuyenTau = @ma AND MaGhe = @ghe";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", maChuyenTau);
                cmd.Parameters.AddWithValue("@ghe", maGhe);

                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? 0 : Convert.ToDecimal(kq);
            }
        }

        // ================== GET GIÁ VÉ THEO LOẠI GHẾ ==================
        public decimal GetGiaVeByLoaiGhe(int maChuyenTau, string loaiGhe)
        {
            string sql = @"
                SELECT DISTINCT gv.GiaTien 
                FROM giave gv
                JOIN ghetau g ON gv.MaGhe = g.MaGhe
                WHERE gv.MaChuyenTau = @maChuyen 
                AND g.LoaiGhe = @loaiGhe
                LIMIT 1";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maChuyen", maChuyenTau);
                cmd.Parameters.AddWithValue("@loaiGhe", loaiGhe);

                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? 0 : Convert.ToDecimal(kq);
            }
        }

        // ================== LẤY MÃ KHÁCH HÀNG ==================
        public int GetMaKH(string sdt)
        {
            string sql = "SELECT MaKH FROM khachhang WHERE SoDienThoai = @sdt";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@sdt", sdt);

                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? -1 : Convert.ToInt32(kq);
            }
        }

        // ================== LẤY THÔNG TIN KHÁCH HÀNG THEO SĐT ==================
        public DataTable GetThongTinKhachHang(string soDienThoai)
        {
            string sql = @"
                SELECT MaKH, HoVaTen, SoDienThoai, CanCuoc, Email, DiaChi 
                FROM khachhang 
                WHERE SoDienThoai = @sdt";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@sdt", soDienThoai);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== LẤY THÔNG TIN KHÁCH HÀNG THEO MÃ ==================
        public DataTable GetThongTinKhachHangTheoMa(int maKH)
        {
            string sql = @"
                SELECT MaKH, HoVaTen, SoDienThoai, CanCuoc, Email, DiaChi 
                FROM khachhang 
                WHERE MaKH = @maKH";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maKH", maKH);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== LẤY GHẾ TRỐNG ==================
        public int GetMaGheTrong(string loaiGhe, int maChuyenTau)
        {
            string sql = @"
                SELECT g.MaGhe
                FROM ghetau g
                JOIN chuyentau ct ON g.MaTau = ct.MaTau
                WHERE ct.MaChuyenTau = @maChuyenTau
                AND g.LoaiGhe = @loaiGhe
                AND NOT EXISTS (
                    SELECT 1 FROM vetau vt
                    WHERE vt.MaGhe = g.MaGhe
                    AND vt.MaChuyenTau = @maChuyenTau
                )
                LIMIT 1";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maChuyenTau", maChuyenTau);
                cmd.Parameters.AddWithValue("@loaiGhe", loaiGhe);

                object kq = cmd.ExecuteScalar();
                return (kq == null || kq == DBNull.Value) ? -1 : Convert.ToInt32(kq);
            }
        }

        // ================== LẤY THÔNG TIN CHUYẾN TÀU ==================
        public DataTable GetThongTinChuyenTau(int maChuyenTau)
        {
            string sql = @"
                SELECT 
                    ct.MaChuyenTau,
                    ct.MaTau,
                    tau.LoaiTau,
                    gaDi.TenGa as TenGaDi,
                    gaDen.TenGa as TenGaDen,
                    ct.ThoiGianKhoiHanh,
                    ct.ThoiGianDen
                FROM chuyentau ct
                JOIN tau ON ct.MaTau = tau.MaTau
                JOIN gatau gaDi ON ct.MaGaDi = gaDi.MaGa
                JOIN gatau gaDen ON ct.MaGaDen = gaDen.MaGa
                WHERE ct.MaChuyenTau = @maChuyenTau";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maChuyenTau", maChuyenTau);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== LẤY DANH SÁCH CHUYẾN TÀU ==================
        public DataTable GetAllChuyenTau()
        {
            string sql = @"
                SELECT 
                    ct.MaChuyenTau,
                    CONCAT('Tàu ', tau.LoaiTau, ' - ', gaDi.TenGa, ' → ', gaDen.TenGa, ' (', DATE_FORMAT(ct.ThoiGianKhoiHanh, '%d/%m/%Y %H:%i'), ')') as TenChuyen
                FROM chuyentau ct
                JOIN tau ON ct.MaTau = tau.MaTau
                JOIN gatau gaDi ON ct.MaGaDi = gaDi.MaGa
                JOIN gatau gaDen ON ct.MaGaDen = gaDen.MaGa
                ORDER BY ct.ThoiGianKhoiHanh DESC";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== LẤY DANH SÁCH LOẠI GHẾ THEO CHUYẾN TÀU ==================
        public DataTable GetLoaiGheByChuyenTau(int maChuyenTau)
        {
            string sql = @"
                SELECT DISTINCT g.LoaiGhe
                FROM ghetau g
                JOIN chuyentau ct ON g.MaTau = ct.MaTau
                WHERE ct.MaChuyenTau = @maChuyenTau
                ORDER BY FIELD(g.LoaiGhe, 'Giường nằm', 'Ghế ngồi mềm', 'Ghế cứng')";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maChuyenTau", maChuyenTau);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ================== LẤY DANH SÁCH GHẾ TRỐNG CHI TIẾT ==================
        public DataTable GetDanhSachGheTrong(int maChuyenTau)
        {
            string sql = @"
                SELECT 
                    g.MaGhe,
                    g.TenGhe,
                    g.LoaiGhe,
                    CASE 
                        WHEN vt.MaVeTau IS NOT NULL THEN 'Đã đặt'
                        ELSE 'Còn trống'
                    END AS TrangThai
                FROM ghetau g
                JOIN chuyentau ct ON g.MaTau = ct.MaTau
                LEFT JOIN vetau vt ON vt.MaGhe = g.MaGhe AND vt.MaChuyenTau = ct.MaChuyenTau
                WHERE ct.MaChuyenTau = @maChuyenTau
                ORDER BY g.LoaiGhe, g.TenGhe";

            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@maChuyenTau", maChuyenTau);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}