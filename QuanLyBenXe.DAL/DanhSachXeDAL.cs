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
    public class DanhSachXeDAL : DBConnect
    {
        public DataTable GetAll()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM DanhSachXe", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool Insert(DanhSachXeDTO xe)
        {
            string query = "INSERT INTO DanhSachXe (BienSoXe, MaBen, TenTuyen, SoCa) VALUES (@BienSoXe, @MaBen, @TenTuyen, @SoCa)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@BienSoXe", xe.BienSoXe);
            cmd.Parameters.AddWithValue("@MaBen", xe.MaBen);
            cmd.Parameters.AddWithValue("@TenTuyen", xe.TenTuyen);
            cmd.Parameters.AddWithValue("@SoCa", xe.SoCa);

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Update(DanhSachXeDTO xe)
        {
            string query = "UPDATE DanhSachXe SET MaBen=@MaBen, TenTuyen=@TenTuyen, SoCa=@SoCa WHERE BienSoXe=@BienSoXe";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaBen", xe.MaBen);
            cmd.Parameters.AddWithValue("@TenTuyen", xe.TenTuyen);
            cmd.Parameters.AddWithValue("@SoCa", xe.SoCa);
            cmd.Parameters.AddWithValue("@BienSoXe", xe.BienSoXe);

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Delete(string bienSoXe)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM DanhSachXe WHERE BienSoXe=@BienSoXe", conn);
            cmd.Parameters.AddWithValue("@BienSoXe", bienSoXe);

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public DataTable Search(string keyword)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM DanhSachXe WHERE BienSoXe LIKE @kw OR TenTuyen LIKE @kw", conn);
            da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetMaBenList()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaBen FROM BenXe", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}