using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.DAL
{
    public class CapNhatDAL : DBConnect
    {
        public List<CapNhatDTO> GetAll()
        {
            List<CapNhatDTO> list = new List<CapNhatDTO>();
            string query = "SELECT * FROM CapNhat";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CapNhatDTO
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    MaBen = reader["MaBen"].ToString(),
                    TongXe = Convert.ToInt32(reader["TongXe"]),
                    SoXeThanhLy = Convert.ToInt32(reader["SoXeThanhLy"]),
                    SoXeHoatDong = Convert.ToInt32(reader["SoXeHoatDong"]),
                    SoXeDangSuaChua = Convert.ToInt32(reader["SoXeDangSuaChua"])
                });
            }
            conn.Close();
            return list;
        }

        public bool Insert(CapNhatDTO c)
        {
            string query = "INSERT INTO CapNhat (MaBen, TongXe, SoXeThanhLy, SoXeHoatDong, SoXeDangSuaChua) " +
                           "VALUES (@MaBen, @TongXe, @SoXeThanhLy, @SoXeHoatDong, @SoXeDangSuaChua)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaBen", c.MaBen);
            cmd.Parameters.AddWithValue("@TongXe", c.TongXe);
            cmd.Parameters.AddWithValue("@SoXeThanhLy", c.SoXeThanhLy);
            cmd.Parameters.AddWithValue("@SoXeHoatDong", c.SoXeHoatDong);
            cmd.Parameters.AddWithValue("@SoXeDangSuaChua", c.SoXeDangSuaChua);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Update(CapNhatDTO c)
        {
            string query = "UPDATE CapNhat SET TongXe=@TongXe, SoXeThanhLy=@SoXeThanhLy, " +
                           "SoXeHoatDong=@SoXeHoatDong, SoXeDangSuaChua=@SoXeDangSuaChua WHERE MaBen=@MaBen";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TongXe", c.TongXe);
            cmd.Parameters.AddWithValue("@SoXeThanhLy", c.SoXeThanhLy);
            cmd.Parameters.AddWithValue("@SoXeHoatDong", c.SoXeHoatDong);
            cmd.Parameters.AddWithValue("@SoXeDangSuaChua", c.SoXeDangSuaChua);
            cmd.Parameters.AddWithValue("@MaBen", c.MaBen);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Delete(string maBen)
        {
            string query = "DELETE FROM CapNhat WHERE MaBen=@MaBen";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaBen", maBen);
            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }


        public bool CheckExists(string maBen)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM CapNhat WHERE MaBen = @MaBen", conn);
            cmd.Parameters.AddWithValue("@MaBen", maBen);
            int count = (int)cmd.ExecuteScalar();
            conn.Close();
            return count > 0;
        }

        public DataTable GetAllMaBen()
        {
            DataTable dt = new DataTable();
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT MaBen FROM BenXe", conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            conn.Close();
            return dt;
        }



    }
}