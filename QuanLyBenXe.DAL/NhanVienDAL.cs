using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyBenXe.DTO;
using System.Data.SqlClient;

namespace QuanLyBenXe.DAL
{
    public class NhanVienDAL : DBConnect
    {
        public List<NhanVienDTO> GetAllNhanVien()
        {
            List<NhanVienDTO> list = new List<NhanVienDTO>();
            string query = "SELECT * FROM NhanVien";

            SqlCommand cmd = new SqlCommand(query, conn);
            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    NhanVienDTO nv = new NhanVienDTO
                    {
                        ID = (int)reader["ID"],
                        MaNV = reader["MaNV"].ToString(),
                        TenNV = reader["TenNV"].ToString(),
                        MaQuyen = (int)reader["MaQuyen"],
                        Sdt = reader["Sdt"].ToString(),
                        Email = reader["Email"].ToString()
                    };
                    list.Add(nv);
                }
                reader.Close();
            }
            finally
            {
                conn.Close();
            }
            return list;
        }

        public NhanVienDTO GetNhanVienByMaNV(string maNV)
        {
            NhanVienDTO nv = null;
            string query = "SELECT * FROM NhanVien WHERE MaNV = @maNV";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@maNV", maNV);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    nv = new NhanVienDTO
                    {
                        ID = (int)reader["ID"],
                        MaNV = reader["MaNV"].ToString(),
                        TenNV = reader["TenNV"].ToString(),
                        MaQuyen = (int)reader["MaQuyen"],
                        Sdt = reader["Sdt"].ToString(),
                        Email = reader["Email"].ToString()
                    };
                }
                reader.Close();
            }
            finally
            {
                conn.Close();
            }
            return nv;
        }

        public bool ThemNhanVien(NhanVienDTO nv)
        {
            string query = "INSERT INTO NhanVien (MaNV, TenNV, Sdt, Email, MaQuyen) VALUES (@MaNV, @TenNV, @Sdt, @Email, @MaQuyen)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
            cmd.Parameters.AddWithValue("@Sdt", nv.Sdt);
            cmd.Parameters.AddWithValue("@Email", nv.Email);
            cmd.Parameters.AddWithValue("@MaQuyen", nv.MaQuyen);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();

            return result > 0;
        }

        public bool SuaNhanVien(NhanVienDTO nv)
        {
            string query = "UPDATE NhanVien SET MaNV=@MaNV, TenNV=@TenNV, Sdt=@Sdt, Email=@Email, MaQuyen=@MaQuyen WHERE ID=@ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@TenNV", nv.TenNV);
            cmd.Parameters.AddWithValue("@Sdt", nv.Sdt);
            cmd.Parameters.AddWithValue("@Email", nv.Email);
            cmd.Parameters.AddWithValue("@MaQuyen", nv.MaQuyen);
            cmd.Parameters.AddWithValue("@ID", nv.ID);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();

            return result > 0;
        }

        public bool XoaNhanVien(int id)
        {
            string query = "DELETE FROM NhanVien WHERE ID=@ID";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ID", id);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();

            return result > 0;
        }

        public List<NhanVienDTO> TimKiemNhanVien(string keyword)
        {
            List<NhanVienDTO> list = new List<NhanVienDTO>();
            string query = "SELECT * FROM NhanVien WHERE TenNV LIKE @Keyword OR MaNV LIKE @Keyword";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

            conn.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new NhanVienDTO
                {
                    ID = (int)dr["ID"],
                    MaNV = dr["MaNV"].ToString(),
                    TenNV = dr["TenNV"].ToString(),
                    Sdt = dr["Sdt"].ToString(),
                    Email = dr["Email"].ToString(),
                    MaQuyen = (int)dr["MaQuyen"]
                });
            }
            conn.Close();

            return list;
        }
    }
}
