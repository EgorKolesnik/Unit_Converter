using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Unit_Converter
{
    public partial class MainForm : Form
    {
        private ConversionService conversionService;
        private CurrencyService currencyService;
        private HistoryManager historyManager;
        private SettingsManager settingsManager;

        public bool isDarkTheme { get; set; }
        public string fontFamily { get; set; }
        public float fontSize { get; set; }
        public Color backgroundColor { get; set; }
        public Color textColor { get; set; }

        public MainForm()
        {
            InitializeComponent();
            InitializeServices();
            LoadInitialData();
            SetupUI();
        }

        private void InitializeServices()
        {
            conversionService = new ConversionService();
            currencyService = new CurrencyService();
            historyManager = new HistoryManager();
            settingsManager = new SettingsManager();
        }

        private void LoadInitialData()
        {
            try
            {
                settingsManager.Load();
                var settings = settingsManager.GetSettings();
                isDarkTheme = settings.IsDarkTheme;
                fontFamily = settings.FontFamily;
                fontSize = settings.FontSize;
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки настроек. Используются настройки по умолчанию.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                historyManager.Load();
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки истории. История будет пустой.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetupUI()
        {
            ApplySettings();
            UpdateUnitOptions();
            UpdateHistoryDisplay();
            InitializeCustomStyles();
            this.FormClosing += MainForm_FormClosing;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                settingsManager.Save();
                historyManager.Save();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeCustomStyles()
        {
            UpdateRoundedCorners();
            SetupHoverEffects();

            this.Resize += (s, e) => UpdateRoundedCorners();
            ValueTextBox.Resize += (s, e) => UIHelper.ApplyRoundedCorners(ValueTextBox, 10);
            UnitFromComboBox.Resize += (s, e) => UIHelper.ApplyRoundedCorners(UnitFromComboBox, 5);
            UnitToComboBox.Resize += (s, e) => UIHelper.ApplyRoundedCorners(UnitToComboBox, 5);
            CategoryComboBox.Resize += (s, e) => UIHelper.ApplyRoundedCorners(CategoryComboBox, 5);
            copyButton.Resize += (s, e) => UIHelper.ApplyRoundedCorners(copyButton, 5);
            ConvertButton.Resize += (s, e) => UIHelper.ApplyRoundedCorners(ConvertButton, 15);
        }

        private void UpdateRoundedCorners()
        {
            UIHelper.ApplyRoundedCorners(ConvertButton, 15);
            UIHelper.ApplyRoundedCorners(ValueTextBox, 10);
            UIHelper.ApplyRoundedCorners(UnitFromComboBox, 5);
            UIHelper.ApplyRoundedCorners(UnitToComboBox, 5);
            UIHelper.ApplyRoundedCorners(CategoryComboBox, 5);
            UIHelper.ApplyRoundedCorners(copyButton, 5);
        }

        private void SetupHoverEffects()
        {
            UIHelper.SetupHoverEffects(ConvertButton, isDarkTheme,
                isDarkTheme ? Color.FromArgb(0, 122, 204) : Color.FromArgb(70, 130, 180),
                Color.FromArgb(50, 110, 160));

            UIHelper.SetupHoverEffects(swapButton, isDarkTheme,
                isDarkTheme ? Color.FromArgb(70, 70, 74) : Color.FromArgb(240, 240, 240),
                isDarkTheme ? Color.FromArgb(90, 90, 94) : Color.FromArgb(220, 220, 220),
                14, 16);

            UIHelper.SetupHoverEffects(copyButton, isDarkTheme,
                isDarkTheme ? Color.FromArgb(70, 70, 74) : Color.FromArgb(240, 240, 240),
                isDarkTheme ? Color.FromArgb(90, 90, 94) : Color.FromArgb(220, 220, 220));

            foreach (Control icon in new Control[] { lengthIcon, weightIcon, currencyIcon, temperatureIcon })
            {
                UIHelper.SetupIconHoverEffect(icon as PictureBox);
            }
        }

        public void ApplySettings()
        {
            this.Font = new Font(fontFamily, fontSize);
            ApplyTheme();
            UpdateAllFonts();
            InitializeCustomStyles();
            UpdateHistoryDisplay();
        }

        private void UpdateAllFonts()
        {
            float baseFontSize = fontSize;
            float titleSize = Math.Min(baseFontSize + 10, 22);

            titleLabel.Font = new Font(fontFamily, titleSize, FontStyle.Bold);
            categoryLabel.Font = new Font(fontFamily, baseFontSize, FontStyle.Bold);
            fromLabel.Font = new Font(fontFamily, baseFontSize);
            toLabel.Font = new Font(fontFamily, baseFontSize);
            valueLabel.Font = new Font(fontFamily, baseFontSize);
            CategoryComboBox.Font = new Font(fontFamily, baseFontSize);
            UnitFromComboBox.Font = new Font(fontFamily, baseFontSize);
            UnitToComboBox.Font = new Font(fontFamily, baseFontSize);
            ValueTextBox.Font = new Font(fontFamily, baseFontSize + 1);

            float resultSize = Math.Min(baseFontSize + 3, 16);
            ResultLabel.Font = new Font(fontFamily, resultSize, FontStyle.Bold);

            settingsButton.Font = new Font(fontFamily, baseFontSize);
            historyToggle.Font = new Font(fontFamily, baseFontSize);

            float smallSize = Math.Max(baseFontSize - 1, 8);
            copyButton.Font = new Font(fontFamily, smallSize);
            clearHistoryButton.Font = new Font(fontFamily, smallSize);
            historyLabel.Font = new Font(fontFamily, baseFontSize + 1, FontStyle.Bold);

            float swapSize = Math.Min(baseFontSize + 2, 14);
            swapButton.Font = new Font(fontFamily, swapSize);
            ConvertButton.Font = new Font(fontFamily, baseFontSize + 1, FontStyle.Bold);
            conversionGroupBox.Font = new Font(fontFamily, baseFontSize, FontStyle.Bold);
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyTheme(this, isDarkTheme, headerPanel, footerPanel, conversionGroupBox,
                historyPanel, ValueTextBox, ConvertButton, swapButton, copyButton, historyToggle,
                historyLabel, clearHistoryButton);
        }

        public void SetColorScheme(Color background, Color text)
        {
            backgroundColor = background;
            textColor = text;
            ApplyTheme();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm(this);
            settingsForm.ShowDialog();
            settingsManager.UpdateSettings(isDarkTheme, fontFamily, fontSize);
        }

        private void HistoryToggle_Click(object sender, EventArgs e)
        {
            historyPanel.Visible = !historyPanel.Visible;
        }

        private void SwapButton_Click(object sender, EventArgs e)
        {
            if (UnitFromComboBox.SelectedItem != null && UnitToComboBox.SelectedItem != null)
            {
                var temp = UnitFromComboBox.SelectedItem;
                UnitFromComboBox.SelectedItem = UnitToComboBox.SelectedItem;
                UnitToComboBox.SelectedItem = temp;
                AnimationHelper.AnimateSwapButton(swapButton);
            }
        }

        private void CopyButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ResultLabel.Text) && ResultLabel.Text.StartsWith("Результат:"))
            {
                var result = ResultLabel.Text.Replace("Результат: ", "");
                Clipboard.SetText(result);
                AnimationHelper.AnimateCopyButton(copyButton, isDarkTheme);
            }
            else
            {
                MessageBox.Show("Нет результата для копирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateHistoryDisplay()
        {
            historyFlowPanel.SuspendLayout();
            historyFlowPanel.Controls.Clear();

            var history = historyManager.GetHistory();

            if (history.Count == 0)
            {
                var emptyLabel = new Label
                {
                    Text = "История пуста",
                    Font = new Font(fontFamily, 10, FontStyle.Italic),
                    AutoSize = true,
                    ForeColor = Color.Gray,
                    Padding = new Padding(10, 20, 0, 0)
                };
                historyFlowPanel.Controls.Add(emptyLabel);
            }
            else
            {
                foreach (var item in history)
                {
                    int itemHeight = (int)(fontSize * 5.5);
                    itemHeight = Math.Max(itemHeight, 60);

                    var historyItemPanel = new Panel
                    {
                        Height = itemHeight,
                        Width = historyFlowPanel.ClientSize.Width - 30,
                        Margin = new Padding(5, 3, 5, 3),
                        BackColor = isDarkTheme ? Color.FromArgb(70, 70, 74) : Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    float historyFontSize = Math.Max(fontSize - 2, 8);
                    string resultText = item.Result;

                    if (resultText.Length > 12)
                    {
                        if (double.TryParse(resultText, out double resultValue))
                        {
                            if (Math.Abs(resultValue) >= 10000 || (Math.Abs(resultValue) < 0.001 && resultValue != 0))
                                resultText = $"{resultValue:E2}";
                            else
                                resultText = $"{resultValue:F3}";
                        }
                    }

                    var label = new Label
                    {
                        Text = $"{item.Value} {item.FromUnit}\n→ {resultText} {item.ToUnit}",
                        Font = new Font(fontFamily, historyFontSize),
                        AutoSize = false,
                        Left = 8,
                        Top = 5,
                        Width = historyItemPanel.Width - 60,
                        Height = itemHeight - 10,
                        TextAlign = ContentAlignment.MiddleLeft,
                        ForeColor = isDarkTheme ? Color.White : Color.Black
                    };

                    int buttonSize = (int)(fontSize * 2.5);
                    buttonSize = Math.Max(buttonSize, 40);

                    var reuseButton = new Button
                    {
                        Text = "↻",
                        Font = new Font(fontFamily, Math.Min(historyFontSize + 4, 16), FontStyle.Bold),
                        Width = buttonSize,
                        Height = buttonSize,
                        Left = historyItemPanel.Width - buttonSize - 8,
                        Top = (itemHeight - buttonSize) / 2,
                        Tag = item,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = isDarkTheme ? Color.FromArgb(90, 90, 94) : Color.FromArgb(220, 220, 220),
                        ForeColor = isDarkTheme ? Color.White : Color.Black,
                        Cursor = Cursors.Hand
                    };
                    reuseButton.FlatAppearance.BorderSize = 0;
                    reuseButton.Click += ReuseHistoryItem_Click;

                    historyItemPanel.Controls.Add(label);
                    historyItemPanel.Controls.Add(reuseButton);
                    historyFlowPanel.Controls.Add(historyItemPanel);
                }
            }

            historyFlowPanel.ResumeLayout(true);
        }

        private void ReuseHistoryItem_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is HistoryItem historyItem)
            {
                CategoryComboBox.SelectedItem = historyItem.Category;
                UpdateUnitOptions();
                ValueTextBox.Text = historyItem.Value;
                UnitFromComboBox.SelectedItem = historyItem.FromUnit;
                UnitToComboBox.SelectedItem = historyItem.ToUnit;

                MessageBox.Show($"Загружено из истории:\n{historyItem.Value} {historyItem.FromUnit} → {historyItem.Result} {historyItem.ToUnit}",
                    "История", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearHistoryButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Очистить всю историю конвертаций?", "Очистка истории",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                historyManager.Clear();
                UpdateHistoryDisplay();
            }
        }

        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUnitOptions();
        }

        private void UpdateUnitOptions()
        {
            UnitFromComboBox.Items.Clear();
            UnitToComboBox.Items.Clear();

            if (CategoryComboBox.SelectedItem == null) return;

            switch (CategoryComboBox.SelectedItem.ToString())
            {
                case "Длина":
                    UnitFromComboBox.Items.AddRange(new string[] { "Метр", "Километр", "Сантиметр" });
                    UnitToComboBox.Items.AddRange(new string[] { "Метр", "Километр", "Сантиметр" });
                    break;
                case "Масса":
                    UnitFromComboBox.Items.AddRange(new string[] { "Килограмм", "Грамм", "Тонна" });
                    UnitToComboBox.Items.AddRange(new string[] { "Килограмм", "Грамм", "Тонна" });
                    break;
                case "Валюта":
                    UnitFromComboBox.Items.AddRange(new string[] { "USD", "EUR", "RUB", "BYN" });
                    UnitToComboBox.Items.AddRange(new string[] { "USD", "EUR", "RUB", "BYN" });
                    break;
                case "Температура":
                    UnitFromComboBox.Items.AddRange(new string[] { "Цельсий", "Фаренгейт", "Кельвин" });
                    UnitToComboBox.Items.AddRange(new string[] { "Цельсий", "Фаренгейт", "Кельвин" });
                    break;
            }

            if (UnitFromComboBox.Items.Count > 0)
                UnitFromComboBox.SelectedIndex = 0;
            if (UnitToComboBox.Items.Count > 0)
                UnitToComboBox.SelectedIndex = UnitToComboBox.Items.Count > 1 ? 1 : 0;
        }

        private async void ConvertButton_Click(object sender, EventArgs e)
        {
            var culture = CultureInfo.CurrentCulture;

            if (!double.TryParse(ValueTextBox.Text, NumberStyles.Any, culture, out double inputValue))
            {
                MessageBox.Show("Пожалуйста, введите корректное число.", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                ValueTextBox.Focus();
                ValueTextBox.SelectAll();
                return;
            }

            if (CategoryComboBox.SelectedItem?.ToString() == "Валюта")
            {
                ConvertButton.Enabled = false;
                ConvertButton.Text = "Загрузка курсов...";

                try
                {
                    var rates = await currencyService.UpdateRatesAsync();
                    if (rates != null)
                    {
                        conversionService.UpdateCurrencyRate("USD_EUR", rates.UsdToEur);
                        conversionService.UpdateCurrencyRate("USD_RUB", rates.UsdToRub);
                        conversionService.UpdateCurrencyRate("USD_BYN", rates.UsdToByn);
                        conversionService.UpdateCurrencyRate("EUR_USD", 1.0 / rates.UsdToEur);
                        conversionService.UpdateCurrencyRate("EUR_RUB", rates.UsdToRub / rates.UsdToEur);
                        conversionService.UpdateCurrencyRate("EUR_BYN", rates.UsdToByn / rates.UsdToEur);
                        conversionService.UpdateCurrencyRate("RUB_USD", 1.0 / rates.UsdToRub);
                        conversionService.UpdateCurrencyRate("RUB_EUR", rates.UsdToEur / rates.UsdToRub);
                        conversionService.UpdateCurrencyRate("RUB_BYN", rates.UsdToByn / rates.UsdToRub);
                        conversionService.UpdateCurrencyRate("BYN_USD", 1.0 / rates.UsdToByn);
                        conversionService.UpdateCurrencyRate("BYN_EUR", rates.UsdToEur / rates.UsdToByn);
                        conversionService.UpdateCurrencyRate("BYN_RUB", rates.UsdToRub / rates.UsdToByn);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки курсов валют: {ex.Message}\nИспользуются устаревшие курсы.",
                        "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally
                {
                    ConvertButton.Enabled = true;
                    ConvertButton.Text = "КОНВЕРТИРОВАТЬ";
                }
            }

            if (CategoryComboBox.SelectedItem == null || UnitFromComboBox.SelectedItem == null || UnitToComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите все параметры конвертации.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string category = CategoryComboBox.SelectedItem.ToString();
                string unitFrom = UnitFromComboBox.SelectedItem.ToString();
                string unitTo = UnitToComboBox.SelectedItem.ToString();

                double result = conversionService.Convert(category, inputValue, unitFrom, unitTo);
                string resultText = conversionService.FormatResult(result);

                ResultLabel.Text = $"Результат: {resultText}";
                historyManager.AddItem(category, ValueTextBox.Text, unitFrom, resultText, unitTo);
                UpdateHistoryDisplay();
                AnimationHelper.AnimateResultLabel(ResultLabel);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            iconPictureBox.Image = IconManager.CreateIcon("convert");
            lengthIcon.Image = IconManager.CreateIcon("length");
            weightIcon.Image = IconManager.CreateIcon("weight");
            currencyIcon.Image = IconManager.CreateIcon("currency");
            temperatureIcon.Image = IconManager.CreateIcon("temperature");
            UpdateHistoryDisplay();
            ConvertButton.Text = "КОНВЕРТИРОВАТЬ";
        }
    }
}
