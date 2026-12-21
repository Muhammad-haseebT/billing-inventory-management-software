using FontAwesome.Sharp;
using WinFormsApp2.Data;

namespace WinFormsApp2
{
    public partial class upledger : UserControl
    {
        public upledger()
        {
            InitializeComponent();

            // Set tooltips, placeholders, and tab indexes
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton1, "Save Payment");
            toolTip.SetToolTip(iconButton2, "Reload Customers");

            textBox2.PlaceholderText = "Enter amount received";
            textBox2.Text = "0";

            comboBox1.TabIndex = 1;
            textBox2.TabIndex = 2;
            iconButton1.TabIndex = 3;
            iconButton2.TabIndex = 4;
            textBox1.TabStop = false; // readonly

            // Move reload button next to customer dropdown visually
            iconButton2.Anchor = AnchorStyles.None;
            iconButton2.Size = new Size(35, 35);
            iconButton2.IconSize = 20;

            panel1.Resize += (s, e) =>
            {
                tableLayoutPanel1.Location = new Point(
                    (panel1.Width - tableLayoutPanel1.Width) / 2,
                    (panel1.Height - tableLayoutPanel1.Height) / 2
                );
                // Position refresh button next to combobox
                iconButton2.Location = new Point(
                    tableLayoutPanel1.Right + 10,
                    tableLayoutPanel1.Top + 70 + (70 - iconButton2.Height) / 2 // align with row 1
                );
            };

            LoadCustomers();
            comboBox1.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        // Cached credit/recieved for the currently selected customer
        double _credit = 0, _recieve = 0;

        /// <summary>
        /// Loads all customer names into the combo box.
        /// </summary>
        public void LoadCustomers()
        {
            try
            {
                comboBox1.Items.Clear();

                using var ctx = DatabaseService.CreateContext();
                var names = ctx.Customers.Select(c => c.Cname).OrderBy(n => n).ToList();

                if (names.Count == 0)
                {
                    MessageBox.Show("No data found", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                foreach (var name in names)
                    comboBox1.Items.Add(name);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Reads the current credit and recieved values for the selected customer.
        /// </summary>
        private void SaveCreditValues()
        {
            if (comboBox1.SelectedItem is null) return;

            try
            {
                using var ctx = DatabaseService.CreateContext();
                var customer = ctx.Customers.Find(comboBox1.SelectedItem.ToString());

                if (customer is not null)
                {
                    _credit  = (double)customer.Credit;
                    _recieve = (double)customer.Recieved;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Records a payment: reduces credit, increases recieved by the entered amount.
        /// </summary>
        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter the amount to be received", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                SaveCreditValues();

                double amount = Convert.ToDouble(textBox2.Text);

                using var ctx = DatabaseService.CreateContext();
                var customer = ctx.Customers.Find(comboBox1.SelectedItem?.ToString());

                if (customer is null)
                {
                    MessageBox.Show("Customer not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                customer.Credit   = (decimal)(_credit  - amount);
                customer.Recieved = (decimal)(_recieve + amount);

                ctx.SaveChanges();

                MessageBox.Show("Data updated successfully", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                UpdateDisplayedCredit();
            }
            catch (Exception)
            {
                MessageBox.Show("Error updating data", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        /// <summary>
        /// Refreshes the credit label for the currently selected customer.
        /// </summary>
        private void UpdateDisplayedCredit()
        {
            if (comboBox1.SelectedItem is null) return;

            try
            {
                using var ctx = DatabaseService.CreateContext();
                var customer = ctx.Customers.Find(comboBox1.SelectedItem.ToString());

                if (customer is not null)
                    textBox1.Text = customer.Credit.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDisplayedCredit();
        }
    }
}
