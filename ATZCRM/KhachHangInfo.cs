using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class KhachHangInfo : UserControl
    {
        private bool isEditMode = false;
        private string currentMaKH = "";

        public KhachHangInfo()
        {
            InitializeComponent();
            // Đảm bảo gán sự kiện nếu Designer không tự gán
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        // Hiển thị thông tin khách hàng
        public void SetDetails(string hoTen, string soDienThoai, string email, string diaChi, string maKhachHang)
        {
            labelHoTen.Text = hoTen;
            labelSoDienThoai.Text = soDienThoai;
            labelEmail.Text = email;
            labelDiaChi.Text = diaChi;
            labelMaKH.Text = maKhachHang;
            currentMaKH = maKhachHang;
            SetEditMode(false);
        }

        // Chuyển sang chế độ chỉnh sửa
        private void SetEditMode(bool edit)
        {
            isEditMode = edit;
            // Hiện/ẩn label và textbox đúng ý người dùng
            labelHoTen.Visible = !edit;
            labelSoDienThoai.Visible = !edit;
            labelEmail.Visible = !edit;
            labelDiaChi.Visible = !edit;
            txtHoTen.Visible = edit;
            txtSoDienThoai.Visible = edit;
            txtEmail.Visible = edit;
            txtDiaChi.Visible = edit;
            btnEdit.Text = edit ? "Lưu" : "Chỉnh sửa";
            btnDelete.Enabled = !edit;
            if (edit)
            {
                // Đổ dữ liệu hiện tại vào textbox
                txtHoTen.Text = labelHoTen.Text;
                txtSoDienThoai.Text = labelSoDienThoai.Text;
                txtEmail.Text = labelEmail.Text;
                txtDiaChi.Text = labelDiaChi.Text;
                txtHoTen.Focus();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                SetEditMode(true);
            }
            else
            {
                // Lưu chỉnh sửa
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Tên khách hàng không được để trống.");
                    return;
                }
                try
                {
                    if (ConnectDatabase.Connection.State != System.Data.ConnectionState.Open)
                        ConnectDatabase.Connection.Open();
                    string sql = "UPDATE khach_hang SET ho_ten=@ten, so_dien_thoai=@sdt, email=@em, dia_chi=@dc WHERE ma_khach_hang=@ma";
                    using (var cmd = new MySqlCommand(sql, ConnectDatabase.Connection))
                    {
                        cmd.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
                        cmd.Parameters.AddWithValue("@sdt", txtSoDienThoai.Text.Trim());
                        cmd.Parameters.AddWithValue("@em", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@dc", txtDiaChi.Text.Trim());
                        cmd.Parameters.AddWithValue("@ma", currentMaKH);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Cập nhật thông tin thành công.");
                    // Cập nhật lại label và chuyển về chế độ xem
                    SetDetails(txtHoTen.Text, txtSoDienThoai.Text, txtEmail.Text, txtDiaChi.Text, currentMaKH);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMaKH))
            {
                MessageBox.Show("Không xác định được khách hàng để xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    if (ConnectDatabase.Connection.State != System.Data.ConnectionState.Open)
                        ConnectDatabase.Connection.Open();
                    // Soft delete: Đánh dấu is_deleted = 1 thay vì xóa vĩnh viễn
                    string sql = "UPDATE khach_hang SET is_deleted = 1, ngay_cap_nhat = NOW() WHERE ma_khach_hang = @ma";
                    using (var cmd = new MySqlCommand(sql, ConnectDatabase.Connection))
                    {
                        cmd.Parameters.AddWithValue("@ma", currentMaKH);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Đã xóa khách hàng.");
                    // Xóa control khỏi panel cha
                    if (this.Parent != null)
                        this.Parent.Controls.Remove(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        // Load dữ liệu từ DB (giữ nguyên hàm này)
        public void LoadById(string maKhachHang)
        {
            try
            {
                if (ConnectDatabase.Connection.State != System.Data.ConnectionState.Open)
                {
                    ConnectDatabase.Connection.Open();
                }
                string query = "SELECT ho_ten, so_dien_thoai, email, dia_chi, ma_khach_hang FROM khach_hang WHERE ma_khach_hang = @ma AND is_deleted = 0 LIMIT 1";
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@ma", maKhachHang);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string ten = reader["ho_ten"]?.ToString();
                            string sdt = reader["so_dien_thoai"]?.ToString();
                            string email = reader["email"]?.ToString();
                            string diachi = reader["dia_chi"]?.ToString();
                            string ma = reader["ma_khach_hang"]?.ToString();
                            SetDetails(ten, sdt, email, diachi, ma);
                        }
                        else
                        {
                            SetDetails("(Không tìm thấy)", null, null, null, maKhachHang);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SetDetails("Lỗi khi tải dữ liệu", null, null, ex.Message, maKhachHang);
            }
        }
    }
}
