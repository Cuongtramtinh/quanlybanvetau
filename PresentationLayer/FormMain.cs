using System;
using System.Drawing;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class FormMain : Form
    {
        private Form currentForm = null;
        private string currentUser = string.Empty;

        // Constructor 1: Không tham số
        public FormMain()
        {
            InitializeComponent();
            InitializeEvents();
            // Form luôn mở toàn màn hình
            this.WindowState = FormWindowState.Maximized;
        }

        // Constructor 2: Có tham số (tùy chọn)
        public FormMain(string username)
        {
            InitializeComponent();
            InitializeEvents();
            this.currentUser = username;

            // Hiển thị tên người dùng trên form
            if (!string.IsNullOrEmpty(username))
            {
                this.Text = $"Hệ thống quản lý bán vé tàu - {username}";
            }

            // Form luôn mở toàn màn hình
            this.WindowState = FormWindowState.Maximized;
        }

        // Khởi tạo sự kiện
        private void InitializeEvents()
        {
            this.btnChuyenTau.Click += BtnChuyenTau_Click;
            this.btnHanhKhach.Click += BtnHanhKhach_Click;
            this.btnVeTau.Click += BtnVeTau_Click;
            this.btnBaoCao.Click += BtnBaoCao_Click;
            this.btnDangXuat.Click += BtnDangXuat_Click;

            // THÊM: Sự kiện Load form
            this.Load += FormMain_Load;
        }

        // THÊM: Khi form main load, tự động mở form quản lý chuyến tàu
        private void FormMain_Load(object sender, EventArgs e)
        {
            // Tự động mở form Quản lý chuyến tàu
            BtnChuyenTau_Click(null, null);
        }

        // Hiển thị form trong panel
        private void ShowFormInPanel(Form form)
        {
            try
            {
                if (currentForm != null)
                {
                    pnlMain.Controls.Remove(currentForm);
                    currentForm.Close();
                    currentForm.Dispose();
                }

                pnlMain.Controls.Clear();

                form.TopLevel = false;
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                form.Visible = true;

                pnlMain.Controls.Add(form);
                currentForm = form;
                form.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo");
            }
        }

        // Xử lý nút Quản lý Hành khách
        private void BtnHanhKhach_Click(object sender, EventArgs e)
        {
            try
            {
                FormKhachHang khForm = new FormKhachHang();
                ShowFormInPanel(khForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở form Khachhang: " + ex.Message, "Lỗi");
            }
        }

        // Xử lý nút Quản lý Chuyến tàu
        private void BtnChuyenTau_Click(object sender, EventArgs e)
        {
            try
            {
                FormChuyenTau ctForm = new FormChuyenTau();
                ShowFormInPanel(ctForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở form ChuyenTau: " + ex.Message, "Lỗi");
            }
        }

        // Xử lý nút Quản lý Vé tàu
        private void BtnVeTau_Click(object sender, EventArgs e)
        {
            try
            {
                VeTau vtForm = new VeTau();
                ShowFormInPanel(vtForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở form VeTau: " + ex.Message, "Lỗi");
            }
        }

        // Xử lý nút Báo cáo
        private void BtnBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                FormBaoCao bcForm = new FormBaoCao();
                ShowFormInPanel(bcForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở form BaoCao: " + ex.Message, "Lỗi");
            }
        }

        // Xử lý nút Đăng xuất - SỬA: đóng form main và mở form đăng nhập
        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Đóng form hiện tại
                this.Close();

                // Mở lại form đăng nhập
                FormDangNhap frmDangNhap = new FormDangNhap();
                frmDangNhap.Show();
            }
        }
    }
}