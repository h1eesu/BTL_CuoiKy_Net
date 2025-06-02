using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyCuaHangCafe.Forms.DMBaoCao;
using QuanLyCuaHangCafe.Forms.DMDanhMuc;
using QuanLyCuaHangCafe.Forms.DMHoaDon;

namespace QuanLyCuaHangCafe
{
    public partial class FormMain : Form
    {
        public static Panel PanelContent;
        public FormMain()
        {
            InitializeComponent();
            PanelContent = panelContent;
        }
        private void FormMain_Load(object sender, EventArgs e)
        { 
            //DAO.Connect();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                DAO.Disconnect();
                Application.Exit();
            }
        }
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            Panel panelcontent = panelContent;
            if(panelcontent != null)
            {
                panelcontent.Controls.Clear();
            }
            var uc = new UcMenuStripBaoCao();
            Panel panel = panelMenuStrip;
            DAO.LoadPanel(uc, panel);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss \ndd/MM/yyyy");
        }
        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            Panel panelcontent = panelContent;
            if (panelcontent != null)
            {
                panelcontent.Controls.Clear();
            }
            var uc = new UcMenuStripDanhMuc();
            Panel panel = panelMenuStrip;
            DAO.LoadPanel(uc, panel);
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            Panel panelcontent = panelContent;
            if (panelcontent != null)
            {
                panelcontent.Controls.Clear();
            }
            var uc = new UcMenuStripHoaDon();
            Panel panel = panelMenuStrip;
            DAO.LoadPanel(uc, panel);
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }
    }
}
