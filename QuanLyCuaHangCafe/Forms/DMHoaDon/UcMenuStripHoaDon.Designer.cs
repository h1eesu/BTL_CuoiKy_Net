namespace QuanLyCuaHangCafe.Forms.DMHoaDon
{
    partial class UcMenuStripHoaDon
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
            this.menuStripHoaDon = new System.Windows.Forms.MenuStrip();
            this.itemHoaDonBan = new System.Windows.Forms.ToolStripMenuItem();
            this.itemHoaDonNhap = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripHoaDon.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStripHoaDon
            // 
            this.menuStripHoaDon.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStripHoaDon.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripHoaDon.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.itemHoaDonBan,
            this.itemHoaDonNhap});
            this.menuStripHoaDon.Location = new System.Drawing.Point(0, 0);
            this.menuStripHoaDon.Name = "menuStripHoaDon";
            this.menuStripHoaDon.Size = new System.Drawing.Size(1132, 31);
            this.menuStripHoaDon.TabIndex = 0;
            this.menuStripHoaDon.Text = "menuStrip1";
            this.menuStripHoaDon.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStripHoaDon_ItemClicked);
            // 
            // itemHoaDonBan
            // 
            this.itemHoaDonBan.Name = "itemHoaDonBan";
            this.itemHoaDonBan.Size = new System.Drawing.Size(124, 27);
            this.itemHoaDonBan.Text = "Hóa đơn bán";
            this.itemHoaDonBan.Click += new System.EventHandler(this.itemHoaDonBan_Click);
            // 
            // itemHoaDonNhap
            // 
            this.itemHoaDonNhap.Name = "itemHoaDonNhap";
            this.itemHoaDonNhap.Size = new System.Drawing.Size(134, 27);
            this.itemHoaDonNhap.Text = "Hóa đơn nhập";
            this.itemHoaDonNhap.Click += new System.EventHandler(this.itemHoaDonNhap_Click);
            // 
            // UcMenuStripHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.menuStripHoaDon);
            this.Name = "UcMenuStripHoaDon";
            this.Size = new System.Drawing.Size(1132, 43);
            this.menuStripHoaDon.ResumeLayout(false);
            this.menuStripHoaDon.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripHoaDon;
        private System.Windows.Forms.ToolStripMenuItem itemHoaDonBan;
        private System.Windows.Forms.ToolStripMenuItem itemHoaDonNhap;
    }
}
