using System;
using System.Data;
using DataAccessLayer;
using DataTransferObjectLayer;
namespace BusinessLogicLayer
{
    public class ChuyenTauBLL
    {
        ChuyenTauDAL dal = new ChuyenTauDAL();

        // Lấy danh sách
        public DataTable GetAll()
        {
            return dal.GetAllChuyenTau();
        }

        // Thêm
        public string Them(ChuyenTauDTO ct)
        {
            if (string.IsNullOrWhiteSpace(ct.MaChuyenTau))
                return "Thiếu mã chuyến tàu";

            if (dal.CheckExists(ct.MaChuyenTau))
                return "Mã chuyến đã tồn tại";

            bool ok = dal.ThemChuyenTau(ct);

            return ok ? "Thêm thành công" : "Thêm thất bại";
        }
        // sua

        public string Sua(ChuyenTauDTO ct)
        {
            if (string.IsNullOrWhiteSpace(ct.MaChuyenTau))
                return "Thiếu mã chuyến";

            bool ok = dal.CapNhatChuyenTau(ct);

            return ok ? "Cập nhật thành công" : "Cập nhật thất bại";
        }

        // Xoá
        public string Xoa(string ma)
        {
            if (string.IsNullOrWhiteSpace(ma))
                return "Thiếu mã chuyến";

            bool ok = dal.XoaChuyenTau(ma);

            return ok ? "Xóa thành công" : "Xóa thất bại";
        }
    }
}