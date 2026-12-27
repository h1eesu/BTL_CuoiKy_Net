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
            using (var cmd = Command(conn, null, sql, parameters))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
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
            using (var cmd = Command(conn, null, sql, parameters))
                return cmd.ExecuteNonQuery();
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
            var data = LoadDataToTable(sql);
            cbo.DisplayMember = ten;
            cbo.ValueMember = ma;
            cbo.DataSource = data;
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
        //private static string DocHangTrieu(double so, bool daydu)
        //{
        //    string chuoi = "";
        //    //Lấy số hàng triệu
        //    Int64 trieu = Convert.ToInt64(Math.Floor((double)so / 1000000));
        //    //Lấy phần dư sau số hàng triệu ví dụ 2,123,000 => so = 123,000
        //    so = so % 1000000;
        //    if (trieu > 0)
        //    {
        //        chuoi = DocHangTram(trieu, daydu) + " triệu";
        //        daydu = true;
        //    }
        //    //Lấy số hàng nghìn
        //    Int64 nghin = Convert.ToInt64(Math.Floor((double)so / 1000));
        //    //Lấy phần dư sau số hàng nghin 
        //    so = so % 1000;
        //    if (nghin > 0)
        //    {
        //        chuoi += DocHangTram(nghin, daydu) + " nghìn";
        //        daydu = true;
        //    }
        //    if (so > 0)
        //    {
        //        chuoi += DocHangTram(so, daydu);
        //    }
        //    return chuoi;
        //}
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
