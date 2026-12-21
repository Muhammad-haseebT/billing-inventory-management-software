using WinFormsApp2.Data;

namespace WinFormsApp2
{
    public partial class stock : UserControl
    {
        public stock()
        {
            InitializeComponent();

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton1, "Update Stock Details");

            textBox2.PlaceholderText = "New Quantity";
            textBox3.PlaceholderText = "New Purchase Price";
            textBox1.PlaceholderText = "New Retail Price";

            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox1.Text = "0";

            comboBox1.TabIndex = 1;
            textBox2.TabIndex = 2;
            textBox3.TabIndex = 3;
            textBox1.TabIndex = 4;
            iconButton1.TabIndex = 5;

            panel1.Resize += (s, e) =>
            {
                tableLayoutPanel1.Location = new Point(
                    (panel1.Width - tableLayoutPanel1.Width) / 2,
                    (panel1.Height - tableLayoutPanel1.Height) / 2
                );
            };
            LoadProducts();
            comboBox1.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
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
                var names = ctx.Products.Select(p => p.Name).OrderBy(n => n).ToList();
                foreach (var name in names)
                    comboBox1.Items.Add(name);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Updates qty, cost price, and retail price for the selected product.
        /// </summary>
        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is null)
            {
                MessageBox.Show("Please select a product.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var ctx = DatabaseService.CreateContext();

                var product = ctx.Products
                    .FirstOrDefault(p => p.Name == comboBox1.SelectedItem.ToString());

                if (product is null)
                {
                    MessageBox.Show("Product not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                product.Qty    = Convert.ToInt32(textBox2.Text);
                product.Price  = Convert.ToDecimal(textBox3.Text);   // cost price
                product.Retail = Convert.ToDecimal(textBox1.Text);   // retail/selling price

                ctx.SaveChanges();

                MessageBox.Show("Product updated successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating product: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading product: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }
    }
}
