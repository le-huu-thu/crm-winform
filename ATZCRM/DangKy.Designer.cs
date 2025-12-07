namespace ATZCRM
{
    partial class DangKy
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DangKy));
            pictureBox1 = new PictureBox();
            buttonDangky = new Button();
            textBoxPassword = new TextBox();
            textBoxUsername = new TextBox();
            linkLabel1 = new LinkLabel();
            textBoxEmail = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Left;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(144, 23);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 122);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // buttonDangky
            // 
            buttonDangky.BackColor = Color.PaleTurquoise;
            buttonDangky.Location = new Point(60, 391);
            buttonDangky.Name = "buttonDangky";
            buttonDangky.Size = new Size(294, 43);
            buttonDangky.TabIndex = 12;
            buttonDangky.Text = "Đăng ký";
            buttonDangky.UseVisualStyleBackColor = false;
            buttonDangky.Click += buttonDangky_Click;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(58, 341);
            textBoxPassword.MaxLength = 255;
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.PlaceholderText = "Mật khẩu";
            textBoxPassword.Size = new Size(294, 27);
            textBoxPassword.TabIndex = 11;
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(60, 255);
            textBoxUsername.MaxLength = 255;
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.PlaceholderText = "Tên đăng nhập";
            textBoxUsername.Size = new Size(294, 27);
            textBoxUsername.TabIndex = 8;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.Red;
            linkLabel1.AutoSize = true;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(94, 463);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(227, 20);
            linkLabel1.TabIndex = 13;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Bạn đã có tài khoản - Đăng nhập";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(60, 298);
            textBoxEmail.MaxLength = 300;
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.PlaceholderText = "Email";
            textBoxEmail.Size = new Size(294, 27);
            textBoxEmail.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(69, 162);
            label1.Name = "label1";
            label1.Size = new Size(278, 31);
            label1.TabIndex = 16;
            label1.Text = "Chào mừng quay trở lại";
            // 
            // DangKy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 544);
            Controls.Add(label1);
            Controls.Add(textBoxEmail);
            Controls.Add(linkLabel1);
            Controls.Add(buttonDangky);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxUsername);
            Controls.Add(pictureBox1);
            MaximizeBox = false;
            Name = "DangKy";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng ký";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button buttonDangky;
        private TextBox textBoxPassword;
        private TextBox textBoxUsername;
        private LinkLabel linkLabel1;
        private TextBox textBoxEmail;
        private Label label1;
    }
}