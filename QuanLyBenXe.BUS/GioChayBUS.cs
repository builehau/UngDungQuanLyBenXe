using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class GioChayBUS
    {
        private GioChayDAL dal = new GioChayDAL();

        public List<GioChayDTO> GetAll() => dal.GetAll();
        public bool Insert(GioChayDTO gc) => dal.Insert(gc);
        public bool Update(GioChayDTO gc) => dal.Update(gc);
        public bool Delete(int id) => dal.Delete(id);
    }
}

