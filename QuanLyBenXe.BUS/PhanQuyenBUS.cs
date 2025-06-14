using System.Collections.Generic;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class PhanQuyenBUS
    {
        private PhanQuyenDAL pqDAL = new PhanQuyenDAL();

        public List<PhanQuyenDTO> GetAllPhanQuyen()
        {
            return pqDAL.GetAllPhanQuyen();
        }

        public PhanQuyenDTO GetPhanQuyenByID(int id)
        {
            return pqDAL.GetPhanQuyenByID(id);
        }
    }
}
