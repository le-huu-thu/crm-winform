using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class HoaDonChiTiet : Form
    {
        private string _maHoaDon;
        private int _hoaDonId;

        // Event để thông báo khi có thay đổi dữ liệu
        public event EventHandler DataChanged;

        public HoaDonChiTiet(string maHoaDon)
        {
            InitializeComponent();
            _maHoaDon = maHoaDon;
            this.Text = $"Chi tiết Hóa đơn: {maHoaDon}";

            // Thiết lập ComboBox
            comboBoxTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;

            // Mã hóa đơn không thể chỉnh sửa
            textBoxMaHoaDon.ReadOnly = true;
            textBoxMaHoaDon.BackColor = SystemColors.Control;
            textBoxTenKhachHang.ReadOnly = true;
            textBoxTenKhachHang.BackColor = SystemColors.Control;
            textBoxTenNhanVien.ReadOnly = true;
            textBoxTenNhanVien.BackColor = SystemColors.Control;
            textBoxTongTien.ReadOnly = true;
            textBoxTongTien.BackColor = SystemColors.Control;

            // Load dữ liệu cho ComboBox
            LoadComboBoxData();

            // Đăng ký sự kiện
            buttonLuu.Click += ButtonLuu_Click;
            buttonXoa.Click += ButtonXoa_Click;

            LoadDetails();
            LoadChiTietHoaDon();
        }

        public HoaDonChiTiet()
        {
            InitializeComponent();
        }

        // Load dữ liệu cho ComboBox
        private void LoadComboBoxData()
        {
            // Load trạng thái (theo ENUM trong database)
            comboBoxTrangThai.Items.Clear();
            comboBoxTrangThai.Items.Add("Chờ thanh toán");
            comboBoxTrangThai.Items.Add("Đã thanh toán");
            comboBoxTrangThai.Items.Add("Đã hủy");
            comboBoxTrangThai.Items.Add("Đang xử lý");
            comboBoxTrangThai.Items.Add("Hoàn thành");
        }

        // Hàm tải dữ liệu chi tiết hóa đơn
        private void LoadDetails()
        {
            // Đảm bảo kết nối CSDL MỞ
            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            string query = @"
                SELECT 
                    hd.id,
                    hd.ma_hoa_don,
                    hd.trang_thai,
                    hd.tong_tien,
                    hd.ghi_chu,
                    COALESCE(kh.ho_ten, 'Khách lẻ') AS ten_khach_hang,
                    COALESCE(nv.ho_ten, 'Chưa xác định') AS ten_nhan_vien
                FROM 
                    hoa_don hd
                LEFT JOIN 
                    khach_hang kh ON hd.khach_hang_id = kh.id
                LEFT JOIN 
                    nhan_vien nv ON hd.nhan_vien_id = nv.id
                WHERE 
                    hd.ma_hoa_don = @MaHD AND hd.is_deleted = 0";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@MaHD", _maHoaDon);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Lấy ID Hóa đơn
                            _hoaDonId = reader.GetInt32("id");

                            // Gán thông tin vào các controls
                            textBoxMaHoaDon.Text = reader.GetString("ma_hoa_don");
                            textBoxTenKhachHang.Text = reader.GetString("ten_khach_hang");
                            textBoxTenNhanVien.Text = reader.GetString("ten_nhan_vien");
                            textBoxTongTien.Text = reader.GetDecimal("tong_tien").ToString("N0") + " VND";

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

                            // Ghi chú
                            textBoxGhiChu.Text = reader.IsDBNull(reader.GetOrdinal("ghi_chu")) ? "" : reader.GetString("ghi_chu");
                        }
                        else
                        {
                            MessageBox.Show($"Không tìm thấy hóa đơn có Mã: {_maHoaDon}", "Lỗi dữ liệu");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin hóa đơn: " + ex.Message, "Lỗi CSDL");
            }
        }

        // Hàm tải chi tiết hóa đơn (danh sách sản phẩm)
        private void LoadChiTietHoaDon()
        {
            if (_hoaDonId <= 0) return;

            // Đảm bảo kết nối CSDL MỞ
            if (!ConnectDatabase.OpenConnection())
            {
                return;
            }

            string query = @"
                SELECT 
                    cthd.id,
                    sp.ten_san_pham,
                    sp.ma_san_pham,
                    cthd.so_luong,
                    cthd.gia_tien_tai_thoi_diem_do,
                    cthd.thanh_tien,
                    COALESCE(ms.ten_mau, '') AS ten_mau,
                    COALESCE(kc.kich_co, '') AS kich_co
                FROM 
                    chi_tiet_hoa_don cthd
                INNER JOIN 
                    san_pham sp ON cthd.san_pham_id = sp.id
                LEFT JOIN 
                    chi_tiet_san_pham ctsp ON cthd.chi_tiet_san_pham_id = ctsp.id
                LEFT JOIN 
                    mau_sac ms ON ctsp.mau_sac_id = ms.id
                LEFT JOIN 
                    kich_co kc ON ctsp.kich_co_id = kc.id
                WHERE 
                    cthd.hoa_don_id = @HoaDonId
                ORDER BY 
                    cthd.id";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@HoaDonId", _hoaDonId);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridViewChiTiet.DataSource = dt;

                    // Ẩn cột ID
                    if (dataGridViewChiTiet.Columns["id"] != null)
                    {
                        dataGridViewChiTiet.Columns["id"].Visible = false;
                    }

                    // Đặt tên cột và format
                    if (dataGridViewChiTiet.Columns["ten_san_pham"] != null)
                        dataGridViewChiTiet.Columns["ten_san_pham"].HeaderText = "Tên sản phẩm";
                    if (dataGridViewChiTiet.Columns["ma_san_pham"] != null)
                        dataGridViewChiTiet.Columns["ma_san_pham"].HeaderText = "Mã SP";
                    if (dataGridViewChiTiet.Columns["so_luong"] != null)
                        dataGridViewChiTiet.Columns["so_luong"].HeaderText = "Số lượng";
                    if (dataGridViewChiTiet.Columns["gia_tien_tai_thoi_diem_do"] != null)
                    {
                        dataGridViewChiTiet.Columns["gia_tien_tai_thoi_diem_do"].HeaderText = "Đơn giá";
                        dataGridViewChiTiet.Columns["gia_tien_tai_thoi_diem_do"].DefaultCellStyle.Format = "N0";
                    }
                    if (dataGridViewChiTiet.Columns["thanh_tien"] != null)
                    {
                        dataGridViewChiTiet.Columns["thanh_tien"].HeaderText = "Thành tiền";
                        dataGridViewChiTiet.Columns["thanh_tien"].DefaultCellStyle.Format = "N0";
                    }
                    if (dataGridViewChiTiet.Columns["ten_mau"] != null)
                        dataGridViewChiTiet.Columns["ten_mau"].HeaderText = "Màu";
                    if (dataGridViewChiTiet.Columns["kich_co"] != null)
                        dataGridViewChiTiet.Columns["kich_co"].HeaderText = "Size";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi CSDL");
            }
        }

        // Sự kiện click nút Lưu
        private void ButtonLuu_Click(object sender, EventArgs e)
        {
            if (_hoaDonId <= 0)
            {
                MessageBox.Show("Không tìm thấy hóa đơn để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                // Cập nhật thông tin hóa đơn
                string updateQuery = @"
                    UPDATE hoa_don 
                    SET trang_thai = @TrangThai,
                        ghi_chu = @GhiChu,
                        ngay_cap_nhat = NOW()
                    WHERE id = @HoaDonId";

                using (MySqlCommand cmd = new MySqlCommand(updateQuery, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@TrangThai", comboBoxTrangThai.SelectedItem == null ? (object)DBNull.Value : comboBoxTrangThai.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@GhiChu", string.IsNullOrWhiteSpace(textBoxGhiChu.Text) ? (object)DBNull.Value : textBoxGhiChu.Text.Trim());
                    cmd.Parameters.AddWithValue("@HoaDonId", _hoaDonId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected == 0)
                    {
                        MessageBox.Show("Không thể cập nhật thông tin hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                MessageBox.Show("Lưu thông tin hóa đơn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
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
            // Kiểm tra xem có hóa đơn để xóa không
            if (_hoaDonId <= 0)
            {
                MessageBox.Show("Không tìm thấy hóa đơn để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận xóa với người dùng
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa hóa đơn \"{_maHoaDon}\"?\n\n" +
                "Hành động này không thể hoàn tác!",
                "Xác nhận xóa hóa đơn",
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
                        string deleteQuery = "UPDATE hoa_don SET is_deleted = 1, ngay_cap_nhat = NOW() WHERE id = @HoaDonId";
                        using (MySqlCommand cmd = new MySqlCommand(deleteQuery, ConnectDatabase.Connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@HoaDonId", _hoaDonId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                transaction.Rollback();
                                MessageBox.Show("Không thể xóa hóa đơn. Hóa đơn có thể đã bị xóa trước đó.", 
                                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        // Thông báo thành công và đóng form
                        MessageBox.Show("Đã xóa hóa đơn thành công!", "Thành công", 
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
                        MessageBox.Show("Lỗi khi xóa hóa đơn: " + sqlEx.Message, 
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, 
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
    }
}

