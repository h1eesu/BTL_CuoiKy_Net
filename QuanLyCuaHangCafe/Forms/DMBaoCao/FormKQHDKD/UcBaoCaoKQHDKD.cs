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

using COMExcel = Microsoft.Office.Interop.Excel;
using System.Data.SqlTypes;
using QuanLyCuaHangCafe;

namespace Form_HDB_HDN
{
    public partial class UcBaoCaoKQHDKD : UserControl
    {
        public UcBaoCaoKQHDKD()
        {
            InitializeComponent();
        }
        private void btnTimkiemHDKD_Click(object sender, EventArgs e)
        {
            DateTime begin=dtpNgaybatdau.Value.Date, end=dtpNgayketthuc.Value.Date.AddDays(1);
            if (begin>=end) { MessageBox.Show("Invalid date range."); return; }
            try {
                var data=DAO.LoadDataToTable(@"SELECT COALESCE(SUM(CONVERT(decimal(38,2),d.SoLuong*d.DonGia)),0) AS Gross,
                    COALESCE(SUM(d.ThanhTien),0) AS Net,
                    COALESCE(SUM(CONVERT(decimal(38,2),d.SoLuong*d.GiaVon)),0) AS Cost
                    FROM dbo.tblChiTietHDB d JOIN dbo.tblHoaDonBan h ON d.MaHDB=h.MaHDB
                    WHERE h.NgayBan>=@begin AND h.NgayBan<@end",DAO.P("@begin",begin),DAO.P("@end",end));
                var row=data.Rows[0];
                decimal gross=Convert.ToDecimal(row["Gross"]), net=Convert.ToDecimal(row["Net"]),cost=Convert.ToDecimal(row["Cost"]);
                txtDTBH.Text=gross.ToString("N0");
                txtCKGTDT.Text=(gross-net).ToString("N0");
                txtDTTVBH.Text=net.ToString("N0");
                txtGVHB.Text=cost.ToString("N0");
                txtLNTT.Text=(net-cost).ToString("N0");
                txtCPTTNDN.Text="N/A"; txtLNST.Text="N/A";
            } catch(Exception ex) { MessageBox.Show(ex.Message,"Report",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }

        private void btnInhoadonHDKD_Click(object sender, EventArgs e)
        {
            // Khởi động chương trình Excel
            COMExcel.Application exApp = new COMExcel.Application();
            COMExcel.Workbook exBook; //Trong 1 chương trình Excel có nhiều Workbook
            COMExcel.Worksheet exSheet; //Trong 1 Workbook có nhiều Worksheet
            COMExcel.Range exRange;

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
            exRange.Range["D2:I2"].Font.ColorIndex = 3; //Màu đỏ
            exRange.Range["D2:I2"].MergeCells = true;
            exRange.Range["D2:I2"].HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Range["D2:I2"].Value = "BÁO CÁO KẾT QUẢ KINH DOANH";

            // Hiển thị khoảng thời gian báo cáo
            exRange = exSheet.Range["D3:I3"];
            exRange.MergeCells = true;
            exRange.HorizontalAlignment = COMExcel.XlHAlign.xlHAlignCenter;
            exRange.Font.Italic = true;
            exRange.Value = $"Từ ngày: {dtpNgaybatdau.Value:dd/MM/yyyy}  đến ngày: {dtpNgayketthuc.Value:dd/MM/yyyy}";
            // biểu  diễn các thông tin của hóa đơn bán
            // Tạo dòng tiêu đề cột chỉ tiêu và giá trị
            exRange = exSheet.Cells[5, 1];
            exRange.Value = "Chỉ tiêu";
            exRange.Font.Bold = true;

            exRange = exSheet.Cells[5, 2];
            exRange.Value = "Số tiền";
            exRange.Font.Bold = true;

            // Ghi dữ liệu từ các textbox
            exSheet.Cells[6, 1].Value = "Doanh thu bán hàng:";
            exSheet.Cells[6, 2].Value = txtDTBH.Text;

            exSheet.Cells[7, 1].Value = "Chiết khấu / Khuyến mãi:";
            exSheet.Cells[7, 2].Value = txtCKGTDT.Text;

            exSheet.Cells[8, 1].Value = "Doanh thu thuần:";
            exSheet.Cells[8, 2].Value = txtDTTVBH.Text;

            exSheet.Cells[9, 1].Value = "Giá vốn hàng bán:";
            exSheet.Cells[9, 2].Value = txtGVHB.Text;

            exSheet.Cells[10, 1].Value = "Lợi nhuận gộp:";
            exSheet.Cells[10, 2].Value = txtLNTT.Text;

            exSheet.Cells[11, 1].Value = "Thuế TNDN (N/A):";
            exSheet.Cells[11, 2].Value = txtCPTTNDN.Text;

            exSheet.Cells[12, 1].Value = "Lợi nhuận sau thuế (N/A):";
            exSheet.Cells[12, 2].Value = txtLNST.Text;

            // Căn chỉnh & kẻ viền
            exRange = exSheet.Range["A5:B12"];
            exRange.Borders.LineStyle = COMExcel.XlLineStyle.xlContinuous;
            exRange.HorizontalAlignment = COMExcel.XlHAlign.xlHAlignLeft;
            exRange.VerticalAlignment = COMExcel.XlVAlign.xlVAlignCenter;
            exRange.Columns.AutoFit();

            exApp.Visible = true;
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}