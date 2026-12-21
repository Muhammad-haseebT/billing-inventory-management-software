using System;
using System.Windows.Forms;
using WinFormsApp2.Config;

namespace WinFormsApp2
{
    public class SettingsForm : Form
    {
        private readonly TextBox _storeName = new() { Width = 260 };
        private readonly TextBox _storeAddress = new() { Width = 260 };
        private readonly TextBox _storePhone = new() { Width = 260 };
        private readonly TextBox _currency = new() { Width = 120 };
        private readonly TextBox _taxRate = new() { Width = 120 };
        private readonly ComboBox _industry = new() { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };

        public SettingsForm()
        {
            Text = "Settings";
            Width = 420;
            Height = 360;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;

            _industry.Items.AddRange(new object[] { "Retail", "Pharmacy", "Grocery" });

            var cfg = ConfigService.Load();
            _storeName.Text = cfg.StoreName;
            _storeAddress.Text = cfg.StoreAddress;
            _storePhone.Text = cfg.StorePhone;
            _currency.Text = cfg.Currency;
            _taxRate.Text = cfg.DefaultTaxRate.ToString("0.##");
            _industry.SelectedItem = cfg.Industry;
            if (_industry.SelectedIndex < 0) _industry.SelectedIndex = 0;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7,
                Padding = new Padding(12)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            AddRow(layout, 0, "Store name", _storeName);
            AddRow(layout, 1, "Address", _storeAddress);
            AddRow(layout, 2, "Phone", _storePhone);
            AddRow(layout, 3, "Currency", _currency);
            AddRow(layout, 4, "Default tax %", _taxRate);
            AddRow(layout, 5, "Industry", _industry);

            var save = new Button { Text = "Save", Width = 90 };
            save.Click += (_, _) => SaveConfig();
            layout.Controls.Add(save, 1, 6);

            Controls.Add(layout);
        }

        private static void AddRow(TableLayoutPanel layout, int row, string label, Control control)
        {
            layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            layout.Controls.Add(control, 1, row);
        }

        private void SaveConfig()
        {
            if (!decimal.TryParse(_taxRate.Text, out var tax))
            {
                MessageBox.Show("Tax rate must be a number.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var cfg = new AppConfig
            {
                StoreName = _storeName.Text.Trim(),
                StoreAddress = _storeAddress.Text.Trim(),
                StorePhone = _storePhone.Text.Trim(),
                Currency = _currency.Text.Trim(),
                DefaultTaxRate = tax,
                Industry = _industry.SelectedItem?.ToString() ?? "Retail"
            };
            ConfigService.Save(cfg);
            MessageBox.Show("Settings saved.", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}