using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class addproduct : UserControl
    {
        private bool _isSaving = false;
        private readonly ErrorProvider _errors;

        public addproduct()
        {
            InitializeComponent();
            Theme.ApplyPage(this);
            Theme.StylePrimaryButton(iconButton1);
            Theme.StyleSecondaryButton(btnClear);

            _errors = ValidationUi.CreateProvider(this);
            ValidationUi.ClearOnEdit(_errors, textBox1Host, textBox1);
            ValidationUi.ClearOnEdit(_errors, textBox2Host, textBox2);
            ValidationUi.ClearOnEdit(_errors, textBox3Host, textBox3);
            ValidationUi.ClearOnEdit(_errors, textBox4Host, textBox4);
            ApplyDesign();
            foreach (var tb in new[] { textBox1, textBox2, textBox3, textBox4 })
                tb.KeyDown += AddProductInput_KeyDown;
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton1, "Add New Product");

            textBox1.PlaceholderText = "Product Name";
            textBox2.PlaceholderText = "Quantity";
            textBox3.PlaceholderText = "Purchase Price";
            textBox4.PlaceholderText = "Retail Price";

            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";

            panel1.Resize += (s, e) => CenterCard();
            CenterCard();
        }

        // Enter in any field adds the product.
        private void AddProductInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (iconButton1.Enabled) iconButton1.PerformClick();
            }
        }

        private void ApplyDesign()
        {
            textBox1.AccessibleName = "Product name";
            textBox3.AccessibleName = "Purchase price";
            textBox4.AccessibleName = "Retail price";
            textBox2.AccessibleName = "Quantity";
            iconButton1.AccessibleName = "Add product";
            btnClear.AccessibleName = "Clear form";

            // Tab order follows the visual order: name, purchase, retail, quantity, button, clear
            textBox1.TabIndex = 0;
            textBox3.TabIndex = 1;
            textBox4.TabIndex = 2;
            textBox2.TabIndex = 3;
            iconButton1.TabIndex = 4;
            btnClear.TabIndex = 5;
        }

        private void CenterCard()
        {
            if (cardAddProduct == null || panel1 == null) return;
            int x = Math.Max(0, (panel1.ClientSize.Width - cardAddProduct.Width) / 2);
            int y = Math.Max(0, (panel1.ClientSize.Height - cardAddProduct.Height) / 2);
            cardAddProduct.Location = new Point(x, y);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _errors.Clear();
            textBox1.Text = string.Empty;
            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
            textBox1.Focus();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;
            _errors.Clear();

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                _errors.SetError(textBox1Host, "Product Name is required.");
                textBox1.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                _errors.SetError(textBox2Host, "Quantity is required.");
                textBox2.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                _errors.SetError(textBox3Host, "Purchase Price is required.");
                textBox3.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                _errors.SetError(textBox4Host, "Retail Price is required.");
                textBox4.Focus();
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
            if (!decimal.TryParse(textBox4.Text.Trim(), out decimal retailPrice) || retailPrice < 0)
            {
                _errors.SetError(textBox4Host, "Retail Price must be a number of 0 or more.");
                textBox4.Focus();
                return;
            }

            _isSaving = true;
            iconButton1.Enabled = false;
            try
            {
                ProductService.AddProduct(textBox1.Text, qty, costPrice, retailPrice);

                Toast.Show("Product added successfully", FindForm());

                // Clear fields after successful add
                textBox1.Text = string.Empty;
                textBox2.Text = string.Empty;
                textBox3.Text = string.Empty;
                textBox4.Text = string.Empty;
            }
            catch (ValidationException ex)
            {
                Dialogs.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Adding product failed", ex);
                Dialogs.Show($"The product could not be added.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                iconButton1.Enabled = true;
            }
        }
    }
}
