using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2
{
    public partial class addproduct : UserControl
    {
        public addproduct()
        {
            InitializeComponent();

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

            panel1.Resize += (s, e) =>
            {
                tableLayoutPanel1.Location = new Point(
                    (panel1.Width - tableLayoutPanel1.Width) / 2,
                    (panel1.Height - tableLayoutPanel1.Height) / 2
                );
            };
        }

        /// <summary>
        /// Returns true if a product with the given name already exists in the DB.
        /// </summary>
        private bool chkname(string name)
        {
            using var ctx = DatabaseService.CreateContext();
            return ctx.Products.Any(p => p.Name == name);
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // Per-field validation for clear user feedback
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

                if (chkname(textBox1.Text.Trim()))
                {
                    MessageBox.Show($"A product named '{textBox1.Text.Trim()}' already exists.",
                        "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }

                using var ctx = DatabaseService.CreateContext();

                ctx.Products.Add(new Product
                {
                    Name   = textBox1.Text.Trim(),
                    Qty    = Convert.ToInt32(textBox2.Text),
                    Price  = Convert.ToDecimal(textBox3.Text),  // purchase/cost price
                    Retail = Convert.ToDecimal(textBox4.Text)   // selling price
                });

                ctx.SaveChanges();

                MessageBox.Show("Product added successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear fields after successful add
                textBox1.Text = string.Empty;
                textBox2.Text = string.Empty;
                textBox3.Text = string.Empty;
                textBox4.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
