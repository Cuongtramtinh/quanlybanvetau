using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BusinessLogicLayer;

namespace PresentationLayer
{
    public partial class FormBaoCao : Form
    {
        private readonly ReportBLL _reportBLL;
        private readonly ReportDataset _ReportDataset;
        private DataTable _currentVeTauData; // Lưu dữ liệu vé tàu hiện tại để in

        public FormBaoCao()
        {
            InitializeComponent();
            _reportBLL = new ReportBLL();
            _ReportDataset = new ReportDataset();

            // Đăng ký sự kiện
            this.btnXemBaoCao.Click += BtnXemBaoCao_Click;
            this.btnRefresh.Click += BtnRefresh_Click;
            this.btnXuatExcel.Click += BtnXuatExcel_Click;
            this.btnIn.Click += BtnIn_Click;
            this.rdoVeTau.CheckedChanged += RdoLoaiBaoCao_CheckedChanged;
            this.rdoDoanhThu.CheckedChanged += RdoLoaiBaoCao_CheckedChanged;
            this.rdoChuyenTau.CheckedChanged += RdoLoaiBaoCao_CheckedChanged;
            this.rdoKhachHang.CheckedChanged += RdoLoaiBaoCao_CheckedChanged;
            this.rdoKhachHangVIP.CheckedChanged += RdoLoaiBaoCao_CheckedChanged;
            this.rdoDashboard.CheckedChanged += RdoLoaiBaoCao_CheckedChanged;

            // Khởi tạo giá trị mặc định
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;
            nudNam.Value = DateTime.Now.Year;
            nudMinAmount.Value = 1000000;

            // Load danh sách khách hàng
            LoadKhachHangCombo();

            // Load báo cáo mặc định
            LoadBaoCaoVeTau();
        }

        #region Load Combobox
        private void LoadKhachHangCombo()
        {
            try
            {
                DataTable dtKhachHang = _reportBLL.GetKhachHangReport();
                cboKhachHang.Items.Clear();
                cboKhachHang.Items.Add("Tất cả");

                foreach (DataRow row in dtKhachHang.Rows)
                {
                    string item = row["MaKH"].ToString() + " - " + row["HoVaTen"].ToString();
                    cboKhachHang.Items.Add(item);
                }
                cboKhachHang.SelectedIndex = 0;
            }
            catch (Exception)
            {
                cboKhachHang.Items.Clear();
                cboKhachHang.Items.Add("Tất cả");
                cboKhachHang.SelectedIndex = 0;
            }
        }
        #endregion

        #region Checked Change - Hiển thị/Ẩn bộ lọc
        private void RdoLoaiBaoCao_CheckedChanged(object sender, EventArgs e)
        {
            bool isDateRange = rdoVeTau.Checked || rdoChuyenTau.Checked;
            bool isMonthlyRevenue = rdoDoanhThu.Checked;
            bool isCustomer = rdoKhachHang.Checked;
            bool isVIP = rdoKhachHangVIP.Checked;
            bool isDashboard = rdoDashboard.Checked;

            // Ẩn/hiện các control theo loại báo cáo
            lblTuNgay.Visible = isDateRange;
            dtpTuNgay.Visible = isDateRange;
            lblDenNgay.Visible = isDateRange;
            dtpDenNgay.Visible = isDateRange;

            lblNam.Visible = isMonthlyRevenue;
            nudNam.Visible = isMonthlyRevenue;

            lblKhachHang.Visible = isCustomer;
            cboKhachHang.Visible = isCustomer;

            lblMinAmount.Visible = isVIP;
            nudMinAmount.Visible = isVIP;

            // Dashboard không cần bộ lọc nào
            if (isDashboard)
            {
                lblTuNgay.Visible = false;
                dtpTuNgay.Visible = false;
                lblDenNgay.Visible = false;
                dtpDenNgay.Visible = false;
                lblNam.Visible = false;
                nudNam.Visible = false;
                lblKhachHang.Visible = false;
                cboKhachHang.Visible = false;
                lblMinAmount.Visible = false;
                nudMinAmount.Visible = false;
            }
        }
        #endregion

