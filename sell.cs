using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfiumViewer;
using Paragraph = iTextSharp.text.Paragraph;
using PdfDocument = PdfiumViewer.PdfDocument;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class sell : UserControl
    {
        public sell()
        {
            InitializeComponent();

            // ── Design system ────────────────────────────────────────────
            Theme.ApplyPage(this);
            Theme.StyleGrid(dataGridView1);
            dataGridView1.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dataGridView1.AlternatingRowsDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dataGridView1.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            Theme.AlignRight(dataGridView1, "Column3", "Column4", "Column6", "Column5");
            Theme.StyleGridLinkButton(Column1, Theme.Danger);
            Theme.StyleGridLinkButton(Column7, Theme.Accent);
            Theme.StylePrimaryButton(btnSell);
            Theme.StylePrimaryButton(iconButton2);
            Theme.StylePrimaryButton(iconButton5);
            Theme.StyleSecondaryButton(iconButton6);
            Theme.StyleSecondaryButton(iconButton1);
            Theme.StyleSecondaryButton(iconButton3);
            Theme.StyleSecondaryButton(iconButton4);

            panelEditBanner.Resize += (s, e) => Theme.ApplyRoundedRegion(panelEditBanner, Theme.CardRadius);
            Theme.ApplyRoundedRegion(panelEditBanner, Theme.CardRadius);

            dataGridView1.RowsAdded += (s, e) => UpdateCartEmptyState();
            dataGridView1.RowsRemoved += (s, e) => UpdateCartEmptyState();

            textBox2.KeyDown += SellInput_KeyDown;
            textBox3.KeyDown += SellInput_KeyDown;
            textBox4.KeyDown += SellInput_KeyDown;

            LoadProductNames();
            LoadInvoiceTypes();

            // Set tooltips
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(iconButton2, "Add item to cart");
            toolTip.SetToolTip(iconButton1, "Reset item fields");
            toolTip.SetToolTip(iconButton3, "Save row changes");
            toolTip.SetToolTip(iconButton4, "Load invoice for editing");
            toolTip.SetToolTip(iconButton5, "Save changes to the loaded invoice");
            toolTip.SetToolTip(iconButton6, "Preview PDF");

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

            _errors = ValidationUi.CreateProvider(this);
            ValidationUi.ClearOnSelect(_errors, comboBox1Host, comboBox1);
            ValidationUi.ClearOnEdit(_errors, textBox1Host, textBox1);
            ValidationUi.ClearOnEdit(_errors, textBox10Host, textBox10);
            ValidationUi.ClearOnEdit(_errors, textBox2Host, textBox2);
            ValidationUi.ClearOnEdit(_errors, textBox3Host, textBox3);
            ValidationUi.ClearOnEdit(_errors, textBox4Host, textBox4);
            ValidationUi.ClearOnEdit(_errors, textBox9Host, textBox9);
            ApplyDesign();

                        try { tableCustomer.RowStyles[2].Height = 60; } catch { }
            UpdateCartEmptyState();
        }

        private void ApplyDesign()
        {
            textBox1.AccessibleName = "Customer name";
            comboBox2.AccessibleName = "Invoice type";
            textBox10.AccessibleName = "Invoice ID";
            iconButton4.AccessibleName = "Load invoice";
            comboBox1.AccessibleName = "Product";
            textBox2.AccessibleName = "Quantity";
            textBox3.AccessibleName = "Retail price";
            textBox4.AccessibleName = "Discount percent";
            textBox5.AccessibleName = "Available stock";
            textBox6.AccessibleName = "Cost price";
            iconButton2.AccessibleName = "Add to cart";
            iconButton3.AccessibleName = "Save row";
            iconButton1.AccessibleName = "Reset item fields";
            dataGridView1.AccessibleName = "Cart items";
            textBox8.AccessibleName = "Total";
            textBox9.AccessibleName = "Received amount";
            btnSell.AccessibleName = "Complete sale";
            iconButton5.AccessibleName = "Save changes";
            iconButton6.AccessibleName = "Preview PDF";
        }

        /// <summary>Triggers the same action as the Sell button (used by the F9 shortcut).</summary>
        public void TriggerCompleteSale()
        {
            if (btnSell.Enabled) btnSell.PerformClick();
        }

        /// <summary>Esc: clears the cart input row and leaves edit-row mode.</summary>
        public void ClearInputRow()
        {
            if (_isSaving) return;
            _errors.Clear();
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            textBox4.Text = "0";
            iconButton2.Enabled = true;
            comboBox1.Enabled = true;
            iconButton3.Enabled = false;
            textBox2.Focus();
        }

        private void UpdateCartEmptyState()
        {
            emptyCart.UpdateState(dataGridView1, "Cart is empty, add an item");
        }

        private void SellInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (iconButton2.Enabled) iconButton2.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                ClearInputRow();
            }
        }

        // ── State ────────────────────────────────────────────────────────────
        decimal _sale   = 0m;
        decimal _profit = 0m;
        string _filePath = string.Empty;
        int    _invoiceId = 0;  // currently active invoice id (for edit mode)
        bool   _isSaving  = false;
        ErrorProvider _errors = null!;
        decimal _editReceived = 0m;
        string _lastPdfError = string.Empty;

        private string ErrorIdSuffix =>
            string.IsNullOrEmpty(_lastPdfError) ? string.Empty : $"\n\nError ID: {_lastPdfError}";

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

                var names = ctx.Products.AsNoTracking()
                    .Where(p => p.Qty > 0)
                    .Select(p => p.Name)
                    .OrderBy(n => n)
                    .ToList();

                foreach (var name in names)
                    comboBox1.Items.Add(name);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading products for sale failed", ex);
                MessageBox.Show($"Could not load products.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Invoice Number ───────────────────────────────────────────────────

        /// <summary>
        /// Gets the next available invoice ID for PDF preview only.
        /// The real create path computes the id inside a locked transaction.
        /// </summary>
        private int GetNextInvoiceNumber()
        {
            using var ctx = DatabaseService.CreateContext();
            return (ctx.Invoices.Max(i => (int?)i.Id) ?? 0) + 1;
        }

        // ── PDF Generation ───────────────────────────────────────────────────

        /// <summary>
        /// Writes the PDF file. Called after the database transaction commits.
        /// Returns true when the file was written.
        /// </summary>
        private bool GenerateInvoice(string customerName, string invoiceType, int invoiceNo)
        {
            _lastPdfError = string.Empty;
            _filePath = SaleService.InvoicePdfPath(invoiceNo);
            string folderPath = Path.GetDirectoryName(_filePath)!;

            Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
            try
            {
                Directory.CreateDirectory(folderPath);
                using var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                AddInvoiceHeader(pdfDoc, invoiceType, invoiceNo, customerName);
                AddInvoiceItemsTable(pdfDoc);

                pdfDoc.Close();
                return true;
            }
            catch (Exception ex)
            {
                if (pdfDoc.IsOpen()) pdfDoc.Close();
                _lastPdfError = AppLog.Error("Invoice PDF generation failed", ex);
                return false;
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

            decimal grandTotal = 0m;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                for (int i = 0; i < dataGridView1.Columns.Count - 2; i++)
                    table.AddCell(row.Cells[i].Value?.ToString() ?? "");

                if (decimal.TryParse(Convert.ToString(row.Cells[4].Value), out decimal lineTotal))
                    grandTotal += Money.Round(lineTotal);
            }

            pdfDoc.Add(table);
            pdfDoc.Add(new Paragraph("Grand Total : " + grandTotal.ToString("0.00")));
        }

        // ── Input helpers ────────────────────────────────────────────────────

        /// <summary>
        /// Reads and validates the cart grid. Recomputes each line total with
        /// the shared money rule (2 decimals, away from zero).
        /// </summary>
        private bool TryReadCart(out List<SaleLineInput> lines)
        {
            lines = new List<SaleLineInput>();

            try
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow || row.Cells[0].Value is null) continue;

                    string productName = row.Cells[0].Value.ToString()!.Trim();
                    if (string.IsNullOrEmpty(productName))
                    {
                        MessageBox.Show("Product name is missing in the cart.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (!int.TryParse(Convert.ToString(row.Cells[1].Value), out int qty) || qty <= 0)
                    {
                        MessageBox.Show($"Quantity for '{productName}' must be a whole number greater than zero.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (!decimal.TryParse(Convert.ToString(row.Cells[2].Value), out decimal price) || price <= 0)
                    {
                        MessageBox.Show($"Retail price for '{productName}' must be a number greater than zero.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (!decimal.TryParse(Convert.ToString(row.Cells[3].Value), out decimal discount)
                        || discount < 0 || discount > 100)
                    {
                        MessageBox.Show($"Discount for '{productName}' must be a number between 0 and 100.",
                            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    decimal lineTotal = Money.LineTotal(qty, price, discount);
                    row.Cells[4].Value = lineTotal;

                    lines.Add(new SaleLineInput
                    {
                        ProductName = productName,
                        Qty = qty,
                        UnitPrice = price,
                        DiscountPercent = discount
                    });
                }
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Reading cart failed", ex);
                MessageBox.Show($"Could not read the cart.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lines.Clear();
                return false;
            }

            if (lines.Count == 0)
            {
                MessageBox.Show("Please add products to sell.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool TryReadReceived(out decimal received)
        {
            received = 0m;
            _errors.SetError(textBox9Host, string.Empty);
            string text = textBox9.Text.Trim();
            if (string.IsNullOrEmpty(text)) return true;

            if (!decimal.TryParse(text, out received))
            {
                _errors.SetError(textBox9Host, "Received amount must be a number.");
                textBox9.Focus();
                return false;
            }

            if (received < 0)
            {
                _errors.SetError(textBox9Host, "Received amount cannot be negative.");
                textBox9.Focus();
                return false;
            }

            if (received != Money.Round(received))
            {
                _errors.SetError(textBox9Host, "Received amount can have at most 2 decimal places.");
                textBox9.Focus();
                return false;
            }

            return true;
        }

        // ── Saving guards and reset ──────────────────────────────────────────

        /// <summary>
        /// Disables Sell, Save Edit, row buttons and inputs while a save is running
        /// (BUG-016). The finally block always calls this with false.
        /// </summary>
        private void SetSaving(bool saving)
        {
            _isSaving = saving;
            btnSell.Enabled = !saving && _invoiceId == 0;
            iconButton5.Enabled = !saving && _invoiceId != 0;
            iconButton2.Enabled = !saving;
            iconButton3.Enabled = false;
            iconButton4.Enabled = !saving;
            dataGridView1.Enabled = !saving;
            textBox1.Enabled = !saving && _invoiceId == 0;
        }

        private bool TrySaveInvoicePath(int invoiceId, string path)
        {
            try
            {
                SaleService.SaveInvoicePath(invoiceId, path);
                _filePath = path;
                return true;
            }
            catch (Exception ex)
            {
                _lastPdfError = AppLog.Error("Saving invoice path failed", ex);
                return false;
            }
        }

        private void ResetAfterSale()
        {
            dataGridView1.Rows.Clear();
            textBox8.Text = "0";
            textBox10.Text = string.Empty;
            _invoiceId = 0;
            _editReceived = 0m;
            panelEditBanner.Visible = false;
            textBox1.Enabled = true;
            LoadProductNames();
            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
                IndChange(comboBox1.SelectedItem!.ToString()!);
            }
            CalcProfit();
        }

        // ── Customer Existence Check ─────────────────────────────────────────

        /// <summary>
        /// Returns true if the caller should continue (new customer, or user confirmed).
        /// </summary>
        private bool CheckCustomerContinue(string customerName)
        {
            using var ctx = DatabaseService.CreateContext();

            // Only warn if this customer already has an invoice dated TODAY
            bool existsToday = ctx.Invoices.AsNoTracking().Any(i =>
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
            if (_isSaving) return;
            _errors.Clear();

            string customerName = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
            {
                _errors.SetError(textBox1Host, "Please enter the customer's name.");
                textBox1.Focus();
                return;
            }

            if (!TryReadCart(out var lines)) return;
            if (!TryReadReceived(out decimal received)) return;

            SetSaving(true);
            try
            {
                if (!CheckCustomerContinue(customerName))
                {
                    textBox1.Focus();
                    return;
                }

                SaleResult result = SaleService.CreateSale(customerName, lines, received);
                _invoiceId = result.InvoiceId;
                _sale = result.Sale;
                _profit = result.Profit;

                // PDF is generated and invoice_path is saved only after the commit.
                string invoiceType = comboBox2.SelectedItem?.ToString() ?? "Estimated Invoice";
                bool pdfOk = GenerateInvoice(customerName, invoiceType, result.InvoiceId)
                             && TrySaveInvoicePath(result.InvoiceId, result.InvoicePath);

                if (!pdfOk)
                {
                    MessageBox.Show($"Sale saved, PDF failed.{ErrorIdSuffix}", "Sale Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    var printChoice = MessageBox.Show(
                        "Sale recorded successfully!\n\nDo you want to print the invoice?",
                        "Print Invoice?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (printChoice == DialogResult.Yes)
                        PrintInvoice();
                }

                ResetAfterSale();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                _lastPdfError = AppLog.Error("Sale save failed", ex);
                MessageBox.Show($"Sale could not be saved. Nothing was changed.{ErrorIdSuffix}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetSaving(false);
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
                string errorId = AppLog.Error("Invoice print failed", ex);
                MessageBox.Show($"The invoice could not be printed.\n\nError ID: {errorId}", "Print Error",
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
                    if (int.TryParse(textBox5.Text, out int currentQty)
                        && int.TryParse(Convert.ToString(row.Cells[1].Value), out int rowQty))
                    {
                        textBox5.Text = (currentQty - rowQty).ToString();
                    }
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
                var product = ctx.Products.AsNoTracking().FirstOrDefault(p => p.Name == productName);

                if (product is not null)
                {
                    textBox5.Text = product.Qty.ToString();     // qty
                    textBox6.Text = product.Price.ToString();   // cost price
                    textBox3.Text = product.Retail.ToString();  // selling/retail price
                }
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading product details failed", ex);
                MessageBox.Show($"Could not load product details.\n\nError ID: {errorId}", "Error",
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
            _errors.Clear();

            if (comboBox1.SelectedItem is null)
            {
                _errors.SetError(comboBox1Host, "Please select a product.");
                comboBox1.Focus();
                return;
            }

            if (string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                if (string.IsNullOrEmpty(textBox2.Text)) _errors.SetError(textBox2Host, "Please fill all fields");
                if (string.IsNullOrEmpty(textBox3.Text)) _errors.SetError(textBox3Host, "Please fill all fields");
                if (string.IsNullOrEmpty(textBox4.Text)) _errors.SetError(textBox4Host, "Please fill all fields");
                (string.IsNullOrEmpty(textBox2.Text) ? textBox2
                    : string.IsNullOrEmpty(textBox3.Text) ? textBox3 : textBox4).Focus();
                return;
            }

            if (!int.TryParse(textBox2.Text.Trim(), out int qty) || qty <= 0)
            {
                _errors.SetError(textBox2Host, "Quantity must be a whole number greater than zero.");
                textBox2.Focus();
                return;
            }

            if (!int.TryParse(textBox5.Text.Trim(), out int availableStock) || qty > availableStock)
            {
                _errors.SetError(textBox2Host, "Quantity is greater than available stock");
                textBox2.Focus();
                return;
            }

            if (!decimal.TryParse(textBox3.Text.Trim(), out decimal unitPrice) || unitPrice <= 0)
            {
                _errors.SetError(textBox3Host, "Price must be a number greater than zero.");
                textBox3.Focus();
                return;
            }

            if (!decimal.TryParse(textBox4.Text.Trim(), out decimal discountPercent)
                || discountPercent < 0 || discountPercent > 100)
            {
                _errors.SetError(textBox4Host, "Discount must be a number between 0 and 100.");
                textBox4.Focus();
                return;
            }

            if (unitPrice != Money.Round(unitPrice))
            {
                _errors.SetError(textBox3Host, "Price can have at most 2 decimal places.");
                textBox3.Focus();
                return;
            }

            if (discountPercent != Money.Round(discountPercent))
            {
                _errors.SetError(textBox4Host, "Discount can have at most 2 decimal places.");
                textBox4.Focus();
                return;
            }

            // If product already in cart, update its row
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value?.ToString() == comboBox1.SelectedItem?.ToString())
                {
                    if (!int.TryParse(Convert.ToString(row.Cells[1].Value), out int prevQty)
                        || !decimal.TryParse(Convert.ToString(row.Cells[2].Value), out decimal oldPrice)
                        || !decimal.TryParse(Convert.ToString(row.Cells[3].Value), out decimal oldDiscount))
                    {
                        MessageBox.Show("The existing cart row has invalid values.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int newQty = prevQty + qty;
                    textBox5.Text = (availableStock - qty).ToString();
                    row.Cells[1].Value = newQty.ToString();
                    row.Cells[4].Value = Money.LineTotal(newQty, oldPrice, oldDiscount);
                    CalcProfit();
                    return;
                }
            }

            // New row
            textBox5.Text = (availableStock - qty).ToString();
            decimal lineTotal = Money.LineTotal(qty, unitPrice, discountPercent);

            dataGridView1.Rows.Add(
                comboBox1.SelectedItem!.ToString(),
                qty.ToString(),
                unitPrice.ToString(),
                discountPercent.ToString(),
                lineTotal);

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
                _profit = 0m;
                _sale = 0m;
                textBox8.Text = "0";
                labelProfitValue.Text = Theme.Money(0m);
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
                var costPrices = ctx.Products.AsNoTracking()
                    .Where(p => productNames.Contains(p.Name))
                    .ToDictionary(p => p.Name, p => p.Price);

                decimal totalCost = 0m, totalSale = 0m;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow || row.Cells[0].Value is null) continue;
                    string name = row.Cells[0].Value.ToString()!;
                    if (!int.TryParse(Convert.ToString(row.Cells[1].Value), out int qty)) continue;
                    if (!decimal.TryParse(Convert.ToString(row.Cells[4].Value), out decimal sale)) continue;

                    if (costPrices.TryGetValue(name, out decimal cost))
                        totalCost += Money.Round(cost * qty);

                    totalSale += Money.Round(sale);
                }

                totalSale = Money.Round(totalSale);
                totalCost = Money.Round(totalCost);

                _sale = totalSale;
                _profit = Money.Round(totalSale - totalCost);
                textBox8.Text = totalSale.ToString("0.00");
                labelProfitValue.Text = Theme.Money(_profit);
                toolTip1.SetToolTip(label8, $"Profit: {_profit:0.00}");
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Calculating cart totals failed", ex);
                MessageBox.Show($"Could not calculate the total.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── DataGridView Events ──────────────────────────────────────────────

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e) { }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isSaving) return;
            if (e.RowIndex < 0) return;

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
            if (_isSaving) return;
            if (comboBox1.SelectedItem is null) return;
            _errors.Clear();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value?.ToString() == comboBox1.SelectedItem?.ToString())
                {
                    if (!int.TryParse(textBox2.Text.Trim(), out int qty) || qty <= 0)
                    {
                        _errors.SetError(textBox2Host, "Quantity must be a whole number greater than zero.");
                        textBox2.Focus();
                        return;
                    }

                    if (!int.TryParse(textBox5.Text.Trim(), out int availableStock) || qty > availableStock)
                    {
                        _errors.SetError(textBox2Host, "Quantity is greater than available stock");
                        textBox2.Focus();
                        return;
                    }

                    if (!decimal.TryParse(textBox3.Text.Trim(), out decimal unitPrice) || unitPrice <= 0)
                    {
                        _errors.SetError(textBox3Host, "Price must be a number greater than zero.");
                        textBox3.Focus();
                        return;
                    }

                    if (!decimal.TryParse(textBox4.Text.Trim(), out decimal discountPercent)
                        || discountPercent < 0 || discountPercent > 100)
                    {
                        _errors.SetError(textBox4Host, "Discount must be a number between 0 and 100.");
                        textBox4.Focus();
                        return;
                    }

                    textBox5.Text = (availableStock - qty).ToString();
                    row.Cells[1].Value = qty.ToString();
                    row.Cells[2].Value = unitPrice.ToString();
                    row.Cells[3].Value = discountPercent.ToString();
                    row.Cells[4].Value = Money.LineTotal(qty, unitPrice, discountPercent);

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
            _errors.Clear();

            if (!int.TryParse(textBox10.Text.Trim(), out int invoiceId) || invoiceId <= 0)
            {
                _errors.SetError(textBox10Host, "Invoice id must be a whole number greater than zero.");
                textBox10.Focus();
                return;
            }

            try
            {
                using var ctx = DatabaseService.CreateContext();

                var invoice = ctx.Invoices.AsNoTracking().FirstOrDefault(i => i.Id == invoiceId);
                if (invoice is null)
                {
                    MessageBox.Show("Invoice not found.", "Invoice Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var details = ctx.InvoiceDetails.AsNoTracking()
                    .Where(d => d.InvoiceId == invoiceId)
                    .ToList();

                dataGridView1.Rows.Clear();
                textBox1.Text = invoice.CustomerName;
                textBox1.Enabled = false; // customer name is locked in edit mode
                textBox9.Text = invoice.Receive.ToString("0.00");
                _editReceived = invoice.Receive;
                _invoiceId = invoiceId;

                foreach (var d in details)
                {
                    dataGridView1.Rows.Add(
                        d.Pname,
                        d.Qty.ToString(),
                        d.Price.ToString(),
                        d.Discount.ToString(),
                        d.Tp.ToString()
                    );
                }

                CalcProfit();
                btnSell.Enabled = false;
                iconButton5.Enabled = true;
                labelEditBanner.Text = $"Editing invoice #{invoiceId}";
                panelEditBanner.Visible = true;
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Loading invoice for edit failed", ex);
                MessageBox.Show($"Could not load the invoice.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Save Edited Invoice (iconButton5) ────────────────────────────────

        private void textBox8_TextChanged(object sender, EventArgs e) { }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;
            if (string.IsNullOrWhiteSpace(textBox10.Text)) return;
            _errors.Clear();

            if (!int.TryParse(textBox10.Text.Trim(), out int invoiceId) || invoiceId <= 0)
            {
                _errors.SetError(textBox10Host, "Invoice id must be a whole number greater than zero.");
                textBox10.Focus();
                return;
            }

            // An empty received box keeps the amount already received.
            if (string.IsNullOrWhiteSpace(textBox9.Text) && _editReceived > 0)
                textBox9.Text = _editReceived.ToString("0.00");

            if (!TryReadCart(out var lines)) return;
            if (!TryReadReceived(out decimal received)) return;

            string customerName = textBox1.Text.Trim();

            SetSaving(true);
            try
            {
                SaleResult result = SaleService.UpdateSale(invoiceId, customerName, lines, received);
                _invoiceId = result.InvoiceId;

                string invoiceType = comboBox2.SelectedItem?.ToString() ?? "Estimated Invoice";
                bool pdfOk = GenerateInvoice(customerName, invoiceType, result.InvoiceId)
                             && TrySaveInvoicePath(result.InvoiceId, result.InvoicePath);

                if (!pdfOk)
                {
                    MessageBox.Show($"Invoice saved, PDF failed.{ErrorIdSuffix}", "Invoice Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    var printChoice = MessageBox.Show(
                        "Invoice saved!\n\nDo you want to print the updated invoice?",
                        "Print Invoice?",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (printChoice == DialogResult.Yes)
                        PrintInvoice();
                }

                ResetAfterSale();
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                _lastPdfError = AppLog.Error("Invoice save failed", ex);
                MessageBox.Show($"Invoice could not be saved. Nothing was changed.{ErrorIdSuffix}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetSaving(false);
            }
        }

        // ── PDF Preview ──────────────────────────────────────────────────────

        private void ShowPDFPreview()
        {
            if (!File.Exists(_filePath))
            {
                MessageBox.Show("Invoice file not found. Cannot preview.", "Preview Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var viewerForm = new UI.PdfViewerForm(_filePath);
                viewerForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("PDF preview failed", ex);
                MessageBox.Show($"Could not open the PDF preview.\n\nError ID: {errorId}",
                    "Preview Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label10_Click(object sender, EventArgs e) { }

        private void label8_Enter(object sender, EventArgs e)
        {
            this.Cursor = Cursors.Default;
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }

        private void iconButton6_Click(object sender, EventArgs e)
        {
            _errors.Clear();
            int previewId;
            if (string.IsNullOrWhiteSpace(textBox10.Text))
            {
                previewId = GetNextInvoiceNumber();
            }
            else if (!int.TryParse(textBox10.Text.Trim(), out previewId) || previewId <= 0)
            {
                _errors.SetError(textBox10Host, "Invoice id must be a whole number greater than zero.");
                textBox10.Focus();
                return;
            }

            string invoiceType = comboBox2.SelectedItem?.ToString() ?? "Estimated Invoice";
            if (GenerateInvoice(textBox1.Text, invoiceType, previewId))
                ShowPDFPreview();
            else
                MessageBox.Show($"Invoice PDF could not be generated.{ErrorIdSuffix}", "Preview Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void textBox9_TextChanged(object sender, EventArgs e) { }
    }
}
