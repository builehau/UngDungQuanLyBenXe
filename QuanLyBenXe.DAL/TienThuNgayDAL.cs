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
    public class TienThuNgayDAL : DBConnect
    {
        public DataTable GetAll()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TienThuNgay", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool Insert(TienThuNgayDTO t)
        {
            string sql = "INSERT INTO TienThuNgay (BienSoXe, NgayHoatDong, TongThu, DuToan, Thue) VALUES (@bsx, @ngay, @thu, @dt, @thue)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@bsx", t.BienSoXe);
            cmd.Parameters.AddWithValue("@ngay", t.NgayHoatDong);
            cmd.Parameters.AddWithValue("@thu", t.TongThu);
            cmd.Parameters.AddWithValue("@dt", t.DuToan);
            cmd.Parameters.AddWithValue("@thue", t.Thue);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Update(TienThuNgayDTO t)
        {
            string sql = "UPDATE TienThuNgay SET TongThu=@thu, DuToan=@dt, Thue=@thue WHERE BienSoXe=@bsx AND NgayHoatDong=@ngay";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@bsx", t.BienSoXe);
            cmd.Parameters.AddWithValue("@ngay", t.NgayHoatDong);
            cmd.Parameters.AddWithValue("@thu", t.TongThu);
            cmd.Parameters.AddWithValue("@dt", t.DuToan);
            cmd.Parameters.AddWithValue("@thue", t.Thue);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public bool Delete(string bsx, DateTime ngay)
        {
            string sql = "DELETE FROM TienThuNgay WHERE BienSoXe=@bsx AND NgayHoatDong=@ngay";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@bsx", bsx);
            cmd.Parameters.AddWithValue("@ngay", ngay);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }

        public DataTable Search(string keyword)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TienThuNgay WHERE BienSoXe LIKE @kw", conn);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
