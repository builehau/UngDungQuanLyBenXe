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
    public class BenXeDAL : DBConnect
    {
        public List<BenXeDTO> GetAll()
        {
            List<BenXeDTO> list = new List<BenXeDTO>();
            string query = "SELECT * FROM BenXe";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new BenXeDTO
                {
                    ID = (int)rd["ID"],
                    MaBen = rd["MaBen"].ToString(),
                    TenBen = rd["TenBen"].ToString(),
                    QuanLyLoai = rd["QuanLyLoai"].ToString(),
                    MaVung = rd["MaVung"].ToString(),
                    DiaChi = rd["DiaChi"].ToString(),
                    DienThoai = rd["DienThoai"].ToString()
                });
            }
            conn.Close();
            return list;
        }

        public bool Add(BenXeDTO bx)
        {
            string query = "INSERT INTO BenXe (MaBen, TenBen, QuanLyLoai, MaVung, DiaChi, DienThoai) VALUES (@MaBen, @TenBen, @QuanLyLoai, @MaVung, @DiaChi, @DienThoai)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaBen", bx.MaBen);
            cmd.Parameters.AddWithValue("@TenBen", bx.TenBen);
            cmd.Parameters.AddWithValue("@QuanLyLoai", bx.QuanLyLoai);
            cmd.Parameters.AddWithValue("@MaVung", bx.MaVung);
            cmd.Parameters.AddWithValue("@DiaChi", bx.DiaChi);
            cmd.Parameters.AddWithValue("@DienThoai", bx.DienThoai);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Update(BenXeDTO bx)
        {
            string query = "UPDATE BenXe SET TenBen=@TenBen, QuanLyLoai=@QuanLyLoai, MaVung=@MaVung, DiaChi=@DiaChi, DienThoai=@DienThoai WHERE MaBen=@MaBen";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TenBen", bx.TenBen);
            cmd.Parameters.AddWithValue("@QuanLyLoai", bx.QuanLyLoai);
            cmd.Parameters.AddWithValue("@MaVung", bx.MaVung);
            cmd.Parameters.AddWithValue("@DiaChi", bx.DiaChi);
            cmd.Parameters.AddWithValue("@DienThoai", bx.DienThoai);
            cmd.Parameters.AddWithValue("@MaBen", bx.MaBen);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Delete(string maBen)
        {
            string query = "DELETE FROM BenXe WHERE MaBen=@MaBen";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaBen", maBen);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public List<BenXeDTO> Search(string keyword)
        {
            List<BenXeDTO> list = new List<BenXeDTO>();
            string query = "SELECT * FROM BenXe WHERE TenBen LIKE @kw OR MaBen LIKE @kw";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");
            conn.Open();
            SqlDataReader rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new BenXeDTO
                {
                    ID = (int)rd["ID"],
                    MaBen = rd["MaBen"].ToString(),
                    TenBen = rd["TenBen"].ToString(),
                    QuanLyLoai = rd["QuanLyLoai"].ToString(),
                    MaVung = rd["MaVung"].ToString(),
                    DiaChi = rd["DiaChi"].ToString(),
                    DienThoai = rd["DienThoai"].ToString()
                });
            }
            conn.Close();
            return list;
        }


        public bool Trung (BenXeDTO bx)
        {
            conn.Open();
            string sql = "SELECT COUNT(*) FROM BenXe WHERE MaBen = @MaBen AND TenBen = @TenBen AND QuanLyLoai = @QuanLyLoai AND MaVung = @MaVung AND DiaChi = @DiaChi AND DienThoai = @DienThoai";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBen", bx.MaBen);
            cmd.Parameters.AddWithValue("@TenBen", bx.TenBen);
            cmd.Parameters.AddWithValue("@QuanLyLoai", bx.QuanLyLoai);
            cmd.Parameters.AddWithValue("@MaVung", bx.MaVung);
            cmd.Parameters.AddWithValue("@DiaChi", bx.DiaChi);
            cmd.Parameters.AddWithValue("@DienThoai", bx.DienThoai);
            int count = (int)cmd.ExecuteScalar();
            conn.Close();
            return count > 0;
        }

    }
}
