using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class Invoice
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
            tableInvoiceTop = new TableLayoutPanel();
            labelPageTitle = new Label();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            panelSearchInvoice = new Panel();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            iconSearchInvoice = new FontAwesome.Sharp.IconPictureBox();
            label1 = new Label();
            cardInvoiceGrid = new CardPanel();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewButtonColumn();
            emptyStateInvoices = new EmptyState();
            panel1.SuspendLayout();
            tableInvoiceTop.SuspendLayout();
            panelSearchInvoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconSearchInvoice).BeginInit();
            cardInvoiceGrid.SuspendLayout();
            cardInvoiceGrid.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();

            // ── Top area: title, refresh, search ───────────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 0, 0, 8);
            panel1.Size = new Size(1152, 116);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            panel1.Controls.Add(tableInvoiceTop);

            tableInvoiceTop.BackColor = Theme.PageBg;
            tableInvoiceTop.ColumnCount = 2;
            tableInvoiceTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableInvoiceTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableInvoiceTop.Dock = DockStyle.Fill;
            tableInvoiceTop.Location = new Point(0, 0);
            tableInvoiceTop.Margin = Padding.Empty;
            tableInvoiceTop.Name = "tableInvoiceTop";
            tableInvoiceTop.RowCount = 2;
            tableInvoiceTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tableInvoiceTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableInvoiceTop.Size = new Size(1152, 108);
            tableInvoiceTop.TabIndex = 0;

            labelPageTitle.AutoSize = false;
            labelPageTitle.BackColor = Theme.PageBg;
            labelPageTitle.Dock = DockStyle.Fill;
            labelPageTitle.Font = Theme.PageTitleFont;
            labelPageTitle.ForeColor = Theme.TextPrimary;
            labelPageTitle.Margin = Padding.Empty;
            labelPageTitle.Name = "labelPageTitle";
            labelPageTitle.Text = "Invoices";
            labelPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableInvoiceTop.Controls.Add(labelPageTitle, 0, 0);

            iconButton1.Anchor = AnchorStyles.Right;
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = Theme.ButtonFont;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton1.IconColor = Theme.TextPrimary;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 16;
            iconButton1.Margin = new Padding(8, 6, 0, 6);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(104, 36);
            iconButton1.TabIndex = 1;
            iconButton1.Text = "Refresh";
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            tableInvoiceTop.Controls.Add(iconButton1, 1, 0);

            panelSearchInvoice.BackColor = Theme.PageBg;
            panelSearchInvoice.Dock = DockStyle.Fill;
            panelSearchInvoice.Location = new Point(0, 48);
            panelSearchInvoice.Margin = Padding.Empty;
            panelSearchInvoice.Name = "panelSearchInvoice";
            panelSearchInvoice.Size = new Size(1032, 60);
            panelSearchInvoice.Controls.Add(textBox1Host);
            panelSearchInvoice.Controls.Add(label1);
            panelSearchInvoice.Controls.Add(iconButton1);
            tableInvoiceTop.Controls.Add(panelSearchInvoice, 0, 1);

            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Name = "label1";
            label1.Text = "Customer Name";
            label1.Visible = false;

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = Theme.BodyFont;
            textBox1.ForeColor = Theme.TextPrimary;
            textBox1.Location = new Point(36, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search by customer name...";
            textBox1.Size = new Size(330, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged_1;

            iconSearchInvoice.BackColor = Color.White;
            iconSearchInvoice.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconSearchInvoice.IconColor = Theme.TextSecondary;
            iconSearchInvoice.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconSearchInvoice.IconSize = 14;
            iconSearchInvoice.Location = new Point(10, 8);
            iconSearchInvoice.Name = "iconSearchInvoice";
            iconSearchInvoice.Size = new Size(20, 20);
            iconSearchInvoice.SizeMode = PictureBoxSizeMode.CenterImage;
            iconSearchInvoice.TabIndex = 0;
            iconSearchInvoice.TabStop = false;

            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Location = new Point(0, 12);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.Size = new Size(380, 36);
            textBox1Host.TabIndex = 0;
            textBox1Host.LeftAccessory = iconSearchInvoice;

            // ── Grid card ──────────────────────────────────────────────────
            cardInvoiceGrid.Dock = DockStyle.Fill;
            cardInvoiceGrid.Location = new Point(0, 116);
            cardInvoiceGrid.Name = "cardInvoiceGrid";
            cardInvoiceGrid.Padding = new Padding(8);
            cardInvoiceGrid.Size = new Size(1152, 724);
            cardInvoiceGrid.TabIndex = 1;
            cardInvoiceGrid.Title = "";
            cardInvoiceGrid.Body.Controls.Add(emptyStateInvoices);
            cardInvoiceGrid.Body.Controls.Add(dataGridView1);

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Theme.CardBg;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                Column1, Column2, Column6, Column3, Column4, Column9, Column7, Column8, Column10, Column5
            });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1136, 708);
            dataGridView1.TabIndex = 8;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;

            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column1.FillWeight = 7F;
            Column1.HeaderText = "ID";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;

            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 20F;
            Column2.HeaderText = "Customer";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;

            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.HeaderText = "Path";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Visible = false;

            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 14F;
            Column3.HeaderText = "Date";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;

            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 12F;
            Column4.HeaderText = "Sale";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;

            Column9.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column9.FillWeight = 12F;
            Column9.HeaderText = "Purchase";
            Column9.Name = "Column9";
            Column9.ReadOnly = true;

            Column7.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column7.FillWeight = 11F;
            Column7.HeaderText = "Profit";
            Column7.Name = "Column7";
            Column7.ReadOnly = true;

            Column8.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column8.FillWeight = 12F;
            Column8.HeaderText = "Received";
            Column8.Name = "Column8";
            Column8.ReadOnly = true;

            Column10.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column10.FillWeight = 10F;
            Column10.HeaderText = "Credit";
            Column10.Name = "Column10";
            Column10.ReadOnly = true;

            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Column5.FlatStyle = FlatStyle.Flat;
            Column5.HeaderText = "PDF";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            Column5.Resizable = DataGridViewTriState.False;
            Column5.Text = "Open PDF";
            Column5.ToolTipText = "Open the invoice PDF";
            Column5.UseColumnTextForButtonValue = true;
            Column5.Width = 100;

            emptyStateInvoices.Dock = DockStyle.Fill;
            emptyStateInvoices.Icon = FontAwesome.Sharp.IconChar.FileInvoice;
            emptyStateInvoices.Location = new Point(0, 0);
            emptyStateInvoices.Name = "emptyStateInvoices";
            emptyStateInvoices.Size = new Size(1136, 708);
            emptyStateInvoices.TabIndex = 1;
            emptyStateInvoices.Text = "No invoices yet";
            emptyStateInvoices.Visible = false;

            // ── Invoice ────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(cardInvoiceGrid);
            Controls.Add(panel1);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "Invoice";
            Padding = new Padding(24);
            Size = new Size(1200, 888);
            Load += Invoice_Load;

            panel1.ResumeLayout(false);
            tableInvoiceTop.ResumeLayout(false);
            panelSearchInvoice.ResumeLayout(false);
            panelSearchInvoice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconSearchInvoice).EndInit();
            cardInvoiceGrid.ResumeLayout(false);
            cardInvoiceGrid.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Panel panel1;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private Label label1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewButtonColumn Column5;
        private TableLayoutPanel tableInvoiceTop;
        private Label labelPageTitle;
        private Panel panelSearchInvoice;
        private FontAwesome.Sharp.IconPictureBox iconSearchInvoice;
        private CardPanel cardInvoiceGrid;
        private EmptyState emptyStateInvoices;
    }
}
