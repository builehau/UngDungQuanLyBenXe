using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class TaiKhoanBUS
    {
        TaiKhoanDAL dal = new TaiKhoanDAL();

        public TaiKhoanDTO DangNhap(string username, string password)
        {
            return dal.DangNhap(username, password);
        }

        public string LayChucVu(int id_quyen)
        {
            return dal.LayChucVu(id_quyen);
        }
    }
}
