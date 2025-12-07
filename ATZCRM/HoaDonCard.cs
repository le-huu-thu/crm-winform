using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace ATZCRM
{
    public partial class HoaDonCard : UserControl
    {
        // SỰ KIỆN NÚT XEM CHI TIẾT: Dùng để mở Form chi tiết
        public event EventHandler<string> ViewDetailsClicked;

        // Thuộc tính để lưu trữ Mã Hóa đơn (Không hiển thị, chỉ dùng cho logic)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string MaHoaDon { get; set; }

        // Thuộc tính để kiểm tra trạng thái chọn (checkbox/radio button)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsChecked
        {
            get { return radioButtonChon.Checked; }
            set { radioButtonChon.Checked = value; }
        }

        public HoaDonCard()
        {
            InitializeComponent();

            // Đặt border style
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Cursor = Cursors.Default; // Không đổi cursor khi hover

            // Xử lý RadioButton như CheckBox (cho phép toggle)
            radioButtonChon.AutoCheck = false;
            radioButtonChon.Click += (s, e) => { radioButtonChon.Checked = !radioButtonChon.Checked; };

            // Lưu ý: Sự kiện btnXemChiTiet.Click đã được đăng ký trong Designer
        }

        // Các thuộc tính đã có
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string TenHoaDon
        {
            get { return labelTenHoaDon.Text; }
            set { labelTenHoaDon.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string TongTien
        {
            get { return labelTongTien.Text.Replace("Tổng tiền: ", ""); }
            set { labelTongTien.Text = "Tổng tiền: " + value; }
        }

        // Thuộc tính để hiển thị Trạng thái
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string TrangThai
        {
            get { return labelTrangThai.Text; }
            set
            {
                labelTrangThai.Text = value;
                // Đổi màu theo trạng thái
                switch (value)
                {
                    case "Đã thanh toán":
                    case "Hoàn thành":
                        labelTrangThai.ForeColor = System.Drawing.Color.ForestGreen;
                        break;
                    case "Chờ thanh toán":
                    case "Đang xử lý":
                        labelTrangThai.ForeColor = System.Drawing.Color.DarkOrange;
                        break;
                    case "Đã hủy":
                        labelTrangThai.ForeColor = System.Drawing.Color.Red;
                        break;
                    default:
                        labelTrangThai.ForeColor = System.Drawing.Color.DimGray;
                        break;
                }
            }
        }

        // Xử lý sự kiện click nút "Xem chi tiết"
        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            // Kích hoạt sự kiện ViewDetailsClicked (dùng cho logic mở Form chi tiết)
            ViewDetailsClicked?.Invoke(this, this.MaHoaDon);
        }
    }
}

