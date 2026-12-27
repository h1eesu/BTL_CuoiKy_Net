using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangCafe.Forms.DMDanhMuc.FormCongDung
{
    public partial class UcCongDung : UserControl
    {
        public UcCongDung()
        {
            InitializeComponent();
        }

        DataTable tblCongDung;
        private void UcCongDung_Load(object sender, EventArgs e)
        {
            btnLuu.Enabled = false;
            btnBoqua.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            Load_DataGridView();
            ResetValues();
        }
        private void Load_DataGridView()
        {
            string sql = "select * from tblCongDung";
            tblCongDung = DAO.LoadDataToTable(sql);
            dtgCongDung.DataSource = tblCongDung;
            dtgCongDung.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgCongDung.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgCongDung.Columns[0].HeaderText = "Mã công dụng";
            dtgCongDung.Columns[1].HeaderText = "Tên công dụng";
            dtgCongDung.AllowUserToAddRows = false;
            dtgCongDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgCongDung.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void ResetValues()
        {
            txtMacongdung.Text = "";
            txtTencongdung.Text = "";
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = true;
            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            txtMacongdung.Enabled = true;
            txtMacongdung.Focus();
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            txtMacongdung.Show();
            string sql;
            if (tblCongDung.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMacongdung.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTencongdung.Text == "")
            {
                MessageBox.Show("Hãy nhập tên công dụng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTencongdung.Focus();
            }
            sql = "UPDATE tblCongDung SET TenCongDung=@v0 WHERE MaCongdung=@v1";
            var params2767 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtTencongdung.Text.ToString()), DAO.P("@v1",txtMacongdung.Text) };
            DAO.RunSql(sql, params2767);
            Load_DataGridView();
            btnBoqua.Enabled = false;
            btnThem.Enabled = true;
            ResetValues();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (tblCongDung.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMacongdung.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa công dụng này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sql = "DELETE FROM tblCongDung WHERE MaCongDung=@v0";
                var params3790 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMacongdung.Text) };
                DAO.RunSql(sql, params3790);
                Load_DataGridView();
                ResetValues();
                btnBoqua.Enabled = true;
                btnThem.Enabled = true;
                btnLuu.Enabled = false;
                btnXoa.Enabled = false;
                btnSua.Enabled = false;
            }
        }
        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnXoa.Enabled = false;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnBoqua.Enabled = false;
            btnLuu.Enabled = false;
            txtMacongdung.Enabled = true;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtMacongdung.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã công dụng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMacongdung.Focus();
                return;
            }
            if (txtTencongdung.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên công dụng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTencongdung.Focus();
                return;
            }
            sql = "SELECT MaCongDung FROM tblCongDung WHERE MaCongDung=@v0";
            var params5190 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMacongdung.Text.Trim()) };
            if (DAO.CheckKey(sql, params5190))
            {
                MessageBox.Show("Mã công dụng này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMacongdung.Focus();
                return;
            }
            sql = "INSERT INTO tblCongDung(MaCongDung, TenCongDung) VALUES(@v0,@v1)";
            var params5571 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMacongdung.Text), DAO.P("@v1",txtTencongdung.Text) };
            DAO.RunSql(sql, params5571);
            MessageBox.Show("Lưu thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Load_DataGridView();
            ResetValues();
            btnXoa.Enabled = false;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnBoqua.Enabled = true;
            btnLuu.Enabled = false;
            txtMacongdung.Enabled = false;
        }
        private void dtgCongDung_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Bạn đang ở chế độ thêm mới, không thể chọn bản ghi", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (tblCongDung.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMacongdung.Text = dtgCongDung.CurrentRow.Cells["MaCongDung"].Value.ToString();
            txtTencongdung.Text = dtgCongDung.CurrentRow.Cells["TenCongDung"].Value.ToString();
            txtMacongdung.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
        }
    }
}

