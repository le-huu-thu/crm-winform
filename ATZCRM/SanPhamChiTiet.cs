using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;
using System.Drawing;
using System.Collections.Generic;

namespace ATZCRM
{
    public partial class SanPhamChiTiet : Form
    {
        private string _maSanPham;
        private int _productId;
        private string _currentImageUrl; // Đường dẫn ảnh hiện tại trong database
        private string _newImagePath; // Đường dẫn ảnh mới được chọn (nếu có)

        // Event để thông báo khi có thay đổi dữ liệu
        public event EventHandler DataChanged;

        public SanPhamChiTiet(string maSanPham)
        {
            InitializeComponent();
            _maSanPham = maSanPham;
            this.Text = $"Chi tiết Sản phẩm: {maSanPham}";

            comboBoxMauSac.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxKichCo.DropDownStyle = ComboBoxStyle.DropDownList;

            // Mã sản phẩm không thể chỉnh sửa
            textBoxMaSanPham.ReadOnly = true;
            textBoxMaSanPham.BackColor = SystemColors.Control;

            // Thêm tooltip cho PictureBox để người dùng biết có thể click để đổi ảnh
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(pictureBoxSanPham, "Click để chọn ảnh mới");

            // Đăng ký sự kiện
            pictureBoxSanPham.Click += PictureBoxSanPham_Click;
            buttonLuu.Click += ButtonLuu_Click;
            buttonXoa.Click += ButtonXoa_Click;
            buttonThemMauSac.Click += ButtonThemMauSac_Click;
            buttonXoaMauSac.Click += ButtonXoaMauSac_Click;
            buttonThemKichCo.Click += ButtonThemKichCo_Click;
            buttonXoaKichCo.Click += ButtonXoaKichCo_Click;

            LoadDetails();
        }

        public SanPhamChiTiet()
        {
            InitializeComponent();
        }


        // 3. HÀM TẢI DỮ LIỆU CHI TIẾT
        private void LoadDetails()
        {
            // *** 1. Đảm bảo kết nối CSDL MỞ ***
            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }
            // **********************************

            LoadGeneralInfo();

            // Nếu tìm thấy sản phẩm, tải các danh sách biến thể
            if (_productId > 0)
            {
                // Tạm thời hủy đăng ký sự kiện để tránh trigger khi load dữ liệu ban đầu
                comboBoxMauSac.SelectedIndexChanged -= ComboBox_MauSacChanged;
                comboBoxKichCo.SelectedIndexChanged -= ComboBox_KichCoChanged;

                // Load màu sắc (màu đầu tiên sẽ được chọn tự động)
                LoadMauSacComboBox();

                // Nếu có màu sắc được chọn, load kích cỡ theo màu đó
                if (comboBoxMauSac.SelectedValue != null)
                {
                    int mauSacId = Convert.ToInt32(comboBoxMauSac.SelectedValue);
                    LoadKichCoComboBox(mauSacId);
                }
                else
                {
                    // Nếu không có màu sắc, load tất cả kích cỡ của sản phẩm
                    LoadKichCoComboBox();
                }

                // Đăng ký lại sự kiện sau khi đã load xong dữ liệu
                comboBoxMauSac.SelectedIndexChanged += ComboBox_MauSacChanged;
                comboBoxKichCo.SelectedIndexChanged += ComboBox_KichCoChanged;

                // Hiển thị giá tiền và tồn kho theo màu sắc đầu tiên
                LoadVariantPriceAndStock();
            }
        }

