using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyCuaHangCafe
{
    // All stock, invoice details and header totals are changed within one SQL Server transaction.
    internal static class InvoiceService
    {
        private static string Header(bool purchase) => purchase ? "tblHoaDonNhap" : "tblHoaDonBan";
        private static string Detail(bool purchase) => purchase ? "tblChiTietHDN" : "tblChiTietHDB";
        private static string Key(bool purchase) => purchase ? "MaHDN" : "MaHDB";
        private static string DateColumn(bool purchase) => purchase ? "NgayNhap" : "NgayBan";
        private static string Partner(bool purchase) => purchase ? "MaNCC" : "MaKH";

        private static DataTable Query(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] p)
        {
            using (var cmd = DAO.Command(c,t,sql,p))
            using (var ad = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                ad.Fill(dt);
                return dt;
            }
        }
        private static int Execute(SqlConnection c, SqlTransaction t, string sql, params SqlParameter[] p)
        {
            using (var cmd = DAO.Command(c,t,sql,p)) return cmd.ExecuteNonQuery();
        }
        private static void InTransaction(Action<SqlConnection, SqlTransaction> action)
        {
            using (var c = DAO.OpenConnection())
            using (var t = c.BeginTransaction(IsolationLevel.Serializable))
            {
                try { action(c,t); t.Commit(); }
                catch { try { t.Rollback(); } catch { } throw; }
            }
        }
        private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

        public static void Save(bool purchase, bool edit, string id, DateTime day, string employee, string partner,
                                string product, int quantity, decimal price, decimal discount)
        {
            id = (id ?? "").Trim(); product = (product ?? "").Trim();
            if (day.Date > DateTime.Today) throw new InvalidOperationException("Invoice date cannot be in the future.");
            if (id.Length == 0 || product.Length == 0 || quantity <= 0 || price < 0 || discount < 0 || discount > 100)
                throw new InvalidOperationException("Invalid invoice, quantity, price or discount (0-100).");
            InTransaction((c,t) => {
                var headers = Query(c,t,$"SELECT {DateColumn(purchase)} FROM dbo.{Header(purchase)} WITH (UPDLOCK,HOLDLOCK) WHERE {Key(purchase)}=@id", DAO.P("@id",id));
                if (headers.Rows.Count == 0)
                {
                    if (edit) throw new InvalidOperationException("Invoice no longer exists.");
                    if (string.IsNullOrWhiteSpace(employee) || string.IsNullOrWhiteSpace(partner))
                        throw new InvalidOperationException("Select employee and customer/supplier.");
                    Execute(c,t,$"INSERT dbo.{Header(purchase)} ({Key(purchase)},{DateColumn(purchase)},MaNV,{Partner(purchase)},TongTien) VALUES (@id,@day,@emp,@partner,0)",
                        DAO.P("@id",id),DAO.P("@day",day.Date),DAO.P("@emp",employee),DAO.P("@partner",partner));
                }
                else day = Convert.ToDateTime(headers.Rows[0][0]);
                ChangeLine(c,t,purchase,id,day,product,quantity,price,discount,edit,false);
                UpdateTotal(c,t,purchase,id);
            });
        }

        private static void EnsureReceiptCanChange(SqlConnection c, SqlTransaction t, string id, DateTime day, string product)
        {
            // Conservative rule: don't reverse/reprice an earlier receipt if subsequent or same-day
            // transactions can already depend on its weighted average. Use a separate adjustment instead.
            var later = Query(c,t,@"SELECT TOP (1) 1 FROM (
                SELECT s.MaSP FROM dbo.tblChiTietHDB s JOIN dbo.tblHoaDonBan h ON h.MaHDB=s.MaHDB
                  WHERE s.MaSP=@sp AND h.NgayBan>=@day
                UNION ALL
                SELECT n.MaSP FROM dbo.tblChiTietHDN n JOIN dbo.tblHoaDonNhap h ON h.MaHDN=n.MaHDN
                  WHERE n.MaSP=@sp AND h.NgayNhap>=@day AND n.MaHDN<>@id
                ) x", DAO.P("@sp",product),DAO.P("@day",day.Date),DAO.P("@id",id));
            if (later.Rows.Count != 0)
                throw new InvalidOperationException("Receipt has related same-day/later transactions. Use a separate inventory adjustment.");
        }

        private static void ChangeLine(SqlConnection c, SqlTransaction t, bool purchase, string id, DateTime day,
            string product, int quantity, decimal price, decimal discount, bool edit, bool delete)
        {
            string key=Key(purchase), tab=Detail(purchase);
            var item = Query(c,t,"SELECT SoLuong,GiaNhap,GiaBan FROM dbo.tblSanpham WITH (UPDLOCK,HOLDLOCK) WHERE MaSP=@sp", DAO.P("@sp",product));
            if (item.Rows.Count != 1) throw new InvalidOperationException("Product not found.");
            int stock=Convert.ToInt32(item.Rows[0]["SoLuong"]);
            decimal avg=Convert.ToDecimal(item.Rows[0]["GiaNhap"]), currentSale=Convert.ToDecimal(item.Rows[0]["GiaBan"]);
            var lines=Query(c,t,$"SELECT * FROM dbo.{tab} WITH (UPDLOCK,HOLDLOCK) WHERE {key}=@id AND MaSP=@sp", DAO.P("@id",id), DAO.P("@sp",product));
            DataRow old=lines.Rows.Count==0 ? null : lines.Rows[0];
            if (edit && old==null) throw new InvalidOperationException("Invoice item not found.");
            if (!edit && old!=null) throw new InvalidOperationException("Product already exists in invoice; use Edit.");
            int oldQty=old==null ? 0 : Convert.ToInt32(old["SoLuong"]);
            int next=checked(stock+(purchase ? quantity-oldQty : oldQty-quantity));
            if (next<0) throw new InvalidOperationException("Insufficient stock for this operation.");
            decimal unitCost=avg;
            if (purchase)
            {
                // Restore exact pre-receipt averages before applying an edited receipt.
                decimal previousAvg=avg, previousSale=currentSale;
                if (old!=null)
                {
                    EnsureReceiptCanChange(c,t,id,day,product);
                    previousAvg=Convert.ToDecimal(old["GiaNhapTruoc"]);
                    previousSale=Convert.ToDecimal(old["GiaBanTruoc"]);
                    if (stock<oldQty) throw new InvalidOperationException("Stock already consumed; cannot reverse receipt.");
                }
                else
                {
                    // Don't backdate receipts into a later movement (same-day new sales are allowed only
                    // if the receipt is for today and not an edit).
                    var later=Query(c,t,@"SELECT TOP (1) 1 FROM (
                      SELECT h.NgayBan dt FROM dbo.tblHoaDonBan h JOIN dbo.tblChiTietHDB b ON b.MaHDB=h.MaHDB WHERE b.MaSP=@sp
                      UNION ALL SELECT h.NgayNhap FROM dbo.tblHoaDonNhap h JOIN dbo.tblChiTietHDN n ON n.MaHDN=h.MaHDN WHERE n.MaSP=@sp
                    ) x WHERE dt>@day", DAO.P("@sp",product),DAO.P("@day",day.Date));
                    if(later.Rows.Count>0) throw new InvalidOperationException("Cannot backdate receipt before later transactions.");
                }
                int baseStock=stock-oldQty;
                decimal newAvg=delete ? previousAvg : next==0 ? previousAvg :
                    Money((baseStock*previousAvg+quantity*price*(1-discount/100m))/next);
                decimal newSale=delete ? previousSale : Money(newAvg*1.1m);
                Execute(c,t,"UPDATE dbo.tblSanpham SET SoLuong=@qty,GiaNhap=@avg,GiaBan=@sale WHERE MaSP=@sp",
                    DAO.P("@qty",next),DAO.P("@avg",newAvg),DAO.P("@sale",newSale),DAO.P("@sp",product));
                if(!delete)
                {
                    if(edit) Execute(c,t,$"UPDATE dbo.{tab} SET SoLuong=@qty,DonGia=@price,KhuyenMai=@disc,RecordedAt=SYSDATETIME() WHERE {key}=@id AND MaSP=@sp",
                        DAO.P("@qty",quantity),DAO.P("@price",price),DAO.P("@disc",discount),DAO.P("@id",id),DAO.P("@sp",product));
                    else Execute(c,t,$"INSERT dbo.{tab} ({key},MaSP,SoLuong,DonGia,KhuyenMai,GiaNhapTruoc,GiaBanTruoc) VALUES (@id,@sp,@qty,@price,@disc,@avg,@sale)",
                        DAO.P("@id",id),DAO.P("@sp",product),DAO.P("@qty",quantity),DAO.P("@price",price),DAO.P("@disc",discount),DAO.P("@avg",previousAvg),DAO.P("@sale",previousSale));
                }
            }
            else
            {
                // Historical sales retain the original price and cost.
                if(old!=null)
                {
                    var subsequentReceipt=Query(c,t,@"SELECT TOP (1) 1 FROM dbo.tblChiTietHDN n
                        JOIN dbo.tblHoaDonNhap h ON n.MaHDN=h.MaHDN
                        WHERE n.MaSP=@sp AND (h.NgayNhap>@day OR n.RecordedAt>@recorded)",
                        DAO.P("@sp",product),DAO.P("@day",day.Date),DAO.P("@recorded",Convert.ToDateTime(old["RecordedAt"])));
                    if(subsequentReceipt.Rows.Count>0)
                        throw new InvalidOperationException("A later receipt depends on inventory balance. Use an adjustment instead.");
                    price=Convert.ToDecimal(old["DonGia"]); unitCost=Convert.ToDecimal(old["GiaVon"]);
                }
                else
                {
                    price=currentSale;
                    var later=Query(c,t,@"SELECT TOP (1) 1 FROM dbo.tblHoaDonNhap h JOIN dbo.tblChiTietHDN n ON n.MaHDN=h.MaHDN WHERE n.MaSP=@sp AND h.NgayNhap>@day",
                        DAO.P("@sp",product),DAO.P("@day",day.Date));
                    if(later.Rows.Count>0) throw new InvalidOperationException("Cannot backdate sale before a later receipt.");
                }
                Execute(c,t,"UPDATE dbo.tblSanpham SET SoLuong=@qty WHERE MaSP=@sp",DAO.P("@qty",next),DAO.P("@sp",product));
                if(!delete)
                {
                    if(edit) Execute(c,t,$"UPDATE dbo.{tab} SET SoLuong=@qty,KhuyenMai=@disc WHERE {key}=@id AND MaSP=@sp",
                        DAO.P("@qty",quantity),DAO.P("@disc",discount),DAO.P("@id",id),DAO.P("@sp",product));
                    else Execute(c,t,$"INSERT dbo.{tab} ({key},MaSP,SoLuong,DonGia,GiaVon,KhuyenMai) VALUES (@id,@sp,@qty,@price,@cost,@disc)",
                        DAO.P("@id",id),DAO.P("@sp",product),DAO.P("@qty",quantity),DAO.P("@price",price),DAO.P("@cost",unitCost),DAO.P("@disc",discount));
                }
            }
            if(delete) Execute(c,t,$"DELETE FROM dbo.{tab} WHERE {key}=@id AND MaSP=@sp",DAO.P("@id",id),DAO.P("@sp",product));
        }

        private static void UpdateTotal(SqlConnection c,SqlTransaction t,bool purchase,string id)
        {
            string key=Key(purchase);
            Execute(c,t,$"UPDATE dbo.{Header(purchase)} SET TongTien=(SELECT COALESCE(SUM(ThanhTien),0) FROM dbo.{Detail(purchase)} WHERE {key}=@id) WHERE {key}=@id",DAO.P("@id",id));
        }
        public static void Delete(bool purchase,string id,string product=null)
        {
            InTransaction((c,t)=>{
                string key=Key(purchase);
                var h=Query(c,t,$"SELECT {DateColumn(purchase)} FROM dbo.{Header(purchase)} WITH (UPDLOCK,HOLDLOCK) WHERE {key}=@id",DAO.P("@id",id));
                if(h.Rows.Count!=1) throw new InvalidOperationException("Invoice not found.");
                DateTime day=Convert.ToDateTime(h.Rows[0][0]);
                var dt=Query(c,t,$"SELECT MaSP FROM dbo.{Detail(purchase)} WHERE {key}=@id AND (@sp IS NULL OR MaSP=@sp) ORDER BY MaSP",
                    DAO.P("@id",id),new SqlParameter("@sp",SqlDbType.VarChar,10){ Value=(object)product??DBNull.Value });
                if(product!=null && dt.Rows.Count==0) throw new InvalidOperationException("Invoice item not found.");
                foreach(DataRow row in dt.Rows) ChangeLine(c,t,purchase,id,day,Convert.ToString(row[0]),0,0,0,true,true);
                if(product==null) Execute(c,t,$"DELETE FROM dbo.{Header(purchase)} WHERE {key}=@id",DAO.P("@id",id));
                else UpdateTotal(c,t,purchase,id);
            });
        }
    }
}
