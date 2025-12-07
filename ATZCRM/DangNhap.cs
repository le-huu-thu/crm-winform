using MySql.Data.MySqlClient;
using System.Security.Cryptography; // Cần thiết cho hashing
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace ATZCRM
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private string HashSha256(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - trả về byte array
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Chuyển byte array sang chuỗi hex
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập và Mật khẩu.", "Thiếu thông tin");
                return;
            }

            // *** BẢO MẬT: HASH MẬT KHẨU NGƯỜI DÙNG NHẬP VÀO ***
            string hashedPassword = HashSha256(password);

            // Truy vấn: Kiểm tra cặp username/hashed_password
            string query = "SELECT id, is_admin FROM users WHERE username = @user AND password = @pass";

            try
            {
                // Đảm bảo kết nối đã được mở bởi ConnectDatabase.OpenConnection() trong Program.cs
                if (ConnectDatabase.Connection.State != ConnectionState.Open) return;

                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", hashedPassword);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Đăng nhập THÀNH CÔNG
                            int userId = reader.GetInt32("id");
                            bool isAdmin = reader.GetBoolean("is_admin");


                            // ===============================================
                            // *** CHUYỂN HƯỚNG SANG TRANG CHỦ ***
                            // ===============================================

                            // 1. Khởi tạo Form TrangChu (Giả sử TrangChu có constructor nhận User ID và Admin status)
                            // LƯU Ý: Bạn cần đảm bảo đã tạo Form TrangChu.cs
                            Main mainForm = new Main(userId, isAdmin);

                            // 2. Ẩn Form Đăng nhập hiện tại
                            this.Hide();

                            // 3. Hiển thị Form Trang chủ
                            mainForm.Show();

                            // Tùy chọn: Xử lý sự kiện khi Trang Chủ bị đóng (để quay lại Form Đăng nhập hoặc thoát ứng dụng)
                            mainForm.FormClosed += (s, args) => Application.Exit();
                        }
                        else
                        {
                            // Đăng nhập THẤT BẠI
                            MessageBox.Show("Tên đăng nhập hoặc Mật khẩu không đúng.", "Lỗi đăng nhập");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn CSDL: " + ex.Message, "Lỗi");
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DangKy registerForm = new DangKy();

            registerForm.FormClosed += (s, args) => this.Show();

            this.Hide();
            registerForm.Show();
        }
    }
}
