using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using QuanLyBenXe.DTO;
using QuanLyBenXe.DAL;

namespace QuanLyBenXe.BUS
{
    public class DanhSachXeBUS
    {
        DanhSachXeDAL dal = new DanhSachXeDAL();

        public DataTable GetAll() => dal.GetAll();
        public bool Insert(DanhSachXeDTO xe) => dal.Insert(xe);
        public bool Update(DanhSachXeDTO xe) => dal.Update(xe);
        public bool Delete(string bienSoXe) => dal.Delete(bienSoXe);
        public DataTable Search(string keyword) => dal.Search(keyword);
        public DataTable GetMaBenList() => dal.GetMaBenList();
    }
}
