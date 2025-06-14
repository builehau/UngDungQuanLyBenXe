using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.DAL
{
    public class BaoCaoThongKeDAL : DBConnect
    {
        public List<BaoCaoThongKeDTO> GetBaoCaoTheoKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            List<BaoCaoThongKeDTO> list = new List<BaoCaoThongKeDTO>();
            OpenConnection();

            SqlCommand cmd = new SqlCommand("sp_TraCuuBaoCaoTheoKhoangNgay", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
            cmd.Parameters.AddWithValue("@DenNgay", denNgay);

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                BaoCaoThongKeDTO bc = new BaoCaoThongKeDTO()
                {
                    MaBaoCao = dr["MaBaoCao"].ToString(),
                    Ngay = Convert.ToDateTime(dr["Ngay"]),
                    TongXe = Convert.ToInt32(dr["TongXe"]),
                    TongDoanhThu = Convert.ToDecimal(dr["TongDoanhThu"]),
                    TongChuyenDi = Convert.ToInt32(dr["TongChuyenDi"]),
                    TongLaiXe = Convert.ToInt32(dr["TongLaiXe"]),
                    TongXeCN = Convert.ToInt32(dr["TongXeCN"]),
                    SoXeHoatDong = Convert.ToInt32(dr["SoXeHoatDong"]),
                    SoXeDangSuaChua = Convert.ToInt32(dr["SoXeDangSuaChua"]),
                    SoTuyen = Convert.ToInt32(dr["SoTuyen"]),
                    TongDoanhThuTrongNgay = Convert.ToDecimal(dr["TongDoanhThuTrongNgay"])
                };
                list.Add(bc);
            }

            CloseConnection();
            return list;
        }

        public List<BaoCaoThongKeDTO> GetTatCaBaoCao()
        {
            List<BaoCaoThongKeDTO> list = new List<BaoCaoThongKeDTO>();
            OpenConnection();

            SqlCommand cmd = new SqlCommand("SELECT * FROM BaoCaoThongKe ORDER BY Ngay ASC", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                BaoCaoThongKeDTO bc = new BaoCaoThongKeDTO()
                {
                    MaBaoCao = dr["MaBaoCao"].ToString(),
                    Ngay = Convert.ToDateTime(dr["Ngay"]),
                    TongXe = Convert.ToInt32(dr["TongXe"]),
                    TongDoanhThu = Convert.ToDecimal(dr["TongDoanhThu"]),
                    TongChuyenDi = Convert.ToInt32(dr["TongChuyenDi"]),
                    TongLaiXe = Convert.ToInt32(dr["TongLaiXe"]),
                    TongXeCN = Convert.ToInt32(dr["TongXeCN"]),
                    SoXeHoatDong = Convert.ToInt32(dr["SoXeHoatDong"]),
                    SoXeDangSuaChua = Convert.ToInt32(dr["SoXeDangSuaChua"]),
                    SoTuyen = Convert.ToInt32(dr["SoTuyen"]),
                    TongDoanhThuTrongNgay = Convert.ToDecimal(dr["TongDoanhThuTrongNgay"])
                };
                list.Add(bc);
            }

            CloseConnection();
            return list;
        }

    }
}

