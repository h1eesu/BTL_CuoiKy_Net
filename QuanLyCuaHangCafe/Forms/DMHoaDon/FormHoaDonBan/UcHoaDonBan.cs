using System;
using System.Collections.Generic;
using System.ComponentModel;
using DataTable = System.Data.DataTable;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using COMExcel = Microsoft.Office.Interop.Excel;
using System.Data.SqlTypes;
using QuanLyCuaHangCafe;
using Microsoft.Office.Interop.Excel;

namespace QuanLyCuaHangCafe.Forms.DMHoaDon.FormHoaDonBan
{
    public partial class UcHoaDonBan : UserControl
    {

        public UcHoaDonBan()
        {
            InitializeComponent();
        }

        // chức năng của nút tìm kiếm
        private void button1_Click(object sender, EventArgs e)
        {
            if (cboMahoadon.Text == "")
            {
                MessageBox.Show("Bạn phải chọn một mã hóa đơn để tìm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMahoadon.Focus();
                return;
            }
            txtMahoadon.Text = cboMahoadon.Text;
            LoadInfoHoaDon();
            LoadDataGridView();
            cboManhanvien.Enabled = false;
            cboMakhachhang.Enabled = false;
            btnHuyhoadon.Enabled = true;
            btnLuuhoadon.Enabled = true;
            btnInhoadon.Enabled = true;
            cboMahoadon.SelectedIndex = -1;
        }
        private void frmBanhang_Load(object sender, EventArgs e)
        {
            {
                btnThemhoadon.Enabled = true;
                btnLuuhoadon.Enabled = false;
                btnHuyhoadon.Enabled = false;
                btnSuahoadon.Enabled = false;
                btnInhoadon.Enabled = false;
                txtMahoadon.ReadOnly = true;
                txtTennhanvien.ReadOnly = true;
                txtTenkhachhang.ReadOnly = true;
                txtDiachi.ReadOnly = true;
                txtDiachi.ReadOnly = true;
                mskSodienthoai.ReadOnly = true;
                txtTensanpham.ReadOnly = true;
                txtGiaban.ReadOnly = true;
                txtThanhtien.ReadOnly = true;
                txtTongtien.ReadOnly = true;
                txtKhuyenmai.Text = "0";
                txtTongtien.Text = "0";
                DAO.FillCombo("SELECT MaKH, TenKH FROM tblKhachhang", cboMakhachhang, "MaKH", "MaKH"); //TenKH
                cboMakhachhang.SelectedIndex = -1;
                DAO.FillCombo("SELECT MaNV, TenNV FROM tblNhanVien", cboManhanvien, "MaNV", "MaNV"); //TenNV
                cboManhanvien.SelectedIndex = -1;
                DAO.FillCombo("SELECT MaSP, TenSP FROM tblSanpham", cboMasanpham, "MaSP", "MaSP"); //TenSP
                cboMasanpham.SelectedIndex = -1;
                //Hiển thị thông tin của một hóa đơn được gọi từ form tìm kiếm
                if (txtMahoadon.Text != "")
                {
                    LoadInfoHoaDon();
                    btnHuyhoadon.Enabled = true;
                    btnInhoadon.Enabled = true;
                }
                LoadDataGridView();
            }
        }


        // nạp dữ liệu vào gridview
        private void LoadDataGridView()
        {
            // KIỂM TRA 1: Mã hóa đơn có giá trị không?
            //if (string.IsNullOrEmpty(txtMahoadon.Text))
            //{
            //    MessageBox.Show("Mã hóa đơn trống!");
            //    return;
            //}

            string sql;
            sql = "SELECT a.MaSP, b.TenSP, a.SoLuong, b.GiaBan, a.KhuyenMai, a.ThanhTien FROM tblChiTietHDB AS a, tblSanpham AS b WHERE a.MaHDB = N'" + txtMahoadon.Text + "' AND a.MaSP=b.MaSP";

            // KIỂM TRA 2: In câu SQL ra xem
            //MessageBox.Show("SQL: " + sql);

            SqlDataAdapter mydata = new SqlDataAdapter(sql, DAO.con);
            DataTable table = new DataTable();

            // KIỂM TRA 3: Có bao nhiêu dòng dữ liệu?
            //MessageBox.Show("Tìm thấy " + table.Rows.Count + " dòng");

            mydata.Fill(table);
            dgvHoadonbanhang.DataSource = table;
            dgvHoadonbanhang.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9);
            dgvHoadonbanhang.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
            dgvHoadonbanhang.RowHeadersWidth = 20;
            dgvHoadonbanhang.Columns[0].HeaderText = "Mã sản phẩm";
            dgvHoadonbanhang.Columns[1].HeaderText = "Tên sản phẩm";
            dgvHoadonbanhang.Columns[2].HeaderText = "Số lượng";
            dgvHoadonbanhang.Columns[3].HeaderText = "Giá bán";
            dgvHoadonbanhang.Columns[4].HeaderText = "Khuyến mại";
            dgvHoadonbanhang.Columns[5].HeaderText = "Thành tiền";
            dgvHoadonbanhang.Columns[0].Width = 110;
            dgvHoadonbanhang.Columns[1].Width = 170;
            dgvHoadonbanhang.Columns[2].Width = 100;
            dgvHoadonbanhang.Columns[3].Width = 150;
            dgvHoadonbanhang.Columns[4].Width = 150;
            dgvHoadonbanhang.Columns[5].Width = 150;
            dgvHoadonbanhang.AllowUserToAddRows = false;
            dgvHoadonbanhang.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        // nạp chi tiết hóa đơn
        private void LoadInfoHoaDon()
        {
            string str;
            str = "SELECT NgayBan FROM tblHoadonban WHERE MaHDB = N'" + txtMahoadon.Text + "'";
            txtNgayban.Value = DateTime.Parse(DAO.GetFieldValues(str));
            str = "SELECT MaNV FROM tblHoadonban WHERE MaHDB = N'" + txtMahoadon.Text + "'";
            cboManhanvien.Text = DAO.GetFieldValues(str);
            str = "SELECT MaKH FROM tblHoadonban WHERE MaHDB = N'" + txtMahoadon.Text + "'";
            cboMakhachhang.Text = DAO.GetFieldValues(str);
            str = "SELECT TongTien FROM tblHoadonban WHERE MaHDB = N'" + txtMahoadon.Text + "'";
            txtTongtien.Text = DAO.GetFieldValues(str);
            lblBangchu.Text = "Bằng chữ: " + DAO.ChuyenSoSangChuoi(Double.Parse(txtTongtien.Text));
        }
        private void cmbManhanvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str;
            if (cboManhanvien.Text == "")
                txtTennhanvien.Text = "";
            // Khi chọn Mã nhân viên thì tên nhân viên tự động hiện ra
            str = "Select TenNV from tblNhanvien where MaNV =N'" + cboManhanvien.SelectedValue + "'";
            txtTennhanvien.Text = DAO.GetFieldValues(str);
        }
        private void btnThemhoadon_Click(object sender, EventArgs e)
        {
            ResetValues();
            cboMakhachhang.Enabled = true;
            cboMasanpham.Enabled = true;
            cboManhanvien.Enabled = true;
            btnHuyhoadon.Enabled = false;
            btnLuuhoadon.Enabled = true;
            btnInhoadon.Enabled = false;
            btnThemhoadon.Enabled = false;
            btnSuahoadon.Enabled = false;
            txtMahoadon.Text = DAO.CreateKey("HDB");
            LoadDataGridView();
        }

