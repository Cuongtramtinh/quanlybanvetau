using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace DataAccessLayer
{
    public class ReportDAL
    {
        private DBConnection dbConnection;

        public ReportDAL()
        {
            dbConnection = new DBConnection();
        }

        /// <summary>
        /// Lấy báo cáo vé tàu theo điều kiện lọc
        /// </summary>
        public DataTable GetVeTauReport(DateTime? fromDate, DateTime? toDate, int? maKH = null)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                StringBuilder query = new StringBuilder();
                query.Append(@"
                    SELECT 
                        vt.MaVeTau,
                        kh.HoVaTen,
                        kh.SoDienThoai,
                        kh.CanCuoc AS CMND,
                        gaDi.TenGa AS TenGaDi,
                        gaDen.TenGa AS TenGaDen,
                        ct.ThoiGianKhoiHanh,
                        t.MaTau AS TenTau,
                        gt.TenGhe,
                        gv.GiaTien,
                        vt.NgayDatVe,
                        vt.TrangThai,
                        IFNULL(tt.PhuongThucThanhToan, N'Chưa thanh toán') AS PhuongThucThanhToan
                    FROM vetau vt
                    INNER JOIN khachhang kh ON vt.MaKH = kh.MaKH
                    INNER JOIN chuyentau ct ON vt.MaChuyenTau = ct.MaChuyenTau
                    INNER JOIN tau t ON ct.MaTau = t.MaTau
                    INNER JOIN gatau gaDi ON ct.MaGaDi = gaDi.MaGa
                    INNER JOIN gatau gaDen ON ct.MaGaDen = gaDen.MaGa
                    INNER JOIN giave gv ON vt.MaGhe = gv.MaGhe AND vt.MaChuyenTau = gv.MaChuyenTau
                    INNER JOIN ghetau gt ON vt.MaGhe = gt.MaGhe
                    LEFT JOIN thanhtoan tt ON vt.MaVeTau = tt.MaVeTau
                    WHERE 1=1");

                // Thêm điều kiện lọc
                if (fromDate.HasValue)
                {
                    query.Append(" AND vt.NgayDatVe >= @FromDate");
                }
                if (toDate.HasValue)
                {
                    query.Append(" AND vt.NgayDatVe <= @ToDate");
                }
                if (maKH.HasValue)
                {
                    query.Append(" AND kh.MaKH = @MaKH");
                }

                query.Append(" ORDER BY vt.NgayDatVe DESC");

                using (MySqlCommand cmd = new MySqlCommand(query.ToString(), conn))
                {
                    if (fromDate.HasValue)
                        cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
                    if (toDate.HasValue)
                        cmd.Parameters.AddWithValue("@ToDate", toDate.Value);
                    if (maKH.HasValue)
                        cmd.Parameters.AddWithValue("@MaKH", maKH.Value);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo tháng/năm
        /// </summary>
        public DataTable GetDoanhThuReport(int? year = null)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                string query = @"
                    SELECT 
                        MONTH(vt.NgayDatVe) AS Thang,
                        YEAR(vt.NgayDatVe) AS Nam,
                        COUNT(vt.MaVeTau) AS SoLuongVe,
                        IFNULL(SUM(gv.GiaTien), 0) AS DoanhThu,
                        IFNULL(ROUND(SUM(gv.GiaTien) * 100.0 / SUM(SUM(gv.GiaTien)) OVER(), 2), 0) AS TiLe
                    FROM vetau vt
                    INNER JOIN giave gv ON vt.MaChuyenTau = gv.MaChuyenTau AND vt.MaGhe = gv.MaGhe
                    WHERE vt.TrangThai = N'Đã đặt'
                    GROUP BY YEAR(vt.NgayDatVe), MONTH(vt.NgayDatVe)";

                if (year.HasValue)
                {
                    query = @"
                    SELECT 
                        MONTH(vt.NgayDatVe) AS Thang,
                        YEAR(vt.NgayDatVe) AS Nam,
                        COUNT(vt.MaVeTau) AS SoLuongVe,
                        IFNULL(SUM(gv.GiaTien), 0) AS DoanhThu,
                        IFNULL(ROUND(SUM(gv.GiaTien) * 100.0 / SUM(SUM(gv.GiaTien)) OVER(), 2), 0) AS TiLe
                    FROM vetau vt
                    INNER JOIN giave gv ON vt.MaChuyenTau = gv.MaChuyenTau AND vt.MaGhe = gv.MaGhe
                    WHERE vt.TrangThai = N'Đã đặt' AND YEAR(vt.NgayDatVe) = @Year
                    GROUP BY YEAR(vt.NgayDatVe), MONTH(vt.NgayDatVe)";
                }

                query += " ORDER BY Nam DESC, Thang DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    if (year.HasValue)
                        cmd.Parameters.AddWithValue("@Year", year.Value);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo khoảng thời gian
        /// </summary>
        public DataTable GetDoanhThuReportByDateRange(DateTime fromDate, DateTime toDate)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                string query = @"
                    SELECT 
                        DATE(vt.NgayDatVe) AS Ngay,
                        COUNT(vt.MaVeTau) AS SoLuongVe,
                        IFNULL(SUM(gv.GiaTien), 0) AS DoanhThu
                    FROM vetau vt
                    INNER JOIN giave gv ON vt.MaChuyenTau = gv.MaChuyenTau AND vt.MaGhe = gv.MaGhe
                    WHERE vt.TrangThai = N'Đã đặt' 
                        AND vt.NgayDatVe >= @FromDate 
                        AND vt.NgayDatVe <= @ToDate
                    GROUP BY DATE(vt.NgayDatVe)
                    ORDER BY Ngay";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FromDate", fromDate);
                    cmd.Parameters.AddWithValue("@ToDate", toDate);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo chuyến tàu
        /// </summary>
        public DataTable GetChuyenTauReport(DateTime? fromDate = null, DateTime? toDate = null)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                StringBuilder query = new StringBuilder();
                query.Append(@"
                    SELECT 
                        ct.MaChuyenTau,
                        gaDi.TenGa AS TenGaDi,
                        gaDen.TenGa AS TenGaDen,
                        ct.ThoiGianKhoiHanh,
                        ct.ThoiGianDen,
                        t.MaTau AS TenTau,
                        t.SoGhe - IFNULL(SoGheDaDat, 0) AS SoGheTrong,
                        IFNULL(SoGheDaDat, 0) AS SoGheDaDat
                    FROM chuyentau ct
                    INNER JOIN tau t ON ct.MaTau = t.MaTau
                    INNER JOIN gatau gaDi ON ct.MaGaDi = gaDi.MaGa
                    INNER JOIN gatau gaDen ON ct.MaGaDen = gaDen.MaGa
                    LEFT JOIN (
                        SELECT MaChuyenTau, COUNT(MaVeTau) AS SoGheDaDat
                        FROM vetau
                        WHERE TrangThai = N'Đã đặt'
                        GROUP BY MaChuyenTau
                    ) AS vt ON ct.MaChuyenTau = vt.MaChuyenTau
                    WHERE 1=1");

                if (fromDate.HasValue)
                {
                    query.Append(" AND ct.ThoiGianKhoiHanh >= @FromDate");
                }
                if (toDate.HasValue)
                {
                    query.Append(" AND ct.ThoiGianKhoiHanh <= @ToDate");
                }

                query.Append(" ORDER BY ct.ThoiGianKhoiHanh");

                using (MySqlCommand cmd = new MySqlCommand(query.ToString(), conn))
                {
                    if (fromDate.HasValue)
                        cmd.Parameters.AddWithValue("@FromDate", fromDate.Value);
                    if (toDate.HasValue)
                        cmd.Parameters.AddWithValue("@ToDate", toDate.Value);

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo khách hàng
        /// </summary>
        public DataTable GetKhachHangReport()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                string query = @"
                    SELECT 
                        kh.MaKH,
                        kh.HoVaTen,
                        IFNULL(kh.Email, N'Chưa cập nhật') AS Email,
                        kh.SoDienThoai,
                        IFNULL(kh.DiaChi, N'Chưa cập nhật') AS DiaChi,
                        COUNT(vt.MaVeTau) AS SoLuongVeDaMua,
                        IFNULL(SUM(gv.GiaTien), 0) AS TongTienDaThanhToan
                    FROM khachhang kh
                    LEFT JOIN vetau vt ON kh.MaKH = vt.MaKH AND vt.TrangThai = N'Đã đặt'
                    LEFT JOIN giave gv ON vt.MaChuyenTau = gv.MaChuyenTau AND vt.MaGhe = gv.MaGhe
                    GROUP BY kh.MaKH, kh.HoVaTen, kh.Email, kh.SoDienThoai, kh.DiaChi
                    ORDER BY TongTienDaThanhToan DESC";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo khách hàng VIP (tổng tiền > ngưỡng)
        /// </summary>
        public DataTable GetKhachHangVIPReport(decimal minAmount = 1000000)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                string query = @"
                    SELECT 
                        kh.MaKH,
                        kh.HoVaTen,
                        kh.SoDienThoai,
                        COUNT(vt.MaVeTau) AS SoLuongVeDaMua,
                        IFNULL(SUM(gv.GiaTien), 0) AS TongTienDaThanhToan
                    FROM khachhang kh
                    INNER JOIN vetau vt ON kh.MaKH = vt.MaKH AND vt.TrangThai = N'Đã đặt'
                    INNER JOIN giave gv ON vt.MaChuyenTau = gv.MaChuyenTau AND vt.MaGhe = gv.MaGhe
                    GROUP BY kh.MaKH, kh.HoVaTen, kh.SoDienThoai
                    HAVING IFNULL(SUM(gv.GiaTien), 0) >= @MinAmount
                    ORDER BY TongTienDaThanhToan DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MinAmount", minAmount);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Lấy thống kê nhanh (dashboard)
        /// </summary>
        public DataTable GetDashboardStats()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                string query = @"
                    SELECT 
                        (SELECT COUNT(*) FROM khachhang) AS TongKhachHang,
                        (SELECT COUNT(*) FROM vetau WHERE TrangThai = N'Đã đặt') AS TongVeDaBan,
                        (SELECT IFNULL(SUM(gv.GiaTien), 0) 
                         FROM vetau vt 
                         INNER JOIN giave gv ON vt.MaChuyenTau = gv.MaChuyenTau AND vt.MaGhe = gv.MaGhe
                         WHERE vt.TrangThai = N'Đã đặt') AS TongDoanhThu,
                        (SELECT COUNT(*) FROM vetau WHERE DATE(NgayDatVe) = CURDATE()) AS VeHomNay,
                        (SELECT COUNT(*) FROM chuyentau WHERE ThoiGianKhoiHanh > NOW()) AS ChuyenSapDi";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo vé theo chuyến tàu
        /// </summary>
        public DataTable GetVeByChuyenTauReport(int maChuyenTau)
        {
            DataTable dt = new DataTable();

            using (MySqlConnection conn = dbConnection.GetConnection())
            {
                string query = @"
                    SELECT 
                        vt.MaVeTau,
                        kh.HoVaTen,
                        kh.SoDienThoai,
                        gt.TenGhe,
                        gv.GiaTien,
                        vt.NgayDatVe,
                        vt.TrangThai,
                        tt.PhuongThucThanhToan
                    FROM vetau vt
                    INNER JOIN khachhang kh ON vt.MaKH = kh.MaKH
                    INNER JOIN ghetau gt ON vt.MaGhe = gt.MaGhe
                    INNER JOIN giave gv ON vt.MaChuyenTau = gv.MaChuyenTau AND vt.MaGhe = gv.MaGhe
                    LEFT JOIN thanhtoan tt ON vt.MaVeTau = tt.MaVeTau
                    WHERE vt.MaChuyenTau = @MaChuyenTau
                    ORDER BY vt.NgayDatVe DESC";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaChuyenTau", maChuyenTau);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Kiểm tra kết nối database
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = dbConnection.GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi kết nối: " + ex.Message);
                return false;
            }
        }
    }
}