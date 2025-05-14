namespace QuanLyCuaHangCafe
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = new System.ComponentModel.Container();

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.meniDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.itemSanPham = new System.Windows.Forms.ToolStripMenuItem();
            this.itemNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.itemKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.itemNCC = new System.Windows.Forms.ToolStripMenuItem();
            this.itemKetQuaHDKD = new System.Windows.Forms.ToolStripMenuItem();
            this.itemBanHang = new System.Windows.Forms.ToolStripMenuItem();
            this.itemNhapHang = new System.Windows.Forms.ToolStripMenuItem();
            this.itemTopSanPham = new System.Windows.Forms.ToolStripMenuItem();
            this.itemLoai = new System.Windows.Forms.ToolStripMenuItem();
            this.itemQue = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meniDanhMuc,
            this.menuHoaDon,
            this.menuBaoCao,
            this.menuThoat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // meniDanhMuc
            // 
            this.meniDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemSanPham,
            this.itemNhanVien,
            this.itemKhachHang,
            this.itemNCC,
            this.itemLoai,
            this.itemQue});
            this.meniDanhMuc.Name = "meniDanhMuc";
            this.meniDanhMuc.Size = new System.Drawing.Size(90, 24);
            this.meniDanhMuc.Text = "Danh mục";
            // 
            // menuHoaDon
            // 
            this.menuHoaDon.Name = "menuHoaDon";
            this.menuHoaDon.Size = new System.Drawing.Size(81, 24);
            this.menuHoaDon.Text = "Hóa đơn";
            // 
            // menuBaoCao
            // 
            this.menuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemKetQuaHDKD,
            this.itemBanHang,
            this.itemNhapHang,
            this.itemTopSanPham});
            this.menuBaoCao.Name = "menuBaoCao";
            this.menuBaoCao.Size = new System.Drawing.Size(77, 24);
            this.menuBaoCao.Text = "Báo cáo";
            // 
            // menuThoat
            // 
            this.menuThoat.Name = "menuThoat";
            this.menuThoat.Size = new System.Drawing.Size(61, 24);
            this.menuThoat.Text = "Thoát";
            this.menuThoat.Click += new System.EventHandler(this.menuThoat_Click);
            // 
            // itemSanPham
            // 
            this.itemSanPham.Name = "itemSanPham";
            this.itemSanPham.Size = new System.Drawing.Size(224, 26);
            this.itemSanPham.Text = "Sản phẩm";
            // 
            // itemNhanVien
            // 
            this.itemNhanVien.Name = "itemNhanVien";
            this.itemNhanVien.Size = new System.Drawing.Size(224, 26);
            this.itemNhanVien.Text = "Nhân viên";
            // 
            // itemKhachHang
            // 
            this.itemKhachHang.Name = "itemKhachHang";
            this.itemKhachHang.Size = new System.Drawing.Size(224, 26);
            this.itemKhachHang.Text = "Khách hàng";
            // 
            // itemNCC
            // 
            this.itemNCC.Name = "itemNCC";
            this.itemNCC.Size = new System.Drawing.Size(224, 26);
            this.itemNCC.Text = "Nhà cung cấp";
            // 
            // itemKetQuaHDKD
            // 
            this.itemKetQuaHDKD.Name = "itemKetQuaHDKD";
            this.itemKetQuaHDKD.Size = new System.Drawing.Size(248, 26);
            this.itemKetQuaHDKD.Text = "Kết quả HĐKD";
            // 
            // itemBanHang
            // 
            this.itemBanHang.Name = "itemBanHang";
            this.itemBanHang.Size = new System.Drawing.Size(248, 26);
            this.itemBanHang.Text = "Bán hàng";
            // 
            // itemNhapHang
            // 
            this.itemNhapHang.Name = "itemNhapHang";
            this.itemNhapHang.Size = new System.Drawing.Size(248, 26);
            this.itemNhapHang.Text = "Nhập hàng";
            // 
            // itemTopSanPham
            // 
            this.itemTopSanPham.Name = "itemTopSanPham";
            this.itemTopSanPham.Size = new System.Drawing.Size(248, 26);
            this.itemTopSanPham.Text = "Top sản phẩm bán chạy";
            // 
            // itemLoai
            // 
            this.itemLoai.Name = "itemLoai";
            this.itemLoai.Size = new System.Drawing.Size(224, 26);
            this.itemLoai.Text = "Loại";
            // 
            // itemQue
            // 
            this.itemQue.Name = "itemQue";
            this.itemQue.Size = new System.Drawing.Size(224, 26);
            this.itemQue.Text = "Quê";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem meniDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem itemSanPham;
        private System.Windows.Forms.ToolStripMenuItem itemNhanVien;
        private System.Windows.Forms.ToolStripMenuItem itemKhachHang;
        private System.Windows.Forms.ToolStripMenuItem itemNCC;
        private System.Windows.Forms.ToolStripMenuItem menuHoaDon;
        private System.Windows.Forms.ToolStripMenuItem menuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem itemKetQuaHDKD;
        private System.Windows.Forms.ToolStripMenuItem itemBanHang;
        private System.Windows.Forms.ToolStripMenuItem itemNhapHang;
        private System.Windows.Forms.ToolStripMenuItem itemTopSanPham;
        private System.Windows.Forms.ToolStripMenuItem menuThoat;
        private System.Windows.Forms.ToolStripMenuItem itemLoai;
        private System.Windows.Forms.ToolStripMenuItem itemQue;
    }
}