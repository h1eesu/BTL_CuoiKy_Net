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
            if (dtgNCC.Rows.Count == 0)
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

            sql = "select MaNCC from tblNhacungcap where MaNCC =N'" + txtMaNCC.Text + "'";
            if (DAO.CheckKey(sql))
            {
                MessageBox.Show("Mã này đã có, bạn phải nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNCC.Focus();
                txtMaNCC.Text = "";
                return;
            }
            string sdt = new string(maskedSDT.Text.Where(char.IsDigit).ToArray());
            if (sdt.Length < 10)
            {
                MessageBox.Show("Số điện thoại phải có 10 chữ số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedSDT.Focus();
                return;
            }    
            sql = "Insert into tblNhacungcap(MaNCC,TenNCC,Diachi,SDT) Values (N'" + txtMaNCC.Text.Trim() + "',N'" + txtTenNCC.Text.Trim() + "',N'" + txtDiachi.Text.Trim() + "','" + sdt + "');";
            DAO.RunSql(sql);
            LoadDataToGridView();
            ResetValues();
            btnLuu.Enabled = false;
            btnBoqua.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnThem.Enabled = true;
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
                if (sdt.Length < 10)
                {
                    MessageBox.Show("Số điện thoại phải có 10 chữ số", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    maskedSDT.Focus();
                    return;
                }
                sql = "Update tblNhacungcap set TenNCC=N'" + txtTenNCC.Text.Trim().ToString() + "',Diachi=N'" + txtDiachi.Text.Trim().ToString() + "', SDT='" + sdt + "' where MaNCC=N'" + txtMaNCC.Text + "'";
                DAO.RunSql(sql);
                LoadDataToGridView();
                ResetValues();
            }
            btnXoa.Enabled = false;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnBoqua.Enabled = true;
            btnLuu.Enabled = false;
            btnTimKiem.Enabled = true;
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
            string checksql = "SELECT MaNCC FROM tblHoaDonNhap WHERE MaNCC = N'" + txtMaNCC.Text + "'";
            if (DAO.CheckKey(checksql))
            {
                MessageBox.Show("Nhà cung cấp này đang có dữ liệu, bạn không thể xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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
                sql = "DELETE tblNhacungcap WHERE MaNCC=N'" + txtMaNCC.Text + "'";
                DAO.RunSql(sql);
                LoadDataToGridView();
                ResetValues();
            }
            btnLuu.Enabled = false;
            btnBoqua.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnThem.Enabled = true;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sdt = new string(maskedSDT.Text.Where(char.IsDigit).ToArray());
            if (string.IsNullOrEmpty(txtMaNCC.Text) && string.IsNullOrEmpty(txtTenNCC.Text) && string.IsNullOrEmpty(txtDiachi.Text) && string.IsNullOrEmpty(sdt))
            {
                MessageBox.Show("Bạn phải nhập ít nhất một thông tin để tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string sql = "SELECT MaNCC, TenNCC, Diachi, SDT FROM tblNhacungcap WHERE 1=1";
            if (!string.IsNullOrEmpty(txtMaNCC.Text))
            {
                sql += " AND MaNCC LIKE N'%" + txtMaNCC.Text.Trim() + "%'";
            }
            if (!string.IsNullOrEmpty(txtTenNCC.Text))
            {
                sql += " AND TenNCC LIKE N'%" + txtTenNCC.Text.Trim() + "%'";
            }
            if (!string.IsNullOrEmpty(txtDiachi.Text))
            {
                sql += " AND Diachi LIKE N'%" + txtDiachi.Text.Trim() + "%'";
            }
            if (!string.IsNullOrEmpty(sdt))
            {
                sql += " AND SDT LIKE '%" + sdt + "%'";
            }
            tblNhacungcap = DAO.LoadDataToTable(sql);
            if (tblNhacungcap.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy nhà cung cấp nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            dtgNCC.DataSource = tblNhacungcap;
            btnBoqua.Enabled = true;
            btnLuu.Enabled = false;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnThem.Enabled = true;
        }
    }
}
