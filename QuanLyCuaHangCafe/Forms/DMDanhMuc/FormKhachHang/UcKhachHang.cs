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

namespace QuanLyCuaHangCafe.Forms.DMDanhMuc.FormKhachHang
{
    public partial class UcKhachHang : UserControl
    {
        public UcKhachHang()
        {
            InitializeComponent();
        }
        private void UcKhachHang_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            ResetValues();
        }
        DataTable tblKhachHang = new DataTable();
        private void LoadDataGridView()
        {
            string sql = "Select MaKH, TenKH, DiaChi, SDT from tblKhachhang";
            tblKhachHang = DAO.LoadDataToTable(sql);
            dtgKhachHang.DataSource = tblKhachHang;
            dtgKhachHang.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgKhachHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgKhachHang.Columns[0].HeaderText = "Mã khách";
            dtgKhachHang.Columns[1].HeaderText = "Tên khách";
            dtgKhachHang.Columns[2].HeaderText = "Địa chỉ";
            dtgKhachHang.Columns[3].HeaderText = "Điện thoại";
            dtgKhachHang.Columns[0].Width = 150;
            dtgKhachHang.Columns[1].Width = 200;
            dtgKhachHang.Columns[2].Width = 270;
            dtgKhachHang.Columns[3].Width = 150;
            dtgKhachHang.AllowUserToAddRows = false;
            dtgKhachHang.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void ResetValues()
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            txtDiachi.Text = "";
            mskDienthoai.Text = "";
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ResetValues();
            txtMaKH.Enabled = true;
            btnTimKiem.Enabled = false;
            txtMaKH.Focus();
            btnBoqua.Enabled = true;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string makh = txtMaKH.Text;
            string tenkh = txtTenKH.Text;
            string diachi = txtDiachi.Text;
            string soDienThoai = new string(mskDienthoai.Text.Where(char.IsDigit).ToArray());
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
            if (mskDienthoai.Text == "(   )    -")
            {
                MessageBox.Show("Bạn phải nhập số điện thoại! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskDienthoai.Focus();
                return;
            }
            //Kiểm tra đã tồn tại mã khách chưa
            string sqlCheck = "select * from tblKhachhang where MaKH=@v0";
            var params3707 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",makh) };
            if (!DAO.CheckKey(sqlCheck, params3707))
            {
                string Sql = "insert into tblKhachhang values (@v0, @v1, @v2, @v3)";
                var params3849 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",makh), DAO.P("@v1",tenkh), DAO.P("@v2",diachi), DAO.P("@v3",soDienThoai) };
                DAO.RunSql(Sql, params3849);
                LoadDataGridView();
            }
            else { MessageBox.Show("Bị trùng mã khách hàng"); return; }
            ResetValues();
            btnLuu.Enabled = false;
            btnThem.Enabled = true;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnBoqua.Enabled = true;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (dtgKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                sql = "DELETE FROM tblKhachhang WHERE MaKH = @v0";
                var params5099 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaKH.Text) };
                DAO.RunSql(sql, params5099);
                LoadDataGridView();
                ResetValues();
            }
            btnBoqua.Enabled = true;
            btnXoa.Enabled = false;
            btnLuu.Enabled=false;
            btnSua.Enabled = false;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql;
            if (dtgKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaKH.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenKH.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên khách", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKH.Focus();
                return;
            }
            if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (mskDienthoai.Text == "(   )    -")
            {
                MessageBox.Show("Bạn phải nhập số điện thoại! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskDienthoai.Focus();
                return;
            }
            string SDT = new string(mskDienthoai.Text.Where(char.IsDigit).ToArray());
            sql = "UPDATE tblKhachhang SET  TenKH=@v0,Diachi=@v1,SDT=@v2 WHERE MaKH=@v3";
            var params6840 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtTenKH.Text.Trim().ToString()), DAO.P("@v1",txtDiachi.Text.Trim().ToString()), DAO.P("@v2",SDT), DAO.P("@v3",txtMaKH.Text) };
            DAO.RunSql(sql, params6840);
            
            LoadDataGridView();
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = true;
            btnThem.Enabled = true;
        }
        private void dtgKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaKH.Focus();
                return;
            }
            if (dtgKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaKH.Text = dtgKhachHang.CurrentRow.Cells["MaKH"].Value.ToString();
            txtTenKH.Text = dtgKhachHang.CurrentRow.Cells["TenKH"].Value.ToString();
            txtDiachi.Text = dtgKhachHang.CurrentRow.Cells["DiaChi"].Value.ToString();
            mskDienthoai.Text = dtgKhachHang.CurrentRow.Cells["SDT"].Value.ToString();
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string SDT = new string(mskDienthoai.Text.Where(char.IsDigit).ToArray());
            //
            // Kiểm tra tất cả trường đều rỗng
            if (string.IsNullOrWhiteSpace(txtMaKH.Text)
                && string.IsNullOrWhiteSpace(txtTenKH.Text)
                && string.IsNullOrWhiteSpace(txtDiachi.Text)
                && string.IsNullOrWhiteSpace(SDT))
            {
                MessageBox.Show("Hãy nhập ít nhất một điều kiện tìm kiếm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //

            if (string.IsNullOrWhiteSpace(txtMaKH.Text) && string.IsNullOrWhiteSpace(txtTenKH.Text) && string.IsNullOrWhiteSpace(txtDiachi.Text) && string.IsNullOrWhiteSpace(mskDienthoai.Text))
            {
                MessageBox.Show("Hãy nhập ít nhất một điều kiện tìm kiếm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            tblKhachHang = DAO.LoadDataToTable(@"SELECT MaKH,TenKH,DiaChi,SDT FROM dbo.tblKhachhang
                WHERE MaKH LIKE @id AND TenKH LIKE @name AND DiaChi LIKE @address AND SDT LIKE @phone",
                DAO.P("@id","%"+txtMaKH.Text.Trim()+"%"),DAO.P("@name","%"+txtTenKH.Text.Trim()+"%"),
                DAO.P("@address","%"+txtDiachi.Text.Trim()+"%"),DAO.P("@phone","%"+SDT.Trim()+"%"));
            if (tblKhachHang.Rows.Count == 0)
            {
                MessageBox.Show("Không có bản ghi thỏa mãn điều kiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtgKhachHang.DataSource = null;
            }
            else
            {
                dtgKhachHang.DataSource = tblKhachHang;
            }
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
            btnLuu.Enabled = false;
        }

        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnThem.Enabled = true;
            btnTimKiem.Enabled = true;
        }
    }
}
