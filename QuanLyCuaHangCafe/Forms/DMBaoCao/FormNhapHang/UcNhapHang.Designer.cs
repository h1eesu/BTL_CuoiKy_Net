namespace QuanLyCuaHangCafe.Forms.DMBaoCao.FormNhapHang
{
    partial class UcNhapHang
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
            this.dataGridViewNhapHang = new System.Windows.Forms.DataGridView();
            this.btnIn = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.chkBoqua = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.rbtnKhoang = new System.Windows.Forms.RadioButton();
            this.rbtnTatCa = new System.Windows.Forms.RadioButton();
            this.maskedNgayKt = new System.Windows.Forms.MaskedTextBox();
            this.maskedNgayBd = new System.Windows.Forms.MaskedTextBox();
            this.btnXuat = new System.Windows.Forms.Button();
            this.btnTimLai = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.cmbTenNCC = new System.Windows.Forms.ComboBox();
            this.cmbTenSP = new System.Windows.Forms.ComboBox();
            this.cmbTenNV = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNhapHang)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewNhapHang
            // 
            this.dataGridViewNhapHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNhapHang.Location = new System.Drawing.Point(15, 357);
            this.dataGridViewNhapHang.Name = "dataGridViewNhapHang";
            this.dataGridViewNhapHang.RowHeadersWidth = 51;
            this.dataGridViewNhapHang.RowTemplate.Height = 24;
            this.dataGridViewNhapHang.Size = new System.Drawing.Size(1000, 330);
            this.dataGridViewNhapHang.TabIndex = 0;
            // 
            // btnIn
            // 
            this.btnIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIn.Location = new System.Drawing.Point(542, 305);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(90, 35);
            this.btnIn.TabIndex = 36;
            this.btnIn.Text = "In báo cáo";
            this.btnIn.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(504, 55);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 20);
            this.label6.TabIndex = 35;
            this.label6.Text = "Thời gian";
            // 
            // chkBoqua
            // 
            this.chkBoqua.AutoSize = true;
            this.chkBoqua.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkBoqua.Location = new System.Drawing.Point(405, 223);
            this.chkBoqua.Name = "chkBoqua";
            this.chkBoqua.Size = new System.Drawing.Size(134, 24);
            this.chkBoqua.TabIndex = 34;
            this.chkBoqua.Text = "Bỏ qua bộ lọc";
            this.chkBoqua.UseVisualStyleBackColor = true;
            this.chkBoqua.CheckedChanged += new System.EventHandler(this.chkBoqua_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(761, 115);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 20);
            this.label5.TabIndex = 33;
            this.label5.Text = "đến";
            // 
            // rbtnKhoang
            // 
            this.rbtnKhoang.AutoSize = true;
            this.rbtnKhoang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnKhoang.Location = new System.Drawing.Point(528, 82);
            this.rbtnKhoang.Name = "rbtnKhoang";
            this.rbtnKhoang.Size = new System.Drawing.Size(86, 24);
            this.rbtnKhoang.TabIndex = 32;
            this.rbtnKhoang.TabStop = true;
            this.rbtnKhoang.Text = "Khoảng";
            this.rbtnKhoang.UseVisualStyleBackColor = true;
            this.rbtnKhoang.CheckedChanged += new System.EventHandler(this.rbtnKhoang_CheckedChanged);
            // 
            // rbtnTatCa
            // 
            this.rbtnTatCa.AutoSize = true;
            this.rbtnTatCa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtnTatCa.Location = new System.Drawing.Point(528, 154);
            this.rbtnTatCa.Name = "rbtnTatCa";
            this.rbtnTatCa.Size = new System.Drawing.Size(77, 24);
            this.rbtnTatCa.TabIndex = 31;
            this.rbtnTatCa.TabStop = true;
            this.rbtnTatCa.Text = "Tất cả";
            this.rbtnTatCa.UseVisualStyleBackColor = true;
            // 
            // maskedNgayKt
            // 
            this.maskedNgayKt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedNgayKt.Location = new System.Drawing.Point(803, 112);
            this.maskedNgayKt.Mask = "00 / 00 / 0000";
            this.maskedNgayKt.Name = "maskedNgayKt";
            this.maskedNgayKt.Size = new System.Drawing.Size(188, 27);
            this.maskedNgayKt.TabIndex = 30;
            this.maskedNgayKt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.maskedNgayKt.ValidatingType = typeof(System.DateTime);
            // 
            // maskedNgayBd
            // 
            this.maskedNgayBd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.maskedNgayBd.Location = new System.Drawing.Point(567, 112);
            this.maskedNgayBd.Mask = "00 / 00 / 0000";
            this.maskedNgayBd.Name = "maskedNgayBd";
            this.maskedNgayBd.Size = new System.Drawing.Size(188, 27);
            this.maskedNgayBd.TabIndex = 29;
            this.maskedNgayBd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnXuat
            // 
            this.btnXuat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuat.Location = new System.Drawing.Point(696, 305);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(90, 35);
            this.btnXuat.TabIndex = 28;
            this.btnXuat.Text = "Xuất";
            this.btnXuat.UseVisualStyleBackColor = true;
            // 
            // btnTimLai
            // 
            this.btnTimLai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimLai.Location = new System.Drawing.Point(382, 305);
            this.btnTimLai.Name = "btnTimLai";
            this.btnTimLai.Size = new System.Drawing.Size(90, 35);
            this.btnTimLai.TabIndex = 27;
            this.btnTimLai.Text = "Tìm Lại";
            this.btnTimLai.UseVisualStyleBackColor = true;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Location = new System.Drawing.Point(224, 305);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(90, 35);
            this.btnTimKiem.TabIndex = 26;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // cmbTenNCC
            // 
            this.cmbTenNCC.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenNCC.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTenNCC.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenNCC.FormattingEnabled = true;
            this.cmbTenNCC.Location = new System.Drawing.Point(175, 165);
            this.cmbTenNCC.Name = "cmbTenNCC";
            this.cmbTenNCC.Size = new System.Drawing.Size(234, 28);
            this.cmbTenNCC.TabIndex = 25;
            // 
            // cmbTenSP
            // 
            this.cmbTenSP.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenSP.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenSP.FormattingEnabled = true;
            this.cmbTenSP.Location = new System.Drawing.Point(175, 109);
            this.cmbTenSP.Name = "cmbTenSP";
            this.cmbTenSP.Size = new System.Drawing.Size(234, 28);
            this.cmbTenSP.TabIndex = 24;
            // 
            // cmbTenNV
            // 
            this.cmbTenNV.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTenNV.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTenNV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbTenNV.FormattingEnabled = true;
            this.cmbTenNV.Location = new System.Drawing.Point(175, 52);
            this.cmbTenNV.Name = "cmbTenNV";
            this.cmbTenNV.Size = new System.Drawing.Size(234, 28);
            this.cmbTenNV.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(533, 114);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "Từ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(41, 168);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 23);
            this.label3.TabIndex = 21;
            this.label3.Text = "Tên NCC";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(41, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 23);
            this.label2.TabIndex = 20;
            this.label2.Text = "Tên sản phẩm";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 23);
            this.label1.TabIndex = 19;
            this.label1.Text = "Tên nhân viên";
            // 
            // UcNhapHang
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
            this.Controls.Add(this.dataGridViewNhapHang);
            this.Name = "UcNhapHang";
            this.Size = new System.Drawing.Size(1030, 700);
            this.Load += new System.EventHandler(this.UcNhapHang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNhapHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewNhapHang;
        private System.Windows.Forms.Button btnIn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkBoqua;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton rbtnKhoang;
        private System.Windows.Forms.RadioButton rbtnTatCa;
        private System.Windows.Forms.MaskedTextBox maskedNgayKt;
        private System.Windows.Forms.MaskedTextBox maskedNgayBd;
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.Button btnTimLai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.ComboBox cmbTenNCC;
        private System.Windows.Forms.ComboBox cmbTenSP;
        private System.Windows.Forms.ComboBox cmbTenNV;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}
