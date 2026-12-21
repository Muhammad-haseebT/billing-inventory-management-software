using FontAwesome.Sharp;
using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class upledger : UserControl
    {
        private bool _isSaving = false;

        public upledger()
        {
            InitializeComponent();

            Theme.ApplyPage(this);
            Theme.StylePrimaryButton(iconButton1);
            Theme.StyleSecondaryButton(iconButton2);

            panelOutstanding.Resize += (s, e) => Theme.ApplyRoundedRegion(panelOutstanding, Theme.CardRadius);
            Theme.ApplyRoundedRegion(panelOutstanding, Theme.CardRadius);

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

            panel1.Resize += (s, e) => CenterCard();
            CenterCard();

            LoadCustomers();
            comboBox1.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        private void CenterCard()
        {
            if (cardPayment == null || panel1 == null) return;
            int x = Math.Max(0, (panel1.ClientSize.Width - cardPayment.Width) / 2);
            int y = Math.Max(0, (panel1.ClientSize.Height - cardPayment.Height) / 2);
            cardPayment.Location = new Point(x, y);
        }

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
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var name in names)
                    comboBox1.Items.Add(name);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading customers for payment failed", ex);
                MessageBox.Show($"Could not load customers.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Records a payment: delegates to PaymentService, which allocates the payment
        /// to unpaid invoices so both ledgers agree.
        /// </summary>
        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;

            if (comboBox1.SelectedItem is null)
            {
                MessageBox.Show("Please select a customer.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter the amount to be received", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox2.Text.Trim(), out decimal amount))
            {
                MessageBox.Show("Payment amount must be a number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isSaving = true;
            iconButton1.Enabled = false;
            try
            {
                PaymentService.RecordPayment(comboBox1.SelectedItem.ToString(), amount);

                Toast.Show("Data updated successfully", FindForm());

                UpdateDisplayedCredit();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Payment save failed", ex);
                MessageBox.Show($"Payment could not be saved. Nothing was changed.\n\nError ID: {errorId}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                iconButton1.Enabled = true;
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
                {
                    textBox1.Text = customer.Credit.ToString("0.00");
                    textBox1.ForeColor = customer.Credit > 0m ? Theme.Danger : Theme.Success;
                }
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading customer credit failed", ex);
                MessageBox.Show($"Could not load the customer credit.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDisplayedCredit();
        }
    }
}
