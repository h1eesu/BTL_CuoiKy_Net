using System;
using System.Collections.Generic;
using System.ComponentModel;
using DataTable = System.Data.DataTable;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using COMExcel = Microsoft.Office.Interop.Excel;
using System.Data.SqlTypes;
using Microsoft.Office.Interop.Excel;
using System.Collections;

namespace QuanLyCuaHangCafe.Forms.DMHoaDon.FormHoaDonNhap
{
    public partial class UcHoaDonNhap : UserControl
    {
        public UcHoaDonNhap()
        {
            InitializeComponent();
        }

        private void FrmNhaphang_Load(object sender, EventArgs e)
        {
            {
                btnThemhoadonnhap.Enabled = true;
                btnSuahoadonnhap.Enabled = false;
                btnLuuhoadonnhap.Enabled = false;
                btnHuyhoadonnhap.Enabled = false;
                btnInhoadonnhap.Enabled = false;
                txtMahoadonnhap.ReadOnly = true;
                txtTennhanviennhap.ReadOnly = true;
                txtTennhacungcap.ReadOnly = true;
                txtDiachicungcap.ReadOnly = true;
                txtDiachicungcap.ReadOnly = true;// bỏ 1 cái đi đc ko ta
                mskSodienthoaicungcap.ReadOnly = true;
                txtTensanphamnhap.ReadOnly = true;
                txtGianhap.ReadOnly = false; // dòng 55 nếu cần điều chỉnh
                txtThanhtiennhap.ReadOnly = true;
                txtTongtiennhap.ReadOnly = true;
                txtKhuyenmainhap.Text = "0";
                txtTongtiennhap.Text = "0";
                DAO.FillCombo("SELECT MaNCC, TenNCC FROM tblNhacungcap", cboManhacungcap, "MaNCC", "MaNCC"); //TenKH
                cboManhacungcap.SelectedIndex = -1;
                DAO.FillCombo("SELECT MaNV, TenNV FROM tblNhanVien", cboManhanviennhap, "MaNV", "MaNV"); //TenNV
                cboManhanviennhap.SelectedIndex = -1;
                DAO.FillCombo("SELECT MaSP, TenSP FROM tblSanpham", cboMasanphamnhap, "MaSP", "MaSP"); //TenSP
                cboMasanphamnhap.SelectedIndex = -1;
                //Hiển thị thông tin của một hóa đơn được gọi từ form tìm kiếm
                if (txtMahoadonnhap.Text != "")
                {
                    LoadInfoHoaDonNhap();
                    btnHuyhoadonnhap.Enabled = true;
                    btnInhoadonnhap.Enabled = true;
                }
                LoadDataGridView();
            }
        }

