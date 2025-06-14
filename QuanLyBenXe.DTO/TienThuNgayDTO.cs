using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBenXe.DTO
{
    public class TienThuNgayDTO
    {
        public int ID { get; set; }
        public string BienSoXe { get; set; }
        public DateTime NgayHoatDong { get; set; }
        public decimal TongThu { get; set; }
        public decimal DuToan { get; set; }
        public decimal Thue { get; set; }
    }
}

