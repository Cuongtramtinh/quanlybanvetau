namespace PresentationLayer
{
    partial class FormChuyenTau
    {
        private System.ComponentModel.IContainer components = null;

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
            this.lblMaChuyen = new System.Windows.Forms.Label();
            this.lblGaDi = new System.Windows.Forms.Label();
            this.lblGaDen = new System.Windows.Forms.Label();
            this.lblThoiGianDi = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dtpThoiGianDi = new System.Windows.Forms.DateTimePicker();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.dgvChuyenTau = new System.Windows.Forms.DataGridView();
            this.lblMaTau = new System.Windows.Forms.Label();
            this.cmbMaTau = new System.Windows.Forms.ComboBox();
            this.cmbGaDi = new System.Windows.Forms.ComboBox();
            this.txtMaChuyen = new System.Windows.Forms.TextBox();
            this.cmbGaDen = new System.Windows.Forms.ComboBox();
            this.lblThoiGianDen = new System.Windows.Forms.Label();
            this.dtpThoiGianDen = new System.Windows.Forms.DateTimePicker();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelButtons = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyenTau)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMaChuyen
            // 
            this.lblMaChuyen.AutoSize = true;
            this.lblMaChuyen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMaChuyen.Location = new System.Drawing.Point(25, 25);
            this.lblMaChuyen.Name = "lblMaChuyen";
            this.lblMaChuyen.Size = new System.Drawing.Size(98, 23);
            this.lblMaChuyen.TabIndex = 0;
            this.lblMaChuyen.Text = "Mã chuyến:";
            // 
            // lblGaDi
            // 
            this.lblGaDi.AutoSize = true;
            this.lblGaDi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGaDi.Location = new System.Drawing.Point(310, 25);
            this.lblGaDi.Name = "lblGaDi";
            this.lblGaDi.Size = new System.Drawing.Size(54, 23);
            this.lblGaDi.TabIndex = 2;
            this.lblGaDi.Text = "Ga đi:";
            // 
            // lblGaDen
            // 
            this.lblGaDen.AutoSize = true;
            this.lblGaDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGaDen.Location = new System.Drawing.Point(680, 70);
            this.lblGaDen.Name = "lblGaDen";
            this.lblGaDen.Size = new System.Drawing.Size(69, 23);
            this.lblGaDen.TabIndex = 10;
            this.lblGaDen.Text = "Ga đến:";
            // 
            // lblThoiGianDi
            // 
            this.lblThoiGianDi.AutoSize = true;
            this.lblThoiGianDi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThoiGianDi.Location = new System.Drawing.Point(25, 70);
            this.lblThoiGianDi.Name = "lblThoiGianDi";
            this.lblThoiGianDi.Size = new System.Drawing.Size(92, 23);
            this.lblThoiGianDi.TabIndex = 6;
            this.lblThoiGianDi.Text = "Khởi hành:";
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(130, 12);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 35);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "➕ THÊM";
            this.btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(156)))), ((int)(((byte)(18)))));
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(260, 12);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 35);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "✏️ SỬA";
            this.btnSua.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(390, 12);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 35);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "🗑️ XÓA";
            this.btnXoa.UseVisualStyleBackColor = false;
            // 
            // dtpThoiGianDi
            // 
            this.dtpThoiGianDi.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpThoiGianDi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpThoiGianDi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpThoiGianDi.Location = new System.Drawing.Point(120, 67);
            this.dtpThoiGianDi.Name = "dtpThoiGianDi";
            this.dtpThoiGianDi.Size = new System.Drawing.Size(200, 30);
            this.dtpThoiGianDi.TabIndex = 7;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(520, 12);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(100, 35);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "🔄 LÀM MỚI";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // dgvChuyenTau
            // 
            this.dgvChuyenTau.BackgroundColor = System.Drawing.Color.White;
            this.dgvChuyenTau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvChuyenTau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChuyenTau.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChuyenTau.Location = new System.Drawing.Point(0, 275);
            this.dgvChuyenTau.Name = "dgvChuyenTau";
            this.dgvChuyenTau.RowHeadersWidth = 51;
            this.dgvChuyenTau.Size = new System.Drawing.Size(850, 375);
            this.dgvChuyenTau.TabIndex = 3;
            // 
            // lblMaTau
            // 
            this.lblMaTau.AutoSize = true;
            this.lblMaTau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMaTau.Location = new System.Drawing.Point(555, 25);
            this.lblMaTau.Name = "lblMaTau";
            this.lblMaTau.Size = new System.Drawing.Size(68, 23);
            this.lblMaTau.TabIndex = 4;
            this.lblMaTau.Text = "Mã tàu:";
            // 
            // cmbMaTau
            // 
            this.cmbMaTau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaTau.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMaTau.FormattingEnabled = true;
            this.cmbMaTau.Location = new System.Drawing.Point(620, 22);
            this.cmbMaTau.Name = "cmbMaTau";
            this.cmbMaTau.Size = new System.Drawing.Size(185, 31);
            this.cmbMaTau.TabIndex = 5;
            // 
            // cmbGaDi
            // 
            this.cmbGaDi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGaDi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGaDi.FormattingEnabled = true;
            this.cmbGaDi.Location = new System.Drawing.Point(365, 22);
            this.cmbGaDi.Name = "cmbGaDi";
            this.cmbGaDi.Size = new System.Drawing.Size(150, 31);
            this.cmbGaDi.TabIndex = 3;
            // 
            // txtMaChuyen
            // 
            this.txtMaChuyen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMaChuyen.Location = new System.Drawing.Point(120, 22);
            this.txtMaChuyen.Name = "txtMaChuyen";
            this.txtMaChuyen.Size = new System.Drawing.Size(150, 30);
            this.txtMaChuyen.TabIndex = 1;
            // 
            // cmbGaDen
            // 
            this.cmbGaDen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGaDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGaDen.FormattingEnabled = true;
            this.cmbGaDen.Location = new System.Drawing.Point(745, 67);
            this.cmbGaDen.Name = "cmbGaDen";
            this.cmbGaDen.Size = new System.Drawing.Size(105, 31);
            this.cmbGaDen.TabIndex = 11;
            // 
            // lblThoiGianDen
            // 
            this.lblThoiGianDen.AutoSize = true;
            this.lblThoiGianDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThoiGianDen.Location = new System.Drawing.Point(370, 70);
            this.lblThoiGianDen.Name = "lblThoiGianDen";
            this.lblThoiGianDen.Size = new System.Drawing.Size(74, 23);
            this.lblThoiGianDen.TabIndex = 8;
            this.lblThoiGianDen.Text = "Đến nơi:";
            // 
            // dtpThoiGianDen
            // 
            this.dtpThoiGianDen.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpThoiGianDen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpThoiGianDen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpThoiGianDen.Location = new System.Drawing.Point(435, 67);
            this.dtpThoiGianDen.Name = "dtpThoiGianDen";
            this.dtpThoiGianDen.Size = new System.Drawing.Size(200, 30);
            this.dtpThoiGianDen.TabIndex = 9;
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(850, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(395, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🚆 QUẢN LÝ CHUYẾN TÀU";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Controls.Add(this.txtMaChuyen);
            this.panelContent.Controls.Add(this.lblMaChuyen);
            this.panelContent.Controls.Add(this.cmbGaDi);
            this.panelContent.Controls.Add(this.lblGaDi);
            this.panelContent.Controls.Add(this.cmbMaTau);
            this.panelContent.Controls.Add(this.lblMaTau);
            this.panelContent.Controls.Add(this.cmbGaDen);
            this.panelContent.Controls.Add(this.lblGaDen);
            this.panelContent.Controls.Add(this.dtpThoiGianDi);
            this.panelContent.Controls.Add(this.lblThoiGianDi);
            this.panelContent.Controls.Add(this.dtpThoiGianDen);
            this.panelContent.Controls.Add(this.lblThoiGianDen);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelContent.Location = new System.Drawing.Point(0, 60);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.panelContent.Size = new System.Drawing.Size(850, 160);
            this.panelContent.TabIndex = 1;
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.panelButtons.Controls.Add(this.btnThem);
            this.panelButtons.Controls.Add(this.btnSua);
            this.panelButtons.Controls.Add(this.btnXoa);
            this.panelButtons.Controls.Add(this.btnLamMoi);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 220);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(850, 55);
            this.panelButtons.TabIndex = 2;
            // 
            // FormChuyenTau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(850, 650);
            this.Controls.Add(this.dgvChuyenTau);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormChuyenTau";
            this.Text = "Quản lý chuyến tàu";
            ((System.ComponentModel.ISupportInitialize)(this.dgvChuyenTau)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelContent.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.DataGridView dgvChuyenTau;
        private System.Windows.Forms.Label lblMaChuyen;
        private System.Windows.Forms.TextBox txtMaChuyen;
        private System.Windows.Forms.Label lblGaDi;
        private System.Windows.Forms.ComboBox cmbGaDi;
        private System.Windows.Forms.Label lblMaTau;
        private System.Windows.Forms.ComboBox cmbMaTau;
        private System.Windows.Forms.Label lblGaDen;
        private System.Windows.Forms.ComboBox cmbGaDen;
        private System.Windows.Forms.DateTimePicker dtpThoiGianDi;
        private System.Windows.Forms.Label lblThoiGianDi;
        private System.Windows.Forms.DateTimePicker dtpThoiGianDen;
        private System.Windows.Forms.Label lblThoiGianDen;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
    }
}