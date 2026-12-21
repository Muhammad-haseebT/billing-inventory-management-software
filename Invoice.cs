using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class Invoice : UserControl
    {
        public Invoice()
        {
            InitializeComponent();

            Theme.ApplyPage(this);
            Theme.StyleGrid(dataGridView1);
            Theme.AlignRight(dataGridView1, "Column4", "Column9", "Column7", "Column8", "Column10");
            Theme.StyleGridLinkButton(Column5, Theme.Accent);
            Theme.StyleSecondaryButton(iconButton1);

            Column5.Text = "Open PDF";
            Column5.UseColumnTextForButtonValue = true;

            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            dataGridView1.RowsAdded += (s, e) => UpdateInvoiceEmptyState();
            dataGridView1.RowsRemoved += (s, e) => UpdateInvoiceEmptyState();

            LoadAllData();
            UpdateInvoiceEmptyState();
        }

        private void UpdateInvoiceEmptyState()
        {
            string text = string.IsNullOrWhiteSpace(textBox1.Text)
                ? "No invoices yet"
                : "No invoices match your search";
            emptyStateInvoices.UpdateState(dataGridView1, text);
        }

        private void DataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            bool isMoney = columnName == "Column4" || columnName == "Column9" ||
                           columnName == "Column7" || columnName == "Column8" ||
                           columnName == "Column10";
            if (!isMoney) return;

            if (decimal.TryParse(Convert.ToString(e.Value), out decimal amount))
            {
                if (columnName == "Column10")
                {
                    bool hasCredit = amount > 0m;
                    e.CellStyle!.ForeColor = hasCredit ? Theme.Danger : Theme.Success;
                    e.CellStyle.SelectionForeColor = hasCredit ? Theme.Danger : Theme.Success;
                }

                e.Value = Theme.Money(amount);
                e.FormattingApplied = true;
            }
        }

        private void Invoice_Load(object sender, EventArgs e)
        {
            UpdateInvoiceEmptyState();
        }

        /// <summary>
        /// Loads all invoices into the grid.
        /// Original dr index mapping:
        ///   dr[0]=id, dr[1]=customer_name, dr[2]=invoice_path, dr[3]=date,
        ///   dr[4]=sale, dr[5]=profit, (dr[6]=loss skipped), dr[7]=purchase,
        ///   dr[8]=receive, dr[9]=credit
        /// </summary>
        private void LoadAllData()
        {
            try
            {
                using var ctx = DatabaseService.CreateContext();

                var invoices = ctx.Invoices
                    .OrderByDescending(i => i.Date)
                    .ToList();

                dataGridView1.Rows.Clear();
                foreach (var inv in invoices)
                {
                    dataGridView1.Rows.Add(
                        inv.Id.ToString(),
                        inv.CustomerName,
                        inv.InvoicePath,
                        inv.Date.ToString(),
                        inv.Sale.ToString(),
                        inv.Purchase.ToString(),
                        inv.Profit.ToString(),
                        inv.Receive.ToString(),
                        inv.Credit.ToString()
                    );
                }
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading invoices failed", ex);
                MessageBox.Show($"Could not load invoices.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                string? filePath = dataGridView1.Rows[e.RowIndex].Cells[2].Value?.ToString();

                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName        = filePath,
                        UseShellExecute = true
                    });
                }
                else
                {
                    // Show the stored path so the user knows what went wrong
                    string missingPath = string.IsNullOrEmpty(filePath) ? "(no path stored)" : filePath;
                    DialogResult browse = MessageBox.Show(
                        $"Invoice PDF not found at stored path:\n{missingPath}\n\nWould you like to browse for the file manually?",
                        "File Not Found",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (browse == DialogResult.Yes)
                    {
                        using var dlg = new OpenFileDialog
                        {
                            Title            = "Locate Invoice PDF",
                            Filter           = "PDF Files (*.pdf)|*.pdf",
                            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                        };

                        if (dlg.ShowDialog() == DialogResult.OK)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName        = dlg.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Filters invoices by customer name using safe LINQ .Contains().
        /// Fixes the original raw string-concatenation SQL injection.
        /// </summary>
        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    LoadAllData();
                    UpdateInvoiceEmptyState();
                    return;
                }

                string search = textBox1.Text.Trim();

                using var ctx = DatabaseService.CreateContext();

                var invoices = ctx.Invoices
                    .Where(i => i.CustomerName.Contains(search))
                    .OrderByDescending(i => i.Date)
                    .ToList();

                dataGridView1.Rows.Clear();
                foreach (var inv in invoices)
                {
                    dataGridView1.Rows.Add(
                        inv.Id.ToString(),
                        inv.CustomerName,
                        inv.InvoicePath,
                        inv.Date.ToString(),
                        inv.Sale.ToString(),
                        inv.Purchase.ToString(),
                        inv.Profit.ToString(),
                        inv.Receive.ToString(),
                        inv.Credit.ToString()
                    );
                }

                UpdateInvoiceEmptyState();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Searching invoices failed", ex);
                MessageBox.Show($"Could not search invoices.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            LoadAllData();
            UpdateInvoiceEmptyState();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}
