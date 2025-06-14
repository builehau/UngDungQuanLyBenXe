using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBenXe.DTO
{
    public class BenXeDTO
    {
        public int ID { get; set; }
        public string MaBen { get; set; }
        public string TenBen { get; set; }
        public string QuanLyLoai { get; set; }
        public string MaVung { get; set; }
        public string DiaChi { get; set; }
        public string DienThoai { get; set; }

        public BenXeDTO() { }

        public BenXeDTO(int id, string maBen, string tenBen, string quanLyLoai, string maVung, string diaChi, string dienThoai)
        {
            ID = id;
            MaBen = maBen;
            TenBen = tenBen;
            QuanLyLoai = quanLyLoai;
            MaVung = maVung;
            DiaChi = diaChi;
            DienThoai = dienThoai;
        }
    }

}
