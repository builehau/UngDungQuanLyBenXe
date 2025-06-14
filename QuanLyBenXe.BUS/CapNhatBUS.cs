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
    public class CapNhatBUS
    {
        CapNhatDAL dal = new CapNhatDAL();

        public List<CapNhatDTO> GetAll() => dal.GetAll();
        public DataTable GetAllMaBen()
        {
            return dal.GetAllMaBen();
        }

        public bool Insert(CapNhatDTO c) => dal.Insert(c);

        public bool Update(CapNhatDTO c) => dal.Update(c);

        public bool Delete(string maBen) => dal.Delete(maBen);

        public bool CheckExists(string maBen)
        {
            return dal.CheckExists(maBen);
        }

    }
}