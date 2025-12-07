using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class ThemHoaDon : Form
    {
        private DataTable _chiTietTable;
        private List<ChiTietHoaDonItem> _chiTietList;

        public ThemHoaDon()
        {
            InitializeComponent();
            _chiTietList = new List<ChiTietHoaDonItem>();

            // Thiết lập ComboBox
            comboBoxTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;

            // Thiết lập DataGridView
            dataGridViewChiTiet.AllowUserToAddRows = false;
            dataGridViewChiTiet.ReadOnly = true;
            dataGridViewChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Đăng ký sự kiện
            buttonThemSanPham.Click += ButtonThemSanPham_Click;
            buttonXoaSanPham.Click += ButtonXoaSanPham_Click;
            btnLuu.Click += ButtonLuu_Click;
            btnHuy.Click += ButtonHuy_Click;

            // Load dữ liệu
            LoadComboBoxData();
            InitializeChiTietTable();

            // Tự động tạo mã hóa đơn
            textBoxMaHoaDon.Text = GenerateMaHoaDon();
        }

        // Load dữ liệu cho ComboBox
        private void LoadComboBoxData()
        {
            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL.", "Lỗi");
                return;
            }

            try
            {
                // Load khách hàng
                comboBoxKhachHang.Items.Clear();
                comboBoxKhachHang.Items.Add(new ComboBoxItem(0, "Khách lẻ"));
                string queryKH = "SELECT id, ho_ten, ma_khach_hang FROM khach_hang WHERE is_deleted = 0 ORDER BY ho_ten";
                using (MySqlCommand cmd = new MySqlCommand(queryKH, ConnectDatabase.Connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string display = $"{reader.GetString("ho_ten")} ({reader.GetString("ma_khach_hang")})";
                            comboBoxKhachHang.Items.Add(new ComboBoxItem(reader.GetInt32("id"), display));
                        }
                    }
                }
                comboBoxKhachHang.DisplayMember = "Text";
                comboBoxKhachHang.ValueMember = "Value";
                comboBoxKhachHang.SelectedIndex = 0;

                // Load nhân viên
                comboBoxNhanVien.Items.Clear();
                comboBoxNhanVien.Items.Add(new ComboBoxItem(0, "Chưa xác định"));
                string queryNV = "SELECT id, ho_ten, ma_nhan_vien FROM nhan_vien ORDER BY ho_ten";
                using (MySqlCommand cmd = new MySqlCommand(queryNV, ConnectDatabase.Connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string display = $"{reader.GetString("ho_ten")} ({reader.GetString("ma_nhan_vien")})";
                            comboBoxNhanVien.Items.Add(new ComboBoxItem(reader.GetInt32("id"), display));
                        }
                    }
                }
                comboBoxNhanVien.DisplayMember = "Text";
                comboBoxNhanVien.ValueMember = "Value";
                comboBoxNhanVien.SelectedIndex = 0;

                // Load trạng thái
                comboBoxTrangThai.Items.Clear();
                comboBoxTrangThai.Items.Add("Chờ thanh toán");
                comboBoxTrangThai.Items.Add("Đã thanh toán");
                comboBoxTrangThai.Items.Add("Đang xử lý");
                comboBoxTrangThai.SelectedIndex = 0; // Mặc định "Chờ thanh toán"
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi");
            }
        }

        // Khởi tạo DataTable cho chi tiết
        private void InitializeChiTietTable()
        {
            _chiTietTable = new DataTable();
            _chiTietTable.Columns.Add("MaSanPham", typeof(string));
            _chiTietTable.Columns.Add("TenSanPham", typeof(string));
            _chiTietTable.Columns.Add("MauSac", typeof(string));
            _chiTietTable.Columns.Add("KichCo", typeof(string));
            _chiTietTable.Columns.Add("GiaTien", typeof(decimal));
            _chiTietTable.Columns.Add("SoLuong", typeof(int));
            _chiTietTable.Columns.Add("ThanhTien", typeof(decimal));
            _chiTietTable.Columns.Add("SanPhamId", typeof(int));
            _chiTietTable.Columns.Add("ChiTietSanPhamId", typeof(int));

            dataGridViewChiTiet.DataSource = _chiTietTable;

            // Ẩn cột ID
            if (dataGridViewChiTiet.Columns["SanPhamId"] != null)
                dataGridViewChiTiet.Columns["SanPhamId"].Visible = false;
            if (dataGridViewChiTiet.Columns["ChiTietSanPhamId"] != null)
                dataGridViewChiTiet.Columns["ChiTietSanPhamId"].Visible = false;

            // Đặt tên cột và format
            if (dataGridViewChiTiet.Columns["MaSanPham"] != null)
                dataGridViewChiTiet.Columns["MaSanPham"].HeaderText = "Mã SP";
            if (dataGridViewChiTiet.Columns["TenSanPham"] != null)
                dataGridViewChiTiet.Columns["TenSanPham"].HeaderText = "Tên sản phẩm";
            if (dataGridViewChiTiet.Columns["MauSac"] != null)
                dataGridViewChiTiet.Columns["MauSac"].HeaderText = "Màu";
            if (dataGridViewChiTiet.Columns["KichCo"] != null)
                dataGridViewChiTiet.Columns["KichCo"].HeaderText = "Size";
            if (dataGridViewChiTiet.Columns["GiaTien"] != null)
            {
                dataGridViewChiTiet.Columns["GiaTien"].HeaderText = "Đơn giá";
                dataGridViewChiTiet.Columns["GiaTien"].DefaultCellStyle.Format = "N0";
            }
            if (dataGridViewChiTiet.Columns["SoLuong"] != null)
                dataGridViewChiTiet.Columns["SoLuong"].HeaderText = "Số lượng";
            if (dataGridViewChiTiet.Columns["ThanhTien"] != null)
            {
                dataGridViewChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dataGridViewChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }

        // Sự kiện click nút Thêm sản phẩm
        private void ButtonThemSanPham_Click(object sender, EventArgs e)
        {
            using (ChonSanPhamHoaDon formChon = new ChonSanPhamHoaDon())
            {
                if (formChon.ShowDialog() == DialogResult.OK)
                {
                    var selectedItem = formChon.SelectedItem;
                    if (selectedItem != null)
                    {
                        _chiTietList.Add(selectedItem);
                        RefreshChiTietGrid();
                        CalculateTongTien();
                    }
                }
            }
        }

        // Sự kiện click nút Xóa sản phẩm
        private void ButtonXoaSanPham_Click(object sender, EventArgs e)
        {
            if (dataGridViewChiTiet.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo");
                return;
            }

            int selectedIndex = dataGridViewChiTiet.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < _chiTietList.Count)
            {
                _chiTietList.RemoveAt(selectedIndex);
                RefreshChiTietGrid();
                CalculateTongTien();
            }
        }

        // Refresh DataGridView
        private void RefreshChiTietGrid()
        {
            _chiTietTable.Rows.Clear();
            foreach (var item in _chiTietList)
            {
                DataRow row = _chiTietTable.NewRow();
                row["MaSanPham"] = item.MaSanPham;
                row["TenSanPham"] = item.TenSanPham;
                row["MauSac"] = item.MauSac;
                row["KichCo"] = item.KichCo;
                row["GiaTien"] = item.GiaTien;
                row["SoLuong"] = item.SoLuong;
                row["ThanhTien"] = item.ThanhTien;
                row["SanPhamId"] = item.SanPhamId;
                row["ChiTietSanPhamId"] = item.ChiTietSanPhamId ?? (object)DBNull.Value;
                _chiTietTable.Rows.Add(row);
            }
        }

        // Tính tổng tiền
        private void CalculateTongTien()
        {
            decimal tongTien = _chiTietList.Sum(x => x.ThanhTien);
            textBoxTongTien.Text = tongTien.ToString("N0") + " VND";
        }

        // Sự kiện click nút Lưu
        private void ButtonLuu_Click(object sender, EventArgs e)
        {
            // Tự động tạo mã hóa đơn nếu chưa nhập
            if (string.IsNullOrWhiteSpace(textBoxMaHoaDon.Text))
            {
                // Tạo mã hóa đơn tự động: HD + YYYYMMDD + số thứ tự
                string maHoaDon = GenerateMaHoaDon();
                textBoxMaHoaDon.Text = maHoaDon;
            }

            if (comboBoxTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái hóa đơn.", "Thiếu thông tin");
                return;
            }

            if (_chiTietList.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một sản phẩm vào hóa đơn.", "Thiếu thông tin");
                return;
            }

            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL.", "Lỗi");
                return;
            }

            try
            {
                // Kiểm tra mã hóa đơn trùng
                string checkQuery = "SELECT COUNT(*) FROM hoa_don WHERE ma_hoa_don = @MaHD AND is_deleted = 0";
                using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, ConnectDatabase.Connection))
                {
                    checkCmd.Parameters.AddWithValue("@MaHD", textBoxMaHoaDon.Text.Trim());
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("Mã hóa đơn đã tồn tại. Vui lòng chọn mã khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Lấy khách hàng ID và nhân viên ID
                int? khachHangId = null;
                if (comboBoxKhachHang.SelectedItem != null)
                {
                    var item = (ComboBoxItem)comboBoxKhachHang.SelectedItem;
                    if (item.Value > 0)
                    {
                        khachHangId = item.Value;
                    }
                }

                int? nhanVienId = null;
                if (comboBoxNhanVien.SelectedItem != null)
                {
                    var item = (ComboBoxItem)comboBoxNhanVien.SelectedItem;
                    if (item.Value > 0)
                    {
                        nhanVienId = item.Value;
                    }
                }

                decimal tongTien = _chiTietList.Sum(x => x.ThanhTien);

                // Bắt đầu transaction
                using (MySqlTransaction transaction = ConnectDatabase.Connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert hóa đơn
                        string insertHoaDonQuery = @"
                            INSERT INTO hoa_don (ma_hoa_don, trang_thai, ghi_chu, khach_hang_id, nhan_vien_id, tong_tien, ngay_tao, ngay_cap_nhat)
                            VALUES (@MaHD, @TrangThai, @GhiChu, @KhachHangId, @NhanVienId, @TongTien, NOW(), NOW())";

                        int hoaDonId;
                        using (MySqlCommand cmd = new MySqlCommand(insertHoaDonQuery, ConnectDatabase.Connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", textBoxMaHoaDon.Text.Trim());
                            cmd.Parameters.AddWithValue("@TrangThai", comboBoxTrangThai.SelectedItem.ToString());
                            cmd.Parameters.AddWithValue("@GhiChu", string.IsNullOrWhiteSpace(textBoxGhiChu.Text) ? (object)DBNull.Value : textBoxGhiChu.Text.Trim());
                            cmd.Parameters.AddWithValue("@KhachHangId", khachHangId.HasValue ? (object)khachHangId.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@NhanVienId", nhanVienId.HasValue ? (object)nhanVienId.Value : DBNull.Value);
                            cmd.Parameters.AddWithValue("@TongTien", tongTien);
                            cmd.ExecuteNonQuery();
                            hoaDonId = (int)cmd.LastInsertedId;
                        }

                        // 2. Insert chi tiết hóa đơn
                        foreach (var item in _chiTietList)
                        {
                            string insertChiTietQuery = @"
                                INSERT INTO chi_tiet_hoa_don (hoa_don_id, san_pham_id, chi_tiet_san_pham_id, gia_tien_tai_thoi_diem_do, so_luong, thanh_tien)
                                VALUES (@HoaDonId, @SanPhamId, @ChiTietSanPhamId, @GiaTien, @SoLuong, @ThanhTien)";

                            using (MySqlCommand cmd = new MySqlCommand(insertChiTietQuery, ConnectDatabase.Connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@HoaDonId", hoaDonId);
                                cmd.Parameters.AddWithValue("@SanPhamId", item.SanPhamId);
                                cmd.Parameters.AddWithValue("@ChiTietSanPhamId", item.ChiTietSanPhamId.HasValue ? (object)item.ChiTietSanPhamId.Value : DBNull.Value);
                                cmd.Parameters.AddWithValue("@GiaTien", item.GiaTien);
                                cmd.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                                cmd.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        MessageBox.Show("Tạo hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi tạo hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ButtonHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Tạo mã hóa đơn tự động
        private string GenerateMaHoaDon()
        {
            if (!ConnectDatabase.OpenConnection())
            {
                return "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            }

            try
            {
                string prefix = "HD" + DateTime.Now.ToString("yyyyMMdd");
                string query = "SELECT COUNT(*) FROM hoa_don WHERE ma_hoa_don LIKE @Prefix AND is_deleted = 0";
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@Prefix", prefix + "%");
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return prefix + (count + 1).ToString("D4");
                }
            }
            catch
            {
                return "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");
            }
        }
    }

    // Helper class cho ComboBox
    public class ComboBoxItem
    {
        public int Value { get; set; }
        public string Text { get; set; }

        public ComboBoxItem(int value, string text)
        {
            Value = value;
            Text = text;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}

