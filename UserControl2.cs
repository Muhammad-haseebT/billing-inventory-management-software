using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class UserControl2 : UserControl
    {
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

            LoadAllData();
            CalculateLumpSum();
            UpdateProductEmptyState();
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
        /// Loads all products into the grid.
        /// Original column mapping: dr[0]=id, dr[1]=name, dr[2]=qty, dr[4]=retail
        /// </summary>
        private void LoadAllData()
        {
            try
            {
                using var ctx = DatabaseService.CreateContext();

                var products = ctx.Products
                    .OrderBy(p => p.Name)
                    .Select(p => new { p.Id, p.Name, p.Qty, p.Retail })
                    .ToList();

                dataGridView1.Rows.Clear();
                foreach (var p in products)
                    dataGridView1.Rows.Add(p.Id.ToString(), p.Name, p.Qty.ToString(), p.Retail.ToString());
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading products failed", ex);
                MessageBox.Show($"Could not load products.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void iconButton1_Click(object sender, EventArgs e) { }

        private void iconButton1_TextChanged(object sender, EventArgs e) { }

        /// <summary>
        /// Filters products by name as the user types.
        /// </summary>
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadAllData();
                CalculateLumpSum();
                UpdateProductEmptyState();
                return;
            }

            try
            {
                using var ctx = DatabaseService.CreateContext();

                var products = ctx.Products
                    .Where(p => p.Name.Contains(searchText))
                    .OrderBy(p => p.Name)
                    .Select(p => new { p.Id, p.Name, p.Qty, p.Retail })
                    .ToList();

                dataGridView1.Rows.Clear();

                foreach (var p in products)
                    dataGridView1.Rows.Add(p.Id.ToString(), p.Name, p.Qty.ToString(), p.Retail.ToString());

                CalculateLumpSum();
                UpdateProductEmptyState();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Searching products failed", ex);
                MessageBox.Show($"Could not search products.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void iconButton2_Click(object sender, EventArgs e) { }

        /// <summary>
        /// Calculates total retail value (qty × retail) and total cost value (qty × price)
        /// for all currently displayed products.
        /// </summary>
        private void CalculateLumpSum()
        {
            string searchText = textBox1.Text.Trim();

            try
            {
                using var ctx = DatabaseService.CreateContext();

                // Match whatever filter is active in the grid
                var query = ctx.Products.AsQueryable();
                if (!string.IsNullOrEmpty(searchText))
                    query = query.Where(p => p.Name.Contains(searchText));

                var data = query.Select(p => new { p.Qty, p.Price, p.Retail }).ToList();

                decimal totalRetail = 0m, totalCost = 0m;
                foreach (var p in data)
                {
                    totalRetail += p.Retail * p.Qty;
                    totalCost += p.Price * p.Qty;
                }

                textBox2.Text = totalRetail.ToString("0.00");
                textBox3.Text = totalCost.ToString("0.00");
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Calculating product totals failed", ex);
                MessageBox.Show($"Could not calculate totals.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void iconButton2_Click_1(object sender, EventArgs e)
        {
            LoadAllData();
            CalculateLumpSum();
            UpdateProductEmptyState();
        }
    }
}
