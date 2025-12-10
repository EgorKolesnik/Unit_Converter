using System;
using System.Drawing;
using System.Windows.Forms;

namespace Unit_Converter
{
    public class AnimationHelper
    {
        public static void AnimateSwapButton(Button swapButton)
        {
            var timer = new Timer();
            timer.Interval = 50;
            int angle = 0;
            timer.Tick += (s, e) =>
            {
                angle += 45;
                if (angle >= 360)
                {
                    timer.Stop();
                    timer.Dispose();
                    swapButton.Text = "↔️";
                }
                else
                {
                    swapButton.Text = GetRotatedArrow(angle);
                }
            };
            timer.Start();
        }

        private static string GetRotatedArrow(int angle)
        {
            switch (angle % 360)
            {
                case 45: return "↗️";
                case 90: return "➡️";
                case 135: return "↘️";
                case 180: return "⬇️";
                case 225: return "↙️";
                case 270: return "⬅️";
                case 315: return "↖️";
                default: return "↔️";
            }
        }

        public static void AnimateResultLabel(Label resultLabel)
        {
            var originalSize = resultLabel.Font.Size;
            var timer = new Timer();
            timer.Interval = 100;
            int step = 0;
            timer.Tick += (s, e) =>
            {
                step++;
                if (step <= 3)
                {
                    resultLabel.Font = new Font(resultLabel.Font.FontFamily, originalSize + 1, FontStyle.Bold);
                }
                else if (step <= 6)
                {
                    resultLabel.Font = new Font(resultLabel.Font.FontFamily, originalSize, FontStyle.Bold);
                }
                else
                {
                    timer.Stop();
                    timer.Dispose();
                }
            };
            timer.Start();
        }

        public static void AnimateCopyButton(Button copyButton, bool isDarkTheme)
        {
            var originalText = copyButton.Text;
            copyButton.Text = " ✓ Скопировано!";
            copyButton.BackColor = Color.LightGreen;

            var timer = new Timer();
            timer.Interval = 1500;
            timer.Tick += (s, e) =>
            {
                copyButton.Text = originalText;
                copyButton.BackColor = isDarkTheme ? Color.FromArgb(70, 70, 74) : Color.FromArgb(240, 240, 240);
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }
    }
}
