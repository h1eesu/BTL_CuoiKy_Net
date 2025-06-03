using System;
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
        private void btnThoat_Click(object sender, EventArgs e)
        {
            var result =  MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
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
        private void FormMain_Load(object sender, EventArgs e)
        {
            //DAO.Connect();
        }
    }
}
