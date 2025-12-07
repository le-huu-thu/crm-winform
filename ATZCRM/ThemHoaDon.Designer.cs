namespace ATZCRM
{
    partial class ThemHoaDon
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
            this.textBoxGhiChu = new System.Windows.Forms.TextBox();
            this.labelGhiChu = new System.Windows.Forms.Label();
            this.textBoxTongTien = new System.Windows.Forms.TextBox();
            this.labelTongTien = new System.Windows.Forms.Label();
            this.comboBoxTrangThai = new System.Windows.Forms.ComboBox();
            this.labelTrangThai = new System.Windows.Forms.Label();
            this.comboBoxNhanVien = new System.Windows.Forms.ComboBox();
            this.labelNhanVien = new System.Windows.Forms.Label();
            this.comboBoxKhachHang = new System.Windows.Forms.ComboBox();
            this.labelKhachHang = new System.Windows.Forms.Label();
            this.textBoxMaHoaDon = new System.Windows.Forms.TextBox();
            this.labelMaHoaDon = new System.Windows.Forms.Label();
            this.groupBoxChiTiet = new System.Windows.Forms.GroupBox();
            this.buttonXoaSanPham = new System.Windows.Forms.Button();
            this.buttonThemSanPham = new System.Windows.Forms.Button();
            this.dataGridViewChiTiet = new System.Windows.Forms.DataGridView();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.groupBoxInfo.SuspendLayout();
            this.groupBoxChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // labelHeader
            // 
            this.labelHeader.AutoSize = true;
            this.labelHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.labelHeader.Location = new System.Drawing.Point(20, 15);
            this.labelHeader.Name = "labelHeader";
            this.labelHeader.Size = new Size(220, 37);
            this.labelHeader.TabIndex = 0;
            this.labelHeader.Text = "Tạo Hóa Đơn Mới";
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.textBoxGhiChu);
            this.groupBoxInfo.Controls.Add(this.labelGhiChu);
            this.groupBoxInfo.Controls.Add(this.textBoxTongTien);
            this.groupBoxInfo.Controls.Add(this.labelTongTien);
            this.groupBoxInfo.Controls.Add(this.comboBoxTrangThai);
            this.groupBoxInfo.Controls.Add(this.labelTrangThai);
            this.groupBoxInfo.Controls.Add(this.comboBoxNhanVien);
            this.groupBoxInfo.Controls.Add(this.labelNhanVien);
            this.groupBoxInfo.Controls.Add(this.comboBoxKhachHang);
            this.groupBoxInfo.Controls.Add(this.labelKhachHang);
            this.groupBoxInfo.Controls.Add(this.textBoxMaHoaDon);
            this.groupBoxInfo.Controls.Add(this.labelMaHoaDon);
            this.groupBoxInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBoxInfo.Location = new System.Drawing.Point(20, 60);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(740, 240);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Thông tin hóa đơn";
            // 
            // textBoxGhiChu
            // 
            this.textBoxGhiChu.Location = new System.Drawing.Point(150, 180);
            this.textBoxGhiChu.Multiline = true;
            this.textBoxGhiChu.Name = "textBoxGhiChu";
            this.textBoxGhiChu.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxGhiChu.Size = new System.Drawing.Size(300, 50);
            this.textBoxGhiChu.TabIndex = 11;
            // 
            // labelGhiChu
            // 
            this.labelGhiChu.AutoSize = true;
            this.labelGhiChu.Location = new System.Drawing.Point(30, 183);
            this.labelGhiChu.Name = "labelGhiChu";
            this.labelGhiChu.Size = new Size(66, 23);
            this.labelGhiChu.TabIndex = 10;
            this.labelGhiChu.Text = "Ghi chú:";
            // 
            // textBoxTongTien
            // 
            this.textBoxTongTien.Location = new System.Drawing.Point(150, 140);
            this.textBoxTongTien.Name = "textBoxTongTien";
            this.textBoxTongTien.ReadOnly = true;
            this.textBoxTongTien.Size = new Size(300, 30);
            this.textBoxTongTien.TabIndex = 9;
            this.textBoxTongTien.BackColor = SystemColors.Control;
            this.textBoxTongTien.Text = "0 VND";
            // 
            // labelTongTien
            // 
            this.labelTongTien.AutoSize = true;
            this.labelTongTien.Location = new System.Drawing.Point(30, 143);
            this.labelTongTien.Name = "labelTongTien";
            this.labelTongTien.Size = new Size(80, 23);
            this.labelTongTien.TabIndex = 8;
            this.labelTongTien.Text = "Tổng tiền:";
            // 
            // comboBoxTrangThai
            // 
            this.comboBoxTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTrangThai.FormattingEnabled = true;
            this.comboBoxTrangThai.Location = new System.Drawing.Point(150, 100);
            this.comboBoxTrangThai.Name = "comboBoxTrangThai";
            this.comboBoxTrangThai.Size = new Size(300, 31);
            this.comboBoxTrangThai.TabIndex = 7;
            // 
            // labelTrangThai
            // 
            this.labelTrangThai.AutoSize = true;
            this.labelTrangThai.Location = new System.Drawing.Point(30, 103);
            this.labelTrangThai.Name = "labelTrangThai";
            this.labelTrangThai.Size = new Size(81, 23);
            this.labelTrangThai.TabIndex = 6;
            this.labelTrangThai.Text = "Trạng thái:";
            // 
            // comboBoxNhanVien
            // 
            this.comboBoxNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxNhanVien.FormattingEnabled = true;
            this.comboBoxNhanVien.Location = new System.Drawing.Point(150, 60);
            this.comboBoxNhanVien.Name = "comboBoxNhanVien";
            this.comboBoxNhanVien.Size = new Size(300, 31);
            this.comboBoxNhanVien.TabIndex = 5;
            // 
            // labelNhanVien
            // 
            this.labelNhanVien.AutoSize = true;
            this.labelNhanVien.Location = new System.Drawing.Point(30, 63);
            this.labelNhanVien.Name = "labelNhanVien";
            this.labelNhanVien.Size = new Size(93, 23);
            this.labelNhanVien.TabIndex = 4;
            this.labelNhanVien.Text = "Nhân viên:";
            // 
            // comboBoxKhachHang
            // 
            this.comboBoxKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxKhachHang.FormattingEnabled = true;
            this.comboBoxKhachHang.Location = new System.Drawing.Point(480, 20);
            this.comboBoxKhachHang.Name = "comboBoxKhachHang";
            this.comboBoxKhachHang.Size = new Size(250, 31);
            this.comboBoxKhachHang.TabIndex = 3;
            // 
            // labelKhachHang
            // 
            this.labelKhachHang.AutoSize = true;
            this.labelKhachHang.Location = new System.Drawing.Point(480, 23);
            this.labelKhachHang.Name = "labelKhachHang";
            this.labelKhachHang.Size = new Size(111, 23);
            this.labelKhachHang.TabIndex = 2;
            this.labelKhachHang.Text = "Khách hàng:";
            // 
            // textBoxMaHoaDon
            // 
            this.textBoxMaHoaDon.Location = new System.Drawing.Point(150, 20);
            this.textBoxMaHoaDon.Name = "textBoxMaHoaDon";
            this.textBoxMaHoaDon.Size = new Size(300, 30);
            this.textBoxMaHoaDon.TabIndex = 1;
            // 
            // labelMaHoaDon
            // 
            this.labelMaHoaDon.AutoSize = true;
            this.labelMaHoaDon.Location = new System.Drawing.Point(30, 23);
            this.labelMaHoaDon.Name = "labelMaHoaDon";
            this.labelMaHoaDon.Size = new Size(96, 23);
            this.labelMaHoaDon.TabIndex = 0;
            this.labelMaHoaDon.Text = "Mã hóa đơn:";
            // 
            // groupBoxChiTiet
            // 
            this.groupBoxChiTiet.Controls.Add(this.buttonXoaSanPham);
            this.groupBoxChiTiet.Controls.Add(this.buttonThemSanPham);
            this.groupBoxChiTiet.Controls.Add(this.dataGridViewChiTiet);
            this.groupBoxChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBoxChiTiet.Location = new System.Drawing.Point(20, 310);
            this.groupBoxChiTiet.Name = "groupBoxChiTiet";
            this.groupBoxChiTiet.Size = new Size(740, 280);
            this.groupBoxChiTiet.TabIndex = 2;
            this.groupBoxChiTiet.TabStop = false;
            this.groupBoxChiTiet.Text = "Chi tiết hóa đơn";
            // 
            // buttonXoaSanPham
            // 
            this.buttonXoaSanPham.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.buttonXoaSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonXoaSanPham.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonXoaSanPham.ForeColor = System.Drawing.Color.White;
            this.buttonXoaSanPham.Location = new System.Drawing.Point(630, 240);
            this.buttonXoaSanPham.Name = "buttonXoaSanPham";
            this.buttonXoaSanPham.Size = new Size(100, 35);
            this.buttonXoaSanPham.TabIndex = 2;
            this.buttonXoaSanPham.Text = "Xóa sản phẩm";
            this.buttonXoaSanPham.UseVisualStyleBackColor = false;
            // 
            // buttonThemSanPham
            // 
            this.buttonThemSanPham.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.buttonThemSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonThemSanPham.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.buttonThemSanPham.ForeColor = System.Drawing.Color.White;
            this.buttonThemSanPham.Location = new System.Drawing.Point(520, 240);
            this.buttonThemSanPham.Name = "buttonThemSanPham";
            this.buttonThemSanPham.Size = new Size(100, 35);
            this.buttonThemSanPham.TabIndex = 1;
            this.buttonThemSanPham.Text = "Thêm sản phẩm";
            this.buttonThemSanPham.UseVisualStyleBackColor = false;
            // 
            // dataGridViewChiTiet
            // 
            this.dataGridViewChiTiet.AllowUserToAddRows = false;
            this.dataGridViewChiTiet.AllowUserToDeleteRows = false;
            this.dataGridViewChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewChiTiet.Location = new System.Drawing.Point(10, 30);
            this.dataGridViewChiTiet.Name = "dataGridViewChiTiet";
            this.dataGridViewChiTiet.ReadOnly = true;
            this.dataGridViewChiTiet.RowHeadersWidth = 51;
            this.dataGridViewChiTiet.Size = new Size(720, 200);
            this.dataGridViewChiTiet.TabIndex = 0;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(480, 600);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new Size(120, 40);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnHuy.ForeColor = System.Drawing.Color.White;
            this.btnHuy.Location = new System.Drawing.Point(620, 600);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new Size(120, 40);
            this.btnHuy.TabIndex = 4;
            this.btnHuy.Text = "Hủy bỏ";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // ThemHoaDon
            // 
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new Size(782, 653);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.groupBoxChiTiet);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.labelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ThemHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tạo Hóa Đơn";
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.groupBoxChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewChiTiet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelHeader;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label labelMaHoaDon;
        private System.Windows.Forms.TextBox textBoxMaHoaDon;
        private System.Windows.Forms.Label labelKhachHang;
        private System.Windows.Forms.ComboBox comboBoxKhachHang;
        private System.Windows.Forms.Label labelNhanVien;
        private System.Windows.Forms.ComboBox comboBoxNhanVien;
        private System.Windows.Forms.Label labelTrangThai;
        private System.Windows.Forms.ComboBox comboBoxTrangThai;
        private System.Windows.Forms.Label labelTongTien;
        private System.Windows.Forms.TextBox textBoxTongTien;
        private System.Windows.Forms.Label labelGhiChu;
        private System.Windows.Forms.TextBox textBoxGhiChu;
        private System.Windows.Forms.GroupBox groupBoxChiTiet;
        private System.Windows.Forms.DataGridView dataGridViewChiTiet;
        private System.Windows.Forms.Button buttonThemSanPham;
        private System.Windows.Forms.Button buttonXoaSanPham;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}

