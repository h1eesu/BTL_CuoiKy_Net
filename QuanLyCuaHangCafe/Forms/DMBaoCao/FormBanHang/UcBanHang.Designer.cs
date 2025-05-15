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
            this.dataGridViewBanHang = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbTenNV = new System.Windows.Forms.ComboBox();
            this.cmbTenSP = new System.Windows.Forms.ComboBox();
            this.cmbTenNCC = new System.Windows.Forms.ComboBox();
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
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBanHang)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewBanHang
            // 
            this.dataGridViewBanHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBanHang.Location = new System.Drawing.Point(15, 357);
            this.dataGridViewBanHang.Name = "dataGridViewBanHang";
            this.dataGridViewBanHang.RowHeadersWidth = 51;
            this.dataGridViewBanHang.RowTemplate.Height = 24;
            this.dataGridViewBanHang.Size = new System.Drawing.Size(1000, 330);
            this.dataGridViewBanHang.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 23);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tên nhân viên";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tên sản phẩm";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 23);
            this.label3.TabIndex = 3;
            this.label3.Text = "Tên NCC";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(533, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Từ";
            // 
            // cmbTenNV
            // 
            this.cmbTenNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenNV.FormattingEnabled = true;
            this.cmbTenNV.Location = new System.Drawing.Point(175, 52);
            this.cmbTenNV.Name = "cmbTenNV";
            this.cmbTenNV.Size = new System.Drawing.Size(234, 28);
            this.cmbTenNV.TabIndex = 5;
            this.cmbTenNV.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenNV.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            // 
            // cmbTenSP
            // 
            this.cmbTenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenSP.FormattingEnabled = true;
            this.cmbTenSP.Location = new System.Drawing.Point(175, 109);
            this.cmbTenSP.Name = "cmbTenSP";
            this.cmbTenSP.Size = new System.Drawing.Size(234, 28);
            this.cmbTenSP.TabIndex = 6;
            this.cmbTenSP.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenSP.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            // 
            // cmbTenNCC
            // 
            this.cmbTenNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenNCC.FormattingEnabled = true;
            this.cmbTenNCC.Location = new System.Drawing.Point(175, 165);
            this.cmbTenNCC.Name = "cmbTenNCC";
            this.cmbTenNCC.Size = new System.Drawing.Size(234, 28);
            this.cmbTenNCC.TabIndex = 7;
            this.cmbTenNCC.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenNCC.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Location = new System.Drawing.Point(224, 305);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(90, 35);
            this.btnTimKiem.TabIndex = 8;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // btnTimLai
            // 
            this.btnTimLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimLai.Location = new System.Drawing.Point(382, 305);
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
            this.btnXuat.Location = new System.Drawing.Point(696, 305);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(90, 35);
            this.btnXuat.TabIndex = 10;
            this.btnXuat.Text = "Xuất";
            this.btnXuat.UseVisualStyleBackColor = true;
            // 
            // maskedNgayBd
            // 
            this.maskedNgayBd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedNgayBd.Location = new System.Drawing.Point(567, 112);
            this.maskedNgayBd.Mask = "00 / 00 / 0000";
            this.maskedNgayBd.Name = "maskedNgayBd";
            this.maskedNgayBd.Size = new System.Drawing.Size(188, 27);
            this.maskedNgayBd.TabIndex = 11;
            this.maskedNgayBd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // maskedNgayKt
            // 
            this.maskedNgayKt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedNgayKt.Location = new System.Drawing.Point(803, 112);
            this.maskedNgayKt.Mask = "00 / 00 / 0000";
            this.maskedNgayKt.Name = "maskedNgayKt";
            this.maskedNgayKt.Size = new System.Drawing.Size(188, 27);
            this.maskedNgayKt.TabIndex = 12;
            this.maskedNgayKt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.maskedNgayKt.ValidatingType = typeof(System.DateTime);
            // 
            // rbtnTatCa
            // 
            this.rbtnTatCa.AutoSize = true;
            this.rbtnTatCa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnTatCa.Location = new System.Drawing.Point(528, 154);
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
            this.rbtnKhoang.Location = new System.Drawing.Point(528, 82);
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
            this.label5.Location = new System.Drawing.Point(761, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 20);
            this.label5.TabIndex = 15;
            this.label5.Text = "đến";
            // 
            // chkBoqua
            // 
            this.chkBoqua.AutoSize = true;
            this.chkBoqua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBoqua.Location = new System.Drawing.Point(405, 223);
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
            this.label6.Location = new System.Drawing.Point(504, 55);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 20);
            this.label6.TabIndex = 17;
            this.label6.Text = "Thời gian";
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Location = new System.Drawing.Point(542, 305);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(90, 35);
            this.btnIn.TabIndex = 18;
            this.btnIn.Text = "In báo cáo";
            this.btnIn.UseVisualStyleBackColor = true;
            // 
            // UcBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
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
            this.Controls.Add(this.cmbTenNCC);
            this.Controls.Add(this.cmbTenSP);
            this.Controls.Add(this.cmbTenNV);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewBanHang);
            this.Name = "UcBanHang";
            this.Size = new System.Drawing.Size(1030, 700);
            this.Load += new System.EventHandler(this.UcBanHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBanHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewBanHang;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbTenNV;
        private System.Windows.Forms.ComboBox cmbTenSP;
        private System.Windows.Forms.ComboBox cmbTenNCC;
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
    }
}
