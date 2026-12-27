using System;
using sys = System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using chart = System.Windows.Forms.DataVisualization.Charting;
using Microsoft.Office.Interop.Excel;
using QuanLyCuaHangCafe.Forms.UcUtils;
using Excel = Microsoft.Office.Interop.Excel;
using System.Data;

namespace QuanLyCuaHangCafe.Forms.DMBaoCao.FormBanHang
{
    public partial class UcBanHang : UserControl
    {
        public UcBanHang()
        {
            InitializeComponent();
        }
        private void UcBanHang_Load(object sender, EventArgs e)
        {
            clear();
            LoadDataToCmbTenSP();
            cmbThoiGian.SelectedIndex = 0;
            if (cmbTenSP.Items.Count > 0)
            {
                cmbTenSP.SelectedIndex = 0;
            }
            else
            {
                cmbTenSP.SelectedIndex = -1;
            }
        }
        private void clear()
        {
            cmbTenSP.Text = "";
            cmbThoiGian.SelectedIndex = -1;
            panel1.Controls["panelThoiGian"].Controls.Clear();
            dtgBanHang.DataSource = null;
            chartDoanhThu.Series.Clear();
            chartSoLuong.Series.Clear();
        }
        private void LoadDataToCmbTenSP()
        {
            DAO.LoadDataToComboBox(cmbTenSP,"SELECT N'Tất cả' AS TenSP, CAST('' AS varchar(10)) AS MaSP UNION ALL SELECT TenSP,MaSP FROM dbo.tblSanpham");
            cmbTenSP.DropDownStyle=ComboBoxStyle.DropDownList;
        }
        private void btnTimLai_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void LoadDataToGridView(string sql, params SqlParameter[] parameters)
        {
            sys.DataTable dt = DAO.LoadDataToTable(sql,parameters);
            dtgBanHang.DataSource = dt;
            dtgBanHang.RowHeadersWidth = 20;
            dtgBanHang.Columns[0].HeaderText = "Mã SP";
            dtgBanHang.Columns[0].Width = 70;
            dtgBanHang.Columns[1].HeaderText = "Tên SP";
            dtgBanHang.Columns[1].Width = 150;
            dtgBanHang.Columns[2].HeaderText = "Đã bán";
            dtgBanHang.Columns[2].Width = 70;
            dtgBanHang.Columns[3].HeaderText = "Doanh thu";
            dtgBanHang.Columns[3].Width = 100;
            dtgBanHang.AllowUserToAddRows = false;
            LoadChartDoanhThu();
            LoadChartSoLuong();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime begin=DateTime.Today, end=DateTime.Today.AddDays(1);
                var culture=System.Globalization.CultureInfo.InvariantCulture;
                var panel=panel1.Controls["panelThoiGian"];
                switch (Convert.ToString(cmbThoiGian.SelectedItem))
                {
                    case "Hôm nay": break;
                    case "Ngày":
                        var d=(UcNgay)panel.Controls["ucNgay"];
                        begin=DateTime.ParseExact(d.maskedNgaybd.Text.Trim(),"dd/MM/yyyy",culture);
                        end=DateTime.ParseExact(d.maskedNgaykt.Text.Trim(),"dd/MM/yyyy",culture).AddDays(1);
                        break;
                    case "Tháng":
                        var m=(UcThang)panel.Controls["ucThang"];
                        begin=DateTime.ParseExact(m.maskedThangbd.Text.Trim(),"MM/yyyy",culture);
                        end=DateTime.ParseExact(m.maskedThangkt.Text.Trim(),"MM/yyyy",culture).AddMonths(1);
                        break;
                    case "Năm":
                        var y=(UcNam)panel.Controls["ucNam"];
                        begin=new DateTime(int.Parse(y.maskedNambd.Text.Trim()),1,1);
                        end=new DateTime(int.Parse(y.maskedNamkt.Text.Trim()),1,1).AddYears(1);
                        break;
                    case "Tuần":
                        begin=DateTime.Today.AddDays(-((int)DateTime.Today.DayOfWeek+6)%7);
                        end=begin.AddDays(7); break;
                    default: throw new InvalidOperationException("Select a valid time range.");
                }
                if(begin>=end) throw new InvalidOperationException("Invalid date range.");
                string product=Convert.ToString(cmbTenSP.SelectedValue);
                LoadDataToGridView(@"SELECT ct.MaSP,sp.TenSP,SUM(CONVERT(bigint,ct.SoLuong)) AS TongSoLuong,SUM(ct.ThanhTien) AS TongDoanhThu
                  FROM dbo.tblHoaDonBan h JOIN dbo.tblChiTietHDB ct ON h.MaHDB=ct.MaHDB JOIN dbo.tblSanpham sp ON sp.MaSP=ct.MaSP
                  WHERE h.NgayBan>=@begin AND h.NgayBan<@end AND (@sp='' OR ct.MaSP=@sp)
                  GROUP BY ct.MaSP,sp.TenSP",DAO.P("@begin",begin),DAO.P("@end",end),DAO.P("@sp",product));
                var dt=(System.Data.DataTable)dtgBanHang.DataSource;
                long qty=0; decimal amount=0;
                foreach(System.Data.DataRow row in dt.Rows) {qty+=Convert.ToInt64(row["TongSoLuong"]); amount+=Convert.ToDecimal(row["TongDoanhThu"]);}
                lblTongSoLuong.Text="Tổng số lượng: "+qty;
                lblTongDT.Text="Tổng doanh thu: "+amount.ToString("N0")+" VND";
                lblChu.Text=DAO.ChuyenSoSangChuoi(Convert.ToDouble(amount));
            }
            catch(Exception ex) {MessageBox.Show(ex.Message,"Report",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
        }
        private void LoadChartDoanhThu()
        {
            if (dtgBanHang.Rows.Count == 0)
            {
                chartDoanhThu.Series.Clear();
                return;
            }
            else
            {
                chartDoanhThu.Series.Clear();
                chartDoanhThu.ChartAreas.Clear();
                chartDoanhThu.Titles.Clear();
                chart.ChartArea chartArea = new chart.ChartArea();
                chartDoanhThu.ChartAreas.Add(chartArea);

                chart.Series s = new chart.Series
                {
                    Name = "Tổng DT",
                    ChartType = chart.SeriesChartType.Bar,
                    IsValueShownAsLabel = true,
                    XValueMember = "TenSP",
                    YValueMembers = "TongDoanhThu"
                };
                sys.DataTable dataTable = dtgBanHang.DataSource as sys.DataTable;
                if (dataTable != null)
                {

                    sys.DataView dv = new sys.DataView(dataTable);
                    dv.Sort = "TongDoanhThu DESC";
                    sys.DataTable sortedTable = dv.ToTable();
                    sys.DataTable top7 = sortedTable.Clone();
                    for (int i = 0; i < Math.Min(7, sortedTable.Rows.Count); i++)
                    {
                        top7.ImportRow(sortedTable.Rows[i]);
                    }
                    chartDoanhThu.DataSource = top7;
                    chartDoanhThu.Series.Add(s);
                    chartDoanhThu.Titles.Add("Biểu đồ top doanh thu");
                    chartDoanhThu.DataBind();
                }
            }
        }
        private void LoadChartSoLuong()
        {
            {
                chartSoLuong.Series.Clear();
                chartSoLuong.ChartAreas.Clear();
                chartSoLuong.Titles.Clear();
                chartSoLuong.ChartAreas.Clear();
                chartSoLuong.ChartAreas.Add(new chart.ChartArea());
                chart.Series s = new chart.Series
                {
                    Name = "Tổng SL",
                    ChartType = chart.SeriesChartType.Bar,
                    IsValueShownAsLabel = true,
                    XValueMember = "TenSP",
                    YValueMembers = "TongSoLuong"
                };
                sys.DataTable dt = dtgBanHang.DataSource as sys.DataTable;
                if(dt != null)
                {
                    sys.DataView dv = new sys.DataView(dt);
                    dv.Sort = "TongSoLuong DESC";
                    sys.DataTable sortedTable = dv.ToTable();
                    sys.DataTable top7 = sortedTable.Clone();
                    for (int i = 0; i < Math.Min(7, sortedTable.Rows.Count); i++)
                    {
                        top7.ImportRow(sortedTable.Rows[i]);
                    }
                    chartSoLuong.DataSource = top7;
                    chartSoLuong.Series.Add(s);
                    chartSoLuong.Titles.Add("Biểu đồ top số lượng");
                    chartSoLuong.DataBind();
                }    
            }
        }
        private void cmbThoiGian_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbThoiGian.SelectedItem == null) return;
            string select = cmbThoiGian.SelectedItem.ToString();
            UserControl uc = null;
            var panel = panel1.Controls["panelThoiGian"] as Panel;
            switch (select)
            {
                case "Hôm nay":
                    panel.Controls.Clear();
                    break;
                case "Ngày":
                    uc = new UcNgay();
                    DAO.LoadPanel(uc, panel);
                    break;
                case "Tuần":
                    break;
                case "Tháng":
                    uc = new UcThang();
                    DAO.LoadPanel(uc, panel);
                    break;
                case "Năm":
                    uc = new UcNam();
                    DAO.LoadPanel(uc, panel);
                    break;
                default:
                    MessageBox.Show("Vui lòng chọn thời gian hợp lệ.");
                    return;
            }
        }
        private void ExportDataToExcel(DataGridView dgv, string fileName)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = workbook.Sheets[1];
                worksheet = (Excel.Worksheet)workbook.ActiveSheet;
                worksheet.Name = "Báo cáo";
                worksheet.Cells[1, 1] = "Cửa hàng coffee";
                worksheet.Cells[1, 1].Font.Color = Color.Blue;
                worksheet.Cells[2, 1] = "Địa chỉ: ";
                worksheet.Cells[2, 1].Font.Color = Color.Blue;
                worksheet.Cells[3, 1] = "Số điện thoại: ";
                worksheet.Cells[3, 1].Font.Color = Color.Blue;

