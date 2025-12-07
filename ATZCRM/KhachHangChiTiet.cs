using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class KhachHangChiTiet : Form
    {
        private string _maKhachHang;
        private int _khachHangId;

        // Event để thông báo khi có thay đổi dữ liệu
        public event EventHandler DataChanged;

        public KhachHangChiTiet(string maKhachHang)
        {
            InitializeComponent();
            _maKhachHang = maKhachHang;
            this.Text = $"Chi tiết Khách hàng: {maKhachHang}";

            // Thiết lập ComboBox
            comboBoxGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;

            // Mã khách hàng không thể chỉnh sửa
            textBoxMaKhachHang.ReadOnly = true;
            textBoxMaKhachHang.BackColor = SystemColors.Control;

            // Load dữ liệu cho ComboBox
            LoadComboBoxData();

            // Đăng ký sự kiện
            buttonLuu.Click += ButtonLuu_Click;
            buttonXoa.Click += ButtonXoa_Click;

            LoadDetails();
            LoadHoaDonList();
        }

        public KhachHangChiTiet()
        {
            InitializeComponent();
        }

        // Load dữ liệu cho ComboBox
        private void LoadComboBoxData()
        {
            // Load giới tính
            comboBoxGioiTinh.Items.Clear();
            comboBoxGioiTinh.Items.Add("Nam");
            comboBoxGioiTinh.Items.Add("Nữ");
            comboBoxGioiTinh.Items.Add("Khác");

            // Load trạng thái (theo ENUM trong database)
            comboBoxTrangThai.Items.Clear();
            comboBoxTrangThai.Items.Add("Hoạt động");
            comboBoxTrangThai.Items.Add("Tạm ngưng");
            comboBoxTrangThai.Items.Add("Ngừng giao dịch");
            comboBoxTrangThai.Items.Add("Tiềm năng");
            comboBoxTrangThai.Items.Add("Đã giao dịch");
            comboBoxTrangThai.Items.Add("Mới");
        }

        // Hàm tải dữ liệu chi tiết
        private void LoadDetails()
        {
            // Đảm bảo kết nối CSDL MỞ
            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            string query = "SELECT id, ma_khach_hang, ho_ten, so_dien_thoai, email, gioi_tinh, ngay_sinh, dia_chi, trang_thai, diem_tich_luy FROM khach_hang WHERE ma_khach_hang = @MaKH AND is_deleted = 0";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@MaKH", _maKhachHang);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lấy ID Khách hàng
                            _khachHangId = reader.GetInt32("id");

                            // Gán thông tin vào các controls
                            textBoxMaKhachHang.Text = reader.GetString("ma_khach_hang");
                            textBoxHoTen.Text = reader.GetString("ho_ten");
                            
                            textBoxSoDienThoai.Text = reader.IsDBNull(reader.GetOrdinal("so_dien_thoai")) ? "" : reader.GetString("so_dien_thoai");
                            textBoxEmail.Text = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email");
                            textBoxDiaChi.Text = reader.IsDBNull(reader.GetOrdinal("dia_chi")) ? "" : reader.GetString("dia_chi");
                            
                            // Giới tính
                            if (!reader.IsDBNull(reader.GetOrdinal("gioi_tinh")))
                            {
                                string gioiTinh = reader.GetString("gioi_tinh");
                                int index = comboBoxGioiTinh.Items.IndexOf(gioiTinh);
                                if (index >= 0)
                                {
                                    comboBoxGioiTinh.SelectedIndex = index;
                                }
                            }

                            // Ngày sinh (database là DATE, dùng GetDateTime thay vì GetString)
                            if (!reader.IsDBNull(reader.GetOrdinal("ngay_sinh")))
                            {
                                DateTime ngaySinh = reader.GetDateTime("ngay_sinh");
                                dateTimePickerNgaySinh.Value = ngaySinh;
                            }

                            // Trạng thái
                            if (!reader.IsDBNull(reader.GetOrdinal("trang_thai")))
                            {
                                string trangThai = reader.GetString("trang_thai");
                                int index = comboBoxTrangThai.Items.IndexOf(trangThai);
                                if (index >= 0)
                                {
                                    comboBoxTrangThai.SelectedIndex = index;
                                }
                            }

                            // Điểm tích lũy
                            textBoxDiemTichLuy.Text = reader.GetInt32("diem_tich_luy").ToString();
                        }
                        else
                        {
                            MessageBox.Show($"Không tìm thấy khách hàng có Mã: {_maKhachHang}", "Lỗi dữ liệu");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin khách hàng: " + ex.Message, "Lỗi CSDL");
            }
        }

        // Sự kiện click nút Lưu
        private void ButtonLuu_Click(object sender, EventArgs e)
        {
            // Validate dữ liệu
            if (string.IsNullOrWhiteSpace(textBoxHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxHoTen.Focus();
                return;
            }

            if (_khachHangId <= 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Parse điểm tích lũy
                int diemTichLuy = 0;
                if (!int.TryParse(textBoxDiemTichLuy.Text.Trim(), out diemTichLuy))
                {
                    diemTichLuy = 0;
                }

                // Cập nhật thông tin khách hàng
                string updateQuery = @"
                    UPDATE khach_hang 
                    SET ho_ten = @HoTen,
                        so_dien_thoai = @SoDienThoai,
                        email = @Email,
                        gioi_tinh = @GioiTinh,
                        ngay_sinh = @NgaySinh,
                        dia_chi = @DiaChi,
                        trang_thai = @TrangThai,
                        diem_tich_luy = @DiemTichLuy,
                        ngay_cap_nhat = NOW()
                    WHERE id = @KhachHangId";

                using (MySqlCommand cmd = new MySqlCommand(updateQuery, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@HoTen", textBoxHoTen.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoDienThoai", string.IsNullOrWhiteSpace(textBoxSoDienThoai.Text) ? (object)DBNull.Value : textBoxSoDienThoai.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(textBoxEmail.Text) ? (object)DBNull.Value : textBoxEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@GioiTinh", comboBoxGioiTinh.SelectedItem == null ? (object)DBNull.Value : comboBoxGioiTinh.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@NgaySinh", dateTimePickerNgaySinh.Value.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@DiaChi", string.IsNullOrWhiteSpace(textBoxDiaChi.Text) ? (object)DBNull.Value : textBoxDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@TrangThai", comboBoxTrangThai.SelectedItem == null ? (object)DBNull.Value : comboBoxTrangThai.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@DiemTichLuy", diemTichLuy);
                    cmd.Parameters.AddWithValue("@KhachHangId", _khachHangId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("Không thể cập nhật thông tin khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                MessageBox.Show("Lưu thông tin khách hàng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Thông báo có thay đổi dữ liệu
                DataChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu thông tin: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện click nút Xóa
        private void ButtonXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có khách hàng để xóa không
            if (_khachHangId <= 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận xóa với người dùng
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa khách hàng \"{textBoxHoTen.Text}\" (Mã: {_maKhachHang})?\n\n" +
                "Hành động này không thể hoàn tác!",
                "Xác nhận xóa khách hàng",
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
                        string deleteQuery = "UPDATE khach_hang SET is_deleted = 1, ngay_cap_nhat = NOW() WHERE id = @KhachHangId";
                        using (MySqlCommand cmd = new MySqlCommand(deleteQuery, ConnectDatabase.Connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@KhachHangId", _khachHangId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Không thể xóa khách hàng. Khách hàng có thể đã bị xóa trước đó.", 
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        // Thông báo thành công và đóng form
                        MessageBox.Show("Đã xóa khách hàng thành công!", "Thành công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Thông báo có thay đổi dữ liệu
                        DataChanged?.Invoke(this, EventArgs.Empty);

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
                                "Không thể xóa khách hàng này vì đang được sử dụng ở nơi khác trong hệ thống.\n\n" +
                                "Vui lòng kiểm tra lại các hóa đơn hoặc dữ liệu liên quan trước khi xóa.",
                                "Lỗi xóa khách hàng",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi khi xóa khách hàng: " + sqlEx.Message, 
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi xóa khách hàng: " + ex.Message, 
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

        // Hàm tải danh sách hóa đơn của khách hàng
        private void LoadHoaDonList()
        {
            if (_khachHangId <= 0)
            {
                // Nếu chưa có ID khách hàng, xóa dữ liệu DataGridView
                dataGridViewHoaDon.DataSource = null;
                return;
            }

            // Đảm bảo kết nối CSDL MỞ
            if (!ConnectDatabase.OpenConnection())
            {
                return;
            }

            string query = @"
                SELECT 
                    hd.ma_hoa_don,
                    hd.trang_thai,
                    hd.tong_tien,
                    hd.ngay_tao,
                    COALESCE(nv.ho_ten, 'Chưa xác định') AS ten_nhan_vien
                FROM 
                    hoa_don hd
                LEFT JOIN 
                    nhan_vien nv ON hd.nhan_vien_id = nv.id
                WHERE 
                    hd.khach_hang_id = @KhachHangId 
                    AND hd.is_deleted = 0
                ORDER BY 
                    hd.ngay_tao DESC, hd.id DESC";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@KhachHangId", _khachHangId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Set DataSource first
                    dataGridViewHoaDon.DataSource = dt;

                    // Use DataBindingComplete event to safely access generated columns after binding
                    dataGridViewHoaDon.DataBindingComplete -= DataGridViewHoaDon_DataBindingComplete;
                    dataGridViewHoaDon.DataBindingComplete += DataGridViewHoaDon_DataBindingComplete;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Handler runs after data binding is complete so columns are guaranteed to be created and associated
        private void DataGridViewHoaDon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            // detach to run only once
            dataGridViewHoaDon.DataBindingComplete -= DataGridViewHoaDon_DataBindingComplete;

            try
            {
                FormatHoaDonColumns();
            }
            catch
            {
                // swallow any exceptions to avoid crashing the UI; logging could be added here
            }
        }

        // Helper to format columns safely
        private void FormatHoaDonColumns()
        {
            if (dataGridViewHoaDon.Columns == null) return;

            DataGridViewColumn col;

            col = dataGridViewHoaDon.Columns["ma_hoa_don"];
            if (col != null && col.DataGridView != null)
            {
                col.HeaderText = "Mã hóa đơn";
                col.Width = 150;
            }

            col = dataGridViewHoaDon.Columns["trang_thai"];
            if (col != null && col.DataGridView != null)
            {
                col.HeaderText = "Trạng thái";
                col.Width = 120;
            }

            col = dataGridViewHoaDon.Columns["tong_tien"];
            if (col != null && col.DataGridView != null)
            {
                col.HeaderText = "Tổng tiền";
                col.Width = 150;
                col.DefaultCellStyle.Format = "N0";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            col = dataGridViewHoaDon.Columns["ngay_tao"];
            if (col != null && col.DataGridView != null)
            {
                col.HeaderText = "Ngày tạo";
                col.Width = 150;
                col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            col = dataGridViewHoaDon.Columns["ten_nhan_vien"];
            if (col != null && col.DataGridView != null)
            {
                col.HeaderText = "Nhân viên";
                col.Width = 150;
            }
        }

        // Sự kiện double-click vào DataGridView để mở chi tiết hóa đơn
        private void DataGridViewHoaDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Không phải là dòng dữ liệu

            DataGridViewRow row = dataGridViewHoaDon.Rows[e.RowIndex];
            if (row.Cells["ma_hoa_don"] != null && row.Cells["ma_hoa_don"].Value != null)
            {
                string maHoaDon = row.Cells["ma_hoa_don"].Value.ToString();

                // Mở form chi tiết hóa đơn
                HoaDonChiTiet formChiTiet = new HoaDonChiTiet(maHoaDon);
                formChiTiet.DataChanged += (s, args) => 
                {
                    // Khi có thay đổi trong hóa đơn, reload lại danh sách
                    LoadHoaDonList();
                };
                formChiTiet.ShowDialog();
            }
        }
    }
}

