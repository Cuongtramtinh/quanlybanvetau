using DAL;
using DataAccessLayer;
using DataTransferObjectLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class DangNhapBLL
    {
        DangNhapDAL dal = new DangNhapDAL();

        public string DangNhap(DangNhapDTO dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.TenDangNhap) ||
                string.IsNullOrWhiteSpace(dto.MatKhau))
            {
                return null;
            }

            return dal.KiemTraDangNhap(dto);
        }
    }
}