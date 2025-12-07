using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ATZCRM
{
    public partial class SanPhamCard : UserControl
    {
        // SỰ KIỆN NÚT XEM CHI TIẾT: Dùng để mở Form chi tiết
        public event EventHandler<string> ViewDetailsClicked;


        // Thuộc tính để lưu trữ Mã Sản phẩm (Không hiển thị, chỉ dùng cho logic)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string MaSanPham { get; set; }

        // Thuộc tính để lưu trữ Đường dẫn ảnh (Không hiển thị, chỉ dùng cho logic)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string ImageUrl { get; set; }


        // Thuộc tính để kiểm tra trạng thái chọn (checkbox/radio button)
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public bool IsChecked
        {
            get { return radioButtonChon.Checked; }
            set { radioButtonChon.Checked = value; }
        }

        public SanPhamCard()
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
        public string TenSanPham
        {
            get { return labelTenSanPham.Text; }
            set { labelTenSanPham.Text = value; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string GiaTien
        {
            get { return labelGiaTien.Text.Replace("Giá: ", ""); }
            set { labelGiaTien.Text = "Giá: " + value; }
        }

        // Thuộc tính để hiển thị Mã sản phẩm
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string MaSanPhamDisplay
        {
            get { return labelMaSanPham.Text.Replace("Mã: ", ""); }
            set { labelMaSanPham.Text = string.IsNullOrEmpty(value) ? "" : "Mã: " + value; }
        }

        // Hàm tải ảnh từ đường dẫn ImageUrl vào PictureBox
        public void LoadImage()
        {
            if (!string.IsNullOrEmpty(this.ImageUrl))
            {
                // Giả định ảnh được lưu trong thư mục "Images" của project
                string imagePath = Path.Combine(Application.StartupPath, this.ImageUrl);

                try
                {
                    if (File.Exists(imagePath))
                    {
                        // Sửa lỗi: Nếu file ảnh đang được sử dụng bởi process khác (Image.FromFile giữ lock file)
                        // Nên dùng cách này để tạo bản sao trong bộ nhớ
                        using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                        {
                            pictureBoxSanPham.Image = Image.FromStream(stream);
                        }
                        pictureBoxSanPham.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                    else
                    {
                        // Đặt ảnh placeholder nếu không tìm thấy file
                        pictureBoxSanPham.Image = null;
                    }
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi nếu file ảnh không hợp lệ
                    MessageBox.Show("Lỗi tải ảnh sản phẩm: " + ex.Message);
                }
            }
        }


        // Xử lý sự kiện click nút "Xem chi tiết"
        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            // Kích hoạt sự kiện ViewDetailsClicked (dùng cho logic mở Form chi tiết)
            ViewDetailsClicked?.Invoke(this, this.MaSanPham);
        }
    }
}