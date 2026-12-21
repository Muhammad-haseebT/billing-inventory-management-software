using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfiumViewer;
using Paragraph = iTextSharp.text.Paragraph;
using PdfDocument = PdfiumViewer.PdfDocument;
using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2
{
    public partial class sell : UserControl
    {
        public sell()
        {
            InitializeComponent();
            LoadProductNames();
            LoadInvoiceTypes();

            // Set tooltips
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton2, "Add Product to Cart");
            toolTip.SetToolTip(iconButton1, "Refresh / Clear Form");
            toolTip.SetToolTip(iconButton3, "Edit Selected Row");
            toolTip.SetToolTip(iconButton4, "Search by Invoice ID");
            toolTip.SetToolTip(iconButton5, "Save Row Edits");
            toolTip.SetToolTip(iconButton6, "Complete Sale (F9/Enter)");

            comboBox1.AutoCompleteMode   = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            DataGridViewButtonColumn editBtn = (DataGridViewButtonColumn)dataGridView1.Columns["Column7"];
            editBtn.Text = "Edit";
            editBtn.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn delBtn = (DataGridViewButtonColumn)dataGridView1.Columns["Column1"];
            delBtn.Text = "Delete";
            delBtn.UseColumnTextForButtonValue = true;

            iconButton3.Enabled = false;

            // ReadOnly columns are applied in sell_Load to ensure columns exist

            toolTip1.SetToolTip(label8, $"Profit: {_profit}");
            iconButton5.Enabled = false;
        }

        // ── State ────────────────────────────────────────────────────────────
        double _sale   = 0;
        double _profit = 0;
        string _filePath = string.Empty;
        int    _invoiceId = 0;  // currently active invoice id (for edit mode)

        // ── Initialization ───────────────────────────────────────────────────

        private void LoadInvoiceTypes()
        {
            comboBox2.Items.Add("Estimated Invoice");
            comboBox2.Items.Add("Company Invoice");
            comboBox2.Items.Add("Proforma Invoice");
            comboBox2.SelectedIndex = 0;
        }

        private void sell_Load(object sender, EventArgs e)
        {
            // Move ReadOnly setup here so columns are guaranteed to exist
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (!(col is DataGridViewButtonColumn))
                    col.ReadOnly = true;
            }
        }

        /// <summary>
        /// Loads all product names with qty > 0 into the combo box.
        /// </summary>
        private void LoadProductNames()
        {
            try
            {
                comboBox1.Items.Clear();
                using var ctx = DatabaseService.CreateContext();

                var names = ctx.Products
                    .Where(p => p.Qty != 0)
                    .Select(p => p.Name)
                    .OrderBy(n => n)
                    .ToList();

                foreach (var name in names)
                    comboBox1.Items.Add(name);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Invoice Number ───────────────────────────────────────────────────

        /// <summary>
        /// Gets the next available invoice ID: MAX(id) + 1.
        /// Returns 1 if no invoices exist yet.
        /// </summary>
        private int GetNextInvoiceNumber()
        {
            using var ctx = DatabaseService.CreateContext();
            return (ctx.Invoices.Max(i => (int?)i.Id) ?? 0) + 1;
        }

        // ── PDF Generation ───────────────────────────────────────────────────

        private void GenerateInvoice(string customerName, string invoiceType, int invoiceNo)
        {
            // Use a portable path instead of a hardcoded drive letter
            string folderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Invoices");
            Directory.CreateDirectory(folderPath);
            _filePath = Path.Combine(folderPath, $"{invoiceNo}.pdf");

            Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
            try
            {
                PdfWriter.GetInstance(pdfDoc, new FileStream(_filePath, FileMode.Create));
                pdfDoc.Open();

                AddInvoiceHeader(pdfDoc, invoiceType, invoiceNo, customerName);
                AddInvoiceItemsTable(pdfDoc);

                pdfDoc.Close();
                MessageBox.Show($"Invoice generated successfully at {_filePath}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating invoice: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddInvoiceHeader(Document pdfDoc, string invoiceType, int invoiceNo, string customerName)
        {
            iTextSharp.text.Font headerFont  = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            iTextSharp.text.Font detailsFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

            Paragraph header = new Paragraph(invoiceType, headerFont)
            {
                Alignment    = Element.ALIGN_CENTER,
                SpacingAfter = 25
            };
            pdfDoc.Add(header);

            if (invoiceType == "Company Invoice")
            {
                pdfDoc.Add(new Paragraph("Invoice Number: " + invoiceNo, detailsFont));
                pdfDoc.Add(new Paragraph("Date: " + DateTime.Now, detailsFont));
                pdfDoc.Add(new Paragraph("Customer Name: " + customerName, detailsFont));
                pdfDoc.Add(new Paragraph("Company Name: PC Emporium Pvt. Ltd.", detailsFont));
                pdfDoc.Add(new Paragraph("Address: midway ,basement,6th road", detailsFont));
                pdfDoc.Add(new Paragraph("Contact: 03039592285", detailsFont));
            }
            else if (invoiceType == "Estimated Invoice")
            {
                pdfDoc.Add(new Paragraph("This is an estimated invoice for reference only.", detailsFont));
            }

            pdfDoc.Add(new Paragraph("\n"));
        }

        private void AddInvoiceItemsTable(Document pdfDoc)
        {
            PdfPTable table = new PdfPTable(dataGridView1.Columns.Count - 2)
            {
                WidthPercentage = 100,
                SpacingBefore   = 10,
                SpacingAfter    = 10
            };

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                if (col.Index < dataGridView1.ColumnCount - 2)
                {
                    table.AddCell(new PdfPCell(new Phrase(col.HeaderText))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY
                    });
                }
            }

            double grandTotal = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                for (int i = 0; i < dataGridView1.Columns.Count - 2; i++)
                    table.AddCell(row.Cells[i].Value?.ToString() ?? "");

                grandTotal += Convert.ToDouble(row.Cells[4].Value);
            }

            pdfDoc.Add(table);
            pdfDoc.Add(new Paragraph("Grand Total : " + grandTotal));
        }

        // ── Database Writes ──────────────────────────────────────────────────

        /// <summary>
        /// Deducts sold quantities from the product table.
        /// </summary>
        private void UpdateStockAfterSale()
        {
            _sale = 0;

            using var ctx = DatabaseService.CreateContext();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string productName = row.Cells[0].Value?.ToString() ?? string.Empty;
                int    quantity    = Convert.ToInt32(row.Cells[1].Value);
                double total       = Convert.ToDouble(row.Cells[4].Value);
                _sale += total;

                var product = ctx.Products.FirstOrDefault(p => p.Name == productName);
                if (product is not null)
                    product.Qty -= quantity;
            }

            ctx.SaveChanges();

            MessageBox.Show("Sale recorded successfully and stock updated.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Upserts the customer record (insert if new, update if existing).
        /// </summary>
        private void UpsertCustomer()
        {
            string customerName = textBox1.Text.Trim();
            double received     = string.IsNullOrWhiteSpace(textBox9.Text) ? 0 : Convert.ToDouble(textBox9.Text);
            double credit       = _sale - received;

            using var ctx = DatabaseService.CreateContext();
            var customer = ctx.Customers.Find(customerName);

            if (customer is null)
            {
                ctx.Customers.Add(new Customer
                {
                    Cname    = customerName,
                    Credit   = (decimal)credit,
                    Recieved = (decimal)received,
                    Sale     = (decimal)_sale
                });
            }
            else
            {
                customer.Credit   += (decimal)credit;
                customer.Recieved += (decimal)received;
                customer.Sale     += (decimal)_sale;
            }

            ctx.SaveChanges();
        }

        /// <summary>
        /// Inserts all detail rows for the current invoice.
        /// </summary>
        private void InsertInvoiceDetails(int invoiceId)
        {
            using var ctx = DatabaseService.CreateContext();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow || row.Cells[0].Value is null) continue;

                ctx.InvoiceDetails.Add(new InvoiceDetail
                {
                    InvoiceId = invoiceId,
                    Pname     = row.Cells[0].Value.ToString()!,
                    Qty       = Convert.ToInt32(row.Cells[1].Value),
                    Price     = Convert.ToDecimal(row.Cells[2].Value),
                    Discount  = Convert.ToDouble(row.Cells[3].Value),
                    Tp        = Convert.ToDecimal(row.Cells[4].Value),
                    Cname     = textBox1.Text.Trim()
                });
            }

            ctx.SaveChanges();
        }

        /// <summary>
        /// Inserts the invoice header row.
        /// </summary>
        private void InsertInvoice(int invoiceId, double profit, double purchase)
        {
            double received = string.IsNullOrWhiteSpace(textBox9.Text) ? 0 : Convert.ToDouble(textBox9.Text);

            using var ctx = DatabaseService.CreateContext();

            ctx.Invoices.Add(new InvoiceRecord
            {
                Id           = invoiceId,
                CustomerName = textBox1.Text.Trim(),
                InvoicePath  = _filePath,
                Date         = DateTime.Now,
                Sale         = (decimal)_sale,
                Profit       = (decimal)profit,
                Loss         = 0,
                Purchase     = (decimal)purchase,
                Receive      = (decimal)received,
                Credit       = (decimal)(_sale - received)
            });

            ctx.SaveChanges();
        }

        // ── Customer Existence Check ─────────────────────────────────────────

        /// <summary>
        /// Returns true if the caller should continue (new customer, or user confirmed).
        /// </summary>
        private bool CheckCustomerContinue(string customerName)
        {
            using var ctx = DatabaseService.CreateContext();

            // Only warn if this customer already has an invoice dated TODAY
            bool existsToday = ctx.Invoices.Any(i =>
                i.CustomerName == customerName &&
                i.Date.Date == DateTime.Today);

            if (existsToday)
            {
                return MessageBox.Show(
                    "This customer already has an invoice today. Do you want to create another one?",
                    "Duplicate Invoice Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)
                    == DialogResult.OK;
            }

            return true;
        }

        // ── Sell Button ──────────────────────────────────────────────────────

        private void btnSell_Click_1(object sender, EventArgs e)
        {
            string customerName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Please enter the customer's name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.Rows.Count == 0 ||
                dataGridView1.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                MessageBox.Show("Please add products to sell.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!CheckCustomerContinue(customerName))
            {
                textBox1.Focus();
                return;
            }

            try
            {
                // Batch-load cost prices for profit calculation
                var productNames = dataGridView1.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow && r.Cells[0].Value is not null)
                    .Select(r => r.Cells[0].Value!.ToString()!)
                    .Distinct()
                    .ToList();

                using var ctx = DatabaseService.CreateContext();
                var costPrices = ctx.Products
                    .Where(p => productNames.Contains(p.Name))
                    .ToDictionary(p => p.Name, p => (double)p.Price);

                double totalPurchase = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow || row.Cells[0].Value is null) continue;
                    string name = row.Cells[0].Value.ToString()!;
                    int    qty  = Convert.ToInt32(row.Cells[1].Value);
                    if (costPrices.TryGetValue(name, out double costPrice))
                        totalPurchase += costPrice * qty;
                }

                double totalSale = dataGridView1.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow && r.Cells[4].Value is not null)
                    .Sum(r => Convert.ToDouble(r.Cells[4].Value));

                int invoiceId = GetNextInvoiceNumber();
                _invoiceId = invoiceId;
                _sale      = totalSale;

                // Generate the PDF invoice file
                GenerateInvoice(customerName, comboBox2.SelectedItem!.ToString()!, invoiceId);

                // ── Save to DB (order matters: customer → invoice → details → stock) ──
                UpsertCustomer();                                              // must exist before invoice FK
                InsertInvoice(invoiceId, totalSale - totalPurchase, totalPurchase);
                InsertInvoiceDetails(invoiceId);
                UpdateStockAfterSale();

                // ── Optional print ───────────────────────────────────────────
                var printChoice = MessageBox.Show(
                    "Sale recorded successfully!\n\nDo you want to print the invoice?",
                    "Print Invoice?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (printChoice == DialogResult.Yes)
                    PrintInvoice();

                // ── Reset UI ─────────────────────────────────────────────────
                dataGridView1.Rows.Clear();
                LoadProductNames();
                if (comboBox1.Items.Count > 0)
                {
                    comboBox1.SelectedIndex = 0;
                    IndChange(comboBox1.SelectedItem!.ToString()!);
                }
            }
            catch (Exception ex)
            {
                // Show inner exception message for EF errors
                string msg = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Error: {msg}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Print ────────────────────────────────────────────────────────────

        private void PrintInvoice()
        {
            if (string.IsNullOrEmpty(_filePath) || !File.Exists(_filePath))
            {
                MessageBox.Show("Invoice file not found. Cannot print.", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var pdfDocument = PdfDocument.Load(_filePath);
                PrintDialog printDialog = new PrintDialog
                {
                    AllowSomePages = true,
                    AllowSelection = true
                };

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    using var printDocument = pdfDocument.CreatePrintDocument();
                    printDocument.PrinterSettings = printDialog.PrinterSettings;
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Print error: {ex.Message}", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Combo / Grid helpers ─────────────────────────────────────────────

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is null) return;

            IndChange(comboBox1.SelectedItem.ToString()!);

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value?.ToString() == comboBox1.SelectedItem.ToString())
                {
                    int currentQty = Convert.ToInt32(textBox5.Text == "" ? "0" : textBox5.Text);
                    textBox5.Text  = (currentQty - Convert.ToInt32(row.Cells[1].Value)).ToString();
                }
            }
        }

        /// <summary>
        /// Populates the product detail text boxes from the DB.
        /// dr column order was: [2]=qty, [3]=price(cost), [4]=retail
        /// </summary>
        private void IndChange(string productName)
        {
            try
            {
                using var ctx = DatabaseService.CreateContext();
                var product = ctx.Products.FirstOrDefault(p => p.Name == productName);

                if (product is not null)
                {
                    textBox5.Text = product.Qty.ToString();     // qty
                    textBox6.Text = product.Price.ToString();   // cost price
                    textBox3.Text = product.Retail.ToString();  // selling/retail price
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void iconButton1_Click_1(object sender, EventArgs e)
        {
            LoadProductNames();
            if (comboBox1.Items.Count > 0)
            {
                if (comboBox1.Text == "") comboBox1.SelectedIndex = 0;
                IndChange(comboBox1.SelectedItem!.ToString()!);
            }

            textBox8.Text = "0";
            textBox5.Text = "0";
            textBox6.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
        }

        // ── Add to Cart ──────────────────────────────────────────────────────

        private void iconButton2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Please fill all fields", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Convert.ToInt32(textBox2.Text) > Convert.ToInt32(textBox5.Text))
            {
                MessageBox.Show("Quantity is greater than available stock", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Convert.ToInt32(textBox2.Text) == 0)
            {
                MessageBox.Show("Quantity cannot be zero", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Convert.ToDouble(textBox3.Text) == 0)
            {
                MessageBox.Show("Price cannot be zero", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If product already in cart, update its row
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value?.ToString() == comboBox1.SelectedItem?.ToString())
                {
                    int prevQty = Convert.ToInt32(row.Cells[1].Value);
                    row.Cells[1].Value = (prevQty + Convert.ToInt32(textBox2.Text)).ToString();

                    if (Convert.ToInt32(textBox5.Text) <= 0)
                    {
                        MessageBox.Show("Quantity is greater than available stock", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        row.Cells[1].Value = prevQty;
                        return;
                    }

                    textBox5.Text = (Convert.ToInt32(textBox5.Text) - Convert.ToInt32(textBox2.Text)).ToString();
                    double total    = Convert.ToDouble(row.Cells[1].Value) * Convert.ToDouble(row.Cells[2].Value);
                    double discount = (Convert.ToDouble(row.Cells[3].Value) / 100) * total;
                    row.Cells[4].Value = total - discount;
                    CalcProfit();
                    return;
                }
            }

            // New row
            try
            {
                textBox5.Text = (Convert.ToInt32(textBox5.Text) - Convert.ToInt32(textBox2.Text)).ToString();
                double total    = Convert.ToDouble(textBox2.Text) * Convert.ToDouble(textBox3.Text);
                double discount = (Convert.ToDouble(textBox4.Text) / 100) * total;

                dataGridView1.Rows.Add(
                    comboBox1.SelectedItem!.ToString(),
                    textBox2.Text,
                    textBox3.Text,
                    textBox4.Text,
                    total - discount);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = string.Empty;
            comboBox1.SelectedIndex = 0;
            textBox5.Text = string.Empty;
            textBox6.Text = string.Empty;
            comboBox1.Focus();
            comboBox1.Text = string.Empty;

            CalcProfit();
        }

        // ── Profit Calculation ───────────────────────────────────────────────

        /// <summary>
        /// Calculates running profit by batch-loading cost prices from the DB.
        /// Avoids the original pattern of opening a new connection per grid row.
        /// </summary>
        private void CalcProfit()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                _profit = 0;
                textBox8.Text = "0";
                toolTip1.SetToolTip(label8, "Profit: 0");
                return;
            }

            try
            {
                var productNames = dataGridView1.Rows
                    .Cast<DataGridViewRow>()
                    .Where(r => !r.IsNewRow && r.Cells[0].Value is not null)
                    .Select(r => r.Cells[0].Value!.ToString()!)
                    .Distinct()
                    .ToList();

                using var ctx = DatabaseService.CreateContext();
                var costPrices = ctx.Products
                    .Where(p => productNames.Contains(p.Name))
                    .ToDictionary(p => p.Name, p => (double)p.Price);

                double totalCost = 0, totalSale = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow || row.Cells[0].Value is null) continue;
                    string name = row.Cells[0].Value.ToString()!;
                    int    qty  = Convert.ToInt32(row.Cells[1].Value);
                    double sale = Convert.ToDouble(row.Cells[4].Value);

                    if (costPrices.TryGetValue(name, out double cost))
                        totalCost += cost * qty;

                    totalSale += sale;
                }

                _profit = totalSale - totalCost;
                textBox8.Text = totalSale.ToString();
                toolTip1.SetToolTip(label8, $"Profit: {_profit}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating profit: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DataGridView Events ──────────────────────────────────────────────

        private void dataGridView1_CellStateChanged(object sender, DataGridViewCellStateChangedEventArgs e) { }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Delete button (column index 5)
            if (e.ColumnIndex == 5)
            {
                dataGridView1.Rows.RemoveAt(e.RowIndex);
                CalcProfit();
            }
            // Edit button (column index 6)
            else if (e.ColumnIndex == 6)
            {
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                comboBox1.SelectedItem = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                iconButton2.Enabled  = false;
                comboBox1.Enabled    = false;
                IndChange(comboBox1.SelectedItem!.ToString()!);
                iconButton3.Enabled  = true;
            }
        }

        private void textBox2_TextChanged_1(object sender, EventArgs e) { }

        // ── Edit Row (iconButton3) ───────────────────────────────────────────

        private void iconButton3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value?.ToString() == comboBox1.SelectedItem?.ToString())
                {
                    if (Convert.ToInt32(textBox2.Text) > Convert.ToInt32(textBox5.Text))
                    {
                        MessageBox.Show("Quantity is greater than available stock", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    textBox5.Text = (Convert.ToInt32(textBox5.Text) - Convert.ToInt32(textBox2.Text)).ToString();
                    row.Cells[1].Value = textBox2.Text;
                    row.Cells[2].Value = textBox3.Text;
                    row.Cells[3].Value = textBox4.Text;

                    double total    = Convert.ToDouble(row.Cells[1].Value) * Convert.ToDouble(row.Cells[2].Value);
                    double discount = (Convert.ToDouble(row.Cells[3].Value) / 100) * total;
                    row.Cells[4].Value = total - discount;

                    CalcProfit();
                    iconButton2.Enabled = true;
                    comboBox1.Enabled   = true;
                    iconButton3.Enabled = false;
                    return;
                }
            }
        }

        // ── Load Existing Invoice (Edit Mode) ────────────────────────────────

        private void iconButton4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox10.Text)) return;

            btnSell.Enabled     = false;
            iconButton5.Enabled = true;
            dataGridView1.Rows.Clear();

            try
            {
                int invoiceId = Convert.ToInt32(textBox10.Text);
                using var ctx = DatabaseService.CreateContext();

                var details = ctx.InvoiceDetails
                    .Where(d => d.InvoiceId == invoiceId)
                    .ToList();

                foreach (var d in details)
                {
                    dataGridView1.Rows.Add(
                        d.Pname,
                        d.Qty.ToString(),
                        d.Price.ToString(),
                        d.Discount.ToString(),
                        d.Tp.ToString()
                    );
                    textBox1.Text = d.Cname;
                }

                CalcProfit();
                btnSell.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading invoice: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Save Edited Invoice (iconButton5) ────────────────────────────────

        private void textBox8_TextChanged(object sender, EventArgs e) { }

        /// <summary>
        /// Restores stock for all items in the old invoice before re-saving.
        /// </summary>
        private void RestoreStockForInvoice(int invoiceId)
        {
            using var ctx = DatabaseService.CreateContext();

            var oldDetails = ctx.InvoiceDetails
                .Where(d => d.InvoiceId == invoiceId)
                .ToList();

            var productNames = oldDetails.Select(d => d.Pname).Distinct().ToList();
            var products     = ctx.Products
                .Where(p => productNames.Contains(p.Name))
                .ToDictionary(p => p.Name);

            foreach (var detail in oldDetails)
            {
                if (products.TryGetValue(detail.Pname, out var product))
                    product.Qty += detail.Qty;
            }

            ctx.SaveChanges();
        }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox10.Text)) return;

            int invoiceId = Convert.ToInt32(textBox10.Text);

            try
            {
                // 1. Restore old stock
                RestoreStockForInvoice(invoiceId);

                // 2. Delete old detail rows (cascade from invoice would handle this,
                //    but we delete directly so we can re-insert with new data)
                using (var ctx = DatabaseService.CreateContext())
                {
                    var oldDetails = ctx.InvoiceDetails
                        .Where(d => d.InvoiceId == invoiceId)
                        .ToList();
                    ctx.InvoiceDetails.RemoveRange(oldDetails);
                    ctx.SaveChanges();
                }

                // 3. Re-insert new detail rows (stock deduction handled separately)
                using (var ctx = DatabaseService.CreateContext())
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow || row.Cells[0].Value is null) continue;

                        string productName = row.Cells[0].Value.ToString()!;
                        int    qty         = Convert.ToInt32(row.Cells[1].Value);

                        ctx.InvoiceDetails.Add(new InvoiceDetail
                        {
                            InvoiceId = invoiceId,
                            Pname     = productName,
                            Qty       = qty,
                            Price     = Convert.ToDecimal(row.Cells[2].Value),
                            Discount  = Convert.ToDouble(row.Cells[3].Value),
                            Tp        = Convert.ToDecimal(row.Cells[4].Value),
                            Cname     = textBox1.Text.Trim()
                        });

                        // Deduct new quantities from stock
                        var product = ctx.Products.FirstOrDefault(p => p.Name == productName);
                        if (product is not null)
                            product.Qty -= qty;
                    }

                    ctx.SaveChanges();
                }

                GenerateInvoice(textBox1.Text, comboBox2.SelectedItem!.ToString()!, invoiceId);

                var printChoice = MessageBox.Show(
                    "Invoice saved!\\n\\nDo you want to print the updated invoice?",
                    "Print Invoice?",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (printChoice == DialogResult.Yes)
                    PrintInvoice();

                dataGridView1.Rows.Clear();
                textBox1.Text   = string.Empty;
                textBox10.Text  = string.Empty;
                textBox8.Text   = "0";
                btnSell.Enabled     = true;
                iconButton5.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── PDF Preview ──────────────────────────────────────────────────────

        private void ShowPDFPreview()
        {
            Form pdfViewerForm = new Form
            {
                Text   = "PDF Preview",
                Width  = 800,
                Height = 600
            };

            var pdfViewer = new PdfViewer { Dock = DockStyle.Fill };
            pdfViewer.Document = PdfDocument.Load(_filePath);
            pdfViewerForm.Controls.Add(pdfViewer);
            pdfViewerForm.ShowDialog();
            pdfViewer.Document.Dispose();
        }

        private void label10_Click(object sender, EventArgs e) { }

        private void label8_Enter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void iconButton6_Click(object sender, EventArgs e)
        {
            int previewId = string.IsNullOrWhiteSpace(textBox10.Text)
                ? GetNextInvoiceNumber()
                : Convert.ToInt32(textBox10.Text);

            GenerateInvoice(textBox1.Text, comboBox2.SelectedItem!.ToString()!, previewId);
            ShowPDFPreview();
        }

        private void textBox9_TextChanged(object sender, EventArgs e) { }
    }
}