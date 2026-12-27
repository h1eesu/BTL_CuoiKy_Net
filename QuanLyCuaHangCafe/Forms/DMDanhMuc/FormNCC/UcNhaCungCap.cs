using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangCafe.Forms.DMDanhMuc.FormNCC
{
    public partial class UcNhaCungCap : UserControl
    {
        public UcNhaCungCap()
        {
            InitializeComponent();
        }
        DataTable tblNhacungcap = new DataTable();
        private void UcNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadDataToGridView();
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = true;
            btnLuu.Enabled = false;
            btnThem.Enabled = true;
            txtMaNCC.Enabled = false;
        }
        private void ButtonState()
        {
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnBoqua.Enabled = false;
            btnLuu.Enabled = false;
            txtMaNCC.Enabled = false;
        }
        private void LoadDataToGridView()
        {
            string sql;
            sql = "SELECT MaNCC, TenNCC, Diachi,SDT FROM tblNhacungcap";
            tblNhacungcap = DAO.LoadDataToTable(sql);
            dtgNCC.DataSource = tblNhacungcap;
            dtgNCC.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgNCC.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgNCC.Columns[0].HeaderText = "Mã nhà cung cấp";
            dtgNCC.Columns[1].HeaderText = "Tên nhà cung cấp";
            dtgNCC.Columns[2].HeaderText = "Địa chỉ";
            dtgNCC.Columns[3].HeaderText = "Điện thoại";
            dtgNCC.Columns[0].Width = 150;
            dtgNCC.Columns[1].Width = 200;
            dtgNCC.Columns[2].Width = 270;
            dtgNCC.Columns[3].Width = 150;
            dtgNCC.AllowUserToAddRows = false;
            dtgNCC.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void dtgNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dtgNCC.Rows.Count == 0)//
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaNCC.Text = dtgNCC.CurrentRow.Cells["MaNCC"].Value.ToString();
            txtTenNCC.Text = dtgNCC.CurrentRow.Cells["TenNCC"].Value.ToString();
            txtDiachi.Text = dtgNCC.CurrentRow.Cells["Diachi"].Value.ToString();
            maskedSDT.Text = dtgNCC.CurrentRow.Cells["SDT"].Value.ToString();
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
            btnThem.Enabled = false;
            btnLuu.Enabled = false;
            txtMaNCC.Enabled = false;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = true;
            btnThem.Enabled = false;
            btnLuu.Enabled = true;
            ResetValues();
            txtMaNCC.Enabled = true;
            txtMaNCC.Focus();
        }
        private void ResetValues()
        {
            txtMaNCC.Text = "";
            txtTenNCC.Text = "";
            txtDiachi.Text = "";
            maskedSDT.Text = "";
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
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
                MessageBox.Show("Bạn phải nhập địa chỉ ! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (maskedSDT.Text == "(   )    -")
            {
                MessageBox.Show("Bạn phải nhập số điện thoại! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedSDT.Focus();
                return;
            }

            sql = "select MaNCC from tblNhacungcap where MaNCC =@v0";

            var params4595 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaNCC.Text) };
            if (DAO.CheckKey(sql, params4595))
            {
                MessageBox.Show("Mã này đã có, bạn phải nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNCC.Focus();
                txtMaNCC.Text = "";
                return;
            }
            string sdt = new string(maskedSDT.Text.Where(char.IsDigit).ToArray());
            sql = "Insert into tblNhacungcap(MaNCC,TenNCC,Diachi,SDT) Values (@v0,@v1,@v2,@v3);";
            var params5059 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaNCC.Text.Trim()), DAO.P("@v1",txtTenNCC.Text.Trim()), DAO.P("@v2",txtDiachi.Text.Trim()), DAO.P("@v3",sdt) };
            DAO.RunSql(sql, params5059);
            LoadDataToGridView();
            ResetValues();
            ButtonState();
            btnLuu.Enabled = false;
            btnBoqua.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            txtMaNCC.Enabled = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql, sdt;
            if (dtgNCC.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn thay đổi thông tin nhà cung cấp không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (txtMaNCC.Text == "")
                {
                    MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (txtTenNCC.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Bạn phải nhập tên nhà cung cấp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenNCC.Focus();
                    return;
                }
                if (txtDiachi.Text.Trim().Length == 0)
                {
                    MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiachi.Focus();
                    return;
                }
                if (maskedSDT.Text == "(   )     -")
                {
                    MessageBox.Show("Bạn phải nhập điện thoại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    maskedSDT.Focus();
                    return;
                }
                sdt = new string(maskedSDT.Text.Where(char.IsDigit).ToArray());
                sql = "Update tblNhacungcap set TenNCC=@v0,Diachi=@v1, SDT=@v2 where MaNCC=@v3";
                var params7222 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtTenNCC.Text.Trim().ToString()), DAO.P("@v1",txtDiachi.Text.Trim().ToString()), DAO.P("@v2",sdt), DAO.P("@v3",txtMaNCC.Text) };
                DAO.RunSql(sql, params7222);
                LoadDataToGridView();
                ResetValues();
            }
            btnXoa.Enabled = false;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnBoqua.Enabled = true;
            btnLuu.Enabled = false;
            txtMaNCC.Enabled = false;
        }
        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnBoqua.Enabled = true;
            btnLuu.Enabled = false;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (dtgNCC.Rows.Count == 0)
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
                sql = "DELETE FROM tblNhacungcap WHERE MaNCC=@v0";
                var params8746 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaNCC.Text) };
                DAO.RunSql(sql, params8746);
                LoadDataToGridView();
                ResetValues();
            }
            btnLuu.Enabled = false;
            btnBoqua.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnThem.Enabled = true;
            txtMaNCC.Enabled = false;
        }
    }
}
