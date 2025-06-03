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

namespace QuanLyCuaHangCafe.Forms.DMDanhMuc.FormNhanVien
{
    public partial class UcNhanVien : UserControl
    {
        public UcNhanVien()
        {
            InitializeComponent();
        }
        private void UcNhanVien_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
            DAO.FillCombo("SELECT MaQue, TenQue FROM tblQue", cmbQue, "MaQue", "TenQue");
            ResetValues();
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
        }
        private void LoadQue()
        {
            string sql = "SELECT MaQue, TenQue FROM tblQue";
            DataTable dtQue = DAO.LoadDataToTable(sql);
            cmbQue.DataSource = dtQue;
            cmbQue.DisplayMember = "TenQue";
            cmbQue.ValueMember = "MaQue";
            cmbQue.SelectedIndex = -1;
        }
        private void LoadDataGridView()
        {
            string sql = @"SELECT nv.MaNV, nv.TenNV, nv.NgaySinh, nv.GioiTinh, nv.SDT, 
                      q.MaQue, nv.DiaChi 
               FROM tblNhanvien nv
               JOIN tblQue q ON nv.MaQue = q.MaQue";
            DataTable dt = DAO.LoadDataToTable(sql);
            dtgNhanVien.DataSource = dt;
            dtgNhanVien.RowHeadersWidth = 20;
            dtgNhanVien.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dtgNhanVien.Columns[0].HeaderText = "MaNV";
            dtgNhanVien.Columns[1].HeaderText = "TenNV";
            dtgNhanVien.Columns[2].HeaderText = "NgaySinh";
            dtgNhanVien.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dtgNhanVien.Columns[3].HeaderText = "GioiTinh";
            dtgNhanVien.Columns[4].HeaderText = "SDT";
            dtgNhanVien.Columns[5].HeaderText = "MaQue";
            dtgNhanVien.Columns[6].HeaderText = "DiaChi";
            dtgNhanVien.Columns[0].Width = 100;
            dtgNhanVien.Columns[1].Width = 150;
            dtgNhanVien.Columns[2].Width = 100;
            dtgNhanVien.Columns[3].Width = 100;
            dtgNhanVien.Columns[4].Width = 100;
            dtgNhanVien.Columns[5].Width = 80;
            dtgNhanVien.Columns[6].Width = 170;
            dtgNhanVien.AllowUserToAddRows = false;
            dtgNhanVien.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void dtgNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMaNV.Focus();
                return;
            }
            if (dtgNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMaNV.Text = dtgNhanVien.CurrentRow.Cells["MaNV"].Value.ToString();
            txtTenNV.Text = dtgNhanVien.CurrentRow.Cells["TenNV"].Value.ToString();
            if (dtgNhanVien.CurrentRow.Cells["GioiTinh"].Value.ToString() == "Nam")
            {
                rdNam.Checked = true;
            }
            else if (dtgNhanVien.CurrentRow.Cells["GioiTinh"].Value.ToString() == "Nữ")
            {
                rdNu.Checked = true;
            }

            txtDiachi.Text = dtgNhanVien.CurrentRow.Cells["DiaChi"].Value.ToString();
            cmbQue.SelectedValue = dtgNhanVien.CurrentRow.Cells["MaQue"].Value.ToString();
            mskSDT.Text = dtgNhanVien.CurrentRow.Cells["SDT"].Value.ToString();
            DateTime ngaysinh = Convert.ToDateTime(dtgNhanVien.CurrentRow.Cells["NgaySinh"].Value);
            mskNgaysinh.Text = ngaysinh.ToString("dd/MM/yyyy");
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
            txtMaNV.Enabled = false;
            btnThem.Enabled = false;
            btnBoqua.Enabled = true;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ResetValues();
            txtMaNV.Enabled = true;
            txtMaNV.Focus();
            btnBoqua.Enabled = true;
        }
        private void ResetValues()
        {
            txtMaNV.Text = "";
            txtTenNV.Text = "";
            //chkNam.Checked = false;
            rdNam.Checked = false;
            rdNu.Checked = false;
            txtDiachi.Text = "";
            cmbQue.SelectedIndex = -1;
            mskNgaysinh.Text = "";
            mskSDT.Text = "";
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            string checksql = "SELECT MaNV FROM tblHoaDonBan WHERE MaNV=N'" + txtMaNV.Text + "'";
            if (DAO.CheckKey(checksql))
            {
                MessageBox.Show("Không thể xóa nhân viên này vì đã có hóa đơn liên quan!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string checkSql = "SELECT MaNV FROM tblHoaDonNhap WHERE MaNV=N'" + txtMaNV.Text + "'";
            if (DAO.CheckKey(checkSql))
            {
                MessageBox.Show("Không thể xóa nhân viên này vì đã có hóa đơn liên quan!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtgNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (dtgNhanVien.CurrentRow == null || txtMaNV.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                sql = "DELETE tblNhanvien WHERE MaNV=N'" + txtMaNV.Text + "'";
                DAO.RunSql(sql);
                LoadDataGridView();
                ResetValues();
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnLuu.Enabled = false; 
                btnThem.Enabled = true;
                txtMaNV.Enabled = true;
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql, gt, sdt;
            sdt = new string(mskSDT.Text.Where(char.IsDigit).ToArray());
            if (dtgNhanVien.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTenNV.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;
            }
            if (cmbQue.SelectedValue == null)
            {
                MessageBox.Show("Không tìm thấy quê quán trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbQue.Focus();
                return;
            }
            string maQue = cmbQue.SelectedValue.ToString();
            if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (mskNgaysinh.Text == "  /  /")
            {
                MessageBox.Show("Bạn phải nhập ngày sinh", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskNgaysinh.Focus();
                return;
            }
            int lengthStrSDT = sdt.Length;
            if (lengthStrSDT < 10)
            {
                MessageBox.Show("Bạn phải nhập SDT có 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskSDT.Focus();
                return;
            }
            if (rdNam.Checked)
            {
                gt = "Nam";
            }
            else if (rdNu.Checked)
            {
                gt = "Nữ";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn giới tính");
                return; // Dừng tại đây nếu chưa chọn => tránh việc dùng gt chưa gán
            }

            bool checkDate = DateTime.TryParseExact(mskNgaysinh.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ngaysinh);
            if(!checkDate)
            {
                MessageBox.Show("Ngày sinh không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }
            string Ngaysinh = ngaysinh.ToString("yyyy-MM-dd");
            sql = "UPDATE tblNhanvien SET  TenNV=N'" + txtTenNV.Text.Trim().ToString() +
                    "',DiaChi=N'" + txtDiachi.Text.Trim().ToString() +
                    "',MaQue=N'" + cmbQue.SelectedValue.ToString() +
                    "',SDT='" + sdt + "',GioiTinh=N'" + gt +
                    "',NgaySinh='" + Ngaysinh +
                    "' WHERE MaNV=N'" + txtMaNV.Text + "'";

            DAO.RunSql(sql);
            LoadDataGridView();
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnThem.Enabled = true;
            txtMaNV.Enabled = true;
            btnTimKiem.Enabled = true;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql, gt,SDT;
            SDT = new string(mskSDT.Text.Where(char.IsDigit).ToArray());
            if (txtMaNV.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                return;
            }
            if (txtTenNV.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus();
                return;
            }
            if (txtDiachi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập địa chỉ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiachi.Focus();
                return;
            }
            if (cmbQue.SelectedIndex == -1)
            {
                MessageBox.Show("Không tìm thấy quê quán trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (mskSDT.Text == "(   )    -")
            {
                MessageBox.Show("Bạn phải nhập số điện thoại! ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskSDT.Focus();
                return;
            }
            int lengthStrSDT = SDT.Length;
            if ( lengthStrSDT < 10 )
            {
                MessageBox.Show("Bạn phải nhập SDT có 10 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }    
            if (mskNgaysinh.Text == "  /  /")
            {
                MessageBox.Show("Bạn phải nhập ngày sinh", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskNgaysinh.Focus();
                return;
            }
            bool checkDate = DateTime.TryParseExact(mskNgaysinh.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime ngaysinh);
            if (!checkDate)
            {
                MessageBox.Show("Ngày sinh không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskNgaysinh.Text = "";
                mskNgaysinh.Focus();
                return;
            }
            //if (chkNam.Checked == true)
            //    gt = "Nam";
            //else 
            //    gt = "Nữ";
            if (rdNam.Checked)
            {
                gt = "Nam";
            }
            else if (rdNu.Checked)
            {
                gt = "Nữ";
            }
            else
            {
                MessageBox.Show("Vui lòng chọn giới tính");
                return;
            }

            sql = "SELECT MaNV FROM tblNhanvien WHERE MaNV=N'" + txtMaNV.Text.Trim() + "'";
            if (DAO.CheckKey(sql))
            {
                MessageBox.Show("Mã nhân viên này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                txtMaNV.Text = "";
                return;
            }
            string maQue = cmbQue.SelectedValue.ToString();
            string Ngaysinh = ngaysinh.ToString("yyyy-MM-dd");
            sql = "INSERT INTO tblNhanvien(MaNV,TenNV,GioiTinh, DiaChi, MaQue, SDT, NgaySinh) VALUES(N'" +
                  txtMaNV.Text.Trim() + "', N'" + txtTenNV.Text.Trim() + "', N'" + gt + "', N'" +
                  txtDiachi.Text.Trim() + "', N'" + maQue + "', N'" + SDT + "', '" +
                  Ngaysinh + "')";
            DAO.RunSql(sql);
            LoadDataGridView();
            ResetValues();
            btnXoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            txtMaNV.Enabled = false;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string sql = "SELECT nv.MaNV, nv.TenNV, nv.DiaChi, nv.GioiTinh, nv.NgaySinh, q.TenQue, nv.SDT " +
                 "FROM tblNhanvien nv " +
                 "JOIN tblQue q ON nv.MaQue = q.MaQue " +
                 "WHERE 1=1";

            bool coDieuKien = false;

            if (!string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                sql += " AND nv.MaNV LIKE N'%" + txtMaNV.Text.Trim() + "%'";
                coDieuKien = true;
            }

            if (!string.IsNullOrWhiteSpace(txtTenNV.Text))
            {
                sql += " AND nv.TenNV LIKE N'%" + txtTenNV.Text.Trim() + "%'";
                coDieuKien = true;
            }

            if (!string.IsNullOrWhiteSpace(txtDiachi.Text))
            {
                sql += " AND nv.DiaChi LIKE N'%" + txtDiachi.Text.Trim() + "%'";
                coDieuKien = true;
            }

            string sdt = new string(mskSDT.Text.Where(char.IsDigit).ToArray());
            if (!string.IsNullOrEmpty(sdt))
            {
                sql += " AND nv.SDT LIKE N'%" + sdt + "%'";
                coDieuKien = true;
            }

            string ngaysinhInput = mskNgaysinh.Text.Trim();
            if (!string.IsNullOrWhiteSpace(ngaysinhInput) && ngaysinhInput != "  /  /")
            {
                string[] parts = ngaysinhInput.Split('/');
                if (parts.Length == 3)
                {
                    bool hasDay = !string.IsNullOrWhiteSpace(parts[0]);
                    bool hasMonth = !string.IsNullOrWhiteSpace(parts[1]);
                    bool hasYear = !string.IsNullOrWhiteSpace(parts[2]);

                    if (hasDay && hasMonth && hasYear)
                    {
                        // Tìm đúng ngày sinh
                        if (DateTime.TryParseExact(ngaysinhInput, "dd/MM/yyyy", null,
                            System.Globalization.DateTimeStyles.None, out DateTime date))
                        {
                            sql += $" AND CONVERT(DATE, nv.NgaySinh) = '{date:yyyy-MM-dd}'";
                            coDieuKien = true;
                        }
                        else
                        {
                            MessageBox.Show("Ngày sinh không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    else
                    {
                        if (hasDay)
                        {
                            sql += $" AND DAY(nv.NgaySinh) = {parts[0]}";
                            coDieuKien = true;
                        }
                        if (hasMonth)
                        {
                            sql += $" AND MONTH(nv.NgaySinh) = {parts[1]}";
                            coDieuKien = true;
                        }
                        if (hasYear)
                        {
                            sql += $" AND YEAR(nv.NgaySinh) = {parts[2]}";
                            coDieuKien = true;
                        }
                    }
                }
            }

            if (cmbQue.SelectedIndex != -1)
            {
                sql += " AND nv.MaQue LIKE N'%" + cmbQue.SelectedValue.ToString() + "%'";
                coDieuKien = true;
            }

            //if (chkNam.CheckState != CheckState.Indeterminate)
            //{
            //    string gioiTinh = chkNam.Checked ? "Nam" : "Nữ";
            //    sql += " AND nv.GioiTinh = N'" + gioiTinh + "'";
            //    coDieuKien = true;
            //}

            if (rdNam.Checked || rdNu.Checked)
            {
                string gioiTinh = rdNam.Checked ? "Nam" : "Nữ";
                sql += " AND nv.GioiTinh = N'" + gioiTinh + "'";
                coDieuKien = true;
            }
            //else
            //{
            //    MessageBox.Show("Vui lòng chọn giới tính");
            //    return;
            //}

            if (!coDieuKien)
            {
                MessageBox.Show("Hãy nhập ít nhất một điều kiện tìm kiếm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = DAO.LoadDataToTable(sql);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có bản ghi thỏa mãn điều kiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtgNhanVien.DataSource = null;
                //MessageBox.Show(sql);
            }
            else
            {
                dtgNhanVien.DataSource = dt;
            }
        }
        private void btnBoqua_Click(object sender, EventArgs e)
        {
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            txtMaNV.Enabled = true;
            ResetValues();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            LoadDataGridView();
            ResetValues();
            btnThem.Enabled = true;
            btnLuu.Enabled = false;
            btnXoa.Enabled = false;
            btnSua.Enabled = false;
            btnBoqua.Enabled = true;
        }

        private void chkNam_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
