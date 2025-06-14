using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class ThongTinXeBUS
    {
        private ThongTinXeDAL dal = new ThongTinXeDAL();

        public List<ThongTinXeDTO> GetAll() => dal.GetAll();

        public bool Insert(ThongTinXeDTO xe) => dal.Insert(xe);

        public bool Update(ThongTinXeDTO xe) => dal.Update(xe);

        public bool Delete(string bienSoXe) => dal.Delete(bienSoXe);

        public List<string> GetBienSoXeList() => dal.GetAllBienSoXe();
    }
}
