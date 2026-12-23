using FontAwesome.Sharp;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class upledger : UserControl
    {
        private bool _isSaving = false;
        private bool _hasCustomers = false;
        private readonly ErrorProvider _errors;
        private readonly EmptyState _emptyState;

        public upledger()
        {
            InitializeComponent();

            Theme.ApplyPage(this);
            Theme.StylePrimaryButton(iconButton1);
            Theme.StyleSecondaryButton(iconButton2);

            _errors = ValidationUi.CreateProvider(this);
            ValidationUi.ClearOnSelect(_errors, comboBox1Host, comboBox1);
            ValidationUi.ClearOnEdit(_errors, textBox2Host, textBox2);
            ApplyDesign();
            Theme.FitHeightToFont(textBox1);
            textBox2.KeyDown += Amount_KeyDown;
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));

            _emptyState = new EmptyState
            {
                Name = "emptyStatePayment",
                Icon = IconChar.Users,
                Text = "No customers with credit yet. Customers appear here after their first sale.",
                Visible = false
            };
            cardPayment.Body.Controls.Add(_emptyState);
            _emptyState.BringToFront();

            panelOutstanding.Resize += (s, e) => Theme.ApplyRoundedRegion(panelOutstanding, Theme.CardRadius);
            Theme.ApplyRoundedRegion(panelOutstanding, Theme.CardRadius);

            // Set tooltips, placeholders, and tab indexes
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton1, "Save Payment");
            toolTip.SetToolTip(iconButton2, "Reload Customers");

            textBox2.PlaceholderText = "Enter amount received";
            textBox2.Text = "0";

            textBox1.TabStop = false; // readonly

            panel1.Resize += (s, e) => CenterCard();
            CenterCard();

            LoadCustomers();
            comboBox1.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        private void ApplyDesign()
        {
            comboBox1.AccessibleName = "Customer";
            iconButton2.AccessibleName = "Reload customers";
            textBox2.AccessibleName = "Amount received";
            iconButton1.AccessibleName = "Save payment";
            textBox1.AccessibleName = "Outstanding credit";

            // Tab order follows the visual order: customer, reload, amount, save
            comboBox1.TabIndex = 0;
            iconButton2.TabIndex = 1;
            textBox2.TabIndex = 2;
            iconButton1.TabIndex = 3;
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
                var names = ctx.Customers.AsNoTracking().Select(c => c.Cname).OrderBy(n => n).ToList();

                _hasCustomers = names.Count > 0;
                foreach (var name in names)
                    comboBox1.Items.Add(name);

                UpdateCustomerState();

                if (!_hasCustomers)
                    textBox1.Text = string.Empty;
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading customers for payment failed", ex);
                Dialogs.Show($"Could not load customers.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Shows the inline empty state and disables the payment input while no customers exist.
        /// </summary>
        private void UpdateCustomerState()
        {
            _emptyState.Visible = !_hasCustomers;
            if (_emptyState.Visible)
                _emptyState.BringToFront();

            textBox2.Enabled = _hasCustomers;
            iconButton1.Enabled = _hasCustomers && !_isSaving;
        }

        /// <summary>
        /// Records a payment: delegates to PaymentService, which allocates the payment
        /// to unpaid invoices so both ledgers agree.
        /// </summary>
        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;

            _errors.Clear();

            if (comboBox1.SelectedItem is null)
            {
                _errors.SetError(comboBox1Host, "Please select a customer.");
                comboBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                _errors.SetError(textBox2Host, "Please enter the amount to be received");
                textBox2.Focus();
                return;
            }

            if (!decimal.TryParse(textBox2.Text.Trim(), out decimal amount))
            {
                _errors.SetError(textBox2Host, "Payment amount must be a number.");
                textBox2.Focus();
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
                Dialogs.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Payment save failed", ex);
                Dialogs.Show($"Payment could not be saved. Nothing was changed.\n\nError ID: {errorId}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                iconButton1.Enabled = _hasCustomers;
            }
        }

        // Enter saves the payment, Esc clears the amount field.
        private void Amount_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (iconButton1.Enabled) iconButton1.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                textBox2.Text = string.Empty;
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
                Dialogs.Show($"Could not load the customer credit.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDisplayedCredit();
        }
    }
}
