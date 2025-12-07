namespace ATZCRM
{
    partial class KhachHangViews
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
            panelTimKiem = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            textBoxTimKiem = new TextBox();
            buttonTimKiem = new Button();
            buttonXoa = new Button();
            buttonTaoMoi = new Button();
            flpKhachHangList = new FlowLayoutPanel();
            panelTimKiem.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelTimKiem
            // 
            // Panel chứa thanh tìm kiếm và các nút chức năng
            panelTimKiem.BackColor = Color.WhiteSmoke;
            panelTimKiem.Controls.Add(tableLayoutPanel1);
            panelTimKiem.Dock = DockStyle.Top; // Neo lên trên cùng
            panelTimKiem.Location = new Point(0, 0);
            panelTimKiem.Name = "panelTimKiem";
            panelTimKiem.Padding = new Padding(10);
            panelTimKiem.Size = new Size(800, 70);
            panelTimKiem.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            // Layout chia cột để căn chỉnh các control
            tableLayoutPanel1.ColumnCount = 4;
            // Cột 1: TextBox tìm kiếm (chiếm phần còn lại - 100%)
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            // Cột 2, 3, 4: Các nút bấm (kích thước cố định)
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanel1.Controls.Add(textBoxTimKiem, 0, 0);
            tableLayoutPanel1.Controls.Add(buttonTimKiem, 1, 0);
            tableLayoutPanel1.Controls.Add(buttonXoa, 2, 0);
            tableLayoutPanel1.Controls.Add(buttonTaoMoi, 3, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill; // Lấp đầy panel cha
            tableLayoutPanel1.Location = new Point(10, 10);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(780, 50);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // textBoxTimKiem
            // 
            // TextBox tìm kiếm co dãn theo chiều ngang
            textBoxTimKiem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            textBoxTimKiem.Font = new Font("Segoe UI", 11F);
            textBoxTimKiem.Location = new Point(3, 9);
            textBoxTimKiem.Name = "textBoxTimKiem";
            textBoxTimKiem.PlaceholderText = "Nhập tên hoặc mã khách hàng...";
            textBoxTimKiem.Size = new Size(444, 32);
            textBoxTimKiem.TabIndex = 0;
            // 
            // buttonTimKiem
            // 
            // Nút tìm kiếm căn giữa ô
            buttonTimKiem.Anchor = AnchorStyles.None;
            buttonTimKiem.BackColor = Color.Teal;
            buttonTimKiem.FlatAppearance.BorderSize = 0;
            buttonTimKiem.FlatStyle = FlatStyle.Flat;
            buttonTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonTimKiem.ForeColor = Color.White;
            buttonTimKiem.Location = new Point(455, 5);
            buttonTimKiem.Name = "buttonTimKiem";
            buttonTimKiem.Size = new Size(100, 40);
            buttonTimKiem.TabIndex = 1;
            buttonTimKiem.Text = "Tìm kiếm";
            buttonTimKiem.UseVisualStyleBackColor = false;
            // 
            // buttonXoa
            // 
            // Nút xóa căn giữa ô
            buttonXoa.Anchor = AnchorStyles.None;
            buttonXoa.BackColor = Color.IndianRed;
            buttonXoa.FlatAppearance.BorderSize = 0;
            buttonXoa.FlatStyle = FlatStyle.Flat;
            buttonXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonXoa.ForeColor = Color.White;
            buttonXoa.Location = new Point(565, 5);
            buttonXoa.Name = "buttonXoa";
            buttonXoa.Size = new Size(100, 40);
            buttonXoa.TabIndex = 3;
            buttonXoa.Text = "Xóa";
            buttonXoa.UseVisualStyleBackColor = false;
            // 
            // buttonTaoMoi
            // 
            // Nút tạo mới căn giữa ô
            buttonTaoMoi.Anchor = AnchorStyles.None;
            buttonTaoMoi.BackColor = Color.MediumSeaGreen;
            buttonTaoMoi.FlatAppearance.BorderSize = 0;
            buttonTaoMoi.FlatStyle = FlatStyle.Flat;
            buttonTaoMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonTaoMoi.ForeColor = Color.White;
            buttonTaoMoi.Location = new Point(675, 5);
            buttonTaoMoi.Name = "buttonTaoMoi";
            buttonTaoMoi.Size = new Size(100, 40);
            buttonTaoMoi.TabIndex = 2;
            buttonTaoMoi.Text = "Tạo mới";
            buttonTaoMoi.UseVisualStyleBackColor = false;
            // 
            // flpKhachHangList
            // 
            // Danh sách khách hàng (FlowLayoutPanel) lấp đầy phần còn lại
            flpKhachHangList.AutoScroll = true;
            flpKhachHangList.BackColor = Color.WhiteSmoke;
            flpKhachHangList.Dock = DockStyle.Fill;
            flpKhachHangList.Location = new Point(0, 70);
            flpKhachHangList.Name = "flpKhachHangList";
            flpKhachHangList.Padding = new Padding(20);
            flpKhachHangList.Size = new Size(800, 380);
            flpKhachHangList.TabIndex = 1;
            // 
            // KhachHangViews
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(flpKhachHangList);
            Controls.Add(panelTimKiem);
            FormBorderStyle = FormBorderStyle.None;
            Name = "KhachHangViews";
            Text = "KhachHangViews";
            panelTimKiem.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTimKiem;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox textBoxTimKiem;
        private Button buttonTimKiem;
        private Button buttonTaoMoi;
        private Button buttonXoa;
        private FlowLayoutPanel flpKhachHangList;
    }
}
