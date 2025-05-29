using System;

namespace QuanLyCuaHangCafe.Forms.DMBaoCao.FormBanHang
{
    partial class UcBanHang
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dtgBanHang = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbTenSP = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panelThoigian = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbThoiGian = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnTImLai = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSoLuong = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnIn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgBanHang)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSoLuong)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgBanHang
            // 
            this.dtgBanHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgBanHang.Location = new System.Drawing.Point(17, 300);
            this.dtgBanHang.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtgBanHang.Name = "dtgBanHang";
            this.dtgBanHang.RowHeadersWidth = 51;
            this.dtgBanHang.RowTemplate.Height = 24;
            this.dtgBanHang.Size = new System.Drawing.Size(620, 560);
            this.dtgBanHang.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(142, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tên sản phẩm";
            // 
            // cmbTenSP
            // 
            this.cmbTenSP.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenSP.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenSP.FormattingEnabled = true;
            this.cmbTenSP.Items.AddRange(new object[] {
            "Tất cả"});
            this.cmbTenSP.Location = new System.Drawing.Point(148, 64);
            this.cmbTenSP.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbTenSP.Name = "cmbTenSP";
            this.cmbTenSP.Size = new System.Drawing.Size(208, 33);
            this.cmbTenSP.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(8, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 25);
            this.label3.TabIndex = 9;
            this.label3.Text = "Thời gian";
            // 
            // panelThoigian
            // 
            this.panelThoigian.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelThoigian.Location = new System.Drawing.Point(148, 111);
            this.panelThoigian.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelThoigian.Name = "panelThoigian";
            this.panelThoigian.Size = new System.Drawing.Size(425, 46);
            this.panelThoigian.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Báo cáo theo";
            // 
            // cmbThoiGian
            // 
            this.cmbThoiGian.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbThoiGian.FormattingEnabled = true;
            this.cmbThoiGian.Items.AddRange(new object[] {
            "Hôm nay",
            "Ngày",
            "Tháng",
            "Năm"});
            this.cmbThoiGian.Location = new System.Drawing.Point(148, 18);
            this.cmbThoiGian.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbThoiGian.Name = "cmbThoiGian";
            this.cmbThoiGian.Size = new System.Drawing.Size(112, 33);
            this.cmbThoiGian.TabIndex = 0;
            this.cmbThoiGian.SelectedIndexChanged += new System.EventHandler(this.cmbThoiGian_SelectedIndexChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnTimKiem);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.cmbThoiGian);
            this.panel1.Controls.Add(this.panelThoigian);
            this.panel1.Controls.Add(this.btnTImLai);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmbTenSP);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(17, 64);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(589, 168);
            this.panel1.TabIndex = 19;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Image = global::QuanLyCuaHangCafe.Properties.Resources.Find16;
            this.btnTimKiem.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTimKiem.Location = new System.Drawing.Point(410, 12);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(163, 44);
            this.btnTimKiem.TabIndex = 8;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnTImLai
            // 
            this.btnTImLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTImLai.Image = global::QuanLyCuaHangCafe.Properties.Resources.Refresh16;
            this.btnTImLai.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTImLai.Location = new System.Drawing.Point(410, 59);
            this.btnTImLai.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnTImLai.Name = "btnTImLai";
            this.btnTImLai.Size = new System.Drawing.Size(163, 44);
            this.btnTImLai.TabIndex = 9;
            this.btnTImLai.Text = "Làm mới";
            this.btnTImLai.UseVisualStyleBackColor = true;
            this.btnTImLai.Click += new System.EventHandler(this.btnTimLai_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(43, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(176, 30);
            this.label4.TabIndex = 20;
            this.label4.Text = "Thông tin báo cáo";
            // 
            // chartDoanhThu
            // 
            chartArea1.AxisY.LabelAutoFitMaxFontSize = 7;
            chartArea1.AxisY.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend1);
            this.chartDoanhThu.Location = new System.Drawing.Point(712, 46);
            this.chartDoanhThu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chartDoanhThu.Name = "chartDoanhThu";
            this.chartDoanhThu.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Grayscale;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDoanhThu.Series.Add(series1);
            this.chartDoanhThu.Size = new System.Drawing.Size(529, 308);
            this.chartDoanhThu.TabIndex = 21;
            this.chartDoanhThu.Text = "Tổng doanh thu";
            // 
            // chartSoLuong
            // 
            chartArea2.Name = "ChartArea1";
            this.chartSoLuong.ChartAreas.Add(chartArea2);
            legend2.Enabled = false;
            legend2.Name = "Legend1";
            this.chartSoLuong.Legends.Add(legend2);
            this.chartSoLuong.Location = new System.Drawing.Point(712, 381);
            this.chartSoLuong.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chartSoLuong.Name = "chartSoLuong";
            this.chartSoLuong.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Grayscale;
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartSoLuong.Series.Add(series2);
            this.chartSoLuong.Size = new System.Drawing.Size(529, 296);
            this.chartSoLuong.TabIndex = 22;
            this.chartSoLuong.Text = "Tổng số lượng";
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Image = global::QuanLyCuaHangCafe.Properties.Resources.print;
            this.btnIn.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIn.Location = new System.Drawing.Point(429, 249);
            this.btnIn.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(164, 44);
            this.btnIn.TabIndex = 18;
            this.btnIn.Text = "In báo cáo";
            this.btnIn.UseVisualStyleBackColor = true;
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            // 
            // UcBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chartSoLuong);
            this.Controls.Add(this.chartDoanhThu);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.dtgBanHang);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UcBanHang";
            this.Size = new System.Drawing.Size(1271, 875);
            this.Load += new System.EventHandler(this.UcBanHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgBanHang)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSoLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgBanHang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbTenSP;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnTImLai;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.ComboBox cmbThoiGian;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panelThoigian;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSoLuong;
    }
}
