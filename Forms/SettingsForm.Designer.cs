using System;
using System.Drawing;
using System.Windows.Forms;

namespace Unit_Converter
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox themeComboBox;
        private ComboBox fontFamilyComboBox;
        private ComboBox fontSizeComboBox;
        private Button applyButton;
        private Button cancelButton;
        private Label themeLabel;
        private Label fontFamilyLabel;
        private Label fontSizeLabel;
        private Panel headerPanel;
        private Label titleLabel;
        private GroupBox settingsGroupBox;
        private PictureBox themeIcon;
        private PictureBox fontIcon;
        private PictureBox sizeIcon;
        private void InitializeComponent()
        {
            this.themeComboBox = new System.Windows.Forms.ComboBox();
            this.fontFamilyComboBox = new System.Windows.Forms.ComboBox();
            this.fontSizeComboBox = new System.Windows.Forms.ComboBox();
            this.applyButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.themeLabel = new System.Windows.Forms.Label();
            this.fontFamilyLabel = new System.Windows.Forms.Label();
            this.fontSizeLabel = new System.Windows.Forms.Label();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.settingsGroupBox = new System.Windows.Forms.GroupBox();
            this.themeIcon = new System.Windows.Forms.PictureBox();
            this.fontIcon = new System.Windows.Forms.PictureBox();
            this.sizeIcon = new System.Windows.Forms.PictureBox();
            this.headerPanel.SuspendLayout();
            this.settingsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.themeIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fontIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sizeIcon)).BeginInit();
            this.SuspendLayout();
           
            this.themeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.themeComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.themeComboBox.Items.AddRange(new object[] {
            "Светлая",
            "Темная"});
            this.themeComboBox.Location = new System.Drawing.Point(180, 47);
            this.themeComboBox.Name = "themeComboBox";
            this.themeComboBox.Size = new System.Drawing.Size(180, 36);
            this.themeComboBox.TabIndex = 6;
            
            this.fontFamilyComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fontFamilyComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fontFamilyComboBox.Items.AddRange(new object[] {
            "Segoe UI",
            "Arial",
            "Times New Roman",
            "Calibri",
            "Verdana"});
            this.fontFamilyComboBox.Location = new System.Drawing.Point(180, 97);
            this.fontFamilyComboBox.Name = "fontFamilyComboBox";
            this.fontFamilyComboBox.Size = new System.Drawing.Size(180, 36);
            this.fontFamilyComboBox.TabIndex = 7;
           
            this.fontSizeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fontSizeComboBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fontSizeComboBox.FormattingEnabled = true;
            this.fontSizeComboBox.Items.AddRange(new object[] {
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.fontSizeComboBox.Location = new System.Drawing.Point(180, 147);
            this.fontSizeComboBox.Name = "fontSizeComboBox";
            this.fontSizeComboBox.Size = new System.Drawing.Size(180, 36);
            this.fontSizeComboBox.TabIndex = 5;
           
            this.applyButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.applyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.applyButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.applyButton.ForeColor = System.Drawing.Color.White;
            this.applyButton.Location = new System.Drawing.Point(120, 210);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(120, 35);
            this.applyButton.TabIndex = 8;
            this.applyButton.Text = "Применить";
            this.applyButton.UseVisualStyleBackColor = true;
            this.applyButton.Click += new System.EventHandler(this.ApplyButton_Click);
             
            this.cancelButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cancelButton.Location = new System.Drawing.Point(250, 210);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(110, 35);
            this.cancelButton.TabIndex = 9;
            this.cancelButton.Text = "Отмена";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.CancelButton_Click);
          
            this.themeLabel.AutoSize = true;
            this.themeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.themeLabel.Location = new System.Drawing.Point(70, 50);
            this.themeLabel.Name = "themeLabel";
            this.themeLabel.Size = new System.Drawing.Size(56, 28);
            this.themeLabel.TabIndex = 3;
            this.themeLabel.Text = "Тема";
            
            this.fontFamilyLabel.AutoSize = true;
            this.fontFamilyLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fontFamilyLabel.Location = new System.Drawing.Point(70, 100);
            this.fontFamilyLabel.Name = "fontFamilyLabel";
            this.fontFamilyLabel.Size = new System.Drawing.Size(77, 28);
            this.fontFamilyLabel.TabIndex = 4;
            this.fontFamilyLabel.Text = "Шрифт";
            
            this.fontSizeLabel.AutoSize = true;
            this.fontSizeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fontSizeLabel.Location = new System.Drawing.Point(70, 150);
            this.fontSizeLabel.Name = "fontSizeLabel";
            this.fontSizeLabel.Size = new System.Drawing.Size(155, 28);
            this.fontSizeLabel.TabIndex = 5;
            this.fontSizeLabel.Text = "Размер шрифта";
            
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.headerPanel.Size = new System.Drawing.Size(420, 70);
            this.headerPanel.TabIndex = 1;
            
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(20, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(210, 48);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Настройки";
            
            this.settingsGroupBox.Controls.Add(this.themeIcon);
            this.settingsGroupBox.Controls.Add(this.fontIcon);
            this.settingsGroupBox.Controls.Add(this.sizeIcon);
            this.settingsGroupBox.Controls.Add(this.themeLabel);
            this.settingsGroupBox.Controls.Add(this.fontFamilyLabel);
            this.settingsGroupBox.Controls.Add(this.fontSizeLabel);
            this.settingsGroupBox.Controls.Add(this.themeComboBox);
            this.settingsGroupBox.Controls.Add(this.fontFamilyComboBox);
            this.settingsGroupBox.Controls.Add(this.fontSizeComboBox);
            this.settingsGroupBox.Controls.Add(this.applyButton);
            this.settingsGroupBox.Controls.Add(this.cancelButton);
            this.settingsGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsGroupBox.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.settingsGroupBox.Location = new System.Drawing.Point(0, 70);
            this.settingsGroupBox.Name = "settingsGroupBox";
            this.settingsGroupBox.Padding = new System.Windows.Forms.Padding(20);
            this.settingsGroupBox.Size = new System.Drawing.Size(420, 280);
            this.settingsGroupBox.TabIndex = 0;
            this.settingsGroupBox.TabStop = false;
            this.settingsGroupBox.Text = "Внешний вид";
            
            this.themeIcon.Location = new System.Drawing.Point(30, 50);
            this.themeIcon.Name = "themeIcon";
            this.themeIcon.Size = new System.Drawing.Size(24, 24);
            this.themeIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.themeIcon.TabIndex = 0;
            this.themeIcon.TabStop = false;
           
            this.fontIcon.Location = new System.Drawing.Point(30, 100);
            this.fontIcon.Name = "fontIcon";
            this.fontIcon.Size = new System.Drawing.Size(24, 24);
            this.fontIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fontIcon.TabIndex = 1;
            this.fontIcon.TabStop = false;
            
            this.sizeIcon.Location = new System.Drawing.Point(30, 150);
            this.sizeIcon.Name = "sizeIcon";
            this.sizeIcon.Size = new System.Drawing.Size(24, 24);
            this.sizeIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.sizeIcon.TabIndex = 2;
            this.sizeIcon.TabStop = false;
           
            this.ClientSize = new System.Drawing.Size(420, 350);
            this.Controls.Add(this.settingsGroupBox);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Настройки";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.settingsGroupBox.ResumeLayout(false);
            this.settingsGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.themeIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fontIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sizeIcon)).EndInit();
            this.ResumeLayout(false);

        }
    }
}

