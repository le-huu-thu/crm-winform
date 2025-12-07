namespace ATZCRM
{
    partial class KhachHangCard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KhachHangCard));
            panel1 = new Panel();
            radioButtonChon = new RadioButton();
            btnXemChiTiet = new Button();
            pictureBox1 = new PictureBox();
            lbTrangThai = new Label();
            lbKhachHangName = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButtonChon);
            panel1.Controls.Add(btnXemChiTiet);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lbTrangThai);
            panel1.Controls.Add(lbKhachHangName);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(12);
            panel1.Size = new Size(320, 120);
            panel1.TabIndex = 0;
            // 
            // radioButtonChon
            // 
            radioButtonChon.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            radioButtonChon.AutoSize = true;
            radioButtonChon.Location = new Point(288, 12);
            radioButtonChon.Name = "radioButtonChon";
            radioButtonChon.Size = new Size(17, 16);
            radioButtonChon.TabIndex = 4;
            radioButtonChon.TabStop = true;
            radioButtonChon.UseVisualStyleBackColor = true;
            // 
            // btnXemChiTiet
            // 
            btnXemChiTiet.BackColor = Color.FromArgb(0, 123, 255);
            btnXemChiTiet.FlatStyle = FlatStyle.Flat;
            btnXemChiTiet.ForeColor = Color.White;
            btnXemChiTiet.Location = new Point(100, 75);
            btnXemChiTiet.Name = "btnXemChiTiet";
            btnXemChiTiet.Size = new Size(100, 32);
            btnXemChiTiet.TabIndex = 3;
            btnXemChiTiet.Text = "Xem chi tiết";
            btnXemChiTiet.UseVisualStyleBackColor = false;
            btnXemChiTiet.Click += btnXemChiTiet_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 80);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lbTrangThai
            // 
            lbTrangThai.AutoSize = true;
            lbTrangThai.Font = new Font("Segoe UI", 9F);
            lbTrangThai.Location = new Point(100, 50);
            lbTrangThai.Name = "lbTrangThai";
            lbTrangThai.Size = new Size(50, 20);
            lbTrangThai.TabIndex = 1;
            lbTrangThai.Text = "label1";
            // 
            // lbKhachHangName
            // 
            lbKhachHangName.AutoSize = true;
            lbKhachHangName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbKhachHangName.Location = new Point(100, 20);
            lbKhachHangName.Name = "lbKhachHangName";
            lbKhachHangName.Size = new Size(59, 23);
            lbKhachHangName.TabIndex = 0;
            lbKhachHangName.Text = "label1";
            // 
            // KhachHangCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(panel1);
            Margin = new Padding(8);
            Name = "KhachHangCard";
            Size = new Size(320, 120);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lbTrangThai;
        private Label lbKhachHangName;
        private PictureBox pictureBox1;
        private Button btnXemChiTiet;
        private RadioButton radioButtonChon;
    }
}
