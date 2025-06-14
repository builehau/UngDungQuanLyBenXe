using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class DSTuyenDuongBUS
    {
        DSTuyenDuongDAL dal = new DSTuyenDuongDAL();

        public List<DSTuyenDuong> GetAllDSTuyenDuong()
        {
            return dal.GetAllDSTuyenDuong();
        }

        public List<string> GetAllBienSoXe()
        {
            return dal.GetAllBienSoXe();
        }

        public bool InsertDSTuyenDuong(DSTuyenDuong td)
        {
            return dal.InsertDSTuyenDuong(td);
        }

        public bool UpdateDSTuyenDuong(DSTuyenDuong td)
        {
            return dal.UpdateDSTuyenDuong(td);
        }

        public bool DeleteDSTuyenDuong(string bienSoXe)
        {
            return dal.DeleteDSTuyenDuong(bienSoXe);
        }

        public List<DSTuyenDuong> SearchDSTuyenDuong(string keyword)
        {
            return dal.SearchDSTuyenDuong(keyword);
        }

        public bool IsMaTuyenExists(string maTuyen)
        {
            var danhSach = GetAllDSTuyenDuong();
            return danhSach.Any(t => t.MaTuyen == maTuyen);
        }

    }
}
