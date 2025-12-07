namespace ATZCRM
{
    partial class HoaDonCard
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
            panel1 = new Panel();
            radioButtonChon = new RadioButton();
            btnXemChiTiet = new Button();
            labelTongTien = new Label();
            labelTrangThai = new Label();
            labelTenHoaDon = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButtonChon);
            panel1.Controls.Add(btnXemChiTiet);
            panel1.Controls.Add(labelTongTien);
            panel1.Controls.Add(labelTrangThai);
            panel1.Controls.Add(labelTenHoaDon);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(12);
            panel1.Size = new Size(320, 120);
            panel1.TabIndex = 0;
            // 
            // radioButtonChon
            // 
            radioButtonChon.AutoSize = true;
            radioButtonChon.Location = new Point(290, 12);
            radioButtonChon.Name = "radioButtonChon";
            radioButtonChon.Size = new Size(17, 16);
            radioButtonChon.TabIndex = 5;
            radioButtonChon.TabStop = true;
            radioButtonChon.UseVisualStyleBackColor = true;
            radioButtonChon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.BackColor = Color.FromArgb(0, 123, 255);
            btnXemChiTiet.FlatStyle = FlatStyle.Flat;
            btnXemChiTiet.ForeColor = Color.White;
            btnXemChiTiet.Location = new Point(100, 75);
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.Size = new Size(100, 32);
            btnXemChiTiet.TabIndex = 4;
            btnXemChiTiet.Text = "Xem chi tiết";
            btnXemChiTiet.UseVisualStyleBackColor = false;
            btnXemChiTiet.Click += btnXemChiTiet_Click;
            // 
            // labelTenHoaDon
            // 
            labelTenHoaDon.AutoSize = true;
            labelTenHoaDon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelTenHoaDon.Location = new Point(100, 12);
            labelTenHoaDon.Name = "labelTenHoaDon";
            labelTenHoaDon.Size = new Size(119, 23);
            labelTenHoaDon.TabIndex = 0;
            labelTenHoaDon.Text = "Tên hóa đơn";
            // 
            // labelTrangThai
            // 
            labelTrangThai.AutoSize = true;
            labelTrangThai.Font = new Font("Segoe UI", 9F);
            labelTrangThai.ForeColor = SystemColors.GrayText;
            labelTrangThai.Location = new Point(100, 35);
            labelTrangThai.Name = "labelTrangThai";
            labelTrangThai.Size = new Size(70, 20);
            labelTrangThai.TabIndex = 1;
            labelTrangThai.Text = "Trạng thái";
            // 
            // labelTongTien
            // 
            labelTongTien.AutoSize = true;
            labelTongTien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelTongTien.ForeColor = Color.Red;
            labelTongTien.Location = new Point(100, 55);
            labelTongTien.Name = "labelTongTien";
            labelTongTien.Size = new Size(89, 20);
            labelTongTien.TabIndex = 2;
            labelTongTien.Text = "Tổng tiền: 0";
            // 
            // HoaDonCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(panel1);
            Margin = new Padding(8);
            Name = "HoaDonCard";
            Size = new Size(320, 120);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label labelTenHoaDon;
        private Label labelTrangThai;
        private Label labelTongTien;
        private Button btnXemChiTiet;
        private RadioButton radioButtonChon;
    }
}

