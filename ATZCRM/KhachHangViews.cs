using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class KhachHangViews : Form
    {
        public KhachHangViews()
        {
            InitializeComponent();

            // Đăng ký sự kiện
            buttonTimKiem.Click += ButtonTimKiem_Click;
            textBoxTimKiem.KeyDown += TextBoxTimKiem_KeyDown;
            buttonTaoMoi.Click += ButtonTaoMoi_Click;
            buttonXoa.Click += ButtonXoa_Click;

            // Đăng ký sự kiện Resize để điều chỉnh kích thước card
            this.Resize += KhachHangViews_Resize;
            flpKhachHangList.SizeChanged += KhachHangViews_Resize;

            // Đảm bảo kết nối CSDL mở trước khi tải dữ liệu
            if (ConnectDatabase.OpenConnection())
            {
                LoadKhachHangData();
            }
        }

        private void KhachHangViews_Resize(object sender, EventArgs e)
        {
            UpdateCardWidths();
        }

        private void UpdateCardWidths()
        {
            if (flpKhachHangList.Controls.Count == 0) return;

            int containerWidth = flpKhachHangList.ClientSize.Width;
            int margin = 20; // Tổng margin trái phải của card (10 + 10)
            int minCardWidth = 300; // Chiều rộng tối thiểu của card
            int scrollBarWidth = SystemInformation.VerticalScrollBarWidth + 5;

            // Tính toán số cột có thể hiển thị
            // Trừ đi scrollbar width và padding của container
            int availableWidth = containerWidth - scrollBarWidth - flpKhachHangList.Padding.Left - flpKhachHangList.Padding.Right;

            if (availableWidth <= 0) return;

            int columns = Math.Max(1, availableWidth / (minCardWidth + margin));

            // Tính toán chiều rộng mới cho mỗi card
            // (AvailableWidth - (TotalMargins)) / Columns
            int newWidth = (availableWidth - (columns * margin)) / columns;

            // Áp dụng chiều rộng mới
            flpKhachHangList.SuspendLayout();
            foreach (Control control in flpKhachHangList.Controls)
            {
                if (control is KhachHangCard card)
                {
                    card.Width = newWidth;
                }
            }
            flpKhachHangList.ResumeLayout();
        }

        // ========================================================
        // I. XỬ LÝ SỰ KIỆN TÌM KIẾM
        // ========================================================
        private void ButtonTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemKhachHang();
        }

        private void TextBoxTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TimKiemKhachHang();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // ========================================================
        // II. XỬ LÝ SỰ KIỆN TẠO MỚI VÀ XÓA
        // ========================================================
        private void ButtonTaoMoi_Click(object sender, EventArgs e)
        {
            // TODO: Thêm form ThemKhachHang khi có
            MessageBox.Show("Chức năng tạo mới khách hàng sẽ được thêm sau.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ButtonXoa_Click(object sender, EventArgs e)
        {
            // Danh sách các mã khách hàng được chọn
            List<string> selectedMaKhachHangs = new List<string>();

            // Duyệt qua tất cả các Card trong FlowLayoutPanel
            foreach (Control control in flpKhachHangList.Controls)
            {
                if (control is KhachHangCard card && card.IsChecked)
                {
                    if (!string.IsNullOrEmpty(card.MaKhachHang))
                    {
                        selectedMaKhachHangs.Add(card.MaKhachHang);
                    }
                }
            }

            // Kiểm tra xem có khách hàng nào được chọn không
            if (selectedMaKhachHangs.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một khách hàng để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Xác nhận xóa
            string message = $"Bạn có chắc chắn muốn xóa {selectedMaKhachHangs.Count} khách hàng đã chọn?\nHành động này không thể hoàn tác.";
            if (MessageBox.Show(message, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (ConnectDatabase.OpenConnection())
                {
                    MySqlTransaction transaction = null;
                    try
                    {
                        transaction = ConnectDatabase.Connection.BeginTransaction();

                        foreach (string maKH in selectedMaKhachHangs)
                        {
                            // Soft delete: Đánh dấu is_deleted = 1 thay vì xóa vĩnh viễn
                            string query = "UPDATE khach_hang SET is_deleted = 1, ngay_cap_nhat = NOW() WHERE ma_khach_hang = @MaKH";
                            using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MaKH", maKH);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Đã xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Tải lại dữ liệu
                        LoadKhachHangData();
                    }
                    catch (Exception ex)
                    {
                        if (transaction != null) transaction.Rollback();
                        MessageBox.Show("Lỗi khi xóa khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ========================================================
        // III. TÌM KIẾM KHÁCH HÀNG
        // ========================================================
        private void TimKiemKhachHang()
        {
            string tuKhoa = textBoxTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadKhachHangData(); // Nếu không nhập gì thì load lại toàn bộ
                return;
            }

            // Kiểm tra trạng thái kết nối
            if (ConnectDatabase.Connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Kết nối CSDL chưa mở. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            // Truy vấn tìm kiếm khách hàng (chỉ lấy các bản ghi chưa bị xóa)
            string query = "SELECT ma_khach_hang, ho_ten, trang_thai FROM khach_hang WHERE (ho_ten LIKE @TuKhoa OR ma_khach_hang LIKE @TuKhoa) AND is_deleted = 0 ORDER BY ngay_tao DESC";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Xóa các Card cũ
                    flpKhachHangList.Controls.Clear();

                    // Tạo các Card mới
                    CreateCardsFromDataTable(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm khách hàng: " + ex.Message, "Lỗi truy vấn");
            }
        }

        // ========================================================
        // IV. TẢI DỮ LIỆU KHÁCH HÀNG
        // ========================================================
        private void LoadKhachHangData()
        {
            // Kiểm tra trạng thái kết nối
            if (ConnectDatabase.Connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Kết nối CSDL chưa mở. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            // Truy vấn lấy thông tin TẤT CẢ khách hàng (chỉ lấy các bản ghi chưa bị xóa)
            string query = "SELECT ma_khach_hang, ho_ten, trang_thai FROM khach_hang WHERE is_deleted = 0 ORDER BY ngay_tao DESC";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Xóa các Card cũ
                    flpKhachHangList.Controls.Clear();

                    // Tạo các Card mới
                    CreateCardsFromDataTable(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu khách hàng: " + ex.Message, "Lỗi truy vấn");
            }
        }

        // ========================================================
        // V. TẠO CARDS TỪ DATATABLE
        // ========================================================
        private void CreateCardsFromDataTable(DataTable dt)
        {
            // Kiểm tra nếu có dữ liệu
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có khách hàng nào trong hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                KhachHangCard card = new KhachHangCard();

                // Gán dữ liệu cho Card
                card.MaKhachHang = row["ma_khach_hang"] != DBNull.Value ? row["ma_khach_hang"].ToString() : "";
                card.KhachHangName = row["ho_ten"] != DBNull.Value ? row["ho_ten"].ToString() : "Chưa có tên";
                card.KhachHangTrangThai = row["trang_thai"] != DBNull.Value ? row["trang_thai"].ToString() : "";

                // Đăng ký sự kiện
                card.ViewDetailsClicked += KhachHangCard_ViewDetailsClicked;

                // Thêm Margin để các card không dính vào nhau
                card.Margin = new Padding(10);

                // Thêm Card vào container
                flpKhachHangList.Controls.Add(card);
            }

            // Cập nhật lại kích thước sau khi load xong
            UpdateCardWidths();
        }

        // ========================================================
        // VI. XỬ LÝ SỰ KIỆN CLICK NÚT "XEM CHI TIẾT" (Mở Form Chi Tiết)
        // ========================================================
        private void KhachHangCard_ViewDetailsClicked(object sender, string maKhachHang)
        {
            // MỞ FORM CHI TIẾT KHÁCH HÀNG
            using (KhachHangChiTiet detailForm = new KhachHangChiTiet(maKhachHang))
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
            LoadKhachHangData();
        }
    }
}