using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class NhanVienBUS
    {
        NhanVienDAL dal = new NhanVienDAL();

        public List<NhanVienDTO> GetAllNhanVien()
        {
            return dal.GetAllNhanVien();
        }

        public NhanVienDTO GetNhanVienByMaNV(string maNV)
        {
            return dal.GetNhanVienByMaNV(maNV);
        }

        public bool ThemNhanVien(NhanVienDTO nv)
        {
            if (KiemTraTrung(nv))
            {
                return false;
            }
            return dal.ThemNhanVien(nv);
        }

        public bool SuaNhanVien(NhanVienDTO nv)
        {
            return dal.SuaNhanVien(nv);
        }

        public bool XoaNhanVien(int id)
        {
            return dal.XoaNhanVien(id);
        }

        public List<NhanVienDTO> TimKiemNhanVien(string keyword)
        {
            return dal.TimKiemNhanVien(keyword);
        }
        public bool KiemTraTrung(NhanVienDTO nv)
        {
            List<NhanVienDTO> danhSach = dal.GetAllNhanVien();
            return danhSach.Any(x =>
                x.MaNV.Equals(nv.MaNV, StringComparison.OrdinalIgnoreCase) ||
                x.Sdt.Equals(nv.Sdt) ||
                x.Email.Equals(nv.Email, StringComparison.OrdinalIgnoreCase));
        }
    }
}
