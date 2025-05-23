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
            this.dtgBanHang = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbTenNV = new System.Windows.Forms.ComboBox();
            this.cmbTenSP = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnTimLai = new System.Windows.Forms.Button();
            this.btnXuat = new System.Windows.Forms.Button();
            this.maskedNgayBd = new System.Windows.Forms.MaskedTextBox();
            this.maskedNgayKt = new System.Windows.Forms.MaskedTextBox();
            this.rbtnTatCa = new System.Windows.Forms.RadioButton();
            this.rbtnKhoang = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.chkBoqua = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnIn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTongSoLuong = new System.Windows.Forms.TextBox();
            this.txtTongDoanhThu = new System.Windows.Forms.TextBox();
            this.dtgChiTietBanHang = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dtgBanHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgChiTietBanHang)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgBanHang
            // 
            this.dtgBanHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgBanHang.Location = new System.Drawing.Point(15, 301);
            this.dtgBanHang.Name = "dtgBanHang";
            this.dtgBanHang.RowHeadersWidth = 51;
            this.dtgBanHang.RowTemplate.Height = 24;
            this.dtgBanHang.Size = new System.Drawing.Size(517, 386);
            this.dtgBanHang.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(57, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tên nhân viên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(57, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên sản phẩm";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(528, 77);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Từ";
            // 
            // cmbTenNV
            // 
            this.cmbTenNV.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenNV.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTenNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenNV.FormattingEnabled = true;
            this.cmbTenNV.Location = new System.Drawing.Point(191, 28);
            this.cmbTenNV.Name = "cmbTenNV";
            this.cmbTenNV.Size = new System.Drawing.Size(234, 28);
            this.cmbTenNV.TabIndex = 5;
            // 
            // cmbTenSP
            // 
            this.cmbTenSP.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenSP.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenSP.FormattingEnabled = true;
            this.cmbTenSP.Location = new System.Drawing.Point(191, 79);
            this.cmbTenSP.Name = "cmbTenSP";
            this.cmbTenSP.Size = new System.Drawing.Size(234, 28);
            this.cmbTenSP.TabIndex = 6;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Location = new System.Drawing.Point(213, 189);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(90, 35);
            this.btnTimKiem.TabIndex = 8;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnTimLai
            // 
            this.btnTimLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimLai.Location = new System.Drawing.Point(371, 189);
            this.btnTimLai.Name = "btnTimLai";
            this.btnTimLai.Size = new System.Drawing.Size(90, 35);
            this.btnTimLai.TabIndex = 9;
            this.btnTimLai.Text = "Tìm Lại";
            this.btnTimLai.UseVisualStyleBackColor = true;
            this.btnTimLai.Click += new System.EventHandler(this.btnTimLai_Click);
            // 
            // btnXuat
            // 
            this.btnXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuat.Location = new System.Drawing.Point(685, 189);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(90, 35);
            this.btnXuat.TabIndex = 10;
            this.btnXuat.Text = "Xuất";
            this.btnXuat.UseVisualStyleBackColor = true;
            // 
            // maskedNgayBd
            // 
            this.maskedNgayBd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedNgayBd.Location = new System.Drawing.Point(562, 75);
            this.maskedNgayBd.Mask = "0000-00-00";
            this.maskedNgayBd.Name = "maskedNgayBd";
            this.maskedNgayBd.Size = new System.Drawing.Size(188, 27);
            this.maskedNgayBd.TabIndex = 11;
            this.maskedNgayBd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.maskedNgayBd.ValidatingType = typeof(System.DateTime);
            this.maskedNgayBd.Leave += new System.EventHandler(this.maskedNgayBd_Leave);
            // 
            // maskedNgayKt
            // 
            this.maskedNgayKt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedNgayKt.Location = new System.Drawing.Point(798, 75);
            this.maskedNgayKt.Mask = "0000-00-00";
            this.maskedNgayKt.Name = "maskedNgayKt";
            this.maskedNgayKt.Size = new System.Drawing.Size(188, 27);
            this.maskedNgayKt.TabIndex = 12;
            this.maskedNgayKt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.maskedNgayKt.ValidatingType = typeof(System.DateTime);
            this.maskedNgayKt.Leave += new System.EventHandler(this.maskedNgayKt_Leave);
            // 
            // rbtnTatCa
            // 
            this.rbtnTatCa.AutoSize = true;
            this.rbtnTatCa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnTatCa.Location = new System.Drawing.Point(523, 108);
            this.rbtnTatCa.Name = "rbtnTatCa";
            this.rbtnTatCa.Size = new System.Drawing.Size(77, 24);
            this.rbtnTatCa.TabIndex = 13;
            this.rbtnTatCa.TabStop = true;
            this.rbtnTatCa.Text = "Tất cả";
            this.rbtnTatCa.UseVisualStyleBackColor = true;
            // 
            // rbtnKhoang
            // 
            this.rbtnKhoang.AutoSize = true;
            this.rbtnKhoang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnKhoang.Location = new System.Drawing.Point(523, 45);
            this.rbtnKhoang.Name = "rbtnKhoang";
            this.rbtnKhoang.Size = new System.Drawing.Size(86, 24);
            this.rbtnKhoang.TabIndex = 14;
            this.rbtnKhoang.TabStop = true;
            this.rbtnKhoang.Text = "Khoảng";
            this.rbtnKhoang.UseVisualStyleBackColor = true;
            this.rbtnKhoang.CheckedChanged += new System.EventHandler(this.rbtnKhoang_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(756, 78);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 20);
            this.label5.TabIndex = 15;
            this.label5.Text = "đến";
            // 
            // chkBoqua
            // 
            this.chkBoqua.AutoSize = true;
            this.chkBoqua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBoqua.Location = new System.Drawing.Point(244, 147);
            this.chkBoqua.Name = "chkBoqua";
            this.chkBoqua.Size = new System.Drawing.Size(134, 24);
            this.chkBoqua.TabIndex = 16;
            this.chkBoqua.Text = "Bỏ qua bộ lọc";
            this.chkBoqua.UseVisualStyleBackColor = true;
            this.chkBoqua.CheckedChanged += new System.EventHandler(this.chkBoqua_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(499, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 20);
            this.label6.TabIndex = 17;
            this.label6.Text = "Thời gian";
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Location = new System.Drawing.Point(531, 189);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(90, 35);
            this.btnIn.TabIndex = 18;
            this.btnIn.Text = "In báo cáo";
            this.btnIn.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(814, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 18);
            this.label3.TabIndex = 19;
            this.label3.Text = "Tổng số lượng";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(814, 202);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 18);
            this.label7.TabIndex = 20;
            this.label7.Text = "Tổng doanh thu";
            // 
            // txtTongSoLuong
            // 
            this.txtTongSoLuong.Enabled = false;
            this.txtTongSoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongSoLuong.Location = new System.Drawing.Point(817, 147);
            this.txtTongSoLuong.Name = "txtTongSoLuong";
            this.txtTongSoLuong.Size = new System.Drawing.Size(198, 27);
            this.txtTongSoLuong.TabIndex = 21;
            // 
            // txtTongDoanhThu
            // 
            this.txtTongDoanhThu.Enabled = false;
            this.txtTongDoanhThu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTongDoanhThu.Location = new System.Drawing.Point(817, 223);
            this.txtTongDoanhThu.Name = "txtTongDoanhThu";
            this.txtTongDoanhThu.Size = new System.Drawing.Size(198, 27);
            this.txtTongDoanhThu.TabIndex = 22;
            // 
            // dtgChiTietBanHang
            // 
            this.dtgChiTietBanHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgChiTietBanHang.Location = new System.Drawing.Point(562, 301);
            this.dtgChiTietBanHang.Name = "dtgChiTietBanHang";
            this.dtgChiTietBanHang.RowHeadersWidth = 51;
            this.dtgChiTietBanHang.RowTemplate.Height = 24;
            this.dtgChiTietBanHang.Size = new System.Drawing.Size(453, 386);
            this.dtgChiTietBanHang.TabIndex = 23;
            // 
            // UcBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dtgChiTietBanHang);
            this.Controls.Add(this.txtTongDoanhThu);
            this.Controls.Add(this.txtTongSoLuong);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnIn);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.chkBoqua);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.rbtnKhoang);
            this.Controls.Add(this.rbtnTatCa);
            this.Controls.Add(this.maskedNgayKt);
            this.Controls.Add(this.maskedNgayBd);
            this.Controls.Add(this.btnXuat);
            this.Controls.Add(this.btnTimLai);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.cmbTenSP);
            this.Controls.Add(this.cmbTenNV);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtgBanHang);
            this.Name = "UcBanHang";
            this.Size = new System.Drawing.Size(1030, 700);
            this.Load += new System.EventHandler(this.UcBanHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgBanHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtgChiTietBanHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgBanHang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbTenNV;
        private System.Windows.Forms.ComboBox cmbTenSP;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnTimLai;
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.MaskedTextBox maskedNgayBd;
        private System.Windows.Forms.MaskedTextBox maskedNgayKt;
        private System.Windows.Forms.RadioButton rbtnTatCa;
        private System.Windows.Forms.RadioButton rbtnKhoang;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkBoqua;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTongSoLuong;
        private System.Windows.Forms.TextBox txtTongDoanhThu;
        private System.Windows.Forms.DataGridView dtgChiTietBanHang;
    }
}
