using System;
using System.Drawing;
using System.Windows.Forms;

namespace Unit_Converter
{
    public partial class SettingsForm : Form
    {
        private MainForm mainForm;

        public SettingsForm(MainForm parent)
        {
            InitializeComponent();
            mainForm = parent;
            LoadSettings();
            LoadCustomIcons();
        }

        private void LoadCustomIcons()
        {
            themeIcon.Image = IconManager.CreateSmallIcon("theme");
            fontIcon.Image = IconManager.CreateSmallIcon("font");
            sizeIcon.Image = IconManager.CreateSmallIcon("size");
        }

        private void LoadSettings()
        {
            themeComboBox.SelectedIndex = mainForm.isDarkTheme ? 1 : 0;
            fontFamilyComboBox.SelectedItem = mainForm.fontFamily;
            int fontSizeInt = (int)mainForm.fontSize;
            fontSizeComboBox.SelectedItem = fontSizeInt.ToString();

            if (fontSizeComboBox.SelectedIndex == -1)
            {
                fontSizeComboBox.SelectedItem = "10";
            }
        }

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            if (fontFamilyComboBox.SelectedItem == null || fontSizeComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите шрифт и размер шрифта", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            float newFontSize = float.Parse(fontSizeComboBox.SelectedItem.ToString());
            if (newFontSize > 12)
            {
                MessageBox.Show("Максимальный рекомендованный размер шрифта - 12.\nБолее крупный шрифт может нарушить отображение интерфейса.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            mainForm.isDarkTheme = themeComboBox.SelectedIndex == 1;
            mainForm.fontFamily = fontFamilyComboBox.SelectedItem.ToString();
            mainForm.fontSize = newFontSize;

            Color background = themeComboBox.SelectedIndex == 0 ? Color.White : Color.FromArgb(45, 45, 48);
            Color text = themeComboBox.SelectedIndex == 0 ? Color.Black : Color.White;

            mainForm.SetColorScheme(background, text);
            mainForm.ApplySettings();
            this.Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
