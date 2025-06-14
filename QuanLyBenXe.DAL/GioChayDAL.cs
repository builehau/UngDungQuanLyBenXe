using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using QuanLyBenXe.DTO;

namespace QuanLyBenXe.DAL
{
    public class GioChayDAL : DBConnect
    {
        public List<GioChayDTO> GetAll()
        {
            List<GioChayDTO> list = new List<GioChayDTO>();
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM GioChay", conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new GioChayDTO
                {
                    ID = reader.GetInt32(0),
                    BienSoXe = reader.GetString(1),
                    TGKhoiHanh = reader.GetDateTime(2),
                    TGKetThuc = reader.GetDateTime(3),
                    TGCapNhat = reader.GetDateTime(4)
                });
            }
            conn.Close();
            return list;
        }

        public bool Insert(GioChayDTO gc)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO GioChay (BienSoXe, TGKhoiHanh, TGKetThuc, TGCapNhat) VALUES (@BienSoXe, @TGKH, @TGKT, @TGCN)", conn);
            cmd.Parameters.AddWithValue("@BienSoXe", gc.BienSoXe);
            cmd.Parameters.AddWithValue("@TGKH", gc.TGKhoiHanh);
            cmd.Parameters.AddWithValue("@TGKT", gc.TGKetThuc);
            cmd.Parameters.AddWithValue("@TGCN", gc.TGCapNhat);
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Update(GioChayDTO gc)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("UPDATE GioChay SET BienSoXe=@BienSoXe, TGKhoiHanh=@TGKH, TGKetThuc=@TGKT, TGCapNhat=@TGCN WHERE ID=@ID", conn);
            cmd.Parameters.AddWithValue("@BienSoXe", gc.BienSoXe);
            cmd.Parameters.AddWithValue("@TGKH", gc.TGKhoiHanh);
            cmd.Parameters.AddWithValue("@TGKT", gc.TGKetThuc);
            cmd.Parameters.AddWithValue("@TGCN", gc.TGCapNhat);
            cmd.Parameters.AddWithValue("@ID", gc.ID);
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Delete(int id)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM GioChay WHERE ID=@ID", conn);
            cmd.Parameters.AddWithValue("@ID", id);
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }
    }
}

