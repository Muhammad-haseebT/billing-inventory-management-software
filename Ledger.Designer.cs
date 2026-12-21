using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class Ledger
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
            tableLedgerTop = new TableLayoutPanel();
            labelPageTitle = new Label();
            panelSearchLedger = new Panel();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            iconSearchLedger = new FontAwesome.Sharp.IconPictureBox();
            label1 = new Label();
            panel2 = new Panel();
            tableTotals = new TableLayoutPanel();
            cardTotalReceived = new CardPanel();
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            label2 = new Label();
            cardTotalCredit = new CardPanel();
            textBox3 = new TextBox();
            textBox3Host = new InputHost(textBox3);
            label3 = new Label();
            panel3 = new Panel();
            cardLedgerGrid = new CardPanel();
            dataGridView1 = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            emptyStateLedger = new EmptyState();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            tableLedgerTop.SuspendLayout();
            panelSearchLedger.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconSearchLedger).BeginInit();
            panel2.SuspendLayout();
            tableTotals.SuspendLayout();
            cardTotalReceived.SuspendLayout();
            cardTotalReceived.Body.SuspendLayout();
            cardTotalCredit.SuspendLayout();
            cardTotalCredit.Body.SuspendLayout();
            panel3.SuspendLayout();
            cardLedgerGrid.SuspendLayout();
            cardLedgerGrid.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();

            // ── Top area: title, search and total cards ────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 0, 0, 8);
            panel1.Size = new Size(1152, 116);
            panel1.TabIndex = 0;
            panel1.Controls.Add(tableLedgerTop);

            tableLedgerTop.BackColor = Theme.PageBg;
            tableLedgerTop.ColumnCount = 2;
            tableLedgerTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLedgerTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableLedgerTop.Dock = DockStyle.Fill;
            tableLedgerTop.Location = new Point(0, 0);
            tableLedgerTop.Margin = Padding.Empty;
            tableLedgerTop.Name = "tableLedgerTop";
            tableLedgerTop.RowCount = 2;
            tableLedgerTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tableLedgerTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLedgerTop.Size = new Size(1152, 108);
            tableLedgerTop.TabIndex = 0;

            labelPageTitle.AutoSize = false;
            labelPageTitle.BackColor = Theme.PageBg;
            labelPageTitle.Dock = DockStyle.Fill;
            labelPageTitle.Font = Theme.PageTitleFont;
            labelPageTitle.ForeColor = Theme.TextPrimary;
            labelPageTitle.Margin = Padding.Empty;
            labelPageTitle.Name = "labelPageTitle";
            labelPageTitle.Text = "Ledger";
            labelPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableLedgerTop.Controls.Add(labelPageTitle, 0, 0);

            panelSearchLedger.BackColor = Theme.PageBg;
            panelSearchLedger.Dock = DockStyle.Fill;
            panelSearchLedger.Location = new Point(0, 48);
            panelSearchLedger.Margin = Padding.Empty;
            panelSearchLedger.Name = "panelSearchLedger";
            panelSearchLedger.Size = new Size(720, 60);
            panelSearchLedger.Controls.Add(textBox1Host);
            panelSearchLedger.Controls.Add(iconButton1);
            panelSearchLedger.Controls.Add(label1);
            tableLedgerTop.Controls.Add(panelSearchLedger, 0, 1);

            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Name = "label1";
            label1.Text = "Search:";
            label1.Visible = false;
            label1.Click += label1_Click;

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = Theme.BodyFont;
            textBox1.ForeColor = Theme.TextPrimary;
            textBox1.Location = new Point(36, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search by customer name...";
            textBox1.Size = new Size(330, 23);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;

            iconSearchLedger.BackColor = Color.White;
            iconSearchLedger.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconSearchLedger.IconColor = Theme.TextSecondary;
            iconSearchLedger.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconSearchLedger.IconSize = 14;
            iconSearchLedger.Location = new Point(10, 8);
            iconSearchLedger.Name = "iconSearchLedger";
            iconSearchLedger.Size = new Size(20, 20);
            iconSearchLedger.SizeMode = PictureBoxSizeMode.CenterImage;
            iconSearchLedger.TabIndex = 0;
            iconSearchLedger.TabStop = false;

            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Location = new Point(0, 12);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.Size = new Size(380, 36);
            textBox1Host.TabIndex = 0;
            textBox1Host.LeftAccessory = iconSearchLedger;

            iconButton1.Cursor = Cursors.Hand;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = Theme.ButtonFont;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton1.IconColor = Theme.TextPrimary;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 18;
            iconButton1.Location = new Point(392, 12);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(36, 36);
            iconButton1.TabIndex = 1;
            iconButton1.Text = "";
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;

            // Two total cards on the right (same textboxes, restyled as card values)
            panel2.Anchor = AnchorStyles.Right;
            panel2.BackColor = Theme.PageBg;
            panel2.Location = new Point(732, 24);
            panel2.Margin = Padding.Empty;
            panel2.Name = "panel2";
            panel2.Size = new Size(420, 60);
            panel2.TabIndex = 1;
            panel2.Controls.Add(tableTotals);
            tableLedgerTop.Controls.Add(panel2, 1, 0);
            tableLedgerTop.SetRowSpan(panel2, 2);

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
            tableTotals.Size = new Size(420, 60);
            tableTotals.TabIndex = 0;
            tableTotals.Controls.Add(cardTotalReceived, 0, 0);
            tableTotals.Controls.Add(cardTotalCredit, 1, 0);

            cardTotalReceived.Dock = DockStyle.Fill;
            cardTotalReceived.Margin = new Padding(0, 0, 12, 0);
            cardTotalReceived.Name = "cardTotalReceived";
            cardTotalReceived.Padding = new Padding(12, 8, 12, 8);
            cardTotalReceived.Size = new Size(198, 60);
            cardTotalReceived.TabIndex = 0;
            cardTotalReceived.Title = "";
            cardTotalReceived.Body.Controls.Add(textBox2Host);
            cardTotalReceived.Body.Controls.Add(label2);

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Dock = DockStyle.Top;
            label2.Font = Theme.SmallFont;
            label2.ForeColor = Theme.TextSecondary;
            label2.Height = 16;
            label2.Name = "label2";
            label2.Text = "Total Received";
            label2.TextAlign = ContentAlignment.MiddleLeft;

            textBox2.BackColor = Theme.CardBg;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBox2.ForeColor = Theme.TextPrimary;
            textBox2.Location = new Point(4, 0);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.TabStop = false;
            textBox2.TextAlign = HorizontalAlignment.Right;

            textBox2Host.BackColor = Theme.CardBg;
            textBox2Host.Bordered = false;
            textBox2Host.Dock = DockStyle.Fill;
            textBox2Host.Location = new Point(0, 16);
            textBox2Host.Name = "textBox2Host";
            textBox2Host.Padding = new Padding(4, 0, 4, 0);
            textBox2Host.ShowFocusRing = false;
            textBox2Host.Size = new Size(174, 28);
            textBox2Host.TabIndex = 0;

            cardTotalCredit.Dock = DockStyle.Fill;
            cardTotalCredit.Margin = Padding.Empty;
            cardTotalCredit.Name = "cardTotalCredit";
            cardTotalCredit.Padding = new Padding(12, 8, 12, 8);
            cardTotalCredit.Size = new Size(198, 60);
            cardTotalCredit.TabIndex = 1;
            cardTotalCredit.Title = "";
            cardTotalCredit.Body.Controls.Add(textBox3Host);
            cardTotalCredit.Body.Controls.Add(label3);

            label3.AutoSize = false;
            label3.BackColor = Theme.CardBg;
            label3.Dock = DockStyle.Top;
            label3.Font = Theme.SmallFont;
            label3.ForeColor = Theme.TextSecondary;
            label3.Height = 16;
            label3.Name = "label3";
            label3.Text = "Total Credit";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            label3.Click += label3_Click;

            textBox3.BackColor = Theme.CardBg;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBox3.ForeColor = Theme.TextPrimary;
            textBox3.Location = new Point(4, 0);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.TabStop = false;
            textBox3.TextAlign = HorizontalAlignment.Right;

            textBox3Host.BackColor = Theme.CardBg;
            textBox3Host.Bordered = false;
            textBox3Host.Dock = DockStyle.Fill;
            textBox3Host.Location = new Point(0, 16);
            textBox3Host.Name = "textBox3Host";
            textBox3Host.Padding = new Padding(4, 0, 4, 0);
            textBox3Host.ShowFocusRing = false;
            textBox3Host.Size = new Size(174, 28);
            textBox3Host.TabIndex = 0;

            // ── Grid card ──────────────────────────────────────────────────
            panel3.BackColor = Theme.PageBg;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 116);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(0, 8, 0, 0);
            panel3.Size = new Size(1152, 724);
            panel3.TabIndex = 2;
            panel3.Controls.Add(cardLedgerGrid);

            cardLedgerGrid.Dock = DockStyle.Fill;
            cardLedgerGrid.Location = new Point(0, 8);
            cardLedgerGrid.Name = "cardLedgerGrid";
            cardLedgerGrid.Padding = new Padding(8);
            cardLedgerGrid.Size = new Size(1152, 716);
            cardLedgerGrid.TabIndex = 0;
            cardLedgerGrid.Title = "";
            cardLedgerGrid.Body.Controls.Add(emptyStateLedger);
            cardLedgerGrid.Body.Controls.Add(dataGridView1);

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Theme.CardBg;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                Column2, Column3, Column4, Column5, Column6
            });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 36;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1136, 700);
            dataGridView1.TabIndex = 0;

            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 30F;
            Column2.HeaderText = "Customer";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;

            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 14F;
            Column3.HeaderText = "Invoice ID";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;

            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 18F;
            Column4.HeaderText = "Sale";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;

            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column5.FillWeight = 19F;
            Column5.HeaderText = "Received";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;

            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.FillWeight = 19F;
            Column6.HeaderText = "Credit";
            Column6.Name = "Column6";
            Column6.ReadOnly = true;

            emptyStateLedger.Dock = DockStyle.Fill;
            emptyStateLedger.Icon = FontAwesome.Sharp.IconChar.MagnifyingGlassDollar;
            emptyStateLedger.Location = new Point(0, 0);
            emptyStateLedger.Name = "emptyStateLedger";
            emptyStateLedger.Size = new Size(1136, 700);
            emptyStateLedger.TabIndex = 1;
            emptyStateLedger.Text = "No ledger entries yet";
            emptyStateLedger.Visible = false;

            // ── Ledger ─────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "Ledger";
            Padding = new Padding(24);
            Size = new Size(1200, 888);

            panel1.ResumeLayout(false);
            tableLedgerTop.ResumeLayout(false);
            panelSearchLedger.ResumeLayout(false);
            panelSearchLedger.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconSearchLedger).EndInit();
            panel2.ResumeLayout(false);
            tableTotals.ResumeLayout(false);
            cardTotalReceived.ResumeLayout(false);
            cardTotalReceived.Body.ResumeLayout(false);
            cardTotalReceived.Body.PerformLayout();
            cardTotalCredit.ResumeLayout(false);
            cardTotalCredit.Body.ResumeLayout(false);
            cardTotalCredit.Body.PerformLayout();
            panel3.ResumeLayout(false);
            cardLedgerGrid.ResumeLayout(false);
            cardLedgerGrid.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private TextBox textBox2;
        private InputHost textBox2Host;
        private Label label2;
        private TextBox textBox3;
        private InputHost textBox3Host;
        private Label label3;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TableLayoutPanel tableLedgerTop;
        private Label labelPageTitle;
        private Panel panelSearchLedger;
        private FontAwesome.Sharp.IconPictureBox iconSearchLedger;
        private TableLayoutPanel tableTotals;
        private CardPanel cardTotalReceived;
        private CardPanel cardTotalCredit;
        private CardPanel cardLedgerGrid;
        private EmptyState emptyStateLedger;
    }
}
