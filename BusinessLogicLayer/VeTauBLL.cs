using DataAccessLayer;
using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class VeTauBLL
    {
        VeTauDAL dal = new VeTauDAL();

        // ================== ADD ==================
        public bool ThemVe(VeTauDTO ve)
        {

            if (ve.MaKH <= 0)
                throw new Exception("Mã khách hàng không hợp lệ");

            if (ve.MaChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            if (ve.MaGhe <= 0)
                throw new Exception("Mã ghế không hợp lệ");

            if (ve.SoLuong <= 0)
                throw new Exception("Số lượng phải > 0");

            // CHECK GHẾ CÒN TRỐNG
            if (!dal.GheConTrong(ve.MaGhe, ve.MaChuyenTau))
                throw new Exception("Ghế này đã được đặt!");

            // CHECK GIÁ VÉ
            decimal gia = dal.GetGiaVe(ve.MaChuyenTau, ve.MaGhe);
            if (gia <= 0)
                throw new Exception("Không tìm thấy giá vé phù hợp!");

            ve.NgayDatVe = ve.NgayDatVe == default ? DateTime.Now : ve.NgayDatVe;

            // Gán trạng thái mặc định
            if (string.IsNullOrWhiteSpace(ve.TrangThai))
                ve.TrangThai = "Đã đặt";

            return dal.ThemVe(ve);
        }

        // ================== UPDATE ==================
        public bool CapNhatVe(VeTauDTO ve)
        {
            if (ve.MaVeTau <= 0)
                throw new Exception("Mã vé không hợp lệ");

            if (ve.MaKH <= 0)
                throw new Exception("Mã khách hàng không hợp lệ");

            if (ve.MaChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            if (ve.MaGhe <= 0)
                throw new Exception("Mã ghế không hợp lệ");

            if (ve.SoLuong <= 0)
                throw new Exception("Số lượng phải > 0");

            // Validate trạng thái
            if (!string.IsNullOrWhiteSpace(ve.TrangThai))
            {
                string[] hopLe = { "Đã đặt", "Đã hủy", "Đã sử dụng" };
                if (!hopLe.Contains(ve.TrangThai))
                    throw new Exception("Trạng thái không hợp lệ! Chỉ chấp nhận: Đã đặt, Đã hủy, Đã sử dụng");
            }

            // CHECK GHÉ (tránh update trùng ghế)
            if (!dal.GheConTrong(ve.MaGhe, ve.MaChuyenTau, ve.MaVeTau))
                throw new Exception("Ghế này đã được đặt bởi vé khác!");

            return dal.CapNhatVe(ve);
        }

        // ================== UPDATE TRẠNG THÁI VÉ ==================
        public bool CapNhatTrangThaiVe(int maVeTau, string trangThaiMoi)
        {
            if (maVeTau <= 0)
                throw new Exception("Mã vé không hợp lệ");

            if (string.IsNullOrWhiteSpace(trangThaiMoi))
                throw new Exception("Trạng thái không hợp lệ");

            string[] hopLe = { "Đã đặt", "Đã hủy", "Đã sử dụng" };
            if (!hopLe.Contains(trangThaiMoi))
                throw new Exception("Trạng thái không hợp lệ! Chỉ chấp nhận: Đã đặt, Đã hủy, Đã sử dụng");

            if (!dal.KiemTraTonTai(maVeTau))
                throw new Exception("Vé không tồn tại");

            return dal.CapNhatTrangThaiVe(maVeTau, trangThaiMoi);
        }

        // ================== DELETE ==================
        public bool XoaVe(int maVeTau)
        {
            if (maVeTau <= 0)
                throw new Exception("Mã vé không hợp lệ");

            if (!dal.KiemTraTonTai(maVeTau))
                throw new Exception("Vé không tồn tại");

            return dal.XoaVe(maVeTau);
        }

        // ================== GET ALL ==================
        public DataTable GetAllVe()
        {
            return dal.GetAllVe();
        }

        // ================== GET VÉ THEO TRẠNG THÁI ==================
        public DataTable GetVeByTrangThai(string trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai))
                return GetAllVe();

            string[] hopLe = { "Đã đặt", "Đã hủy", "Đã sử dụng" };
            if (!hopLe.Contains(trangThai))
                throw new Exception("Trạng thái không hợp lệ!");

            return dal.GetVeByTrangThai(trangThai);
        }

        // ================== LẤY VÉ THEO KHÁCH HÀNG ==================
        public DataTable GetVeByKhachHang(int maKH)
        {
            if (maKH <= 0)
                throw new Exception("Mã khách hàng không hợp lệ");

            return dal.GetVeByKhachHang(maKH);
        }

        // ================== LẤY VÉ THEO KHÁCH HÀNG VÀ TRẠNG THÁI ==================
        public DataTable GetVeByKhachHangAndTrangThai(int maKH, string trangThai)
        {
            if (maKH <= 0)
                throw new Exception("Mã khách hàng không hợp lệ");

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                string[] hopLe = { "Đã đặt", "Đã hủy", "Đã sử dụng" };
                if (!hopLe.Contains(trangThai))
                    throw new Exception("Trạng thái không hợp lệ!");
            }

            return dal.GetVeByKhachHangAndTrangThai(maKH, trangThai);
        }

        // ================== LẤY VÉ THEO CHUYẾN TÀU ==================
        public DataTable GetVeByChuyenTau(int maChuyenTau)
        {
            if (maChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            return dal.GetVeByChuyenTau(maChuyenTau);
        }

        // ================== TÌM KIẾM VÉ ==================
        public DataTable TimVe(string maChuyenTau, string tenKhachHang)
        {
            return dal.TimVe(maChuyenTau, tenKhachHang);
        }

        // ================== TÌM KIẾM VÉ NÂNG CAO ==================
        public DataTable TimVeNangCao(string maChuyenTau, string tenKhachHang, string trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            return dal.TimVeNangCao(maChuyenTau, tenKhachHang, trangThai, tuNgay, denNgay);
        }

        // ================== TÍNH DOANH THU ==================
        public decimal TinhDoanhThu(DateTime tuNgay, DateTime denNgay, string trangThai = "Đã sử dụng")
        {
            if (tuNgay > denNgay)
                throw new Exception("Ngày bắt đầu phải nhỏ hơn ngày kết thúc");

            if (!string.IsNullOrWhiteSpace(trangThai))
            {
                string[] hopLe = { "Đã đặt", "Đã hủy", "Đã sử dụng" };
                if (!hopLe.Contains(trangThai))
                    throw new Exception("Trạng thái không hợp lệ!");
            }

            return dal.TinhDoanhThu(tuNgay, denNgay, trangThai);
        }

        // ================== TÍNH DOANH THU THEO CHUYẾN TÀU ==================
        public decimal TinhDoanhThuTheoChuyenTau(int maChuyenTau, string trangThai = "Đã sử dụng")
        {
            if (maChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            return dal.TinhDoanhThuTheoChuyenTau(maChuyenTau, trangThai);
        }

        // ================== LẤY BÁO CÁO DOANH THU CHI TIẾT ==================
        public DataTable GetBaoCaoDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay > denNgay)
                throw new Exception("Ngày bắt đầu phải nhỏ hơn ngày kết thúc");

            return dal.GetBaoCaoDoanhThu(tuNgay, denNgay);
        }

        // ================== THỐNG KÊ SỐ LƯỢNG VÉ THEO TRẠNG THÁI ==================
        public Dictionary<string, int> ThongKeVeTheoTrangThai()
        {
            DataTable dt = dal.ThongKeVeTheoTrangThai();
            Dictionary<string, int> result = new Dictionary<string, int>();

            foreach (DataRow row in dt.Rows)
            {
                string trangThai = row["TrangThai"].ToString();
                int soLuong = Convert.ToInt32(row["SoLuong"]);
                result[trangThai] = soLuong;
            }

            return result;
        }

        // ================== GET GIÁ VÉ THEO MÃ GHẾ ==================
        public decimal GetGiaVe(int maChuyenTau, int maGhe)
        {
            if (maChuyenTau <= 0 || maGhe <= 0)
                return 0;

            return dal.GetGiaVe(maChuyenTau, maGhe);
        }

        // ================== GET GIÁ VÉ THEO LOẠI GHẾ ==================
        public decimal GetGiaVeByLoaiGhe(int maChuyenTau, string loaiGhe)
        {
            if (maChuyenTau <= 0 || string.IsNullOrWhiteSpace(loaiGhe))
                return 0;

            return dal.GetGiaVeByLoaiGhe(maChuyenTau, loaiGhe);
        }

        // ================== LẤY MÃ KHÁCH HÀNG THEO SĐT ==================
        public int GetMaKH(string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(soDienThoai))
                throw new Exception("Số điện thoại không hợp lệ");

            return dal.GetMaKH(soDienThoai);
        }

        // ================== LẤY THÔNG TIN KHÁCH HÀNG THEO SĐT ==================
        public DataTable GetThongTinKhachHang(string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(soDienThoai))
                throw new Exception("Số điện thoại không hợp lệ");

            return dal.GetThongTinKhachHang(soDienThoai);
        }

        // ================== LẤY THÔNG TIN KHÁCH HÀNG THEO MÃ ==================
        public DataTable GetThongTinKhachHangTheoMa(int maKH)
        {
            if (maKH <= 0)
                throw new Exception("Mã khách hàng không hợp lệ");

            return dal.GetThongTinKhachHangTheoMa(maKH);
        }

        // ================== LẤY GHẾ TRỐNG ==================
        public int GetMaGheTrong(string loaiGhe, int maChuyenTau)
        {
            if (string.IsNullOrWhiteSpace(loaiGhe))
                throw new Exception("Loại ghế không hợp lệ");

            if (maChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            return dal.GetMaGheTrong(loaiGhe, maChuyenTau);
        }

        // ================== CHECK GHẾ CÒN TRỐNG ==================
        public bool GheConTrong(int maGhe, int maChuyenTau)
        {
            if (maGhe <= 0 || maChuyenTau <= 0)
                return false;

            return dal.GheConTrong(maGhe, maChuyenTau);
        }

        // ================== LẤY THÔNG TIN CHUYẾN TÀU ==================
        public DataTable GetThongTinChuyenTau(int maChuyenTau)
        {
            if (maChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            return dal.GetThongTinChuyenTau(maChuyenTau);
        }

        // ================== LẤY DANH SÁCH CHUYẾN TÀU ==================
        public DataTable GetAllChuyenTau()
        {
            return dal.GetAllChuyenTau();
        }

        // ================== LẤY DANH SÁCH LOẠI GHẾ THEO CHUYẾN TÀU ==================
        public DataTable GetLoaiGheByChuyenTau(int maChuyenTau)
        {
            if (maChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            return dal.GetLoaiGheByChuyenTau(maChuyenTau);
        }

        // ================== LẤY DANH SÁCH GHẾ TRỐNG CHI TIẾT ==================
        public DataTable GetDanhSachGheTrong(int maChuyenTau)
        {
            if (maChuyenTau <= 0)
                throw new Exception("Mã chuyến tàu không hợp lệ");

            return dal.GetDanhSachGheTrong(maChuyenTau);
        }

        // ================== KIỂM TRA VÉ TỒN TẠI ==================
        public bool KiemTraTonTai(int maVeTau)
        {
            if (maVeTau <= 0)
                return false;

            return dal.KiemTraTonTai(maVeTau);
        }

        // ================== LẤY THÔNG TIN VÉ THEO MÃ ==================
        public DataTable GetVeByMa(int maVeTau)
        {
            if (maVeTau <= 0)
                throw new Exception("Mã vé không hợp lệ");

            return dal.GetVeByMa(maVeTau);
        }
    }
}