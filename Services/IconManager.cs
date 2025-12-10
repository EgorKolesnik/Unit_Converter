using System.Drawing;
using System.Drawing.Drawing2D;

namespace Unit_Converter
{
    public class IconManager
    {
        public static Image CreateIcon(string iconName)
        {
            Bitmap bitmap = new Bitmap(50, 50);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                Pen pen = new Pen(Color.FromArgb(70, 130, 180), 3);
                Brush brush = new SolidBrush(Color.FromArgb(70, 130, 180));
                Brush accentBrush = new SolidBrush(Color.FromArgb(100, 160, 210));

                switch (iconName)
                {
                    case "convert":
                        g.FillEllipse(brush, 10, 10, 30, 30);
                        using (Font font = new Font("Segoe UI", 16, FontStyle.Bold))
                        {
                            g.DrawString("↔", font, Brushes.White, 14, 12);
                        }
                        break;

                    case "length":
                        g.FillRectangle(brush, 8, 20, 34, 10);
                        for (int i = 0; i < 7; i++)
                        {
                            int x = 10 + i * 5;
                            int h = (i % 2 == 0) ? 6 : 4;
                            g.DrawLine(new Pen(Color.White, 2), x, 20, x, 20 + h);
                        }
                        g.FillRectangle(accentBrush, 8, 18, 2, 14);
                        g.FillRectangle(accentBrush, 40, 18, 2, 14);
                        break;

                    case "weight":
                        g.FillEllipse(brush, 15, 12, 20, 20);
                        g.FillRectangle(brush, 22, 8, 6, 8);
                        g.FillEllipse(accentBrush, 20, 5, 10, 6);
                        g.FillRectangle(accentBrush, 18, 32, 14, 4);
                        g.FillEllipse(new SolidBrush(Color.FromArgb(100, 255, 255, 255)), 20, 16, 6, 6);
                        break;

                    case "currency":
                        g.FillEllipse(brush, 10, 10, 30, 30);
                        g.DrawEllipse(new Pen(Color.FromArgb(100, 160, 210), 2), 12, 12, 26, 26);
                        using (Font font = new Font("Segoe UI", 18, FontStyle.Bold))
                        {
                            string text = "$";
                            SizeF textSize = g.MeasureString(text, font);
                            float x = (50 - textSize.Width) / 2;
                            float y = (50 - textSize.Height) / 2;
                            g.DrawString(text, font, Brushes.White, x, y);
                        }
                        g.FillEllipse(new SolidBrush(Color.FromArgb(80, 255, 255, 255)), 16, 16, 8, 8);
                        break;

                    case "temperature":
                        g.FillEllipse(brush, 18, 30, 14, 14);
                        g.FillRectangle(brush, 22, 10, 6, 24);
                        g.DrawRectangle(new Pen(Color.White, 2), 22, 10, 6, 20);
                        g.FillEllipse(Brushes.Red, 20, 32, 10, 10);
                        g.FillRectangle(Brushes.Red, 24, 20, 2, 16);
                        for (int i = 0; i < 4; i++)
                        {
                            g.DrawLine(new Pen(Color.White, 1), 30, 14 + i * 4, 32, 14 + i * 4);
                        }
                        break;
                }

                pen.Dispose();
                brush.Dispose();
                accentBrush.Dispose();
            }
            return bitmap;
        }

        public static Image CreateSmallIcon(string iconType)
        {
            Bitmap bitmap = new Bitmap(24, 24);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                Brush brush = Brushes.SteelBlue;

                switch (iconType)
                {
                    case "theme":
                        g.FillRectangle(brush, 4, 4, 16, 16);
                        g.FillRectangle(Brushes.White, 8, 8, 8, 8);
                        break;

                    case "font":
                        g.DrawString("Aa", new Font("Arial", 10, FontStyle.Bold), brush, 4, 4);
                        break;

                    case "size":
                        g.DrawString("12", new Font("Arial", 10, FontStyle.Bold), brush, 4, 4);
                        break;
                }
            }
            return bitmap;
        }
    }
}
