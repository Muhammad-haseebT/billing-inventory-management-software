using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class UserControl1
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tableRoot = new TableLayoutPanel();
            panel1 = new Panel();
            labelDashboardError = new Label();
            labelSub = new Label();
            label1 = new Label();
            tableKpis = new TableLayoutPanel();
            cardKpiToday = new CardPanel();
            labelTodaySales = new Label();
            labelTodaySalesCaption = new Label();
            iconKpiToday = new FontAwesome.Sharp.IconPictureBox();
            cardKpiCredit = new CardPanel();
            labelOutstandingCredit = new Label();
            labelOutstandingCaption = new Label();
            iconKpiCredit = new FontAwesome.Sharp.IconPictureBox();
            cardKpiStock = new CardPanel();
            labelStockValue = new Label();
            labelStockCaption = new Label();
            iconKpiStock = new FontAwesome.Sharp.IconPictureBox();
            cardKpiLowStock = new CardPanel();
            labelLowStockCount = new Label();
            labelLowStockCaption = new Label();
            iconKpiLowStock = new FontAwesome.Sharp.IconPictureBox();
            tableMid = new TableLayoutPanel();
            cardSalesChart = new CardPanel();
            barChart1 = new BarChart();
            btnRefreshDashboard = new FontAwesome.Sharp.IconButton();
            cardLowStock = new CardPanel();
            panelLowStockScroll = new Panel();
            tableLowStock = new TableLayoutPanel();
            tableBottom = new TableLayoutPanel();
            cardRecent = new CardPanel();
            gridRecentInvoices = new DataGridView();
            ColumnRecentId = new DataGridViewTextBoxColumn();
            ColumnRecentCustomer = new DataGridViewTextBoxColumn();
            ColumnRecentDate = new DataGridViewTextBoxColumn();
            ColumnRecentSale = new DataGridViewTextBoxColumn();
            ColumnRecentCredit = new DataGridViewTextBoxColumn();
            emptyStateRecent = new EmptyState();
            cardTopProducts = new CardPanel();
            gridTopProducts = new DataGridView();
            ColumnTopProduct = new DataGridViewTextBoxColumn();
            ColumnTopQty = new DataGridViewTextBoxColumn();
            ColumnTopRevenue = new DataGridViewTextBoxColumn();
            emptyStateTop = new EmptyState();
            toolTipDashboard = new ToolTip(components);
            tableRoot.SuspendLayout();
            panel1.SuspendLayout();
            tableKpis.SuspendLayout();
            cardKpiToday.SuspendLayout();
            cardKpiToday.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconKpiToday).BeginInit();
            cardKpiCredit.SuspendLayout();
            cardKpiCredit.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconKpiCredit).BeginInit();
            cardKpiStock.SuspendLayout();
            cardKpiStock.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconKpiStock).BeginInit();
            cardKpiLowStock.SuspendLayout();
            cardKpiLowStock.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconKpiLowStock).BeginInit();
            tableMid.SuspendLayout();
            cardSalesChart.SuspendLayout();
            cardSalesChart.Body.SuspendLayout();
            cardLowStock.SuspendLayout();
            cardLowStock.Body.SuspendLayout();
            panelLowStockScroll.SuspendLayout();
            tableBottom.SuspendLayout();
            cardRecent.SuspendLayout();
            cardRecent.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridRecentInvoices).BeginInit();
            cardTopProducts.SuspendLayout();
            cardTopProducts.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTopProducts).BeginInit();
            SuspendLayout();

            // ── Root layout ────────────────────────────────────────────────
            tableRoot.BackColor = Theme.PageBg;
            tableRoot.ColumnCount = 1;
            tableRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableRoot.Dock = DockStyle.Fill;
            tableRoot.Location = new Point(0, 0);
            tableRoot.Margin = Padding.Empty;
            tableRoot.Name = "tableRoot";
            tableRoot.RowCount = 4;
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));  // greeting
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F)); // KPI cards
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));   // chart + low stock
            tableRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));   // recent + top products
            tableRoot.Size = new Size(1152, 840);
            tableRoot.TabIndex = 0;

            // ── Greeting row ───────────────────────────────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Fill;
            panel1.Margin = new Padding(0, 0, 0, 8);
            panel1.Name = "panel1";
            panel1.Controls.Add(labelSub);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(labelDashboardError);

            label1.AutoSize = false;
            label1.BackColor = Theme.PageBg;
            label1.Dock = DockStyle.Top;
            label1.Font = Theme.PageTitleFont;
            label1.ForeColor = Theme.TextPrimary;
            label1.Height = 34;
            label1.Name = "label1";
            label1.TabIndex = 0;
            label1.Text = "Welcome";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;

            labelSub.AutoSize = false;
            labelSub.BackColor = Theme.PageBg;
            labelSub.Dock = DockStyle.Top;
            labelSub.Font = Theme.SmallFont;
            labelSub.ForeColor = Theme.TextSecondary;
            labelSub.Height = 22;
            labelSub.Name = "labelSub";
            labelSub.TabIndex = 1;
            labelSub.Text = "Welcome to PC Emporium Inventory System";
            labelSub.TextAlign = ContentAlignment.MiddleLeft;

            labelDashboardError.AutoSize = false;
            labelDashboardError.BackColor = Theme.PageBg;
            labelDashboardError.Dock = DockStyle.Right;
            labelDashboardError.Font = Theme.SmallFont;
            labelDashboardError.ForeColor = Theme.Danger;
            labelDashboardError.Name = "labelDashboardError";
            labelDashboardError.Text = "Could not load dashboard data.";
            labelDashboardError.TextAlign = ContentAlignment.MiddleRight;
            labelDashboardError.Visible = false;
            labelDashboardError.Width = 260;

            tableRoot.Controls.Add(panel1, 0, 0);

            // ── KPI cards ──────────────────────────────────────────────────
            tableKpis.BackColor = Theme.PageBg;
            tableKpis.ColumnCount = 4;
            tableKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableKpis.Dock = DockStyle.Fill;
            tableKpis.Margin = new Padding(0, 0, 0, 12);
            tableKpis.Name = "tableKpis";
            tableKpis.RowCount = 1;
            tableKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableKpis.Size = new Size(1152, 100);
            tableKpis.TabIndex = 1;
            tableRoot.Controls.Add(tableKpis, 0, 1);

            // KPI 1 - Today's Sales
            cardKpiToday.Dock = DockStyle.Fill;
            cardKpiToday.Margin = new Padding(0, 0, 16, 0);
            cardKpiToday.Name = "cardKpiToday";
            cardKpiToday.Padding = new Padding(16, 12, 16, 12);
            cardKpiToday.Size = new Size(276, 100);
            cardKpiToday.Title = "";
            cardKpiToday.Body.Controls.Add(labelTodaySales);
            cardKpiToday.Body.Controls.Add(labelTodaySalesCaption);
            cardKpiToday.Body.Controls.Add(iconKpiToday);
            tableKpis.Controls.Add(cardKpiToday, 0, 0);

            iconKpiToday.BackColor = Theme.CardBg;
            iconKpiToday.IconChar = FontAwesome.Sharp.IconChar.SackDollar;
            iconKpiToday.IconColor = Theme.Accent;
            iconKpiToday.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconKpiToday.IconSize = 28;
            iconKpiToday.Location = new Point(0, 6);
            iconKpiToday.Name = "iconKpiToday";
            iconKpiToday.Size = new Size(36, 36);
            iconKpiToday.SizeMode = PictureBoxSizeMode.CenterImage;
            iconKpiToday.TabIndex = 0;
            iconKpiToday.TabStop = false;

            labelTodaySalesCaption.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTodaySalesCaption.AutoSize = false;
            labelTodaySalesCaption.BackColor = Theme.CardBg;
            labelTodaySalesCaption.Font = Theme.SmallFont;
            labelTodaySalesCaption.ForeColor = Theme.TextSecondary;
            labelTodaySalesCaption.Location = new Point(44, 4);
            labelTodaySalesCaption.Name = "labelTodaySalesCaption";
            labelTodaySalesCaption.Size = new Size(200, 18);
            labelTodaySalesCaption.TabIndex = 1;
            labelTodaySalesCaption.Text = "Today's Sales";
            labelTodaySalesCaption.TextAlign = ContentAlignment.MiddleLeft;

            labelTodaySales.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTodaySales.AutoSize = false;
            labelTodaySales.BackColor = Theme.CardBg;
            labelTodaySales.Font = Theme.KpiFont;
            labelTodaySales.ForeColor = Theme.TextPrimary;
            labelTodaySales.Location = new Point(44, 22);
            labelTodaySales.Name = "labelTodaySales";
            labelTodaySales.Size = new Size(200, 40);
            labelTodaySales.TabIndex = 2;
            labelTodaySales.Text = "Rs 0.00";
            labelTodaySales.TextAlign = ContentAlignment.MiddleLeft;

            // KPI 2 - Outstanding Credit
            cardKpiCredit.Dock = DockStyle.Fill;
            cardKpiCredit.Margin = new Padding(0, 0, 16, 0);
            cardKpiCredit.Name = "cardKpiCredit";
            cardKpiCredit.Padding = new Padding(16, 12, 16, 12);
            cardKpiCredit.Size = new Size(276, 100);
            cardKpiCredit.Title = "";
            cardKpiCredit.Body.Controls.Add(labelOutstandingCredit);
            cardKpiCredit.Body.Controls.Add(labelOutstandingCaption);
            cardKpiCredit.Body.Controls.Add(iconKpiCredit);
            tableKpis.Controls.Add(cardKpiCredit, 1, 0);

            iconKpiCredit.BackColor = Theme.CardBg;
            iconKpiCredit.IconChar = FontAwesome.Sharp.IconChar.HandHoldingDollar;
            iconKpiCredit.IconColor = Theme.Info;
            iconKpiCredit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconKpiCredit.IconSize = 28;
            iconKpiCredit.Location = new Point(0, 6);
            iconKpiCredit.Name = "iconKpiCredit";
            iconKpiCredit.Size = new Size(36, 36);
            iconKpiCredit.SizeMode = PictureBoxSizeMode.CenterImage;
            iconKpiCredit.TabIndex = 0;
            iconKpiCredit.TabStop = false;

            labelOutstandingCaption.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelOutstandingCaption.AutoSize = false;
            labelOutstandingCaption.BackColor = Theme.CardBg;
            labelOutstandingCaption.Font = Theme.SmallFont;
            labelOutstandingCaption.ForeColor = Theme.TextSecondary;
            labelOutstandingCaption.Location = new Point(44, 4);
            labelOutstandingCaption.Name = "labelOutstandingCaption";
            labelOutstandingCaption.Size = new Size(200, 18);
            labelOutstandingCaption.TabIndex = 1;
            labelOutstandingCaption.Text = "Outstanding Credit";
            labelOutstandingCaption.TextAlign = ContentAlignment.MiddleLeft;

            labelOutstandingCredit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelOutstandingCredit.AutoSize = false;
            labelOutstandingCredit.BackColor = Theme.CardBg;
            labelOutstandingCredit.Font = Theme.KpiFont;
            labelOutstandingCredit.ForeColor = Theme.TextPrimary;
            labelOutstandingCredit.Location = new Point(44, 22);
            labelOutstandingCredit.Name = "labelOutstandingCredit";
            labelOutstandingCredit.Size = new Size(200, 40);
            labelOutstandingCredit.TabIndex = 2;
            labelOutstandingCredit.Text = "Rs 0.00";
            labelOutstandingCredit.TextAlign = ContentAlignment.MiddleLeft;

            // KPI 3 - Stock Value
            cardKpiStock.Dock = DockStyle.Fill;
            cardKpiStock.Margin = new Padding(0, 0, 16, 0);
            cardKpiStock.Name = "cardKpiStock";
            cardKpiStock.Padding = new Padding(16, 12, 16, 12);
            cardKpiStock.Size = new Size(276, 100);
            cardKpiStock.Title = "";
            cardKpiStock.Body.Controls.Add(labelStockValue);
            cardKpiStock.Body.Controls.Add(labelStockCaption);
            cardKpiStock.Body.Controls.Add(iconKpiStock);
            tableKpis.Controls.Add(cardKpiStock, 2, 0);

            iconKpiStock.BackColor = Theme.CardBg;
            iconKpiStock.IconChar = FontAwesome.Sharp.IconChar.Boxes;
            iconKpiStock.IconColor = Theme.Success;
            iconKpiStock.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconKpiStock.IconSize = 28;
            iconKpiStock.Location = new Point(0, 6);
            iconKpiStock.Name = "iconKpiStock";
            iconKpiStock.Size = new Size(36, 36);
            iconKpiStock.SizeMode = PictureBoxSizeMode.CenterImage;
            iconKpiStock.TabIndex = 0;
            iconKpiStock.TabStop = false;

            labelStockCaption.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelStockCaption.AutoSize = false;
            labelStockCaption.BackColor = Theme.CardBg;
            labelStockCaption.Font = Theme.SmallFont;
            labelStockCaption.ForeColor = Theme.TextSecondary;
            labelStockCaption.Location = new Point(44, 4);
            labelStockCaption.Name = "labelStockCaption";
            labelStockCaption.Size = new Size(200, 18);
            labelStockCaption.TabIndex = 1;
            labelStockCaption.Text = "Stock Value";
            labelStockCaption.TextAlign = ContentAlignment.MiddleLeft;

            labelStockValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelStockValue.AutoSize = false;
            labelStockValue.BackColor = Theme.CardBg;
            labelStockValue.Font = Theme.KpiFont;
            labelStockValue.ForeColor = Theme.TextPrimary;
            labelStockValue.Location = new Point(44, 22);
            labelStockValue.Name = "labelStockValue";
            labelStockValue.Size = new Size(200, 40);
            labelStockValue.TabIndex = 2;
            labelStockValue.Text = "Rs 0.00";
            labelStockValue.TextAlign = ContentAlignment.MiddleLeft;

            // KPI 4 - Low Stock Items
            cardKpiLowStock.Dock = DockStyle.Fill;
            cardKpiLowStock.Margin = Padding.Empty;
            cardKpiLowStock.Name = "cardKpiLowStock";
            cardKpiLowStock.Padding = new Padding(16, 12, 16, 12);
            cardKpiLowStock.Size = new Size(276, 100);
            cardKpiLowStock.Title = "";
            cardKpiLowStock.Body.Controls.Add(labelLowStockCount);
            cardKpiLowStock.Body.Controls.Add(labelLowStockCaption);
            cardKpiLowStock.Body.Controls.Add(iconKpiLowStock);
            tableKpis.Controls.Add(cardKpiLowStock, 3, 0);

            iconKpiLowStock.BackColor = Theme.CardBg;
            iconKpiLowStock.IconChar = FontAwesome.Sharp.IconChar.TriangleExclamation;
            iconKpiLowStock.IconColor = Theme.Danger;
            iconKpiLowStock.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconKpiLowStock.IconSize = 28;
            iconKpiLowStock.Location = new Point(0, 6);
            iconKpiLowStock.Name = "iconKpiLowStock";
            iconKpiLowStock.Size = new Size(36, 36);
            iconKpiLowStock.SizeMode = PictureBoxSizeMode.CenterImage;
            iconKpiLowStock.TabIndex = 0;
            iconKpiLowStock.TabStop = false;

            labelLowStockCaption.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelLowStockCaption.AutoSize = false;
            labelLowStockCaption.BackColor = Theme.CardBg;
            labelLowStockCaption.Font = Theme.SmallFont;
            labelLowStockCaption.ForeColor = Theme.TextSecondary;
            labelLowStockCaption.Location = new Point(44, 4);
            labelLowStockCaption.Name = "labelLowStockCaption";
            labelLowStockCaption.Size = new Size(200, 18);
            labelLowStockCaption.TabIndex = 1;
            labelLowStockCaption.Text = "Low Stock Items";
            labelLowStockCaption.TextAlign = ContentAlignment.MiddleLeft;

            labelLowStockCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelLowStockCount.AutoSize = false;
            labelLowStockCount.BackColor = Theme.CardBg;
            labelLowStockCount.Font = Theme.KpiFont;
            labelLowStockCount.ForeColor = Theme.TextPrimary;
            labelLowStockCount.Location = new Point(44, 22);
            labelLowStockCount.Name = "labelLowStockCount";
            labelLowStockCount.Size = new Size(200, 40);
            labelLowStockCount.TabIndex = 2;
            labelLowStockCount.Text = "0";
            labelLowStockCount.TextAlign = ContentAlignment.MiddleLeft;

            // ── Middle row: 7-day chart + low stock ────────────────────────
            tableMid.BackColor = Theme.PageBg;
            tableMid.ColumnCount = 2;
            tableMid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableMid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableMid.Dock = DockStyle.Fill;
            tableMid.Margin = new Padding(0, 0, 0, 12);
            tableMid.Name = "tableMid";
            tableMid.RowCount = 1;
            tableMid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableMid.TabIndex = 2;
            tableRoot.Controls.Add(tableMid, 0, 2);

            cardSalesChart.Dock = DockStyle.Fill;
            cardSalesChart.Margin = new Padding(0, 0, 16, 0);
            cardSalesChart.Name = "cardSalesChart";
            cardSalesChart.Size = new Size(400, 200);
            cardSalesChart.Title = "Sales - last 7 days";
            cardSalesChart.Body.Controls.Add(barChart1);
            cardSalesChart.AddHeaderControl(btnRefreshDashboard);
            tableMid.Controls.Add(cardSalesChart, 0, 0);

            barChart1.BackColor = Theme.CardBg;
            barChart1.Dock = DockStyle.Fill;
            barChart1.Location = new Point(0, 0);
            barChart1.Name = "barChart1";
            barChart1.Size = new Size(400, 160);
            barChart1.TabIndex = 0;

            btnRefreshDashboard.Cursor = Cursors.Hand;
            btnRefreshDashboard.FlatStyle = FlatStyle.Flat;
            btnRefreshDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshDashboard.ForeColor = Theme.TextPrimary;
            btnRefreshDashboard.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            btnRefreshDashboard.IconColor = Theme.TextPrimary;
            btnRefreshDashboard.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnRefreshDashboard.IconSize = 14;
            btnRefreshDashboard.Margin = Padding.Empty;
            btnRefreshDashboard.Name = "btnRefreshDashboard";
            btnRefreshDashboard.Size = new Size(92, 30);
            btnRefreshDashboard.TabIndex = 0;
            btnRefreshDashboard.Text = "Refresh";
            btnRefreshDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefreshDashboard.UseVisualStyleBackColor = false;
            btnRefreshDashboard.Click += btnRefreshDashboard_Click;

            cardLowStock.Dock = DockStyle.Fill;
            cardLowStock.Margin = Padding.Empty;
            cardLowStock.Name = "cardLowStock";
            cardLowStock.Size = new Size(300, 200);
            cardLowStock.Title = "Low Stock";
            cardLowStock.Body.Controls.Add(panelLowStockScroll);
            tableMid.Controls.Add(cardLowStock, 1, 0);

            panelLowStockScroll.AutoScroll = true;
            panelLowStockScroll.BackColor = Theme.CardBg;
            panelLowStockScroll.Dock = DockStyle.Fill;
            panelLowStockScroll.Location = new Point(0, 0);
            panelLowStockScroll.Name = "panelLowStockScroll";
            panelLowStockScroll.Controls.Add(tableLowStock);

            tableLowStock.AutoSize = true;
            tableLowStock.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLowStock.BackColor = Theme.CardBg;
            tableLowStock.ColumnCount = 2;
            tableLowStock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLowStock.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLowStock.Dock = DockStyle.Top;
            tableLowStock.Location = new Point(0, 0);
            tableLowStock.Margin = Padding.Empty;
            tableLowStock.Name = "tableLowStock";
            tableLowStock.RowCount = 0;
            tableLowStock.Size = new Size(300, 0);
            tableLowStock.TabIndex = 0;

            // ── Bottom row: recent invoices + top products ─────────────────
            tableBottom.BackColor = Theme.PageBg;
            tableBottom.ColumnCount = 2;
            tableBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableBottom.Dock = DockStyle.Fill;
            tableBottom.Margin = Padding.Empty;
            tableBottom.Name = "tableBottom";
            tableBottom.RowCount = 1;
            tableBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableBottom.TabIndex = 3;
            tableRoot.Controls.Add(tableBottom, 0, 3);

            cardRecent.Dock = DockStyle.Fill;
            cardRecent.Margin = new Padding(0, 0, 16, 0);
            cardRecent.Name = "cardRecent";
            cardRecent.Size = new Size(400, 200);
            cardRecent.Title = "Recent Invoices";
            cardRecent.Body.Controls.Add(emptyStateRecent);
            cardRecent.Body.Controls.Add(gridRecentInvoices);
            tableBottom.Controls.Add(cardRecent, 0, 0);

            gridRecentInvoices.AllowUserToAddRows = false;
            gridRecentInvoices.AllowUserToDeleteRows = false;
            gridRecentInvoices.BackgroundColor = Theme.CardBg;
            gridRecentInvoices.BorderStyle = BorderStyle.None;
            gridRecentInvoices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridRecentInvoices.Columns.AddRange(new DataGridViewColumn[]
            {
                ColumnRecentId, ColumnRecentCustomer, ColumnRecentDate, ColumnRecentSale, ColumnRecentCredit
            });
            gridRecentInvoices.Dock = DockStyle.Fill;
            gridRecentInvoices.Location = new Point(0, 0);
            gridRecentInvoices.Name = "gridRecentInvoices";
            gridRecentInvoices.ReadOnly = true;
            gridRecentInvoices.RowHeadersVisible = false;
            gridRecentInvoices.RowTemplate.Height = 36;
            gridRecentInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridRecentInvoices.Size = new Size(400, 160);
            gridRecentInvoices.TabIndex = 0;

            ColumnRecentId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRecentId.FillWeight = 12F;
            ColumnRecentId.HeaderText = "ID";
            ColumnRecentId.Name = "ColumnRecentId";
            ColumnRecentId.ReadOnly = true;

            ColumnRecentCustomer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRecentCustomer.FillWeight = 34F;
            ColumnRecentCustomer.HeaderText = "Customer";
            ColumnRecentCustomer.Name = "ColumnRecentCustomer";
            ColumnRecentCustomer.ReadOnly = true;

            ColumnRecentDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRecentDate.FillWeight = 22F;
            ColumnRecentDate.HeaderText = "Date";
            ColumnRecentDate.Name = "ColumnRecentDate";
            ColumnRecentDate.ReadOnly = true;

            ColumnRecentSale.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRecentSale.FillWeight = 18F;
            ColumnRecentSale.HeaderText = "Sale";
            ColumnRecentSale.Name = "ColumnRecentSale";
            ColumnRecentSale.ReadOnly = true;

            ColumnRecentCredit.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnRecentCredit.FillWeight = 14F;
            ColumnRecentCredit.HeaderText = "Credit";
            ColumnRecentCredit.Name = "ColumnRecentCredit";
            ColumnRecentCredit.ReadOnly = true;

            emptyStateRecent.Dock = DockStyle.Fill;
            emptyStateRecent.Location = new Point(0, 0);
            emptyStateRecent.Name = "emptyStateRecent";
            emptyStateRecent.Size = new Size(400, 160);
            emptyStateRecent.TabIndex = 1;
            emptyStateRecent.Text = "No invoices yet";
            emptyStateRecent.Visible = false;

            cardTopProducts.Dock = DockStyle.Fill;
            cardTopProducts.Margin = Padding.Empty;
            cardTopProducts.Name = "cardTopProducts";
            cardTopProducts.Size = new Size(300, 200);
            cardTopProducts.Title = "Top Products - 30 days";
            cardTopProducts.Body.Controls.Add(emptyStateTop);
            cardTopProducts.Body.Controls.Add(gridTopProducts);
            tableBottom.Controls.Add(cardTopProducts, 1, 0);

            gridTopProducts.AllowUserToAddRows = false;
            gridTopProducts.AllowUserToDeleteRows = false;
            gridTopProducts.BackgroundColor = Theme.CardBg;
            gridTopProducts.BorderStyle = BorderStyle.None;
            gridTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            gridTopProducts.Columns.AddRange(new DataGridViewColumn[]
            {
                ColumnTopProduct, ColumnTopQty, ColumnTopRevenue
            });
            gridTopProducts.Dock = DockStyle.Fill;
            gridTopProducts.Location = new Point(0, 0);
            gridTopProducts.Name = "gridTopProducts";
            gridTopProducts.ReadOnly = true;
            gridTopProducts.RowHeadersVisible = false;
            gridTopProducts.RowTemplate.Height = 36;
            gridTopProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTopProducts.Size = new Size(300, 160);
            gridTopProducts.TabIndex = 0;

            ColumnTopProduct.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTopProduct.FillWeight = 46F;
            ColumnTopProduct.HeaderText = "Product";
            ColumnTopProduct.Name = "ColumnTopProduct";
            ColumnTopProduct.ReadOnly = true;

            ColumnTopQty.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTopQty.FillWeight = 20F;
            ColumnTopQty.HeaderText = "Qty Sold";
            ColumnTopQty.Name = "ColumnTopQty";
            ColumnTopQty.ReadOnly = true;

            ColumnTopRevenue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColumnTopRevenue.FillWeight = 34F;
            ColumnTopRevenue.HeaderText = "Revenue";
            ColumnTopRevenue.Name = "ColumnTopRevenue";
            ColumnTopRevenue.ReadOnly = true;

            emptyStateTop.Dock = DockStyle.Fill;
            emptyStateTop.Location = new Point(0, 0);
            emptyStateTop.Name = "emptyStateTop";
            emptyStateTop.Size = new Size(300, 160);
            emptyStateTop.TabIndex = 1;
            emptyStateTop.Text = "No sales in the last 30 days";
            emptyStateTop.Visible = false;

            // ── UserControl1 ───────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(tableRoot);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "UserControl1";
            Padding = new Padding(24);
            Size = new Size(1200, 888);
            Load += UserControl1_Load;

            tableRoot.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableKpis.ResumeLayout(false);
            cardKpiToday.ResumeLayout(false);
            cardKpiToday.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconKpiToday).EndInit();
            cardKpiCredit.ResumeLayout(false);
            cardKpiCredit.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconKpiCredit).EndInit();
            cardKpiStock.ResumeLayout(false);
            cardKpiStock.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconKpiStock).EndInit();
            cardKpiLowStock.ResumeLayout(false);
            cardKpiLowStock.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconKpiLowStock).EndInit();
            tableMid.ResumeLayout(false);
            cardSalesChart.ResumeLayout(false);
            cardSalesChart.Body.ResumeLayout(false);
            cardLowStock.ResumeLayout(false);
            cardLowStock.Body.ResumeLayout(false);
            panelLowStockScroll.ResumeLayout(false);
            panelLowStockScroll.PerformLayout();
            tableBottom.ResumeLayout(false);
            cardRecent.ResumeLayout(false);
            cardRecent.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridRecentInvoices).EndInit();
            cardTopProducts.ResumeLayout(false);
            cardTopProducts.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTopProducts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableRoot;
        private Panel panel1;
        private Label label1;
        private Label labelSub;
        private Label labelDashboardError;
        private TableLayoutPanel tableKpis;
        private CardPanel cardKpiToday;
        private Label labelTodaySales;
        private Label labelTodaySalesCaption;
        private FontAwesome.Sharp.IconPictureBox iconKpiToday;
        private CardPanel cardKpiCredit;
        private Label labelOutstandingCredit;
        private Label labelOutstandingCaption;
        private FontAwesome.Sharp.IconPictureBox iconKpiCredit;
        private CardPanel cardKpiStock;
        private Label labelStockValue;
        private Label labelStockCaption;
        private FontAwesome.Sharp.IconPictureBox iconKpiStock;
        private CardPanel cardKpiLowStock;
        private Label labelLowStockCount;
        private Label labelLowStockCaption;
        private FontAwesome.Sharp.IconPictureBox iconKpiLowStock;
        private TableLayoutPanel tableMid;
        private CardPanel cardSalesChart;
        private BarChart barChart1;
        private FontAwesome.Sharp.IconButton btnRefreshDashboard;
        private CardPanel cardLowStock;
        private Panel panelLowStockScroll;
        private TableLayoutPanel tableLowStock;
        private TableLayoutPanel tableBottom;
        private CardPanel cardRecent;
        private DataGridView gridRecentInvoices;
        private DataGridViewTextBoxColumn ColumnRecentId;
        private DataGridViewTextBoxColumn ColumnRecentCustomer;
        private DataGridViewTextBoxColumn ColumnRecentDate;
        private DataGridViewTextBoxColumn ColumnRecentSale;
        private DataGridViewTextBoxColumn ColumnRecentCredit;
        private EmptyState emptyStateRecent;
        private CardPanel cardTopProducts;
        private DataGridView gridTopProducts;
        private DataGridViewTextBoxColumn ColumnTopProduct;
        private DataGridViewTextBoxColumn ColumnTopQty;
        private DataGridViewTextBoxColumn ColumnTopRevenue;
        private EmptyState emptyStateTop;
        private ToolTip toolTipDashboard;
    }
}
