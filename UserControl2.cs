using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class UserControl2 : UserControl
    {
        private CancellationTokenSource? _loadCts;
        private int _loadVersion;

        public UserControl2()
        {
            InitializeComponent();

            Theme.ApplyPage(this);
            Theme.StyleGrid(dataGridView1);
            Theme.AlignRight(dataGridView1, "Column1", "Column3", "Column4");
            Theme.StyleSecondaryButton(iconButton2);

            // Low stock colouring: qty <= 5 Warning, qty <= 0 Danger (BUG-031 area)
            dataGridView1.CellFormatting += DataGridView1_CellFormatting;

            // Keep the empty state in sync with the rows
            dataGridView1.RowsAdded += (s, e) => UpdateProductEmptyState();
            dataGridView1.RowsRemoved += (s, e) => UpdateProductEmptyState();

            ApplyDesign();
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));
            this.Disposed += (s, e) => DisposeLoadCancellation();
            UpdateProductEmptyState();
            _ = LoadProductsAsync(string.Empty, CancellationToken.None);
        }

        private void ApplyDesign()
        {
            textBox1.AccessibleName = "Search products by name";
            iconButton2.AccessibleName = "Refresh products";
            dataGridView1.AccessibleName = "Products";
        }

        private void DataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dataGridView1.Columns[e.ColumnIndex].Name != "Column3") return;

            if (int.TryParse(Convert.ToString(e.Value), out int qty))
            {
                if (qty <= 0)
                {
                    e.CellStyle!.ForeColor = Theme.Danger;
                    e.CellStyle.SelectionForeColor = Theme.Danger;
                }
                else if (qty <= 5)
                {
                    e.CellStyle!.ForeColor = Theme.Warning;
                    e.CellStyle.SelectionForeColor = Theme.Warning;
                }
            }
        }

        private void UpdateProductEmptyState()
        {
            string text = string.IsNullOrWhiteSpace(textBox1.Text)
                ? "No products yet"
                : "No products match your search";
            emptyStateProducts.UpdateState(dataGridView1, text);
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
                await LoadProductsAsync(searchText, token);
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
        /// Loads products (and their retail/cost totals) with ToListAsync.
        /// Search box is disabled while loading; stale results are ignored.
        /// </summary>
        private async Task LoadProductsAsync(string searchText, CancellationToken token)
        {
            int version = ++_loadVersion;
            Cursor = Cursors.WaitCursor;
            UseWaitCursor = true;
            textBox1.Enabled = false;

            try
            {
                using var ctx = DatabaseService.CreateContext();

                var query = ctx.Products.AsNoTracking();
                if (!string.IsNullOrEmpty(searchText))
                    query = query.Where(p => p.Name.Contains(searchText));

                var products = await query
                    .OrderBy(p => p.Name)
                    .Select(p => new { p.Id, p.Name, p.Qty, p.Retail, p.Price })
                    .ToListAsync(token);

                if (IsDisposed || token.IsCancellationRequested || version != _loadVersion) return;

                dataGridView1.Rows.Clear();
                decimal totalRetail = 0m, totalCost = 0m;
                foreach (var p in products)
                {
                    dataGridView1.Rows.Add(p.Id.ToString(), p.Name, p.Qty.ToString(), p.Retail.ToString());
                    totalRetail += p.Retail * p.Qty;
                    totalCost += p.Price * p.Qty;
                }

                textBox2.Text = totalRetail.ToString("0.00");
                textBox3.Text = totalCost.ToString("0.00");
                UpdateProductEmptyState();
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
                    string errorId = AppLog.Error("Loading products failed", ex);
                    MessageBox.Show($"Could not load products.\n\nError ID: {errorId}", "Error",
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

        private void iconButton1_Click(object sender, EventArgs e) { }

        private void iconButton1_TextChanged(object sender, EventArgs e) { }

        /// <summary>
        /// Filters products by name as the user types (debounced 300 ms).
        /// </summary>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            ScheduleLoad(textBox1.Text.Trim());
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void label3_Click(object sender, EventArgs e) { }

        private void iconButton2_Click_1(object sender, EventArgs e)
        {
            ScheduleLoad(textBox1.Text.Trim());
        }
    }
}
