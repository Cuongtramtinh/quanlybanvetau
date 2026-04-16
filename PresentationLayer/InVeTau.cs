using System;
using System.Data;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class InVeTau : Form
    {
        private DataTable _reportData;
        private string _title;

        public InVeTau()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Constructor nhận dữ liệu báo cáo để in
        /// </summary>
        /// <param name="reportData">Dữ liệu báo cáo vé tàu</param>
        /// <param name="title">Tiêu đề báo cáo</param>
        public InVeTau(DataTable reportData, string title)
        {
            InitializeComponent();
            _reportData = reportData;
            _title = title;
        }

        private void InVeTau_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                if (_reportData == null || _reportData.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để in!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo dataset từ dữ liệu
                ReportDataset reportDS = new ReportDataset();

                foreach (DataRow row in _reportData.Rows)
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

                // Tạo báo cáo và set dữ liệu
                BCVeTau report = new BCVeTau();
                report.SetDataSource(reportDS);

                crystalReportViewer1.ReportSource = report;
                crystalReportViewer1.Refresh();

                this.Text = _title ?? "BÁO CÁO VÉ TÀU";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo in: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintDirect_Click(object sender, EventArgs e)
        {
            try
            {
                if (crystalReportViewer1.ReportSource != null)
                {
                    crystalReportViewer1.PrintReport();
                }
                else
                {
                    MessageBox.Show("Không có báo cáo để in!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}