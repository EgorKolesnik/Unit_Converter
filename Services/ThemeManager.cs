using System.Drawing;
using System.Windows.Forms;

namespace Unit_Converter
{
    public class ThemeManager
    {
        public static void ApplyTheme(Form form, bool isDarkTheme, Panel headerPanel, Panel footerPanel,
            GroupBox conversionGroupBox, Panel historyPanel, TextBox valueTextBox, Button convertButton,
            Button swapButton, Button copyButton, Button historyToggle, Label historyLabel,
            Button clearHistoryButton)
        {
            if (isDarkTheme)
            {
                form.BackColor = Color.FromArgb(45, 45, 48);
                form.ForeColor = Color.White;
                headerPanel.BackColor = Color.FromArgb(30, 30, 32);
                footerPanel.BackColor = Color.FromArgb(30, 30, 32);
                conversionGroupBox.BackColor = Color.FromArgb(60, 60, 64);
                conversionGroupBox.ForeColor = Color.White;
                historyPanel.BackColor = Color.FromArgb(50, 50, 52);
                valueTextBox.BackColor = Color.FromArgb(70, 70, 74);
                valueTextBox.ForeColor = Color.White;
                convertButton.BackColor = Color.FromArgb(0, 122, 204);
                swapButton.BackColor = Color.FromArgb(70, 70, 74);
                copyButton.BackColor = Color.FromArgb(70, 70, 74);
                historyToggle.BackColor = Color.Transparent;
                historyToggle.ForeColor = Color.White;
                historyLabel.ForeColor = Color.White;
                clearHistoryButton.BackColor = Color.FromArgb(70, 70, 74);
                clearHistoryButton.ForeColor = Color.White;
            }
            else
            {
                form.BackColor = Color.White;
                form.ForeColor = Color.Black;
                headerPanel.BackColor = Color.FromArgb(70, 130, 180);
                footerPanel.BackColor = Color.FromArgb(240, 240, 240);
                conversionGroupBox.BackColor = Color.White;
                conversionGroupBox.ForeColor = Color.Black;
                historyPanel.BackColor = Color.FromArgb(250, 250, 250);
                valueTextBox.BackColor = Color.White;
                valueTextBox.ForeColor = Color.Black;
                convertButton.BackColor = Color.FromArgb(70, 130, 180);
                swapButton.BackColor = Color.FromArgb(240, 240, 240);
                copyButton.BackColor = Color.FromArgb(240, 240, 240);
                historyToggle.BackColor = Color.Transparent;
                historyToggle.ForeColor = Color.Black;
                historyLabel.ForeColor = Color.Black;
                clearHistoryButton.BackColor = Color.FromArgb(240, 240, 240);
                clearHistoryButton.ForeColor = Color.Black;
            }
        }
    }
}
