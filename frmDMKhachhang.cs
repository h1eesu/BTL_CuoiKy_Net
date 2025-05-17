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

namespace cuoiky
{
    public partial class frmDMKhachhang : Form
    {
        DataTable tblKhachhang;
        public frmDMKhachhang()
        {
            InitializeComponent();
        }

        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        SqlConnection con;
        string ConnectionString = @"Data Source=WINDOWS-10;" + "Initial Catalog = CuaHangCoffe;" + "Integrated Security = True;";
        SqlCommand cmd;
        SqlDataAdapter adt;
        DataTable dt = new DataTable();

        private void frmDMKhachhang_Load(object sender, EventArgs e)
        {
            DAO.Connect();
            LoadDataGridView();
        }
        private void LoadDataGridView()
        {
            string sql = "Select MaKH, TenKH, DiaChi, SDT from tblKhachhang";
            DataTable dt = new DataTable();
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sql, DAO.con);
            sqlDataAdapter.Fill(dt);
            dataGridViewDMKH.DataSource = dt;
            dataGridViewDMKH.Columns[0].HeaderText = "Mã khách";
            dataGridViewDMKH.Columns[1].HeaderText = "Tên khách";
            dataGridViewDMKH.Columns[2].HeaderText = "Địa chỉ";
            dataGridViewDMKH.Columns[3].HeaderText = "Điện thoại";
            dataGridViewDMKH.Columns[0].Width = 100;
            dataGridViewDMKH.Columns[1].Width = 150;
            dataGridViewDMKH.Columns[2].Width = 150;
            dataGridViewDMKH.Columns[3].Width = 150;
            dataGridViewDMKH.AllowUserToAddRows = false;
            dataGridViewDMKH.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ResetValues();
            txtMaKH.Enabled = true;
            txtMaKH.Focus();
        }

        private void ResetValues()
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
           txtDiachi.Text = "";
            mskDienthoai.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string makh = txtMaKH.Text;
            string tenkh = txtTenKH.Text;
            string diachi = txtDiachi.Text;
            string dienthoai = mskDienthoai.Text;
            string sql;
            if (txtMaKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã khách", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }
            if (txtTenKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên khách", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenKH.Focus();
                return;
            }
            if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDiachi.Focus();
                return;
            }
            if (mskDienthoai.Text == "(  )    -")
            {
                MessageBox.Show("Bạn phải nhập điện thoại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskDienthoai.Focus();
                return;
            }
            //Kiểm tra đã tồn tại mã khách chưa
            string sqlCheck = "select * from tblKhachhang where MaKH=N'" + makh + "'";
            if (!DAO.checkKey(sqlCheck))
            {
                string Sql = "insert into tblKhachhang values " +
                     "(N'" + makh + "', N'" + tenkh + "', N'" + diachi + "', N'" + dienthoai + "'" +
                    ")";
                SqlCommand cmd = new SqlCommand(Sql, DAO.con);
                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); return; }
                LoadDataGridView();
            }
            else { MessageBox.Show("bi trung ma khach hang"); return; }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (dataGridViewDMKH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK,
MessageBoxIcon.Information);
                return;
            }
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo",
MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo",
MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                sql = "DELETE FROM tblKhachhang WHERE MaKH = N'" + txtMaKH.Text + "'";
                DAO.RunSql(sql);
                LoadDataGridView();
                ResetValues();
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql;
            if (dataGridViewDMKH.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK,
MessageBoxIcon.Information);
                return;
            }
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo",
MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên khách", "Thông báo",
MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKH.Focus();
                return;
            }
            if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK,
MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (mskDienthoai.Text == "(   )     -")
            {
                MessageBox.Show("Bạn phải nhập điện thoại", "Thông báo",
MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskDienthoai.Focus();
                return;
            }
            sql = "UPDATE tblKhach SET  Tenkhach=N'" + txtTenKH.Text.Trim().ToString()
                  + "',Diachi=N'" + txtDiachi.Text.Trim().ToString() + "',Dienthoai='" +
                mskDienthoai.Text.ToString() + "' WHERE Makhach=N'" + txtMaKH.Text + "'";
            DAO.RunSql(sql);
            LoadDataGridView();
            ResetValues();
          
        }

        private void dataGridViewDMKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo",
MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }
            if (dataGridViewDMKH.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK,
MessageBoxIcon.Information);
                return;
            }
           txtMaKH.Text = dataGridViewDMKH.CurrentRow.Cells["Makhach"].Value.ToString();
            txtTenKH.Text = dataGridViewDMKH.CurrentRow.Cells["Tenkhach"].Value.ToString();
            txtDiachi.Text = dataGridViewDMKH.CurrentRow.Cells["Diachi"].Value.ToString();
            mskDienthoai.Text = dataGridViewDMKH.CurrentRow.Cells["Dienthoai"].Value.ToString();
            btnSua.Enabled = true;
            btnXoa.Enabled = true;

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private Boolean CheckOK()
        {
            if (txtMaKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Ban phai nhap ma khach hang");
                txtMaKH.Focus();
                return false;
            }
            if (txtTenKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Ban phai nhap ten khach hang");
                txtTenKH.Focus();
                return false;
            }
            return true;
        }
    }
    }

