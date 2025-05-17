using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    internal class DAO
    {
        public static SqlConnection con = new SqlConnection();
        public string ConnectionString = "Data Source=DESKTOP-E1JA2A9\\SQLEXPRESS;"
            + "Initial Catalog = CuaHangCoffee;"
            + "Integrated Security = True; Encrypt=False";

        public static void Connect()
        {
            try
            {
                if (con != null & con.State == ConnectionState.Closed)

                    con.Open();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void closed()
        {
            try
            {
                if (con != null & con.State == ConnectionState.Open)
                    con.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static DataTable LoadDataToTable(string sql)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
        public static bool CheckKey(string sql)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, DAO.con);
            DataTable table = new DataTable();
            da.Fill(table);
            if (table.Rows.Count > 0)
                return true;
            else
                return false;
        }
        public static void RunSql(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, con); //Khai báo và khởi tạo đối tượng 
            cmd.Connection = DAO.con; //Gán kết nối cho đối tượng SqlCommand
            cmd.CommandText = sql; //Gán câu lệnh SQL cho đối tượng SqlCommand
            try
            {
                cmd.ExecuteNonQuery(); //Thực thi câu lệnh SQL
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            cmd.Dispose(); //Giải phóng bộ nhớ
            cmd = null; //Gán giá trị null cho đối tượng SqlCommand
        }
        public static void RunSqlDel(string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, con); //Khai báo và khởi tạo đối tượng 
            cmd.Connection = DAO.con; //Gán kết nối cho đối tượng SqlCommand
            cmd.CommandText = sql; //Gán câu lệnh SQL cho đối tượng SqlCommand
            try
            {
                cmd.ExecuteNonQuery(); //Thực thi câu lệnh SQL
            }
            catch (System.Exception)
            {
                MessageBox.Show("Dữ liệu đang được dùng, không thể xoá...", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            cmd.Dispose(); //Giải phóng bộ nhớ
            cmd = null; //Gán giá trị null cho đối tượng SqlCommand
        }
    }
}
