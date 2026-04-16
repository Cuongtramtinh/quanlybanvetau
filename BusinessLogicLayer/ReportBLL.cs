using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace BusinessLogicLayer
{
    public class ReportBLL
    {
        private ReportDAL rptDAL;

        public ReportBLL()
        {
            rptDAL = new ReportDAL();
        }

        /// <summary>
        /// Lấy báo cáo vé tàu với kiểm tra điều kiện
        /// </summary>
        public DataTable GetVeTauReport(DateTime? fromDate, DateTime? toDate, int? maKH = null)
        {
            // Kiểm tra ngày tháng hợp lệ
            if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            {
                throw new ArgumentException("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!");
            }

            // Kiểm tra ngày không được trong tương lai quá xa
            if (fromDate.HasValue && fromDate.Value > DateTime.Now.AddYears(1))
            {
                throw new ArgumentException("Ngày bắt đầu không được vượt quá 1 năm trong tương lai!");
            }

            // Kiểm tra mã khách hàng nếu có
            if (maKH.HasValue && maKH.Value <= 0)
            {
                throw new ArgumentException("Mã khách hàng không hợp lệ!");
            }

            return rptDAL.GetVeTauReport(fromDate, toDate, maKH);
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo năm
        /// </summary>
        public DataTable GetDoanhThuReport(int? year = null)
        {
            // Nếu không có năm, lấy năm hiện tại
            if (!year.HasValue)
            {
                year = DateTime.Now.Year;
            }

            // Kiểm tra năm hợp lệ (từ 2000 đến năm hiện tại + 1)
            if (year < 2000 || year > DateTime.Now.Year + 1)
            {
                throw new ArgumentException("Năm không hợp lệ! Vui lòng nhập năm từ 2000 đến " + (DateTime.Now.Year + 1));
            }

            return rptDAL.GetDoanhThuReport(year);
        }

        /// <summary>
        /// Lấy báo cáo doanh thu theo khoảng thời gian
        /// </summary>
        public DataTable GetDoanhThuReportByDateRange(DateTime fromDate, DateTime toDate)
        {
            // Kiểm tra ngày tháng
            if (fromDate > toDate)
            {
                throw new ArgumentException("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!");
            }

            // Không cho phép tìm kiếm quá 1 năm
            if ((toDate - fromDate).TotalDays > 365)
            {
                throw new ArgumentException("Khoảng thời gian tìm kiếm không được vượt quá 365 ngày!");
            }

            return rptDAL.GetDoanhThuReportByDateRange(fromDate, toDate);
        }

        /// <summary>
        /// Lấy báo cáo chuyến tàu
        /// </summary>
        public DataTable GetChuyenTauReport(DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Kiểm tra ngày tháng
            if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            {
                throw new ArgumentException("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!");
            }

            // Kiểm tra ngày trong quá khứ xa (không quá 2 năm)
            if (fromDate.HasValue && fromDate.Value < DateTime.Now.AddYears(-2))
            {
                throw new ArgumentException("Không thể xem báo cáo chuyến tàu cách đây hơn 2 năm!");
            }

            return rptDAL.GetChuyenTauReport(fromDate, toDate);
        }

        /// <summary>
        /// Lấy báo cáo khách hàng
        /// </summary>
        public DataTable GetKhachHangReport()
        {
            DataTable dt = rptDAL.GetKhachHangReport();

            // Nếu không có dữ liệu, trả về bảng rỗng
            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception("Không có dữ liệu khách hàng!");
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo khách hàng VIP
        /// </summary>
        public DataTable GetKhachHangVIPReport(decimal minAmount = 1000000)
        {
            // Kiểm tra số tiền tối thiểu
            if (minAmount < 0)
            {
                throw new ArgumentException("Số tiền tối thiểu không được âm!");
            }

            if (minAmount < 100000)
            {
                throw new ArgumentException("Số tiền tối thiểu cho khách hàng VIP phải từ 100,000 VNĐ trở lên!");
            }

            DataTable dt = rptDAL.GetKhachHangVIPReport(minAmount);

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"Không có khách hàng VIP nào đạt tổng chi tiêu từ {minAmount:N0} VNĐ!");
            }

            return dt;
        }

        /// <summary>
        /// Lấy thống kê nhanh Dashboard
        /// </summary>
        public DataTable GetDashboardStats()
        {
            DataTable dt = rptDAL.GetDashboardStats();

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception("Không thể lấy dữ liệu thống kê!");
            }

            return dt;
        }

        /// <summary>
        /// Lấy báo cáo vé theo chuyến tàu
        /// </summary>
        public DataTable GetVeByChuyenTauReport(int maChuyenTau)
        {
            // Kiểm tra mã chuyến tàu
            if (maChuyenTau <= 0)
            {
                throw new ArgumentException("Mã chuyến tàu không hợp lệ!");
            }

            DataTable dt = rptDAL.GetVeByChuyenTauReport(maChuyenTau);

            if (dt == null || dt.Rows.Count == 0)
            {
                throw new Exception($"Không có vé nào cho chuyến tàu mã {maChuyenTau}!");
            }

            return dt;
        }

        /// <summary>
        /// Tính tổng doanh thu từ bảng doanh thu
        /// </summary>
        public decimal GetTotalRevenue(DataTable dtDoanhThu)
        {
            if (dtDoanhThu == null || dtDoanhThu.Rows.Count == 0)
                return 0;

            decimal total = 0;
            foreach (DataRow row in dtDoanhThu.Rows)
            {
                if (row["DoanhThu"] != DBNull.Value)
                {
                    total += Convert.ToDecimal(row["DoanhThu"]);
                }
            }
            return total;
        }

        /// <summary>
        /// Tính tổng số vé đã bán
        /// </summary>
        public int GetTotalTicketsSold(DataTable dtVeTau)
        {
            if (dtVeTau == null || dtVeTau.Rows.Count == 0)
                return 0;

            return dtVeTau.Rows.Count;
        }

        /// <summary>
        /// Lấy top N khách hàng có chi tiêu cao nhất
        /// </summary>
        public DataTable GetTopKhachHang(int top = 10)
        {
            if (top <= 0 || top > 100)
            {
                throw new ArgumentException("Số lượng top phải từ 1 đến 100!");
            }

            DataTable dt = GetKhachHangReport();

            if (dt != null && dt.Rows.Count > 0)
            {
                // Lấy top N dòng đầu tiên (đã được sắp xếp theo tổng tiền giảm dần)
                DataTable topDt = dt.Clone();
                int rowsToTake = Math.Min(top, dt.Rows.Count);

                for (int i = 0; i < rowsToTake; i++)
                {
                    topDt.ImportRow(dt.Rows[i]);
                }
                return topDt;
            }

            return dt;
        }

        /// <summary>
        /// Thống kê doanh thu theo quý
        /// </summary>
        public DataTable GetDoanhThuByQuarter(int year)
        {
            DataTable dt = GetDoanhThuReport(year);
            DataTable result = new DataTable();

            // Tạo cấu trúc bảng kết quả
            result.Columns.Add("Quy", typeof(int));
            result.Columns.Add("DoanhThu", typeof(decimal));
            result.Columns.Add("SoLuongVe", typeof(int));

            // Khởi tạo doanh thu theo quý
            decimal[] quarterlyRevenue = new decimal[4];
            int[] quarterlyTickets = new int[4];

            foreach (DataRow row in dt.Rows)
            {
                int month = Convert.ToInt32(row["Thang"]);
                int quarter = (month - 1) / 3; // 0: Q1, 1: Q2, 2: Q3, 3: Q4

                quarterlyRevenue[quarter] += Convert.ToDecimal(row["DoanhThu"]);
                quarterlyTickets[quarter] += Convert.ToInt32(row["SoLuongVe"]);
            }

            // Thêm dữ liệu vào bảng kết quả
            for (int i = 0; i < 4; i++)
            {
                DataRow newRow = result.NewRow();
                newRow["Quy"] = i + 1;
                newRow["DoanhThu"] = quarterlyRevenue[i];
                newRow["SoLuongVe"] = quarterlyTickets[i];
                result.Rows.Add(newRow);
            }

            return result;
        }

        /// <summary>
        /// Xuất báo cáo ra file Excel (trả về đường dẫn file)
        /// </summary>
        public string ExportToExcel(DataTable data, string reportName, string exportPath = null)
        {
            if (data == null || data.Rows.Count == 0)
            {
                throw new Exception("Không có dữ liệu để xuất!");
            }

            if (string.IsNullOrEmpty(exportPath))
            {
                exportPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            }

            string fileName = $"{reportName}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string fullPath = System.IO.Path.Combine(exportPath, fileName);

            // TODO: Implement export to Excel logic
            // Bạn có thể sử dụng thư viện như EPPlus hoặc ClosedXML

            return fullPath;
        }

        /// <summary>
        /// Kiểm tra kết nối database
        /// </summary>
        public bool TestConnection()
        {
            return rptDAL.TestConnection();
        }

        /// <summary>
        /// Lấy thông tin tổng quan cho Dashboard
        /// </summary>
        public DashboardInfo GetDashboardInfo()
        {
            try
            {
                DataTable dt = GetDashboardStats();
                DashboardInfo info = new DashboardInfo();

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    info.TotalCustomers = Convert.ToInt32(row["TongKhachHang"]);
                    info.TotalTicketsSold = Convert.ToInt32(row["TongVeDaBan"]);
                    info.TotalRevenue = Convert.ToDecimal(row["TongDoanhThu"]);
                    info.TodayTickets = Convert.ToInt32(row["VeHomNay"]);
                    info.UpcomingTrips = Convert.ToInt32(row["ChuyenSapDi"]);
                }

                return info;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy thông tin Dashboard: " + ex.Message);
            }
        }
    }

    /// <summary>
    /// Lớp chứa thông tin Dashboard
    /// </summary>
    public class DashboardInfo
    {
        public int TotalCustomers { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TodayTickets { get; set; }
        public int UpcomingTrips { get; set; }

        // Tính thêm các chỉ số phụ
        public decimal AverageRevenuePerTicket => TotalTicketsSold > 0 ? TotalRevenue / TotalTicketsSold : 0;
        public string TotalRevenueFormatted => $"{TotalRevenue:N0} VNĐ";
        public string AverageRevenueFormatted => $"{AverageRevenuePerTicket:N0} VNĐ";
    }
}