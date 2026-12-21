using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;


namespace WinFormsApp2
{
    public partial class Invoice : UserControl
    {
        public Invoice()
        {
            InitializeComponent();
            LoadAllData();
        }

        private void Invoice_Load(object sender, EventArgs e) { }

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
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}
