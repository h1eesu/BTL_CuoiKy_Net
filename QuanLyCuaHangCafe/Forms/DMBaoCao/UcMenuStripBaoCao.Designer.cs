namespace QuanLyCuaHangCafe.Forms.DMBaoCao
{
    partial class UcMenuStripBaoCao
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
            this.menuStripBaoCao = new System.Windows.Forms.MenuStrip();
            this.itemBanHang = new System.Windows.Forms.ToolStripMenuItem();
            this.itemNhapHang = new System.Windows.Forms.ToolStripMenuItem();
            this.itemDoanhThu = new System.Windows.Forms.ToolStripMenuItem();
            this.itemTopSanPham = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripBaoCao.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripBaoCao
            // 
            this.menuStripBaoCao.BackColor = System.Drawing.SystemColors.Control;
            this.menuStripBaoCao.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStripBaoCao.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripBaoCao.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemBanHang,
            this.itemNhapHang,
            this.itemDoanhThu,
            this.itemTopSanPham});
            this.menuStripBaoCao.Location = new System.Drawing.Point(0, 0);
            this.menuStripBaoCao.Margin = new System.Windows.Forms.Padding(1);
            this.menuStripBaoCao.Name = "menuStripBaoCao";
            this.menuStripBaoCao.Size = new System.Drawing.Size(1032, 31);
            this.menuStripBaoCao.TabIndex = 0;
            this.menuStripBaoCao.Text = "menuStripBaoCao";
            this.menuStripBaoCao.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStripBaoCao_ItemClicked);
            // 
            // itemBanHang
            // 
            this.itemBanHang.Name = "itemBanHang";
            this.itemBanHang.Size = new System.Drawing.Size(163, 27);
            this.itemBanHang.Text = "Báo cáo bán hàng";
            this.itemBanHang.Click += new System.EventHandler(this.itemBanHang_Click);
            // 
            // itemNhapHang
            // 
            this.itemNhapHang.Name = "itemNhapHang";
            this.itemNhapHang.Size = new System.Drawing.Size(173, 27);
            this.itemNhapHang.Text = "Báo cáo nhập hàng";
            this.itemNhapHang.Click += new System.EventHandler(this.itemNhapHang_Click);
            // 
            // itemDoanhThu
            // 
            this.itemDoanhThu.Name = "itemDoanhThu";
            this.itemDoanhThu.Size = new System.Drawing.Size(170, 27);
            this.itemDoanhThu.Text = "Báo cáo doanh thu";
            // 
            // itemTopSanPham
            // 
            this.itemTopSanPham.Name = "itemTopSanPham";
            this.itemTopSanPham.Size = new System.Drawing.Size(196, 27);
            this.itemTopSanPham.Text = "Báo cáo top sản phẩm";
            // 
            // UcMenuStripBaoCao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.menuStripBaoCao);
            this.Name = "UcMenuStripBaoCao";
            this.Size = new System.Drawing.Size(1032, 43);
            this.menuStripBaoCao.ResumeLayout(false);
            this.menuStripBaoCao.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripBaoCao;
        private System.Windows.Forms.ToolStripMenuItem itemBanHang;
        private System.Windows.Forms.ToolStripMenuItem itemNhapHang;
        private System.Windows.Forms.ToolStripMenuItem itemDoanhThu;
        private System.Windows.Forms.ToolStripMenuItem itemTopSanPham;
    }
}
