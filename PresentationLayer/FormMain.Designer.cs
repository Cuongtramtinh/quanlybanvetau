namespace PresentationLayer
{
    partial class FormMain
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
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnBaoCao = new System.Windows.Forms.Button();
            this.btnVeTau = new System.Windows.Forms.Button();
            this.btnHanhKhach = new System.Windows.Forms.Button();
            this.btnChuyenTau = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.pnlMenu.Controls.Add(this.btnDangXuat);
            this.pnlMenu.Controls.Add(this.btnBaoCao);
            this.pnlMenu.Controls.Add(this.btnVeTau);
            this.pnlMenu.Controls.Add(this.btnHanhKhach);
            this.pnlMenu.Controls.Add(this.btnChuyenTau);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(250, 600);
            this.pnlMenu.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(25, 500);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(200, 45);
            this.btnDangXuat.TabIndex = 4;
            this.btnDangXuat.Text = "🔓 ĐĂNG XUẤT";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnBaoCao.FlatAppearance.BorderSize = 0;
            this.btnBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnBaoCao.Location = new System.Drawing.Point(25, 260);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(200, 45);
            this.btnBaoCao.TabIndex = 3;
            this.btnBaoCao.Text = "📊 BÁO CÁO";
            this.btnBaoCao.UseVisualStyleBackColor = false;
            // 
            // btnVeTau
            // 
            this.btnVeTau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnVeTau.FlatAppearance.BorderSize = 0;
            this.btnVeTau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVeTau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVeTau.ForeColor = System.Drawing.Color.White;
            this.btnVeTau.Location = new System.Drawing.Point(25, 190);
            this.btnVeTau.Name = "btnVeTau";
            this.btnVeTau.Size = new System.Drawing.Size(200, 45);
            this.btnVeTau.TabIndex = 2;
            this.btnVeTau.Text = "🎫 QUẢN LÍ VÉ TÀU";
            this.btnVeTau.UseVisualStyleBackColor = false;
            // 
            // btnHanhKhach
            // 
            this.btnHanhKhach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnHanhKhach.FlatAppearance.BorderSize = 0;
            this.btnHanhKhach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHanhKhach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHanhKhach.ForeColor = System.Drawing.Color.White;
            this.btnHanhKhach.Location = new System.Drawing.Point(25, 120);
            this.btnHanhKhach.Name = "btnHanhKhach";
            this.btnHanhKhach.Size = new System.Drawing.Size(200, 45);
            this.btnHanhKhach.TabIndex = 1;
            this.btnHanhKhach.Text = "👥 QUẢN LÍ HÀNH KHÁCH";
            this.btnHanhKhach.UseVisualStyleBackColor = false;
            // 
            // btnChuyenTau
            // 
            this.btnChuyenTau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnChuyenTau.FlatAppearance.BorderSize = 0;
            this.btnChuyenTau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenTau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChuyenTau.ForeColor = System.Drawing.Color.White;
            this.btnChuyenTau.Location = new System.Drawing.Point(25, 50);
            this.btnChuyenTau.Name = "btnChuyenTau";
            this.btnChuyenTau.Size = new System.Drawing.Size(200, 45);
            this.btnChuyenTau.TabIndex = 0;
            this.btnChuyenTau.Text = "🚆 QUẢN LÍ CHUYẾN TÀU";
            this.btnChuyenTau.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(250, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(815, 600);
            this.pnlMain.TabIndex = 1;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1065, 600);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlMenu);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý bán vé tàu";
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnChuyenTau;
        private System.Windows.Forms.Button btnHanhKhach;
        private System.Windows.Forms.Button btnVeTau;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnDangXuat;
    }
}