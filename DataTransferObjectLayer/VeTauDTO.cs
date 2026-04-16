using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjectLayer
{
    public class VeTauDTO
    {
        // ================== PRIMARY KEY ==================
        public int MaVeTau { get; set; }

        // ================== FOREIGN KEY ==================
        public int MaKH { get; set; }
        public int MaChuyenTau { get; set; }
        public int MaGhe { get; set; }

        // ================== DATA ==================
        public DateTime NgayDatVe { get; set; }
        public int SoLuong { get; set; }

        // ================== OPTIONAL (KHÔNG LƯU DB - CHỈ UI HIỂN THỊ) ==================
        public string HoVaTen { get; set; }
        public string SoDienThoai { get; set; }
        public string CanCuoc { get; set; }  // THÊM DÒNG NÀY NẾU MUỐN
        public string LoaiGhe { get; set; }
        public string TenGhe { get; set; }
        public string LoaiTau { get; set; }
        public decimal GiaTien { get; set; }
        public string TrangThai { get; set; }  // THÊM DÒNG NÀY

        // Thông tin chuyến tàu
        public string TenGaDi { get; set; }
        public string TenGaDen { get; set; }
        public DateTime ThoiGianKhoiHanh { get; set; }
        public DateTime ThoiGianDen { get; set; }
    }
}