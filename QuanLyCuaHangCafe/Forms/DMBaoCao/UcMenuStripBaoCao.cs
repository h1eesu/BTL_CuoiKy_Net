using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangCafe.Forms.FormBanHang;
using QuanLyCuaHangCafe.Forms;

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
    }
}
