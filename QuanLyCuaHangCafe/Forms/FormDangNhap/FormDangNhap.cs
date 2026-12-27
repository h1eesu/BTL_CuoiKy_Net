using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangCafe
{
    public partial class FormDangNhap : Form
    {
        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void frmTaikhoan_Load(object sender, EventArgs e)
        {
            // Kết nối được mở theo từng thao tác.
        }
        public bool KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            string stored = DAO.GetFieldValues("SELECT MatKhau FROM dbo.tblTaiKhoan WHERE TenTaiKhoan=@user", DAO.P("@user", tenDangNhap));
            if (string.IsNullOrEmpty(stored)) return false;
            string[] parts = stored.Split(':');
            if (parts.Length != 3) return false;
            using (var derive = new System.Security.Cryptography.Rfc2898DeriveBytes(matKhau, Convert.FromBase64String(parts[1]), int.Parse(parts[0])))
            {
                byte[] expected = Convert.FromBase64String(parts[2]);
                byte[] actual = derive.GetBytes(expected.Length);
                int diff = 0;
                for (int i = 0; i < expected.Length; i++) diff |= expected[i] ^ actual[i];
                return diff == 0;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatkhau.Text;

            if (tenDangNhap == "" || matKhau == "")
            { MessageBox.Show("Bạn phải nhập tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            else
            {
                if (KiemTraDangNhap(tenDangNhap, matKhau))
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    FormMain home = new FormMain(); // thay bằng main form chính nhéS
                    home.ShowDialog();
                    this.Close();
                    // Mở form chính
                    // FormMain main = new FormMain();
                    // main.Show();
                    // this.Hide();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}