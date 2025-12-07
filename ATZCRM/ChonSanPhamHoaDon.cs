using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class ChonSanPhamHoaDon : Form
    {
        public ChiTietHoaDonItem SelectedItem { get; private set; }

        private int _selectedSanPhamId = 0;
        private int? _selectedChiTietSanPhamId = null;
        private decimal _selectedGiaTien = 0;

        public ChonSanPhamHoaDon()
        {
            InitializeComponent();

            // Thiết lập ComboBox
            comboBoxSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxMauSac.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxKichCo.DropDownStyle = ComboBoxStyle.DropDownList;

            // Đăng ký sự kiện
            comboBoxSanPham.SelectedIndexChanged += ComboBoxSanPham_SelectedIndexChanged;
            comboBoxMauSac.SelectedIndexChanged += ComboBoxMauSac_SelectedIndexChanged;
            comboBoxKichCo.SelectedIndexChanged += ComboBoxKichCo_SelectedIndexChanged;
            numericUpDownSoLuong.ValueChanged += NumericUpDownSoLuong_ValueChanged;
            buttonXacNhan.Click += ButtonXacNhan_Click;
            buttonHuy.Click += ButtonHuy_Click;

            LoadSanPham();
        }

        // Load danh sách sản phẩm
        private void LoadSanPham()
        {
            if (!ConnectDatabase.OpenConnection())
            {
                MessageBox.Show("Không thể kết nối CSDL.", "Lỗi");
                return;
            }

            try
            {
                comboBoxSanPham.Items.Clear();
                string query = "SELECT id, ma_san_pham, ten_san_pham FROM san_pham WHERE is_deleted = 0 ORDER BY ten_san_pham";
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string display = $"{reader.GetString("ten_san_pham")} ({reader.GetString("ma_san_pham")})";
                            comboBoxSanPham.Items.Add(new ComboBoxItem(reader.GetInt32("id"), display));
                        }
                    }
                }
                comboBoxSanPham.DisplayMember = "Text";
                comboBoxSanPham.ValueMember = "Value";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sản phẩm: " + ex.Message, "Lỗi");
            }
        }

        // Load màu sắc và kích cỡ khi chọn sản phẩm
        private void ComboBoxSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSanPham.SelectedItem == null) return;

            var item = (ComboBoxItem)comboBoxSanPham.SelectedItem;
            _selectedSanPhamId = item.Value;

            LoadMauSacVaKichCo();
        }

        private void LoadMauSacVaKichCo()
        {
            comboBoxMauSac.Items.Clear();
            comboBoxKichCo.Items.Clear();
            _selectedChiTietSanPhamId = null;
            _selectedGiaTien = 0;

            if (_selectedSanPhamId <= 0) return;

            if (!ConnectDatabase.OpenConnection()) return;

            try
            {
                // Load màu sắc và kích cỡ từ chi_tiet_san_pham
                string query = @"
                    SELECT DISTINCT
                        ctsp.id,
                        ctsp.gia_tien,
                        ms.ten_mau,
                        kc.kich_co
                    FROM 
                        chi_tiet_san_pham ctsp
                    INNER JOIN 
                        mau_sac ms ON ctsp.mau_sac_id = ms.id
                    INNER JOIN 
                        kich_co kc ON ctsp.kich_co_id = kc.id
                    WHERE 
                        ctsp.san_pham_id = @SanPhamId
                    ORDER BY 
                        ms.ten_mau, kc.kich_co";

                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@SanPhamId", _selectedSanPhamId);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string mauSac = reader.GetString("ten_mau");
                            string kichCo = reader.GetString("kich_co");
                            int chiTietId = reader.GetInt32("id");
                            decimal giaTien = reader.GetDecimal("gia_tien");

                            // Thêm màu sắc (nếu chưa có)
                            if (!comboBoxMauSac.Items.Contains(mauSac))
                            {
                                comboBoxMauSac.Items.Add(mauSac);
                            }

                            // Thêm kích cỡ (nếu chưa có)
                            if (!comboBoxKichCo.Items.Contains(kichCo))
                            {
                                comboBoxKichCo.Items.Add(kichCo);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải màu sắc và kích cỡ: " + ex.Message, "Lỗi");
            }
        }

        private void ComboBoxMauSac_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGiaTien();
        }

        private void ComboBoxKichCo_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGiaTien();
        }

        private void UpdateGiaTien()
        {
            if (comboBoxMauSac.SelectedItem == null || comboBoxKichCo.SelectedItem == null)
            {
                _selectedChiTietSanPhamId = null;
                _selectedGiaTien = 0;
                labelGiaTien.Text = "Giá: 0 VND";
                return;
            }

            string tenMau = comboBoxMauSac.SelectedItem.ToString();
            string kichCo = comboBoxKichCo.SelectedItem.ToString();

            if (!ConnectDatabase.OpenConnection()) return;

            try
            {
                string query = @"
                    SELECT 
                        ctsp.id,
                        ctsp.gia_tien
                    FROM 
                        chi_tiet_san_pham ctsp
                    INNER JOIN 
                        mau_sac ms ON ctsp.mau_sac_id = ms.id
                    INNER JOIN 
                        kich_co kc ON ctsp.kich_co_id = kc.id
                    WHERE 
                        ctsp.san_pham_id = @SanPhamId
                        AND ms.ten_mau = @TenMau
                        AND kc.kich_co = @KichCo
                    LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@SanPhamId", _selectedSanPhamId);
                    cmd.Parameters.AddWithValue("@TenMau", tenMau);
                    cmd.Parameters.AddWithValue("@KichCo", kichCo);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            _selectedChiTietSanPhamId = reader.GetInt32("id");
                            _selectedGiaTien = reader.GetDecimal("gia_tien");
                            labelGiaTien.Text = $"Giá: {_selectedGiaTien:N0} VND";
                        }
                        else
                        {
                            _selectedChiTietSanPhamId = null;
                            _selectedGiaTien = 0;
                            labelGiaTien.Text = "Giá: 0 VND";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải giá tiền: " + ex.Message, "Lỗi");
            }

            CalculateThanhTien();
        }

        private void NumericUpDownSoLuong_ValueChanged(object sender, EventArgs e)
        {
            CalculateThanhTien();
        }

        private void CalculateThanhTien()
        {
            int soLuong = (int)numericUpDownSoLuong.Value;
            decimal thanhTien = _selectedGiaTien * soLuong;
            labelThanhTien.Text = $"Thành tiền: {thanhTien:N0} VND";
        }

        private void ButtonXacNhan_Click(object sender, EventArgs e)
        {
            // Validate
            if (comboBoxSanPham.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thiếu thông tin");
                return;
            }

            if (comboBoxMauSac.SelectedItem == null || comboBoxKichCo.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn màu sắc và kích cỡ.", "Thiếu thông tin");
                return;
            }

            if (numericUpDownSoLuong.Value <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Thiếu thông tin");
                return;
            }

            if (_selectedChiTietSanPhamId == null)
            {
                MessageBox.Show("Không tìm thấy chi tiết sản phẩm phù hợp.", "Lỗi");
                return;
            }

            // Lấy thông tin sản phẩm
            var item = (ComboBoxItem)comboBoxSanPham.SelectedItem;
            string displayText = item.Text;
            string[] parts = displayText.Split('(');
            string tenSanPham = parts[0].Trim();
            string maSanPham = parts.Length > 1 ? parts[1].Replace(")", "").Trim() : "";

            // Tạo item
            SelectedItem = new ChiTietHoaDonItem
            {
                SanPhamId = _selectedSanPhamId,
                ChiTietSanPhamId = _selectedChiTietSanPhamId,
                MaSanPham = maSanPham,
                TenSanPham = tenSanPham,
                MauSac = comboBoxMauSac.SelectedItem.ToString(),
                KichCo = comboBoxKichCo.SelectedItem.ToString(),
                GiaTien = _selectedGiaTien,
                SoLuong = (int)numericUpDownSoLuong.Value,
                ThanhTien = _selectedGiaTien * (int)numericUpDownSoLuong.Value
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ButtonHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

    // Class để lưu thông tin chi tiết hóa đơn (dùng chung với ThemHoaDon)
    public class ChiTietHoaDonItem
    {
        public int SanPhamId { get; set; }
        public int? ChiTietSanPhamId { get; set; }
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string MauSac { get; set; }
        public string KichCo { get; set; }
        public decimal GiaTien { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien { get; set; }
    }
}

