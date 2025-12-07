using System.Windows.Forms;

namespace ATZCRM
{
    public partial class Main : Form
    {
        // Khai báo biến thành viên để lưu trữ thông tin người dùng
        private long _currentUserId;
        private bool _isAdmin;

        // Constructor chuẩn (thường được Designer sử dụng, bạn nên giữ lại)
        public Main()
        {
            InitializeComponent();
        }

        // *** CONSTRUCTOR BỊ THIẾU CẦN THÊM VÀO ĐỂ KHẮC PHỤC LỖI CS1729 ***
        public Main(long userId, bool isAdmin)
        {
            InitializeComponent();

            loadform(new TrangChuViews());
            // Lưu trữ thông tin người dùng vào biến thành viên
            _currentUserId = userId;
            _isAdmin = isAdmin;

            // Tùy chọn: Thêm logic khởi tạo/phân quyền dựa trên thông tin này
            LoadUserData();
        }

        // Hàm tùy chọn để xử lý hiển thị/phân quyền
        private void LoadUserData()
        {
            if (_isAdmin)
            {
                // Ví dụ: hiển thị các nút chức năng quản trị
                // buttonAdminPanel.Visible = true;
            }
            else
            {
                // Ví dụ: ẩn các nút chức năng quản trị
                // buttonAdminPanel.Visible = false;
            }
        }

        public void loadform(object Form)
        {
            if (this.mainpanel.Controls.Count > 0)
                this.mainpanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadform(new TrangChuViews());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadform(new SanPhamViews());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            loadform(new HoaDonViews());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            loadform(new KhachHangViews());
        }
        // ... (Các hàm xử lý sự kiện khác)
    }
}
