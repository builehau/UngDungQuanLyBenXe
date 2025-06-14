using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace QuanLyBenXe.DTO
{
    public class ThongTinXeDTO
    {
        public int ID { get; set; }
        public string BienSoXe { get; set; }
        public string HangSX { get; set; }
        public decimal GiaVe { get; set; }
        public DateTime NgayMua { get; set; }
        public DateTime NgayCapNhat { get; set; }
        public int SoNgaySuaChua { get; set; }
        public decimal TienBaoDuong { get; set; }
        public int SoLanHong { get; set; }
    }
}

