using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using QuanLyCuaHangCafe.Forms.UcUtils;

namespace QuanLyCuaHangCafe
{
    internal class DAO
    {
        public static string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=CuaHangCoffe;Integrated Security=True;Encrypt=False";
        public static SqlConnection con = new SqlConnection();
        public static void Connect()
        {
            try
            {
                con.ConnectionString = connectionString;
                if (con.State == System.Data.ConnectionState.Closed)
                {
                    con.ConnectionString = connectionString;
                    con.Open();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại: " + ex.Message);
            }
        }
        public static void Disconnect()
        {
            try
            {
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ngắt kết nối thất bại: " + ex.Message);
            }
        }
        public static DataTable LoadDataToTable(string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
        public static void LoadPanel(UserControl uc, Panel panel)
        {
            panel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel.Controls.Add(uc);
            
        }
        public static void LoadDataToComboBox(ComboBox cmb, string sql)
        {
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                cmb.Items.Add(reader[0].ToString());
            }
            reader.Close();
        }
        public static void checkMaskedDate(MaskedTextBox mtb)
        {
            bool isValid = DateTime.TryParseExact(mtb.Text, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dt);
            if(!isValid )
            {
                MessageBox.Show("Ngày không hợp lệ");
                mtb.Focus();
            }    
        }
    }
}
