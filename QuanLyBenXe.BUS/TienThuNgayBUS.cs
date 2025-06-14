using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class TienThuNgayBUS
    {
        private TienThuNgayDAL dal = new TienThuNgayDAL();

        public DataTable GetAll() => dal.GetAll();

        public bool Insert(TienThuNgayDTO dto) => dal.Insert(dto);

        public bool Update(TienThuNgayDTO dto) => dal.Update(dto);

        public bool Delete(string bsx, DateTime ngay) => dal.Delete(bsx, ngay);

        public DataTable Search(string keyword) => dal.Search(keyword);
    }
}

