
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace QuanLyBenXe.DAL
{

    public class DBConnect
    {
        protected SqlConnection conn;

        public DBConnect()
        {
            string connectionString = "Data Source=builehau;Initial Catalog=AppQuanLyBenXe_DB;Integrated Security=True;";
            conn = new SqlConnection(connectionString);
        }
        protected void OpenConnection()
        {
            if (conn.State == System.Data.ConnectionState.Closed)
                conn.Open();
        }

        protected void CloseConnection()
        {
            if (conn.State == System.Data.ConnectionState.Open)
                conn.Close();
        }
    }


}