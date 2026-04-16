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
    public class KhachHangBLL
    {
        KhachHangDAL dal = new KhachHangDAL();

        // =========================
        // LẤY TẤT CẢ
        // =========================
        public DataTable GetAllKhachHang()
        {
            return dal.GetAllKhachHang();
        }

        // =========================
        // THÊM
        // =========================
        public bool ThemKhachHang(KhachHangDTO kh)
        {
            // có thể validate sau
            return dal.ThemKhachHang(kh);
        }

        // =========================
        // SỬA
        // =========================
        public bool CapNhatKhachHang(KhachHangDTO kh)
        {
            return dal.CapNhatKhachHang(kh);
        }

        // =========================
        // XÓA
        // =========================
        public bool XoaKhachHang(int maKH)
        {
            return dal.XoaKhachHang(maKH);
        }

        // =========================
        // LẤY THEO ID
        // =========================
        public DataRow GetById(int maKH)
        {
            return dal.GetById(maKH);
        }
    }
}
