using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class stock : UserControl
    {
        private bool _isSaving = false;
        private readonly ErrorProvider _errors;

        public stock()
        {
            InitializeComponent();
            Theme.ApplyPage(this);
            Theme.StylePrimaryButton(iconButton1);

            _errors = ValidationUi.CreateProvider(this);
            ValidationUi.ClearOnSelect(_errors, comboBox1Host, comboBox1);
            ValidationUi.ClearOnEdit(_errors, textBox2Host, textBox2);
            ValidationUi.ClearOnEdit(_errors, textBox3Host, textBox3);
            ValidationUi.ClearOnEdit(_errors, textBox1Host, textBox1);
            ApplyDesign();
            foreach (var tb in new[] { textBox1, textBox2, textBox3 })
            {
                tb.AutoSize = false;
                tb.MinimumSize = new Size(0, 24);
                tb.Height = 24;
            }
            textBox1Host.PerformLayout();
            textBox2Host.PerformLayout();
            textBox3Host.PerformLayout();
            foreach (var tb in new[] { textBox1, textBox2, textBox3 })
                tb.KeyDown += StockInput_KeyDown;
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton1, "Update Stock Details");

            textBox2.PlaceholderText = "New Quantity";
            textBox3.PlaceholderText = "New Purchase Price";
            textBox1.PlaceholderText = "New Retail Price";

            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox1.Text = "0";

            panel1.Resize += (s, e) => CenterCard();
            CenterCard();

            LoadProducts();
            comboBox1.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        // Enter in any value field triggers Update Stock.
        private void StockInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (iconButton1.Enabled) iconButton1.PerformClick();
            }
        }

        private void ApplyDesign()
        {
            comboBox1.AccessibleName = "Select product";
            textBox2.AccessibleName = "New quantity";
            textBox3.AccessibleName = "New purchase price";
            textBox1.AccessibleName = "New retail price";
            iconButton1.AccessibleName = "Update stock";

            // Tab order follows the visual order
            comboBox1.TabIndex = 0;
            textBox2.TabIndex = 1;
            textBox3.TabIndex = 2;
            textBox1.TabIndex = 3;
            iconButton1.TabIndex = 4;
        }

        private void CenterCard()
        {
            if (cardStock == null || panel1 == null) return;
            int x = Math.Max(0, (panel1.ClientSize.Width - cardStock.Width) / 2);
            int y = Math.Max(0, (panel1.ClientSize.Height - cardStock.Height) / 2);
            cardStock.Location = new Point(x, y);
        }

        /// <summary>
        /// Loads all product names into the combo box.
        /// </summary>
        public void LoadProducts()
        {
            try
            {
                comboBox1.Items.Clear();
                using var ctx = DatabaseService.CreateContext();
                var names = ctx.Products.AsNoTracking().Select(p => p.Name).OrderBy(n => n).ToList();
                foreach (var name in names)
                    comboBox1.Items.Add(name);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading products for stock failed", ex);
                Dialogs.Show($"Could not load products.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates qty, cost price, and retail price for the selected product.
        /// </summary>
        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;
            _errors.Clear();

            if (comboBox1.SelectedItem is null)
            {
                _errors.SetError(comboBox1Host, "Please select a product.");
                comboBox1.Focus();
                return;
            }

            if (!int.TryParse(textBox2.Text.Trim(), out int qty) || qty < 0)
            {
                _errors.SetError(textBox2Host, "Quantity must be a whole number of 0 or more.");
                textBox2.Focus();
                return;
            }
            if (!decimal.TryParse(textBox3.Text.Trim(), out decimal costPrice) || costPrice < 0)
            {
                _errors.SetError(textBox3Host, "Purchase Price must be a number of 0 or more.");
                textBox3.Focus();
                return;
            }
            if (!decimal.TryParse(textBox1.Text.Trim(), out decimal retailPrice) || retailPrice < 0)
            {
                _errors.SetError(textBox1Host, "Retail Price must be a number of 0 or more.");
                textBox1.Focus();
                return;
            }

            _isSaving = true;
            iconButton1.Enabled = false;
            try
            {
                ProductService.UpdateProduct(comboBox1.SelectedItem.ToString()!, qty, costPrice, retailPrice);

                Toast.Show("Product updated successfully", FindForm());
            }
            catch (ValidationException ex)
            {
                Dialogs.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Updating product stock failed", ex);
                Dialogs.Show($"The product could not be updated.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                iconButton1.Enabled = true;
            }
        }

        /// <summary>
        /// When the user selects a product, populate the text boxes.
        /// DB column order: id[0], name[1], qty[2], price[3], retail[4]
        /// textBox2 = qty, textBox3 = cost price, textBox1 = retail price.
        /// </summary>
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is null) return;

            try
            {
                using var ctx = DatabaseService.CreateContext();
                var product = ctx.Products
                    .FirstOrDefault(p => p.Name == comboBox1.SelectedItem.ToString());

                if (product is not null)
                {
                    textBox2.Text = product.Qty.ToString();
                    textBox3.Text = product.Price.ToString();     // cost price  → dr[3]
                    textBox1.Text = product.Retail.ToString();    // retail price → dr[4]

                    // Read-only line showing the current values under the dropdown
                    labelCurrentValues.Text =
                        $"Current:  Qty {product.Qty}   Purchase {product.Price:0.00}   Retail {product.Retail:0.00}";
                }
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading product detail failed", ex);
                Dialogs.Show($"Could not load the product.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}
