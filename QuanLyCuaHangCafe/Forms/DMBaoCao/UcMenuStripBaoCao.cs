using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangCafe.Forms.DMBaoCao.FormBanHang;
using QuanLyCuaHangCafe.Forms.DMBaoCao.FormNhapHang;

namespace QuanLyCuaHangCafe.Forms.DMBaoCao
{
    public partial class UcMenuStripBaoCao : UserControl
    {
        public UcMenuStripBaoCao()
        {
            InitializeComponent();
        }
        private void itemBanHang_Click(object sender, EventArgs e)
        {
            var uc = new UcBanHang();
            Panel panel = FormMain.PanelContent;
            DAO.LoadPanel(uc, panel);
        }
        private void itemNhapHang_Click(object sender, EventArgs e)
        {
            var uc = new UcNhapHang();
            Panel panel = FormMain.PanelContent;
            DAO.LoadPanel(uc, panel);
        }
    }
}
