using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;

namespace WinFormsApp2
{
    public partial class Ledger : UserControl
    {
        public Ledger()
        {
            InitializeComponent();
            LoadInvoices(string.Empty);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadInvoices(textBox1.Text.Trim());
        }

        /// <summary>
        /// Loads invoices, optionally filtered by customer name prefix.
        /// Replaces the original raw-SQL interpolation pattern (SQL injection risk).
        /// Grid column mapping: [0]=customer_name, [1]=id, [2]=sale, [3]=receive, [4]=credit
        /// </summary>
        private void LoadInvoices(string customerFilter)
        {
            try
            {
                dataGridView1.Rows.Clear();

                using var ctx = DatabaseService.CreateContext();

                var query = ctx.Invoices.AsQueryable();

                if (!string.IsNullOrEmpty(customerFilter))
                    query = query.Where(i => i.CustomerName.StartsWith(customerFilter));

                var invoices = query
                    .OrderByDescending(i => i.Date)
                    .Select(i => new
                    {
                        i.CustomerName,
                        i.Id,
                        i.Sale,
                        i.Receive,
                        i.Credit
                    })
                    .ToList();

                foreach (var inv in invoices)
                {
                    dataGridView1.Rows.Add(
                        inv.CustomerName,
                        inv.Id.ToString(),
                        inv.Sale.ToString(),
                        inv.Receive.ToString(),
                        inv.Credit.ToString()
                    );
                }

                Calculate();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading ledger failed", ex);
                MessageBox.Show($"Could not load the ledger.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Calculate()
        {
            if (dataGridView1.Rows.Count == 0) return;

            decimal totalReceived = 0m, totalCredit = 0m;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (decimal.TryParse(Convert.ToString(row.Cells[3].Value), out decimal received))
                    totalReceived += received;
                if (decimal.TryParse(Convert.ToString(row.Cells[4].Value), out decimal credit))
                    totalCredit += credit;
            }
            textBox2.Text = totalReceived.ToString("0.00");
            textBox3.Text = totalCredit.ToString("0.00");
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadInvoices(string.Empty);
        }
    }
}
