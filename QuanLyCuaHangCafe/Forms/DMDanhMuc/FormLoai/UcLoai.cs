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
            btnLuu.Enabled = false;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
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

            sql = "UPDATE tblLoai SET TenLoai=N'" + txtTenloai.Text.ToString() + "' WHERE MaLoai=N'" + txtMaloai.Text + "'";
            DAO.RunSql(sql);
            Load_DataGridView();
            btnBoqua.Enabled = false;
            btnThem.Enabled = true;
            ResetValues();

        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            string checksql = "SELECT MaLoai FROM tblSanPham WHERE MaLoai=N'" + txtMaloai.Text + "'";
            if (DAO.CheckKey(checksql))
            {
                MessageBox.Show("Không thể xóa loại này vì đã có sản phẩm sử dụng loại này", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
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
                sql = "DELETE tblLoai WHERE MaLoai=N'" + txtMaloai.Text + "'";
                DAO.RunSql(sql);
                Load_DataGridView();
                btnBoqua.Enabled = false;
                btnThem.Enabled = true;
                ResetValues();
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
            txtMaloai.Enabled = true;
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
            btnThem.Enabled = false;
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
            sql = "SELECT MaLoai FROM tblLoai WHERE MaLoai=N'" + txtMaloai.Text.Trim() + "'";
            if (DAO.CheckKey(sql))
            {
                MessageBox.Show("Mã loại này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaloai.Focus();
                return;
            }
            sql = "INSERT INTO tblLoai(MaLoai, TenLoai) VALUES(N'" + txtMaloai.Text + "',N'" + txtTenloai.Text + "')";
            DAO.RunSql(sql);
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
