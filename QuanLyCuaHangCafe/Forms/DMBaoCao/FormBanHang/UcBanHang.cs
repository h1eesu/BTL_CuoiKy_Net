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
            LoadDataToCmbTenNV();
            LoadDataToCmbTenSP();
        }
        private void clear()
        {
            cmbTenSP.Text = "";
            cmbTenNV.Text = "";
            maskedNgayBd.Text = "";
            maskedNgayBd.Enabled = false;
            maskedNgayKt.Enabled = false;
            maskedNgayKt.Text = "";
            rbtnKhoang.Checked = false;
            rbtnTatCa.Checked = false;
            chkBoqua.Checked = false;
        }
        private void LoadDataToCmbTenNV()
        {
            string sql = "SELECT TenNV FROM tblNhanVien";
            DAO.LoadDataToComboBox(cmbTenNV, sql);
        }
        private void LoadDataToCmbTenSP()
        {
            string sql = "SELECT TenSP FROM tblSanPham";
            DAO.LoadDataToComboBox(cmbTenSP, sql);
        }
        private void btnTimLai_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void chkBoqua_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBoqua.Checked == true)
            {
                cmbTenSP.Enabled = false;
                cmbTenNV.Enabled = false;
                maskedNgayBd.Enabled = false;
                maskedNgayKt.Enabled = false;
                rbtnKhoang.Enabled = false;
                rbtnTatCa.Enabled = false;
            }
            else
            {
                cmbTenSP.Enabled = true;
                cmbTenNV.Enabled = true;
                maskedNgayBd.Enabled = true;
                maskedNgayKt.Enabled = true;
                rbtnKhoang.Enabled = true;
                rbtnTatCa.Enabled = true;
            }
        }
        private void rbtnKhoang_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnKhoang.Checked == true)
            {
                maskedNgayBd.Enabled = true;
                maskedNgayKt.Enabled = true;
            }
            else
            {
                maskedNgayBd.Enabled = false;
                maskedNgayKt.Enabled = false;
            }
        }
        private void maskedNgayBd_Leave(object sender, EventArgs e)
        {
            DAO.checkMaskedDate(maskedNgayBd);
        }
        private void maskedNgayKt_Leave(object sender, EventArgs e)
        {
            DAO.checkMaskedDate(maskedNgayKt);
        }
        private void TongDoanhThu(DataGridView dtg)
        {
            double sum = 0;
            for (int i = 0; i < dtg.Rows.Count; i++)
            {
                sum += Convert.ToDouble(dtg.Rows[i].Cells[3].Value);
            }
            txtTongDoanhThu.Text = sum.ToString();
        }
        private void TongSoLuong(DataGridView dtg)
        {
            int sum = 0;
            for (int i = 0; i < dtg.Rows.Count; i++)
            {
                sum += Convert.ToInt32(dtg.Rows[i].Cells[2].Value);
            }
            txtTongSoLuong.Text = sum.ToString();
        }
        private void LoadDataToGridView(ComboBox cmb, string sql, DataGridView dtg)
        {
            DataTable dt = DAO.LoadDataToTable(sql);
            dtg.DataSource = dt;
            dtg.Columns[0].HeaderText = "Mã SP";
            dtg.Columns[0].Width = 100;
            dtg.Columns[1].HeaderText = "Tên SP";
            dtg.Columns[1].Width = 200;
            dtg.Columns[2].HeaderText = "Đã bán";
            dtg.Columns[2].Width = 70;
            dtg.Columns[3].HeaderText = "Doanh thu";
            dtg.Columns[3].Width = 150;
            dtg.AllowUserToAddRows = false;
        }
        private bool checkDataEnter()
        {
            if (cmbTenSP.Text == "" && cmbTenNV.Text == "" && !maskedNgayBd.MaskFull && !maskedNgayKt.MaskFull)
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm");
                return false;
            }
            if (rbtnKhoang.Checked == true)
            {
                if (!maskedNgayBd.MaskFull || !maskedNgayKt.MaskFull)
                {
                    MessageBox.Show("Vui lòng nhập ngày bắt đầu và ngày kết thúc");
                    return false;
                }
                else if (DateTime.TryParse(maskedNgayBd.Text, out DateTime startDate) && DateTime.TryParse(maskedNgayKt.Text, out DateTime endDate))
                {
                    if (startDate > endDate)
                    {
                        MessageBox.Show("Ngày bắt đầu phải nhỏ hơn ngày kết thúc");
                        return false;
                    }
                }
            }
            return true;
        }
        private string QueryBanHang(bool LocTheoNgay, string TenNV, string TenSP, string NgayBd, string NgayKt)
        {
            string WHERE = "";
            if (!string.IsNullOrWhiteSpace(TenNV))
            {
                WHERE += $" AND TenNV = N'{TenNV}' ";
            }
            if (!string.IsNullOrWhiteSpace(TenSP))
            {
                WHERE += $" AND TenSP = N'{TenSP}' ";
            }
            if (LocTheoNgay)
            {
                WHERE += $" AND NgayBan >= '{NgayBd}' AND NgayBan <= '{NgayKt}' ";
            }
            string sql =
                "SELECT ct.MaSP, sp.TenSP, SUM(ct.SoLuong), SUM(ct.ThanhTien) " +
                    "FROM tblHoaDonBan hdb " +
                    "INNER JOIN tblChiTietHDB ct on hdb.MaHDB = ct.MaHDB " +
                    "INNER JOIN tblSanPham sp on sp.MaSP = ct.MaSP " +
                    "INNER JOIN tblNhanVien nv on nv.MaNV = hdb.MaNV " +
                    "WHERE 1=1" + WHERE +
                    "GROUP BY ct.MaSP, sp.TenSP";
            return sql;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            //if(!checkDataEnter())
            //{
            //    return;
            //}
            string sql = "";
            if (chkBoqua.Checked == true)
            {
                sql = "SELECT hdb.MaNV, TenNV, COUNT(MaHDB) as TongDonHang, SUM(TongTien) as DoanhThu " +
                    "FROM tblNhanVien nv " +
                    "JOIN tblHoaDonBan hdb ON nv.MaNV = hdb.MaNV " +
                    "GROUP BY hdb.MaNV, TenNV";
            }
            //string tenNV = cmbTenNV.Text;
            //string tenSP = cmbTenSP.Text;
            //string ngayBd = maskedNgayBd.Text;
            //string ngayKt = maskedNgayKt.Text;
            //bool locTheoNgay = rbtnKhoang.Checked;
            //string sql = QueryBanHang(locTheoNgay, tenNV, tenSP, ngayBd, ngayKt);
            LoadDataToGridView(cmbTenNV, sql, dtgBanHang);
            //TongDoanhThu(dtgBanHang);
            //TongSoLuong(dtgBanHang);
        }
    }
}
