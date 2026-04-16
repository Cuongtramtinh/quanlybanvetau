using System;
using System.Collections.Generic;
using System.Data;

namespace DataTransferObjectLayer
{
    // ============= ĐỊNH NGHĨA CÁC DTO =============

    public class VeTauReportDTO
    {
        public int MaVeTau { get; set; }
        public string HoVaTen { get; set; }
        public string SoDienThoai { get; set; }
        public string CMND { get; set; }
        public string TenGaDi { get; set; }
        public string TenGaDen { get; set; }
        public DateTime ThoiGianKhoiHanh { get; set; }
        public string TenTau { get; set; }
        public string TenGhe { get; set; }
        public decimal GiaTien { get; set; }
        public DateTime NgayDatVe { get; set; }
        public string TrangThai { get; set; }
        public string PhuongThucThanhToan { get; set; }
    }

    public class DoanhThuReportDTO
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public int SoLuongVe { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal TiLe { get; set; }
    }

    public class DoanhThuTheoNgayDTO
    {
        public DateTime Ngay { get; set; }
        public int SoLuongVe { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class ChuyenTauReportDTO
    {
        public int MaChuyenTau { get; set; }
        public string TenGaDi { get; set; }
        public string TenGaDen { get; set; }
        public DateTime ThoiGianKhoiHanh { get; set; }
        public DateTime ThoiGianDen { get; set; }
        public string TenTau { get; set; }
        public int SoGheTrong { get; set; }
        public int SoGheDaDat { get; set; }
    }

    public class KhachHangReportDTO
    {
        public int MaKH { get; set; }
        public string HoVaTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public int SoLuongVeDaMua { get; set; }
        public decimal TongTienDaThanhToan { get; set; }
    }

    public class KhachHangVIPDTO
    {
        public int MaKH { get; set; }
        public string HoVaTen { get; set; }
        public string SoDienThoai { get; set; }
        public int SoLuongVeDaMua { get; set; }
        public decimal TongTienDaThanhToan { get; set; }
    }

    public class DashboardStatsDTO
    {
        public int TongKhachHang { get; set; }
        public int TongVeDaBan { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int VeHomNay { get; set; }
        public int ChuyenSapDi { get; set; }
    }

    public class VeTheoChuyenTauDTO
    {
        public int MaVeTau { get; set; }
        public string HoVaTen { get; set; }
        public string SoDienThoai { get; set; }
        public string TenGhe { get; set; }
        public decimal GiaTien { get; set; }
        public DateTime NgayDatVe { get; set; }
        public string TrangThai { get; set; }
        public string PhuongThucThanhToan { get; set; }
    }

    // ============= EXTENSION METHODS =============
    public static class ReportDTOExtensions
    {
        // ... (giữ nguyên code bạn đã viết)
    }
}