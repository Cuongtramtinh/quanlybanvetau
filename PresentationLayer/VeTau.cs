using BusinessLogicLayer;
using DataTransferObjectLayer;
using System;
using System.Data;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class VeTau : Form
    {
        VeTauBLL bll = new VeTauBLL();
        bool loading = false;

        public VeTau()
        {
            InitializeComponent();
            // THÊM DÒNG NÀY - Set form con vừa với panel cha
            this.TopLevel = false;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            Load += VeTau_Load;

            // Gán sự kiện cho các control
            cmbMaChuyenTau.SelectedIndexChanged += CmbMaChuyenTau_SelectedIndexChanged;
            cmbLoaiGhe.SelectedIndexChanged += CmbLoaiGhe_SelectedIndexChanged;
            dataGridView1.CellClick += DataGridView1_CellClick;

            // Sự kiện khi nhập mã khách hàng
            txtMaKhachHang.TextChanged += TxtMaKhachHang_TextChanged;

            // Gán sự kiện cho buttons
            bntThem.Click += BntThem_Click;
            bntSua.Click += BntSua_Click;
            bntXoa.Click += BntXoa_Click;
            bntLamMoi.Click += BntLamMoi_Click;

            // Thiết lập DateTimePicker chỉ đọc
            dtpDi.Enabled = false;
            dtpDen.Enabled = false;

            // Thiết lập các TextBox
            txtMaVe.ReadOnly = true;
            txtTenTau.ReadOnly = true;
            txtGaDi.ReadOnly = true;
            txtGaDen.ReadOnly = true;
            txtGiaTien.ReadOnly = true;
            txtTenKhachHang.ReadOnly = true;
            txtSoDienThoai.ReadOnly = true;
            txtSoCMND.ReadOnly = true;

            // ========== THÊM: Thiết lập ComboBox trạng thái ==========
            cmbTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrangThai.SelectedIndex = 0; // Mặc định "Đã đặt"
        }

        // ================= LOAD FORM =================
        private void VeTau_Load(object sender, EventArgs e)
        {
            loading = true;

            try
            {
                // Load ComboBox Chuyến Tàu
                LoadComboChuyenTau();

                // Load DataGridView (tất cả vé)
                LoadAllVeData();

                // Thiết lập các giá trị mặc định
                dtpDi.Value = DateTime.Now;
                dtpDen.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                loading = false;
            }
        }

        // ================= LOAD TẤT CẢ VÉ =================
        private void LoadAllVeData()
        {
            DataTable dt = bll.GetAllVe();
            dataGridView1.DataSource = dt;
            FormatDataGridView();
        }

        // ================= LOAD VÉ THEO KHÁCH HÀNG =================
        private void LoadVeDataByKhachHang(int maKH)
        {
            DataTable dt = bll.GetVeByKhachHang(maKH);
            dataGridView1.DataSource = dt;
            FormatDataGridView();

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show($"Khách hàng {txtTenKhachHang.Text} chưa có vé nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearVeForm();
            }
        }

        // ================= ĐỊNH DẠNG DATAGRIDVIEW =================
        private void FormatDataGridView()
        {
            if (dataGridView1.Columns.Contains("MaVeTau"))
                dataGridView1.Columns["MaVeTau"].HeaderText = "Mã Vé";
            if (dataGridView1.Columns.Contains("MaKH"))
                dataGridView1.Columns["MaKH"].HeaderText = "Mã KH";
            if (dataGridView1.Columns.Contains("HoVaTen"))
                dataGridView1.Columns["HoVaTen"].HeaderText = "Họ Tên KH";
            if (dataGridView1.Columns.Contains("SoDienThoai"))
                dataGridView1.Columns["SoDienThoai"].HeaderText = "SĐT";
            if (dataGridView1.Columns.Contains("CanCuoc"))
                dataGridView1.Columns["CanCuoc"].HeaderText = "CMND/CCCD";
            if (dataGridView1.Columns.Contains("LoaiTau"))
                dataGridView1.Columns["LoaiTau"].HeaderText = "Loại Tàu";
            if (dataGridView1.Columns.Contains("LoaiGhe"))
                dataGridView1.Columns["LoaiGhe"].HeaderText = "Loại Ghế";
            if (dataGridView1.Columns.Contains("TenGhe"))
                dataGridView1.Columns["TenGhe"].HeaderText = "Tên Ghế";
            if (dataGridView1.Columns.Contains("TrangThai"))
                dataGridView1.Columns["TrangThai"].HeaderText = "Trạng Thái";
            if (dataGridView1.Columns.Contains("GiaTien"))
            {
                dataGridView1.Columns["GiaTien"].HeaderText = "Giá Tiền";
                dataGridView1.Columns["GiaTien"].DefaultCellStyle.Format = "N0";
                dataGridView1.Columns["GiaTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dataGridView1.Columns.Contains("NgayDatVe"))
            {
                dataGridView1.Columns["NgayDatVe"].HeaderText = "Ngày Đặt";
                dataGridView1.Columns["NgayDatVe"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dataGridView1.Columns.Contains("TenGaDi"))
                dataGridView1.Columns["TenGaDi"].HeaderText = "Ga Đi";
            if (dataGridView1.Columns.Contains("TenGaDen"))
                dataGridView1.Columns["TenGaDen"].HeaderText = "Ga Đến";

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        // ================= LOAD COMBOBOX CHUYẾN TÀU =================
        private void LoadComboChuyenTau()
        {
            DataTable dtChuyenTau = bll.GetAllChuyenTau();
            cmbMaChuyenTau.DataSource = dtChuyenTau;
            cmbMaChuyenTau.DisplayMember = "MaChuyenTau";  // SỬA: từ "TenChuyen" thành "MaChuyenTau"
            cmbMaChuyenTau.ValueMember = "MaChuyenTau";   // Giữ nguyên
            cmbMaChuyenTau.SelectedIndex = -1;
        }

        // ================= LOAD LOẠI GHẾ THEO CHUYẾN TÀU =================
        private void LoadLoaiGheByChuyenTau(int maChuyenTau)
        {
            try
            {
                DataTable dtLoaiGhe = bll.GetLoaiGheByChuyenTau(maChuyenTau);

                if (dtLoaiGhe.Rows.Count > 0)
                {
                    cmbLoaiGhe.DataSource = dtLoaiGhe;
                    cmbLoaiGhe.DisplayMember = "LoaiGhe";
                    cmbLoaiGhe.ValueMember = "LoaiGhe";
                    cmbLoaiGhe.SelectedIndex = -1;
                }
                else
                {
                    cmbLoaiGhe.DataSource = null;
                    cmbLoaiGhe.Items.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải loại ghế: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= KHI NHẬP MÃ KHÁCH HÀNG =================
        private void TxtMaKhachHang_TextChanged(object sender, EventArgs e)
        {
            if (loading) return;

            string maKHStr = txtMaKhachHang.Text.Trim();

            if (string.IsNullOrWhiteSpace(maKHStr))
            {
                txtTenKhachHang.Clear();
                txtSoDienThoai.Clear();
                txtSoCMND.Clear();
                LoadAllVeData();
                ClearVeForm();
                return;
            }

            if (!int.TryParse(maKHStr, out int maKH))
            {
                return;
            }

            // Load thông tin khách hàng
            LoadCustomerInfo(maKH);

            // Load vé của khách hàng này lên DataGridView
            LoadVeDataByKhachHang(maKH);
        }

        // ================= LOAD THÔNG TIN KHÁCH HÀNG =================
        private void LoadCustomerInfo(int maKH)
        {
            try
            {
                DataTable dt = bll.GetThongTinKhachHangTheoMa(maKH);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtTenKhachHang.Text = row["HoVaTen"].ToString();
                    txtSoDienThoai.Text = row["SoDienThoai"].ToString();
                    txtSoCMND.Text = row["CanCuoc"].ToString();
                }
                else
                {
                    txtTenKhachHang.Clear();
                    txtSoDienThoai.Clear();
                    txtSoCMND.Clear();
                    MessageBox.Show("Không tìm thấy khách hàng với mã này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= KHI CHỌN CHUYẾN TÀU =================
        private void CmbMaChuyenTau_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading || cmbMaChuyenTau.SelectedValue == null)
                return;

            try
            {
                int maChuyen = Convert.ToInt32(cmbMaChuyenTau.SelectedValue);
                DataTable dt = bll.GetThongTinChuyenTau(maChuyen);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    txtTenTau.Text = row["LoaiTau"].ToString();
                    txtGaDi.Text = row["TenGaDi"].ToString();
                    txtGaDen.Text = row["TenGaDen"].ToString();
                    dtpDi.Value = Convert.ToDateTime(row["ThoiGianKhoiHanh"]);
                    dtpDen.Value = Convert.ToDateTime(row["ThoiGianDen"]);
                }

                LoadLoaiGheByChuyenTau(maChuyen);
                txtGiaTien.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thông tin chuyến tàu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= KHI CHỌN LOẠI GHẾ =================
        private void CmbLoaiGhe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading || cmbMaChuyenTau.SelectedValue == null || cmbLoaiGhe.SelectedValue == null)
                return;

            try
            {
                int maChuyen = Convert.ToInt32(cmbMaChuyenTau.SelectedValue);
                string loaiGhe = cmbLoaiGhe.SelectedValue.ToString();
                decimal giaVe = bll.GetGiaVeByLoaiGhe(maChuyen, loaiGhe);

                txtGiaTien.Text = giaVe > 0 ? $"{giaVe:N0} VNĐ" : "Chưa có giá";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải giá vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= KIỂM TRA GHẾ TRỐNG =================
        private int GetEmptySeatCount(int maChuyenTau, string loaiGhe)
        {
            try
            {
                DataTable dtGhe = bll.GetDanhSachGheTrong(maChuyenTau);
                int count = 0;
                foreach (DataRow row in dtGhe.Rows)
                {
                    if (row["LoaiGhe"].ToString() == loaiGhe && row["TrangThai"].ToString() == "Còn trống")
                        count++;
                }
                return count;
            }
            catch
            {
                return 0;
            }
        }

        // ================= CLEAR FORM VÉ =================
        private void ClearVeForm()
        {
            loading = true;

            txtMaVe.Clear();
            txtGiaTien.Clear();
            txtTenTau.Clear();
            txtGaDi.Clear();
            txtGaDen.Clear();

            cmbLoaiGhe.DataSource = null;
            cmbLoaiGhe.Items.Clear();
            cmbMaChuyenTau.SelectedIndex = -1;
            cmbTrangThai.SelectedIndex = 0; // Reset về "Đã đặt"

            dtpDi.Value = DateTime.Now;
            dtpDen.Value = DateTime.Now;

            loading = false;
        }

        // ================= RESET TOÀN BỘ =================
        private void ResetAllForm()
        {
            loading = true;

            txtMaVe.Clear();
            txtMaKhachHang.Clear();
            txtTenKhachHang.Clear();
            txtSoDienThoai.Clear();
            txtSoCMND.Clear();
            txtGiaTien.Clear();
            txtTenTau.Clear();
            txtGaDi.Clear();
            txtGaDen.Clear();

            cmbLoaiGhe.DataSource = null;
            cmbLoaiGhe.Items.Clear();
            cmbMaChuyenTau.SelectedIndex = -1;
            cmbTrangThai.SelectedIndex = 0;

            dtpDi.Value = DateTime.Now;
            dtpDen.Value = DateTime.Now;

            LoadAllVeData();
            loading = false;
        }

        // ================= THÊM VÉ =================
        private void BntThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaKhachHang.Focus();
                    return;
                }

                if (!int.TryParse(txtMaKhachHang.Text.Trim(), out int maKH))
                {
                    MessageBox.Show("Mã khách hàng không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaKhachHang.Focus();
                    return;
                }

                if (cmbMaChuyenTau.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn chuyến tàu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbMaChuyenTau.Focus();
                    return;
                }

                if (cmbLoaiGhe.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn loại ghế!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbLoaiGhe.Focus();
                    return;
                }

                int maChuyen = Convert.ToInt32(cmbMaChuyenTau.SelectedValue);
                string loaiGhe = cmbLoaiGhe.SelectedValue.ToString();

                int soGheTrong = GetEmptySeatCount(maChuyen, loaiGhe);
                if (soGheTrong <= 0)
                {
                    MessageBox.Show($"Hết ghế {loaiGhe} cho chuyến này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maGhe = bll.GetMaGheTrong(loaiGhe, maChuyen);
                if (maGhe == -1)
                {
                    MessageBox.Show($"Không tìm thấy ghế {loaiGhe} trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                decimal giaVe = bll.GetGiaVeByLoaiGhe(maChuyen, loaiGhe);
                if (giaVe <= 0)
                {
                    MessageBox.Show("Không tìm thấy giá vé!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                VeTauDTO ve = new VeTauDTO
                {
                    MaKH = maKH,
                    MaChuyenTau = maChuyen,
                    MaGhe = maGhe,
                    SoLuong = 1,
                    NgayDatVe = DateTime.Now,
                    TrangThai = cmbTrangThai.SelectedItem.ToString()  // THÊM DÒNG NÀY
                };

                if (bll.ThemVe(ve))
                {
                    MessageBox.Show("Thêm vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (!string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
                        LoadVeDataByKhachHang(maKH);
                    else
                        LoadAllVeData();

                    ClearVeForm();
                }
                else
                {
                    MessageBox.Show("Thêm vé thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= SỬA VÉ =================
        private void BntSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaVe.Text))
                {
                    MessageBox.Show("Chưa chọn vé để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maVe = Convert.ToInt32(txtMaVe.Text);
                int maKH = Convert.ToInt32(txtMaKhachHang.Text);
                int maChuyen = Convert.ToInt32(cmbMaChuyenTau.SelectedValue);
                int maGhe = Convert.ToInt32(dataGridView1.CurrentRow.Cells["MaGhe"].Value);

                VeTauDTO ve = new VeTauDTO
                {
                    MaVeTau = maVe,
                    MaKH = maKH,
                    MaChuyenTau = maChuyen,
                    MaGhe = maGhe,
                    SoLuong = 1,
                    NgayDatVe = dtpDi.Value,
                    TrangThai = cmbTrangThai.SelectedItem.ToString()  // THÊM DÒNG NÀY
                };

                if (bll.CapNhatVe(ve))
                {
                    MessageBox.Show("Sửa vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (!string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
                        LoadVeDataByKhachHang(maKH);
                    else
                        LoadAllVeData();

                    ClearVeForm();
                }
                else
                {
                    MessageBox.Show("Sửa vé thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= XÓA VÉ =================
        private void BntXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaVe.Text))
                {
                    MessageBox.Show("Chưa chọn vé để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa vé này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.No) return;

                int maVe = Convert.ToInt32(txtMaVe.Text);
                int maKH = string.IsNullOrWhiteSpace(txtMaKhachHang.Text) ? 0 : Convert.ToInt32(txtMaKhachHang.Text);

                if (bll.XoaVe(maVe))
                {
                    MessageBox.Show("Xóa vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (maKH > 0)
                        LoadVeDataByKhachHang(maKH);
                    else
                        LoadAllVeData();

                    ClearVeForm();
                }
                else
                {
                    MessageBox.Show("Xóa vé thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= LÀM MỚI FORM =================
        private void BntLamMoi_Click(object sender, EventArgs e)
        {
            ResetAllForm();
        }

        // ================= CLICK TRÊN DATAGRIDVIEW =================
        private async void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            loading = true;

            try
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Cập nhật mã khách hàng
                if (row.Cells["MaKH"].Value != null)
                {
                    txtMaKhachHang.Text = row.Cells["MaKH"].Value.ToString();
                }

                // Hiển thị mã vé
                txtMaVe.Text = row.Cells["MaVeTau"].Value?.ToString();

                // Lấy mã chuyến tàu và loại ghế
                int maChuyen = Convert.ToInt32(row.Cells["MaChuyenTau"].Value);
                string loaiGheCanSet = row.Cells["LoaiGhe"].Value.ToString();

                // Set combo chuyến tàu
                cmbMaChuyenTau.SelectedValue = maChuyen;

                // Đợi combo chuyến tàu load xong
                await System.Threading.Tasks.Task.Delay(300);

                // Set loại ghế
                cmbLoaiGhe.SelectedValue = loaiGheCanSet;

                // ========== THÊM: Hiển thị trạng thái ==========
                if (row.Cells["TrangThai"].Value != null && row.Cells["TrangThai"].Value != DBNull.Value)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();
                    if (cmbTrangThai.Items.Contains(trangThai))
                        cmbTrangThai.SelectedItem = trangThai;
                }

                // Hiển thị giá tiền
                if (row.Cells["GiaTien"].Value != null && row.Cells["GiaTien"].Value != DBNull.Value)
                {
                    decimal gia = Convert.ToDecimal(row.Cells["GiaTien"].Value);
                    txtGiaTien.Text = $"{gia:N0} VNĐ";
                }

                // Hiển thị thông tin chuyến tàu
                if (row.Cells["TenGaDi"].Value != null)
                    txtGaDi.Text = row.Cells["TenGaDi"].Value.ToString();
                if (row.Cells["TenGaDen"].Value != null)
                    txtGaDen.Text = row.Cells["TenGaDen"].Value.ToString();
                if (row.Cells["LoaiTau"].Value != null)
                    txtTenTau.Text = row.Cells["LoaiTau"].Value.ToString();
                if (row.Cells["ThoiGianKhoiHanh"].Value != null && row.Cells["ThoiGianKhoiHanh"].Value != DBNull.Value)
                    dtpDi.Value = Convert.ToDateTime(row.Cells["ThoiGianKhoiHanh"].Value);
                if (row.Cells["ThoiGianDen"].Value != null && row.Cells["ThoiGianDen"].Value != DBNull.Value)
                    dtpDen.Value = Convert.ToDateTime(row.Cells["ThoiGianDen"].Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn vé: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                loading = false;
            }
        }
    }
}