namespace ATZCRM
{
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class RoundedButton : Button
    {
        private int _borderRadius = 15; // M?c ??nh là 15

        public int BorderRadius
        {
            get { return _borderRadius; }
            set
            {
                _borderRadius = value;
                this.Invalidate(); // V? l?i nút khi thay ??i BorderRadius
            }
        }

        public RoundedButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Text = this.Text; // Kích ho?t s? ki?n TextChanged n?u có
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics graphics = pevent.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rect = new RectangleF(0, 0, this.Width, this.Height);
            GraphicsPath path = Get,RoundedRect(rect, _borderRadius);

            // V? n?n nút
            graphics.FillPath(new SolidBrush(this.BackColor), path);

            // V? vi?n (n?u mu?n, hi?n t?i BorderSize = 0 nên s? không có vi?n)
            // if (this.FlatAppearance.BorderSize > 0)
            // {
            //     graphics.DrawPath(new Pen(this.FlatAppearance.BorderColor, this.FlatAppearance.BorderSize), path);
            // }

            // V? v?n b?n c?a nút
            TextRenderer.DrawText(graphics, this.Text, this.Font, rect.ToRectangle(), this.ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // Helper method to create a rounded rectangle path
        public static GraphicsPath GetRoundedRect(RectangleF baseRect, int radius)
        {
            GraphicsPath gp = new GraphicsPath();
            if (radius <= 0)
            {
                gp.AddRectangle(baseRect);
                return gp;
            }

            // Make sure the radius doesn't exceed the shortest side's half
            float r = (radius * 2 > baseRect.Width) ? baseRect.Width / 2 : radius;
            r = (r * 2 > baseRect.Height) ? baseRect.Height / 2 : r;

            gp.AddArc(baseRect.X, baseRect.Y, r * 2, r * 2, 180, 90); // Top-left corner
            gp.AddArc(baseRect.X + baseRect.Width - r * 2, baseRect.Y, r * 2, r * 2, 270, 90); // Top-right corner
            gp.AddArc(baseRect.X + baseRect.Width - r * 2, baseRect.Y + baseRect.Height - r * 2, r * 2, r * 2, 0, 90); // Bottom-right corner
            gp.AddArc(baseRect.X, baseRect.Y + baseRect.Height - r * 2, r * 2, r * 2, 90, 90); // Bottom-left corner
            gp.CloseFigure();
            return gp;
        }

        // ??m b?o nút ???c v? l?i khi kích th??c thay ??i
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
    }
}