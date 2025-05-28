using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangCafe.Forms.DMDanhMuc.FormNCC;

namespace QuanLyCuaHangCafe.Forms.DMDanhMuc
{
    public partial class UcMenuStripDanhMuc : UserControl
    {
        public UcMenuStripDanhMuc()
        {
            InitializeComponent();
        }
        private ToolStripMenuItem currentSelectItem = null;
        private void menuStripDanhMuc_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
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
        private void itemNCC_Click(object sender, EventArgs e)
        {
            var uc = new UcNhaCungCap();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
        private void itemLoai_Click(object sender, EventArgs e)
        {
            var uc = new FormLoai.UcLoai();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
        private void itemCongDung_Click(object sender, EventArgs e)
        {
            var uc = new FormCongDung.UcCongDung();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
        private void sảnPhẩmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var uc = new FormSanPham.UcSanPham();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }

        private void itemKhachHang_Click(object sender, EventArgs e)
        {
            var uc = new FormKhachHang.UcKhachHang();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var uc = new FormNhanVien.UcNhanVien();
            Panel panel = FormMain.PanelContent;
            panel.Controls.Clear();
            DAO.LoadPanel(uc, panel);
        }
    }
}
