using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangCafe.Forms.DMHoaDon.FormHoaDonBan;
using QuanLyCuaHangCafe.Forms.DMHoaDon.FormHoaDonNhap;

namespace QuanLyCuaHangCafe.Forms.DMHoaDon
{
    public partial class UcMenuStripHoaDon : UserControl
    {
        public UcMenuStripHoaDon()
        {
            InitializeComponent();
        }
        private ToolStripMenuItem currentSelectItem = null;
        private void menuStripHoaDon_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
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
        private void itemHoaDonBan_Click(object sender, EventArgs e)
        {
            var uc = new UcHoaDonBan();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
        private void itemHoaDonNhap_Click(object sender, EventArgs e)
        {
            var uc = new UcHoaDonNhap();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
    }
}
