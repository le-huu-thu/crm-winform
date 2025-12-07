using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace ATZCRM
{
    public partial class DangKy : Form
    {

        public DangKy()
        {
            InitializeComponent();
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

        private void buttonDangky_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text;
            string email = textBoxEmail.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng điền đầy đủ Tên đăng nhập, Mật khẩu và Email.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ConnectDatabase.Connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Kết nối CSDL chưa mở. Vui lòng kiểm tra kết nối.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MySqlTransaction transaction = ConnectDatabase.Connection.BeginTransaction();

            try
            {
                // 2. LOGIC KIỂM TRA TỒN TẠI (Username HOẶC Email)
                string checkQuery = "SELECT COUNT(1) FROM users WHERE username = @user OR email = @email";

                using (MySqlCommand cmdCheck = new MySqlCommand(checkQuery, ConnectDatabase.Connection, transaction))
                {
                    cmdCheck.Parameters.AddWithValue("@user", username);
                    cmdCheck.Parameters.AddWithValue("@email", email);
                    if (Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Tên đăng nhập hoặc Email đã tồn tại. Vui lòng chọn tên/email khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // 3. HASH và INSERT nếu chưa tồn tại
                string hashedPassword = HashSha256(password);

                // --- INSERT VÀO USERS VÀ LẤY ID ---
                string userInsertQuery = @"
            INSERT INTO users (username, password, email, is_admin)
            VALUES (@user, @pass, @email, @isAdmin);
            SELECT LAST_INSERT_ID();";

                long userId;
                using (MySqlCommand cmdInsertUser = new MySqlCommand(userInsertQuery, ConnectDatabase.Connection, transaction))
                {
                    cmdInsertUser.Parameters.AddWithValue("@user", username);
                    cmdInsertUser.Parameters.AddWithValue("@pass", hashedPassword);
                    cmdInsertUser.Parameters.AddWithValue("@email", email);
                    cmdInsertUser.Parameters.AddWithValue("@isAdmin", false);

                    // SỬA LỖI: Xử lý kết quả trả về từ ExecuteScalar()
                    object result = cmdInsertUser.ExecuteScalar();
                    if (result != null)
                    {
                        userId = Convert.ToInt64(result);
                    }
                    else
                    {
                        // Nếu không lấy được ID, coi như thất bại và sẽ Rollback
                        userId = 0;
                    }
                }

                // --- INSERT VÀO NHANVIEN ---
                if (userId > 0)
                {
                    string maNhanVien = "NV" + userId.ToString().PadLeft(4, '0');
                    string employeeInsertQuery = @"
                INSERT INTO nhan_vien (user_id, ho_ten, ma_nhan_vien)
                VALUES (@user_id, @ho_ten, @ma_nhan_vien);";

                    using (MySqlCommand cmdInsertEmployee = new MySqlCommand(employeeInsertQuery, ConnectDatabase.Connection, transaction))
                    {
                        cmdInsertEmployee.Parameters.AddWithValue("@user_id", userId);
                        cmdInsertEmployee.Parameters.AddWithValue("@ho_ten", username);
                        cmdInsertEmployee.Parameters.AddWithValue("@ma_nhan_vien", maNhanVien);

                        cmdInsertEmployee.ExecuteNonQuery();
                    }
                }
                else
                {
                    // Nếu userId là 0, ném ra ngoại lệ để khối catch xử lý Rollback
                    throw new Exception("Lỗi khi tạo tài khoản người dùng.");
                }

                // CAM KẾT TRANSACTION (Thành công)
                transaction.Commit();

                MessageBox.Show("Đăng ký tài khoản và tạo hồ sơ nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Xóa dữ liệu và đóng Form
                textBoxUsername.Text = "";
                textBoxPassword.Text = "";
                textBoxEmail.Text = "";
                this.Close();

            }
            catch (Exception ex)
            {
                // ROLLBACK nếu bất kỳ bước nào trong khối try thất bại
                transaction.Rollback();

                MessageBox.Show("Đăng ký thất bại do lỗi hệ thống/CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Đóng Form Đăng ký hiện tại.
            this.Close();
        }
    }
}