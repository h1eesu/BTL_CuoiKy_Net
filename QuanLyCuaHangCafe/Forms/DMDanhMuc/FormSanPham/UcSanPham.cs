using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;

namespace QuanLyCuaHangCafe.Forms.DMDanhMuc.FormSanPham
{
    public partial class UcSanPham : UserControl
    {
        public UcSanPham()
        {
            InitializeComponent();
        }
        DataTable tblSanpham;
        private void Load_dtgSanPham()
        {
            string sql;
            sql = "SELECT * FROM tblSanpham";
            tblSanpham = DAO.LoadDataToTable(sql);
            dtgSanPham.DataSource = tblSanpham;
            dtgSanPham.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dtgSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dtgSanPham.Columns[0].HeaderText = "Mã sản phẩm";
            dtgSanPham.Columns[1].HeaderText = "Tên sản phẩm";
            dtgSanPham.Columns[2].HeaderText = "Loại";
            dtgSanPham.Columns[3].HeaderText = "Giá nhập";
            dtgSanPham.Columns[4].HeaderText = "Giá bán";
            dtgSanPham.Columns[5].HeaderText = "Số lượng";
            dtgSanPham.Columns[6].HeaderText = "Công dụng";
            dtgSanPham.Columns[7].HeaderText = "Hình ảnh";
            dtgSanPham.Columns[0].Width = 110;
            dtgSanPham.Columns[1].Width = 130;
            dtgSanPham.Columns[2].Width = 80;
            dtgSanPham.Columns[3].Width = 100;
            dtgSanPham.Columns[4].Width = 100;
            dtgSanPham.Columns[5].Width = 100;
            dtgSanPham.Columns[6].Width = 130;
            dtgSanPham.Columns[7].Width = 300;
            dtgSanPham.AllowUserToAddRows = false;
            dtgSanPham.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void UcSanpham_Load(object sender, EventArgs e)
        {
            btnLuu.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            Load_dtgSanPham();
            DAO.FillCombo("SELECT MaLoai, TenLoai FROM tblLoai", cmbLoai, "MaLoai", "TenLoai");
            cmbLoai.SelectedIndex = -1;
            DAO.FillCombo("SELECT MaCongDung, TenCongDung FROM tblCongDung", cmbCongdung, "MaCongDung", "TenCongDung");
            cmbCongdung.SelectedIndex = -1;
            ResetValues();
        }
        private void dtgSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (tblSanpham.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtMasanpham.Text = dtgSanPham.CurrentRow.Cells["MaSP"].Value.ToString();
            txtTensanpham.Text = dtgSanPham.CurrentRow.Cells["TenSP"].Value.ToString();
            txtSoluong.Text = dtgSanPham.CurrentRow.Cells["SoLuong"].Value.ToString();
            txtGianhap.Text = dtgSanPham.CurrentRow.Cells["GiaNhap"].Value.ToString();
            txtGiaban.Text = dtgSanPham.CurrentRow.Cells["GiaBan"].Value.ToString();
            txtSoluong.Text = dtgSanPham.CurrentRow.Cells["SoLuong"].Value.ToString();
            txtGianhap.Text = dtgSanPham.CurrentRow.Cells["GiaNhap"].Value.ToString();
            txtGiaban.Text = dtgSanPham.CurrentRow.Cells["GiaBan"].Value.ToString();
            
            string ma;
            ma = dtgSanPham.CurrentRow.Cells["MaLoai"].Value.ToString();
            //ma = dtgSanPham.CurrentRow.Cells[0].Value.ToString();
            cmbLoai.Text = DAO.GetFieldValues("select TenLoai from tblLoai where MaLoai = N'" + ma + "'");

            ma = dtgSanPham.CurrentRow.Cells["MaCongDung"].Value.ToString();
            //ma = dtgSanPham.CurrentRow.Cells[0].Value.ToString();
            cmbCongdung.Text = DAO.GetFieldValues("select TenCongDung from tblCongdung where MaCongDung = N'" + ma + "'");

            //txtAnh.Text = DAO.GetFieldValues("select HinhAnh from tblSanpham where MaSP = N'" + txtMasanpham.Text + "'");
            //picAnh.SizeMode = PictureBoxSizeMode.Zoom;
            //picAnh.Image = Image.FromFile(txtAnh.Text); // Hien thi hinh anh
            txtAnh.Text = DAO.GetFieldValues("select HinhAnh from tblSanpham where MaSP = N'" + txtMasanpham.Text + "'");

            string imagePath = txtAnh.Text.Trim();
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                picAnh.SizeMode = PictureBoxSizeMode.Zoom;
                picAnh.Image = Image.FromFile(imagePath);
            }
            else
            {
                picAnh.Image = null; // hoặc gán ảnh mặc định nếu cần
                MessageBox.Show("Không thể tải ảnh: Đường dẫn không hợp lệ hoặc ảnh không tồn tại.", "Lỗi ảnh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnBoqua.Enabled = true;
            btnThem.Enabled = false;
            txtMasanpham.Enabled = false;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            btnLuu.Enabled = true;
            btnBoqua.Enabled = true;
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            ResetValues();
            Load_dtgSanPham();
            txtMasanpham.Enabled = true;
            txtMasanpham.Focus();

        }
        private void ResetValues()
        {
            txtMasanpham.Text = "";
            txtTensanpham.Text = "";
            txtSoluong.Text = "0";
            txtGianhap.Text = "0";
            txtGiaban.Text = "0";
            txtSoluong.Enabled = false;
            txtGianhap.Enabled = false;
            txtGiaban.Enabled = false;
            cmbLoai.Text = "";
            cmbCongdung.Text = "";
            cmbLoai.SelectedIndex = -1;
            cmbCongdung.SelectedIndex = -1;
            txtAnh.Text = "";
            picAnh.Image = null;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;

            // Kiểm tra TextBox
            if (txtMasanpham.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMasanpham.Focus();
                return;
            }
            if (txtTensanpham.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTensanpham.Focus();
                return;
            }

            // Kiểm tra ComboBox
            if (cmbLoai.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn mã loại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbLoai.Focus();
                return;
            }
            if (cmbCongdung.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn mã công dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbCongdung.Focus();
                return;
            }

            if (txtAnh.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn ảnh để hiển thị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAnh.Focus();
                return;
            }

            // Kiểm tra đường dẫn ảnh có hợp lệ không
            string imagePath = txtAnh.Text.Trim();
            if (!File.Exists(imagePath))
            {
                MessageBox.Show("Đường dẫn ảnh không tồn tại! Vui lòng chọn lại ảnh.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnh.Focus();
                return;
            }
            string ext = Path.GetExtension(imagePath).ToLower();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp" && ext != ".gif")
            {
                MessageBox.Show("Chỉ được chọn các file ảnh có định dạng: JPG, PNG, BMP, GIF!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAnh.Focus();
                return;
            }

            // Kiểm tra mã trùng
            sql = "SELECT MaSP FROM tblSanpham WHERE MaSP = N'" + txtMasanpham.Text.Trim() + "'";
            if (DAO.CheckKey(sql))
            {
                MessageBox.Show("Mã sản phẩm này đã tồn tại, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMasanpham.Focus();
                txtMasanpham.Text = "";
                return;
            }
            // Lưu vào CSDL
            sql = $"INSERT INTO tblSanpham (MaSP, TenSP, MaLoai, GiaNhap, GiaBan, SoLuong, MaCongDung, HinhAnh) " +
                    $"VALUES (N'{txtMasanpham.Text}', N'{txtTensanpham.Text}', N'{cmbLoai.SelectedValue}', " +
                   $"{txtGianhap.Text}, {txtGiaban.Text}, {txtSoluong.Text}, " +
                  $"N'{cmbCongdung.SelectedValue}', N'{txtAnh.Text}')";
            DAO.RunSql(sql);
            MessageBox.Show("Bạn đã thêm thành công sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Load_dtgSanPham(); // load lại dữ liệu
            ResetValues();
            //MessageBox.Show("Giá trị MaLoai: " + cmbLoai.SelectedValue);
            //MessageBox.Show("Giá trị MaCongDung: " + cmbCongdung.SelectedValue);
            // Reset nút
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            txtMasanpham.Enabled = false;
        }
        private void btnBoqua_Click(object sender, EventArgs e)
        {
            ResetValues();
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            btnThem.Enabled = true;
            txtMasanpham.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtgSanPham.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtMasanpham.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtTensanpham.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên sản phẩm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTensanpham.Focus();
                return;
            }
            if (txtSoluong.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập số lượng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoluong.Focus();
                return;
            }
            if (cmbLoai.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã loại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbLoai.Focus();
                return;
            }
            if (cmbCongdung.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã công dụng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cmbCongdung.Focus();
                return;
            }
            if (txtAnh.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải chọn ảnh minh hoạ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAnh.Focus();
                return;
            }
            string sql;

            //sql = "update tblSanpham set TenSP=N'" + txtTensanpham.Text.Trim() + "', MaLoai=N'" + cmbLoai.SelectedValue.ToString() + "', cmbCongdung=N'" + cmbCongdung.SelectedValue.ToString() + "',HinhAnh=N'" + txtAnh.Text.ToString() + "'," +
            //   "' where MaSP=N'" + txtMasanpham.Text + "'";
            sql = "UPDATE tblSanpham SET " +
            "TenSP = N'" + txtTensanpham.Text.Trim() + "', " +
            "MaLoai = N'" + cmbLoai.SelectedValue.ToString() + "', " +
            "MaCongDung = N'" + cmbCongdung.SelectedValue.ToString() + "', " +  // Tên cột phải đúng
            "HinhAnh = N'" + txtAnh.Text.ToString() + "' " +  // KHÔNG được thêm dấu `,` cuối cùng
            "WHERE MaSP = N'" + txtMasanpham.Text + "'";
            DAO.RunSql(sql);
            ResetValues();
            Load_dtgSanPham();
            btnBoqua.Enabled = false;
            btnLuu.Enabled = false;
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            string check1 = "SELECT MaSP FROM tblChiTietHDB WHERE MaSP = N'" + txtMasanpham.Text + "'";
            if (DAO.CheckKey(check1))
            {
                MessageBox.Show("Không thể xoá sản phẩm này vì đã có trong chi tiết hoá đơn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string check2 = "SELECT MaSP FROM tblChiTietHDN WHERE MaSP = N'" + txtMasanpham.Text + "'";
            if (DAO.CheckKey(check2))
            {
                MessageBox.Show("Không thể xoá sản phẩm này vì đã có trong chi tiết hoá đơn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dtgSanPham.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtMasanpham.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa có bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có muốn xoá không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            {
                sql = "delete tblSanpham where MaSP = N'" + txtMasanpham.Text + "'";
                DAO.RunSql(sql);
                ResetValues();
                Load_dtgSanPham();
                btnBoqua.Enabled = true;
                btnXoa.Enabled = false;
                btnSua.Enabled = false;
            }
        }

        private void btnHienthiDS_Click(object sender, EventArgs e)
        {
            Load_dtgSanPham();
            ResetValues();
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            string sql;
            if ((txtMasanpham.Text == "") && (txtTensanpham.Text == "") && (cmbLoai.Text == "")
                && (cmbCongdung.Text == "")
                )
            {
                MessageBox.Show("Hãy nhập một điều kiện tìm kiếm!!!", "Yêu cầu ...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            sql = @"SELECT tblSanpham.MaSP, tblSanpham.TenSP, tblLoai.MaLoai, tblCongdung.MaCongDung,                  
                    tblSanpham.SoLuong, tblSanpham.GiaNhap, tblSanpham.GiaBan
                   FROM tblSanpham
                   JOIN tblLoai ON tblSanpham.MaLoai = tblLoai.MaLoai
                   JOIN  tblCongDung on tblSanpham.MaCongDung = tblCongDung.MaCongDung WHERE 1=1";
            if (txtMasanpham.Text.Trim() != "")
                sql = sql + " AND tblSanpham.MaSP Like N'%" + txtMasanpham.Text + "%'";
            if (txtTensanpham.Text.Trim() != "")
                sql = sql + " AND tblSanpham.TenSP Like N'%" + txtTensanpham.Text + "%'";
            if (cmbLoai.Text.Trim() != "")
                sql = sql + " AND tblLoai.Maloai Like N'%" + cmbLoai.SelectedValue + "%'";
            if (cmbCongdung.Text.Trim() != "")
                sql = sql + " AND tblCongdung.MaCongDung Like N'%" + cmbCongdung.SelectedValue + "%'";

            tblSanpham = DAO.LoadDataToTable(sql);
            if (tblSanpham.Rows.Count == 0)
                MessageBox.Show("Không có bản ghi thỏa mãn điều kiện!!!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //" + dtgSanPham.Rows.Count + " 
            dtgSanPham.DataSource = tblSanpham;
            ResetValues();
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnSua.Enabled = false;
        }

        private void btnChonanh_Click(object sender, EventArgs e)
        {
            OpenFileDialog a = new OpenFileDialog();
            a.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files (*.*)|*.*";
            a.FilterIndex = 3;
            a.InitialDirectory = "C:\\";
            a.Title = "Chon hinh anh hien thi";
            if (a.ShowDialog() == DialogResult.OK)
            {
                picAnh.SizeMode = PictureBoxSizeMode.Zoom;
                picAnh.Image = Image.FromFile(a.FileName);
                txtAnh.Text = a.FileName;
            }
        }
    }

}