        // Hàm tải thông tin chung (Tên, Mã, Ảnh) và ID sản phẩm
        private void LoadGeneralInfo()
        {
            // 🎯 SỬA LỖI TRUY VẤN: Bổ sung 'ma_san_pham' vào danh sách SELECT
            // Chỉ lấy các bản ghi chưa bị xóa
            string query = "SELECT id, ma_san_pham, ten_san_pham, image_url, mo_ta FROM san_pham WHERE ma_san_pham = @MaSP AND is_deleted = 0";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@MaSP", _maSanPham);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lấy ID Sản phẩm (Rất quan trọng)
                            _productId = reader.GetInt32("id");

                            // Gán thông tin chung vào TextBoxes
                            textBoxMaSanPham.Text = reader.GetString("ma_san_pham");
                            textBoxTenSanPham.Text = reader.GetString("ten_san_pham");

                            // Xử lý giá trị NULL nếu cột 'mo_ta' cho phép NULL
                            if (!reader.IsDBNull(reader.GetOrdinal("mo_ta")))
                            {
                                richTextBox1.Text = reader.GetString("mo_ta");
                            }

                            // Lưu đường dẫn ảnh hiện tại
                            _currentImageUrl = reader.IsDBNull(reader.GetOrdinal("image_url")) 
                                ? string.Empty 
                                : reader.GetString("image_url");

                            LoadImage(_currentImageUrl);
                        }
                        else
                        {
                            MessageBox.Show($"Không tìm thấy sản phẩm có Mã: {_maSanPham}", "Lỗi dữ liệu");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin chung sản phẩm: " + ex.Message, "Lỗi CSDL");
            }
        }

        // Hàm tải ảnh (Đã sửa lỗi lock file)
        private void LoadImage(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;

            string imagePath = Path.Combine(Application.StartupPath, imageUrl);

            try
            {
                if (File.Exists(imagePath))
                {
                    // Sử dụng FileStream để ngăn lock file ảnh
                    using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        pictureBoxSanPham.Image = Image.FromStream(stream);
                    }
                    pictureBoxSanPham.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi tải ảnh
            }
        }

        // Load chỉ các màu sắc có trong chi_tiet_san_pham của sản phẩm này
        private void LoadMauSacComboBox()
        {
            string query = @"
                SELECT DISTINCT 
                    ms.id, 
                    ms.ten_mau 
                FROM 
                    chi_tiet_san_pham ctsp
                INNER JOIN 
                    mau_sac ms ON ctsp.mau_sac_id = ms.id
                WHERE 
                    ctsp.san_pham_id = @ProductId
                ORDER BY 
                    ms.ten_mau ASC";

            DataTable dt = new DataTable();
            try
            {
                if (!ConnectDatabase.OpenConnection()) return;

                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@ProductId", _productId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }

                comboBoxMauSac.DataSource = dt;
                comboBoxMauSac.DisplayMember = "ten_mau";
                comboBoxMauSac.ValueMember = "id";

                if (comboBoxMauSac.Items.Count > 0)
                {
                    comboBoxMauSac.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách màu sắc: {ex.Message}");
            }
        }

        // Load chỉ các kích cỡ có trong chi_tiet_san_pham của sản phẩm này
        // Nếu đã chọn màu sắc, chỉ load kích cỡ của màu đó
        private void LoadKichCoComboBox(int? mauSacId = null)
        {
            string query;
            if (mauSacId.HasValue)
            {
                // Nếu đã chọn màu, chỉ load kích cỡ của màu đó
                query = @"
                    SELECT DISTINCT 
                        kc.id, 
                        kc.kich_co 
                    FROM 
                        chi_tiet_san_pham ctsp
                    INNER JOIN 
                        kich_co kc ON ctsp.kich_co_id = kc.id
                    WHERE 
                        ctsp.san_pham_id = @ProductId
                        AND ctsp.mau_sac_id = @MauSacId
                    ORDER BY 
                        kc.kich_co ASC";
            }
            else
            {
                // Nếu chưa chọn màu, load tất cả kích cỡ của sản phẩm
                query = @"
                    SELECT DISTINCT 
                        kc.id, 
                        kc.kich_co 
                    FROM 
                        chi_tiet_san_pham ctsp
                    INNER JOIN 
                        kich_co kc ON ctsp.kich_co_id = kc.id
                    WHERE 
                        ctsp.san_pham_id = @ProductId
                    ORDER BY 
                        kc.kich_co ASC";
            }

            DataTable dt = new DataTable();
            try
            {
                if (!ConnectDatabase.OpenConnection()) return;

                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@ProductId", _productId);
                    if (mauSacId.HasValue)
                    {
                        cmd.Parameters.AddWithValue("@MauSacId", mauSacId.Value);
                    }
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }

                // Tạm thời hủy đăng ký sự kiện để tránh trigger khi cập nhật DataSource
                comboBoxKichCo.SelectedIndexChanged -= ComboBox_KichCoChanged;
                
                comboBoxKichCo.DataSource = dt;
                comboBoxKichCo.DisplayMember = "kich_co";
                comboBoxKichCo.ValueMember = "id";

                if (comboBoxKichCo.Items.Count > 0)
                {
                    comboBoxKichCo.SelectedIndex = 0;
                }
                
                // Đăng ký lại sự kiện
                comboBoxKichCo.SelectedIndexChanged += ComboBox_KichCoChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách kích cỡ: {ex.Message}");
            }
        }

        // Xử lý khi thay đổi màu sắc
        private void ComboBox_MauSacChanged(object sender, EventArgs e)
        {
            if (comboBoxMauSac.SelectedValue == null) return;

            // Cập nhật lại danh sách kích cỡ theo màu đã chọn
            int mauSacId = Convert.ToInt32(comboBoxMauSac.SelectedValue);
            LoadKichCoComboBox(mauSacId);

            // Cập nhật giá và tồn kho theo màu sắc
            LoadVariantPriceAndStock();
        }

        // Xử lý khi thay đổi kích cỡ
        private void ComboBox_KichCoChanged(object sender, EventArgs e)
        {
            LoadVariantPriceAndStock();
        }

        // Load giá tiền và tồn kho
        // Nếu chỉ chọn màu: hiển thị giá thấp nhất và tổng số lượng tồn kho của màu đó
        // Nếu chọn cả màu và kích cỡ: hiển thị giá và số lượng chính xác
        private void LoadVariantPriceAndStock()
        {
            if (comboBoxMauSac.SelectedValue == null)
            {
                textBoxGiaTien.Text = "N/A";
                textBoxTonKho.Text = "N/A";
                return;
            }

            // Đảm bảo kết nối mở
            if (!ConnectDatabase.OpenConnection()) return;

            int mauSacId = Convert.ToInt32(comboBoxMauSac.SelectedValue);
            bool hasKichCo = comboBoxKichCo.SelectedValue != null;

            try
            {
                if (hasKichCo)
                {
                    // Trường hợp: Đã chọn cả màu và kích cỡ -> Hiển thị chính xác
                    int kichCoId = Convert.ToInt32(comboBoxKichCo.SelectedValue);

                    string query = @"
                        SELECT gia_tien, so_luong 
                        FROM chi_tiet_san_pham 
                        WHERE san_pham_id = @ProductId 
                          AND mau_sac_id = @MauSacId 
                          AND kich_co_id = @KichCoId
                        LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", _productId);
                        cmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                        cmd.Parameters.AddWithValue("@KichCoId", kichCoId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                decimal price = reader.GetDecimal("gia_tien");
                                int stock = reader.GetInt32("so_luong");

                                // Hiển thị giá dạng số để có thể chỉnh sửa
                                textBoxGiaTien.Text = price.ToString("N0");
                                textBoxTonKho.Text = stock.ToString();
                            }
                            else
                            {
                                textBoxGiaTien.Text = "Chưa có giá";
                                textBoxTonKho.Text = "0";
                            }
                        }
                    }
                }
                else
                {
                    // Trường hợp: Chỉ chọn màu -> Hiển thị giá thấp nhất và tổng số lượng của màu đó
                    string query = @"
                        SELECT 
                            MIN(gia_tien) AS GiaThapNhat,
                            SUM(so_luong) AS TongSoLuong
                        FROM chi_tiet_san_pham 
                        WHERE san_pham_id = @ProductId 
                          AND mau_sac_id = @MauSacId";

                    using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", _productId);
                        cmd.Parameters.AddWithValue("@MauSacId", mauSacId);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (!reader.IsDBNull(reader.GetOrdinal("GiaThapNhat")))
                                {
                                    decimal minPrice = reader.GetDecimal("GiaThapNhat");
                                    int totalStock = reader.IsDBNull(reader.GetOrdinal("TongSoLuong")) 
                                        ? 0 
                                        : reader.GetInt32("TongSoLuong");

                                    // Hiển thị giá dạng số để có thể chỉnh sửa
                                    textBoxGiaTien.Text = minPrice.ToString("N0");
                                    textBoxTonKho.Text = totalStock.ToString();
                                }
                                else
                                {
                                    textBoxGiaTien.Text = "Chưa có giá";
                                    textBoxTonKho.Text = "0";
                                }
                            }
                            else
                            {
                                textBoxGiaTien.Text = "Chưa có giá";
                                textBoxTonKho.Text = "0";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết biến thể: " + ex.Message, "Lỗi CSDL");
            }
        }

        // Sự kiện click vào ảnh để chọn ảnh mới
        private void PictureBoxSanPham_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Load ảnh mới vào PictureBox
                        using (var stream = new FileStream(openFileDialog.FileName, FileMode.Open, FileAccess.Read))
                        {
                            pictureBoxSanPham.Image = Image.FromStream(stream);
                        }
                        pictureBoxSanPham.SizeMode = PictureBoxSizeMode.Zoom;

                        // Lưu đường dẫn file để copy sau khi lưu
                        _newImagePath = openFileDialog.FileName;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Sự kiện click nút Lưu
        private void ButtonLuu_Click(object sender, EventArgs e)
        {
            // Validate dữ liệu
            if (string.IsNullOrWhiteSpace(textBoxTenSanPham.Text))
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxTenSanPham.Focus();
                return;
            }

            if (_productId <= 0)
            {
                MessageBox.Show("Không tìm thấy sản phẩm để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Đảm bảo kết nối database
            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            try
            {
                // Bắt đầu transaction
                using (MySqlTransaction transaction = ConnectDatabase.Connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Xử lý ảnh mới (nếu có)
                        string finalImageUrl = _currentImageUrl;
                        if (!string.IsNullOrEmpty(_newImagePath))
                        {
                            finalImageUrl = SaveProductImage(_newImagePath);
                            if (string.IsNullOrEmpty(finalImageUrl))
                            {
                                transaction.Rollback();
                                return;
                            }
                        }

                        // 2. Cập nhật thông tin sản phẩm trong bảng sanpham
                        string updateProductQuery = @"
                            UPDATE san_pham 
                            SET ten_san_pham = @TenSanPham,
                                mo_ta = @MoTa,
                                image_url = @ImageUrl,
                                ngay_cap_nhat = NOW()
                            WHERE id = @ProductId";

                        using (MySqlCommand cmd = new MySqlCommand(updateProductQuery, ConnectDatabase.Connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TenSanPham", textBoxTenSanPham.Text.Trim());
                            cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(richTextBox1.Text) ? (object)DBNull.Value : richTextBox1.Text.Trim());
                            cmd.Parameters.AddWithValue("@ImageUrl", string.IsNullOrEmpty(finalImageUrl) ? (object)DBNull.Value : finalImageUrl);
                            cmd.Parameters.AddWithValue("@ProductId", _productId);

                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Không thể cập nhật thông tin sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // 3. Cập nhật giá tiền và tồn kho (nếu đã chọn màu và kích cỡ)
                        if (comboBoxMauSac.SelectedValue != null && comboBoxKichCo.SelectedValue != null)
                        {
                            int mauSacId = Convert.ToInt32(comboBoxMauSac.SelectedValue);
                            int kichCoId = Convert.ToInt32(comboBoxKichCo.SelectedValue);

                            // Parse giá tiền từ textBox (loại bỏ dấu phẩy và khoảng trắng)
                            string giaTienText = textBoxGiaTien.Text.Replace(",", "").Replace(" ", "").Trim();
                            if (decimal.TryParse(giaTienText, out decimal giaTien) && giaTien > 0)
                            {
                                // Parse tồn kho
                                int tonKho = 0;
                                if (int.TryParse(textBoxTonKho.Text.Trim(), out tonKho))
                                {
                                    // Kiểm tra xem chi tiết đã tồn tại chưa
                                    string checkQuery = @"
                                        SELECT id 
                                        FROM chi_tiet_san_pham 
                                        WHERE san_pham_id = @ProductId 
                                          AND mau_sac_id = @MauSacId 
                                          AND kich_co_id = @KichCoId
                                        LIMIT 1";

                                    int chiTietId = 0;
                                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, ConnectDatabase.Connection, transaction))
                                    {
                                        checkCmd.Parameters.AddWithValue("@ProductId", _productId);
                                        checkCmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                                        checkCmd.Parameters.AddWithValue("@KichCoId", kichCoId);

                                        object result = checkCmd.ExecuteScalar();
                                        if (result != null && result != DBNull.Value)
                                        {
                                            chiTietId = Convert.ToInt32(result);
                                        }
                                    }

                                    if (chiTietId > 0)
                                    {
                                        // UPDATE chi tiết đã tồn tại
                                        string updateDetailQuery = @"
                                            UPDATE chi_tiet_san_pham 
                                            SET gia_tien = @GiaTien,
                                                so_luong = @SoLuong
                                            WHERE id = @ChiTietId";

                                        using (MySqlCommand updateCmd = new MySqlCommand(updateDetailQuery, ConnectDatabase.Connection, transaction))
                                        {
                                            updateCmd.Parameters.AddWithValue("@GiaTien", giaTien);
                                            updateCmd.Parameters.AddWithValue("@SoLuong", tonKho);
                                            updateCmd.Parameters.AddWithValue("@ChiTietId", chiTietId);
                                            updateCmd.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        // INSERT chi tiết mới
                                        string insertDetailQuery = @"
                                            INSERT INTO chi_tiet_san_pham 
                                            (san_pham_id, mau_sac_id, kich_co_id, gia_tien, so_luong)
                                            VALUES 
                                            (@ProductId, @MauSacId, @KichCoId, @GiaTien, @SoLuong)";

                                        using (MySqlCommand insertCmd = new MySqlCommand(insertDetailQuery, ConnectDatabase.Connection, transaction))
                                        {
                                            insertCmd.Parameters.AddWithValue("@ProductId", _productId);
                                            insertCmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                                            insertCmd.Parameters.AddWithValue("@KichCoId", kichCoId);
                                            insertCmd.Parameters.AddWithValue("@GiaTien", giaTien);
                                            insertCmd.Parameters.AddWithValue("@SoLuong", tonKho);
                                            insertCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        // Cập nhật đường dẫn ảnh hiện tại
                        _currentImageUrl = finalImageUrl;
                        _newImagePath = null;

                        MessageBox.Show("Lưu thông tin sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        // Thông báo có thay đổi dữ liệu
                        DataChanged?.Invoke(this, EventArgs.Empty);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi lưu thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối database: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm lưu ảnh sản phẩm vào thư mục Images
        private string SaveProductImage(string sourceImagePath)
        {
            try
            {
                // Tạo thư mục Images nếu chưa tồn tại
                string imagesFolder = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Tạo tên file mới dựa trên mã sản phẩm và timestamp
                string fileExtension = Path.GetExtension(sourceImagePath);
                string fileName = $"SP_{_maSanPham}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                string destinationPath = Path.Combine(imagesFolder, fileName);

                // Copy file ảnh
                File.Copy(sourceImagePath, destinationPath, true);

                // Trả về đường dẫn tương đối (relative path)
                return Path.Combine("Images", fileName).Replace("\\", "/");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // Sự kiện click nút Xóa
        private void ButtonXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có sản phẩm để xóa không
            if (_productId <= 0)
            {
                MessageBox.Show("Không tìm thấy sản phẩm để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận xóa với người dùng
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm \"{textBoxTenSanPham.Text}\" (Mã: {_maSanPham})?\n\n" +
                "Hành động này không thể hoàn tác!",
                "Xác nhận xóa sản phẩm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // Đảm bảo kết nối database
            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            try
            {
                // Bắt đầu transaction
                using (MySqlTransaction transaction = ConnectDatabase.Connection.BeginTransaction())
                {
                    try
                    {
                        // Soft delete: Đánh dấu is_deleted = 1 thay vì xóa vĩnh viễn
                        // Không cần xóa chi_tiet_san_pham vì sẽ được ẩn theo sản phẩm
                        string deleteProductQuery = "UPDATE san_pham SET is_deleted = 1, ngay_cap_nhat = NOW() WHERE id = @ProductId";
                        using (MySqlCommand cmd = new MySqlCommand(deleteProductQuery, ConnectDatabase.Connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ProductId", _productId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Không thể xóa sản phẩm. Sản phẩm có thể đã bị xóa trước đó.", 
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        // 3. Xóa file ảnh (nếu có và file tồn tại)
                        if (!string.IsNullOrEmpty(_currentImageUrl))
                        {
                            try
                            {
                                string imagePath = Path.Combine(Application.StartupPath, _currentImageUrl);
                                if (File.Exists(imagePath))
                                {
                                    File.Delete(imagePath);
                                }
                            }
                            catch (Exception ex)
                            {
                                // Không báo lỗi nếu không xóa được file ảnh (có thể file đã bị xóa trước đó)
                                // Chỉ log lỗi, không ảnh hưởng đến việc xóa sản phẩm
                                System.Diagnostics.Debug.WriteLine("Không thể xóa file ảnh: " + ex.Message);
                            }
                        }

                        // Thông báo thành công và đóng form
                        MessageBox.Show("Đã xóa sản phẩm thành công!", "Thành công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Đóng form
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (MySqlException sqlEx)
                    {
                        transaction.Rollback();
                        
                        // Kiểm tra lỗi foreign key constraint
                        if (sqlEx.Number == 1451) // ER_ROW_IS_REFERENCED_2
                        {
                            MessageBox.Show(
                                "Không thể xóa sản phẩm này vì đang được sử dụng ở nơi khác trong hệ thống.\n\n" +
                                "Vui lòng kiểm tra lại các đơn hàng hoặc dữ liệu liên quan trước khi xóa.",
                                "Lỗi xóa sản phẩm",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi khi xóa sản phẩm: " + sqlEx.Message, 
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối database: " + ex.Message, 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút Thêm Màu Sắc
        private void ButtonThemMauSac_Click(object sender, EventArgs e)
        {
            if (_productId <= 0)
            {
                MessageBox.Show("Không tìm thấy sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Load tất cả màu sắc có sẵn trong hệ thống
            DataTable allColors = LoadAllColors();
            if (allColors == null || allColors.Rows.Count == 0)
            {
                MessageBox.Show("Không có màu sắc nào trong hệ thống. Vui lòng thêm màu sắc trước.", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Load tất cả kích cỡ trước
            DataTable allSizes = LoadAllSizes();
            Dictionary<int, int> sizeIdMap = new Dictionary<int, int>();
            if (allSizes != null)
            {
                for (int i = 0; i < allSizes.Rows.Count; i++)
                {
                    sizeIdMap[i] = Convert.ToInt32(allSizes.Rows[i]["id"]);
                }
            }

            // Tạo form dialog để chọn màu sắc
            using (Form dialog = new Form())
            {
                dialog.Text = "Chọn Màu Sắc";
                dialog.Size = new Size(550, 500);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label labelMauSac = new Label();
                labelMauSac.Text = "Chọn màu sắc:";
                labelMauSac.Location = new Point(20, 20);
                labelMauSac.Size = new Size(120, 20);

                ComboBox comboBox = new ComboBox();
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox.DataSource = allColors;
                comboBox.DisplayMember = "ten_mau";
                comboBox.ValueMember = "id";
                comboBox.Location = new Point(20, 45);
                comboBox.Size = new Size(490, 28);

                Label labelKichCo = new Label();
                labelKichCo.Text = "Chọn kích cỡ:";
                labelKichCo.Location = new Point(20, 85);
                labelKichCo.Size = new Size(100, 20);

                CheckedListBox checkedListBoxKichCo = new CheckedListBox();
                checkedListBoxKichCo.Location = new Point(20, 110);
                checkedListBoxKichCo.Size = new Size(490, 200);

                // Load tất cả kích cỡ vào CheckedListBox
                if (allSizes != null && allSizes.Rows.Count > 0)
                {
                    checkedListBoxKichCo.Items.Clear();
                    foreach (DataRow row in allSizes.Rows)
                    {
                        int index = checkedListBoxKichCo.Items.Add(row["kich_co"].ToString());
                        checkedListBoxKichCo.SetItemChecked(index, false);
                    }
                }

                Button btnOK = new Button();
                btnOK.Text = "Thêm";
                btnOK.DialogResult = DialogResult.None;
                btnOK.Location = new Point(350, 330);
                btnOK.Size = new Size(75, 30);

                Button btnCancel = new Button();
                btnCancel.Text = "Hủy";
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Location = new Point(435, 330);
                btnCancel.Size = new Size(75, 30);

                btnOK.Click += (s, args) => { dialog.DialogResult = DialogResult.OK; dialog.Close(); };

                dialog.Controls.Add(labelMauSac);
                dialog.Controls.Add(comboBox);
                dialog.Controls.Add(labelKichCo);
                dialog.Controls.Add(checkedListBoxKichCo);
                dialog.Controls.Add(btnOK);
                dialog.Controls.Add(btnCancel);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (comboBox.SelectedValue == null)
                    {
                        MessageBox.Show("Vui lòng chọn màu sắc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int mauSacId = Convert.ToInt32(comboBox.SelectedValue);
                    
                    // Kiểm tra xem có chọn kích cỡ nào không
                    if (checkedListBoxKichCo.CheckedItems.Count == 0)
                    {
                        MessageBox.Show("Vui lòng chọn ít nhất một kích cỡ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Đặt giá trị mặc định cho giá tiền và tồn kho
                    decimal giaTien = 0;
                    int tonKho = 0;

                    // Thêm variant cho từng kích cỡ được chọn
                    if (!ConnectDatabase.OpenConnection())
                    {
                        MessageBox.Show("Không thể kết nối CSDL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    try
                    {
                        using (MySqlTransaction transaction = ConnectDatabase.Connection.BeginTransaction())
                        {
                            try
                            {
                                foreach (int index in checkedListBoxKichCo.CheckedIndices)
                                {
                                    if (!sizeIdMap.ContainsKey(index)) continue;
                                    int kichCoId = sizeIdMap[index];

                                    // Kiểm tra xem variant đã tồn tại chưa
                                    string checkQuery = @"
                                        SELECT COUNT(1) 
                                        FROM chi_tiet_san_pham 
                                        WHERE san_pham_id = @ProductId 
                                          AND mau_sac_id = @MauSacId 
                                          AND kich_co_id = @KichCoId";

                                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, ConnectDatabase.Connection, transaction))
                                    {
                                        checkCmd.Parameters.AddWithValue("@ProductId", _productId);
                                        checkCmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                                        checkCmd.Parameters.AddWithValue("@KichCoId", kichCoId);

                                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                                        if (count > 0)
                                        {
                                            // Nếu variant đã tồn tại, không làm gì (giữ nguyên giá trị cũ)
                                            continue;
                                        }
                                        else
                                        {
                                            // Insert mới
                                            string insertQuery = @"
                                                INSERT INTO chi_tiet_san_pham 
                                                (san_pham_id, mau_sac_id, kich_co_id, gia_tien, so_luong)
                                                VALUES 
                                                (@ProductId, @MauSacId, @KichCoId, @GiaTien, @SoLuong)";

                                            using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, ConnectDatabase.Connection, transaction))
                                            {
                                                insertCmd.Parameters.AddWithValue("@ProductId", _productId);
                                                insertCmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                                                insertCmd.Parameters.AddWithValue("@KichCoId", kichCoId);
                                                insertCmd.Parameters.AddWithValue("@GiaTien", giaTien);
                                                insertCmd.Parameters.AddWithValue("@SoLuong", tonKho);
                                                insertCmd.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }

                                transaction.Commit();
                                MessageBox.Show("Thêm màu sắc và kích cỡ thành công!", "Thành công", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Reload dữ liệu
                                LoadDetails();
                                
                                // Thông báo có thay đổi dữ liệu
                                DataChanged?.Invoke(this, EventArgs.Empty);
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", 
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi kết nối database: " + ex.Message, "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Sự kiện click nút Xóa Màu Sắc
        private void ButtonXoaMauSac_Click(object sender, EventArgs e)
        {
            if (comboBoxMauSac.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn màu sắc cần xóa.", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int mauSacId = Convert.ToInt32(comboBoxMauSac.SelectedValue);
            string tenMau = comboBoxMauSac.Text;

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tất cả biến thể của màu \"{tenMau}\" khỏi sản phẩm này?\n\n" +
                "Hành động này sẽ xóa tất cả kích cỡ của màu này.",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string deleteQuery = @"
                    DELETE FROM chi_tiet_san_pham 
                    WHERE san_pham_id = @ProductId 
                      AND mau_sac_id = @MauSacId";

                using (MySqlCommand cmd = new MySqlCommand(deleteQuery, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@ProductId", _productId);
                    cmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"Đã xóa {rowsAffected} biến thể của màu \"{tenMau}\".", 
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDetails();
                        
                        // Thông báo có thay đổi dữ liệu
                        DataChanged?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        MessageBox.Show("Không có biến thể nào để xóa.", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút Thêm Kích Cỡ
        private void ButtonThemKichCo_Click(object sender, EventArgs e)
        {
            if (_productId <= 0)
            {
                MessageBox.Show("Không tìm thấy sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxMauSac.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn màu sắc trước.", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int mauSacId = Convert.ToInt32(comboBoxMauSac.SelectedValue);

            // Load tất cả kích cỡ có sẵn
            DataTable allSizes = LoadAllSizes();
            if (allSizes == null || allSizes.Rows.Count == 0)
            {
                MessageBox.Show("Không có kích cỡ nào trong hệ thống.", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Tạo form dialog
            using (Form dialog = new Form())
            {
                dialog.Text = "Chọn Kích Cỡ";
                dialog.Size = new Size(500, 150);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label labelKichCo = new Label();
                labelKichCo.Text = "Chọn kích cỡ:";
                labelKichCo.Location = new Point(20, 20);
                labelKichCo.Size = new Size(100, 20);

                ComboBox comboBox = new ComboBox();
                comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
                comboBox.DataSource = allSizes;
                comboBox.DisplayMember = "kich_co";
                comboBox.ValueMember = "id";
                comboBox.Location = new Point(20, 45);
                comboBox.Size = new Size(440, 28);

                Button btnOK = new Button();
                btnOK.Text = "Thêm";
                btnOK.DialogResult = DialogResult.None;
                btnOK.Location = new Point(300, 85);
                btnOK.Size = new Size(75, 30);

                Button btnCancel = new Button();
                btnCancel.Text = "Hủy";
                btnCancel.DialogResult = DialogResult.Cancel;
                btnCancel.Location = new Point(385, 85);
                btnCancel.Size = new Size(75, 30);

                btnOK.Click += (s, args) => { dialog.DialogResult = DialogResult.OK; dialog.Close(); };

                dialog.Controls.Add(labelKichCo);
                dialog.Controls.Add(comboBox);
                dialog.Controls.Add(btnOK);
                dialog.Controls.Add(btnCancel);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (comboBox.SelectedValue == null)
                    {
                        MessageBox.Show("Vui lòng chọn kích cỡ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int kichCoId = Convert.ToInt32(comboBox.SelectedValue);

                    // Đặt giá trị mặc định cho giá tiền và tồn kho
                    decimal giaTien = 0;
                    int tonKho = 0;

                    if (!ConnectDatabase.OpenConnection())
                    {
                        MessageBox.Show("Không thể kết nối CSDL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    try
                    {
                        // Kiểm tra xem variant đã tồn tại chưa
                        string checkQuery = @"
                            SELECT COUNT(1) 
                            FROM chi_tiet_san_pham 
                            WHERE san_pham_id = @ProductId 
                              AND mau_sac_id = @MauSacId 
                              AND kich_co_id = @KichCoId";

                        bool exists = false;
                        using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, ConnectDatabase.Connection))
                        {
                            checkCmd.Parameters.AddWithValue("@ProductId", _productId);
                            checkCmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                            checkCmd.Parameters.AddWithValue("@KichCoId", kichCoId);
                            exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                        }

                        if (exists)
                        {
                            // Nếu variant đã tồn tại, không làm gì (giữ nguyên giá trị cũ)
                            MessageBox.Show("Kích cỡ này đã tồn tại cho màu sắc đã chọn.", "Thông báo", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        else
                        {
                            // Insert
                            string insertQuery = @"
                                INSERT INTO chi_tiet_san_pham 
                                (san_pham_id, mau_sac_id, kich_co_id, gia_tien, so_luong)
                                VALUES 
                                (@ProductId, @MauSacId, @KichCoId, @GiaTien, @SoLuong)";

                            using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, ConnectDatabase.Connection))
                            {
                                insertCmd.Parameters.AddWithValue("@ProductId", _productId);
                                insertCmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                                insertCmd.Parameters.AddWithValue("@KichCoId", kichCoId);
                                insertCmd.Parameters.AddWithValue("@GiaTien", giaTien);
                                insertCmd.Parameters.AddWithValue("@SoLuong", tonKho);
                                insertCmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Thêm kích cỡ thành công!", "Thành công", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        LoadDetails();
                        
                        // Thông báo có thay đổi dữ liệu
                        DataChanged?.Invoke(this, EventArgs.Empty);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Sự kiện click nút Xóa Kích Cỡ
        private void ButtonXoaKichCo_Click(object sender, EventArgs e)
        {
            if (comboBoxMauSac.SelectedValue == null || comboBoxKichCo.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn màu sắc và kích cỡ cần xóa.", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int mauSacId = Convert.ToInt32(comboBoxMauSac.SelectedValue);
            int kichCoId = Convert.ToInt32(comboBoxKichCo.SelectedValue);
            string tenMau = comboBoxMauSac.Text;
            string kichCo = comboBoxKichCo.Text;

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa biến thể \"{tenMau} - {kichCo}\" khỏi sản phẩm này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string deleteQuery = @"
                    DELETE FROM chi_tiet_san_pham 
                    WHERE san_pham_id = @ProductId 
                      AND mau_sac_id = @MauSacId 
                      AND kich_co_id = @KichCoId";

                using (MySqlCommand cmd = new MySqlCommand(deleteQuery, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@ProductId", _productId);
                    cmd.Parameters.AddWithValue("@MauSacId", mauSacId);
                    cmd.Parameters.AddWithValue("@KichCoId", kichCoId);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Đã xóa biến thể thành công.", "Thành công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDetails();
                        
                        // Thông báo có thay đổi dữ liệu
                        DataChanged?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy biến thể để xóa.", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm load tất cả màu sắc từ database
        private DataTable LoadAllColors()
        {
            DataTable dt = new DataTable();
            try
            {
                if (!ConnectDatabase.OpenConnection()) return null;

                string query = "SELECT id, ten_mau, ma_mau FROM mau_sac ORDER BY ten_mau ASC";
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách màu sắc: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            return dt;
        }

        // Hàm load tất cả kích cỡ từ database
        private DataTable LoadAllSizes()
        {
            DataTable dt = new DataTable();
            try
            {
                if (!ConnectDatabase.OpenConnection()) return null;

                string query = "SELECT id, kich_co FROM kich_co ORDER BY kich_co ASC";
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách kích cỡ: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            return dt;
        }

    }
}
