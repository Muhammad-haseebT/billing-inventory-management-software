using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class UserControl2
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
            panel1 = new Panel();
            tableProductsTop = new TableLayoutPanel();
            labelPageTitle = new Label();
            panelSearchRow = new Panel();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            iconSearchProducts = new FontAwesome.Sharp.IconPictureBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            panel2 = new Panel();
            tableTotals = new TableLayoutPanel();
            cardRetailValue = new CardPanel();
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            label2 = new Label();
            cardCostValue = new CardPanel();
            textBox3 = new TextBox();
            textBox3Host = new InputHost(textBox3);
            label3 = new Label();
            panel3 = new Panel();
            cardGrid = new CardPanel();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            emptyStateProducts = new EmptyState();
            label1 = new Label();
            tableProductsTop.SuspendLayout();
            panelSearchRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconSearchProducts).BeginInit();
            panel2.SuspendLayout();
            tableTotals.SuspendLayout();
            cardRetailValue.SuspendLayout();
            cardRetailValue.Body.SuspendLayout();
            cardCostValue.SuspendLayout();
            cardCostValue.Body.SuspendLayout();
            panel3.SuspendLayout();
            cardGrid.SuspendLayout();
            cardGrid.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();

            // ── Top area: title, search and summary chips ──────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 0, 0, 4);
            panel1.Size = new Size(1152, 112);
            panel1.TabIndex = 0;
            panel1.Controls.Add(tableProductsTop);

            tableProductsTop.BackColor = Theme.PageBg;
            tableProductsTop.ColumnCount = 2;
            tableProductsTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableProductsTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableProductsTop.Dock = DockStyle.Fill;
            tableProductsTop.Location = new Point(0, 0);
            tableProductsTop.Margin = Padding.Empty;
            tableProductsTop.Name = "tableProductsTop";
            tableProductsTop.RowCount = 2;
            tableProductsTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tableProductsTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableProductsTop.Size = new Size(1152, 108);
            tableProductsTop.TabIndex = 0;

            labelPageTitle.AutoSize = false;
            labelPageTitle.BackColor = Theme.PageBg;
            labelPageTitle.Dock = DockStyle.Fill;
            labelPageTitle.Font = Theme.PageTitleFont;
            labelPageTitle.ForeColor = Theme.TextPrimary;
            labelPageTitle.Margin = Padding.Empty;
            labelPageTitle.Name = "labelPageTitle";
            labelPageTitle.Text = "Products";
            labelPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableProductsTop.Controls.Add(labelPageTitle, 0, 0);

            panelSearchRow.BackColor = Theme.PageBg;
            panelSearchRow.Dock = DockStyle.Fill;
            panelSearchRow.Location = new Point(0, 48);
            panelSearchRow.Margin = Padding.Empty;
            panelSearchRow.Name = "panelSearchRow";
            panelSearchRow.Size = new Size(740, 60);
            panelSearchRow.Controls.Add(textBox1Host);
            panelSearchRow.Controls.Add(iconButton2);
            panelSearchRow.Controls.Add(iconButton1);
            tableProductsTop.Controls.Add(panelSearchRow, 0, 1);

            // label1 kept (hidden) so the original control stays present
            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Name = "label1";
            label1.Text = "Search Products";
            label1.Visible = false;

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = Theme.BodyFont;
            textBox1.ForeColor = Theme.TextPrimary;
            textBox1.Location = new Point(36, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search products...";
            textBox1.Size = new Size(300, 23);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;

            iconSearchProducts.BackColor = Color.White;
            iconSearchProducts.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconSearchProducts.IconColor = Theme.TextSecondary;
            iconSearchProducts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconSearchProducts.IconSize = 14;
            iconSearchProducts.Location = new Point(10, 8);
            iconSearchProducts.Name = "iconSearchProducts";
            iconSearchProducts.Size = new Size(20, 20);
            iconSearchProducts.SizeMode = PictureBoxSizeMode.CenterImage;
            iconSearchProducts.TabIndex = 0;
            iconSearchProducts.TabStop = false;

            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Location = new Point(0, 12);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.Size = new Size(360, 36);
            textBox1Host.TabIndex = 0;
            textBox1Host.LeftAccessory = iconSearchProducts;

            // iconButton1 was the old dead search button (BUG-030) - hidden, wiring kept
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconButton1.IconColor = Theme.TextSecondary;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 16;
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(36, 36);
            iconButton1.Text = "";
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Visible = false;
            iconButton1.TextChanged += iconButton1_TextChanged;
            iconButton1.Click += iconButton1_Click;

            iconButton2.Cursor = Cursors.Hand;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = Theme.ButtonFont;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton2.IconColor = Theme.TextPrimary;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 18;
            iconButton2.Location = new Point(372, 12);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(36, 36);
            iconButton2.TabIndex = 2;
            iconButton2.Text = "";
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click_1;

            // ── Summary chips (right side) ─────────────────────────────────
            panel2.BackColor = Theme.PageBg;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(740, 48);
            panel2.Margin = Padding.Empty;
            panel2.Name = "panel2";
            panel2.Size = new Size(412, 60);
            panel2.Controls.Add(tableTotals);
            tableProductsTop.Controls.Add(panel2, 1, 1);

            tableTotals.BackColor = Theme.PageBg;
            tableTotals.ColumnCount = 2;
            tableTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableTotals.Dock = DockStyle.Fill;
            tableTotals.Location = new Point(0, 0);
            tableTotals.Margin = Padding.Empty;
            tableTotals.Name = "tableTotals";
            tableTotals.RowCount = 1;
            tableTotals.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableTotals.Size = new Size(412, 60);
            tableTotals.TabIndex = 0;
            tableTotals.Controls.Add(cardRetailValue, 0, 0);
            tableTotals.Controls.Add(cardCostValue, 1, 0);

            cardRetailValue.Dock = DockStyle.Fill;
            cardRetailValue.Margin = new Padding(0, 0, 12, 0);
            cardRetailValue.Name = "cardRetailValue";
            cardRetailValue.Padding = new Padding(12, 8, 12, 8);
            cardRetailValue.Size = new Size(194, 60);
            cardRetailValue.Title = "";
            cardRetailValue.Body.Controls.Add(textBox2Host);
            cardRetailValue.Body.Controls.Add(label2);

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Dock = DockStyle.Top;
            label2.Font = Theme.SmallFont;
            label2.ForeColor = Theme.TextSecondary;
            label2.Height = 16;
            label2.Name = "label2";
            label2.Text = "Retail value";
            label2.TextAlign = ContentAlignment.MiddleLeft;

            textBox2.BackColor = Theme.CardBg;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBox2.ForeColor = Theme.TextPrimary;
            textBox2.Location = new Point(0, 0);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.TabStop = false;
            textBox2.TextAlign = HorizontalAlignment.Right;
            textBox2.TextChanged += textBox2_TextChanged;

            textBox2Host.BackColor = Theme.CardBg;
            textBox2Host.Bordered = false;
            textBox2Host.Dock = DockStyle.Fill;
            textBox2Host.Location = new Point(0, 16);
            textBox2Host.Name = "textBox2Host";
            textBox2Host.Padding = new Padding(4, 0, 4, 0);
            textBox2Host.ShowFocusRing = false;
            textBox2Host.Size = new Size(170, 28);
            textBox2Host.TabIndex = 0;

            cardCostValue.Dock = DockStyle.Fill;
            cardCostValue.Margin = Padding.Empty;
            cardCostValue.Name = "cardCostValue";
            cardCostValue.Padding = new Padding(12, 8, 12, 8);
            cardCostValue.Size = new Size(194, 60);
            cardCostValue.Title = "";
            cardCostValue.Body.Controls.Add(textBox3Host);
            cardCostValue.Body.Controls.Add(label3);

            label3.AutoSize = false;
            label3.BackColor = Theme.CardBg;
            label3.Dock = DockStyle.Top;
            label3.Font = Theme.SmallFont;
            label3.ForeColor = Theme.TextSecondary;
            label3.Height = 16;
            label3.Name = "label3";
            label3.Text = "Cost value";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            label3.Click += label3_Click;

            textBox3.BackColor = Theme.CardBg;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBox3.ForeColor = Theme.TextPrimary;
            textBox3.Location = new Point(0, 0);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.TabStop = false;
            textBox3.TextAlign = HorizontalAlignment.Right;
            textBox3.TextChanged += textBox2_TextChanged;

            textBox3Host.BackColor = Theme.CardBg;
            textBox3Host.Bordered = false;
            textBox3Host.Dock = DockStyle.Fill;
            textBox3Host.Location = new Point(0, 16);
            textBox3Host.Name = "textBox3Host";
            textBox3Host.Padding = new Padding(4, 0, 4, 0);
            textBox3Host.ShowFocusRing = false;
            textBox3Host.Size = new Size(170, 28);
            textBox3Host.TabIndex = 0;

            // ── Grid card ──────────────────────────────────────────────────
            panel3.BackColor = Theme.PageBg;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 112);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(0, 8, 0, 0);
            panel3.Size = new Size(1152, 728);
            panel3.TabIndex = 1;
            panel3.Controls.Add(cardGrid);

            cardGrid.Dock = DockStyle.Fill;
            cardGrid.Location = new Point(0, 8);
            cardGrid.Name = "cardGrid";
            cardGrid.Padding = new Padding(8);
            cardGrid.Size = new Size(1152, 720);
            cardGrid.TabIndex = 0;
            cardGrid.Title = "";
            cardGrid.Body.Controls.Add(emptyStateProducts);
            cardGrid.Body.Controls.Add(dataGridView1);

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Theme.CardBg;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                Column1, Column2, Column3, Column4, Column5, Column6
            });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1136, 704);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column1.FillWeight = 12F;
            Column1.HeaderText = "ID";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;

            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 48F;
            Column2.HeaderText = "NAME";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;

            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 16F;
            Column3.HeaderText = "QTY";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;

            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 24F;
            Column4.HeaderText = "RETAIL";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;

            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column5.FillWeight = 24F;
            Column5.HeaderText = "COST";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Visible = false;

            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.HeaderText = "";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Visible = false;

            emptyStateProducts.Dock = DockStyle.Fill;
            emptyStateProducts.Icon = FontAwesome.Sharp.IconChar.BoxOpen;
            emptyStateProducts.Location = new Point(0, 0);
            emptyStateProducts.Name = "emptyStateProducts";
            emptyStateProducts.Size = new Size(1136, 704);
            emptyStateProducts.TabIndex = 1;
            emptyStateProducts.Text = "No products yet";
            emptyStateProducts.Visible = false;

            // ── UserControl2 ───────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "UserControl2";
            Padding = new Padding(24);
            Size = new Size(1200, 888);

            tableProductsTop.ResumeLayout(false);
            panelSearchRow.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)iconSearchProducts).EndInit();
            panel2.ResumeLayout(false);
            tableTotals.ResumeLayout(false);
            cardRetailValue.ResumeLayout(false);
            cardRetailValue.Body.ResumeLayout(false);
            cardRetailValue.Body.PerformLayout();
            cardCostValue.ResumeLayout(false);
            cardCostValue.Body.ResumeLayout(false);
            cardCostValue.Body.PerformLayout();
            panel3.ResumeLayout(false);
            cardGrid.ResumeLayout(false);
            cardGrid.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private FontAwesome.Sharp.IconButton iconButton1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Panel panel3;
        private TextBox textBox2;
        private InputHost textBox2Host;
        private Label label2;
        private TextBox textBox3;
        private InputHost textBox3Host;
        private Label label3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private FontAwesome.Sharp.IconButton iconButton2;
        private TableLayoutPanel tableProductsTop;
        private Label labelPageTitle;
        private Panel panelSearchRow;
        private FontAwesome.Sharp.IconPictureBox iconSearchProducts;
        private TableLayoutPanel tableTotals;
        private CardPanel cardRetailValue;
        private CardPanel cardCostValue;
        private CardPanel cardGrid;
        private EmptyState emptyStateProducts;
    }
}
