namespace ATZCRM
{
    partial class SanPhamCard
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
            pictureBoxSanPham = new PictureBox();
            labelGiaTien = new Label();
            labelMaSanPham = new Label();
            labelTenSanPham = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxSanPham).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButtonChon);
            panel1.Controls.Add(btnXemChiTiet);
            panel1.Controls.Add(pictureBoxSanPham);
            panel1.Controls.Add(labelGiaTien);
            panel1.Controls.Add(labelMaSanPham);
            panel1.Controls.Add(labelTenSanPham);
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
            // pictureBoxSanPham
            // 
            pictureBoxSanPham.Location = new Point(12, 12);
            pictureBoxSanPham.Name = "pictureBoxSanPham";
            pictureBoxSanPham.Size = new Size(80, 80);
            pictureBoxSanPham.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxSanPham.TabIndex = 0;
            pictureBoxSanPham.TabStop = false;
            // 
            // labelGiaTien
            // 
            labelGiaTien.AutoSize = true;
            labelGiaTien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelGiaTien.ForeColor = Color.Red;
            labelGiaTien.Location = new Point(100, 55);
            labelGiaTien.Name = "labelGiaTien";
            labelGiaTien.Size = new Size(49, 20);
            labelGiaTien.TabIndex = 3;
            labelGiaTien.Text = "Giá: 0";
            // 
            // labelMaSanPham
            // 
            labelMaSanPham.AutoSize = true;
            labelMaSanPham.Font = new Font("Segoe UI", 9F);
            labelMaSanPham.ForeColor = SystemColors.GrayText;
            labelMaSanPham.Location = new Point(100, 35);
            labelMaSanPham.Name = "labelMaSanPham";
            labelMaSanPham.Size = new Size(77, 20);
            labelMaSanPham.TabIndex = 2;
            labelMaSanPham.Text = "Mã: SP001";
            // 
            // labelTenSanPham
            // 
            labelTenSanPham.AutoSize = true;
            labelTenSanPham.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelTenSanPham.Location = new Point(100, 12);
            labelTenSanPham.Name = "labelTenSanPham";
            labelTenSanPham.Size = new Size(119, 23);
            labelTenSanPham.TabIndex = 1;
            labelTenSanPham.Text = "Tên sản phẩm";
            // 
            // SanPhamCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(panel1);
            Margin = new Padding(8);
            Name = "SanPhamCard";
            Size = new Size(320, 120);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxSanPham).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBoxSanPham;
        private Label labelTenSanPham;
        private Label labelMaSanPham;
        private Label labelGiaTien;
        private Button btnXemChiTiet;
        private RadioButton radioButtonChon;
    }
}
