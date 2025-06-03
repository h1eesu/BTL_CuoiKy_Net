using System;
using sys = System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using chart = System.Windows.Forms.DataVisualization.Charting;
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
            cmbTenSP.SelectedIndex = 0;
        }
        private void clear()
        {
            cmbTenSP.Text = "";
            cmbThoiGian.Text = "";
            panel1.Controls["panelThoiGian"].Controls.Clear();
            dtgBanHang.DataSource = null;
            chartDoanhThu.Series.Clear();
            chartSoLuong.Series.Clear();
        }
        private void LoadDataToCmbTenSP()
        {
            string sql = "SELECT TenSP, MaSP FROM tblSanpham";
            DAO.LoadDataToComboBox(cmbTenSP, sql);
        }
        private void btnTimLai_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void LoadDataToGridView(string sql)
        {
            sys.DataTable dt = DAO.LoadDataToTable(sql);
            dtgBanHang.DataSource = dt;
            dtgBanHang.RowHeadersWidth = 20;
            dtgBanHang.Columns[0].HeaderText = "Thời gian";
            dtgBanHang.Columns[0].Width = 120;
            dtgBanHang.Columns[1].HeaderText = "Tổng hóa đơn";
            dtgBanHang.Columns[1].Width = 100;
            dtgBanHang.Columns[2].HeaderText = "Tổng số lượng";
            dtgBanHang.Columns[2].Width = 100;
            dtgBanHang.Columns[3].HeaderText = "Tổng doanh thu";
            dtgBanHang.Columns[3].Width = 100;
            dtgBanHang.AllowUserToAddRows = false;
            LoadChartDoanhThu();
            LoadChartSoLuong();
        }
        private string QuenryTheoNgay(string TenSP, string NgayBd, string NgayKt)
        {
            string WHERE = "";
            if (TenSP == "Tất cả")
            {
                WHERE += "";
            }
            else if (TenSP != "Tất cả")
            {
                WHERE += $" AND sp.TenSP = N'{TenSP}' ";
            }
            bool start = DateTime.TryParseExact(NgayBd, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime startdate);
            bool end = DateTime.TryParseExact(NgayKt, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime enddate);
            if (startdate > enddate)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (enddate > DateTime.Now.Date || startdate > DateTime.Now.Date)
            {
                MessageBox.Show("Ngày kết thúc không được lớn hơn ngày hiện tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (start && end)
            {
                NgayBd = startdate.ToString("yyyy-MM-dd");
                NgayKt = enddate.ToString("yyyy-MM-dd");
                WHERE += $" AND NgayBan >= '{NgayBd}' AND NgayBan <= '{NgayKt}' ";
            }
            else
            {
                MessageBox.Show("Vui lòng nhập ngày hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            return WHERE;
        }
        private string QuenryTheoThang(string TenSP, string ThangBd, string ThangKt)
        {
            string WHERE = "";
            if (TenSP == "Tất cả")
            {
                WHERE += "";
            }
            else if (!string.IsNullOrWhiteSpace(TenSP) && TenSP != "Tất cả")
            {
                WHERE += $" AND sp.TenSP = N'{TenSP}' ";
            }
            bool start = DateTime.TryParseExact(ThangBd, "MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime startdate);
            bool end = DateTime.TryParseExact(ThangKt, "MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime enddate);
            if (startdate > enddate)
            {
                MessageBox.Show("Tháng bắt đầu không được lớn hơn tháng kết thúc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            DateTime Thanghientai = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            if (enddate > Thanghientai || startdate > Thanghientai)
            {
                MessageBox.Show("Tháng không được lớn hơn tháng hiện tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (start && end)
            {
                DateTime startOfMonth = new DateTime(startdate.Year, startdate.Month, 1);
                DateTime endOfMonth = new DateTime(enddate.Year, enddate.Month, DateTime.DaysInMonth(enddate.Year, enddate.Month));
                string NgayBd = startOfMonth.ToString("yyyy-MM-dd");
                string NgayKt = endOfMonth.ToString("yyyy-MM-dd");
                WHERE += $" AND hdb.NgayBan BETWEEN '{NgayBd}' AND '{NgayKt}' ";
            }
            return WHERE;
        }
        private string QuenryTheoNam(string TenSP, string NamBd, string NamKt)
        {
            string WHERE = "";
            if (TenSP == "Tất cả")
            {
                WHERE += "";
            }
            else if (!string.IsNullOrWhiteSpace(TenSP) && TenSP != "Tất cả")
            {
                WHERE += $" AND sp.TenSP = N'{TenSP}' ";
            }
            bool start = DateTime.TryParseExact(NamBd, "yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime startdate);
            bool end = DateTime.TryParseExact(NamKt, "yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime enddate);
            if (startdate > enddate)
            {
                MessageBox.Show("Năm bắt đầu không được lớn hơn năm kết thúc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (enddate.Year > DateTime.Now.Year || startdate.Year > DateTime.Now.Year)
            {
                MessageBox.Show("Năm không được lớn hơn năm hiện tại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            if (start && end)
            {
                string NgayBd = startdate.ToString("yyyy-01-01");
                string NgayKt = enddate.ToString("yyyy-12-31");
                WHERE += $" AND hdb.NgayBan BETWEEN '{NgayBd}' AND '{NgayKt}' ";
                return WHERE;
            }
            else
            {
                MessageBox.Show("Vui lòng nhập năm hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }
        private string Quenry(string WHERE, string loaiThongKe)
        {
            string group = "", select = "", join = "";

            if (loaiThongKe == "ngay")
            {
                select = "FORMAT(hdb.NgayBan, 'yyyy-MM-dd')";
                group = "CONVERT(date, hdb.NgayBan)";
                if (cmbTenSP.Text != "Tất cả")
                {
                    group += ", sp.TenSP, sp.MaSP";
                    join = "INNER JOIN tblSanpham sp ON sp.MaSP = ct.MaSP";
                }
            }
            else if (loaiThongKe == "thang")
            {
                select = "FORMAT(hdb.NgayBan, 'yyyy-MM')";
                group = "FORMAT(hdb.NgayBan, 'yyyy-MM')";
                if (cmbTenSP.Text != "Tất cả")
                {
                    group += ", sp.TenSP, sp.MaSP";
                    join = "INNER JOIN tblSanpham sp ON sp.MaSP = ct.MaSP";
                }
            }
            else if (loaiThongKe == "nam")
            {
                select = "YEAR(hdb.NgayBan)";
                group = "YEAR(hdb.NgayBan)";
                if (cmbTenSP.Text != "Tất cả")
                {
                    group += ", sp.TenSP, sp.MaSP";
                    join = "INNER JOIN tblSanpham sp ON sp.MaSP = ct.MaSP";
                }
            }
            string sql =
                $"SELECT {select} as Ngay, " +
                "COUNT(DISTINCT(hdb.MaHDB)) as TongHoaDon, " +
                "SUM(ct.Soluong) AS TongSoLuong, " +
                "SUM(ct.Thanhtien*(1-0.01*Khuyenmai)) AS TongDoanhThu " +
                "FROM tblHoadonban hdb " +
                $"INNER JOIN tblChitiethdb ct ON hdb.MaHDB = ct.MaHDB " +
                $"{join} " +
                $"WHERE 1 = 1 {WHERE} " +
                $"GROUP BY {group} " +
                $"ORDER BY {group}";
            return sql;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tenSP = "";
            string ngaybd = "";
            string ngaykt = "";
            string sql = "";
            string where = "";
            switch (cmbThoiGian.SelectedItem.ToString())
            {
                case "Hôm nay":
                    ngaybd = DateTime.Now.Date.ToString("dd/MM/yyyy");
                    ngaykt = DateTime.Now.Date.ToString("dd/MM/yyyy");
                    tenSP = cmbTenSP.Text;
                    where = QuenryTheoNgay(tenSP, ngaybd, ngaykt);
                    if (string.IsNullOrEmpty(where)) return;
                    sql = Quenry(where, "ngay");
                    LoadDataToGridView(sql);
                    break;
                case "Ngày":
                    ngaybd = ((UcNgay)panel1.Controls["panelThoiGian"].Controls["ucNgay"]).maskedNgaybd.Text.Trim();
                    ngaykt = ((UcNgay)panel1.Controls["panelThoiGian"].Controls["ucNgay"]).maskedNgaykt.Text.Trim();
                    tenSP = cmbTenSP.Text;
                    where = QuenryTheoNgay(tenSP, ngaybd, ngaykt);
                    if (string.IsNullOrEmpty(where)) return;
                    sql = Quenry(where, "ngay");
                    LoadDataToGridView(sql);
                    break;
                case "Tháng":
                    ngaybd = ((UcThang)panel1.Controls["panelThoiGian"].Controls["ucThang"]).maskedThangbd.Text.Trim();
                    ngaykt = ((UcThang)panel1.Controls["panelThoiGian"].Controls["ucThang"]).maskedThangkt.Text.Trim();
                    tenSP = cmbTenSP.Text;
                    where = QuenryTheoThang(tenSP, ngaybd, ngaykt);
                    if (string.IsNullOrEmpty(where)) return;
                    sql = Quenry(where, "thang");
                    LoadDataToGridView(sql);
                    break;
                case "Năm":
                    ngaybd = ((UcNam)panel1.Controls["panelThoiGian"].Controls["ucNam"]).maskedNambd.Text.Trim();
                    ngaykt = ((UcNam)panel1.Controls["panelThoiGian"].Controls["ucNam"]).maskedNamkt.Text.Trim();
                    tenSP = cmbTenSP.Text;
                    where = QuenryTheoNam(tenSP, ngaybd, ngaykt);
                    if (string.IsNullOrEmpty(where)) return;
                    sql = Quenry(where, "nam");
                    LoadDataToGridView(sql);
                    break;
            }
            sys.DataTable dt = dtgBanHang.DataSource as sys.DataTable;
            int tongSoLuong = 0;
            decimal tongDoanhThu = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongSoLuong += row.Field<int?>("TongSoLuong") ?? 0;
                tongDoanhThu += row.Field<decimal?>("TongDoanhThu") ?? 0;
            }
            double DT = Convert.ToDouble(tongDoanhThu);
            lblTongSoLuong.Text = "Tổng số lượng: " + tongSoLuong.ToString();
            lblTongDT.Text = "Tổng doanh thu: " + tongDoanhThu.ToString("N0") + " VNĐ";
        }
        private void LoadChartDoanhThu()
        {
            if (dtgBanHang.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để hiển thị biểu đồ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                chartDoanhThu.Series.Clear();
                chartDoanhThu.ChartAreas.Clear();
                chartDoanhThu.Titles.Clear();

                chart.ChartArea chartArea = new chart.ChartArea();
                chartDoanhThu.ChartAreas.Add(chartArea);

                sys.DataTable dataTable = dtgBanHang.DataSource as sys.DataTable;
                if (dataTable != null)
                {
                    DataView dv = new DataView(dataTable);
                    dv.Sort = "TongDoanhThu DESC";
                    sys.DataTable sortedTable = dv.ToTable();

                    sys.DataTable top7 = sortedTable.Clone();
                    for (int i = 0; i < Math.Min(7, sortedTable.Rows.Count); i++)
                    {
                        top7.ImportRow(sortedTable.Rows[i]);
                    }
                    chart.Series s = new chart.Series
                    {
                    Name = "Tổng DT",
                    ChartType = chart.SeriesChartType.Bar,
                    IsValueShownAsLabel = true,   
                    };
                    foreach (DataRow row in top7.Rows)
                    {
                        string ngay = row["Ngay"].ToString();
                        decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                        s.Points.AddXY(ngay, doanhThu);
                    }
                    chartDoanhThu.Series.Add(s);
                    chartDoanhThu.Titles.Add("Biểu đồ top doanh thu");
                }
            }
        }
        private void LoadChartSoLuong()
        {
            if (dtgBanHang.Rows.Count == 0)
            {
                return;
            } 
            else 
            {
                chartSoLuong.Series.Clear();
                chartSoLuong.ChartAreas.Clear();
                chartSoLuong.Titles.Clear();

                chart.ChartArea chartArea = new chart.ChartArea();
                chartSoLuong.ChartAreas.Add(chartArea);

                sys.DataTable dataTable = dtgBanHang.DataSource as sys.DataTable;
                if (dataTable != null)
                {
                    DataView dv = new DataView(dataTable);
                    dv.Sort = "TongSoLuong DESC";
                    sys.DataTable sortedTable = dv.ToTable();

                    sys.DataTable top7 = sortedTable.Clone();
                    for (int i = 0; i < Math.Min(7, sortedTable.Rows.Count); i++)
                    {
                        top7.ImportRow(sortedTable.Rows[i]);
                    }
                    chart.Series s = new chart.Series
                    {
                        Name = "Tổng SL",
                        ChartType = chart.SeriesChartType.Bar,
                        IsValueShownAsLabel = true,
                    };
                    foreach (DataRow row in top7.Rows)
                    {
                        string ngay = row["Ngay"].ToString();
                        int soluong = Convert.ToInt32(row["TongSoLuong"]);
                        s.Points.AddXY(ngay, soluong);
                    }
                    chartSoLuong.Series.Add(s);
                    chartSoLuong.Titles.Add("Biểu đồ top số lượng");
                }
            }
        }
        private void cmbThoiGian_SelectedIndexChanged(object sender, EventArgs e)
        {
            string select = cmbThoiGian.SelectedItem.ToString();
            UserControl uc = null;
            var panel = panel1.Controls["panelThoiGian"] as Panel;
            switch (select)
            {
                case "Hôm nay":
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
                worksheet.Cells[6, 6] = "Sản phẩm: " + cmbTenSP.Text;
                worksheet.Cells[7, 1] = "Thời gian tạo báo cáo: " + DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");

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
                //worksheet.Cells[i+12, 5] = "Tổng số lượng: " + tong.ToString();
                //worksheet.Cells[i + 13, 5] = "Tổng doanh thu: " + tongdt.ToString("N0") + " VNĐ";
                worksheet.Cells[i + 12, 5] = lblTongSoLuong.Text;
                worksheet.Cells[i + 13, 5] = lblTongDT.Text;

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
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                Title = "Lưu file báo cáo Excel",
                FileName = "BaoCaoBanHang.xlsx"
            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ExportDataToExcel(dtgBanHang, saveFileDialog.FileName);
            }
            //ExportDataToExcel(dtgBanHang, "BaoCaoBanHang.xlsx");
        }
    }
}
