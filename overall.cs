using FontAwesome.Sharp;
using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class overall : UserControl
    {
        public overall()
        {
            InitializeComponent();

            Theme.ApplyPage(this);
            Theme.StyleGrid(dataGridView1);
            Theme.AlignRight(dataGridView1, "Column3", "Column4");
            Theme.StyleSecondaryButton(iconButton2);

            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            dataGridView1.RowsAdded += (s, e) => UpdateCustomerEmptyState();
            dataGridView1.RowsRemoved += (s, e) => UpdateCustomerEmptyState();

            LoadAllData(string.Empty);
            UpdateCustomerEmptyState();
        }

        private void UpdateCustomerEmptyState()
        {
            string text = string.IsNullOrWhiteSpace(textBox1.Text)
                ? "No customers yet"
                : "No customers match your search";
            emptyStateCustomers.UpdateState(dataGridView1, text);
        }

        private void DataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (columnName != "Column3" && columnName != "Column4") return;

            if (decimal.TryParse(Convert.ToString(e.Value), out decimal amount))
            {
                e.Value = Theme.Money(amount);
                e.FormattingApplied = true;
            }
        }

        /// <summary>
        /// Loads customers, optionally filtered by name prefix.
        /// Fixes the original raw SQL string-interpolation injection risk.
        /// Grid column mapping: [0]=cname, [1]=credit, [2]=recieved
        /// </summary>
        private void LoadAllData(string nameFilter)
        {
            try
            {
                using var ctx = DatabaseService.CreateContext();

                var query = ctx.Customers.AsQueryable();

                if (!string.IsNullOrEmpty(nameFilter))
                    query = query.Where(c => c.Cname.StartsWith(nameFilter));

                var customers = query
                    .OrderBy(c => c.Cname)
                    .Select(c => new { c.Cname, c.Credit, c.Recieved })
                    .ToList();

                dataGridView1.Rows.Clear();

                decimal totalCredit = 0m, totalReceived = 0m;
                foreach (var c in customers)
                {
                    dataGridView1.Rows.Add(c.Cname, c.Credit.ToString(), c.Recieved.ToString());
                    totalCredit += c.Credit;
                    totalReceived += c.Recieved;
                }

                textBox2.Text = totalCredit.ToString("0.00");
                textBox3.Text = totalReceived.ToString("0.00");
                UpdateCustomerEmptyState();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading customer ledger failed", ex);
                MessageBox.Show($"Could not load the customer ledger.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadAllData(textBox1.Text.Trim());
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadAllData(string.Empty);
        }
    }
}
