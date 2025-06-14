using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class BenXeBUS
    {
        private BenXeDAL dal = new BenXeDAL();

        public List<BenXeDTO> GetAll() => dal.GetAll();
        public bool Add(BenXeDTO bx) => dal.Add(bx);
        public bool Update(BenXeDTO bx) => dal.Update(bx);
        public bool Delete(string maBen) => dal.Delete(maBen);
        public List<BenXeDTO> Search(string keyword) => dal.Search(keyword);
        
        public bool Trung (BenXeDTO bx) => dal.Trung(bx);

    }
}

