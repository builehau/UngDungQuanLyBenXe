using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBenXe.DTO
{
    public class NhanVienDTO
    {
        public int ID { get; set; }
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public int MaQuyen { get; set; }
        public string Sdt { get; set; }
        public string Email { get; set; }
    }
}