        #region Button Events
        private void BtnXemBaoCao_Click(object sender, EventArgs e)
        {
            if (rdoVeTau.Checked)
                LoadBaoCaoVeTau();
            else if (rdoDoanhThu.Checked)
                LoadBaoCaoDoanhThu();
            else if (rdoChuyenTau.Checked)
                LoadBaoCaoChuyenTau();
            else if (rdoKhachHang.Checked)
                LoadBaoCaoKhachHang();
            else if (rdoKhachHangVIP.Checked)
                LoadBaoCaoKhachHangVIP();
            else if (rdoDashboard.Checked)
                LoadDashboard();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            crystalReportViewer.Refresh();
            lblStatus.Text = "Đã làm mới báo cáo";
        }

        private void BtnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (crystalReportViewer.ReportSource != null)
                {
                    crystalReportViewer.ExportReport();
                    lblStatus.Text = "Đã xuất Excel thành công";
                }
                else
                {
                    MessageBox.Show("Không có báo cáo để xuất!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnIn_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra loại báo cáo đang được chọn
                if (rdoVeTau.Checked)
                {
                    // In báo cáo vé tàu
                    if (_currentVeTauData != null && _currentVeTauData.Rows.Count > 0)
                    {
                        // Tạo tiêu đề cho báo cáo in
                        string fromDate = dtpTuNgay.Value.ToString("dd/MM/yyyy");
                        string toDate = dtpDenNgay.Value.ToString("dd/MM/yyyy");
                        string title = $"BÁO CÁO VÉ TÀU ({fromDate} - {toDate})";

                        if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedItem.ToString() != "Tất cả")
                        {
                            title += $" - Khách hàng: {cboKhachHang.SelectedItem}";
                        }

                        // Mở form in với dữ liệu
                        InVeTau printForm = new InVeTau(_currentVeTauData, title);
                        printForm.ShowDialog();
                        lblStatus.Text = "Đã mở form in báo cáo vé tàu";
                    }
                    else
                    {
                        MessageBox.Show("Không có dữ liệu vé tàu để in!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else if (rdoDoanhThu.Checked)
                {
                    // In trực tiếp từ CrystalReportViewer
                    if (crystalReportViewer.ReportSource != null)
                    {
                        crystalReportViewer.PrintReport();
                        lblStatus.Text = "Đang in báo cáo doanh thu...";
                    }
                    else
                    {
                        MessageBox.Show("Không có báo cáo doanh thu để in!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else if (rdoChuyenTau.Checked)
                {
                    // In trực tiếp từ CrystalReportViewer
                    if (crystalReportViewer.ReportSource != null)
                    {
                        crystalReportViewer.PrintReport();
                        lblStatus.Text = "Đang in báo cáo chuyến tàu...";
                    }
                    else
                    {
                        MessageBox.Show("Không có báo cáo chuyến tàu để in!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else if (rdoKhachHang.Checked || rdoKhachHangVIP.Checked)
                {
                    // In trực tiếp từ CrystalReportViewer
                    if (crystalReportViewer.ReportSource != null)
                    {
                        crystalReportViewer.PrintReport();
                        lblStatus.Text = "Đang in báo cáo khách hàng...";
                    }
                    else
                    {
                        MessageBox.Show("Không có báo cáo khách hàng để in!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else if (rdoDashboard.Checked)
                {
                    MessageBox.Show("Dashboard không hỗ trợ in trực tiếp. Vui lòng chọn báo cáo khác để in.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Trường hợp khác: in từ viewer
                    if (crystalReportViewer.ReportSource != null)
                    {
                        crystalReportViewer.PrintReport();
                        lblStatus.Text = "Đang in...";
                    }
                    else
                    {
                        MessageBox.Show("Không có báo cáo để in!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi khi in";
            }
        }
        #endregion

        #region Load Báo Cáo Vé Tàu
        private void LoadBaoCaoVeTau()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải báo cáo vé tàu...";
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;

                DateTime? fromDate = dtpTuNgay.Value;
                DateTime? toDate = dtpDenNgay.Value;
                int? maKH = null;

                if (cboKhachHang.SelectedIndex > 0 && cboKhachHang.SelectedItem.ToString() != "Tất cả")
                {
                    string selected = cboKhachHang.SelectedItem.ToString();
                    maKH = int.Parse(selected.Split('-')[0].Trim());
                }

                // Lưu dữ liệu để sử dụng cho in
                _currentVeTauData = _reportBLL.GetVeTauReport(fromDate, toDate, maKH);

                if (_currentVeTauData == null || _currentVeTauData.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu báo cáo vé tàu trong khoảng thời gian đã chọn!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    crystalReportViewer.ReportSource = null;
                    _currentVeTauData = null;
                    return;
                }

                // Tạo dataset và đổ dữ liệu
                ReportDataset reportDS = new ReportDataset();

                foreach (DataRow row in _currentVeTauData.Rows)
                {
                    ReportDataset.rptVeTauRow newRow = reportDS.rptVeTau.NewrptVeTauRow();
                    newRow.MaVeTau = Convert.ToInt32(row["MaVeTau"]);
                    newRow.HoVaTen = row["HoVaTen"].ToString();
                    newRow.SoDienThoai = row["SoDienThoai"].ToString();
                    newRow.CanCuoc = row["CMND"].ToString();
                    newRow.TenGaDi = row["TenGaDi"].ToString();
                    newRow.TenGaDen = row["TenGaDen"].ToString();
                    newRow.ThoiGianKhoiHanh = Convert.ToDateTime(row["ThoiGianKhoiHanh"]);
                    newRow.TenTau = row["TenTau"].ToString();
                    newRow.TenGhe = row["TenGhe"].ToString();
                    newRow.GiaTien = Convert.ToDecimal(row["GiaTien"]);
                    newRow.NgayDatVe = Convert.ToDateTime(row["NgayDatVe"]);
                    newRow.TrangThai = row["TrangThai"].ToString();
                    newRow.PhuongThucThanhToan = row["PhuongThucThanhToan"].ToString();
                    reportDS.rptVeTau.Rows.Add(newRow);
                }

                BCVeTau report = new BCVeTau();
                report.SetDataSource(reportDS);
                crystalReportViewer.ReportSource = report;
                crystalReportViewer.Refresh();

                decimal total = CalculateTotal(_currentVeTauData);
                lblStatus.Text = $"Đã tải {_currentVeTauData.Rows.Count} vé tàu | Tổng tiền: {total:N0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo vé tàu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải báo cáo";
                _currentVeTauData = null;
            }
            finally
            {
                Cursor = Cursors.Default;
                progressBar.Visible = false;
            }
        }

        private decimal CalculateTotal(DataTable dt)
        {
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["GiaTien"]);
            }
            return total;
        }
        #endregion

        #region Load Báo Cáo Doanh Thu
        private void LoadBaoCaoDoanhThu()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải báo cáo doanh thu...";
                progressBar.Visible = true;

                DataTable dt = _reportBLL.GetDoanhThuReport((int)nudNam.Value);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show($"Không có dữ liệu doanh thu năm {nudNam.Value}!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    crystalReportViewer.ReportSource = null;
                    return;
                }

                // Tạo dataset doanh thu
                ReportDataset reportDS = new ReportDataset();
                foreach (DataRow row in dt.Rows)
                {
                    ReportDataset.rptDoanhThuRow newRow = reportDS.rptDoanhThu.NewrptDoanhThuRow();
                    newRow.Thang = Convert.ToInt32(row["Thang"]);
                    newRow.Nam = Convert.ToInt32(row["Nam"]);
                    newRow.SoLuongVe = Convert.ToInt32(row["SoLuongVe"]);
                    newRow.DoanhThu = Convert.ToDecimal(row["DoanhThu"]);
                    newRow.TiLe = Convert.ToDecimal(row["TiLe"]);
                    reportDS.rptDoanhThu.Rows.Add(newRow);
                }

                BCDoanhThu report = new BCDoanhThu();
                report.SetDataSource(reportDS);
                crystalReportViewer.ReportSource = report;
                crystalReportViewer.Refresh();

                decimal totalRevenue = _reportBLL.GetTotalRevenue(dt);
                lblStatus.Text = $"Doanh thu năm {nudNam.Value}: {totalRevenue:N0} VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo doanh thu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải báo cáo";
            }
            finally
            {
                Cursor = Cursors.Default;
                progressBar.Visible = false;
            }
        }
        #endregion

        #region Load Báo Cáo Chuyến Tàu
        private void LoadBaoCaoChuyenTau()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải báo cáo chuyến tàu...";
                progressBar.Visible = true;

                DataTable dt = _reportBLL.GetChuyenTauReport(dtpTuNgay.Value, dtpDenNgay.Value);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu chuyến tàu trong khoảng thời gian đã chọn!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    crystalReportViewer.ReportSource = null;
                    return;
                }

                ReportDataset reportDS = new ReportDataset();
                foreach (DataRow row in dt.Rows)
                {
                    ReportDataset.rptChuyenTauRow newRow = reportDS.rptChuyenTau.NewrptChuyenTauRow();
                    newRow.MaChuyenTau = Convert.ToInt32(row["MaChuyenTau"]);
                    newRow.TenGaDi = row["TenGaDi"].ToString();
                    newRow.TenGaDen = row["TenGaDen"].ToString();
                    newRow.ThoiGianKhoiHanh = Convert.ToDateTime(row["ThoiGianKhoiHanh"]);
                    newRow.ThoiGianDen = Convert.ToDateTime(row["ThoiGianDen"]);
                    newRow.TenTau = row["TenTau"].ToString();
                    newRow.SoGheTrong = Convert.ToInt32(row["SoGheTrong"]);
                    newRow.SoGheDaDat = Convert.ToInt32(row["SoGheDaDat"]);
                    reportDS.rptChuyenTau.Rows.Add(newRow);
                }

                BCChuyenTau report = new BCChuyenTau();
                report.SetDataSource(reportDS);
                crystalReportViewer.ReportSource = report;
                crystalReportViewer.Refresh();

                lblStatus.Text = $"Đã tải {dt.Rows.Count} chuyến tàu";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo chuyến tàu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải báo cáo";
            }
            finally
            {
                Cursor = Cursors.Default;
                progressBar.Visible = false;
            }
        }
        #endregion

        #region Load Báo Cáo Khách Hàng
        private void LoadBaoCaoKhachHang()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải báo cáo khách hàng...";
                progressBar.Visible = true;

                DataTable dt = _reportBLL.GetKhachHangReport();

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu khách hàng!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    crystalReportViewer.ReportSource = null;
                    return;
                }

                ReportDataset reportDS = new ReportDataset();
                foreach (DataRow row in dt.Rows)
                {
                    ReportDataset.rptKhachHangRow newRow = reportDS.rptKhachHang.NewrptKhachHangRow();
                    newRow.MaKH = Convert.ToInt32(row["MaKH"]);
                    newRow.HoVaTen = row["HoVaTen"].ToString();
                    newRow.Email = row["Email"].ToString();
                    newRow.SoDienThoai = row["SoDienThoai"].ToString();
                    newRow.DiaChi = row["DiaChi"].ToString();
                    newRow.SoLuongVeDaMua = Convert.ToInt32(row["SoLuongVeDaMua"]);
                    newRow.TongTienDaThanhToan = Convert.ToDecimal(row["TongTienDaThanhToan"]);
                    reportDS.rptKhachHang.Rows.Add(newRow);
                }

                BCKhachHang report = new BCKhachHang();
                report.SetDataSource(reportDS);
                crystalReportViewer.ReportSource = report;
                crystalReportViewer.Refresh();

                lblStatus.Text = $"Đã tải {dt.Rows.Count} khách hàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo khách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải báo cáo";
            }
            finally
            {
                Cursor = Cursors.Default;
                progressBar.Visible = false;
            }
        }
        #endregion

        #region Load Báo Cáo Khách Hàng VIP
        private void LoadBaoCaoKhachHangVIP()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải báo cáo khách hàng VIP...";
                progressBar.Visible = true;

                decimal minAmount = nudMinAmount.Value;
                DataTable dt = _reportBLL.GetKhachHangVIPReport(minAmount);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show($"Không có khách hàng VIP với tổng chi tiêu >= {minAmount:N0} VNĐ!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    crystalReportViewer.ReportSource = null;
                    return;
                }

                ReportDataset reportDS = new ReportDataset();
                foreach (DataRow row in dt.Rows)
                {
                    ReportDataset.rptKhachHangRow newRow = reportDS.rptKhachHang.NewrptKhachHangRow();
                    newRow.MaKH = Convert.ToInt32(row["MaKH"]);
                    newRow.HoVaTen = row["HoVaTen"].ToString();
                    newRow.SoDienThoai = row["SoDienThoai"].ToString();
                    newRow.SoLuongVeDaMua = Convert.ToInt32(row["SoLuongVeDaMua"]);
                    newRow.TongTienDaThanhToan = Convert.ToDecimal(row["TongTienDaThanhToan"]);
                    reportDS.rptKhachHang.Rows.Add(newRow);
                }

                BCKhachHang report = new BCKhachHang();
                report.SetDataSource(reportDS);
                crystalReportViewer.ReportSource = report;
                crystalReportViewer.Refresh();

                lblStatus.Text = $"Đã tải {dt.Rows.Count} khách hàng VIP (>= {minAmount:N0} VNĐ)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo khách hàng VIP: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải báo cáo";
            }
            finally
            {
                Cursor = Cursors.Default;
                progressBar.Visible = false;
            }
        }
        #endregion

        #region Load Dashboard
        private void LoadDashboard()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Đang tải Dashboard...";

                DashboardInfo info = _reportBLL.GetDashboardInfo();

                string message = @"╔══════════════════════════════════════════════════════════════╗
║                       📊 THỐNG KÊ HỆ THỐNG                       ║
╠══════════════════════════════════════════════════════════════╣
║                                                                ║
║   👥 Tổng khách hàng:              " + info.TotalCustomers.ToString("N0").PadRight(30) + @"║
║   🎫 Tổng vé đã bán:               " + info.TotalTicketsSold.ToString("N0").PadRight(30) + @"║
║   💰 Tổng doanh thu:               " + info.TotalRevenueFormatted.PadRight(30) + @"║
║   📈 Doanh thu trung bình/vé:      " + info.AverageRevenueFormatted.PadRight(30) + @"║
║                                                                ║
║   📅 Vé bán hôm nay:               " + info.TodayTickets.ToString("N0").PadRight(30) + @"║
║   🚆 Chuyến sắp khởi hành:         " + info.UpcomingTrips.ToString("N0").PadRight(30) + @"║
║                                                                ║
╚══════════════════════════════════════════════════════════════╝";

                MessageBox.Show(message, "THỐNG KÊ DASHBOARD - HỆ THỐNG BÁN VÉ TÀU",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa report viewer khi xem dashboard
                crystalReportViewer.ReportSource = null;
                lblStatus.Text = "Dashboard đã sẵn sàng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải Dashboard: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải Dashboard";
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
        #endregion

        
    }
}