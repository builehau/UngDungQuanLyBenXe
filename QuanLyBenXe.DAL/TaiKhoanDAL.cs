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
    public class TaiKhoanDAL : DBConnect
    {
        public TaiKhoanDTO DangNhap(string username, string password)
        {
            string query = "SELECT * FROM TaiKhoan WHERE Username = @user AND Password = @pass";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@user", username);
            cmd.Parameters.AddWithValue("@pass", password);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            TaiKhoanDTO taiKhoan = null;

            if (reader.Read())
            {
                taiKhoan = new TaiKhoanDTO
                {
                    ID = Convert.ToInt32(reader["ID"]),
                    Username = reader["Username"].ToString(),
                    Password = reader["Password"].ToString(),
                    ID_NV = Convert.ToInt32(reader["ID_NV"]),
                    ID_Quyen = Convert.ToInt32(reader["ID_Quyen"])
                };
            }

            reader.Close();
            conn.Close();
            return taiKhoan;
        }

        public string LayChucVu(int id_quyen)
        {
            string chucVu = "";
            string query = "SELECT ChucVu FROM PhanQuyen WHERE ID = @id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id_quyen);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                chucVu = reader["ChucVu"].ToString();
            }
            reader.Close();
            conn.Close();

            return chucVu;
        }
    }
}
