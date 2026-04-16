using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataTransferObjectLayer
{
    public class KhachHangDTO
    {
        public int MaKH { get; set; }
        public int MaTK { get; set; }
        public string HoVaTen { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public string CanCuoc { get; set; }
    }
}