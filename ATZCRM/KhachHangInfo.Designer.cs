namespace ATZCRM
{
    partial class KhachHangInfo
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
            labelHoTen = new Label();
            labelSoDienThoai = new Label();
            labelEmail = new Label();
            labelDiaChi = new Label();
            labelMaKH = new Label();
            btnEdit = new Button();
            btnDelete = new Button();
            txtHoTen = new TextBox();
            txtSoDienThoai = new TextBox();
            txtEmail = new TextBox();
            txtDiaChi = new TextBox();
            SuspendLayout();
            // 
            // labelHoTen
            // 
            labelHoTen.AutoSize = true;
            labelHoTen.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelHoTen.ForeColor = SystemColors.ActiveCaptionText;
            labelHoTen.Location = new Point(21, 22);
            labelHoTen.Name = "labelHoTen";
            labelHoTen.Size = new Size(106, 28);
            labelHoTen.TabIndex = 0;
            labelHoTen.Text = "Họ Và Tên";
            // 
            // labelSoDienThoai
            // 
            labelSoDienThoai.AutoSize = true;
            labelSoDienThoai.BackColor = SystemColors.ControlLight;
            labelSoDienThoai.ForeColor = SystemColors.ControlDarkDark;
            labelSoDienThoai.Location = new Point(21, 59);
            labelSoDienThoai.Name = "labelSoDienThoai";
            labelSoDienThoai.Size = new Size(89, 20);
            labelSoDienThoai.TabIndex = 1;
            labelSoDienThoai.Text = "0777642571";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(421, 93);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(150, 20);
            labelEmail.TabIndex = 2;
            labelEmail.Text = "example@gmail.com";
            // 
            // labelDiaChi
            // 
            labelDiaChi.Location = new Point(421, 124);
            labelDiaChi.MaximumSize = new Size(200, 0);
            labelDiaChi.Name = "labelDiaChi";
            labelDiaChi.Size = new Size(200, 40);
            labelDiaChi.TabIndex = 3;
            labelDiaChi.Text = "Địa chỉ";
            // 
            // labelMaKH
            // 
            labelMaKH.AutoSize = true;
            labelMaKH.Location = new Point(421, 59);
            labelMaKH.Name = "labelMaKH";
            labelMaKH.Size = new Size(54, 20);
            labelMaKH.TabIndex = 5;
            labelMaKH.Text = "Mã KH";
            // 
            // btnEdit
            // 
            btnEdit.Text = "Chỉnh sửa";
            btnEdit.Location = new Point(21, 180);
            btnEdit.Size = new Size(100, 32);
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Text = "Xóa";
            btnDelete.Location = new Point(140, 180);
            btnDelete.Size = new Size(100, 32);
            btnDelete.Click += BtnDelete_Click;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(150, 22);
            txtHoTen.Size = new Size(200, 28);
            txtHoTen.Visible = false;
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Location = new Point(150, 59);
            txtSoDienThoai.Size = new Size(200, 28);
            txtSoDienThoai.Visible = false;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(600, 93);
            txtEmail.Size = new Size(200, 28);
            txtEmail.Visible = false;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(600, 124);
            txtDiaChi.Size = new Size(200, 40);
            txtDiaChi.Visible = false;
            // 
            // KhachHangInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(txtHoTen);
            Controls.Add(txtSoDienThoai);
            Controls.Add(txtEmail);
            Controls.Add(txtDiaChi);
            Controls.Add(labelMaKH);
            Controls.Add(labelDiaChi);
            Controls.Add(labelEmail);
            Controls.Add(labelSoDienThoai);
            Controls.Add(labelHoTen);
            Name = "KhachHangInfo";
            Size = new Size(769, 442);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHoTen;
        private Label labelSoDienThoai;
        private Label labelEmail;
        private Label labelDiaChi;
        private Label labelMaKH;
        private Button btnEdit;
        private Button btnDelete;
        private TextBox txtHoTen;
        private TextBox txtSoDienThoai;
        private TextBox txtEmail;
        private TextBox txtDiaChi;
    }
}
