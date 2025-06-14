using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DTO;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyBenXe.DAL
{
    public class ThongTinXeDAL : DBConnect
    {
        public List<ThongTinXeDTO> GetAll()
        {
            List<ThongTinXeDTO> list = new List<ThongTinXeDTO>();
            string query = "SELECT * FROM ThongTinXe";

            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new ThongTinXeDTO
                {
                    ID = (int)reader["ID"],
                    BienSoXe = reader["BienSoXe"].ToString(),
                    HangSX = reader["HangSX"].ToString(),
                    GiaVe = (decimal)reader["GiaVe"],
                    NgayMua = (DateTime)reader["NgayMua"],
                    NgayCapNhat = (DateTime)reader["NgayCapNhat"],
                    SoNgaySuaChua = (int)reader["SoNgaySuaChua"],
                    TienBaoDuong = (decimal)reader["TienBaoDuong"],
                    SoLanHong = (int)reader["SoLanHong"]
                });
            }

            conn.Close();
            return list;
        }

        public bool Insert(ThongTinXeDTO xe)
        {
            string query = @"INSERT INTO ThongTinXe 
                (BienSoXe, HangSX, GiaVe, NgayMua, NgayCapNhat, SoNgaySuaChua, TienBaoDuong, SoLanHong) 
                VALUES (@BienSoXe, @HangSX, @GiaVe, @NgayMua, @NgayCapNhat, @SoNgaySuaChua, @TienBaoDuong, @SoLanHong)";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", xe.BienSoXe);
            cmd.Parameters.AddWithValue("@HangSX", xe.HangSX);
            cmd.Parameters.AddWithValue("@GiaVe", xe.GiaVe);
            cmd.Parameters.AddWithValue("@NgayMua", xe.NgayMua);
            cmd.Parameters.AddWithValue("@NgayCapNhat", xe.NgayCapNhat);
            cmd.Parameters.AddWithValue("@SoNgaySuaChua", xe.SoNgaySuaChua);
            cmd.Parameters.AddWithValue("@TienBaoDuong", xe.TienBaoDuong);
            cmd.Parameters.AddWithValue("@SoLanHong", xe.SoLanHong);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();

            return result > 0;
        }

        public bool Update(ThongTinXeDTO xe)
        {
            string query = @"UPDATE ThongTinXe SET 
                HangSX=@HangSX, GiaVe=@GiaVe, NgayMua=@NgayMua, NgayCapNhat=@NgayCapNhat, 
                SoNgaySuaChua=@SoNgaySuaChua, TienBaoDuong=@TienBaoDuong, SoLanHong=@SoLanHong
                WHERE BienSoXe=@BienSoXe";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", xe.BienSoXe);
            cmd.Parameters.AddWithValue("@HangSX", xe.HangSX);
            cmd.Parameters.AddWithValue("@GiaVe", xe.GiaVe);
            cmd.Parameters.AddWithValue("@NgayMua", xe.NgayMua);
            cmd.Parameters.AddWithValue("@NgayCapNhat", xe.NgayCapNhat);
            cmd.Parameters.AddWithValue("@SoNgaySuaChua", xe.SoNgaySuaChua);
            cmd.Parameters.AddWithValue("@TienBaoDuong", xe.TienBaoDuong);
            cmd.Parameters.AddWithValue("@SoLanHong", xe.SoLanHong);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();

            return result > 0;
        }

        public bool Delete(string bienSoXe)
        {
            string query = "DELETE FROM ThongTinXe WHERE BienSoXe = @BienSoXe";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", bienSoXe);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();

            return result > 0;
        }

        public List<string> GetAllBienSoXe()
        {
            List<string> list = new List<string>();
            string query = "SELECT BienSoXe FROM DanhSachXe";
            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(reader["BienSoXe"].ToString());
            }
            conn.Close();

            return list;
        }
    }
}
