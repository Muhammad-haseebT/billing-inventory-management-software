using FontAwesome.Sharp;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class overall : UserControl
    {
        private CancellationTokenSource? _loadCts;
        private int _loadVersion;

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

            ApplyDesign();
            Theme.FitHeightToFont(textBox2);
            Theme.FitHeightToFont(textBox3);
            textBox1.KeyDown += Search_KeyDown;
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));
            this.Disposed += (s, e) => DisposeLoadCancellation();
            UpdateCustomerEmptyState();
            _ = LoadAllDataAsync(string.Empty, CancellationToken.None);
        }

        private void ApplyDesign()
        {
            textBox1.AccessibleName = "Search customers by name";
            iconButton2.AccessibleName = "Reload customers";
            dataGridView1.AccessibleName = "Customer ledger";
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
                await LoadAllDataAsync(searchText, token);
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
        /// Loads customers with ToListAsync, optionally filtered by name prefix.
        /// Grid column mapping: [0]=cname, [1]=credit, [2]=recieved.
        /// Search box is disabled while loading; stale results are ignored.
        /// </summary>
        private async Task LoadAllDataAsync(string nameFilter, CancellationToken token)
        {
            int version = ++_loadVersion;
            Cursor = Cursors.WaitCursor;
            UseWaitCursor = true;
            textBox1.Enabled = false;

            try
            {
                using var ctx = DatabaseService.CreateContext();

                var query = ctx.Customers.AsNoTracking();
                if (!string.IsNullOrEmpty(nameFilter))
                    query = query.Where(c => c.Cname.StartsWith(nameFilter));

                var customers = await query
                    .OrderBy(c => c.Cname)
                    .Select(c => new { c.Cname, c.Credit, c.Recieved })
                    .ToListAsync(token);

                if (IsDisposed || token.IsCancellationRequested || version != _loadVersion) return;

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
                    string errorId = AppLog.Error("Loading customer ledger failed", ex);
                    Dialogs.Show($"Could not load the customer ledger.\n\nError ID: {errorId}", "Error",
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

        private void iconButton2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
                textBox1.Clear(); // TextChanged schedules the reload
            else
                ScheduleLoad(string.Empty);
        }
    }
}
