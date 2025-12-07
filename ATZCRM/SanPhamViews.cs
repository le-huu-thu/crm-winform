using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ATZCRM
{
    public partial class SanPhamViews : Form
    {
        public SanPhamViews()
        {
            InitializeComponent();

            // Đăng ký sự kiện tìm kiếm
            buttonTimKiem.Click += ButtonTimKiem_Click;
            textBoxTimKiem.KeyDown += TextBoxTimKiem_KeyDown;
            buttonTaoMoi.Click += ButtonTaoMoi_Click;
            buttonXoa.Click += ButtonXoa_Click;

            // Đăng ký sự kiện Resize để điều chỉnh kích thước card
            this.Resize += SanPhamViews_Resize;
            flpSanPhamList.SizeChanged += SanPhamViews_Resize;

            // Đảm bảo kết nối CSDL mở trước khi tải dữ liệu
            if (ConnectDatabase.OpenConnection())
            {
                LoadSanPhamData();
            }
        }

        private void SanPhamViews_Resize(object sender, EventArgs e)
        {
            UpdateCardWidths();
        }

        private void UpdateCardWidths()
        {
            if (flpSanPhamList.Controls.Count == 0) return;

            int containerWidth = flpSanPhamList.ClientSize.Width;
            int margin = 20; // Tổng margin trái phải của card (10 + 10)
            int minCardWidth = 300; // Chiều rộng tối thiểu của card
            int scrollBarWidth = SystemInformation.VerticalScrollBarWidth + 5;

            // Tính toán số cột có thể hiển thị
            // Trừ đi scrollbar width và padding của container
            int availableWidth = containerWidth - scrollBarWidth - flpSanPhamList.Padding.Left - flpSanPhamList.Padding.Right;
            
            if (availableWidth <= 0) return;

            int columns = Math.Max(1, availableWidth / (minCardWidth + margin));
            
            // Tính toán chiều rộng mới cho mỗi card
            // (AvailableWidth - (TotalMargins)) / Columns
            int newWidth = (availableWidth - (columns * margin)) / columns;

            // Áp dụng chiều rộng mới
            flpSanPhamList.SuspendLayout();
            foreach (Control control in flpSanPhamList.Controls)
            {
                if (control is SanPhamCard card)
                {
                    card.Width = newWidth;
                }
            }
            flpSanPhamList.ResumeLayout();
        }

        // Xử lý sự kiện tìm kiếm
        private void ButtonTimKiem_Click(object sender, EventArgs e)
        {
            TimKiemSanPham();
        }

        private void ButtonTaoMoi_Click(object sender, EventArgs e)
        {
            using (ThemSanPham formThem = new ThemSanPham())
            {
                if (formThem.ShowDialog() == DialogResult.OK)
                {
                    LoadSanPhamData();
                }
            }
        }

        private void ButtonXoa_Click(object sender, EventArgs e)
        {
            // Danh sách các mã sản phẩm được chọn
            List<string> selectedMaSanPhams = new List<string>();

            // Duyệt qua tất cả các Card trong FlowLayoutPanel
            foreach (Control control in flpSanPhamList.Controls)
            {
                if (control is SanPhamCard card && card.IsChecked)
                {
                    if (!string.IsNullOrEmpty(card.MaSanPham))
                    {
                        selectedMaSanPhams.Add(card.MaSanPham);
                    }
                }
            }

            // Kiểm tra xem có sản phẩm nào được chọn không
            if (selectedMaSanPhams.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một sản phẩm để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Xác nhận xóa
            string message = $"Bạn có chắc chắn muốn xóa {selectedMaSanPhams.Count} sản phẩm đã chọn?\nHành động này sẽ xóa cả chi tiết sản phẩm liên quan.";
            if (MessageBox.Show(message, "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (ConnectDatabase.OpenConnection())
                {
                    MySqlTransaction transaction = null;
                    try
                    {
                        transaction = ConnectDatabase.Connection.BeginTransaction();

                        foreach (string maSP in selectedMaSanPhams)
                        {
                            // Soft delete: Đánh dấu is_deleted = 1 thay vì xóa vĩnh viễn
                            string query = "UPDATE san_pham SET is_deleted = 1, ngay_cap_nhat = NOW() WHERE ma_san_pham = @MaSP";
                            using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@MaSP", maSP);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Đã xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Tải lại dữ liệu
                        LoadSanPhamData();
                    }
                    catch (Exception ex)
                    {
                        if (transaction != null) transaction.Rollback();
                        MessageBox.Show("Lỗi khi xóa sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void TextBoxTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TimKiemSanPham();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void TimKiemSanPham()
        {
            string tuKhoa = textBoxTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadSanPhamData(); // Nếu không nhập gì thì load lại toàn bộ
                return;
            }

            // Kiểm tra trạng thái kết nối
            if (ConnectDatabase.Connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Kết nối CSDL chưa mở. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            // Truy vấn tìm kiếm sản phẩm (chỉ lấy các bản ghi chưa bị xóa)
            string query = @"
                SELECT 
                    p.id, 
                    p.ma_san_pham, 
                    p.ten_san_pham, 
                    COALESCE(p.image_url, '') AS image_url, 
                    MIN(ctsp.gia_tien) AS GiaThapNhat      
                FROM 
                    san_pham p 
                LEFT JOIN 
                    chi_tiet_san_pham ctsp ON p.id = ctsp.san_pham_id
                WHERE 
                    (p.ten_san_pham LIKE @TuKhoa OR p.ma_san_pham LIKE @TuKhoa)
                    AND p.is_deleted = 0
                GROUP BY
                    p.id, p.ma_san_pham, p.ten_san_pham, p.image_url
                ORDER BY 
                    p.ngay_tao DESC, p.id DESC";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Xóa các Card cũ
                    flpSanPhamList.Controls.Clear();

                    // Tạo các Card mới
                    CreateCardsFromDataTable(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm sản phẩm: " + ex.Message, "Lỗi truy vấn");
            }
        }

        private void LoadSanPhamData()
        {
            // Kiểm tra trạng thái kết nối
            if (ConnectDatabase.Connection.State != ConnectionState.Open)
            {
                MessageBox.Show("Kết nối CSDL chưa mở. Vui lòng kiểm tra lại.", "Lỗi CSDL");
                return;
            }

            // Truy vấn lấy thông tin TẤT CẢ sản phẩm và giá thấp nhất (nếu có)
            // Sử dụng LEFT JOIN để lấy cả sản phẩm chưa có chi tiết
            // Chỉ lấy các bản ghi chưa bị xóa
            string query = @"
                SELECT 
                    p.id, 
                    p.ma_san_pham, 
                    p.ten_san_pham, 
                    COALESCE(p.image_url, '') AS image_url, 
                    MIN(ctsp.gia_tien) AS GiaThapNhat      
                FROM 
                    san_pham p 
                LEFT JOIN 
                    chi_tiet_san_pham ctsp ON p.id = ctsp.san_pham_id
                WHERE 
                    p.is_deleted = 0
                GROUP BY
                    p.id, p.ma_san_pham, p.ten_san_pham, p.image_url
                ORDER BY 
                    p.ngay_tao DESC, p.id DESC";

            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, ConnectDatabase.Connection))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Xóa các Card cũ
                    flpSanPhamList.Controls.Clear();

                    // Tạo các Card mới
                    CreateCardsFromDataTable(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu sản phẩm: " + ex.Message, "Lỗi truy vấn");
            }
        }

        private void CreateCardsFromDataTable(DataTable dt)
        {
            // Kiểm tra nếu có dữ liệu
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có sản phẩm nào trong hệ thống.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                SanPhamCard card = new SanPhamCard();

                // Gán dữ liệu cho Card
                card.MaSanPham = row["ma_san_pham"] != DBNull.Value ? row["ma_san_pham"].ToString() : "";
                card.MaSanPhamDisplay = card.MaSanPham;
                card.TenSanPham = row["ten_san_pham"] != DBNull.Value ? row["ten_san_pham"].ToString() : "Chưa có tên";

                // Xử lý giá tiền (có thể NULL nếu sản phẩm chưa có chi tiết)
                decimal price = 0;
                if (row["GiaThapNhat"] != DBNull.Value)
                {
                    price = Convert.ToDecimal(row["GiaThapNhat"]);
                }
                card.GiaTien = price > 0 ? string.Format("{0:N0} VND", price) : "Chưa có giá";

                // Xử lý đường dẫn ảnh
                card.ImageUrl = row["image_url"] != DBNull.Value ? row["image_url"].ToString() : "";
                card.LoadImage();

                // Đăng ký sự kiện
                card.ViewDetailsClicked += SanPhamCard_ViewDetailsClicked;

                // Thêm Margin để các card không dính vào nhau
                card.Margin = new Padding(10);

                // Thêm Card vào container
                flpSanPhamList.Controls.Add(card);
            }
            
            // Cập nhật lại kích thước sau khi load xong
            UpdateCardWidths();
        }

        // XỬ LÝ SỰ KIỆN CLICK NÚT "XEM CHI TIẾT" (Mở Form Chi Tiết)
        private void SanPhamCard_ViewDetailsClicked(object sender, string maSanPham)
        {
            // MỞ FORM CHI TIẾT SẢN PHẨM
            using (SanPhamChiTiet detailForm = new SanPhamChiTiet(maSanPham))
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
            LoadSanPhamData();
        }
    }
}
