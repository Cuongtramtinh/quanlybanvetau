using BusinessLogicLayer;
using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class FormKhachHang : Form
    {
        KhachHangBLL bll = new KhachHangBLL();

        public FormKhachHang()
        {
            InitializeComponent();
            // THÊM DÒNG NÀY - Set form con vừa với panel cha
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;

            Load += FormKhachHang_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
        }

        // ================= LOAD =================
        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var dt = bll.GetAllKhachHang();

                dgvKhachHang.AutoGenerateColumns = true;
                dgvKhachHang.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load: " + ex.Message);
            }
        }

        // ================= GRID CLICK =================
        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvKhachHang.Rows[e.RowIndex];

            txtMaKhachHang.Text = row.Cells["MaKH"]?.Value?.ToString();
            txtTaiKhoan.Text = row.Cells["MaTK"]?.Value?.ToString();
            txtHoTen.Text = row.Cells["HoVaTen"]?.Value?.ToString();
            txtEmail.Text = row.Cells["Email"]?.Value?.ToString();
            txtSoDienThoai.Text = row.Cells["SoDienThoai"]?.Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"]?.Value?.ToString();
            txtCMND.Text = row.Cells["CanCuoc"]?.Value?.ToString();

            if (row.Cells["NgaySinh"]?.Value != null &&
                row.Cells["NgaySinh"].Value != DBNull.Value)
            {
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            }
        }

        // ================= THÊM =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtTaiKhoan.Text.Trim(), out int maTK))
                {
                    MessageBox.Show("Mã tài khoản không hợp lệ!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
                {
                    MessageBox.Show("Thiếu số điện thoại!");
                    return;
                }

                KhachHangDTO kh = new KhachHangDTO
                {
                    MaTK = maTK,
                    HoVaTen = txtHoTen.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    Email = txtEmail.Text,
                    SoDienThoai = txtSoDienThoai.Text,
                    DiaChi = txtDiaChi.Text,
                    CanCuoc = txtCMND.Text
                };

                bool kq = bll.ThemKhachHang(kh);

                MessageBox.Show(kq ? "Thêm thành công" : "Thêm thất bại");

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // ================= SỬA =================
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaKhachHang.Text.Trim(), out int maKH))
                {
                    MessageBox.Show("Chọn khách hàng hợp lệ!");
                    return;
                }

                if (!int.TryParse(txtTaiKhoan.Text.Trim(), out int maTK))
                {
                    MessageBox.Show("Mã tài khoản không hợp lệ!");
                    return;
                }

                KhachHangDTO kh = new KhachHangDTO
                {
                    MaKH = maKH,
                    MaTK = maTK,
                    HoVaTen = txtHoTen.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    Email = txtEmail.Text,
                    SoDienThoai = txtSoDienThoai.Text,
                    DiaChi = txtDiaChi.Text,
                    CanCuoc = txtCMND.Text
                };

                bool kq = bll.CapNhatKhachHang(kh);

                MessageBox.Show(kq ? "Cập nhật thành công" : "Cập nhật thất bại");

                LoadData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // ================= XÓA =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtMaKhachHang.Text.Trim(), out int maKH))
                {
                    MessageBox.Show("Chưa chọn khách hàng!");
                    return;
                }

                DialogResult dr = MessageBox.Show(
                    "Bạn có chắc muốn xóa?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (dr == DialogResult.Yes)
                {
                    bool kq = bll.XoaKhachHang(maKH);

                    MessageBox.Show(kq ? "Xóa thành công" : "Xóa thất bại");

                    LoadData();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // ================= LÀM MỚI =================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ================= CLEAR =================
        private void ClearForm()
        {
            txtMaKhachHang.Clear();
            txtTaiKhoan.Clear();
            txtHoTen.Clear();
            txtEmail.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtCMND.Clear();
            dtpNgaySinh.Value = DateTime.Now;
        }
    }

}
