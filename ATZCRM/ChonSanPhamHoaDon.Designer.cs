namespace ATZCRM
{
    partial class ChonSanPhamHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelHeader = new System.Windows.Forms.Label();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.labelThanhTien = new System.Windows.Forms.Label();
            this.labelGiaTien = new System.Windows.Forms.Label();
            this.numericUpDownSoLuong = new System.Windows.Forms.NumericUpDown();
            this.labelSoLuong = new System.Windows.Forms.Label();
            this.comboBoxKichCo = new System.Windows.Forms.ComboBox();
            this.labelKichCo = new System.Windows.Forms.Label();
            this.comboBoxMauSac = new System.Windows.Forms.ComboBox();
            this.labelMauSac = new System.Windows.Forms.Label();
            this.comboBoxSanPham = new System.Windows.Forms.ComboBox();
            this.labelSanPham = new System.Windows.Forms.Label();
            this.buttonXacNhan = new System.Windows.Forms.Button();
            this.buttonHuy = new System.Windows.Forms.Button();
            this.groupBoxInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSoLuong)).BeginInit();
            this.SuspendLayout();
            // 
            // labelHeader
            // 
            this.labelHeader.AutoSize = true;
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.labelHeader.Location = new System.Drawing.Point(20, 15);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new Size(180, 32);
            this.labelHeader.TabIndex = 0;
            this.labelHeader.Text = "Chọn Sản Phẩm";
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.labelThanhTien);
            this.groupBoxInfo.Controls.Add(this.labelGiaTien);
            this.groupBoxInfo.Controls.Add(this.numericUpDownSoLuong);
            this.groupBoxInfo.Controls.Add(this.labelSoLuong);
            this.groupBoxInfo.Controls.Add(this.comboBoxKichCo);
            this.groupBoxInfo.Controls.Add(this.labelKichCo);
            this.groupBoxInfo.Controls.Add(this.comboBoxMauSac);
            this.groupBoxInfo.Controls.Add(this.labelMauSac);
            this.groupBoxInfo.Controls.Add(this.comboBoxSanPham);
            this.groupBoxInfo.Controls.Add(this.labelSanPham);
            this.groupBoxInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBoxInfo.Location = new System.Drawing.Point(20, 60);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new Size(540, 280);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Thông tin sản phẩm";
            // 
            // labelThanhTien
            // 
            this.labelThanhTien.AutoSize = true;
            this.labelThanhTien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelThanhTien.ForeColor = System.Drawing.Color.Red;
            this.labelThanhTien.Location = new System.Drawing.Point(30, 240);
            this.labelThanhTien.Name = "labelThanhTien";
            this.labelThanhTien.Size = new Size(130, 23);
            this.labelThanhTien.TabIndex = 9;
            this.labelThanhTien.Text = "Thành tiền: 0 VND";
            // 
            // labelGiaTien
            // 
            this.labelGiaTien.AutoSize = true;
            this.labelGiaTien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelGiaTien.ForeColor = System.Drawing.Color.Red;
            this.labelGiaTien.Location = new System.Drawing.Point(30, 200);
            this.labelGiaTien.Name = "labelGiaTien";
            this.labelGiaTien.Size = new Size(89, 23);
            this.labelGiaTien.TabIndex = 8;
            this.labelGiaTien.Text = "Giá: 0 VND";
            // 
            // numericUpDownSoLuong
            // 
            this.numericUpDownSoLuong.Location = new System.Drawing.Point(150, 160);
            this.numericUpDownSoLuong.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownSoLuong.Name = "numericUpDownSoLuong";
            this.numericUpDownSoLuong.Size = new Size(300, 30);
            this.numericUpDownSoLuong.TabIndex = 7;
            this.numericUpDownSoLuong.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelSoLuong
            // 
            this.labelSoLuong.AutoSize = true;
            this.labelSoLuong.Location = new System.Drawing.Point(30, 163);
            this.labelSoLuong.Name = "labelSoLuong";
            this.labelSoLuong.Size = new Size(80, 23);
            this.labelSoLuong.TabIndex = 6;
            this.labelSoLuong.Text = "Số lượng:";
            // 
            // comboBoxKichCo
            // 
            this.comboBoxKichCo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxKichCo.FormattingEnabled = true;
            this.comboBoxKichCo.Location = new System.Drawing.Point(150, 120);
            this.comboBoxKichCo.Name = "comboBoxKichCo";
            this.comboBoxKichCo.Size = new Size(300, 31);
            this.comboBoxKichCo.TabIndex = 5;
            // 
            // labelKichCo
            // 
            this.labelKichCo.AutoSize = true;
            this.labelKichCo.Location = new System.Drawing.Point(30, 123);
            this.labelKichCo.Name = "labelKichCo";
            this.labelKichCo.Size = new Size(70, 23);
            this.labelKichCo.TabIndex = 4;
            this.labelKichCo.Text = "Kích cỡ:";
            // 
            // comboBoxMauSac
            // 
            this.comboBoxMauSac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMauSac.FormattingEnabled = true;
            this.comboBoxMauSac.Location = new System.Drawing.Point(150, 80);
            this.comboBoxMauSac.Name = "comboBoxMauSac";
            this.comboBoxMauSac.Size = new Size(300, 31);
            this.comboBoxMauSac.TabIndex = 3;
            // 
            // labelMauSac
            // 
            this.labelMauSac.AutoSize = true;
            this.labelMauSac.Location = new System.Drawing.Point(30, 83);
            this.labelMauSac.Name = "labelMauSac";
            this.labelMauSac.Size = new Size(75, 23);
            this.labelMauSac.TabIndex = 2;
            this.labelMauSac.Text = "Màu sắc:";
            // 
            // comboBoxSanPham
            // 
            this.comboBoxSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSanPham.FormattingEnabled = true;
            this.comboBoxSanPham.Location = new System.Drawing.Point(150, 40);
            this.comboBoxSanPham.Name = "comboBoxSanPham";
            this.comboBoxSanPham.Size = new Size(300, 31);
            this.comboBoxSanPham.TabIndex = 1;
            // 
            // labelSanPham
            // 
            this.labelSanPham.AutoSize = true;
            this.labelSanPham.Location = new System.Drawing.Point(30, 43);
            this.labelSanPham.Name = "labelSanPham";
            this.labelSanPham.Size = new Size(95, 23);
            this.labelSanPham.TabIndex = 0;
            this.labelSanPham.Text = "Sản phẩm:";
            // 
            // buttonXacNhan
            // 
            this.buttonXacNhan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.buttonXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonXacNhan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonXacNhan.ForeColor = System.Drawing.Color.White;
            this.buttonXacNhan.Location = new System.Drawing.Point(300, 360);
            this.buttonXacNhan.Name = "buttonXacNhan";
            this.buttonXacNhan.Size = new Size(120, 40);
            this.buttonXacNhan.TabIndex = 2;
            this.buttonXacNhan.Text = "Xác nhận";
            this.buttonXacNhan.UseVisualStyleBackColor = false;
            // 
            // buttonHuy
            // 
            this.buttonHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.buttonHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.buttonHuy.ForeColor = System.Drawing.Color.White;
            this.buttonHuy.Location = new System.Drawing.Point(440, 360);
            this.buttonHuy.Name = "buttonHuy";
            this.buttonHuy.Size = new Size(120, 40);
            this.buttonHuy.TabIndex = 3;
            this.buttonHuy.Text = "Hủy bỏ";
            this.buttonHuy.UseVisualStyleBackColor = false;
            // 
            // ChonSanPhamHoaDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new Size(582, 420);
            this.Controls.Add(this.buttonHuy);
            this.Controls.Add(this.buttonXacNhan);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.labelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChonSanPhamHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chọn Sản Phẩm";
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSoLuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label labelSanPham;
        private System.Windows.Forms.ComboBox comboBoxSanPham;
        private System.Windows.Forms.Label labelMauSac;
        private System.Windows.Forms.ComboBox comboBoxMauSac;
        private System.Windows.Forms.Label labelKichCo;
        private System.Windows.Forms.ComboBox comboBoxKichCo;
        private System.Windows.Forms.Label labelSoLuong;
        private System.Windows.Forms.NumericUpDown numericUpDownSoLuong;
        private System.Windows.Forms.Label labelGiaTien;
        private System.Windows.Forms.Label labelThanhTien;
        private System.Windows.Forms.Button buttonXacNhan;
        private System.Windows.Forms.Button buttonHuy;
    }
}

