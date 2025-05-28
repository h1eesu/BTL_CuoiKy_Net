namespace QuanLyCuaHangCafe.Forms.DMDanhMuc
{
    partial class UcMenuStripDanhMuc
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStripDanhMuc = new System.Windows.Forms.MenuStrip();
            this.sảnPhẩmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhânViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.itemNCC = new System.Windows.Forms.ToolStripMenuItem();
            this.itemLoai = new System.Windows.Forms.ToolStripMenuItem();
            this.itemCongDung = new System.Windows.Forms.ToolStripMenuItem();
            this.itemKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripDanhMuc.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripDanhMuc
            // 
            this.menuStripDanhMuc.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStripDanhMuc.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripDanhMuc.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sảnPhẩmToolStripMenuItem,
            this.nhânViênToolStripMenuItem,
            this.itemNCC,
            this.itemLoai,
            this.itemCongDung,
            this.itemKhachHang});
            this.menuStripDanhMuc.Location = new System.Drawing.Point(0, 0);
            this.menuStripDanhMuc.Name = "menuStripDanhMuc";
            this.menuStripDanhMuc.Size = new System.Drawing.Size(1032, 31);
            this.menuStripDanhMuc.TabIndex = 0;
            this.menuStripDanhMuc.Text = "menuStrip1";
            this.menuStripDanhMuc.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStripDanhMuc_ItemClicked);
            // 
            // sảnPhẩmToolStripMenuItem
            // 
            this.sảnPhẩmToolStripMenuItem.Name = "sảnPhẩmToolStripMenuItem";
            this.sảnPhẩmToolStripMenuItem.Size = new System.Drawing.Size(101, 27);
            this.sảnPhẩmToolStripMenuItem.Text = "Sản phẩm";
            this.sảnPhẩmToolStripMenuItem.Click += new System.EventHandler(this.sảnPhẩmToolStripMenuItem_Click);
            // 
            // nhânViênToolStripMenuItem
            // 
            this.nhânViênToolStripMenuItem.Name = "nhânViênToolStripMenuItem";
            this.nhânViênToolStripMenuItem.Size = new System.Drawing.Size(102, 27);
            this.nhânViênToolStripMenuItem.Text = "Nhân viên";
            this.nhânViênToolStripMenuItem.Click += new System.EventHandler(this.nhânViênToolStripMenuItem_Click);
            // 
            // itemNCC
            // 
            this.itemNCC.Name = "itemNCC";
            this.itemNCC.Size = new System.Drawing.Size(131, 27);
            this.itemNCC.Text = "Nhà cung cấp";
            this.itemNCC.Click += new System.EventHandler(this.itemNCC_Click);
            // 
            // itemLoai
            // 
            this.itemLoai.Name = "itemLoai";
            this.itemLoai.Size = new System.Drawing.Size(55, 27);
            this.itemLoai.Text = "Loại";
            this.itemLoai.Click += new System.EventHandler(this.itemLoai_Click);
            // 
            // itemCongDung
            // 
            this.itemCongDung.Name = "itemCongDung";
            this.itemCongDung.Size = new System.Drawing.Size(110, 27);
            this.itemCongDung.Text = "Công dụng";
            this.itemCongDung.Click += new System.EventHandler(this.itemCongDung_Click);
            // 
            // itemKhachHang
            // 
            this.itemKhachHang.Name = "itemKhachHang";
            this.itemKhachHang.Size = new System.Drawing.Size(115, 27);
            this.itemKhachHang.Text = "Khách hàng";
            this.itemKhachHang.Click += new System.EventHandler(this.itemKhachHang_Click);
            // 
            // UcMenuStripDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.menuStripDanhMuc);
            this.Name = "UcMenuStripDanhMuc";
            this.Size = new System.Drawing.Size(1032, 43);
            this.menuStripDanhMuc.ResumeLayout(false);
            this.menuStripDanhMuc.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem sảnPhẩmToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhânViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem itemNCC;
        private System.Windows.Forms.ToolStripMenuItem itemLoai;
        private System.Windows.Forms.ToolStripMenuItem itemCongDung;
        private System.Windows.Forms.ToolStripMenuItem itemKhachHang;
    }
}
