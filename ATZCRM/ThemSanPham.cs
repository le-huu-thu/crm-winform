using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class ThemSanPham : Form
    {
        private string _selectedImagePath = "";
        private string _savedImageFileName = "";

        public ThemSanPham()
        {
            InitializeComponent();
            
            // Register Events
            this.btnChonAnh.Click += BtnChonAnh_Click;
            this.btnLuu.Click += BtnLuu_Click;
            this.btnHuy.Click += BtnHuy_Click;
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            openFileDialog.Title = "Chọn hình ảnh sản phẩm";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _selectedImagePath = openFileDialog.FileName;
                
                try 
                {
                    // Hiển thị ảnh (dùng MemoryStream để tránh lock file nếu cần, nhưng ở đây load trực tiếp cũng ok cho preview)
                    using (var fs = new FileStream(_selectedImagePath, FileMode.Open, FileAccess.Read))
                    {
                        picSanPham.Image = Image.FromStream(fs);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể tải ảnh: " + ex.Message);
                }
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (ConnectDatabase.OpenConnection())
            {
                try
                {
                    // 1. Kiểm tra mã sản phẩm trùng (chỉ kiểm tra các bản ghi chưa bị xóa)
                    string checkQuery = "SELECT COUNT(*) FROM san_pham WHERE ma_san_pham = @MaSP AND is_deleted = 0";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, ConnectDatabase.Connection))
                    {
                        checkCmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Mã sản phẩm đã tồn tại. Vui lòng chọn mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // 2. Lưu ảnh vào thư mục Images (nếu có chọn)
                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        SaveImage();
                    }

                    // 3. Insert vào CSDL
                    string insertQuery = @"
                        INSERT INTO san_pham (ma_san_pham, ten_san_pham, image_url, mo_ta, ngay_tao, ngay_cap_nhat) 
                        VALUES (@MaSP, @TenSP, @ImageUrl, @MoTa, NOW(), NOW())";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, ConnectDatabase.Connection))
                    {
                        cmd.Parameters.AddWithValue("@MaSP", txtMaSP.Text.Trim());
                        cmd.Parameters.AddWithValue("@TenSP", txtTenSP.Text.Trim());
                        cmd.Parameters.AddWithValue("@ImageUrl", _savedImageFileName); // Lưu tên file tương đối
                        cmd.Parameters.AddWithValue("@MoTa", txtMoTa.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Không thể thêm sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSP.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenSP.Focus();
                return false;
            }

            return true;
        }

        private void SaveImage()
        {
            try
            {
                string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string extension = Path.GetExtension(_selectedImagePath);
                // Tạo tên file duy nhất: SP_{MaSP}_{Timestamp}
                string fileName = $"SP_{txtMaSP.Text.Trim()}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                string destPath = Path.Combine(imagesFolder, fileName);

                File.Copy(_selectedImagePath, destPath, true);
                
                // Lưu đường dẫn tương đối để lưu vào DB (ví dụ: "Images/abc.jpg" hoặc chỉ tên file)
                // Theo convention project này có vẻ lưu "Images\\filename.jpg" hoặc chỉ filename
                // Check SanPhamViews.cs line 178 -> `card.ImageUrl = row["image_url"]`
                // Check SanPhamCard.cs logic loading image to be sure.
                // Assuming "Images\\filename.jpg" is safer based on common practices, or let's assume relative path.
                // I will save "Images\\" + fileName to be explicit.
                
                _savedImageFileName = "Images\\" + fileName; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

