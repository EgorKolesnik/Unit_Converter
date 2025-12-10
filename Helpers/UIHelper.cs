using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Unit_Converter
{
    public class UIHelper
    {
        public static void ApplyRoundedCorners(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0) return;
            using (var path = GetRoundedRectangle(control.ClientRectangle, radius))
            {
                control.Region = new Region(path);
            }
        }

        private static GraphicsPath GetRoundedRectangle(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void SetupHoverEffects(Button button, bool isDarkTheme, Color normalColor, Color hoverColor, int normalSize = 0, int hoverSize = 0)
        {
            button.MouseEnter += (sender, e) =>
            {
                button.BackColor = hoverColor;
                if (hoverSize > 0)
                    button.Font = new Font(button.Font.FontFamily, hoverSize);
            };

            button.MouseLeave += (sender, e) =>
            {
                button.BackColor = normalColor;
                if (normalSize > 0)
                    button.Font = new Font(button.Font.FontFamily, normalSize);
            };
        }

        public static void SetupIconHoverEffect(PictureBox icon)
        {
            icon.MouseEnter += (sender, e) =>
            {
                icon.Size = new Size(55, 55);
                icon.Location = new Point(icon.Location.X - 2, icon.Location.Y - 2);
            };

            icon.MouseLeave += (sender, e) =>
            {
                icon.Size = new Size(50, 50);
                icon.Location = new Point(icon.Location.X + 2, icon.Location.Y + 2);
            };
        }
    }
}
