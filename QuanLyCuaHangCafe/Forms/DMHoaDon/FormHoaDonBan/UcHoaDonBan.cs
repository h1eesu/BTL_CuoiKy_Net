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
using System.Collections;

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

            dgvHoadonbanhang.DataSource = DAO.LoadDataToTable("SELECT a.MaSP,b.TenSP,a.SoLuong,a.DonGia,a.KhuyenMai,a.ThanhTien FROM dbo.tblChiTietHDB a JOIN dbo.tblSanpham b ON a.MaSP=b.MaSP WHERE a.MaHDB=@id",DAO.P("@id",txtMahoadon.Text));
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
            var data=DAO.LoadDataToTable("SELECT NgayBan,MaNV,MaKH,TongTien FROM dbo.tblHoaDonBan WHERE MaHDB=@id",DAO.P("@id",txtMahoadon.Text));
            if (data.Rows.Count!=1) throw new InvalidOperationException("Invoice not found.");
            var row=data.Rows[0];
            txtNgayban.Value=Convert.ToDateTime(row[0]);
            txtNgayban.Enabled=false;
            cboManhanvien.Enabled=false;
            cboMakhachhang.Enabled=false;
            cboManhanvien.SelectedValue=Convert.ToString(row[1]);
            cboMakhachhang.SelectedValue=Convert.ToString(row[2]);
            txtTongtien.Text=Convert.ToDecimal(row[3]).ToString();
            lblBangchu.Text=DAO.ChuyenSoSangChuoi(Convert.ToDouble(row[3]));
        }
        private void cmbManhanvien_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str;
            if (cboManhanvien.Text == "")
                txtTennhanvien.Text = "";
            // Khi chọn Mã nhân viên thì tên nhân viên tự động hiện ra
            str = "Select TenNV from tblNhanvien where MaNV =@v0";
            var params5651 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboManhanvien.SelectedValue)) };
            txtTennhanvien.Text = DAO.GetFieldValues(str, params5651);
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
            txtNgayban.Enabled=true;
            txtMahoadon.Text = DAO.CreateKey("HDB");
            LoadDataGridView();
        }

        // nạp các giá trị control về mặc định
        private void ResetValues()
        {
            //txtMahoadon.Text = "";
            txtNgayban.Text = DateTime.Now.ToShortDateString();
            cboManhanvien.SelectedIndex = -1;
            txtTennhanvien.Text = "";
            cboMakhachhang.SelectedIndex = -1;
            txtTenkhachhang.Text = "";
            txtDiachi.Text = "";
            mskSodienthoai.Text = "";
            txtTongtien.Text = "0";
            lblBangchu.Text = "Bằng chữ: ";
            cboMasanpham.SelectedIndex = -1;
            txtTensanpham.Text = "";
            txtGiaban.Text = "0";
            txtSoluong.Text = "";
            txtKhuyenmai.Text = "0";
            txtThanhtien.Text = "0";
        }
        private void btnLuuhoadon_Click(object sender, EventArgs e)
        {
            SaveInvoiceLine(false);
        }

        private void ResetValuesHang()
        {
            cboMasanpham.SelectedIndex = -1;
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
            str = "SELECT TenSP FROM tblSanpham WHERE MaSP =@v0";
            var params7739 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboMasanpham.SelectedValue)) };
            txtTensanpham.Text = DAO.GetFieldValues(str, params7739);
            str = "SELECT GiaBan FROM tblSanpham WHERE MaSP =@v0";
            var params7897 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboMasanpham.SelectedValue)) };
            txtGiaban.Text = DAO.GetFieldValues(str, params7897);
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
            str = "Select TenKH from tblKhachhang where MaKH = @v0";
            var params8456 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboMakhachhang.SelectedValue)) };
            txtTenkhachhang.Text = DAO.GetFieldValues(str, params8456);
            str = "Select DiaChi from tblKhachhang where MaKH = @v0";
            var params8621 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboMakhachhang.SelectedValue)) };
            txtDiachi.Text = DAO.GetFieldValues(str, params8621);
            str = "Select SDT from tblKhachhang where MaKH = @v0";
            var params8781 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboMakhachhang.SelectedValue)) };
            mskSodienthoai.Text = DAO.GetFieldValues(str, params8781);
        }

        private void txtSoluong_TextChanged(object sender, EventArgs e)
        {
            decimal qty, unit, discount;
            decimal.TryParse(txtSoluong.Text,out qty);
            decimal.TryParse(txtGiaban.Text,out unit);
            decimal.TryParse(txtKhuyenmai.Text,out discount);
            txtThanhtien.Text=Math.Round(qty*unit*(1-discount/100m),2).ToString();
        }

        private void txtKhuyenmai_TextChanged(object sender, EventArgs e)
        {
            decimal qty, unit, discount;
            decimal.TryParse(txtSoluong.Text,out qty);
            decimal.TryParse(txtGiaban.Text,out unit);
            decimal.TryParse(txtKhuyenmai.Text,out discount);
            txtThanhtien.Text=Math.Round(qty*unit*(1-discount/100m),2).ToString();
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
            sql = "SELECT a.MaHDB, a.NgayBan, a.TongTien, b.TenKH, b.DiaChi, b.SDT, c.TenNV FROM tblHoaDonBan AS a, tblKhachhang AS b, tblNhanvien AS c WHERE a.MaHDB = @v0 AND a.MaKH = b.MaKH AND a.MaNV = c.MaNV";
            var params12129 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMahoadon.Text) };
            tblThongtinHD = DAO.LoadDataToTable(sql, params12129);
            exRange.Range["B6:C9"].Font.Size = 12;
            exRange.Range["B6:B6"].Value = "Mã hóa đơn:";
            exRange.Range["C6:E6"].MergeCells = true;
            exRange.Range["C6:E6"].Value = tblThongtinHD.Rows[0][0].ToString();
            exRange.Range["B7:B7"].Value = "Khách hàng:";
            exRange.Range["C7:E7"].MergeCells = true;
            exRange.Range["C7:E7"].Value = tblThongtinHD.Rows[0][3].ToString();
            exRange.Range["B8:B8"].Value = "Địa chỉ:";
            exRange.Range["C8:E8"].MergeCells = true;
            exRange.Range["C8:E8"].Value = tblThongtinHD.Rows[0][4].ToString();
            exRange.Range["B9:B9"].Value = "Điện thoại:";
            exRange.Range["C9:E9"].MergeCells = true;
            exRange.Range["C9:E9"].Value = tblThongtinHD.Rows[0][5].ToString();
            //Lấy thông tin các mặt hàng
            sql = "SELECT b.TenSP, a.SoLuong, a.DonGia, a.KhuyenMai, a.ThanhTien FROM tblChiTietHDB AS a , tblSanpham AS b WHERE a.MaHDB = @v0 AND a.MaSP = b.MaSP";
            var params13280 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMahoadon.Text) };
            tblThongtinHang = DAO.LoadDataToTable(sql, params13280);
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
            if (MessageBox.Show("Cancel this invoice?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try {
                InvoiceService.Delete(false,txtMahoadon.Text);
                txtMahoadon.Text = "";
                ResetValues();
                LoadDataGridView();
                btnHuyhoadon.Enabled = false;
                btnInhoadon.Enabled = false;
                btnLuuhoadon.Enabled = false;
                btnSuahoadon.Enabled = false;
                btnThemhoadon.Enabled = true;
            } catch(Exception ex) { MessageBox.Show(ex.Message,"Database",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }


        // tự động xóa một bản ghi khi click đúp chuột
        private void dgvHoadonbanhang_DoubleClick(object sender, EventArgs e)
        {
            if (dgvHoadonbanhang.CurrentRow == null || dgvHoadonbanhang.CurrentRow.IsNewRow) return;
            if (MessageBox.Show("Remove this item?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try {
                InvoiceService.Delete(false,txtMahoadon.Text,Convert.ToString(dgvHoadonbanhang.CurrentRow.Cells[0].Value));
                LoadInfoHoaDon();
                LoadDataGridView();
                ResetValuesHang();
                cboMasanpham.Enabled = true;
                btnLuuhoadon.Enabled = true;
                btnSuahoadon.Enabled = false;
            } catch(Exception ex) { MessageBox.Show(ex.Message,"Database",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }

        private void txtMahoadon_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvHoadonbanhang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoadonbanhang.CurrentRow != null && !dgvHoadonbanhang.CurrentRow.IsNewRow)
            {
                cboMasanpham.SelectedValue = dgvHoadonbanhang.CurrentRow.Cells[0].Value.ToString();
                txtGiaban.Text = dgvHoadonbanhang.CurrentRow.Cells[3].Value.ToString();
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
            ResetValuesHang();
            cboMasanpham.Enabled=true;
            btnSuahoadon.Enabled=false;
            btnLuuhoadon.Enabled=!string.IsNullOrWhiteSpace(txtMahoadon.Text);
            btnThemhoadon.Enabled=true;
        }

        private void btnSuahoadon_Click(object sender, EventArgs e)
        {
            SaveInvoiceLine(true);
        }

        private void SaveInvoiceLine(bool edit)
        {
            try
            {
                int qty;
                decimal price, discount;
                if (!int.TryParse(txtSoluong.Text, out qty) || !decimal.TryParse(txtGiaban.Text, out price) ||
                    !decimal.TryParse(txtKhuyenmai.Text, out discount))
                    throw new InvalidOperationException("Invalid quantity, price or discount.");
                InvoiceService.Save(false,edit,txtMahoadon.Text,txtNgayban.Value,
                    Convert.ToString(cboManhanvien.SelectedValue),Convert.ToString(cboMakhachhang.SelectedValue),
                    Convert.ToString(cboMasanpham.SelectedValue),qty,price,discount);
                LoadInfoHoaDon();
                LoadDataGridView();
                ResetValuesHang();
                cboMasanpham.Enabled = true;
                cboManhanvien.Enabled = false;
                cboMakhachhang.Enabled = false;
                btnLuuhoadon.Enabled = true;
                btnSuahoadon.Enabled = false;
                btnThemhoadon.Enabled = true;
                btnHuyhoadon.Enabled = true;
                btnInhoadon.Enabled = true;
            }
            catch(Exception ex) { MessageBox.Show(ex.Message,"Database",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }
    }
}