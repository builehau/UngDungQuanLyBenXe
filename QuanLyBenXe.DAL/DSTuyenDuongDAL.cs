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
    public class DSTuyenDuongDAL : DBConnect
    {
        public List<DSTuyenDuong> GetAllDSTuyenDuong()
        {
            List<DSTuyenDuong> list = new List<DSTuyenDuong>();
            try
            {
                string query = "SELECT * FROM DSTuyenDuong";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DSTuyenDuong td = new DSTuyenDuong
                    {
                        BienSoXe = reader["BienSoXe"].ToString(),
                        MaTuyen = reader["MaTuyen"].ToString(),
                        TenTuyen = reader["TenTuyen"].ToString(),
                        ChieuDai = Convert.ToInt32(reader["ChieuDai"])
                    };
                    list.Add(td);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }
            return list;
        }

        public List<string> GetAllBienSoXe()
        {
            List<string> list = new List<string>();
            try
            {
                string query = "SELECT BienSoXe FROM DanhSachXe";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(reader["BienSoXe"].ToString());
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }
            return list;
        }

        public bool InsertDSTuyenDuong(DSTuyenDuong td)
        {
            try
            {
                string query = "INSERT INTO DSTuyenDuong (BienSoXe, MaTuyen, TenTuyen, ChieuDai) VALUES (@BienSoXe, @MaTuyen, @TenTuyen, @ChieuDai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BienSoXe", td.BienSoXe);
                cmd.Parameters.AddWithValue("@MaTuyen", td.MaTuyen);
                cmd.Parameters.AddWithValue("@TenTuyen", td.TenTuyen);
                cmd.Parameters.AddWithValue("@ChieuDai", td.ChieuDai);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();
                return result > 0;
            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }
        }

        public bool UpdateDSTuyenDuong(DSTuyenDuong td)
        {
            try
            {
                string query = "UPDATE DSTuyenDuong SET MaTuyen=@MaTuyen, TenTuyen=@TenTuyen, ChieuDai=@ChieuDai WHERE BienSoXe=@BienSoXe";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTuyen", td.MaTuyen);
                cmd.Parameters.AddWithValue("@TenTuyen", td.TenTuyen);
                cmd.Parameters.AddWithValue("@ChieuDai", td.ChieuDai);
                cmd.Parameters.AddWithValue("@BienSoXe", td.BienSoXe);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();
                return result > 0;
            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }
        }

        public bool DeleteDSTuyenDuong(string bienSoXe)
        {
            try
            {
                string query = "DELETE FROM DSTuyenDuong WHERE BienSoXe=@BienSoXe";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BienSoXe", bienSoXe);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                conn.Close();
                return result > 0;
            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }
        }

        public List<DSTuyenDuong> SearchDSTuyenDuong(string keyword)
        {
            List<DSTuyenDuong> list = new List<DSTuyenDuong>();
            try
            {
                string query = "SELECT * FROM DSTuyenDuong WHERE BienSoXe LIKE @keyword OR MaTuyen LIKE @keyword OR TenTuyen LIKE @keyword";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    DSTuyenDuong td = new DSTuyenDuong
                    {
                        BienSoXe = reader["BienSoXe"].ToString(),
                        MaTuyen = reader["MaTuyen"].ToString(),
                        TenTuyen = reader["TenTuyen"].ToString(),
                        ChieuDai = Convert.ToInt32(reader["ChieuDai"])
                    };
                    list.Add(td);
                }
                conn.Close();
            }
            catch (Exception ex)
            {
                conn.Close();
                throw ex;
            }
            return list;
        }
    }
}

