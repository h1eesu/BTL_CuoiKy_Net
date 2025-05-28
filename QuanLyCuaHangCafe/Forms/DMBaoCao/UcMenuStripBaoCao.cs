using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Form_HDB_HDN;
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
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
        private void itemNhapHang_Click(object sender, EventArgs e)
        {
            var uc = new UcNhapHang();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }

        private ToolStripMenuItem currentSelectItem = null;
        private void menuStripBaoCao_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            ToolStripMenuItem clickItem = e.ClickedItem as ToolStripMenuItem;
            if (currentSelectItem == clickItem) return;
            if (currentSelectItem != null)
            {
                currentSelectItem.BackColor = SystemColors.Control;
                currentSelectItem.ForeColor = SystemColors.ControlText;
                currentSelectItem.Font = new Font(currentSelectItem.Font, FontStyle.Regular);
            }
            currentSelectItem = clickItem;
            currentSelectItem.BackColor = Color.LightBlue;
            currentSelectItem.ForeColor = Color.Black;
            currentSelectItem.Font = new Font(currentSelectItem.Font, FontStyle.Italic);
        }

        private void itemKQHDKD_Click(object sender, EventArgs e)
        {
            var uc = new UcBaoCaoKQHDKD();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
    }
}
