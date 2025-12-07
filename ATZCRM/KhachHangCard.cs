using System;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;

namespace ATZCRM
{
    public partial class KhachHangCard : UserControl
    {
        // SỰ KIỆN NÚT XEM CHI TIẾT: Dùng để mở Form chi tiết
        public event EventHandler<string> ViewDetailsClicked;

        // =======================================================
        // I. KHAI BÁO CÁC TRƯỜNG (FIELDS) MÀU VÀ TRẠNG THÁI
        // =======================================================

        private Color defaultBackColor = Color.White; // Màu nền mặc định

        // =======================================================
        // II. CONSTRUCTOR VÀ THIẾT LẬP BAN ĐẦU
        // =======================================================

        public KhachHangCard()
        {
            InitializeComponent();

            // Đặt màu nền ban đầu cho UserControl chính là Trắng
            this.BackColor = defaultBackColor;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Cursor = Cursors.Default; // Không đổi cursor khi hover

            // Đặt font Tên Khách hàng thành BOLD
            lbKhachHangName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Xử lý RadioButton như CheckBox (cho phép toggle)
            radioButtonChon.AutoCheck = false;
            radioButtonChon.Click += (s, e) => { radioButtonChon.Checked = !radioButtonChon.Checked; };

            // Lưu ý: Sự kiện btnXemChiTiet.Click đã được đăng ký trong Designer
        }


        // =======================================================
        // III. THUỘC TÍNH (PROPERTIES) CHÍNH
        // =======================================================

        // 1. Tên Khách hàng
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string KhachHangName
        {
            get { return lbKhachHangName.Text; }
            set { lbKhachHangName.Text = value; }
        }

        // 2. Mã Khách hàng (Dùng cho truy vấn Chi tiết)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MaKhachHang { get; set; }

        // 3. Thuộc tính để kiểm tra trạng thái chọn (checkbox/radio button)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public bool IsChecked
        {
            get { return radioButtonChon.Checked; }
            set { radioButtonChon.Checked = value; }
        }

        // 3. Trạng thái Khách hàng (Có logic đổi màu)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string KhachHangTrangThai
        {
            get { return lbTrangThai.Text; }
            set
            {
                lbTrangThai.Text = value;

                // Tùy chỉnh màu chữ dựa trên trạng thái
                switch (value)
                {
                    case "Tiềm năng":
                        lbTrangThai.ForeColor = Color.DarkOrange;
                        break;
                    case "Đã giao dịch":
                    case "Mới":
                        lbTrangThai.ForeColor = Color.ForestGreen;
                        break;
                    case "Ngừng giao dịch":
                        lbTrangThai.ForeColor = Color.Red;
                        break;
                    default:
                        lbTrangThai.ForeColor = Color.DimGray;
                        break;
                }
            }
        }

        // Xử lý sự kiện click nút "Xem chi tiết"
        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            // Kích hoạt sự kiện ViewDetailsClicked (dùng cho logic mở Form chi tiết)
            ViewDetailsClicked?.Invoke(this, this.MaKhachHang);
        }
    }
}