        private void LoadInfoHoaDonNhap()
        {
            var data=DAO.LoadDataToTable("SELECT NgayNhap,MaNV,MaNCC,TongTien FROM dbo.tblHoaDonNhap WHERE MaHDN=@id",DAO.P("@id",txtMahoadonnhap.Text));
            if (data.Rows.Count!=1) throw new InvalidOperationException("Invoice not found.");
            var row=data.Rows[0];
            txtNgaynhap.Value=Convert.ToDateTime(row[0]);
            txtNgaynhap.Enabled=false;
            cboManhanviennhap.Enabled=false;
            cboManhacungcap.Enabled=false;
            cboManhanviennhap.SelectedValue=Convert.ToString(row[1]);
            cboManhacungcap.SelectedValue=Convert.ToString(row[2]);
            txtTongtiennhap.Text=Convert.ToDecimal(row[3]).ToString();
            lblBangchunhap.Text=DAO.ChuyenSoSangChuoi(Convert.ToDouble(row[3]));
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

            dgvHoadonnhaphang.DataSource = DAO.LoadDataToTable("SELECT a.MaSP,b.TenSP,a.SoLuong,a.DonGia,a.KhuyenMai,a.ThanhTien FROM dbo.tblChiTietHDN a JOIN dbo.tblSanpham b ON a.MaSP=b.MaSP WHERE a.MaHDN=@id",DAO.P("@id",txtMahoadonnhap.Text));
            dgvHoadonnhaphang.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9);
            dgvHoadonnhaphang.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9, FontStyle.Bold);
            dgvHoadonnhaphang.RowHeadersWidth = 20;
            dgvHoadonnhaphang.Columns[0].HeaderText = "Mã sản phẩm";
            dgvHoadonnhaphang.Columns[1].HeaderText = "Tên sản phẩm";
            dgvHoadonnhaphang.Columns[2].HeaderText = "Số lượng";
            dgvHoadonnhaphang.Columns[3].HeaderText = "Giá nhập gốc";
            dgvHoadonnhaphang.Columns[4].HeaderText = "Khuyến mại";
            dgvHoadonnhaphang.Columns[5].HeaderText = "Thành tiền";
            dgvHoadonnhaphang.Columns[0].Width = 110;
            dgvHoadonnhaphang.Columns[1].Width = 170;
            dgvHoadonnhaphang.Columns[2].Width = 100;
            dgvHoadonnhaphang.Columns[3].Width = 150;
            dgvHoadonnhaphang.Columns[4].Width = 150;
            dgvHoadonnhaphang.Columns[5].Width = 150;
            dgvHoadonnhaphang.AllowUserToAddRows = false;
            dgvHoadonnhaphang.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void cboManhanviennhap_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str;
            if (cboManhanviennhap.Text == "")
                txtTennhanviennhap.Text = "";
            // Khi chọn Mã nhân viên thì tên nhân viên tự động hiện ra
            str = "Select TenNV from tblNhanvien where MaNV =@v0";
            var params5164 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboManhanviennhap.SelectedValue)) };
            txtTennhanviennhap.Text = DAO.GetFieldValues(str, params5164);
        }

        private void cboManhacungcap_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str;
            if (cboManhacungcap.Text == "")
            {
                txtTennhacungcap.Text = "";
                txtDiachicungcap.Text = "";
                mskSodienthoaicungcap.Text = "";
            }
            //Khi chọn Mã khách hàng thì các thông tin của khách hàng sẽ hiện ra
            str = "Select TenNCC from tblNhacungcap where MaNCC = @v0";
            var params5754 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboManhacungcap.SelectedValue)) };
            txtTennhacungcap.Text = DAO.GetFieldValues(str, params5754);
            str = "Select DiaChi from tblNhacungcap where MaNCC = @v0";
            var params5924 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboManhacungcap.SelectedValue)) };
            txtDiachicungcap.Text = DAO.GetFieldValues(str, params5924);
            str = "Select SDT from tblNhacungcap where MaNCC = @v0";
            var params6094 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboManhacungcap.SelectedValue)) };
            mskSodienthoaicungcap.Text = DAO.GetFieldValues(str, params6094);
        }

        private void cboMasanphamnhap_SelectedIndexChanged(object sender, EventArgs e)
        {
            string str;
            if (cboMasanphamnhap.Text == "")
            {
                txtTensanphamnhap.Text = "";
                txtGianhap.Text = "";
            }
            // Khi chọn mã hàng thì các thông tin về hàng hiện ra
            str = "SELECT TenSP FROM tblSanpham WHERE MaSP =@v0";
            var params6620 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboMasanphamnhap.SelectedValue)) };
            txtTensanphamnhap.Text = DAO.GetFieldValues(str, params6620);
            str = "SELECT GiaNhap FROM tblSanpham WHERE MaSP =@v0";
            var params6786 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",Convert.ToString(cboMasanphamnhap.SelectedValue)) };
            txtGianhap.Text = DAO.GetFieldValues(str, params6786);
        }

        // nạp các giá trị control về mặc định
        private void ResetValues()
        {
            //txtMahoadon.Text = "";
            txtNgaynhap.Text = DateTime.Now.ToShortDateString();
            cboManhanviennhap.SelectedIndex = -1;
            txtTennhanviennhap.Text = "";
            cboManhacungcap.SelectedIndex = -1;
            txtTennhacungcap.Text = "";
            txtDiachicungcap.Text = "";
            mskSodienthoaicungcap.Text = "";
            txtTongtiennhap.Text = "0";
            lblBangchunhap.Text = "Bằng chữ: ";
            cboMasanphamnhap.SelectedIndex = -1;
            txtTensanphamnhap.Text = "";
            txtGianhap.Text = "0";
            txtSoluongnhap.Text = "";
            txtKhuyenmainhap.Text = "0";
            txtThanhtiennhap.Text = "0";
        }

        private void ResetValuesHang()
        {
            cboMasanphamnhap.SelectedIndex = -1;
            txtSoluongnhap.Text = "";
            txtKhuyenmainhap.Text = "0";
            txtThanhtiennhap.Text = "0";
        }

        private void btnThemhoadonnhap_Click(object sender, EventArgs e)
        {
            cboManhacungcap.Enabled = true;
            cboManhanviennhap.Enabled = true;
            cboMasanphamnhap.Enabled = true;
            ResetValues();
            btnHuyhoadonnhap.Enabled = false;
            btnLuuhoadonnhap.Enabled = true;
            btnInhoadonnhap.Enabled = false;
            btnThemhoadonnhap.Enabled = false;
            btnSuahoadonnhap.Enabled = false;
            txtNgaynhap.Enabled=true;
            txtMahoadonnhap.Text = DAO.CreateKey("HDN");
            LoadDataGridView();
        }

        private void btnLuuhoadonnhap_Click(object sender, EventArgs e)
        {
            SaveInvoiceLine(false);
        }


        // cập nhập lại số lượng khi số lượng nhập thay đổi
        private void txtSoluongnhap_TextChanged(object sender, EventArgs e)
        {
            decimal qty, unit, discount;
            decimal.TryParse(txtSoluongnhap.Text,out qty);
            decimal.TryParse(txtGianhap.Text,out unit);
            decimal.TryParse(txtKhuyenmainhap.Text,out discount);
            txtThanhtiennhap.Text=Math.Round(qty*unit*(1-discount/100m),2).ToString();
        }


        // cập nhập giá tiền khi giá khuyến mại thay đổi
        private void txtKhuyenmainhap_TextChanged(object sender, EventArgs e)
        {
            decimal qty, unit, discount;
            decimal.TryParse(txtSoluongnhap.Text,out qty);
            decimal.TryParse(txtGianhap.Text,out unit);
            decimal.TryParse(txtKhuyenmainhap.Text,out discount);
            txtThanhtiennhap.Text=Math.Round(qty*unit*(1-discount/100m),2).ToString();
        }

        private void btnInhoadonnhap_Click(object sender, EventArgs e)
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
            exRange.Range["C2:E2"].Value = "HÓA ĐƠN NHẬP HÀNG";
            // Biểu diễn thông tin chung của hóa đơn bán
            sql = "SELECT a.MaHDN, a.NgayNhap, a.TongTien, b.TenNCC, b.DiaChi, b.SDT, c.TenNV FROM tblHoaDonNhap AS a, tblNhacungcap AS b, tblNhanvien AS c WHERE a.MaHDN = @v0 AND a.MaNCC = b.MaNCC AND a.MaNV = c.MaNV";
            var params11730 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMahoadonnhap.Text) };
            tblThongtinHD = DAO.LoadDataToTable(sql, params11730);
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
            sql = "SELECT b.TenSP, a.SoLuong, a.Dongia, a.KhuyenMai, a.ThanhTien FROM tblChiTietHDN AS a , tblSanpham AS b WHERE a.MaHDN = @v0 AND a.MaSP = b.MaSP";
            var params12891 = new System.Data.SqlClient.SqlParameter[] { DAO.P("@v0",txtMahoadonnhap.Text) };
            //sql = "SELECT b.TenSP, a.SoLuong, b.GiaNhap, a.KhuyenMai, a.ThanhTien " +
            //      "FROM tblChiTietHDN AS a , tblSanpham AS b WHERE a.MaHDN = N'" +
            //      txtMahoadonnhap.Text + "' AND a.MaSP = b.MaSP";
            tblThongtinHang = DAO.LoadDataToTable(sql, params12891);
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
            exRange.Range["A2:C2"].Value = "Nhân viên nhập hàng";
            exRange.Range["A6:C6"].MergeCells = true;
            exRange.Range["A6:C6"].Font.Italic = true;
            exRange.Range["A6:C6"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["A6:C6"].Value = tblThongtinHD.Rows[0][6];
            exSheet.Name = "Hóa đơn nhập hàng";
            exApp.Visible = true;
        }

        private void cboMahoadonnhap_DropDown(object sender, EventArgs e)
        {
            DAO.FillCombo("SELECT MaHDN FROM tblHoaDonNhap", cboMahoadonnhap, "MaHDN", "MaHDN");
            cboMahoadonnhap.SelectedIndex = -1;
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            if (cboMahoadonnhap.Text == "")
            {
                MessageBox.Show("Bạn phải chọn một mã hóa đơn để tìm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMahoadonnhap.Focus();
                return;
            }
            txtMahoadonnhap.Text = cboMahoadonnhap.Text;
            LoadInfoHoaDonNhap();
            LoadDataGridView();
            btnHuyhoadonnhap.Enabled = true;
            btnLuuhoadonnhap.Enabled = true;
            btnInhoadonnhap.Enabled = true;
            cboMahoadonnhap.SelectedIndex = -1;
        }

        private void btnHuyhoadonnhap_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancel this invoice?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try {
                InvoiceService.Delete(true,txtMahoadonnhap.Text);
                txtMahoadonnhap.Text = "";
                ResetValues();
                LoadDataGridView();
                btnHuyhoadonnhap.Enabled = false;
                btnInhoadonnhap.Enabled = false;
                btnLuuhoadonnhap.Enabled = false;
                btnSuahoadonnhap.Enabled = false;
                btnThemhoadonnhap.Enabled = true;
            } catch(Exception ex) { MessageBox.Show(ex.Message,"Database",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }

        private void dgvHoadonnhaphang_DoubleClick(object sender, EventArgs e)
        {
            if (dgvHoadonnhaphang.CurrentRow == null || dgvHoadonnhaphang.CurrentRow.IsNewRow) return;
            if (MessageBox.Show("Remove this item?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try {
                InvoiceService.Delete(true,txtMahoadonnhap.Text,Convert.ToString(dgvHoadonnhaphang.CurrentRow.Cells[0].Value));
                LoadInfoHoaDonNhap();
                LoadDataGridView();
                ResetValuesHang();
                cboMasanphamnhap.Enabled = true;
                btnLuuhoadonnhap.Enabled = true;
                btnSuahoadonnhap.Enabled = false;
            } catch(Exception ex) { MessageBox.Show(ex.Message,"Database",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }

        // hàm gọi số lượng và giá nhập hiện tại
        public (decimal soluongTon, decimal gianhapCu) LaySoLuongVaGiaNhap(string masp)
        {
            decimal soluongTon = 0;
            decimal gianhapCu = 0;

            string connectionString = DAO.connectionString; // giả sử bạn lưu chuỗi kết nối ở đây
            string sql = "SELECT SoLuong, GiaNhap FROM tblSanPham WHERE MaSP = @masp";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@masp", masp);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        soluongTon = reader["SoLuong"] != DBNull.Value ? Convert.ToDecimal(reader["SoLuong"]) : 0;
                        gianhapCu = reader["GiaNhap"] != DBNull.Value ? Convert.ToDecimal(reader["GiaNhap"]) : 0;
                    }
                }
            }

            return (soluongTon, gianhapCu);
        }
        private void txtSoluongnhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt32(e.KeyChar) == 8))
                e.Handled = false;
            else e.Handled = true;
        }

        private void txtKhuyenmainhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt32(e.KeyChar) == 8))
                e.Handled = false;
            else e.Handled = true;
        }
        private void txtGianhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt32(e.KeyChar) == 8))
                e.Handled = false;
            else e.Handled = true;
        }

        private void txtGianhap_TextChanged(object sender, EventArgs e)
        {
            decimal qty, unit, discount;
            decimal.TryParse(txtSoluongnhap.Text,out qty);
            decimal.TryParse(txtGianhap.Text,out unit);
            decimal.TryParse(txtKhuyenmainhap.Text,out discount);
            txtThanhtiennhap.Text=Math.Round(qty*unit*(1-discount/100m),2).ToString();
        }

        private void btnBoquanhap_Click(object sender, EventArgs e)
        {
            ResetValuesHang();
            cboMasanphamnhap.Enabled=true;
            btnSuahoadonnhap.Enabled=false;
            btnLuuhoadonnhap.Enabled=!string.IsNullOrWhiteSpace(txtMahoadonnhap.Text);
            btnThemhoadonnhap.Enabled=true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SaveInvoiceLine(true);
        }

        private void dgvHoadonnhaphang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoadonnhaphang.CurrentRow != null && !dgvHoadonnhaphang.CurrentRow.IsNewRow)
            {
                cboMasanphamnhap.SelectedValue = dgvHoadonnhaphang.CurrentRow.Cells[0].Value.ToString();
                txtGianhap.Text = dgvHoadonnhaphang.CurrentRow.Cells[3].Value.ToString();
                txtSoluongnhap.Text = dgvHoadonnhaphang.CurrentRow.Cells[2].Value.ToString();
                txtKhuyenmainhap.Text = dgvHoadonnhaphang.CurrentRow.Cells[4].Value.ToString();

                // chặn sửa thông tin
                cboManhacungcap.Enabled = false;
                cboManhanviennhap.Enabled = false;
                cboMasanphamnhap.Enabled = false;
                btnLuuhoadonnhap.Enabled = false;
                btnSuahoadonnhap.Enabled = true;
            }
        }

        private void SaveInvoiceLine(bool edit)
        {
            try
            {
                int qty;
                decimal price, discount;
                if (!int.TryParse(txtSoluongnhap.Text, out qty) || !decimal.TryParse(txtGianhap.Text, out price) ||
                    !decimal.TryParse(txtKhuyenmainhap.Text, out discount))
                    throw new InvalidOperationException("Invalid quantity, price or discount.");
                InvoiceService.Save(true,edit,txtMahoadonnhap.Text,txtNgaynhap.Value,
                    Convert.ToString(cboManhanviennhap.SelectedValue),Convert.ToString(cboManhacungcap.SelectedValue),
                    Convert.ToString(cboMasanphamnhap.SelectedValue),qty,price,discount);
                LoadInfoHoaDonNhap();
                LoadDataGridView();
                ResetValuesHang();
                cboMasanphamnhap.Enabled = true;
                cboManhanviennhap.Enabled = false;
                cboManhacungcap.Enabled = false;
                btnLuuhoadonnhap.Enabled = true;
                btnSuahoadonnhap.Enabled = false;
                btnThemhoadonnhap.Enabled = true;
                btnHuyhoadonnhap.Enabled = true;
                btnInhoadonnhap.Enabled = true;
            }
            catch(Exception ex) { MessageBox.Show(ex.Message,"Database",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }
    }
}