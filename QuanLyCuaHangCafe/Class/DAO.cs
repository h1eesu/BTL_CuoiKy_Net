using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyCuaHangCafe
{
    internal class DAO
    {
        public static string connectionString
        {
            get { return ConfigurationManager.ConnectionStrings["CoffeeStore"].ConnectionString; }
        }

        public static SqlConnection OpenConnection()
        {
            var conn = new SqlConnection(connectionString);
            try { conn.Open(); return conn; }
            catch { conn.Dispose(); throw; }
        }
        public static void Connect() { using (OpenConnection()) { } }
        public static void Disconnect() { }
        public static SqlCommand Command(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] parameters)
        {
            var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.AddRange(parameters);
            return cmd;
        }
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }
        public static DataTable LoadDataToTable(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
                return LoadDataToTable(conn, null, sql, parameters);
        }
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = Command(conn, null, sql, parameters))
                return cmd.ExecuteScalar();
        }
        public static bool CheckKey(string sql, params SqlParameter[] parameters) { return LoadDataToTable(sql, parameters).Rows.Count > 0; }
        public static int RunSql(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
                return RunSql(conn, null, sql, parameters);
        }
        public static string GetFieldValues(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            return value == null || value == DBNull.Value ? "" : Convert.ToString(value).Trim();
        }
        public static void LoadPanel(UserControl uc, Panel panel)
        {
            panel.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel.Controls.Add(uc);
        }
        public static void FillCombo(string sql, ComboBox cbo, string ma, string ten)
        {
            FillCombo(LoadDataToTable(sql), cbo, ma, ten);
        }
        public static void LoadDataToComboBox(ComboBox cbo, string sql)
        {
            var data = LoadDataToTable(sql);
            cbo.DisplayMember = data.Columns[0].ColumnName;
            cbo.ValueMember = data.Columns[data.Columns.Count > 1 ? 1 : 0].ColumnName;
            cbo.DataSource = data;
        }
        public static string CreateKey(string prefix)
        {
            long key = Convert.ToInt64(Scalar("SELECT NEXT VALUE FOR dbo.SeqHoaDon"));
            return prefix + key.ToString("D12");
        }
        // Reusable database operations for transactions already opened by a caller.
        public static DataTable LoadDataToTable(SqlConnection conn, SqlTransaction transaction,
            string sql, params SqlParameter[] parameters)
        {
            using (var cmd = Command(conn, transaction, sql, parameters))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int RunSql(SqlConnection conn, SqlTransaction transaction,
            string sql, params SqlParameter[] parameters)
        {
            using (var cmd = Command(conn, transaction, sql, parameters))
                return cmd.ExecuteNonQuery();
        }

        public static void ExecuteTransaction(IsolationLevel isolationLevel,
            Action<SqlConnection, SqlTransaction> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            using (var conn = OpenConnection())
            using (var transaction = conn.BeginTransaction(isolationLevel))
            {
                try
                {
                    action(conn, transaction);
                    transaction.Commit();
                }
                catch
                {
                    try { transaction.Rollback(); } catch { }
                    throw;
                }
            }
        }

        // Shared record lookups. Null is returned when the selected record does not exist.
        private static DataRow GetFirstRow(string sql, params SqlParameter[] parameters)
        {
            var table = LoadDataToTable(sql, parameters);
            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public static string GetFieldText(DataRow row, string column)
        {
            return row == null || row.IsNull(column) ? "" : Convert.ToString(row[column]).Trim();
        }

        public static DataRow GetProductById(string maSP)
        {
            return GetFirstRow(@"SELECT MaSP, TenSP, GiaNhap, GiaBan, SoLuong
                FROM dbo.tblSanpham WHERE MaSP = @MaSP", P("@MaSP", maSP));
        }

        public static DataRow GetEmployeeById(string maNV)
        {
            return GetFirstRow(@"SELECT MaNV, TenNV FROM dbo.tblNhanvien
                WHERE MaNV = @MaNV", P("@MaNV", maNV));
        }

        public static DataRow GetCustomerById(string maKH)
        {
            return GetFirstRow(@"SELECT MaKH, TenKH, DiaChi, SDT FROM dbo.tblKhachhang
                WHERE MaKH = @MaKH", P("@MaKH", maKH));
        }

        public static DataRow GetSupplierById(string maNCC)
        {
            return GetFirstRow(@"SELECT MaNCC, TenNCC, DiaChi, SDT FROM dbo.tblNhacungcap
                WHERE MaNCC = @MaNCC", P("@MaNCC", maNCC));
        }

        public static DataTable GetProductList(bool includeAll = false)
        {
            if (!includeAll)
                return LoadDataToTable("SELECT MaSP, TenSP FROM dbo.tblSanpham");

            return LoadDataToTable(@"SELECT MaSP, TenSP FROM (
                SELECT CAST('' AS varchar(10)) AS MaSP, N'Tất cả' AS TenSP, 0 AS SortOrder
                UNION ALL SELECT MaSP, TenSP, 1 FROM dbo.tblSanpham
                ) products ORDER BY SortOrder, TenSP, MaSP");
        }

        public static string GetAccountPasswordHash(string username)
        {
            return GetFieldValues("SELECT MatKhau FROM dbo.tblTaiKhoan WHERE TenTaiKhoan=@user",
                P("@user", username));
        }

        // Reports: the caller supplies an exclusive end date, as in the original forms.
        public static DataTable GetSalesReport(DateTime begin, DateTime endExclusive, string ma SP)
        {
            string sql = @"SELECT ct.MaSP,sp.TenSP,SUM(CONVERT(bigint,ct.SoLuong)) AS TongSoLuong,SUM(ct.ThanhTien) AS TongDoanhThu
                  FROM dbo.tblHoaDonBan h JOIN dbo.tblChiTietHDB ct ON h.MaHDB=ct.MaHDB JOIN dbo.tblSanpham sp ON sp.MaSP=ct.MaSP
                  WHERE h.NgayBan>=@begin AND h.NgayBan<@end AND (@sp='' OR ct.MaSP=@sp)
                  GROUP BY ct.MaSP,sp.TenSP";
            return LoadDataToTable(sql, P("@begin", begin), P("@end", endExclusive), P("@sp", maSP ?? ""));
        }

        public static DataTable GetPurchaseReport(DateTime begin, DateTime endExclusive, string maSP)
        {
            string sql = @"SELECT ct.MaSP,sp.TenSP,SUM(CONVERT(bigint,ct.SoLuong)) AS TongSoLuong,SUM(ct.ThanhTien) AS TongChiPhi
                  FROM dbo.tblHoaDonNhap h JOIN dbo.tblChiTietHDN ct ON h.MaHDN=ct.MaHDN JOIN dbo.tblSanpham sp ON sp.MaSP=ct.MaSP
                  WHERE h.NgayNhap>=@begin AND h.NgayNhap<@end AND (@sp='' OR ct.MaSP=@sp)
                  GROUP BY ct.MaSP,sp.TenSP";
            return LoadDataToTable(sql, P("@begin", begin), P("@end", endExclusive), P("@sp", maSP ?? ""));
        }

        public static DataTable GetBusinessReport(DateTime begin, DateTime endExclusive)
        {
            string sql = @"SELECT COALESCE(SUM(CONVERT(decimal(38,2),d.SoLuong*d.DonGia)),0) AS Gross,
                    COALESCE(SUM(d.ThanhTien),0) AS Net,
                    COALESCE(SUM(CONVERT(decimal(38,2),d.SoLuong*d.GiaVon)),0) AS Cost
                    FROM dbo.tblChiTietHDB d JOIN dbo.tblHoaDonBan h ON d.MaHDB=h.MaHDB
                    WHERE h.NgayBan>=@begin AND h.NgayBan<@end";
            return LoadDataToTable(sql, P("@begin", begin), P("@end", endExclusive));
        }

        public static void FillCombo(DataTable data, ComboBox cbo, string ma, string ten)
        {
            cbo.DisplayMember = ten;
            cbo.ValueMember = ma;
            cbo.DataSource = data;
        }

        static string[] mNumText = "không;một;hai;ba;bốn;năm;sáu;bảy;tám;chín".Split(';');
        //Viết hàm chuyển số hàng chục, giá trị truyền vào là số cần chuyển và một biến đọc phần lẻ hay không ví dụ 101 => một trăm lẻ một
        private static string DocHangChuc(double so, bool daydu)
        {
            string chuoi = "";
            //Hàm để lấy số hàng chục ví dụ 21/10 = 2
            Int64 chuc = Convert.ToInt64(Math.Floor((double)(so / 10)));
            //Lấy số hàng đơn vị bằng phép chia 21 % 10 = 1
            Int64 donvi = (Int64)so % 10;
            //Nếu số hàng chục tồn tại tức >=20
            if (chuc > 1)
            {
                chuoi = " " + mNumText[chuc] + " mươi";
                if (donvi == 1)
                {
                    chuoi += " mốt";
                }
            }
            else if (chuc == 1)
            {//Số hàng chục từ 10-19
                chuoi = " mười";
                if (donvi == 1)
                {
                    chuoi += " một";
                }
            }
            else if (daydu && donvi > 0)
            {//Nếu hàng đơn vị khác 0 và có các số hàng trăm ví dụ 101 => thì biến daydu = true => và sẽ đọc một trăm lẻ một
                chuoi = " lẻ";
            }
            if (donvi == 5 && chuc >= 1)
            {//Nếu đơn vị là số 5 và có hàng chục thì chuỗi sẽ là " lăm" chứ không phải là " năm"
                chuoi += " lăm";
            }
            else if (donvi > 1 || (donvi == 1 && chuc == 0))
            {
                chuoi += " " + mNumText[donvi];
            }
            return chuoi;
        }
        private static string DocHangTram(double so, bool daydu)
        {
            string chuoi = "";
            //Lấy số hàng trăm ví du 434 / 100 = 4 (hàm Floor sẽ làm tròn số nguyên bé nhất)
            Int64 tram = Convert.ToInt64(Math.Floor((double)so / 100));
            //Lấy phần còn lại của hàng trăm 434 % 100 = 34 (dư 34)
            so = so % 100;
            if (daydu && tram > 0)
            {
                chuoi = " " + mNumText[tram] + " trăm";
                chuoi += DocHangChuc(so, true);
            }
            else
            {
                chuoi = DocHangChuc(so, false);
            }
            return chuoi;
        }
        private static string DocHangChucTrieu(double so, bool daydu)
        {
            Int64 hangChucTrieu = (Int64)(so / 1000000); // 25
            Int64 hangNghin = ((Int64)so % 1000000) / 1000; // 123
            Int64 hangDonVi = (Int64)so % 1000; // 456

            string result = "";
            if (hangChucTrieu > 0)
                result += DocHangTram(hangChucTrieu, false) + " triệu ";

            if (hangNghin > 0)
                result += DocHangTram(hangNghin, true) + " nghìn ";

            if (hangDonVi > 0)
                result += DocHangTram(hangDonVi, true);
            return result;
        }
        public static string ChuyenSoSangChuoi(double so)
        {
            if (so == 0)
                return mNumText[0];
            string chuoi = "", hauto = "";
            Int64 ty;
            do
            {
                //Lấy số hàng tỷ
                ty = Convert.ToInt64(Math.Floor((double)so / 1000000000));
                //Lấy phần dư sau số hàng tỷ
                so = so % 1000000000;
                if (ty > 0)
                {
                    chuoi = DocHangChucTrieu(so, true) + hauto + chuoi;
                }
                else
                {
                    chuoi = DocHangChucTrieu(so, false) + hauto + chuoi;
                }
                hauto = " tỷ";
            } while (ty > 0);
            return chuoi + " đồng";
        }

        public static string ConvertDateTime(string date)
        {
            return DateTime.Parse(date).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
