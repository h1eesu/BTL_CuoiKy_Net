using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyCuaHangCafe.Forms.UcUtils;
using Excel = Microsoft.Office.Interop.Excel;

namespace QuanLyCuaHangCafe.Forms.DMBaoCao.FormNhapHang
{
    public partial class UcNhapHang : UserControl
    {
        public UcNhapHang()
        {
            InitializeComponent();
        }
        private void UcNhapHang_Load(object sender, EventArgs e)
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
            dtgNhapHang.DataSource = null;
            chartChiPhi.Series.Clear();
            chartSoLuong.Series.Clear();
        }
        private void LoadDataToCmbTenSP()
        {
            string sql = "SELECT TenSP FROM tblSanpham";
            DAO.LoadDataToComboBox(cmbTenSP, sql);
        }
        private void btnTImLai_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void LoadDataToGridView(string sql)
        {
            DataTable dt = DAO.LoadDataToTable(sql);
            dtgNhapHang.DataSource = dt;
            dtgNhapHang.RowHeadersWidth = 20;
            dtgNhapHang.Columns[0].HeaderText = "Mã SP";
            dtgNhapHang.Columns[0].Width = 70;
            dtgNhapHang.Columns[1].HeaderText = "Tên SP";
            dtgNhapHang.Columns[1].Width = 150;
            dtgNhapHang.Columns[2].HeaderText = "Đã nhập";
            dtgNhapHang.Columns[2].Width = 80;
            dtgNhapHang.Columns[3].HeaderText = "Chi phí";
            dtgNhapHang.Columns[3].Width = 100;
            dtgNhapHang.AllowUserToAddRows = false;
            LoadChartChiPhi();
            LoadChartSoLuong();
        }
        private void LoadChartChiPhi()
        {
            if (dtgNhapHang.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để hiển thị biểu đồ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                chartChiPhi.Series.Clear();
                chartChiPhi.ChartAreas.Clear();
                chartChiPhi.Titles.Clear();
                ChartArea chartArea = new ChartArea();
                chartChiPhi.ChartAreas.Add(chartArea);

                Series s = new Series
                {
                    Name = "Tổng CP",
                    ChartType = SeriesChartType.Bar,
                    IsValueShownAsLabel = true,
                    XValueMember = "TenSP",
                    YValueMembers = "TongChiPhi"
                };
                DataTable dataTable = dtgNhapHang.DataSource as DataTable;
                if (dataTable != null)
                {

                    DataView dv = new DataView(dataTable);
                    dv.Sort = "TongChiPhi DESC";
                    DataTable sortedTable = dv.ToTable();
                    DataTable top7 = sortedTable.Clone();
                    for (int i = 0; i < Math.Min(7, sortedTable.Rows.Count); i++)
                    {
                        top7.ImportRow(sortedTable.Rows[i]);
                    }
                    chartChiPhi.DataSource = top7;
                    chartChiPhi.Series.Add(s);
                    chartChiPhi.Titles.Add("Biểu đồ top chi phí");
                    chartChiPhi.DataBind();
                }
            }
        }
        private void LoadChartSoLuong()
        {
            if (dtgNhapHang.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để hiển thị biểu đồ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else
            {
                chartSoLuong.Series.Clear();
                chartSoLuong.ChartAreas.Clear();
                chartSoLuong.Titles.Clear();
                chartSoLuong.ChartAreas.Clear();
                chartSoLuong.ChartAreas.Add(new ChartArea());
                Series s = new Series
                {
                    Name = "Tổng SL",
                    ChartType = SeriesChartType.Bar,
                    IsValueShownAsLabel = true,
                    XValueMember = "TenSP",
                    YValueMembers = "TongSoLuong"
                };
                DataTable dt = dtgNhapHang.DataSource as DataTable;
                if (dt != null)
                {
                    DataView dv = new DataView(dt);
                    dv.Sort = "TongSoLuong DESC";
                    DataTable sortedTable = dv.ToTable();
                    DataTable top7 = sortedTable.Clone();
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
            DateTime startdate, enddate;
            bool start = DateTime.TryParseExact(NgayBd, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out startdate);
            bool end = DateTime.TryParseExact(NgayKt, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out enddate);
            if (start && end)
            {
                NgayBd = startdate.ToString("yyyy-MM-dd");
                NgayKt = enddate.ToString("yyyy-MM-dd");
                WHERE += $" AND NgayNhap >= '{NgayBd}' AND NgayNhap <= '{NgayKt}' ";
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
            DateTime startdate, enddate;
            bool start = DateTime.TryParseExact(ThangBd, "MM/yyyy", null, System.Globalization.DateTimeStyles.None, out startdate);
            bool end = DateTime.TryParseExact(ThangKt, "MM/yyyy", null, System.Globalization.DateTimeStyles.None, out enddate);
            if (start && end)
            {
                DateTime startOfMonth = new DateTime(startdate.Year, startdate.Month, 1);
                DateTime endOfMonth = new DateTime(enddate.Year, enddate.Month, DateTime.DaysInMonth(enddate.Year, enddate.Month));
                string NgayBd = startOfMonth.ToString("yyyy-MM-dd");
                string NgayKt = endOfMonth.ToString("yyyy-MM-dd");
                WHERE += $" AND hdn.NgayNhap BETWEEN '{NgayBd}' AND '{NgayKt}' ";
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
            DateTime startdate, enddate;
            bool start = DateTime.TryParseExact(NamBd, "yyyy", null, System.Globalization.DateTimeStyles.None, out startdate);
            bool end = DateTime.TryParseExact(NamKt, "yyyy", null, System.Globalization.DateTimeStyles.None, out enddate);
            if (start && end)
            {
                string NgayBd = startdate.ToString("yyyy-01-01");
                string NgayKt = enddate.ToString("yyyy-12-31");
                WHERE += $" AND hdn.NgayNhap BETWEEN '{NgayBd}' AND '{NgayKt}' ";
                return WHERE;
            }
            else
            {
                MessageBox.Show("Vui lòng nhập năm hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }
        private string Quenry(string WHERE)
        {
            string sql =
                "SELECT ct.MaSP, sp.TenSP, SUM(ct.Soluong) as TongSoLuong, SUM(ct.Thanhtien*(1-0.01*Khuyenmai)) as TongChiPhi " +
                "FROM tblHoadonnhap hdn " +
                "INNER JOIN tblChitiethdn ct on hdn.MaHDN = ct.MaHDN " +
                "INNER JOIN tblSanpham sp on sp.MaSP = ct.MaSP " +
                $"WHERE 1 = 1 {WHERE} " +
                $"GROUP BY ct.MaSP, sp.TenSP";
            return sql;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tenSP = "";
            string ngaybd = "";
            string ngaykt = "";
            string sql = "";
            switch (cmbThoiGian.SelectedItem.ToString())
            {
                case "Hôm nay":
                    ngaybd = DateTime.Now.Date.ToString("dd/MM/yyyy");
                    ngaykt = DateTime.Now.Date.ToString("dd/MM/yyyy");
                    tenSP = cmbTenSP.Text;
                    sql = Quenry(QuenryTheoNgay(tenSP, ngaybd, ngaykt));
                    LoadDataToGridView(sql);
                    break;
                case "Ngày":
                    ngaybd = ((UcNgay)panel1.Controls["panelThoiGian"].Controls["ucNgay"]).maskedNgaybd.Text.Trim();
                    ngaykt = ((UcNgay)panel1.Controls["panelThoiGian"].Controls["ucNgay"]).maskedNgaykt.Text.Trim();
                    tenSP = cmbTenSP.Text;
                    sql = Quenry(QuenryTheoNgay(tenSP, ngaybd, ngaykt));
                    LoadDataToGridView(sql);
                    break;
                case "Tháng":
                    ngaybd = ((UcThang)panel1.Controls["panelThoiGian"].Controls["ucThang"]).maskedThangbd.Text.Trim();
                    ngaykt = ((UcThang)panel1.Controls["panelThoiGian"].Controls["ucThang"]).maskedThangkt.Text.Trim();
                    tenSP = cmbTenSP.Text;
                    sql = Quenry(QuenryTheoThang(tenSP, ngaybd, ngaykt));
                    LoadDataToGridView(sql);
                    break;
                case "Năm":
                    ngaybd = ((UcNam)panel1.Controls["panelThoiGian"].Controls["ucNam"]).maskedNambd.Text.Trim();
                    ngaykt = ((UcNam)panel1.Controls["panelThoiGian"].Controls["ucNam"]).maskedNamkt.Text.Trim();
                    tenSP = cmbTenSP.Text;
                    sql = Quenry(QuenryTheoNam(tenSP, ngaybd, ngaykt));
                    LoadDataToGridView(sql);
                    break;

            }
            DataTable dt = dtgNhapHang.DataSource as DataTable;
            int tongSoLuong = 0;
            decimal tongDoanhThu = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongSoLuong += row.Field<int?>("TongSoLuong") ?? 0;
                tongDoanhThu += row.Field<decimal?>("TongChiPhi") ?? 0;
            }
            double DT = Convert.ToDouble(tongDoanhThu);
            lblTongSoLuong.Text = "Tổng số lượng: " + tongSoLuong.ToString();
            lblTongDT.Text = "Tổng doanh thu: " + tongDoanhThu.ToString("N0") + " VNĐ";
            lblChu.Text = "Bằng chữ: " + DAO.ChuyenSoSangChuoi(DT);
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
                mergeRange.Value = "BÁO CÁO NHẬP HÀNG";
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
                worksheet.Cells[i + 12, 5] = "Tổng số lượng: " + tong.ToString();
                worksheet.Cells[i + 13, 5] = "Tổng chi phí: " + tongdt.ToString("N0") + " VNĐ";
                workbook.SaveAs(fileName);
                //workbook.Close();
                //excelApp.Quit();
                excelApp.Visible = true;
                //MessageBox.Show("Xuất dữ liệu ra Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            //    FileName = "BaoCaoNhapHang.xlsx"
            //};
            //if (saveFileDialog.ShowDialog() == DialogResult.OK)
            //{
            //    ExportDataToExcel(dtgNhapHang, saveFileDialog.FileName);
            //}
            ExportDataToExcel(dtgNhapHang, "BaoCaoNhapHang.xlsx");
        }
    }
}
