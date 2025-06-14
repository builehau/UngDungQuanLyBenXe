using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.DAL
{
    public class LoaiXeDAL : DBConnect
    {
        public List<LoaiXeDTO> GetAllLoaiXe()
        {
            List<LoaiXeDTO> list = new List<LoaiXeDTO>();
            string query = "SELECT * FROM LoaiXe";

            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new LoaiXeDTO
                {
                    BienSoXe = dr["BienSoXe"].ToString(),
                    GiaVe = Convert.ToDecimal(dr["GiaVe"]),
                    XepLoai = dr["XepLoai"].ToString(),
                    SoCho = Convert.ToInt32(dr["SoCho"])
                });
            }
            conn.Close();
            return list;
        }

        public List<string> GetBienSoXeList()
        {
            List<string> list = new List<string>();
            string query = "SELECT BienSoXe FROM DanhSachXe";

            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(dr["BienSoXe"].ToString());
            }
            conn.Close();
            return list;
        }

        public bool InsertLoaiXe(LoaiXeDTO lx)
        {
            string query = "INSERT INTO LoaiXe (BienSoXe, GiaVe, XepLoai, SoCho) VALUES (@BienSoXe, @GiaVe, @XepLoai, @SoCho)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", lx.BienSoXe);
            cmd.Parameters.AddWithValue("@GiaVe", lx.GiaVe);
            cmd.Parameters.AddWithValue("@XepLoai", lx.XepLoai);
            cmd.Parameters.AddWithValue("@SoCho", lx.SoCho);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool UpdateLoaiXe(LoaiXeDTO lx)
        {
            string query = "UPDATE LoaiXe SET GiaVe=@GiaVe, XepLoai=@XepLoai, SoCho=@SoCho WHERE BienSoXe=@BienSoXe";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@GiaVe", lx.GiaVe);
            cmd.Parameters.AddWithValue("@XepLoai", lx.XepLoai);
            cmd.Parameters.AddWithValue("@SoCho", lx.SoCho);
            cmd.Parameters.AddWithValue("@BienSoXe", lx.BienSoXe);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool DeleteLoaiXe(string bienSoXe)
        {
            string query = "DELETE FROM LoaiXe WHERE BienSoXe=@BienSoXe";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", bienSoXe);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
    }
}
