using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class HoaDonViews : Form
    {
        public HoaDonViews()
        {
            InitializeComponent();

            // Đăng ký sự kiện tìm kiếm
            buttonTimKiem.Click += ButtonTimKiem_Click;
            textBoxTimKiem.KeyDown += TextBoxTimKiem_KeyDown;
            buttonTaoMoi.Click += ButtonTaoMoi_Click;
            buttonXoa.Click += ButtonXoa_Click;

            // Đăng ký sự kiện Resize để điều chỉnh kích thước card
            this.Resize += HoaDonViews_Resize;
            flpHoaDonList.SizeChanged += HoaDonViews_Resize;

            // Đảm bảo kết nối CSDL mở trước khi tải dữ liệu
            if (ConnectDatabase.OpenConnection())
            {
                LoadHoaDonData();
            }
        }

        private void HoaDonViews_Resize(object sender, EventArgs e)
        {
            UpdateCardWidths();
        }

        private void UpdateCardWidths()
        {
            if (flpHoaDonList.Controls.Count == 0) return;

            int containerWidth = flpHoaDonList.ClientSize.Width;
            int margin = 20; // Tổng margin trái phải của card
            int minCardWidth = 300; // Chiều rộng tối thiểu của card
            int scrollBarWidth = SystemInformation.VerticalScrollBarWidth + 5;

            // Tính toán số cột có thể hiển thị
            int availableWidth = containerWidth - scrollBarWidth - flpHoaDonList.Padding.Left - flpHoaDonList.Padding.Right;
            
            if (availableWidth <= 0) return;

            int columns = Math.Max(1, availableWidth / (minCardWidth + margin));
            
            // Tính toán chiều rộng mới cho mỗi card
            int newWidth = (availableWidth - (columns * margin)) / columns;

            // Áp dụng chiều rộng mới
            flpHoaDonList.SuspendLayout();
            foreach (Control control in flpHoaDonList.Controls)
            {
                if (control is HoaDonCard card)
                {
                    card.Width = newWidth;
                }
            }
            flpHoaDonList.ResumeLayout();
        }

        // Xử lý sự kiện tìm kiếm
        private void ButtonTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemHoaDon();
        }

        private void ButtonTaoMoi_Click(object sender, EventArgs e)
        {
            using (ThemHoaDon formThem = new ThemHoaDon())
            {
                if (formThem.ShowDialog() == DialogResult.OK)
                {
                    LoadHoaDonData();
                }
            }
        }

        private void ButtonXoa_Click(object sender, EventArgs e)
        {
            // Danh sách các mã hóa đơn được chọn
            List<string> selectedMaHoaDons = new List<string>();

            // Duyệt qua tất cả các Card trong FlowLayoutPanel
            foreach (Control control in flpHoaDonList.Controls)
            {
                if (control is HoaDonCard card && card.IsChecked)
                {
                    if (!string.IsNullOrEmpty(card.MaHoaDon))
                    {
                        selectedMaHoaDons.Add(card.MaHoaDon);
                    }
                }
            }

            // Kiểm tra xem có hóa đơn nào được chọn không
            if (selectedMaHoaDons.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một hóa đơn để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Xác nhận xóa
            string message = $"Bạn có chắc chắn muốn xóa {selectedMaHoaDons.Count} hóa đơn đã chọn?\nHành động này sẽ xóa cả chi tiết hóa đơn liên quan.";
            if (MessageBox.Show(message, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (ConnectDatabase.OpenConnection())
                {
                    MySqlTransaction transaction = null;
                    try
                    {
                        transaction = ConnectDatabase.Connection.BeginTransaction();

                        foreach (string maHD in selectedMaHoaDons)
                        {
                            // Soft delete: Đánh dấu is_deleted = 1 thay vì xóa vĩnh viễn
                            string query = "UPDATE hoa_don SET is_deleted = 1, ngay_cap_nhat = NOW() WHERE ma_hoa_don = @MaHD";
                            using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MaHD", maHD);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Đã xóa hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Tải lại dữ liệu
                        LoadHoaDonData();
                    }
                    catch (Exception ex)
                    {
                        if (transaction != null) transaction.Rollback();
                        MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void TextBoxTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TimKiemHoaDon();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void TimKiemHoaDon()
        {
            string tuKhoa = textBoxTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadHoaDonData(); // Nếu không nhập gì thì load lại toàn bộ
                return;
            }

            // Kiểm tra trạng thái kết nối
            if (ConnectDatabase.Connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Kết nối CSDL chưa mở. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            // Truy vấn tìm kiếm hóa đơn (join với khach_hang để lấy tên khách hàng)
            string query = @"
                SELECT 
                    hd.id,
                    hd.ma_hoa_don,
                    hd.trang_thai,
                    hd.tong_tien,
                    COALESCE(kh.ho_ten, 'Khách lẻ') AS ten_khach_hang
                FROM 
                    hoa_don hd
                LEFT JOIN 
                    khach_hang kh ON hd.khach_hang_id = kh.id
                WHERE 
                    (hd.ma_hoa_don LIKE @TuKhoa 
                    OR kh.ho_ten LIKE @TuKhoa)
                    AND hd.is_deleted = 0
                ORDER BY 
                    hd.ngay_tao DESC, hd.id DESC";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Xóa các Card cũ
                    flpHoaDonList.Controls.Clear();

                    // Tạo các Card mới
                    CreateCardsFromDataTable(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm hóa đơn: " + ex.Message, "Lỗi truy vấn");
            }
        }

        private void LoadHoaDonData()
        {
            // Kiểm tra trạng thái kết nối
            if (ConnectDatabase.Connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Kết nối CSDL chưa mở. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            // Truy vấn lấy thông tin TẤT CẢ hóa đơn (chỉ lấy các bản ghi chưa bị xóa)
            // Join với khach_hang để lấy tên khách hàng
            string query = @"
                SELECT 
                    hd.id,
                    hd.ma_hoa_don,
                    hd.trang_thai,
                    hd.tong_tien,
                    COALESCE(kh.ho_ten, 'Khách lẻ') AS ten_khach_hang
                FROM 
                    hoa_don hd
                LEFT JOIN 
                    khach_hang kh ON hd.khach_hang_id = kh.id
                WHERE 
                    hd.is_deleted = 0
                ORDER BY 
                    hd.ngay_tao DESC, hd.id DESC";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Xóa các Card cũ
                    flpHoaDonList.Controls.Clear();

                    // Tạo các Card mới
                    CreateCardsFromDataTable(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu hóa đơn: " + ex.Message, "Lỗi truy vấn");
            }
        }

        private void CreateCardsFromDataTable(DataTable dt)
        {
            // Kiểm tra nếu có dữ liệu
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có hóa đơn nào trong hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                HoaDonCard card = new HoaDonCard();

                // Gán dữ liệu cho Card
                card.MaHoaDon = row["ma_hoa_don"] != DBNull.Value ? row["ma_hoa_don"].ToString() : "";
                card.TenHoaDon = row["ma_hoa_don"] != DBNull.Value ? row["ma_hoa_don"].ToString() : "Chưa có mã";
                card.TrangThai = row["trang_thai"] != DBNull.Value ? row["trang_thai"].ToString() : "";

                // Xử lý tổng tiền
                decimal tongTien = 0;
                if (row["tong_tien"] != DBNull.Value)
                {
                    tongTien = Convert.ToDecimal(row["tong_tien"]);
                }
                card.TongTien = tongTien > 0 ? string.Format("{0:N0} VND", tongTien) : "0 VND";

                // Đăng ký sự kiện
                card.ViewDetailsClicked += HoaDonCard_ViewDetailsClicked;

                // Thêm Margin để các card không dính vào nhau
                card.Margin = new Padding(10);

                // Thêm Card vào container
                flpHoaDonList.Controls.Add(card);
            }

            // Cập nhật lại kích thước sau khi load xong
            UpdateCardWidths();
        }

        // XỬ LÝ SỰ KIỆN CLICK NÚT "XEM CHI TIẾT" (Mở Form Chi Tiết)
        private void HoaDonCard_ViewDetailsClicked(object sender, string maHoaDon)
        {
            // MỞ FORM CHI TIẾT HÓA ĐƠN
            using (HoaDonChiTiet detailForm = new HoaDonChiTiet(maHoaDon))
            {
                // Đăng ký event để reload dữ liệu khi có thay đổi
                detailForm.DataChanged += DetailForm_DataChanged;
                detailForm.ShowDialog();
            }
        }

        // Xử lý khi có thay đổi dữ liệu từ form chi tiết
        private void DetailForm_DataChanged(object sender, EventArgs e)
        {
            // Reload dữ liệu
            LoadHoaDonData();
        }
    }
}
