using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DAL;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.BUS
{
    public class BaoCaoThongKeBUS
    {
        private BaoCaoThongKeDAL dal = new BaoCaoThongKeDAL();

        public List<BaoCaoThongKeDTO> LayBaoCao(DateTime tuNgay, DateTime denNgay)
        {
            return dal.GetBaoCaoTheoKhoangNgay(tuNgay, denNgay);
        }
        public List<BaoCaoThongKeDTO> LayTatCaBaoCao()
        {
            return dal.GetTatCaBaoCao();
        }
    }
}


