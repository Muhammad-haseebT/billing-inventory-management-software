using WinFormsApp2.Data;

namespace WinFormsApp2
{
    public partial class UserControl2 : UserControl
    {
        public UserControl2()
        {
            InitializeComponent();
            LoadAllData();
            CalculateLumpSum();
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
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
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

                if (products.Count == 0)
                {
                    MessageBox.Show("No Record Found", "Search Result",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    foreach (var p in products)
                        dataGridView1.Rows.Add(p.Id.ToString(), p.Name, p.Qty.ToString(), p.Retail.ToString());
                }

                CalculateLumpSum();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching data: {ex.Message}", "Error",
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

                double totalRetail = 0, totalCost = 0;
                foreach (var p in data)
                {
                    totalRetail += (double)p.Retail * p.Qty;
                    totalCost   += (double)p.Price  * p.Qty;
                }

                textBox2.Text = totalRetail.ToString();
                textBox3.Text = totalCost.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating totals: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_Click(object sender, EventArgs e) { }

        private void iconButton2_Click_1(object sender, EventArgs e)
        {
            LoadAllData();
            CalculateLumpSum();
        }
    }
}
