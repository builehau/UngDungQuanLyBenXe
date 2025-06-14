using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class LaiXeBUS
    {
        private LaiXeDAL dal = new LaiXeDAL();

        public List<LaiXeDTO> GetAll() => dal.GetAll();
        public bool Insert(LaiXeDTO lx) => dal.Insert(lx);
        public bool Update(LaiXeDTO lx) => dal.Update(lx);
        public bool Delete(string maLX) => dal.Delete(maLX);
        public List<string> GetDanhSachBienSoXe() => dal.GetDanhSachBienSoXe();
        public bool IsDuplicate(LaiXeDTO lx)
        {
            var allDrivers = GetAll();
            return allDrivers.Any(d =>
                d.MaLaiXe == lx.MaLaiXe || d.DienThoai == lx.DienThoai);
        }
        public List<LaiXeDTO> TimKiemLaiXe(string tuKhoa)
        {
            return dal.Search(tuKhoa);
        }


    }
}
