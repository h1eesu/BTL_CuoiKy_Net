using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuanLyCuaHangCafe
{
    public partial class FormBanHang : Form
    {
        public FormBanHang()
        {
            InitializeComponent();
        }
        private void FormBanHang_Load(object sender, EventArgs e)
        {
            DAO.Connect();
            maskedNgayBD.Enabled = false;
            maskedNgayKT.Enabled = false;
            LoadDataToComboBox(cbbTenNV, "TenNV", "tblNhanVien");
            LoadDataToComboBox(cbbTenKH, "MaKH", "tblKhachHang");
            LoadDataToComboBox(cbbTenSP, "TenSP", "tblSanPham");
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadDataToComboBox(ComboBox comboBox, string columnname, string tablename)
        {
            string sql = $"SELECT {columnname} FROM {tablename}";
            SqlCommand cmd = new SqlCommand(sql, DAO.con);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string column_name = reader[columnname].ToString();
                    cbbTenNV.Items.Add(column_name);
                }
            }
        }
        private int checkcbbThoiGian()
        {
            if(cbbThoigian.Text.Trim() == "Hôm nay")
            {
                return 1;
            }
            else if (cbbThoigian.Text.Trim() == "Tháng này")
            {
                return 2;
            }
            else if (cbbThoigian.Text.Trim() == "Năm nay")
            {
                return 3;
            }
            else
            {
                return 0;
            }
        }

    }
}
