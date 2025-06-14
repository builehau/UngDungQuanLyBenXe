using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class LoaiXeBUS
    {
        private LoaiXeDAL dal = new LoaiXeDAL();

        public List<LoaiXeDTO> GetAll() => dal.GetAllLoaiXe();

        public List<string> GetBienSoXeList() => dal.GetBienSoXeList();

        public bool Add(LoaiXeDTO lx) => dal.InsertLoaiXe(lx);

        public bool Update(LoaiXeDTO lx) => dal.UpdateLoaiXe(lx);

        public bool Delete(string bienSoXe) => dal.DeleteLoaiXe(bienSoXe);
    }
}
