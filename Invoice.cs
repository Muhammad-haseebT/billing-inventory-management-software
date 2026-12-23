using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class Invoice : UserControl
    {
        private CancellationTokenSource? _loadCts;
        private int _loadVersion;

        public Invoice()
        {
            InitializeComponent();

            Theme.ApplyPage(this);
            Theme.StyleGrid(dataGridView1);
            Theme.AlignRight(dataGridView1, "Column4", "Column9", "Column7", "Column8", "Column10");
            var invoiceCustomerCol = dataGridView1.Columns["Column2"];
            if (invoiceCustomerCol != null)
            {
                invoiceCustomerCol.MinimumWidth = 200;
                invoiceCustomerCol.FillWeight = 200;
                invoiceCustomerCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                invoiceCustomerCol.ToolTipText = "Customer";
            }
            Theme.StyleGridLinkButton(Column5, Theme.Accent);
            Theme.StyleSecondaryButton(iconButton1);

            Column5.Text = "Open PDF";
            Column5.UseColumnTextForButtonValue = true;

            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            dataGridView1.RowsAdded += (s, e) => UpdateInvoiceEmptyState();
            dataGridView1.RowsRemoved += (s, e) => UpdateInvoiceEmptyState();

            ApplyDesign();
            textBox1.KeyDown += Search_KeyDown;
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));
            this.Disposed += (s, e) => DisposeLoadCancellation();
            UpdateInvoiceEmptyState();
            _ = LoadInvoicesAsync(string.Empty, CancellationToken.None);
        }

        private void ApplyDesign()
        {
            textBox1.AccessibleName = "Search invoices by customer name";
            iconButton1.AccessibleName = "Refresh invoices";
            dataGridView1.AccessibleName = "Invoices";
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
        /// Debounces search input by 300 ms and starts a cancellable load (BUG-022).
        /// </summary>
        private void ScheduleLoad(string searchText)
        {
            // NEW-005: cancel and dispose the previous source; the old load catches its end.
            CancellationTokenSource? previous = _loadCts;
            var cts = new CancellationTokenSource();
            _loadCts = cts;
            previous?.Cancel();
            previous?.Dispose();
            _ = DebouncedLoadAsync(searchText, cts.Token);
        }

        private async Task DebouncedLoadAsync(string searchText, CancellationToken token)
        {
            try
            {
                if (searchText.Length > 0)
                    await Task.Delay(300, token);
                await LoadInvoicesAsync(searchText, token);
            }
            catch (OperationCanceledException)
            {
                // Superseded by newer input or refresh.
            }
            catch (ObjectDisposedException)
            {
                // The previous token source was disposed after a newer load replaced it.
            }
        }

        /// <summary>
        /// Loads invoices with ToListAsync, optionally filtered by customer name.
        /// Grid mapping: id, customer, path, date, sale, purchase, profit, receive, credit.
        /// Search box is disabled while loading; stale results are ignored.
        /// </summary>
        private async Task LoadInvoicesAsync(string searchText, CancellationToken token)
        {
            int version = ++_loadVersion;
            Cursor = Cursors.WaitCursor;
            UseWaitCursor = true;
            textBox1.Enabled = false;

            try
            {
                using var ctx = DatabaseService.CreateContext();

                var query = ctx.Invoices.AsNoTracking();
                if (!string.IsNullOrEmpty(searchText))
                    query = query.Where(i => i.CustomerName.Contains(searchText));

                var invoices = await query
                    .OrderByDescending(i => i.Date)
                    .ToListAsync(token);

                if (IsDisposed || token.IsCancellationRequested || version != _loadVersion) return;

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
            catch (OperationCanceledException)
            {
                // A newer load replaced this one.
            }
            catch (ObjectDisposedException)
            {
                // The previous token source was disposed after a newer load replaced it.
            }
            catch (Exception ex)
            {
                if (!IsDisposed && version == _loadVersion)
                {
                    string errorId = AppLog.Error("Loading invoices failed", ex);
                    Dialogs.Show($"Could not load invoices.\n\nError ID: {errorId}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && version == _loadVersion)
                {
                    Cursor = Cursors.Default;
                    UseWaitCursor = false;
                    textBox1.Enabled = true;
                }
            }
        }

        private void DisposeLoadCancellation()
        {
            _loadCts?.Cancel();
            _loadCts?.Dispose();
            _loadCts = null;
        }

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
                    DialogResult browse = Dialogs.Show(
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
        /// Filters invoices by customer name using a parameterised LINQ .Contains().
        /// Debounced 300 ms; queries run async (BUG-022).
        /// </summary>
        // Esc clears the search box and reloads all invoices.
        private void Search_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && textBox1.Text.Length > 0)
            {
                e.SuppressKeyPress = true;
                textBox1.Clear();
            }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            ScheduleLoad(textBox1.Text.Trim());
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            ScheduleLoad(string.Empty);
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}
