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
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void lblDangNhap_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            DangNhapBLL bll = new DangNhapBLL();

            DangNhapDTO dto = new DangNhapDTO
            {
                TenDangNhap = txtTaiKhoan.Text,
                MatKhau = txtMatKhau.Text
            };

            string result = bll.DangNhap(dto);

            if (string.IsNullOrWhiteSpace(dto.TenDangNhap) ||
                string.IsNullOrWhiteSpace(dto.MatKhau))
            {
                MessageBox.Show("Không được để trống!");
                return;
            }

            if (result == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
            }
            else
            {
                MessageBox.Show("Đăng nhập thành công: " + result);

                this.Hide();
                FormMain f = new FormMain(result);
                f.Show();
            }
        }
    }
}
