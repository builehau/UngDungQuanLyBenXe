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
    public class LaiXeDAL : DBConnect
    {
        public List<LaiXeDTO> GetAll()
        {
            List<LaiXeDTO> list = new List<LaiXeDTO>();
            string sql = "SELECT * FROM LaiXe";
            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new LaiXeDTO
                {
                    ID = (int)reader["ID"],
                    BienSoXe = reader["BienSoXe"].ToString(),
                    MaLaiXe = reader["MaLaiXe"].ToString(),
                    HoTen = reader["HoTen"].ToString(),
                    DiaChi = reader["DiaChi"].ToString(),
                    CaPhuTrach = reader["CaPhuTrach"].ToString(),
                    TienLuong = Convert.ToDecimal(reader["TienLuong"]),
                    DienThoai = reader["DienThoai"].ToString()
                });
            }
            conn.Close();
            return list;
        }

        public bool Insert(LaiXeDTO lx)
        {
            string sql = "INSERT INTO LaiXe (BienSoXe, MaLaiXe, HoTen, DiaChi, CaPhuTrach, TienLuong, DienThoai) VALUES (@BienSoXe, @MaLaiXe, @HoTen, @DiaChi, @CaPhuTrach, @TienLuong, @DienThoai)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", lx.BienSoXe);
            cmd.Parameters.AddWithValue("@MaLaiXe", lx.MaLaiXe);
            cmd.Parameters.AddWithValue("@HoTen", lx.HoTen);
            cmd.Parameters.AddWithValue("@DiaChi", lx.DiaChi);
            cmd.Parameters.AddWithValue("@CaPhuTrach", lx.CaPhuTrach);
            cmd.Parameters.AddWithValue("@TienLuong", lx.TienLuong);
            cmd.Parameters.AddWithValue("@DienThoai", lx.DienThoai);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Update(LaiXeDTO lx)
        {
            string sql = "UPDATE LaiXe SET BienSoXe=@BienSoXe, HoTen=@HoTen, DiaChi=@DiaChi, CaPhuTrach=@CaPhuTrach, TienLuong=@TienLuong, DienThoai=@DienThoai WHERE MaLaiXe=@MaLaiXe";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", lx.BienSoXe);
            cmd.Parameters.AddWithValue("@HoTen", lx.HoTen);
            cmd.Parameters.AddWithValue("@DiaChi", lx.DiaChi);
            cmd.Parameters.AddWithValue("@CaPhuTrach", lx.CaPhuTrach);
            cmd.Parameters.AddWithValue("@TienLuong", lx.TienLuong);
            cmd.Parameters.AddWithValue("@DienThoai", lx.DienThoai);
            cmd.Parameters.AddWithValue("@MaLaiXe", lx.MaLaiXe);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Delete(string maLX)
        {
            string sql = "DELETE FROM LaiXe WHERE MaLaiXe=@MaLaiXe";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaLaiXe", maLX);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public List<string> GetDanhSachBienSoXe()
        {
            List<string> list = new List<string>();
            string sql = "SELECT BienSoXe FROM DanhSachXe";
            SqlCommand cmd = new SqlCommand(sql, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(reader["BienSoXe"].ToString());
            }
            conn.Close();
            return list;
        }
        public List<LaiXeDTO> Search(string tuKhoa)
        {
            List<LaiXeDTO> list = new List<LaiXeDTO>();
            string sql = @"SELECT * FROM LaiXe 
                   WHERE MaLaiXe LIKE @TuKhoa 
                      OR HoTen LIKE @TuKhoa 
                      OR DienThoai LIKE @TuKhoa";

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new LaiXeDTO
                {
                    ID = (int)reader["ID"],
                    BienSoXe = reader["BienSoXe"].ToString(),
                    MaLaiXe = reader["MaLaiXe"].ToString(),
                    HoTen = reader["HoTen"].ToString(),
                    DiaChi = reader["DiaChi"].ToString(),
                    CaPhuTrach = reader["CaPhuTrach"].ToString(),
                    TienLuong = Convert.ToDecimal(reader["TienLuong"]),
                    DienThoai = reader["DienThoai"].ToString()
                });
            }
            conn.Close();
            return list;
        }

    }
}
