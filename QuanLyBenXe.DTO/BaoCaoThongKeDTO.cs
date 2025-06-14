using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBenXe.DTO
{
    public class BaoCaoThongKeDTO
    {
        public string MaBaoCao { get; set; }
        public DateTime Ngay { get; set; }
        public int TongXe { get; set; }
        public decimal TongDoanhThu { get; set; }
        public int TongChuyenDi { get; set; }
        public int TongLaiXe { get; set; }
        public int TongXeCN { get; set; }
        public int SoXeHoatDong { get; set; }
        public int SoXeDangSuaChua { get; set; }
        public int SoTuyen { get; set; }
        public decimal TongDoanhThuTrongNgay { get; set; }
    }


}
