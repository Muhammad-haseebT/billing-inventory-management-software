using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class Ledger : UserControl
    {
        private CancellationTokenSource? _loadCts;
        private int _loadVersion;

        public Ledger()
        {
            InitializeComponent();

            Theme.ApplyPage(this);
            Theme.StyleGrid(dataGridView1);
            Theme.AlignRight(dataGridView1, "Column3", "Column4", "Column5", "Column6");
            var ledgerCustomerCol = dataGridView1.Columns["Column2"];
            if (ledgerCustomerCol != null)
            {
                ledgerCustomerCol.MinimumWidth = 200;
                ledgerCustomerCol.FillWeight = 200;
                ledgerCustomerCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                ledgerCustomerCol.ToolTipText = "Customer";
            }
            Theme.StyleSecondaryButton(iconButton1);

            dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            dataGridView1.RowsAdded += (s, e) => UpdateLedgerEmptyState();
            dataGridView1.RowsRemoved += (s, e) => UpdateLedgerEmptyState();

            ApplyDesign();
            Theme.FitHeightToFont(textBox2);
            Theme.FitHeightToFont(textBox3);
            textBox1.KeyDown += Search_KeyDown;
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));
            this.Disposed += (s, e) => DisposeLoadCancellation();
            UpdateLedgerEmptyState();
            _ = LoadInvoicesAsync(string.Empty, CancellationToken.None);
        }

        private void ApplyDesign()
        {
            textBox1.AccessibleName = "Search ledger by customer name";
            textBox2.AccessibleName = "Ledger credit total";
            textBox3.AccessibleName = "Ledger received total";
            iconButton1.AccessibleName = "Clear search";
            dataGridView1.AccessibleName = "Ledger";
        }

        private void UpdateLedgerEmptyState()
        {
            string text = string.IsNullOrWhiteSpace(textBox1.Text)
                ? "No ledger entries yet"
                : "No ledger entries match your search";
            emptyStateLedger.UpdateState(dataGridView1, text);
        }

        private void DataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (columnName != "Column4" && columnName != "Column5" && columnName != "Column6") return;

            if (decimal.TryParse(Convert.ToString(e.Value), out decimal amount))
            {
                e.Value = Theme.Money(amount);
                e.FormattingApplied = true;
            }
        }

        // Esc clears the search box and reloads the full list.
        private void Search_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && textBox1.Text.Length > 0)
            {
                e.SuppressKeyPress = true;
                textBox1.Clear();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ScheduleLoad(textBox1.Text.Trim());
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
        /// Loads invoices with ToListAsync, optionally filtered by customer name prefix.
        /// Grid column mapping: [0]=customer_name, [1]=id, [2]=sale, [3]=receive, [4]=credit.
        /// Search box is disabled while loading; stale results are ignored.
        /// </summary>
        private async Task LoadInvoicesAsync(string customerFilter, CancellationToken token)
        {
            int version = ++_loadVersion;
            Cursor = Cursors.WaitCursor;
            UseWaitCursor = true;
            textBox1.Enabled = false;

            try
            {
                using var ctx = DatabaseService.CreateContext();

                var query = ctx.Invoices.AsNoTracking();
                if (!string.IsNullOrEmpty(customerFilter))
                    query = query.Where(i => i.CustomerName.StartsWith(customerFilter));

                var invoices = await query
                    .OrderByDescending(i => i.Date)
                    .Select(i => new
                    {
                        i.CustomerName,
                        i.Id,
                        i.Sale,
                        i.Receive,
                        i.Credit
                    })
                    .ToListAsync(token);

                if (IsDisposed || token.IsCancellationRequested || version != _loadVersion) return;

                dataGridView1.Rows.Clear();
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
                UpdateLedgerEmptyState();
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
                    string errorId = AppLog.Error("Loading ledger failed", ex);
                    Dialogs.Show($"Could not load the ledger.\n\nError ID: {errorId}", "Error",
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
            if (textBox1.Text.Length > 0)
                textBox1.Clear(); // TextChanged schedules the reload
            else
                ScheduleLoad(string.Empty);
        }
    }
}