                Excel.Range mergeRange = worksheet.Range[worksheet.Cells[5, 1], worksheet.Cells[5, 8]];
                mergeRange.Merge();
                mergeRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                mergeRange.Value = "BÁO CÁO BÁN HÀNG";
                mergeRange.Font.Bold = true;
                mergeRange.Font.Size = 16;
                mergeRange.Font.Color = Color.Red;
                mergeRange.Interior.Color = Color.Yellow;

                worksheet.Cells[6, 1] = "Báo cáo theo: " + cmbThoiGian.Text;
                string baseText = worksheet.Cells[6, 1].Value?.ToString() ?? "";
                switch (cmbThoiGian.Text)
                {
                    case "Hôm nay":
                        worksheet.Cells[6, 1] = baseText + " - " + DateTime.Now.ToString("dd/MM/yyyy");
                        break;
                    case "Ngày":
                        worksheet.Cells[6, 1] = baseText + " - Từ " + ((UcNgay)panel1.Controls["panelThoiGian"].Controls["ucNgay"]).maskedNgaybd.Text.Trim() + " đến " + ((UcNgay)panel1.Controls["panelThoiGian"].Controls["ucNgay"]).maskedNgaykt.Text.Trim();
                        break;
                    case "Tháng":
                        worksheet.Cells[6, 1] = baseText + " - Từ " + ((UcThang)panel1.Controls["panelThoiGian"].Controls["ucThang"]).maskedThangbd.Text.Trim() + " đến " + ((UcThang)panel1.Controls["panelThoiGian"].Controls["ucThang"]).maskedThangkt.Text.Trim();
                        break;
                    case "Năm":
                        worksheet.Cells[6, 1] = baseText + " - Từ " + ((UcNam)panel1.Controls["panelThoiGian"].Controls["ucNam"]).maskedNambd.Text.Trim() + " đến " + ((UcNam)panel1.Controls["panelThoiGian"].Controls["ucNam"]).maskedNamkt.Text.Trim();
                        break;
                }
                worksheet.Cells[7, 1] = "Ngày tạo báo cáo: " + DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");

