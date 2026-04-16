using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTransferObjectLayer
{
    public class ChuyenTauDTO
    {
        public string MaChuyenTau { get; set; }
        public string MaTau { get; set; }
        public string MaGaDi { get; set; }
        public string MaGaDen { get; set; }
        public DateTime ThoiGianKhoiHanh { get; set; }
        public DateTime ThoiGianDen { get; set; }
    }
}
