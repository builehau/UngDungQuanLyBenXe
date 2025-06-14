using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.DAL
{
    public class PhanQuyenDAL : DBConnect
    {
        public List<PhanQuyenDTO> GetAllPhanQuyen()
        {
            List<PhanQuyenDTO> list = new List<PhanQuyenDTO>();

            string query = "SELECT * FROM PhanQuyen";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new PhanQuyenDTO
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    MaQuyen = reader["MaQuyen"].ToString(),
                    ChucVu = reader["ChucVu"].ToString(),
                    Quyen = reader["Quyen"].ToString()
                });
            }

            conn.Close();
            return list;
        }

        public PhanQuyenDTO GetPhanQuyenByID(int id)
        {
            PhanQuyenDTO pq = null;
            string query = "SELECT * FROM PhanQuyen WHERE ID = @ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                pq = new PhanQuyenDTO
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    MaQuyen = reader["MaQuyen"].ToString(),
                    ChucVu = reader["ChucVu"].ToString(),
                    Quyen = reader["Quyen"].ToString()
                };
            }
            conn.Close();
            return pq;
        }
    }
}
