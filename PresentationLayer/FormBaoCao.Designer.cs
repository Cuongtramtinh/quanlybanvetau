namespace PresentationLayer
{
    partial class FormBaoCao
    {
        private System.ComponentModel.IContainer components = null;

        // Khai báo các control
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Button btnXemBaoCao;
        private System.Windows.Forms.Button btnXuatExcel;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBoxLoaiBaoCao;
        private System.Windows.Forms.RadioButton rdoVeTau;
        private System.Windows.Forms.RadioButton rdoDoanhThu;
        private System.Windows.Forms.RadioButton rdoChuyenTau;
        private System.Windows.Forms.RadioButton rdoKhachHang;
        private System.Windows.Forms.RadioButton rdoKhachHangVIP;
        private System.Windows.Forms.RadioButton rdoDashboard;
        private System.Windows.Forms.GroupBox groupBoxBoLoc;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblNam;
        private System.Windows.Forms.NumericUpDown nudNam;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblMinAmount;
        private System.Windows.Forms.NumericUpDown nudMinAmount;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.crystalReportViewer = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnIn = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.groupBoxLoaiBaoCao = new System.Windows.Forms.GroupBox();
            this.rdoVeTau = new System.Windows.Forms.RadioButton();
            this.rdoDoanhThu = new System.Windows.Forms.RadioButton();
            this.rdoChuyenTau = new System.Windows.Forms.RadioButton();
            this.rdoKhachHang = new System.Windows.Forms.RadioButton();
            this.rdoKhachHangVIP = new System.Windows.Forms.RadioButton();
            this.rdoDashboard = new System.Windows.Forms.RadioButton();
            this.groupBoxBoLoc = new System.Windows.Forms.GroupBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblNam = new System.Windows.Forms.Label();
            this.nudNam = new System.Windows.Forms.NumericUpDown();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblMinAmount = new System.Windows.Forms.Label();
            this.nudMinAmount = new System.Windows.Forms.NumericUpDown();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.BCVeTau1 = new PresentationLayer.BCVeTau();
            this.panelTop.SuspendLayout();
            this.panelFilter.SuspendLayout();
            this.groupBoxLoaiBaoCao.SuspendLayout();
            this.groupBoxBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinAmount)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // crystalReportViewer
            // 
            this.crystalReportViewer.ActiveViewIndex = -1;
            this.crystalReportViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer.Location = new System.Drawing.Point(0, 180);
            this.crystalReportViewer.Name = "crystalReportViewer";
            this.crystalReportViewer.Size = new System.Drawing.Size(1200, 465);
            this.crystalReportViewer.TabIndex = 0;
            this.crystalReportViewer.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
           // this.crystalReportViewer.Load += new System.EventHandler(this.CrystalReportViewer_Load);
            //                                                          ^ C viết hoa
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1200, 60);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📊 HỆ THỐNG BÁO CÁO THỐNG KÊ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelFilter.Controls.Add(this.btnXemBaoCao);
            this.panelFilter.Controls.Add(this.btnXuatExcel);
            this.panelFilter.Controls.Add(this.btnIn);
            this.panelFilter.Controls.Add(this.btnRefresh);
            this.panelFilter.Controls.Add(this.groupBoxLoaiBaoCao);
            this.panelFilter.Controls.Add(this.groupBoxBoLoc);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 60);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1200, 120);
            this.panelFilter.TabIndex = 2;
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXemBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnXemBaoCao.Location = new System.Drawing.Point(850, 40);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(120, 40);
            this.btnXemBaoCao.TabIndex = 5;
            this.btnXemBaoCao.Text = "🔍 Xem báo cáo";
            this.btnXemBaoCao.UseVisualStyleBackColor = false;
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnXuatExcel.ForeColor = System.Drawing.Color.White;
            this.btnXuatExcel.Location = new System.Drawing.Point(1000, 10);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(90, 35);
            this.btnXuatExcel.TabIndex = 6;
            this.btnXuatExcel.Text = "📁 Excel";
            this.btnXuatExcel.UseVisualStyleBackColor = false;
            // 
            // btnIn
            // 
            this.btnIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIn.ForeColor = System.Drawing.Color.White;
            this.btnIn.Location = new System.Drawing.Point(1100, 10);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(90, 35);
            this.btnIn.TabIndex = 7;
            this.btnIn.Text = "🖨 In";
            this.btnIn.UseVisualStyleBackColor = false;
           
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1100, 55);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 35);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "⟳ Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // groupBoxLoaiBaoCao
            // 
            this.groupBoxLoaiBaoCao.Controls.Add(this.rdoVeTau);
            this.groupBoxLoaiBaoCao.Controls.Add(this.rdoDoanhThu);
            this.groupBoxLoaiBaoCao.Controls.Add(this.rdoChuyenTau);
            this.groupBoxLoaiBaoCao.Controls.Add(this.rdoKhachHang);
            this.groupBoxLoaiBaoCao.Controls.Add(this.rdoKhachHangVIP);
            this.groupBoxLoaiBaoCao.Controls.Add(this.rdoDashboard);
            this.groupBoxLoaiBaoCao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxLoaiBaoCao.Location = new System.Drawing.Point(10, 10);
            this.groupBoxLoaiBaoCao.Name = "groupBoxLoaiBaoCao";
            this.groupBoxLoaiBaoCao.Size = new System.Drawing.Size(220, 100);
            this.groupBoxLoaiBaoCao.TabIndex = 0;
            this.groupBoxLoaiBaoCao.TabStop = false;
            this.groupBoxLoaiBaoCao.Text = "Loại báo cáo";
            // 
            // rdoVeTau
            // 
            this.rdoVeTau.AutoSize = true;
            this.rdoVeTau.Checked = true;
            this.rdoVeTau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoVeTau.Location = new System.Drawing.Point(10, 22);
            this.rdoVeTau.Name = "rdoVeTau";
            this.rdoVeTau.Size = new System.Drawing.Size(96, 24);
            this.rdoVeTau.TabIndex = 0;
            this.rdoVeTau.TabStop = true;
            this.rdoVeTau.Text = "📌 Vé tàu";
            this.rdoVeTau.UseVisualStyleBackColor = true;
            // 
            // rdoDoanhThu
            // 
            this.rdoDoanhThu.AutoSize = true;
            this.rdoDoanhThu.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoDoanhThu.Location = new System.Drawing.Point(10, 47);
            this.rdoDoanhThu.Name = "rdoDoanhThu";
            this.rdoDoanhThu.Size = new System.Drawing.Size(124, 24);
            this.rdoDoanhThu.TabIndex = 1;
            this.rdoDoanhThu.Text = "💰 Doanh thu";
            this.rdoDoanhThu.UseVisualStyleBackColor = true;
            // 
            // rdoChuyenTau
            // 
            this.rdoChuyenTau.AutoSize = true;
            this.rdoChuyenTau.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoChuyenTau.Location = new System.Drawing.Point(107, 22);
            this.rdoChuyenTau.Name = "rdoChuyenTau";
            this.rdoChuyenTau.Size = new System.Drawing.Size(103, 24);
            this.rdoChuyenTau.TabIndex = 2;
            this.rdoChuyenTau.Text = "🚆 Chuyến";
            this.rdoChuyenTau.UseVisualStyleBackColor = true;
            // 
            // rdoKhachHang
            // 
            this.rdoKhachHang.AutoSize = true;
            this.rdoKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoKhachHang.Location = new System.Drawing.Point(107, 47);
            this.rdoKhachHang.Name = "rdoKhachHang";
            this.rdoKhachHang.Size = new System.Drawing.Size(132, 24);
            this.rdoKhachHang.TabIndex = 3;
            this.rdoKhachHang.Text = "👥 Khách hàng";
            this.rdoKhachHang.UseVisualStyleBackColor = true;
            // 
            // rdoKhachHangVIP
            // 
            this.rdoKhachHangVIP.AutoSize = true;
            this.rdoKhachHangVIP.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoKhachHangVIP.Location = new System.Drawing.Point(10, 72);
            this.rdoKhachHangVIP.Name = "rdoKhachHangVIP";
            this.rdoKhachHangVIP.Size = new System.Drawing.Size(105, 24);
            this.rdoKhachHangVIP.TabIndex = 4;
            this.rdoKhachHangVIP.Text = "⭐ VIP (top)";
            this.rdoKhachHangVIP.UseVisualStyleBackColor = true;
            // 
            // rdoDashboard
            // 
            this.rdoDashboard.AutoSize = true;
            this.rdoDashboard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.rdoDashboard.Location = new System.Drawing.Point(107, 72);
            this.rdoDashboard.Name = "rdoDashboard";
            this.rdoDashboard.Size = new System.Drawing.Size(128, 24);
            this.rdoDashboard.TabIndex = 5;
            this.rdoDashboard.Text = "📊 Dashboard";
            this.rdoDashboard.UseVisualStyleBackColor = true;
            // 
            // groupBoxBoLoc
            // 
            this.groupBoxBoLoc.Controls.Add(this.lblTuNgay);
            this.groupBoxBoLoc.Controls.Add(this.dtpTuNgay);
            this.groupBoxBoLoc.Controls.Add(this.lblDenNgay);
            this.groupBoxBoLoc.Controls.Add(this.dtpDenNgay);
            this.groupBoxBoLoc.Controls.Add(this.lblNam);
            this.groupBoxBoLoc.Controls.Add(this.nudNam);
            this.groupBoxBoLoc.Controls.Add(this.lblKhachHang);
            this.groupBoxBoLoc.Controls.Add(this.cboKhachHang);
            this.groupBoxBoLoc.Controls.Add(this.lblMinAmount);
            this.groupBoxBoLoc.Controls.Add(this.nudMinAmount);
            this.groupBoxBoLoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxBoLoc.Location = new System.Drawing.Point(240, 10);
            this.groupBoxBoLoc.Name = "groupBoxBoLoc";
            this.groupBoxBoLoc.Size = new System.Drawing.Size(590, 100);
            this.groupBoxBoLoc.TabIndex = 1;
            this.groupBoxBoLoc.TabStop = false;
            this.groupBoxBoLoc.Text = "Bộ lọc";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTuNgay.Location = new System.Drawing.Point(10, 30);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(65, 20);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(80, 27);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(120, 27);
            this.dtpTuNgay.TabIndex = 1;
            this.dtpTuNgay.Value = new System.DateTime(2026, 3, 1, 0, 0, 0, 0);
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDenNgay.Location = new System.Drawing.Point(210, 30);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(75, 20);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(280, 27);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(120, 27);
            this.dtpDenNgay.TabIndex = 3;
            this.dtpDenNgay.Value = new System.DateTime(2026, 3, 31, 0, 0, 0, 0);
            // 
            // lblNam
            // 
            this.lblNam.AutoSize = true;
            this.lblNam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNam.Location = new System.Drawing.Point(10, 30);
            this.lblNam.Name = "lblNam";
            this.lblNam.Size = new System.Drawing.Size(44, 20);
            this.lblNam.TabIndex = 4;
            this.lblNam.Text = "Năm:";
            this.lblNam.Visible = false;
            // 
            // nudNam
            // 
            this.nudNam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudNam.Location = new System.Drawing.Point(60, 28);
            this.nudNam.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudNam.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.nudNam.Name = "nudNam";
            this.nudNam.Size = new System.Drawing.Size(100, 27);
            this.nudNam.TabIndex = 5;
            this.nudNam.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            this.nudNam.Visible = false;
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblKhachHang.Location = new System.Drawing.Point(10, 65);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(89, 20);
            this.lblKhachHang.TabIndex = 6;
            this.lblKhachHang.Text = "Khách hàng:";
            this.lblKhachHang.Visible = false;
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(100, 62);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(180, 28);
            this.cboKhachHang.TabIndex = 7;
            this.cboKhachHang.Visible = false;
            // 
            // lblMinAmount
            // 
            this.lblMinAmount.AutoSize = true;
            this.lblMinAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMinAmount.Location = new System.Drawing.Point(10, 65);
            this.lblMinAmount.Name = "lblMinAmount";
            this.lblMinAmount.Size = new System.Drawing.Size(117, 20);
            this.lblMinAmount.TabIndex = 8;
            this.lblMinAmount.Text = "Số tiền tối thiểu:";
            this.lblMinAmount.Visible = false;
            // 
            // nudMinAmount
            // 
            this.nudMinAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudMinAmount.Increment = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nudMinAmount.Location = new System.Drawing.Point(120, 63);
            this.nudMinAmount.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.nudMinAmount.Name = "nudMinAmount";
            this.nudMinAmount.Size = new System.Drawing.Size(150, 27);
            this.nudMinAmount.TabIndex = 9;
            this.nudMinAmount.ThousandsSeparator = true;
            this.nudMinAmount.Value = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudMinAmount.Visible = false;
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.progressBar});
            this.statusStrip.Location = new System.Drawing.Point(0, 645);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 27);
            this.statusStrip.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(73, 21);
            this.lblStatus.Text = "Sẵn sàng";
            // 
            // progressBar
            // 
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(100, 19);
            this.progressBar.Visible = false;
            // 
            // FormBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 672);
            this.Controls.Add(this.crystalReportViewer);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.statusStrip);
            this.Name = "FormBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Báo Cáo Thống Kê";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelTop.ResumeLayout(false);
            this.panelFilter.ResumeLayout(false);
            this.groupBoxLoaiBaoCao.ResumeLayout(false);
            this.groupBoxLoaiBaoCao.PerformLayout();
            this.groupBoxBoLoc.ResumeLayout(false);
            this.groupBoxBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNam)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinAmount)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private BCVeTau BCVeTau1;
    }
}