        // nạp các giá trị control về mặc định
        private void ResetValues()
        {
            //txtMahoadon.Text = "";
            txtNgayban.Text = DateTime.Now.ToShortDateString();
            cboManhanvien.Text = "";
            txtTennhanvien.Text = "";
            cboMakhachhang.Text = "";
            txtTenkhachhang.Text = "";
            txtDiachi.Text = "";
            mskSodienthoai.Text = "";
            txtTongtien.Text = "0";
            lblBangchu.Text = "Bằng chữ: ";
            cboMasanpham.Text = "";
            txtTensanpham.Text = "";
            txtGiaban.Text = "0";
            txtSoluong.Text = "";
            txtKhuyenmai.Text = "0";
            txtThanhtien.Text = "0";
        }
        private void btnLuuhoadon_Click(object sender, EventArgs e)
        {
            // ✅ Đảm bảo mã không bị rỗng
            if (string.IsNullOrEmpty(txtMahoadon.Text))
            {
                MessageBox.Show("Mã hóa đơn đang bị trống!");
                return;
            }

            string sql;
            double sl, SLcon, tong, Tongmoi;
            sql = "SELECT MaHDB FROM tblHoaDonBan WHERE MaHDB=N'" + txtMahoadon.Text + "'";
            if (!DAO.CheckKey(sql))
            {
                // Mã hóa đơn chưa có, tiến hành lưu các thông tin chung
                // Mã HDBan được sinh tự động do đó không có trường hợp trùng khóa
                //if (txtNgayban.Text.Length == 0)
                //{
                //   MessageBox.Show("Bạn phải nhập ngày bán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    txtNgayban.Focus();
                //    return;
                //}
                if (cboManhanvien.Text.Length == 0)
                {
                    MessageBox.Show("Bạn phải nhập nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboManhanvien.Focus();
                    return;
                }
                if (cboMakhachhang.Text.Length == 0)
                {
                    MessageBox.Show("Bạn phải nhập khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboMakhachhang.Focus();
                    return;
                }
                // hình như lỗi

                sql = "INSERT INTO tblHoaDonBan(MaHDB, NgayBan, MaNV, MaKH, TongTien) VALUES (N'" + txtMahoadon.Text.Trim() + "','" +
                        DAO.ConvertDateTime(txtNgayban.Value.ToString()) + "',N'" + cboManhanvien.SelectedValue + "',N'" +
                        cboMakhachhang.SelectedValue + "'," + txtTongtien.Text + ")";
                DAO.RunSql(sql);
            }
            // Lưu thông tin của các mặt hàng
            if (cboMasanpham.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMasanpham.Focus();
                return;
            }
            if ((txtSoluong.Text.Trim().Length == 0) || (txtSoluong.Text == "0"))
            {
                MessageBox.Show("Bạn phải nhập số lượng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoluong.Text = "";
                txtSoluong.Focus();
                return;
            }
            if (txtKhuyenmai.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập giảm giá", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtKhuyenmai.Focus();
                return;
            }
            sql = "SELECT MaSP FROM tblChiTietHDB WHERE MaSP=N'" + cboMasanpham.SelectedValue + "' AND MaHDB = N'" + txtMahoadon.Text.Trim() + "'";
            if (DAO.CheckKey(sql))
            {
                MessageBox.Show("Mã hàng này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetValuesHang();
                cboMasanpham.Focus();
                return;
            }
            // Kiểm tra xem số lượng hàng trong kho còn đủ để cung cấp không?
            string slStr = DAO.GetFieldValues("SELECT SoLuong FROM tblSanpham WHERE MaSP = N'" + cboMasanpham.SelectedValue + "'");

            sl = 0;
            if (!double.TryParse(slStr, out sl))
            {
                MessageBox.Show("Không lấy được số lượng sản phẩm từ database hoặc dữ liệu không đúng định dạng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (double.TryParse(txtSoluong.Text, out double soLuongNhap))
            {
                if (soLuongNhap > sl)
                {
                    MessageBox.Show("Số lượng mặt hàng này chỉ còn " + sl, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSoluong.Text = "";
                    txtSoluong.Focus();
                    return;
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho số lượng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoluong.Focus();
                return;
            }
            sql = "INSERT INTO tblChiTietHDB(MaHDB, MaSP, SoLuong, KhuyenMai, ThanhTien) " +
                  "VALUES(N'" + txtMahoadon.Text.Trim() + "', N'" + cboMasanpham.SelectedValue + "', " +
                  txtSoluong.Text + ", " + txtKhuyenmai.Text + ", " + txtThanhtien.Text + ")";
            DAO.RunSql(sql);
            LoadDataGridView();

            // Cập nhật lại số lượng của mặt hàng vào bảng tblHang
            SLcon = sl - Convert.ToDouble(txtSoluong.Text);
            sql = "UPDATE tblSanpham SET SoLuong =" + SLcon + " WHERE MaSP= N'" + cboMasanpham.SelectedValue + "'";
            DAO.RunSql(sql);
            // Cập nhật lại tổng tiền cho hóa đơn bán
            tong = Convert.ToDouble(DAO.GetFieldValues("SELECT TongTien FROM tblHoaDonBan WHERE MaHDB = N'" + txtMahoadon.Text + "'"));
            Tongmoi = tong + Convert.ToDouble(txtThanhtien.Text);
            sql = "UPDATE tblHoaDonBan SET TongTien =" + Tongmoi + " WHERE MaHDB = N'" + txtMahoadon.Text + "'";
            DAO.RunSql(sql);
            txtTongtien.Text = Tongmoi.ToString();
            lblBangchu.Text = "Bằng chữ: " + DAO.ChuyenSoSangChuoi(Double.Parse(Tongmoi.ToString()));
            ResetValuesHang();
            btnHuyhoadon.Enabled = true;
            btnThemhoadon.Enabled = true;
            btnInhoadon.Enabled = true;
        }

        private void ResetValuesHang()
        {
            cboMasanpham.Text = "";
            txtSoluong.Text = "";
            txtKhuyenmai.Text = "0";
            txtThanhtien.Text = "0";
        }

        private void cboMasanpham_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str;
            if (cboMasanpham.Text == "")
            {
                txtTensanpham.Text = "";
                txtGiaban.Text = "";
            }
            // Khi chọn mã hàng thì các thông tin về hàng hiện ra
            str = "SELECT TenSP FROM tblSanpham WHERE MaSP =N'" + cboMasanpham.SelectedValue + "'";
            txtTensanpham.Text = DAO.GetFieldValues(str);
            str = "SELECT GiaBan FROM tblSanpham WHERE MaSP =N'" + cboMasanpham.SelectedValue + "'";
            txtGiaban.Text = DAO.GetFieldValues(str);
        }

        private void cboMakhachhang_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str;
            if (cboMakhachhang.Text == "")
            {
                txtTenkhachhang.Text = "";
                txtDiachi.Text = "";
                mskSodienthoai.Text = "";
            }
            //Khi chọn Mã khách hàng thì các thông tin của khách hàng sẽ hiện ra
            str = "Select TenKH from tblKhachhang where MaKH = N'" + cboMakhachhang.SelectedValue + "'";
            txtTenkhachhang.Text = DAO.GetFieldValues(str);
            str = "Select DiaChi from tblKhachhang where MaKH = N'" + cboMakhachhang.SelectedValue + "'";
            txtDiachi.Text = DAO.GetFieldValues(str);
            str = "Select SDT from tblKhachhang where MaKH = N'" + cboMakhachhang.SelectedValue + "'";
            mskSodienthoai.Text = DAO.GetFieldValues(str);
        }

        private void txtSoluong_TextChanged(object sender, EventArgs e)
        {
            //Khi thay đổi số lượng thì thực hiện tính lại thành tiền
            double tt, sl, dg, gg;
            if (txtSoluong.Text == "")
                sl = 0;
            else
                sl = Convert.ToDouble(txtSoluong.Text); // báo lỗi nếu nhập sai và yêu cầu nhập lại
            if (txtKhuyenmai.Text == "")
                gg = 0;
            else
                gg = Convert.ToDouble(txtKhuyenmai.Text);
            if (txtGiaban.Text == "")
                dg = 0;
            else
                dg = Convert.ToDouble(txtGiaban.Text);
            tt = sl * dg - sl * dg * gg / 100;
            txtThanhtien.Text = tt.ToString();
        }

        private void txtKhuyenmai_TextChanged(object sender, EventArgs e)
        {
            //Khi thay đổi giảm giá thì tính lại thành tiền
            double tt, sl, dg, gg;
            if (txtSoluong.Text == "")
                sl = 0;
            else
                sl = Convert.ToDouble(txtSoluong.Text);
            if (txtKhuyenmai.Text == "")
                gg = 0;
            else
                gg = Convert.ToDouble(txtKhuyenmai.Text); // lỗi luôn
            if (txtGiaban.Text == "")
                dg = 0;
            else
                dg = Convert.ToDouble(txtGiaban.Text);
            tt = sl * dg - sl * dg * gg / 100;
            txtThanhtien.Text = tt.ToString();
        }

        private void cboMahoadon_DropDown(object sender, EventArgs e)
        {
            DAO.FillCombo("SELECT MaHDB FROM tblHoaDonBan", cboMahoadon, "MaHDB", "MaHDB");
            cboMahoadon.SelectedIndex = -1;
        }


        // chức năng in hóa đơn
        private void btnInhoadon_Click(object sender, EventArgs e)
        {
            // Khởi động chương trình Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook; //Trong 1 chương trình Excel có nhiều Workbook
            COMExcel.Worksheet exSheet; //Trong 1 Workbook có nhiều Worksheet
            COMExcel.Range exRange;
            string sql;
            int hang = 0, cot = 0;
            DataTable tblThongtinHD, tblThongtinHang;
            exBook = exApp.Workbooks.Add(COMExcel.XlWBATemplate.xlWBATWorksheet);
            exSheet = exBook.Worksheets[1];
            // Định dạng chung
            exRange = exSheet.Cells[1, 1];
            exRange.Range["A1:Z300"].Font.Name = "Times new roman"; //Font chữ
            exRange.Range["A1:B3"].Font.Size = 10;
            exRange.Range["A1:B3"].Font.Bold = true;
            exRange.Range["A1:B3"].Font.ColorIndex = 5; //Màu xanh da trời
            exRange.Range["A1:A1"].ColumnWidth = 7;
            exRange.Range["B1:B1"].ColumnWidth = 15;
            exRange.Range["A1:B1"].MergeCells = true;
            exRange.Range["A1:B1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A1:B1"].Value = "Cừa hàng bán Cà Phê";
            exRange.Range["A2:B2"].MergeCells = true;
            exRange.Range["A2:B2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A2:B2"].Value = "Chùa Bộc - Hà Nội";
            exRange.Range["A3:B3"].MergeCells = true;
            exRange.Range["A3:B3"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A3:B3"].Value = "Điện thoại: (04)38526419";
            exRange.Range["C2:E2"].Font.Size = 16;
            exRange.Range["C2:E2"].Font.Bold = true;
            exRange.Range["C2:E2"].Font.ColorIndex = 3; //Màu đỏ
            exRange.Range["C2:E2"].MergeCells = true;
            exRange.Range["C2:E2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C2:E2"].Value = "HÓA ĐƠN BÁN HÀNG";
            // Biểu diễn thông tin chung của hóa đơn bán
            sql = "SELECT a.MaHDB, a.NgayBan, a.TongTien, b.TenKH, b.DiaChi, b.SDT, c.TenNV FROM tblHoaDonBan AS a, tblKhachhang AS b, tblNhanvien AS c WHERE a.MaHDB = N'" + txtMahoadon.Text + "' AND a.MaKH = b.MaKH AND a.MaNV = c.MaNV";
            tblThongtinHD = DAO.LoadDataToTable(sql);
            exRange.Range["B6:C9"].Font.Size = 12;
            exRange.Range["B6:B6"].Value = "Mã hóa đơn:";
            exRange.Range["C6:E6"].MergeCells = true;
            exRange.Range["C6:E6"].Value = tblThongtinHD.Rows[0][0].ToString();
            exRange.Range["B7:B7"].Value = "Nhà cung cấp:";
            exRange.Range["C7:E7"].MergeCells = true;
            exRange.Range["C7:E7"].Value = tblThongtinHD.Rows[0][3].ToString();
            exRange.Range["B8:B8"].Value = "Địa chỉ:";
            exRange.Range["C8:E8"].MergeCells = true;
            exRange.Range["C8:E8"].Value = tblThongtinHD.Rows[0][4].ToString();
            exRange.Range["B9:B9"].Value = "Điện thoại:";
            exRange.Range["C9:E9"].MergeCells = true;
            exRange.Range["C9:E9"].Value = tblThongtinHD.Rows[0][5].ToString();
            //Lấy thông tin các mặt hàng
            sql = "SELECT b.TenSP, a.SoLuong, b.GiaBan, a.KhuyenMai, a.ThanhTien " +
                  "FROM tblChiTietHDB AS a , tblSanpham AS b WHERE a.MaHDB = N'" +
                  txtMahoadon.Text + "' AND a.MaSP = b.MaSP";
            tblThongtinHang = DAO.LoadDataToTable(sql);
            //Tạo dòng tiêu đề bảng
            exRange.Range["A11:F11"].Font.Bold = true;
            exRange.Range["A11:F11"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["C11:F11"].ColumnWidth = 12;
            exRange.Range["A11:A11"].Value = "STT";
            exRange.Range["B11:B11"].Value = "Tên hàng";
            exRange.Range["C11:C11"].Value = "Số lượng";
            exRange.Range["D11:D11"].Value = "Đơn giá";
            exRange.Range["E11:E11"].Value = "Giảm giá";
            exRange.Range["F11:F11"].Value = "Thành tiền";
            for (hang = 0; hang < tblThongtinHang.Rows.Count; hang++)
            {
                //Điền số thứ tự vào cột 1 từ dòng 12
                exSheet.Cells[1][hang + 12] = hang + 1;
                for (cot = 0; cot < tblThongtinHang.Columns.Count; cot++)
                //Điền thông tin hàng từ cột thứ 2, dòng 12
                {
                    exSheet.Cells[cot + 2][hang + 12] = tblThongtinHang.Rows[hang][cot].ToString();
                    if (cot == 3) exSheet.Cells[cot + 2][hang + 12] = tblThongtinHang.Rows[hang][cot].ToString() + "%";
                }
            }
            exRange = exSheet.Cells[cot][hang + 14];
            exRange.Font.Bold = true;
            exRange.Value2 = "Tổng tiền:";
            exRange = exSheet.Cells[cot + 1][hang + 14];
            exRange.Font.Bold = true;
            exRange.Value2 = tblThongtinHD.Rows[0][2].ToString();
            exRange = exSheet.Cells[1][hang + 15]; //Ô A1 
            exRange.Range["A1:F1"].MergeCells = true;
            exRange.Range["A1:F1"].Font.Bold = true;
            exRange.Range["A1:F1"].Font.Italic = true;
            exRange.Range["A1:F1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignRight;
            exRange.Range["A1:F1"].Value = "Bằng chữ: " + DAO.ChuyenSoSangChuoi(Double.Parse(tblThongtinHD.Rows[0][2].ToString()));
            exRange = exSheet.Cells[4][hang + 17]; //Ô A1 
            exRange.Range["A1:C1"].MergeCells = true;
            exRange.Range["A1:C1"].Font.Italic = true;
            exRange.Range["A1:C1"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            DateTime d = Convert.ToDateTime(tblThongtinHD.Rows[0][1]);
            exRange.Range["A1:C1"].Value = "Hà Nội, ngày " + d.Day + " tháng " + d.Month + " năm " + d.Year;
            exRange.Range["A2:C2"].MergeCells = true;
            exRange.Range["A2:C2"].Font.Italic = true;
            exRange.Range["A2:C2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A2:C2"].Value = "Nhân viên bán hàng";
            exRange.Range["A6:C6"].MergeCells = true;
            exRange.Range["A6:C6"].Font.Italic = true;
            exRange.Range["A6:C6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A6:C6"].Value = tblThongtinHD.Rows[0][6];
            exSheet.Name = "Hóa đơn bán hàng";
            exApp.Visible = true;
        }

        // tránh lỗi nhập sai
        private void txtSoluong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt32(e.KeyChar) == 8))
                e.Handled = false;
            else e.Handled = true;
        }


        // tránh lỗi nhập sai
        private void txtKhuyenmai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt32(e.KeyChar) == 8))
                e.Handled = false;
            else e.Handled = true;
        }


        // xóa hoặc hủy hóa đơn
        private void btnHuyhoadon_Click(object sender, EventArgs e)
        {
            double sl, slcon, slxoa;
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "SELECT MaSP,SoLuong FROM tblChiTietHDB WHERE MaHDB = N'" + txtMahoadon.Text + "'";
                DataTable tblHang = DAO.LoadDataToTable(sql);
                for (int hang = 0; hang <= tblHang.Rows.Count - 1; hang++)
                {
                    // Cập nhật lại số lượng cho các mặt hàng
                    sl = Convert.ToDouble(DAO.GetFieldValues("SELECT SoLuong FROM tblSanpham WHERE MaSP = N'" + tblHang.Rows[hang][0].ToString() + "'"));
                    slxoa = Convert.ToDouble(tblHang.Rows[hang][1].ToString());
                    slcon = sl + slxoa;
                    sql = "UPDATE tblSanpham SET SoLuong =" + slcon + " WHERE MaSP= N'" + tblHang.Rows[hang][0].ToString() + "'";
                    DAO.RunSql(sql);
                }

                //Xóa chi tiết hóa đơn
                sql = "DELETE tblChiTietHDB WHERE MaHDB=N'" + txtMahoadon.Text + "'";
                DAO.RunSql(sql);

                //Xóa hóa đơn
                sql = "DELETE tblHoaDonBan WHERE MaHDB=N'" + txtMahoadon.Text + "'";
                DAO.RunSql(sql);
                ResetValues();
                LoadDataGridView();
                btnHuyhoadon.Enabled = false;
                btnInhoadon.Enabled = false;
            }
        }


        // tự động xóa một bản ghi khi click đúp chuột
        private void dgvHoadonbanhang_DoubleClick(object sender, EventArgs e)
        {
            string MaHangxoa, sql;
            Double ThanhTienxoa, SoLuongxoa, sl, slcon, tong, tongmoi;
            if (dgvHoadonbanhang.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if ((MessageBox.Show("Bạn có chắc chắn muốn xóa không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes))
            {
                //Xóa hàng và cập nhật lại số lượng hàng 
                MaHangxoa = dgvHoadonbanhang.CurrentRow.Cells[0].Value.ToString();
                SoLuongxoa = Convert.ToDouble(dgvHoadonbanhang.CurrentRow.Cells[2].Value.ToString());
                ThanhTienxoa = Convert.ToDouble(dgvHoadonbanhang.CurrentRow.Cells[5].Value.ToString());
                sql = "DELETE tblChiTietHDB WHERE MaHDB=N'" + txtMahoadon.Text + "' AND MaSP = N'" + MaHangxoa + "'";
                DAO.RunSql(sql);
                // Cập nhật lại số lượng cho các mặt hàng
                sl = Convert.ToDouble(DAO.GetFieldValues("SELECT SoLuong FROM tblSanpham WHERE MaSP = N'" + MaHangxoa + "'"));
                slcon = sl + SoLuongxoa;
                sql = "UPDATE tblSanpham SET SoLuong =" + slcon + " WHERE MaSP= N'" + MaHangxoa + "'";
                DAO.RunSql(sql);
                // Cập nhật lại tổng tiền cho hóa đơn bán
                tong = Convert.ToDouble(DAO.GetFieldValues("SELECT TongTien FROM tblHoaDonBan WHERE MaHDB = N'" + txtMahoadon.Text + "'"));
                tongmoi = tong - ThanhTienxoa;
                sql = "UPDATE tblHoaDonBan SET TongTien =" + tongmoi + " WHERE MaHDB = N'" + txtMahoadon.Text + "'";
                DAO.RunSql(sql);
                txtTongtien.Text = tongmoi.ToString();
                lblBangchu.Text = "Bằng chữ: " + DAO.ChuyenSoSangChuoi(tongmoi);
                LoadDataGridView();
            }
        }

        private void txtMahoadon_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvHoadonbanhang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvHoadonbanhang.Rows.Count > 0)
            {
                cboMasanpham.Text = dgvHoadonbanhang.CurrentRow.Cells[0].Value.ToString();
                txtSoluong.Text = dgvHoadonbanhang.CurrentRow.Cells[2].Value.ToString();
                txtKhuyenmai.Text = dgvHoadonbanhang.CurrentRow.Cells[4].Value.ToString();

                cboManhanvien.Enabled = false;
                cboMakhachhang.Enabled = false;
                cboMasanpham.Enabled = false;
                btnLuuhoadon.Enabled = false;
                btnSuahoadon.Enabled = true;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            cboMakhachhang.Enabled = true;
            cboMasanpham.Enabled = true;
            cboManhanvien.Enabled = true;
            btnThemhoadon.Enabled = true;
            btnLuuhoadon.Enabled = true;
            ResetValues();
            
        }

        private void btnSuahoadon_Click(object sender, EventArgs e)
        {
            // ✅ Đảm bảo mã không bị rỗngAdd commentMore actions
            if (string.IsNullOrEmpty(txtMahoadon.Text))
            {
                MessageBox.Show("Mã hóa đơn đang bị trống!");
                return;
            }

            string sql;
            double sl, Tongmoi;
            decimal SLcon;
            sql = "SELECT MaHDB FROM tblHoaDonBan WHERE MaHDB=N'" + txtMahoadon.Text + "'";
            if (!DAO.CheckKey(sql))
            {
                // Mã hóa đơn chưa có, tiến hành lưu các thông tin chung
                // Mã HDBan được sinh tự động do đó không có trường hợp trùng khóa
                //if (txtNgayban.Text.Length == 0)
                //{
                //   MessageBox.Show("Bạn phải nhập ngày bán", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    txtNgayban.Focus();
                //    return;
                //}
                if (cboManhanvien.Text.Length == 0)
                {
                    MessageBox.Show("Bạn phải nhập nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboManhanvien.Focus();
                    return;
                }
                if (cboMakhachhang.Text.Length == 0)
                {
                    MessageBox.Show("Bạn phải nhập khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cboMakhachhang.Focus();
                    return;
                }
                // hình như lỗi
                //sql = "INSERT INTO tblHoaDonBan(MaHDB, NgayBan, MaNV, MaKH, TongTien) VALUES (N'" + txtMahoadon.Text.Trim() + "','" +
                //        DAO.ConvertDateTime(txtNgayban.Value.ToString()) + "',N'" + cboManhanvien.SelectedValue + "',N'" +
                //        cboMakhachhang.SelectedValue + "'," + txtTongtien.Text + ")";
                sql = "UPDATE tblHoaDonBan SET " +
                " NgayBan = '" + DAO.ConvertDateTime(txtNgayban.Value.ToString()) + "', " +
                " MaNV = N'" + cboManhanvien.SelectedValue + "', " +
                " MaKH = N'" + cboMakhachhang.SelectedValue + "', " +
                " TongTien = " + txtTongtien.Text + " " +
                "WHERE MaHDB = N'" + txtMahoadon.Text.Trim() + "'";
                DAO.RunSql(sql);
            }
            // Lưu thông tin của các mặt hàng
            if (cboMasanpham.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMasanpham.Focus();
                return;
            }
            if ((txtSoluong.Text.Trim().Length == 0) || (txtSoluong.Text == "0"))
            {
                MessageBox.Show("Bạn phải nhập số lượng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSoluong.Text = "";
                txtSoluong.Focus();
                return;
            }
            if (txtKhuyenmai.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập giảm giá", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtKhuyenmai.Focus();
                return;
            }
            //sql = "SELECT MaSP FROM tblChiTietHDB WHERE MaSP=N'" + cboMasanpham.SelectedValue + "' AND MaHDB = N'" + txtMahoadon.Text.Trim() + "'";
            //if (DAO.CheckKey(sql))
            //{
            //    MessageBox.Show("Mã hàng này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    ResetValuesHang();
            //    cboMasanpham.Focus();
            //    return;
            //}
            // Kiểm tra xem số lượng hàng trong kho còn đủ để cung cấp không?
            string slStr = DAO.GetFieldValues("SELECT SoLuong FROM tblSanpham WHERE MaSP = N'" + cboMasanpham.SelectedValue + "'");

            sl = 0;
            if (!double.TryParse(slStr, out sl))
            {
                MessageBox.Show("Không lấy được số lượng sản phẩm từ database hoặc dữ liệu không đúng định dạng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //
            // 2. Lấy số lượng đã bán của sản phẩm này trong hóa đơn hiện tại (số lượng cũ)
            string slCuStr = DAO.GetFieldValues("SELECT SoLuong FROM tblChiTietHDB WHERE MaHDB = N'" + txtMahoadon.Text + "' AND MaSP = N'" + cboMasanpham.SelectedValue + "'");
            double slCu = 0;
            double.TryParse(slCuStr, out slCu); // nếu null thì mặc định là 0
            //
            double slmoi = sl + slCu;
            if (double.TryParse(txtSoluong.Text, out double soLuongNhap))
            {
                if (soLuongNhap > slmoi)
                {
                    MessageBox.Show("Số lượng mặt hàng này chỉ còn " + slmoi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSoluong.Text = "";
                    txtSoluong.Focus();
                    return;
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số cho số lượng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoluong.Focus();
                return;
            }
            //sql = "INSERT INTO tblChiTietHDB(MaHDB, MaSP, SoLuong, KhuyenMai, ThanhTien) " +
            //      "VALUES(N'" + txtMahoadon.Text.Trim() + "', N'" + cboMasanpham.SelectedValue + "', " +
            //      txtSoluong.Text + ", " + txtKhuyenmai.Text + ", " + txtThanhtien.Text + ")";
            sql = "UPDATE tblChiTietHDB SET " +
            " SoLuong = " + txtSoluong.Text + ", " +
            " KhuyenMai = " + txtKhuyenmai.Text + ", " +
            " ThanhTien = " + txtThanhtien.Text + " " +
            "WHERE MaHDB = N'" + txtMahoadon.Text.Trim() + "' AND MaSP = N'" + cboMasanpham.SelectedValue + "'";

            DAO.RunSql(sql);
            LoadDataGridView();

            // Cập nhật lại số lượng của mặt hàng vào bảng tblHang
            // Lấy số lượng từ chi tiết hóa đơn nhập 
            string soluongCuStr = DAO.GetFieldValues(
                "SELECT sum(SoLuong) FROM tblChiTietHDN WHERE MaSP = N'" + cboMasanpham.SelectedValue + "'");

            SLcon = 0;
            decimal.TryParse(soluongCuStr, out SLcon);

            // Lấy số lượng từ chi tiết hóa đơn bán 
            string soluongCuStrban = DAO.GetFieldValues(
                "SELECT sum(SoLuong) FROM tblChiTietHDB WHERE MaSP = N'" + cboMasanpham.SelectedValue + "'");

            decimal SLconban = 0;
            decimal.TryParse(soluongCuStrban, out SLconban);

            decimal SLmoi = SLcon - SLconban;
            // Cập nhật lại số lượng trong bảng sản phẩm
            sql = "UPDATE tblSanpham SET SoLuong =" + SLmoi + " WHERE MaSP= N'" + cboMasanpham.SelectedValue + "'";
            DAO.RunSql(sql);
            //SLcon = sl - Convert.ToDouble(txtSoluong.Text); //
            //sql = "UPDATE tblSanpham SET SoLuong =" + SLcon + " WHERE MaSP= N'" + cboMasanpham.SelectedValue + "'";
            //DAO.RunSql(sql);
            // Cập nhật lại tổng tiền cho hóa đơn bán
            //tong = Convert.ToDouble(DAO.GetFieldValues("SELECT TongTien FROM tblHoaDonBan WHERE MaHDB = N'" + txtMahoadon.Text + "'"));
            ///Tongmoi = Convert.ToDouble(txtThanhtien.Text);
            ///sql = "UPDATE tblHoaDonBan SET TongTien =" + Tongmoi + " WHERE MaHDB = N'" + txtMahoadon.Text + "'";
            // Lấy tổng tiền của hóa đơn bằng tổng các ThanhTien trong chi tiết hóa đơn bán
            string tongTienStr = DAO.GetFieldValues("SELECT SUM(ThanhTien) FROM tblChiTietHDB WHERE MaHDB = N'" + txtMahoadon.Text.Trim() + "'");

            Tongmoi = 0;
            double.TryParse(tongTienStr, out Tongmoi);

            // Cập nhật lại tổng tiền cho hóa đơn bán
            sql = "UPDATE tblHoaDonBan SET TongTien = " + Tongmoi + " WHERE MaHDB = N'" + txtMahoadon.Text.Trim() + "'";
            DAO.RunSql(sql);
            txtTongtien.Text = Tongmoi.ToString();
            lblBangchu.Text = "Bằng chữ: " + DAO.ChuyenSoSangChuoi(Double.Parse(Tongmoi.ToString()));
            ResetValuesHang();
            btnHuyhoadon.Enabled = true;
            btnThemhoadon.Enabled = true;
            btnInhoadon.Enabled = true;
        }
    }
}