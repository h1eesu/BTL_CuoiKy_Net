using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            LoadDataToCmbTenNV();
            LoadDataToCmbTenSP();
            LoadDataToCmbTenNCC();
        }
        private void clear()
        {
            cmbTenNCC.Text = "";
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
        private void btnTimLai_Click(object sender, EventArgs e)
        {
            clear();
        }
        private void chkBoqua_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBoqua.Checked == true)
            {
                cmbTenNCC.Enabled = false;
                cmbTenSP.Enabled = false;
                cmbTenNV.Enabled = false;
                maskedNgayBd.Enabled = false;
                maskedNgayKt.Enabled = false;
                rbtnKhoang.Enabled = false;
                rbtnTatCa.Enabled = false;
            }
            else
            {
                cmbTenNCC.Enabled = true;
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
        private void LoadDataToCmbTenNCC()
        {
            string sql = "SELECT TenNCC FROM tblNhaCungCap";
            DAO.LoadDataToComboBox(cmbTenNCC, sql);
        }
    }
}
