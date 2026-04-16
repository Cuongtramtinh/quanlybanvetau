using BusinessLogicLayer;
using DataAccessLayer;
using DataTransferObjectLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class FormChuyenTau : Form
    {
        ChuyenTauBLL bll = new ChuyenTauBLL();
        TauDAL tauDAL = new TauDAL();
        GaDAL gaDAL = new GaDAL();

        public FormChuyenTau()
        {
            InitializeComponent();
            // THÊM DÒNG NÀY - Set form con vừa với panel cha
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;

            // GÁN EVENT 1 LẦN DUY NHẤT (TRÁNH DUPLICATE)
            dgvChuyenTau.CellClick += dgvChuyenTau_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            Load += FormChuyenTau_Load;
        }

        // ======================
        // LOAD FORM
        // ======================
        private void FormChuyenTau_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();
        }

        // ======================
        // LOAD DATA GRID
        // ======================
        private void LoadData()
        {
            dgvChuyenTau.DataSource = bll.GetAll();
        }

        // ======================
        // LOAD COMBOBOX
        // ======================
        private void LoadComboBox()
        {
            try
            {
                var tau = tauDAL.GetAllTau();
                if (tau != null && tau.Rows.Count > 0)
                {
                    cmbMaTau.DataSource = tau;
                    cmbMaTau.DisplayMember = "TenTau";
                    cmbMaTau.ValueMember = "MaTau";
                    cmbMaTau.SelectedIndex = 0;
                }

                var ga = gaDAL.GetAllGa();
                if (ga != null && ga.Rows.Count > 0)
                {
                    cmbGaDi.DataSource = ga.Copy();
                    cmbGaDi.DisplayMember = "TenGa";
                    cmbGaDi.ValueMember = "MaGa";
                    cmbGaDi.SelectedIndex = 0;

                    cmbGaDen.DataSource = ga.Copy();
                    cmbGaDen.DisplayMember = "TenGa";
                    cmbGaDen.ValueMember = "MaGa";
                    cmbGaDen.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load combobox: " + ex.Message);
            }
        }

        // ======================
        // CLICK GRID
        // ======================
        private void dgvChuyenTau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvChuyenTau.Rows[e.RowIndex];

            txtMaChuyen.Text = row.Cells["MaChuyenTau"].Value?.ToString();

            cmbMaTau.SelectedValue = row.Cells["MaTau"].Value?.ToString();
            cmbGaDi.SelectedValue = row.Cells["MaGaDi"].Value?.ToString();
            cmbGaDen.SelectedValue = row.Cells["MaGaDen"].Value?.ToString();

            if (row.Cells["ThoiGianKhoiHanh"].Value != null)
                dtpThoiGianDi.Value = Convert.ToDateTime(row.Cells["ThoiGianKhoiHanh"].Value);

            if (row.Cells["ThoiGianDen"].Value != null)
                dtpThoiGianDen.Value = Convert.ToDateTime(row.Cells["ThoiGianDen"].Value);
        }

        // ======================
        // THÊM
        // ======================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!CheckInput()) return;

            ChuyenTauDTO ct = new ChuyenTauDTO
            {
                MaChuyenTau = txtMaChuyen.Text.Trim(),
                MaTau = cmbMaTau.SelectedValue?.ToString(),
                MaGaDi = cmbGaDi.SelectedValue?.ToString(),
                MaGaDen = cmbGaDen.SelectedValue?.ToString(),
                ThoiGianKhoiHanh = dtpThoiGianDi.Value,
                ThoiGianDen = dtpThoiGianDen.Value
            };

            string result = bll.Them(ct);
            MessageBox.Show(result);

            LoadData();
            ClearForm();
        }

        // ======================
        // SỬA
        // ======================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!CheckInput()) return;

            ChuyenTauDTO ct = new ChuyenTauDTO
            {
                MaChuyenTau = txtMaChuyen.Text.Trim(),
                MaTau = cmbMaTau.SelectedValue?.ToString(),
                MaGaDi = cmbGaDi.SelectedValue?.ToString(),
                MaGaDen = cmbGaDen.SelectedValue?.ToString(),
                ThoiGianKhoiHanh = dtpThoiGianDi.Value,
                ThoiGianDen = dtpThoiGianDen.Value
            };

            string result = bll.Sua(ct);
            MessageBox.Show(result);

            LoadData();
            ClearForm();
        }

        // ======================
        // XOÁ
        // ======================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaChuyen.Text))
            {
                MessageBox.Show("Vui lòng chọn chuyến tàu để xóa!");
                return;
            }

            string result = bll.Xoa(txtMaChuyen.Text.Trim());
            MessageBox.Show(result);

            LoadData();
            ClearForm();
        }

        // ======================
        // LÀM MỚI
        // ======================
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // ======================
        // CHECK INPUT
        // ======================
        private bool CheckInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaChuyen.Text))
            {
                MessageBox.Show("Mã chuyến không được trống!");
                return false;
            }

            if (cmbMaTau.SelectedValue == null ||
                cmbGaDi.SelectedValue == null ||
                cmbGaDen.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn đầy đủ: Tàu / Ga đi / Ga đến!");
                return false;
            }

            if (dtpThoiGianDi.Value >= dtpThoiGianDen.Value)
            {
                MessageBox.Show("Thời gian đi phải nhỏ hơn thời gian đến!");
                return false;
            }

            return true;
        }

        // ======================
        // CLEAR FORM
        // ======================
        private void ClearForm()
        {
            txtMaChuyen.Clear();

            if (cmbMaTau.Items.Count > 0) cmbMaTau.SelectedIndex = 0;
            if (cmbGaDi.Items.Count > 0) cmbGaDi.SelectedIndex = 0;
            if (cmbGaDen.Items.Count > 0) cmbGaDen.SelectedIndex = 0;

            dtpThoiGianDi.Value = DateTime.Now;
            dtpThoiGianDen.Value = DateTime.Now;
        }
    }
}