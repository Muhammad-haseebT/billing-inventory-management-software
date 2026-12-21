using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class addproduct : UserControl
    {
        public addproduct()
        {
            InitializeComponent();
            Theme.ApplyPage(this);
            Theme.StylePrimaryButton(iconButton1);
            Theme.StyleSecondaryButton(btnClear);

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton1, "Add New Product");

            textBox1.PlaceholderText = "Product Name";
            textBox2.PlaceholderText = "Quantity";
            textBox3.PlaceholderText = "Purchase Price";
            textBox4.PlaceholderText = "Retail Price";

            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";

            textBox1.TabIndex = 1;
            textBox2.TabIndex = 2;
            textBox3.TabIndex = 3;
            textBox4.TabIndex = 4;
            iconButton1.TabIndex = 5;

            panel1.Resize += (s, e) => CenterCard();
            CenterCard();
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
            textBox1.Text = string.Empty;
            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
            textBox1.Focus();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Product Name is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Quantity is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Purchase Price is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Retail Price is required.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            if (!int.TryParse(textBox2.Text.Trim(), out int qty) || qty < 0)
            {
                MessageBox.Show("Quantity must be a whole number of 0 or more.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (!decimal.TryParse(textBox3.Text.Trim(), out decimal costPrice) || costPrice < 0)
            {
                MessageBox.Show("Purchase Price must be a number of 0 or more.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }
            if (!decimal.TryParse(textBox4.Text.Trim(), out decimal retailPrice) || retailPrice < 0)
            {
                MessageBox.Show("Retail Price must be a number of 0 or more.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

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
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Adding product failed", ex);
                MessageBox.Show($"The product could not be added.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
