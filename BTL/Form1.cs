using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    public partial class frmNhaCC : Form
    {
        DataTable tblNhacungcap; // Add this field to define tblNhacungcap

        private void frmNhaCC_Load(object sender, EventArgs e)
        {
            txtMaNCC.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            Load_DataGridView();
            resetvalues();
        }
        private void Load_DataGridView()
        {
            string sql;
            sql = "SELECT * FROM tblNhacungcap";
            DAO.Connect();
            tblNhacungcap = DAO.LoadDataToTable(sql); // Assign the result to tblNhacungcap
            dataGridViewNCC.DataSource = tblNhacungcap; // Use tblNhacungcap as the data source
            dataGridViewNCC.Columns[0].HeaderText = "Mã nhà cung cấp";
            dataGridViewNCC.Columns[1].HeaderText = "Tên nhà cung cấp";
            dataGridViewNCC.Columns[2].HeaderText = "Địa chỉ";
            dataGridViewNCC.Columns[3].HeaderText = "Điện thoại";
            dataGridViewNCC.Columns[0].Width = 100;
            dataGridViewNCC.Columns[1].Width = 300;
            dataGridViewNCC.Columns[2].Width = 100;
            dataGridViewNCC.Columns[3].Width = 100;
            dataGridViewNCC.AllowUserToAddRows = false;
            dataGridViewNCC.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void resetvalues()
        {
            txtMaNCC.Text = "";
            txtTenNCC.Text = "";
            txtDiachi.Text = "";
            mskDienthoai.Text = "";
        }

        private void dataGridViewNCC_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNCC.Focus();
                return;
            }
            if (tblNhacungcap.Rows.Count == 0)//
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaNCC.Text = dataGridViewNCC.CurrentRow.Cells["mancc"].Value.ToString();//
            txtTenNCC.Text = dataGridViewNCC.CurrentRow.Cells["tenncc"].Value.ToString();
            txtDiachi.Text = dataGridViewNCC.CurrentRow.Cells["diachi"].Value.ToString();
            mskDienthoai.Text = dataGridViewNCC.CurrentRow.Cells["sdt"].Value.ToString();

            txtMaNCC.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            resetvalues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = true;
            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            txtMaNCC.Enabled = true;
            txtMaNCC.Focus();
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            resetvalues();
            btnBoqua.Enabled = false;
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            txtMaNCC.Enabled = false;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaNCC.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã nhà cung cấp! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNCC.Focus();
                return;
            }
            if (txtTenNCC.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên Nhà cung cấp! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
                return;
            }
            if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập Địa chỉ Nhà cung cấp! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (mskDienthoai.Text == "(   )    -")
            {
                MessageBox.Show("Bạn phải nhập SĐT Nhà cung cấp! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskDienthoai.Focus();
                return;
            }
            string sql;
            sql = "select mancc from tblnhacungcap where mancc =N'" + txtMaNCC.Text + "'";
            if (DAO.CheckKey(sql))
            {
                MessageBox.Show("Mã này đã có, bạn phải nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNCC.Focus();
                txtMaNCC.Text = "";
                return;
            }
            sql = "insert into tblnhacungcap(mancc,tenncc,diachi,sdt) Values (N'" + txtMaNCC.Text.Trim() + "',N'" + txtTenNCC.Text.Trim() + "',N'" + txtDiachi.Text.Trim() + "','" + mskDienthoai.Text + "');";
            DAO.RunSql(sql);
            Load_DataGridView();
            resetvalues();
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnBoqua.Enabled = false;
            btnLuu.Enabled = false;
            txtMaNCC.Enabled = false;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (tblNhacungcap.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaNCC.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                sql = "DELETE tblnhacungcap WHERE mancc=N'" + txtMaNCC.Text + "'";
                DAO.RunSqlDel(sql);
                Load_DataGridView();
                resetvalues();
                btnBoqua.Enabled = false;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql;
            if (tblNhacungcap.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaNCC.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenNCC.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên Nhà cung cấp! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
                return;
            }
            if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập Địa chỉ Nhà cung cấp! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (mskDienthoai.Text == "(   )    -")
            {
                MessageBox.Show("Bạn phải nhập SĐT Nhà cung cấp! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskDienthoai.Focus();
                return;
            }
            sql = "update tblnhacungcap set tenncc=N'" + txtTenNCC.Text.Trim().ToString() + "',diachi=N'" + txtDiachi.Text.Trim().ToString() + "', sdt='" + mskDienthoai.Text.ToString() + "' where mancc=N'" + txtMaNCC.Text + "'";
            DAO.RunSql(sql);
            Load_DataGridView();
            resetvalues();
            btnBoqua.Enabled = false;
        }

    }
}


