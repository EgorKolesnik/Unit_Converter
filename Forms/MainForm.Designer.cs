using System;
using System.Drawing;
using System.Windows.Forms;

namespace Unit_Converter
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox CategoryComboBox;
        private ComboBox UnitFromComboBox;
        private ComboBox UnitToComboBox;
        private TextBox ValueTextBox;
        private Button ConvertButton;
        private Label ResultLabel;
        private Button settingsButton;
        private TableLayoutPanel mainTableLayout;
        private Label titleLabel;
        private Label categoryLabel;
        private Label fromLabel;
        private Label toLabel;
        private Label valueLabel;
        private PictureBox iconPictureBox;
        private Panel headerPanel;
        private Panel footerPanel;
        private Button swapButton;
        private Button copyButton;
        private GroupBox conversionGroupBox;
        private Panel historyPanel;
        private Label historyLabel;
        private FlowLayoutPanel historyFlowPanel;
        private Button clearHistoryButton;
        private PictureBox lengthIcon;
        private PictureBox weightIcon;
        private PictureBox currencyIcon;
        private PictureBox temperatureIcon;
        private Panel iconsPanel;
        private Button historyToggle;
        private Panel resultPanel;

        private void InitializeComponent()
        {
            this.CategoryComboBox = new ComboBox();
            this.UnitFromComboBox = new ComboBox();
            this.UnitToComboBox = new ComboBox();
            this.ValueTextBox = new TextBox();
            this.ConvertButton = new Button();
            this.ResultLabel = new Label();
            this.settingsButton = new Button();
            this.titleLabel = new Label();
            this.categoryLabel = new Label();
            this.fromLabel = new Label();
            this.toLabel = new Label();
            this.valueLabel = new Label();
            this.iconPictureBox = new PictureBox();
            this.headerPanel = new Panel();
            this.footerPanel = new Panel();
            this.mainTableLayout = new TableLayoutPanel();
            this.swapButton = new Button();
            this.copyButton = new Button();
            this.conversionGroupBox = new GroupBox();
            this.historyPanel = new Panel();
            this.historyLabel = new Label();
            this.historyFlowPanel = new FlowLayoutPanel();
            this.clearHistoryButton = new Button();
            this.lengthIcon = new PictureBox();
            this.weightIcon = new PictureBox();
            this.currencyIcon = new PictureBox();
            this.temperatureIcon = new PictureBox();
            this.iconsPanel = new Panel();
            this.historyToggle = new Button();
            this.resultPanel = new Panel();

            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lengthIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.weightIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.currencyIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.temperatureIcon)).BeginInit();

            this.headerPanel.BackColor = Color.FromArgb(70, 130, 180);
            this.headerPanel.Dock = DockStyle.Top;
            this.headerPanel.Height = 100;
            this.headerPanel.Padding = new Padding(20, 10, 20, 10);

            this.iconPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            this.iconPictureBox.Size = new Size(60, 60);
            this.iconPictureBox.Location = new Point(20, 20);

            this.titleLabel.Text = "Конвертер Единиц Измерения";
            this.titleLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            this.titleLabel.ForeColor = Color.White;
            this.titleLabel.AutoSize = true;
            this.titleLabel.Location = new Point(90, 30);

            this.headerPanel.Controls.Add(this.iconPictureBox);
            this.headerPanel.Controls.Add(this.titleLabel);

            this.footerPanel.BackColor = Color.FromArgb(240, 240, 240);
            this.footerPanel.Dock = DockStyle.Bottom;
            this.footerPanel.Height = 50;
            this.footerPanel.Padding = new Padding(20, 10, 20, 10);

            this.settingsButton.Text = " ⚙️ Настройки";
            this.settingsButton.Font = new Font("Segoe UI", 10);
            this.settingsButton.FlatStyle = FlatStyle.Flat;
            this.settingsButton.FlatAppearance.BorderSize = 0;
            this.settingsButton.BackColor = Color.Transparent;
            this.settingsButton.AutoSize = true;
            this.settingsButton.Click += new EventHandler(SettingsButton_Click);
            this.settingsButton.Location = new Point(20, 10);

            this.historyToggle.Text = "📋 История";
            this.historyToggle.Font = new Font("Segoe UI", 10);
            this.historyToggle.FlatStyle = FlatStyle.Flat;
            this.historyToggle.FlatAppearance.BorderSize = 0;
            this.historyToggle.AutoSize = true;
            this.historyToggle.Location = new Point(150, 10);
            this.historyToggle.Click += new EventHandler(HistoryToggle_Click);

            this.footerPanel.Controls.Add(this.settingsButton);
            this.footerPanel.Controls.Add(this.historyToggle);

            this.mainTableLayout.Dock = DockStyle.Fill;
            this.mainTableLayout.ColumnCount = 2;
            this.mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.mainTableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.mainTableLayout.RowCount = 9;
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            this.mainTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            this.mainTableLayout.Padding = new Padding(30, 20, 30, 20);

            this.categoryLabel.Text = "Категория:";
            this.categoryLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.categoryLabel.AutoSize = true;
            this.categoryLabel.Dock = DockStyle.Fill;
            this.categoryLabel.TextAlign = ContentAlignment.MiddleLeft;

            this.iconsPanel.Dock = DockStyle.Fill;
            this.iconsPanel.Height = 70;

            this.lengthIcon.SizeMode = PictureBoxSizeMode.Zoom;
            this.lengthIcon.Size = new Size(50, 50);
            this.lengthIcon.Location = new Point(30, 10);
            this.lengthIcon.Cursor = Cursors.Hand;
            this.lengthIcon.Click += (s, e) => CategoryComboBox.SelectedIndex = 0;

            this.weightIcon.SizeMode = PictureBoxSizeMode.Zoom;
            this.weightIcon.Size = new Size(50, 50);
            this.weightIcon.Location = new Point(100, 10);
            this.weightIcon.Cursor = Cursors.Hand;
            this.weightIcon.Click += (s, e) => CategoryComboBox.SelectedIndex = 1;

            this.currencyIcon.SizeMode = PictureBoxSizeMode.Zoom;
            this.currencyIcon.Size = new Size(50, 50);
            this.currencyIcon.Location = new Point(170, 10);
            this.currencyIcon.Cursor = Cursors.Hand;
            this.currencyIcon.Click += (s, e) => CategoryComboBox.SelectedIndex = 2;

            this.temperatureIcon.SizeMode = PictureBoxSizeMode.Zoom;
            this.temperatureIcon.Size = new Size(50, 50);
            this.temperatureIcon.Location = new Point(240, 10);
            this.temperatureIcon.Cursor = Cursors.Hand;
            this.temperatureIcon.Click += (s, e) => CategoryComboBox.SelectedIndex = 3;

            this.iconsPanel.Controls.AddRange(new Control[] {
                this.lengthIcon, this.weightIcon, this.currencyIcon, this.temperatureIcon
            });

            this.CategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.CategoryComboBox.Font = new Font("Segoe UI", 10);
            this.CategoryComboBox.Items.AddRange(new object[] { "Длина", "Масса", "Валюта", "Температура" });
            this.CategoryComboBox.SelectedIndexChanged += new EventHandler(CategoryComboBox_SelectedIndexChanged);
            this.CategoryComboBox.Dock = DockStyle.Fill;

            this.valueLabel.Text = "Значение:";
            this.valueLabel.Font = new Font("Segoe UI", 10);
            this.valueLabel.AutoSize = true;
            this.valueLabel.Dock = DockStyle.Fill;
            this.valueLabel.TextAlign = ContentAlignment.MiddleLeft;

            this.ValueTextBox.Font = new Font("Segoe UI", 12);
            this.ValueTextBox.TextAlign = HorizontalAlignment.Center;
            this.ValueTextBox.Dock = DockStyle.Fill;
            this.ValueTextBox.Text = "";

            this.fromLabel.Text = "Из:";
            this.fromLabel.Font = new Font("Segoe UI", 10);
            this.fromLabel.AutoSize = true;
            this.fromLabel.Dock = DockStyle.Fill;
            this.fromLabel.TextAlign = ContentAlignment.MiddleLeft;

            this.toLabel.Text = "В:";
            this.toLabel.Font = new Font("Segoe UI", 10);
            this.toLabel.AutoSize = true;
            this.toLabel.Dock = DockStyle.Fill;
            this.toLabel.TextAlign = ContentAlignment.MiddleLeft;

            this.UnitFromComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.UnitFromComboBox.Font = new Font("Segoe UI", 10);
            this.UnitFromComboBox.Dock = DockStyle.Fill;

            this.swapButton.Text = "↔️";
            this.swapButton.Font = new Font("Segoe UI", 12);
            this.swapButton.Width = 40;
            this.swapButton.Height = 40;
            this.swapButton.FlatStyle = FlatStyle.Flat;
            this.swapButton.FlatAppearance.BorderSize = 0;
            this.swapButton.BackColor = Color.FromArgb(240, 240, 240);
            this.swapButton.Cursor = Cursors.Hand;
            this.swapButton.Click += new EventHandler(SwapButton_Click);

            this.UnitToComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.UnitToComboBox.Font = new Font("Segoe UI", 10);
            this.UnitToComboBox.Dock = DockStyle.Fill;

            this.ResultLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.ResultLabel.AutoSize = false;
            this.ResultLabel.Height = 35;
            this.ResultLabel.TextAlign = ContentAlignment.MiddleCenter;
            this.ResultLabel.Dock = DockStyle.Top;
            this.ResultLabel.Text = "Введите значение для конвертации";

            this.copyButton.Text = "⎘ Копировать результат";
            this.copyButton.Font = new Font("Segoe UI", 9);
            this.copyButton.Height = 32;
            this.copyButton.FlatStyle = FlatStyle.Flat;
            this.copyButton.FlatAppearance.BorderSize = 0;
            this.copyButton.BackColor = Color.FromArgb(240, 240, 240);
            this.copyButton.Cursor = Cursors.Hand;
            this.copyButton.Click += new EventHandler(CopyButton_Click);
            this.copyButton.Dock = DockStyle.Bottom;

            this.resultPanel.Dock = DockStyle.Fill;
            this.resultPanel.Padding = new Padding(5);
            this.resultPanel.Controls.Add(this.ResultLabel);
            this.resultPanel.Controls.Add(this.copyButton);

            this.ConvertButton = new Button();
            this.ConvertButton.Text = "КОНВЕРТИРОВАТЬ";
            this.ConvertButton.Dock = DockStyle.Fill;
            this.ConvertButton.Height = 50;
            this.ConvertButton.FlatStyle = FlatStyle.Flat;
            this.ConvertButton.FlatAppearance.BorderSize = 0;
            this.ConvertButton.BackColor = Color.FromArgb(70, 130, 180);
            this.ConvertButton.ForeColor = Color.White;
            this.ConvertButton.Cursor = Cursors.Hand;
            this.ConvertButton.Click += new EventHandler(ConvertButton_Click);

            this.conversionGroupBox.Text = "Конвертация";
            this.conversionGroupBox.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            this.conversionGroupBox.Dock = DockStyle.Fill;
            this.conversionGroupBox.Padding = new Padding(20);

            this.historyPanel.BackColor = Color.FromArgb(250, 250, 250);
            this.historyPanel.Dock = DockStyle.Right;
            this.historyPanel.Width = 300;
            this.historyPanel.Padding = new Padding(15, 15, 15, 15);
            this.historyPanel.Visible = false;

            this.historyLabel.Text = "История конвертаций:";
            this.historyLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.historyLabel.AutoSize = false;
            this.historyLabel.Height = 35;
            this.historyLabel.Dock = DockStyle.Top;
            this.historyLabel.TextAlign = ContentAlignment.MiddleLeft;
            this.historyLabel.Padding = new Padding(0, 5, 0, 5);

            this.historyFlowPanel.Dock = DockStyle.Fill;
            this.historyFlowPanel.AutoScroll = true;
            this.historyFlowPanel.FlowDirection = FlowDirection.TopDown;
            this.historyFlowPanel.WrapContents = false;
            this.historyFlowPanel.Padding = new Padding(0, 5, 5, 0);
            this.historyFlowPanel.AutoScrollMargin = new Size(5, 5);

            this.clearHistoryButton.Text = "Очистить историю";
            this.clearHistoryButton.Font = new Font("Segoe UI", 9);
            this.clearHistoryButton.Height = 35;
            this.clearHistoryButton.Dock = DockStyle.Bottom;
            this.clearHistoryButton.FlatStyle = FlatStyle.Flat;
            this.clearHistoryButton.Click += new EventHandler(ClearHistoryButton_Click);

            this.historyPanel.Controls.Add(this.historyFlowPanel);
            this.historyPanel.Controls.Add(this.historyLabel);
            this.historyPanel.Controls.Add(this.clearHistoryButton);

            this.mainTableLayout.Controls.Add(this.categoryLabel, 0, 0);
            this.mainTableLayout.SetColumnSpan(this.categoryLabel, 2);
            this.mainTableLayout.Controls.Add(this.iconsPanel, 0, 1);
            this.mainTableLayout.SetColumnSpan(this.iconsPanel, 2);
            this.mainTableLayout.Controls.Add(this.CategoryComboBox, 0, 2);
            this.mainTableLayout.SetColumnSpan(this.CategoryComboBox, 2);
            this.mainTableLayout.Controls.Add(this.valueLabel, 0, 3);
            this.mainTableLayout.SetColumnSpan(this.valueLabel, 2);
            this.mainTableLayout.Controls.Add(this.ValueTextBox, 0, 4);
            this.mainTableLayout.SetColumnSpan(this.ValueTextBox, 2);
            this.mainTableLayout.Controls.Add(this.fromLabel, 0, 5);
            this.mainTableLayout.Controls.Add(this.toLabel, 1, 5);

            TableLayoutPanel swapTable = new TableLayoutPanel();
            swapTable.Dock = DockStyle.Fill;
            swapTable.ColumnCount = 3;
            swapTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            swapTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
            swapTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            swapTable.RowCount = 1;
            swapTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            swapTable.Controls.Add(this.UnitFromComboBox, 0, 0);
            swapTable.Controls.Add(this.swapButton, 1, 0);
            swapTable.Controls.Add(this.UnitToComboBox, 2, 0);

            this.mainTableLayout.Controls.Add(swapTable, 0, 6);
            this.mainTableLayout.SetColumnSpan(swapTable, 2);
            this.mainTableLayout.Controls.Add(this.resultPanel, 0, 7);
            this.mainTableLayout.SetColumnSpan(this.resultPanel, 2);
            this.mainTableLayout.Controls.Add(this.ConvertButton, 0, 8);
            this.mainTableLayout.SetColumnSpan(this.ConvertButton, 2);

            this.conversionGroupBox.Controls.Add(this.mainTableLayout);
            this.Controls.Add(this.conversionGroupBox);
            this.Controls.Add(this.historyPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.footerPanel);

            this.ClientSize = new Size(800, 650);
            this.MinimumSize = new Size(600, 550);
            this.Name = "MainForm";
            this.Text = "Конвертер Единиц";
            this.StartPosition = FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lengthIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.weightIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.currencyIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.temperatureIcon)).EndInit();

            this.ResumeLayout(false);
        }
    }
}
