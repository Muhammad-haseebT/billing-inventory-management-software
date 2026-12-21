using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class sell
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        private void label9_Click(object sender, EventArgs e)
        {
            // Handle the click event here
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sell));
            tableShell = new TableLayoutPanel();
            panelEditBanner = new Panel();
            labelEditBanner = new Label();
            tableMain = new TableLayoutPanel();
            panel1 = new Panel();
            tableLeft = new TableLayoutPanel();
            cardCustomer = new CardPanel();
            tableCustomer = new TableLayoutPanel();
            label1 = new Label();
            labelInvoiceType = new Label();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            comboBox2 = new ComboBox();
            comboBox2Host = new InputHost(comboBox2);
            panelEditRow = new Panel();
            tableEditRow = new TableLayoutPanel();
            labelEditRowCaption = new Label();
            label11 = new Label();
            textBox10 = new TextBox();
            textBox10Host = new InputHost(textBox10);
            iconButton4 = new FontAwesome.Sharp.IconButton();
            cardAddItem = new CardPanel();
            tableItem = new TableLayoutPanel();
            label2 = new Label();
            comboBox1 = new ComboBox();
            comboBox1Host = new InputHost(comboBox1);
            label6 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label7 = new Label();
            textBox5 = new TextBox();
            textBox5Host = new InputHost(textBox5);
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            textBox3 = new TextBox();
            textBox3Host = new InputHost(textBox3);
            textBox4 = new TextBox();
            textBox4Host = new InputHost(textBox4);
            textBox6 = new TextBox();
            textBox6Host = new InputHost(textBox6);
            tableItemButtons = new TableLayoutPanel();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            iconButton3 = new FontAwesome.Sharp.IconButton();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            labelAddItemHint = new Label();
            panelRight = new Panel();
            tableRight = new TableLayoutPanel();
            cardCart = new CardPanel();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewButtonColumn();
            Column7 = new DataGridViewButtonColumn();
            emptyCart = new EmptyState();
            cardSummary = new CardPanel();
            panel2 = new Panel();
            tableSummary = new TableLayoutPanel();
            label8 = new Label();
            labelProfitValue = new Label();
            label9 = new Label();
            textBox8 = new TextBox();
            textBox8Host = new InputHost(textBox8);
            label10 = new Label();
            textBox9 = new TextBox();
            textBox9Host = new InputHost(textBox9);
            btnSell = new FontAwesome.Sharp.IconButton();
            tableSummaryButtons = new TableLayoutPanel();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            iconButton6 = new FontAwesome.Sharp.IconButton();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            toolTip1 = new ToolTip(components);
            tableShell.SuspendLayout();
            panelEditBanner.SuspendLayout();
            tableMain.SuspendLayout();
            panel1.SuspendLayout();
            tableLeft.SuspendLayout();
            cardCustomer.SuspendLayout();
            cardCustomer.Body.SuspendLayout();
            tableCustomer.SuspendLayout();
            panelEditRow.SuspendLayout();
            tableEditRow.SuspendLayout();
            cardAddItem.SuspendLayout();
            cardAddItem.Body.SuspendLayout();
            tableItem.SuspendLayout();
            tableItemButtons.SuspendLayout();
            panelRight.SuspendLayout();
            tableRight.SuspendLayout();
            cardCart.SuspendLayout();
            cardCart.Body.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            cardSummary.SuspendLayout();
            cardSummary.Body.SuspendLayout();
            panel2.SuspendLayout();
            tableSummary.SuspendLayout();
            tableSummaryButtons.SuspendLayout();
            SuspendLayout();

            // ── Root layout ────────────────────────────────────────────────
            tableShell.BackColor = Theme.PageBg;
            tableShell.ColumnCount = 1;
            tableShell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableShell.Dock = DockStyle.Fill;
            tableShell.Location = new Point(0, 0);
            tableShell.Margin = Padding.Empty;
            tableShell.Name = "tableShell";
            tableShell.RowCount = 2;
            tableShell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableShell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableShell.Size = new Size(1152, 840);
            tableShell.TabIndex = 0;
            tableShell.Controls.Add(panelEditBanner, 0, 0);
            tableShell.Controls.Add(tableMain, 0, 1);

            // ── Edit mode banner ───────────────────────────────────────────
            panelEditBanner.BackColor = Theme.Info;
            panelEditBanner.Dock = DockStyle.Fill;
            panelEditBanner.Location = new Point(0, 0);
            panelEditBanner.Margin = new Padding(0, 0, 0, 12);
            panelEditBanner.Name = "panelEditBanner";
            panelEditBanner.Size = new Size(1152, 40);
            panelEditBanner.TabIndex = 0;
            panelEditBanner.Visible = false;
            panelEditBanner.Controls.Add(labelEditBanner);

            labelEditBanner.AutoSize = false;
            labelEditBanner.BackColor = Theme.Info;
            labelEditBanner.Dock = DockStyle.Fill;
            labelEditBanner.Font = Theme.ButtonFont;
            labelEditBanner.ForeColor = Color.White;
            labelEditBanner.Location = new Point(0, 0);
            labelEditBanner.Name = "labelEditBanner";
            labelEditBanner.Padding = new Padding(14, 0, 0, 0);
            labelEditBanner.Size = new Size(1152, 40);
            labelEditBanner.TabIndex = 0;
            labelEditBanner.Text = "Editing invoice #0";
            labelEditBanner.TextAlign = ContentAlignment.MiddleLeft;

            // ── Two-column POS layout ──────────────────────────────────────
            tableMain.BackColor = Theme.PageBg;
            tableMain.ColumnCount = 2;
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableMain.Dock = DockStyle.Fill;
            tableMain.Location = new Point(0, 52);
            tableMain.Margin = Padding.Empty;
            tableMain.Name = "tableMain";
            tableMain.RowCount = 1;
            tableMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableMain.Size = new Size(1152, 788);
            tableMain.TabIndex = 1;

            // ── LEFT COLUMN ────────────────────────────────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0, 0, 16, 0);
            panel1.Name = "panel1";
            panel1.Controls.Add(tableLeft);
            tableMain.Controls.Add(panel1, 0, 0);

            tableLeft.BackColor = Theme.PageBg;
            tableLeft.ColumnCount = 1;
            tableLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLeft.Dock = DockStyle.Fill;
            tableLeft.Location = new Point(0, 0);
            tableLeft.Margin = Padding.Empty;
            tableLeft.Name = "tableLeft";
            tableLeft.RowCount = 2;
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 206F));
            tableLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLeft.Size = new Size(675, 788);
            tableLeft.TabIndex = 0;
            tableLeft.Controls.Add(cardCustomer, 0, 0);
            tableLeft.Controls.Add(cardAddItem, 0, 1);

            // Customer & Invoice card
            cardCustomer.Dock = DockStyle.Fill;
            cardCustomer.Location = new Point(0, 0);
            cardCustomer.Margin = new Padding(0, 0, 0, 16);
            cardCustomer.Name = "cardCustomer";
            cardCustomer.Size = new Size(675, 190);
            cardCustomer.TabIndex = 0;
            cardCustomer.Title = "Customer & Invoice";
            cardCustomer.Body.Controls.Add(tableCustomer);

            tableCustomer.BackColor = Theme.CardBg;
            tableCustomer.ColumnCount = 2;
            tableCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableCustomer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableCustomer.Dock = DockStyle.Fill;
            tableCustomer.Location = new Point(0, 0);
            tableCustomer.Margin = Padding.Empty;
            tableCustomer.Name = "tableCustomer";
            tableCustomer.RowCount = 3;
            tableCustomer.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableCustomer.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableCustomer.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableCustomer.Size = new Size(643, 134);
            tableCustomer.TabIndex = 0;

            label1.AutoSize = false;
            label1.BackColor = Theme.CardBg;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Theme.TextPrimary;
            label1.Margin = new Padding(0, 0, 8, 0);
            label1.Name = "label1";
            label1.Text = "Customer Name";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            tableCustomer.Controls.Add(label1, 0, 0);

            labelInvoiceType.AutoSize = false;
            labelInvoiceType.BackColor = Theme.CardBg;
            labelInvoiceType.Dock = DockStyle.Fill;
            labelInvoiceType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelInvoiceType.ForeColor = Theme.TextPrimary;
            labelInvoiceType.Margin = new Padding(8, 0, 0, 0);
            labelInvoiceType.Name = "labelInvoiceType";
            labelInvoiceType.Text = "Invoice Type";
            labelInvoiceType.TextAlign = ContentAlignment.MiddleLeft;
            tableCustomer.Controls.Add(labelInvoiceType, 1, 0);

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = Theme.BodyFont;
            textBox1.ForeColor = Theme.TextPrimary;
            textBox1.Location = new Point(10, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Customer name";
            textBox1.Size = new Size(300, 23);
            textBox1.TabIndex = 1;
            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.Dock = DockStyle.Fill;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Margin = new Padding(0, 2, 8, 2);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.TabIndex = 0;
            tableCustomer.Controls.Add(textBox1Host, 0, 1);

            comboBox2.BackColor = Color.White;
            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.Font = Theme.BodyFont;
            comboBox2.ForeColor = Theme.TextPrimary;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(10, 6);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(300, 25);
            comboBox2.TabIndex = 2;
            comboBox2Host.BackColor = Theme.InputBg;
            comboBox2Host.BorderColor = Theme.InputBorder;
            comboBox2Host.CornerRadius = Theme.CardRadius;
            comboBox2Host.Dock = DockStyle.Fill;
            comboBox2Host.FocusColor = Theme.Accent;
            comboBox2Host.Margin = new Padding(8, 2, 0, 2);
            comboBox2Host.Name = "comboBox2Host";
            comboBox2Host.ShowFocusRing = true;
            comboBox2Host.TabIndex = 1;
            tableCustomer.Controls.Add(comboBox2Host, 1, 1);

            panelEditRow.BackColor = Theme.SubtleBg;
            panelEditRow.Dock = DockStyle.Fill;
            panelEditRow.Location = new Point(0, 70);
            panelEditRow.Margin = new Padding(0, 8, 0, 0);
            panelEditRow.Name = "panelEditRow";
            panelEditRow.Padding = new Padding(10, 4, 10, 4);
            panelEditRow.Size = new Size(643, 64);
            panelEditRow.TabIndex = 2;
            panelEditRow.Controls.Add(tableEditRow);
            tableCustomer.Controls.Add(panelEditRow, 0, 2);
            tableCustomer.SetColumnSpan(panelEditRow, 2);

            tableEditRow.BackColor = Theme.SubtleBg;
            tableEditRow.ColumnCount = 3;
            tableEditRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableEditRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableEditRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableEditRow.Dock = DockStyle.Fill;
            tableEditRow.Location = new Point(10, 4);
            tableEditRow.Margin = Padding.Empty;
            tableEditRow.Name = "tableEditRow";
            tableEditRow.RowCount = 2;
            tableEditRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            tableEditRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableEditRow.Size = new Size(623, 56);
            tableEditRow.TabIndex = 0;

            labelEditRowCaption.AutoSize = false;
            labelEditRowCaption.BackColor = Theme.SubtleBg;
            labelEditRowCaption.Dock = DockStyle.Fill;
            labelEditRowCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelEditRowCaption.ForeColor = Theme.TextSecondary;
            labelEditRowCaption.Margin = Padding.Empty;
            labelEditRowCaption.Name = "labelEditRowCaption";
            labelEditRowCaption.Text = "Edit existing invoice";
            labelEditRowCaption.TextAlign = ContentAlignment.MiddleLeft;
            tableEditRow.Controls.Add(labelEditRowCaption, 0, 0);
            tableEditRow.SetColumnSpan(labelEditRowCaption, 3);

            label11.Anchor = AnchorStyles.Left;
            label11.AutoSize = true;
            label11.BackColor = Theme.SubtleBg;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            label11.ForeColor = Theme.TextSecondary;
            label11.Margin = new Padding(0, 0, 8, 0);
            label11.Name = "label11";
            label11.Text = "Invoice ID";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            tableEditRow.Controls.Add(label11, 0, 1);

            textBox10.BackColor = Color.White;
            textBox10.BorderStyle = BorderStyle.None;
            textBox10.Font = Theme.BodyFont;
            textBox10.ForeColor = Theme.TextPrimary;
            textBox10.Location = new Point(10, 6);
            textBox10.Name = "textBox10";
            textBox10.PlaceholderText = "Invoice ID";
            textBox10.Size = new Size(300, 23);
            textBox10.TabIndex = 3;
            textBox10Host.BackColor = Theme.InputBg;
            textBox10Host.BorderColor = Theme.InputBorder;
            textBox10Host.CornerRadius = Theme.CardRadius;
            textBox10Host.Dock = DockStyle.Fill;
            textBox10Host.FocusColor = Theme.Accent;
            textBox10Host.Margin = new Padding(0, 2, 8, 2);
            textBox10Host.Name = "textBox10Host";
            textBox10Host.ShowFocusRing = true;
            textBox10Host.TabIndex = 1;
            tableEditRow.Controls.Add(textBox10Host, 1, 1);

            iconButton4.Cursor = Cursors.Hand;
            iconButton4.Dock = DockStyle.Fill;
            iconButton4.FlatAppearance.BorderSize = 0;
            iconButton4.FlatStyle = FlatStyle.Flat;
            iconButton4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconButton4.IconColor = Theme.TextPrimary;
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.IconSize = 14;
            iconButton4.Margin = Padding.Empty;
            iconButton4.Name = "iconButton4";
            iconButton4.Size = new Size(86, 32);
            iconButton4.TabIndex = 4;
            iconButton4.Text = "Load";
            iconButton4.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton4.UseVisualStyleBackColor = false;
            iconButton4.Click += iconButton4_Click;
            tableEditRow.Controls.Add(iconButton4, 2, 1);

            // Add item card
            cardAddItem.Dock = DockStyle.Fill;
            cardAddItem.Location = new Point(0, 206);
            cardAddItem.Margin = Padding.Empty;
            cardAddItem.Name = "cardAddItem";
            cardAddItem.Size = new Size(675, 582);
            cardAddItem.TabIndex = 1;
            cardAddItem.Title = "Add item";
            cardAddItem.Body.Controls.Add(tableItem);

            tableItem.BackColor = Theme.CardBg;
            tableItem.ColumnCount = 5;
            tableItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tableItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tableItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tableItem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableItem.Dock = DockStyle.Fill;
            tableItem.Location = new Point(0, 0);
            tableItem.Margin = Padding.Empty;
            tableItem.Name = "tableItem";
            tableItem.RowCount = 7;
            tableItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // Product label
            tableItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // Product combo
            tableItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // field labels
            tableItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // field inputs
            tableItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // Add to cart / row / reset buttons
            tableItem.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); // hint
            tableItem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // spacer
            tableItem.Size = new Size(643, 526);
            tableItem.TabIndex = 0;

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Theme.TextPrimary;
            label2.Margin = Padding.Empty;
            label2.Name = "label2";
            label2.Text = "Product";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            tableItem.Controls.Add(label2, 0, 0);
            tableItem.SetColumnSpan(label2, 5);

            comboBox1.BackColor = Color.White;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = Theme.BodyFont;
            comboBox1.ForeColor = Theme.TextPrimary;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(10, 6);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(600, 25);
            comboBox1.TabIndex = 5;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1Host.BackColor = Theme.InputBg;
            comboBox1Host.BorderColor = Theme.InputBorder;
            comboBox1Host.CornerRadius = Theme.CardRadius;
            comboBox1Host.Dock = DockStyle.Fill;
            comboBox1Host.FocusColor = Theme.Accent;
            comboBox1Host.Margin = new Padding(0, 2, 0, 2);
            comboBox1Host.Name = "comboBox1Host";
            comboBox1Host.ShowFocusRing = true;
            comboBox1Host.TabIndex = 2;
            tableItem.Controls.Add(comboBox1Host, 0, 1);
            tableItem.SetColumnSpan(comboBox1Host, 5);

            label6.AutoSize = false;
            label6.BackColor = Theme.CardBg;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = Theme.TextPrimary;
            label6.Margin = new Padding(0, 0, 8, 0);
            label6.Name = "label6";
            label6.Text = "Stock";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            tableItem.Controls.Add(label6, 0, 2);

            label3.AutoSize = false;
            label3.BackColor = Theme.CardBg;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Theme.TextPrimary;
            label3.Margin = new Padding(0, 0, 8, 0);
            label3.Name = "label3";
            label3.Text = "Quantity";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            tableItem.Controls.Add(label3, 1, 2);

            label4.AutoSize = false;
            label4.BackColor = Theme.CardBg;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Theme.TextPrimary;
            label4.Margin = new Padding(0, 0, 8, 0);
            label4.Name = "label4";
            label4.Text = "Retail Price";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            tableItem.Controls.Add(label4, 2, 2);

            label5.AutoSize = false;
            label5.BackColor = Theme.CardBg;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Theme.TextPrimary;
            label5.Margin = new Padding(0, 0, 8, 0);
            label5.Name = "label5";
            label5.Text = "Discount (%)";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            tableItem.Controls.Add(label5, 3, 2);

            label7.AutoSize = false;
            label7.BackColor = Theme.CardBg;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.ForeColor = Theme.TextPrimary;
            label7.Margin = Padding.Empty;
            label7.Name = "label7";
            label7.Text = "Cost price";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            tableItem.Controls.Add(label7, 4, 2);

            // Stock badge (read-only)
            textBox5.BackColor = Theme.AccentSoft;
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBox5.ForeColor = Theme.Accent;
            textBox5.Location = new Point(4, 5);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.TabStop = false;
            textBox5.TextAlign = HorizontalAlignment.Center;
            textBox5Host.BackColor = Theme.AccentSoft;
            textBox5Host.BorderColor = Theme.AccentSoft;
            textBox5Host.CornerRadius = Theme.CardRadius;
            textBox5Host.Dock = DockStyle.Fill;
            textBox5Host.FocusColor = Theme.AccentSoft;
            textBox5Host.Margin = new Padding(0, 4, 8, 2);
            textBox5Host.Name = "textBox5Host";
            textBox5Host.Padding = new Padding(4, 4, 4, 4);
            textBox5Host.ShowFocusRing = false;
            textBox5Host.TabIndex = 3;
            tableItem.Controls.Add(textBox5Host, 0, 3);

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = Theme.BodyFont;
            textBox2.ForeColor = Theme.TextPrimary;
            textBox2.Location = new Point(10, 8);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "0";
            textBox2.Size = new Size(80, 23);
            textBox2.TabIndex = 6;
            textBox2.TextChanged += textBox2_TextChanged_1;
            textBox2Host.BackColor = Theme.InputBg;
            textBox2Host.BorderColor = Theme.InputBorder;
            textBox2Host.CornerRadius = Theme.CardRadius;
            textBox2Host.Dock = DockStyle.Fill;
            textBox2Host.FocusColor = Theme.Accent;
            textBox2Host.Margin = new Padding(0, 2, 8, 2);
            textBox2Host.Name = "textBox2Host";
            textBox2Host.ShowFocusRing = true;
            textBox2Host.TabIndex = 4;
            tableItem.Controls.Add(textBox2Host, 1, 3);

            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = Theme.BodyFont;
            textBox3.ForeColor = Theme.TextPrimary;
            textBox3.Location = new Point(10, 8);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "0.00";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 7;
            textBox3Host.BackColor = Theme.InputBg;
            textBox3Host.BorderColor = Theme.InputBorder;
            textBox3Host.CornerRadius = Theme.CardRadius;
            textBox3Host.Dock = DockStyle.Fill;
            textBox3Host.FocusColor = Theme.Accent;
            textBox3Host.Margin = new Padding(0, 2, 8, 2);
            textBox3Host.Name = "textBox3Host";
            textBox3Host.ShowFocusRing = true;
            textBox3Host.TabIndex = 5;
            tableItem.Controls.Add(textBox3Host, 2, 3);

            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = Theme.BodyFont;
            textBox4.ForeColor = Theme.TextPrimary;
            textBox4.Location = new Point(10, 8);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(70, 23);
            textBox4.TabIndex = 8;
            textBox4.Text = "0";
            textBox4Host.BackColor = Theme.InputBg;
            textBox4Host.BorderColor = Theme.InputBorder;
            textBox4Host.CornerRadius = Theme.CardRadius;
            textBox4Host.Dock = DockStyle.Fill;
            textBox4Host.FocusColor = Theme.Accent;
            textBox4Host.Margin = new Padding(0, 2, 8, 2);
            textBox4Host.Name = "textBox4Host";
            textBox4Host.ShowFocusRing = true;
            textBox4Host.TabIndex = 6;
            tableItem.Controls.Add(textBox4Host, 3, 3);

            // Cost price (read-only, secondary colour)
            textBox6.BackColor = Theme.CardBg;
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Font = Theme.BodyFont;
            textBox6.ForeColor = Theme.TextSecondary;
            textBox6.Location = new Point(10, 8);
            textBox6.Name = "textBox6";
            textBox6.ReadOnly = true;
            textBox6.TabStop = false;
            textBox6.Size = new Size(120, 23);
            textBox6Host.BackColor = Theme.CardBg;
            textBox6Host.Bordered = false;
            textBox6Host.Dock = DockStyle.Fill;
            textBox6Host.Margin = new Padding(0, 2, 0, 2);
            textBox6Host.Name = "textBox6Host";
            textBox6Host.ShowFocusRing = false;
            textBox6Host.TabIndex = 7;
            tableItem.Controls.Add(textBox6Host, 4, 3);

            tableItemButtons.BackColor = Theme.CardBg;
            tableItemButtons.ColumnCount = 3;
            tableItemButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tableItemButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tableItemButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tableItemButtons.Dock = DockStyle.Fill;
            tableItemButtons.Location = new Point(0, 124);
            tableItemButtons.Margin = new Padding(0, 4, 0, 0);
            tableItemButtons.Name = "tableItemButtons";
            tableItemButtons.RowCount = 1;
            tableItemButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableItemButtons.Size = new Size(643, 40);
            tableItemButtons.TabIndex = 1;
            tableItem.Controls.Add(tableItemButtons, 0, 4);
            tableItem.SetColumnSpan(tableItemButtons, 5);

            iconButton2.Cursor = Cursors.Hand;
            iconButton2.Dock = DockStyle.Fill;
            iconButton2.FlatAppearance.BorderSize = 0;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = Theme.ButtonFont;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.ArrowCircleDown;
            iconButton2.IconColor = Color.White;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 16;
            iconButton2.Margin = new Padding(0, 0, 8, 0);
            iconButton2.Name = "iconButton2";
            iconButton2.TabIndex = 9;
            iconButton2.Text = "Add to cart";
            iconButton2.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            tableItemButtons.Controls.Add(iconButton2, 0, 0);

            iconButton3.Cursor = Cursors.Hand;
            iconButton3.Dock = DockStyle.Fill;
            iconButton3.Enabled = false;
            iconButton3.FlatAppearance.BorderSize = 0;
            iconButton3.FlatStyle = FlatStyle.Flat;
            iconButton3.Font = Theme.ButtonFont;
            iconButton3.IconChar = FontAwesome.Sharp.IconChar.Save;
            iconButton3.IconColor = Theme.TextPrimary;
            iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton3.IconSize = 16;
            iconButton3.Margin = new Padding(0, 0, 8, 0);
            iconButton3.Name = "iconButton3";
            iconButton3.TabIndex = 10;
            iconButton3.Text = "Save row";
            iconButton3.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton3.UseVisualStyleBackColor = false;
            iconButton3.Click += iconButton3_Click;
            tableItemButtons.Controls.Add(iconButton3, 1, 0);

            iconButton1.Cursor = Cursors.Hand;
            iconButton1.Dock = DockStyle.Fill;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = Theme.ButtonFont;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton1.IconColor = Theme.TextPrimary;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 16;
            iconButton1.Margin = Padding.Empty;
            iconButton1.Name = "iconButton1";
            iconButton1.TabIndex = 11;
            iconButton1.Text = "Reset";
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click_1;
            tableItemButtons.Controls.Add(iconButton1, 2, 0);

            labelAddItemHint.AutoSize = false;
            labelAddItemHint.BackColor = Theme.CardBg;
            labelAddItemHint.Dock = DockStyle.Fill;
            labelAddItemHint.Font = Theme.SmallFont;
            labelAddItemHint.ForeColor = Theme.TextSecondary;
            labelAddItemHint.Margin = new Padding(0, 4, 0, 0);
            labelAddItemHint.Name = "labelAddItemHint";
            labelAddItemHint.Text = "Press Enter in Quantity, Retail Price or Discount to add the item.";
            labelAddItemHint.TextAlign = ContentAlignment.MiddleLeft;
            tableItem.Controls.Add(labelAddItemHint, 0, 5);
            tableItem.SetColumnSpan(labelAddItemHint, 5);

            // ── RIGHT COLUMN ───────────────────────────────────────────────
            panelRight.BackColor = Theme.PageBg;
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(691, 0);
            panelRight.Margin = Padding.Empty;
            panelRight.Name = "panelRight";
            panelRight.Controls.Add(tableRight);
            tableMain.Controls.Add(panelRight, 1, 0);

            tableRight.BackColor = Theme.PageBg;
            tableRight.ColumnCount = 1;
            tableRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRight.Dock = DockStyle.Fill;
            tableRight.Location = new Point(0, 0);
            tableRight.Margin = Padding.Empty;
            tableRight.Name = "tableRight";
            tableRight.RowCount = 2;
            tableRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableRight.RowStyles.Add(new RowStyle(SizeType.Absolute, 276F));
            tableRight.Size = new Size(461, 788);
            tableRight.TabIndex = 0;
            tableRight.Controls.Add(cardCart, 0, 0);
            tableRight.Controls.Add(cardSummary, 0, 1);

            // Cart card
            cardCart.Dock = DockStyle.Fill;
            cardCart.Location = new Point(0, 0);
            cardCart.Margin = Padding.Empty;
            cardCart.Name = "cardCart";
            cardCart.Size = new Size(461, 512);
            cardCart.TabIndex = 0;
            cardCart.Title = "Cart";
            cardCart.Body.Controls.Add(panel3);

            panel3.BackColor = Theme.CardBg;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 0);
            panel3.Margin = Padding.Empty;
            panel3.Name = "panel3";
            panel3.Padding = Padding.Empty;
            panel3.Size = new Size(429, 460);
            panel3.TabIndex = 1;
            panel3.Controls.Add(emptyCart);
            panel3.Controls.Add(dataGridView1);

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Theme.CardBg;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                Column2, Column3, Column4, Column6, Column5, Column1, Column7
            });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(429, 460);
            dataGridView1.TabIndex = 12;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;

            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 32F;
            Column2.HeaderText = "Item";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;

            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 12F;
            Column3.HeaderText = "Qty";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;

            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 16F;
            Column4.HeaderText = "Price";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;

            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.FillWeight = 20F;
            Column6.HeaderText = "Disc %";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;

            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column5.FillWeight = 20F;
            Column5.HeaderText = "Total";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;

            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Column1.FlatStyle = FlatStyle.Flat;
            Column1.HeaderText = "";
            Column1.Name = "Column1";
            Column1.Resizable = DataGridViewTriState.False;
            Column1.Text = "Delete";
            Column1.Width = 50;

            Column7.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Column7.FlatStyle = FlatStyle.Flat;
            Column7.HeaderText = "";
            Column7.Name = "Column7";
            Column7.Resizable = DataGridViewTriState.False;
            Column7.Text = "Edit";
            Column7.Width = 44;

            emptyCart.Dock = DockStyle.Fill;
            emptyCart.Icon = FontAwesome.Sharp.IconChar.CartShopping;
            emptyCart.Location = new Point(0, 0);
            emptyCart.Name = "emptyCart";
            emptyCart.Size = new Size(429, 460);
            emptyCart.TabIndex = 1;
            emptyCart.Text = "Cart is empty, add an item";
            emptyCart.Visible = false;

            // Summary footer card
            cardSummary.Dock = DockStyle.Fill;
            cardSummary.Location = new Point(0, 512);
            cardSummary.Margin = new Padding(0, 16, 0, 0);
            cardSummary.Name = "cardSummary";
            cardSummary.Size = new Size(461, 260);
            cardSummary.TabIndex = 1;
            cardSummary.Title = "";
            cardSummary.Body.Controls.Add(panel2);

            panel2.BackColor = Theme.CardBg;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Margin = Padding.Empty;
            panel2.Name = "panel2";
            panel2.Padding = Padding.Empty;
            panel2.Size = new Size(429, 228);
            panel2.TabIndex = 8;
            panel2.Paint += panel2_Paint;
            panel2.Controls.Add(tableSummary);

            tableSummary.BackColor = Theme.CardBg;
            tableSummary.ColumnCount = 2;
            tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableSummary.Dock = DockStyle.Fill;
            tableSummary.Location = new Point(0, 0);
            tableSummary.Margin = Padding.Empty;
            tableSummary.Name = "tableSummary";
            tableSummary.RowCount = 6;
            tableSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F)); // Profit
            tableSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // Total
            tableSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // Received label
            tableSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // Received input
            tableSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F)); // Complete Sale
            tableSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // Save changes / Preview
            tableSummary.Size = new Size(429, 228);
            tableSummary.TabIndex = 0;

            label8.Anchor = AnchorStyles.Left;
            label8.AutoSize = true;
            label8.BackColor = Theme.CardBg;
            label8.Font = Theme.BodyFont;
            label8.ForeColor = Theme.TextSecondary;
            label8.Margin = new Padding(0, 0, 12, 0);
            label8.Name = "label8";
            label8.TabIndex = 0;
            label8.Text = "Profit";
            label8.Enter += label8_Enter;
            tableSummary.Controls.Add(label8, 0, 0);

            labelProfitValue.AutoSize = false;
            labelProfitValue.BackColor = Theme.CardBg;
            labelProfitValue.Dock = DockStyle.Fill;
            labelProfitValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelProfitValue.ForeColor = Theme.TextPrimary;
            labelProfitValue.Margin = Padding.Empty;
            labelProfitValue.Name = "labelProfitValue";
            labelProfitValue.Text = "Rs 0.00";
            labelProfitValue.TextAlign = ContentAlignment.MiddleRight;
            tableSummary.Controls.Add(labelProfitValue, 1, 0);

            label9.Anchor = AnchorStyles.Left;
            label9.AutoSize = true;
            label9.BackColor = Theme.CardBg;
            label9.Font = Theme.ButtonFont;
            label9.ForeColor = Theme.TextPrimary;
            label9.Margin = new Padding(0, 0, 12, 0);
            label9.Name = "label9";
            label9.TabIndex = 1;
            label9.Text = "Total";
            label9.Click += label9_Click;
            tableSummary.Controls.Add(label9, 0, 1);

            textBox8.BackColor = Theme.CardBg;
            textBox8.BorderStyle = BorderStyle.None;
            textBox8.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            textBox8.ForeColor = Theme.TextPrimary;
            textBox8.Location = new Point(0, 2);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.TabStop = false;
            textBox8.Text = "0";
            textBox8.TextAlign = HorizontalAlignment.Right;
            textBox8.TextChanged += textBox8_TextChanged;
            textBox8Host.BackColor = Theme.CardBg;
            textBox8Host.Bordered = false;
            textBox8Host.Dock = DockStyle.Fill;
            textBox8Host.Margin = new Padding(0, 2, 0, 2);
            textBox8Host.Name = "textBox8Host";
            textBox8Host.Padding = new Padding(0, 2, 0, 2);
            textBox8Host.ShowFocusRing = false;
            textBox8Host.TabIndex = 2;
            tableSummary.Controls.Add(textBox8Host, 1, 1);

            label10.AutoSize = false;
            label10.BackColor = Theme.CardBg;
            label10.Dock = DockStyle.Fill;
            label10.Font = Theme.BodyFont;
            label10.ForeColor = Theme.TextSecondary;
            label10.Margin = new Padding(0, 4, 0, 0);
            label10.Name = "label10";
            label10.Text = "Received";
            label10.TextAlign = ContentAlignment.MiddleLeft;
            label10.Click += label10_Click;
            tableSummary.Controls.Add(label10, 0, 2);
            tableSummary.SetColumnSpan(label10, 2);

            textBox9.BackColor = Color.White;
            textBox9.BorderStyle = BorderStyle.None;
            textBox9.Font = Theme.BodyFont;
            textBox9.ForeColor = Theme.TextPrimary;
            textBox9.Location = new Point(10, 8);
            textBox9.Name = "textBox9";
            textBox9.PlaceholderText = "0.00";
            textBox9.Size = new Size(380, 23);
            textBox9.TabIndex = 13;
            textBox9.Text = "0";
            textBox9.TextAlign = HorizontalAlignment.Right;
            textBox9.TextChanged += textBox9_TextChanged;
            textBox9Host.BackColor = Theme.InputBg;
            textBox9Host.BorderColor = Theme.InputBorder;
            textBox9Host.CornerRadius = Theme.CardRadius;
            textBox9Host.Dock = DockStyle.Fill;
            textBox9Host.FocusColor = Theme.Accent;
            textBox9Host.Margin = new Padding(0, 2, 0, 6);
            textBox9Host.Name = "textBox9Host";
            textBox9Host.ShowFocusRing = true;
            textBox9Host.TabIndex = 3;
            tableSummary.Controls.Add(textBox9Host, 0, 3);
            tableSummary.SetColumnSpan(textBox9Host, 2);

            btnSell.Cursor = Cursors.Hand;
            btnSell.Dock = DockStyle.Fill;
            btnSell.FlatAppearance.BorderSize = 0;
            btnSell.FlatStyle = FlatStyle.Flat;
            btnSell.Font = Theme.ButtonFont;
            btnSell.IconChar = FontAwesome.Sharp.IconChar.CircleCheck;
            btnSell.IconColor = Color.White;
            btnSell.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSell.IconSize = 18;
            btnSell.ImageAlign = ContentAlignment.MiddleLeft;
            btnSell.Margin = new Padding(0, 4, 0, 8);
            btnSell.Name = "btnSell";
            btnSell.Padding = new Padding(5, 0, 0, 0);
            btnSell.TabIndex = 14;
            btnSell.Text = "Complete Sale (F9)";
            btnSell.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSell.UseVisualStyleBackColor = false;
            btnSell.Click += btnSell_Click_1;
            tableSummary.Controls.Add(btnSell, 0, 4);
            tableSummary.SetColumnSpan(btnSell, 2);

            tableSummaryButtons.BackColor = Theme.CardBg;
            tableSummaryButtons.ColumnCount = 2;
            tableSummaryButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableSummaryButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableSummaryButtons.Dock = DockStyle.Fill;
            tableSummaryButtons.Location = new Point(0, 186);
            tableSummaryButtons.Margin = Padding.Empty;
            tableSummaryButtons.Name = "tableSummaryButtons";
            tableSummaryButtons.RowCount = 1;
            tableSummaryButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableSummaryButtons.Size = new Size(429, 42);
            tableSummaryButtons.TabIndex = 4;
            tableSummary.Controls.Add(tableSummaryButtons, 0, 5);
            tableSummary.SetColumnSpan(tableSummaryButtons, 2);

            iconButton5.Cursor = Cursors.Hand;
            iconButton5.Dock = DockStyle.Fill;
            iconButton5.Enabled = false;
            iconButton5.FlatAppearance.BorderSize = 0;
            iconButton5.FlatStyle = FlatStyle.Flat;
            iconButton5.Font = Theme.ButtonFont;
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.Save;
            iconButton5.IconColor = Color.White;
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.IconSize = 16;
            iconButton5.Margin = new Padding(0, 0, 4, 0);
            iconButton5.Name = "iconButton5";
            iconButton5.TabIndex = 15;
            iconButton5.Text = "Save Changes";
            iconButton5.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton5.UseVisualStyleBackColor = false;
            iconButton5.Click += iconButton5_Click;
            tableSummaryButtons.Controls.Add(iconButton5, 0, 0);

            iconButton6.Cursor = Cursors.Hand;
            iconButton6.Dock = DockStyle.Fill;
            iconButton6.FlatAppearance.BorderSize = 0;
            iconButton6.FlatStyle = FlatStyle.Flat;
            iconButton6.Font = Theme.ButtonFont;
            iconButton6.IconChar = FontAwesome.Sharp.IconChar.Eye;
            iconButton6.IconColor = Theme.TextPrimary;
            iconButton6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton6.IconSize = 16;
            iconButton6.Margin = new Padding(4, 0, 0, 0);
            iconButton6.Name = "iconButton6";
            iconButton6.TabIndex = 16;
            iconButton6.Text = "Preview PDF";
            iconButton6.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton6.UseVisualStyleBackColor = false;
            iconButton6.Click += iconButton6_Click;
            tableSummaryButtons.Controls.Add(iconButton6, 1, 0);

            // ── Other designer components ──────────────────────────────────
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;

            // ── sell ───────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(tableShell);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "sell";
            Padding = new Padding(24);
            Size = new Size(1200, 888);
            Load += sell_Load;

            tableShell.ResumeLayout(false);
            panelEditBanner.ResumeLayout(false);
            tableMain.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLeft.ResumeLayout(false);
            cardCustomer.ResumeLayout(false);
            cardCustomer.Body.ResumeLayout(false);
            tableCustomer.ResumeLayout(false);
            tableCustomer.PerformLayout();
            panelEditRow.ResumeLayout(false);
            tableEditRow.ResumeLayout(false);
            tableEditRow.PerformLayout();
            cardAddItem.ResumeLayout(false);
            cardAddItem.Body.ResumeLayout(false);
            tableItem.ResumeLayout(false);
            tableItemButtons.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            tableRight.ResumeLayout(false);
            cardCart.ResumeLayout(false);
            cardCart.Body.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            cardSummary.ResumeLayout(false);
            cardSummary.Body.ResumeLayout(false);
            panel2.ResumeLayout(false);
            tableSummary.ResumeLayout(false);
            tableSummary.PerformLayout();
            tableSummaryButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableShell;
        private Panel panelEditBanner;
        private Label labelEditBanner;
        private TableLayoutPanel tableMain;
        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private InputHost comboBox2Host;
        private FontAwesome.Sharp.IconButton btnSell;
        private Label label1;
        private Label label2;
        private ComboBox comboBox1;
        private InputHost comboBox1Host;
        private Label label4;
        private Label label3;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TextBox textBox3;
        private InputHost textBox3Host;
        private TextBox textBox4;
        private InputHost textBox4Host;
        private TextBox textBox2;
        private InputHost textBox2Host;
        private Label label5;
        private FontAwesome.Sharp.IconButton iconButton2;
        private TextBox textBox5;
        private InputHost textBox5Host;
        private Label label6;
        private TextBox textBox6;
        private InputHost textBox6Host;
        private Label label7;
        private FontAwesome.Sharp.IconButton iconButton3;
        private DataGridViewButtonColumn Column7;
        private DataGridViewButtonColumn Column1;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column2;
        private DataGridView dataGridView1;
        private Label label8;
        private TextBox textBox8;
        private InputHost textBox8Host;
        private Label label9;
        private TextBox textBox9;
        private InputHost textBox9Host;
        private Label label10;
        private Label label11;
        private FontAwesome.Sharp.IconButton iconButton4;
        private TextBox textBox10;
        private InputHost textBox10Host;
        private FontAwesome.Sharp.IconButton iconButton5;
        private ComboBox comboBox2;
        private Label labelInvoiceType;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private ToolTip toolTip1;
        private FontAwesome.Sharp.IconButton iconButton6;
        private TableLayoutPanel tableLeft;
        private CardPanel cardCustomer;
        private TableLayoutPanel tableCustomer;
        private Panel panelEditRow;
        private TableLayoutPanel tableEditRow;
        private Label labelEditRowCaption;
        private CardPanel cardAddItem;
        private TableLayoutPanel tableItem;
        private TableLayoutPanel tableItemButtons;
        private Label labelAddItemHint;
        private Panel panelRight;
        private TableLayoutPanel tableRight;
        private CardPanel cardCart;
        private EmptyState emptyCart;
        private CardPanel cardSummary;
        private TableLayoutPanel tableSummary;
        private Label labelProfitValue;
        private TableLayoutPanel tableSummaryButtons;
    }
}