                worksheet.Cells[9, 2] = "STT";
                worksheet.Cells[9, 2].Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                worksheet.Cells[9, 2].Borders.Weight = Excel.XlBorderWeight.xlThin;
                worksheet.Cells[9, 2].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                worksheet.Cells[9, 2].Interior.Color = Color.LightYellow;
                worksheet.Cells[9, 2].Font.Bold = true;
                worksheet.Cells[9, 2].Font.Size = 12;
                int i, j;
                for (i = 1; i <= dgv.Columns.Count; i++)
                {
                    worksheet.Cells[9, i + 2] = dgv.Columns[i - 1].HeaderText;
                    worksheet.Cells[9, i + 2].Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    worksheet.Cells[9, i + 2].Borders.Weight = Excel.XlBorderWeight.xlThin;
                    worksheet.Cells[9, i + 2].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Cells[9, i + 2].Interior.Color = Color.LightYellow;
                    worksheet.Cells[9, i + 2].Font.Bold = true;
                    worksheet.Cells[9, i + 2].Font.Size = 12;
                }
                int tong = 0, tongdt = 0;
                for (i = 0; i < dgv.Rows.Count; i++)
                {
                    worksheet.Cells[i + 10, 2].Value = i + 1;
                    worksheet.Cells[i + 10, 2].Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    worksheet.Cells[i + 10, 2].Borders.Weight = Excel.XlBorderWeight.xlThin;
                    worksheet.Cells[i + 10, 2].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                    worksheet.Cells[i + 10, 2].Font.Size = 12;
                    tong += Convert.ToInt32(dgv.Rows[i].Cells[2].Value ?? 0);
                    tongdt += Convert.ToInt32(dgv.Rows[i].Cells[3].Value ?? 0);
                    for (j = 0; j < dgv.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 10, j + 3] = dgv.Rows[i].Cells[j].Value?.ToString();
                        worksheet.Cells[i + 10, j + 3].Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                        worksheet.Cells[i + 10, j + 3].Borders.Weight = Excel.XlBorderWeight.xlThin;
                        worksheet.Cells[i + 10, j + 3].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                        worksheet.Cells[i + 10, j + 3].Font.Size = 12;
                        worksheet.Cells[i + 10, j + 3].EntireColumn.AutoFit();
                    }
                }
                worksheet.Cells[i+12, 5] = "Tổng số lượng: " + tong.ToString();
                worksheet.Cells[i+13, 5] = "Tổng doanh thu: " + tongdt.ToString("N0") + " VNĐ";
                workbook.SaveAs(fileName);
                //workbook.Close();
                //excelApp.Quit();
                excelApp.Visible = true;
                MessageBox.Show("Xuất dữ liệu ra Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnIn_Click(object sender, EventArgs e)
        {
            //SaveFileDialog saveFileDialog = new SaveFileDialog
            //{
            //    Filter = "Excel Workbook|*.xlsx",
            //    Title = "Lưu file báo cáo Excel",
            //    FileName = "BaoCaoBanHang.xlsx"
            //};
            //if (saveFileDialog.ShowDialog() == DialogResult.OK)
            //{
            //    ExportDataToExcel(dtgBanHang, saveFileDialog.FileName);
            //}
            ExportDataToExcel(dtgBanHang, "BaoCaoBanHang.xlsx");
        }
    }
}
