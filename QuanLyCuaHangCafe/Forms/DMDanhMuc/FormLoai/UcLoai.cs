using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangCafe.Forms.DMDanhMuc.FormLoai
{
    public partial class UcLoai : UserControl
    {
        public UcLoai()
        {
            InitializeComponent();
        }

        DataTable tblLoai;

        private void UcLoai_Load(object sender, EventArgs e)
        {
            Load_DataGridView();
            ResetValues();
        }
        private void Load_DataGridView()
        {
            string sql = "select * from tblLoai";
            tblLoai = DAO.LoadDataToTable(sql);
            dtgLoai.DataSource = tblLoai;
            dtgLoai.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgLoai.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgLoai.Columns[0].HeaderText = "Mã loại";
            dtgLoai.Columns[1].HeaderText = "Tên loại";
            dtgLoai.AllowUserToAddRows = false;
            dtgLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgLoai.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void ResetValues()
        {
            txtMaloai.Text = "";
            txtTenloai.Text = "";
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = true;
            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            txtMaloai.Enabled = true;
            txtMaloai.Focus();
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            txtMaloai.Show();
            string sql;
            if (tblLoai.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaloai.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenloai.Text == "")
            {
                MessageBox.Show("Hãy nhập tên thể loại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenloai.Focus();
            }

            sql = "UPDATE tblLoai SET TenLoai=@v0 WHERE MaLoai=@v1";

            var params2511 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtTenloai.Text.ToString()), DAO.P("@v1",txtMaloai.Text) };
            DAO.RunSql(sql, params2511);
            Load_DataGridView();
            btnBoqua.Enabled = false;
            btnThem.Enabled = true;
            ResetValues();

        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (tblLoai.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaloai.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                sql = "DELETE FROM tblLoai WHERE MaLoai=@v0";
                var params3491 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaloai.Text) };
                DAO.RunSql(sql, params3491);
                Load_DataGridView();
                btnBoqua.Enabled = false;
                btnThem.Enabled = true;
                ResetValues();
            }
        }
        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnBoqua.Enabled = false;
            btnLuu.Enabled = false;
            txtMaloai.Enabled = false;
        }
        private void dtgLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Bạn đang ở chế độ thêm mới, không thể chọn bản ghi", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaloai.Focus();
                return;
            }
            if (tblLoai.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaloai.Text = dtgLoai.CurrentRow.Cells["MaLoai"].Value.ToString();
            txtTenloai.Text = dtgLoai.CurrentRow.Cells["TenLoai"].Value.ToString();
            txtMaloai.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtMaloai.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã loại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaloai.Focus();
                return;
            }
            if (txtTenloai.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên loại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTenloai.Focus();
                return;
            }
            sql = "SELECT MaLoai FROM tblLoai WHERE MaLoai=@v0";
            var params5632 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaloai.Text.Trim()) };
            if (DAO.CheckKey(sql, params5632))
            {
                MessageBox.Show("Mã loại này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaloai.Focus();
                return;
            }
            sql = "INSERT INTO tblLoai(MaLoai, TenLoai) VALUES(@v0,@v1)";
            var params5988 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaloai.Text), DAO.P("@v1",txtTenloai.Text) };
            DAO.RunSql(sql, params5988);
            MessageBox.Show("Lưu thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Load_DataGridView();
            ResetValues();
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnBoqua.Enabled = false;
            btnLuu.Enabled = false;
            txtMaloai.Enabled = false;
        }
    }
}
