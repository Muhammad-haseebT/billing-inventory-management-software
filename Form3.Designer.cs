namespace WinFormsApp2
{
    partial class Form3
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            iconButton1 = new FontAwesome.Sharp.IconButton();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            iconButton3 = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            panelNavWrap = new Panel();
            tableNav = new TableLayoutPanel();
            labelNavOverview = new Label();
            labelNavSales = new Label();
            labelNavInventory = new Label();
            labelNavAccounts = new Label();
            panelSidebarFooter = new Panel();
            iconButton10 = new FontAwesome.Sharp.IconButton();
            panelBrand = new Panel();
            labelBrandSub = new Label();
            labelBrand = new Label();
            iconButton9 = new FontAwesome.Sharp.IconButton();
            iconButton8 = new FontAwesome.Sharp.IconButton();
            iconButton7 = new FontAwesome.Sharp.IconButton();
            iconButton6 = new FontAwesome.Sharp.IconButton();
            panelTop = new Panel();
            tableTop = new TableLayoutPanel();
            labelPageTitle = new Label();
            panelUserChip = new Panel();
            iconUserChip = new FontAwesome.Sharp.IconPictureBox();
            labelUser = new Label();
            labelClock = new Label();
            panelContent = new Panel();
            userControl11 = new UserControl1();
            userControl21 = new UserControl2();
            sell1 = new sell();
            invoice1 = new Invoice();
            addproduct1 = new addproduct();
            stock1 = new stock();
            ledger1 = new Ledger();
            upledger1 = new upledger();
            overall1 = new overall();
            panel1.SuspendLayout();
            panelNavWrap.SuspendLayout();
            tableNav.SuspendLayout();
            panelSidebarFooter.SuspendLayout();
            panelBrand.SuspendLayout();
            panelTop.SuspendLayout();
            tableTop.SuspendLayout();
            panelUserChip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconUserChip).BeginInit();
            panelContent.SuspendLayout();
            SuspendLayout();

            // ── Sidebar ────────────────────────────────────────────────────
            panel1.AutoScroll = false;
            panel1.BackColor = UI.Theme.SidebarBg;
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = Padding.Empty;
            panel1.Name = "panel1";
            panel1.Padding = Padding.Empty;
            panel1.Size = new Size(240, 900);
            panel1.TabIndex = 0;
            panel1.Controls.Add(panelNavWrap);
            panel1.Controls.Add(panelBrand);
            panel1.Controls.Add(panelSidebarFooter);

            // panelBrand
            panelBrand.BackColor = UI.Theme.SidebarBg;
            panelBrand.Dock = DockStyle.Top;
            panelBrand.Location = new Point(0, 0);
            panelBrand.Margin = Padding.Empty;
            panelBrand.Name = "panelBrand";
            panelBrand.Size = new Size(240, 84);
            panelBrand.Controls.Add(labelBrandSub);
            panelBrand.Controls.Add(labelBrand);

            labelBrand.AutoSize = false;
            labelBrand.BackColor = UI.Theme.SidebarBg;
            labelBrand.Dock = DockStyle.Top;
            labelBrand.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelBrand.ForeColor = Color.White;
            labelBrand.Location = new Point(0, 0);
            labelBrand.Name = "labelBrand";
            labelBrand.Padding = new Padding(20, 16, 0, 0);
            labelBrand.Size = new Size(240, 48);
            labelBrand.TabIndex = 0;
            labelBrand.Text = "PC Emporium";
            labelBrand.TextAlign = ContentAlignment.BottomLeft;

            labelBrandSub.AutoSize = false;
            labelBrandSub.BackColor = UI.Theme.SidebarBg;
            labelBrandSub.Dock = DockStyle.Top;
            labelBrandSub.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            labelBrandSub.ForeColor = UI.Theme.SidebarText;
            labelBrandSub.Location = new Point(0, 48);
            labelBrandSub.Name = "labelBrandSub";
            labelBrandSub.Padding = new Padding(22, 0, 0, 0);
            labelBrandSub.Size = new Size(240, 24);
            labelBrandSub.TabIndex = 1;
            labelBrandSub.Text = "Billing & Inventory";
            labelBrandSub.TextAlign = ContentAlignment.TopLeft;

            // panelNavWrap
            panelNavWrap.AutoScroll = true;
            panelNavWrap.BackColor = UI.Theme.SidebarBg;
            panelNavWrap.Dock = DockStyle.Fill;
            panelNavWrap.Location = new Point(0, 84);
            panelNavWrap.Margin = Padding.Empty;
            panelNavWrap.Name = "panelNavWrap";
            panelNavWrap.Size = new Size(240, 752);
            panelNavWrap.Controls.Add(tableNav);

            // tableNav
            tableNav.AutoSize = true;
            tableNav.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableNav.BackColor = UI.Theme.SidebarBg;
            tableNav.ColumnCount = 1;
            tableNav.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableNav.Dock = DockStyle.Top;
            tableNav.Location = new Point(0, 0);
            tableNav.Margin = Padding.Empty;
            tableNav.Name = "tableNav";
            tableNav.RowCount = 13;
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 0 OVERVIEW
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 1 Dashboard
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 2 SALES
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 3 Sell
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 4 Invoices
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 5 INVENTORY
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 6 Products
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 7 Add Product
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 8 Stock
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F)); // 9 ACCOUNTS
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 10 Ledger
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 11 Customer Ledger
            tableNav.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 12 Update Ledger
            tableNav.Size = new Size(240, 516);
            tableNav.TabIndex = 0;

            labelNavOverview.AutoSize = false;
            labelNavOverview.BackColor = UI.Theme.SidebarBg;
            labelNavOverview.Dock = DockStyle.Fill;
            labelNavOverview.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            labelNavOverview.ForeColor = Color.FromArgb(148, 163, 184);
            labelNavOverview.Margin = Padding.Empty;
            labelNavOverview.Name = "labelNavOverview";
            labelNavOverview.Padding = new Padding(20, 12, 0, 0);
            labelNavOverview.Text = "OVERVIEW";
            labelNavOverview.TextAlign = ContentAlignment.MiddleLeft;
            tableNav.Controls.Add(labelNavOverview, 0, 0);

            labelNavSales.AutoSize = false;
            labelNavSales.BackColor = UI.Theme.SidebarBg;
            labelNavSales.Dock = DockStyle.Fill;
            labelNavSales.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            labelNavSales.ForeColor = Color.FromArgb(148, 163, 184);
            labelNavSales.Margin = Padding.Empty;
            labelNavSales.Name = "labelNavSales";
            labelNavSales.Padding = new Padding(20, 12, 0, 0);
            labelNavSales.Text = "SALES";
            labelNavSales.TextAlign = ContentAlignment.MiddleLeft;
            tableNav.Controls.Add(labelNavSales, 0, 2);

            labelNavInventory.AutoSize = false;
            labelNavInventory.BackColor = UI.Theme.SidebarBg;
            labelNavInventory.Dock = DockStyle.Fill;
            labelNavInventory.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            labelNavInventory.ForeColor = Color.FromArgb(148, 163, 184);
            labelNavInventory.Margin = Padding.Empty;
            labelNavInventory.Name = "labelNavInventory";
            labelNavInventory.Padding = new Padding(20, 12, 0, 0);
            labelNavInventory.Text = "INVENTORY";
            labelNavInventory.TextAlign = ContentAlignment.MiddleLeft;
            tableNav.Controls.Add(labelNavInventory, 0, 5);

            labelNavAccounts.AutoSize = false;
            labelNavAccounts.BackColor = UI.Theme.SidebarBg;
            labelNavAccounts.Dock = DockStyle.Fill;
            labelNavAccounts.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            labelNavAccounts.ForeColor = Color.FromArgb(148, 163, 184);
            labelNavAccounts.Margin = Padding.Empty;
            labelNavAccounts.Name = "labelNavAccounts";
            labelNavAccounts.Padding = new Padding(20, 12, 0, 0);
            labelNavAccounts.Text = "ACCOUNTS";
            labelNavAccounts.TextAlign = ContentAlignment.MiddleLeft;
            tableNav.Controls.Add(labelNavAccounts, 0, 9);

            // iconButton1 - Dashboard
            iconButton1.BackColor = UI.Theme.SidebarBg;
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.Dock = DockStyle.Fill;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton1.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton1.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton1.ForeColor = UI.Theme.SidebarText;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            iconButton1.IconColor = UI.Theme.SidebarText;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 18;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Location = new Point(0, 30);
            iconButton1.Margin = Padding.Empty;
            iconButton1.Name = "iconButton1";
            iconButton1.Padding = new Padding(20, 0, 10, 0);
            iconButton1.Size = new Size(240, 44);
            iconButton1.TabIndex = 1;
            iconButton1.Text = "Dashboard";
            iconButton1.TextAlign = ContentAlignment.MiddleLeft;
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            tableNav.Controls.Add(iconButton1, 0, 1);

            // iconButton4 - Sell
            iconButton4.BackColor = UI.Theme.SidebarBg;
            iconButton4.Cursor = Cursors.Hand;
            iconButton4.Dock = DockStyle.Fill;
            iconButton4.FlatAppearance.BorderSize = 0;
            iconButton4.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton4.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton4.FlatStyle = FlatStyle.Flat;
            iconButton4.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton4.ForeColor = UI.Theme.SidebarText;
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.SackDollar;
            iconButton4.IconColor = UI.Theme.SidebarText;
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.IconSize = 18;
            iconButton4.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton4.Location = new Point(0, 74);
            iconButton4.Margin = Padding.Empty;
            iconButton4.Name = "iconButton4";
            iconButton4.Padding = new Padding(20, 0, 10, 0);
            iconButton4.Size = new Size(240, 44);
            iconButton4.TabIndex = 2;
            iconButton4.Text = "Sell";
            iconButton4.TextAlign = ContentAlignment.MiddleLeft;
            iconButton4.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton4.UseVisualStyleBackColor = false;
            iconButton4.Click += iconButton4_Click;
            tableNav.Controls.Add(iconButton4, 0, 3);

            // iconButton3 - Invoices
            iconButton3.BackColor = UI.Theme.SidebarBg;
            iconButton3.Cursor = Cursors.Hand;
            iconButton3.Dock = DockStyle.Fill;
            iconButton3.FlatAppearance.BorderSize = 0;
            iconButton3.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton3.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton3.FlatStyle = FlatStyle.Flat;
            iconButton3.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton3.ForeColor = UI.Theme.SidebarText;
            iconButton3.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            iconButton3.IconColor = UI.Theme.SidebarText;
            iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton3.IconSize = 18;
            iconButton3.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton3.Location = new Point(0, 118);
            iconButton3.Margin = Padding.Empty;
            iconButton3.Name = "iconButton3";
            iconButton3.Padding = new Padding(20, 0, 10, 0);
            iconButton3.Size = new Size(240, 44);
            iconButton3.TabIndex = 3;
            iconButton3.Text = "Invoices";
            iconButton3.TextAlign = ContentAlignment.MiddleLeft;
            iconButton3.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton3.UseVisualStyleBackColor = false;
            iconButton3.Click += iconButton3_Click;
            tableNav.Controls.Add(iconButton3, 0, 4);

            // iconButton2 - Products
            iconButton2.BackColor = UI.Theme.SidebarBg;
            iconButton2.Cursor = Cursors.Hand;
            iconButton2.Dock = DockStyle.Fill;
            iconButton2.FlatAppearance.BorderSize = 0;
            iconButton2.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton2.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton2.ForeColor = UI.Theme.SidebarText;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Boxes;
            iconButton2.IconColor = UI.Theme.SidebarText;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 18;
            iconButton2.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton2.Location = new Point(0, 162);
            iconButton2.Margin = Padding.Empty;
            iconButton2.Name = "iconButton2";
            iconButton2.Padding = new Padding(20, 0, 10, 0);
            iconButton2.Size = new Size(240, 44);
            iconButton2.TabIndex = 4;
            iconButton2.Text = "Products";
            iconButton2.TextAlign = ContentAlignment.MiddleLeft;
            iconButton2.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            tableNav.Controls.Add(iconButton2, 0, 6);

            // iconButton5 - Add Product
            iconButton5.BackColor = UI.Theme.SidebarBg;
            iconButton5.Cursor = Cursors.Hand;
            iconButton5.Dock = DockStyle.Fill;
            iconButton5.FlatAppearance.BorderSize = 0;
            iconButton5.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton5.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton5.FlatStyle = FlatStyle.Flat;
            iconButton5.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton5.ForeColor = UI.Theme.SidebarText;
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.Archive;
            iconButton5.IconColor = UI.Theme.SidebarText;
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.IconSize = 18;
            iconButton5.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton5.Location = new Point(0, 206);
            iconButton5.Margin = Padding.Empty;
            iconButton5.Name = "iconButton5";
            iconButton5.Padding = new Padding(20, 0, 10, 0);
            iconButton5.Size = new Size(240, 44);
            iconButton5.TabIndex = 5;
            iconButton5.Text = "Add Product";
            iconButton5.TextAlign = ContentAlignment.MiddleLeft;
            iconButton5.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton5.UseVisualStyleBackColor = false;
            iconButton5.Click += iconButton5_Click;
            tableNav.Controls.Add(iconButton5, 0, 7);

            // iconButton6 - Stock
            iconButton6.BackColor = UI.Theme.SidebarBg;
            iconButton6.Cursor = Cursors.Hand;
            iconButton6.Dock = DockStyle.Fill;
            iconButton6.FlatAppearance.BorderSize = 0;
            iconButton6.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton6.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton6.FlatStyle = FlatStyle.Flat;
            iconButton6.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton6.ForeColor = UI.Theme.SidebarText;
            iconButton6.IconChar = FontAwesome.Sharp.IconChar.BoxOpen;
            iconButton6.IconColor = UI.Theme.SidebarText;
            iconButton6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton6.IconSize = 18;
            iconButton6.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton6.Location = new Point(0, 250);
            iconButton6.Margin = Padding.Empty;
            iconButton6.Name = "iconButton6";
            iconButton6.Padding = new Padding(20, 0, 10, 0);
            iconButton6.Size = new Size(240, 44);
            iconButton6.TabIndex = 6;
            iconButton6.Text = "Stock";
            iconButton6.TextAlign = ContentAlignment.MiddleLeft;
            iconButton6.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton6.UseVisualStyleBackColor = false;
            iconButton6.Click += iconButton6_Click_3;
            tableNav.Controls.Add(iconButton6, 0, 8);

            // iconButton7 - Ledger
            iconButton7.BackColor = UI.Theme.SidebarBg;
            iconButton7.Cursor = Cursors.Hand;
            iconButton7.Dock = DockStyle.Fill;
            iconButton7.FlatAppearance.BorderSize = 0;
            iconButton7.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton7.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton7.FlatStyle = FlatStyle.Flat;
            iconButton7.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton7.ForeColor = UI.Theme.SidebarText;
            iconButton7.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassDollar;
            iconButton7.IconColor = UI.Theme.SidebarText;
            iconButton7.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton7.IconSize = 18;
            iconButton7.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton7.Location = new Point(0, 294);
            iconButton7.Margin = Padding.Empty;
            iconButton7.Name = "iconButton7";
            iconButton7.Padding = new Padding(20, 0, 10, 0);
            iconButton7.Size = new Size(240, 44);
            iconButton7.TabIndex = 7;
            iconButton7.Text = "Ledger";
            iconButton7.TextAlign = ContentAlignment.MiddleLeft;
            iconButton7.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton7.UseVisualStyleBackColor = false;
            iconButton7.Click += iconButton7_Click_2;
            tableNav.Controls.Add(iconButton7, 0, 10);

            // iconButton9 - Customer Ledger
            iconButton9.BackColor = UI.Theme.SidebarBg;
            iconButton9.Cursor = Cursors.Hand;
            iconButton9.Dock = DockStyle.Fill;
            iconButton9.FlatAppearance.BorderSize = 0;
            iconButton9.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton9.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton9.FlatStyle = FlatStyle.Flat;
            iconButton9.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton9.ForeColor = UI.Theme.SidebarText;
            iconButton9.IconChar = FontAwesome.Sharp.IconChar.Users;
            iconButton9.IconColor = UI.Theme.SidebarText;
            iconButton9.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton9.IconSize = 18;
            iconButton9.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton9.Location = new Point(0, 338);
            iconButton9.Margin = Padding.Empty;
            iconButton9.Name = "iconButton9";
            iconButton9.Padding = new Padding(20, 0, 10, 0);
            iconButton9.Size = new Size(240, 44);
            iconButton9.TabIndex = 8;
            iconButton9.Text = "Customer Ledger";
            iconButton9.TextAlign = ContentAlignment.MiddleLeft;
            iconButton9.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton9.UseVisualStyleBackColor = false;
            iconButton9.Click += iconButton9_Click;
            tableNav.Controls.Add(iconButton9, 0, 11);

            // iconButton8 - Update Ledger
            iconButton8.BackColor = UI.Theme.SidebarBg;
            iconButton8.Cursor = Cursors.Hand;
            iconButton8.Dock = DockStyle.Fill;
            iconButton8.FlatAppearance.BorderSize = 0;
            iconButton8.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton8.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton8.FlatStyle = FlatStyle.Flat;
            iconButton8.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton8.ForeColor = UI.Theme.SidebarText;
            iconButton8.IconChar = FontAwesome.Sharp.IconChar.CartFlatbed;
            iconButton8.IconColor = UI.Theme.SidebarText;
            iconButton8.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton8.IconSize = 18;
            iconButton8.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton8.Location = new Point(0, 382);
            iconButton8.Margin = Padding.Empty;
            iconButton8.Name = "iconButton8";
            iconButton8.Padding = new Padding(20, 0, 10, 0);
            iconButton8.Size = new Size(240, 44);
            iconButton8.TabIndex = 9;
            iconButton8.Text = "Update Ledger";
            iconButton8.TextAlign = ContentAlignment.MiddleLeft;
            iconButton8.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton8.UseVisualStyleBackColor = false;
            iconButton8.Click += iconButton8_Click;
            tableNav.Controls.Add(iconButton8, 0, 12);

            // panelSidebarFooter - Logout at the bottom
            panelSidebarFooter.BackColor = UI.Theme.SidebarBg;
            panelSidebarFooter.Dock = DockStyle.Bottom;
            panelSidebarFooter.Location = new Point(0, 836);
            panelSidebarFooter.Margin = Padding.Empty;
            panelSidebarFooter.Name = "panelSidebarFooter";
            panelSidebarFooter.Padding = new Padding(0, 10, 0, 10);
            panelSidebarFooter.Size = new Size(240, 64);
            panelSidebarFooter.Controls.Add(iconButton10);

            iconButton10.BackColor = UI.Theme.SidebarBg;
            iconButton10.Cursor = Cursors.Hand;
            iconButton10.Dock = DockStyle.Fill;
            iconButton10.FlatAppearance.BorderSize = 0;
            iconButton10.FlatAppearance.MouseDownBackColor = UI.Theme.SidebarHover;
            iconButton10.FlatAppearance.MouseOverBackColor = UI.Theme.SidebarHover;
            iconButton10.FlatStyle = FlatStyle.Flat;
            iconButton10.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            iconButton10.ForeColor = UI.Theme.SidebarText;
            iconButton10.IconChar = FontAwesome.Sharp.IconChar.PowerOff;
            iconButton10.IconColor = UI.Theme.SidebarText;
            iconButton10.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton10.IconSize = 18;
            iconButton10.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton10.Location = new Point(0, 10);
            iconButton10.Margin = Padding.Empty;
            iconButton10.Name = "iconButton10";
            iconButton10.Padding = new Padding(20, 0, 10, 0);
            iconButton10.Size = new Size(240, 44);
            iconButton10.TabIndex = 10;
            iconButton10.Text = "Logout";
            iconButton10.TextAlign = ContentAlignment.MiddleLeft;
            iconButton10.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton10.UseVisualStyleBackColor = false;
            iconButton10.Click += iconButton10_Click;

            // ── Top bar ────────────────────────────────────────────────────
            panelTop.BackColor = UI.Theme.CardBg;
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(240, 0);
            panelTop.Margin = Padding.Empty;
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1200, 64);
            panelTop.TabIndex = 1;
            panelTop.Paint += panelTop_Paint;
            panelTop.Controls.Add(tableTop);

            tableTop.BackColor = UI.Theme.CardBg;
            tableTop.ColumnCount = 3;
            tableTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableTop.Dock = DockStyle.Fill;
            tableTop.Location = new Point(0, 0);
            tableTop.Margin = Padding.Empty;
            tableTop.Name = "tableTop";
            tableTop.Padding = new Padding(24, 0, 24, 0);
            tableTop.RowCount = 1;
            tableTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableTop.Size = new Size(1200, 64);
            tableTop.TabIndex = 0;

            labelPageTitle.AutoSize = false;
            labelPageTitle.BackColor = UI.Theme.CardBg;
            labelPageTitle.Dock = DockStyle.Fill;
            labelPageTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            labelPageTitle.ForeColor = UI.Theme.TextPrimary;
            labelPageTitle.Margin = Padding.Empty;
            labelPageTitle.Name = "labelPageTitle";
            labelPageTitle.Text = "Dashboard";
            labelPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableTop.Controls.Add(labelPageTitle, 0, 0);

            panelUserChip.Anchor = AnchorStyles.None;
            panelUserChip.BackColor = UI.Theme.SubtleBg;
            panelUserChip.Margin = new Padding(8, 0, 16, 0);
            panelUserChip.Name = "panelUserChip";
            panelUserChip.Size = new Size(170, 34);
            panelUserChip.Controls.Add(iconUserChip);
            panelUserChip.Controls.Add(labelUser);
            tableTop.Controls.Add(panelUserChip, 1, 0);

            iconUserChip.BackColor = UI.Theme.SubtleBg;
            iconUserChip.ForeColor = UI.Theme.TextSecondary;
            iconUserChip.IconChar = FontAwesome.Sharp.IconChar.User;
            iconUserChip.IconColor = UI.Theme.TextSecondary;
            iconUserChip.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconUserChip.IconSize = 18;
            iconUserChip.Location = new Point(10, 7);
            iconUserChip.Name = "iconUserChip";
            iconUserChip.Size = new Size(22, 20);
            iconUserChip.SizeMode = PictureBoxSizeMode.CenterImage;
            iconUserChip.TabIndex = 0;
            iconUserChip.TabStop = false;

            labelUser.AutoSize = false;
            labelUser.BackColor = UI.Theme.SubtleBg;
            labelUser.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelUser.ForeColor = UI.Theme.TextPrimary;
            labelUser.Location = new Point(38, 0);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(126, 34);
            labelUser.TabIndex = 1;
            labelUser.Text = "User";
            labelUser.TextAlign = ContentAlignment.MiddleLeft;

            labelClock.Anchor = AnchorStyles.Left;
            labelClock.AutoSize = true;
            labelClock.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            labelClock.ForeColor = UI.Theme.TextSecondary;
            labelClock.Margin = Padding.Empty;
            labelClock.Name = "labelClock";
            labelClock.TabIndex = 2;
            labelClock.Text = "";
            labelClock.TextAlign = ContentAlignment.MiddleRight;
            tableTop.Controls.Add(labelClock, 2, 0);

            // ── Content area ───────────────────────────────────────────────
            panelContent.BackColor = UI.Theme.PageBg;
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(240, 64);
            panelContent.Margin = Padding.Empty;
            panelContent.Name = "panelContent";
            panelContent.Padding = Padding.Empty;
            panelContent.Size = new Size(1200, 836);
            panelContent.TabIndex = 2;
            panelContent.Controls.Add(userControl11);
            panelContent.Controls.Add(userControl21);
            panelContent.Controls.Add(sell1);
            panelContent.Controls.Add(invoice1);
            panelContent.Controls.Add(addproduct1);
            panelContent.Controls.Add(stock1);
            panelContent.Controls.Add(ledger1);
            panelContent.Controls.Add(upledger1);
            panelContent.Controls.Add(overall1);

            userControl11.BackColor = UI.Theme.PageBg;
            userControl11.Dock = DockStyle.Fill;
            userControl11.Location = new Point(0, 0);
            userControl11.Name = "userControl11";
            userControl11.Padding = Padding.Empty;
            userControl11.TabIndex = 1;

            sell1.BackColor = UI.Theme.PageBg;
            sell1.Dock = DockStyle.Fill;
            sell1.Location = new Point(0, 0);
            sell1.Name = "sell1";
            sell1.Padding = Padding.Empty;
            sell1.TabIndex = 2;

            invoice1.BackColor = UI.Theme.PageBg;
            invoice1.Dock = DockStyle.Fill;
            invoice1.Location = new Point(0, 0);
            invoice1.Name = "invoice1";
            invoice1.Padding = Padding.Empty;
            invoice1.TabIndex = 3;

            userControl21.BackColor = UI.Theme.PageBg;
            userControl21.Dock = DockStyle.Fill;
            userControl21.Location = new Point(0, 0);
            userControl21.Name = "userControl21";
            userControl21.Padding = Padding.Empty;
            userControl21.TabIndex = 4;

            addproduct1.BackColor = UI.Theme.PageBg;
            addproduct1.Dock = DockStyle.Fill;
            addproduct1.Location = new Point(0, 0);
            addproduct1.Name = "addproduct1";
            addproduct1.Padding = Padding.Empty;
            addproduct1.TabIndex = 5;

            stock1.BackColor = UI.Theme.PageBg;
            stock1.Dock = DockStyle.Fill;
            stock1.Location = new Point(0, 0);
            stock1.Name = "stock1";
            stock1.Padding = Padding.Empty;
            stock1.TabIndex = 6;

            ledger1.BackColor = UI.Theme.PageBg;
            ledger1.Dock = DockStyle.Fill;
            ledger1.Location = new Point(0, 0);
            ledger1.Name = "ledger1";
            ledger1.Padding = Padding.Empty;
            ledger1.TabIndex = 7;

            upledger1.BackColor = UI.Theme.PageBg;
            upledger1.Dock = DockStyle.Fill;
            upledger1.Location = new Point(0, 0);
            upledger1.Name = "upledger1";
            upledger1.Padding = Padding.Empty;
            upledger1.TabIndex = 8;

            overall1.BackColor = UI.Theme.PageBg;
            overall1.Dock = DockStyle.Fill;
            overall1.Location = new Point(0, 0);
            overall1.Name = "overall1";
            overall1.Padding = Padding.Empty;
            overall1.TabIndex = 9;

            // ── Form3 ──────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UI.Theme.PageBg;
            ClientSize = new Size(1440, 900);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            ForeColor = UI.Theme.TextPrimary;
            MinimumSize = new Size(1200, 720);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PC Emporium — Inventory & Billing";
            WindowState = FormWindowState.Maximized;
            Controls.Add(panelContent);
            Controls.Add(panelTop);
            Controls.Add(panel1);
            KeyPreview = true;
            Load += Form3_Load;
            KeyDown += Form3_KeyDown;
            FormClosed += Form3_FormClosed;

            panel1.ResumeLayout(false);
            panelNavWrap.ResumeLayout(false);
            panelNavWrap.PerformLayout();
            tableNav.ResumeLayout(false);
            panelSidebarFooter.ResumeLayout(false);
            panelBrand.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            tableTop.ResumeLayout(false);
            tableTop.PerformLayout();
            panelUserChip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconUserChip).EndInit();
            panelContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private FontAwesome.Sharp.IconButton iconButton3;
        private FontAwesome.Sharp.IconButton iconButton4;
        private FontAwesome.Sharp.IconButton iconButton5;
        private Panel panel1;
        private UserControl1 userControl11;
        private UserControl2 userControl21;
        private sell sell1;
        private Invoice invoice1;
        private FontAwesome.Sharp.IconButton iconButton7;
        private FontAwesome.Sharp.IconButton iconButton6;
        private addproduct addproduct1;
        private stock stock1;
        private FontAwesome.Sharp.IconButton iconButton8;
        private Ledger ledger1;
        private FontAwesome.Sharp.IconButton iconButton9;
        private upledger upledger1;
        private FontAwesome.Sharp.IconButton iconButton10;
        private overall overall1;
        private Panel panelTop;
        private TableLayoutPanel tableTop;
        private Label labelPageTitle;
        private Panel panelUserChip;
        private FontAwesome.Sharp.IconPictureBox iconUserChip;
        private Label labelUser;
        private Label labelClock;
        private Panel panelContent;
        private Panel panelNavWrap;
        private TableLayoutPanel tableNav;
        private Label labelNavOverview;
        private Label labelNavSales;
        private Label labelNavInventory;
        private Label labelNavAccounts;
        private Panel panelSidebarFooter;
        private Panel panelBrand;
        private Label labelBrand;
        private Label labelBrandSub;
    }
}
