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
            //if (dtgNhanVien.CurrentRow.Cells["GioiTinh"].Value.ToString() == "Nam")
            //    chkNam.Checked = true;
            //else
            //    chkNam.Checked = false;

            //
            if (dtgNhanVien.CurrentRow.Cells["GioiTinh"].Value.ToString() == "Nam")
            {
                rdNam.Checked = true;
            }
            else if (dtgNhanVien.CurrentRow.Cells["GioiTinh"].Value.ToString() == "Nữ")
            {
                rdNu.Checked = true;
            }
            //

            txtDiachi.Text = dtgNhanVien.CurrentRow.Cells["DiaChi"].Value.ToString();
            cmbQue.SelectedValue = dtgNhanVien.CurrentRow.Cells["MaQue"].Value.ToString();
            mskSDT.Text = dtgNhanVien.CurrentRow.Cells["SDT"].Value.ToString();
            DateTime ngaysinh = Convert.ToDateTime(dtgNhanVien.CurrentRow.Cells["NgaySinh"].Value);
            mskNgaysinh.Text = ngaysinh.ToString("dd/MM/yyyy");
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnLuu.Enabled = false;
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
                sql = "DELETE FROM tblNhanvien WHERE MaNV=@v0";
                var params5891 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaNV.Text) };
                DAO.RunSql(sql, params5891);
                LoadDataGridView();
                ResetValues();
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnLuu.Enabled = false; 
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            string sql, gt, sdt;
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
            sdt = new string(mskSDT.Text.Where(char.IsDigit).ToArray());
            sql = "UPDATE tblNhanvien SET  TenNV=@v0,DiaChi=@v1,MaQue=@v2,SDT=@v3,GioiTinh=@v4,NgaySinh=@v5 WHERE MaNV=@v6";
            var params8901 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtTenNV.Text.Trim().ToString()), DAO.P("@v1",txtDiachi.Text.Trim().ToString()), DAO.P("@v2",cmbQue.SelectedValue.ToString()), DAO.P("@v3",sdt), DAO.P("@v4",gt), DAO.P("@v5",Ngaysinh), DAO.P("@v6",txtMaNV.Text) };

            DAO.RunSql(sql, params8901);
            LoadDataGridView();
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql, gt;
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
                return; // Dừng tại đây nếu chưa chọn => tránh việc dùng gt chưa gán
            }


            sql = "SELECT MaNV FROM tblNhanvien WHERE MaNV=@v0";


            var params12035 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaNV.Text.Trim()) };
            if (DAO.CheckKey(sql, params12035))
            {
                MessageBox.Show("Mã nhân viên này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNV.Focus();
                txtMaNV.Text = "";
                return;
            }
            string maQue = cmbQue.SelectedValue.ToString();
            string Ngaysinh = ngaysinh.ToString("yyyy-MM-dd");
            string SDT = new string(mskSDT.Text.Where(char.IsDigit).ToArray());
            sql = "INSERT INTO tblNhanvien(MaNV,TenNV,GioiTinh, DiaChi, MaQue, SDT, NgaySinh) VALUES(@v0, @v1, @v2, @v3, @v4, @v5, @v6)";
            var params12628 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMaNV.Text.Trim()), DAO.P("@v1",txtTenNV.Text.Trim()), DAO.P("@v2",gt), DAO.P("@v3",txtDiachi.Text.Trim()), DAO.P("@v4",maQue), DAO.P("@v5",SDT), DAO.P("@v6",Ngaysinh) };
            DAO.RunSql(sql, params12628);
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
            string[] parts=mskNgaysinh.Text.Trim().Split('/');
            int? day=null,month=null,year=null;
            if(parts.Length==3)
            {
                int v;
                if(!string.IsNullOrWhiteSpace(parts[0])) { if(!int.TryParse(parts[0],out v)||v<1||v>31) {MessageBox.Show("Invalid day.");return;} day=v; }
                if(!string.IsNullOrWhiteSpace(parts[1])) { if(!int.TryParse(parts[1],out v)||v<1||v>12) {MessageBox.Show("Invalid month.");return;} month=v; }
                if(!string.IsNullOrWhiteSpace(parts[2])) { if(!int.TryParse(parts[2],out v)||v<1||v>9999) {MessageBox.Show("Invalid year.");return;} year=v; }
                if(day.HasValue&&month.HasValue&&year.HasValue&&day> DateTime.DaysInMonth(year.Value,month.Value)) {MessageBox.Show("Invalid date.");return;}
            }
            string phone=new string(mskSDT.Text.Where(char.IsDigit).ToArray());
            string gender=rdNam.Checked?"Nam":rdNu.Checked?"Nữ":"";
            string que=Convert.ToString(cmbQue.SelectedValue);
            DataTable dt=DAO.LoadDataToTable(@"SELECT nv.MaNV,nv.TenNV,nv.NgaySinh,nv.GioiTinh,nv.SDT,nv.MaQue,nv.DiaChi
              FROM dbo.tblNhanvien nv WHERE MaNV LIKE @id AND TenNV LIKE @name AND DiaChi LIKE @address AND SDT LIKE @phone
              AND (@que='' OR MaQue=@que) AND (@gender='' OR GioiTinh=@gender)
              AND (@day IS NULL OR DAY(NgaySinh)=@day) AND (@month IS NULL OR MONTH(NgaySinh)=@month) AND (@year IS NULL OR YEAR(NgaySinh)=@year)",
              DAO.P("@id","%"+txtMaNV.Text.Trim()+"%"),DAO.P("@name","%"+txtTenNV.Text.Trim()+"%"),
              DAO.P("@address","%"+txtDiachi.Text.Trim()+"%"),DAO.P("@phone","%"+phone+"%"),
              DAO.P("@que",que),DAO.P("@gender",gender),
              new SqlParameter("@day",SqlDbType.Int){Value=(object)day??DBNull.Value},
              new SqlParameter("@month",SqlDbType.Int){Value=(object)month??DBNull.Value},
              new SqlParameter("@year",SqlDbType.Int){Value=(object)year??DBNull.Value});
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có bản ghi thỏa mãn điều kiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtgNhanVien.DataSource = null;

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
