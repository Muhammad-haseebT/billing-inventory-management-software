using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class overall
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
            tableCustomerTop = new TableLayoutPanel();
            labelPageTitle = new Label();
            panelSearchCustomer = new Panel();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            iconSearchCustomer = new FontAwesome.Sharp.IconPictureBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            label1 = new Label();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            panel2 = new Panel();
            tableTotals = new TableLayoutPanel();
            cardTotalReceived = new CardPanel();
            textBox3 = new TextBox();
            textBox3Host = new InputHost(textBox3);
            label3 = new Label();
            cardTotalCredit = new CardPanel();
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            label2 = new Label();
            panel3 = new Panel();
            cardCustomerGrid = new CardPanel();
            dataGridView1 = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            emptyStateCustomers = new EmptyState();
            panel1.SuspendLayout();
            tableCustomerTop.SuspendLayout();
            panelSearchCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconSearchCustomer).BeginInit();
            panel2.SuspendLayout();
            tableTotals.SuspendLayout();
            cardTotalReceived.SuspendLayout();
            cardTotalReceived.Body.SuspendLayout();
            cardTotalCredit.SuspendLayout();
            cardTotalCredit.Body.SuspendLayout();
            panel3.SuspendLayout();
            cardCustomerGrid.SuspendLayout();
            cardCustomerGrid.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();

            // ── Top area: title, search and total cards ────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 0, 0, 8);
            panel1.Size = new Size(1152, 116);
            panel1.TabIndex = 10;
            panel1.Controls.Add(tableCustomerTop);

            tableCustomerTop.BackColor = Theme.PageBg;
            tableCustomerTop.ColumnCount = 2;
            tableCustomerTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableCustomerTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tableCustomerTop.Dock = DockStyle.Fill;
            tableCustomerTop.Location = new Point(0, 0);
            tableCustomerTop.Margin = Padding.Empty;
            tableCustomerTop.Name = "tableCustomerTop";
            tableCustomerTop.RowCount = 2;
            tableCustomerTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tableCustomerTop.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableCustomerTop.Size = new Size(1152, 108);
            tableCustomerTop.TabIndex = 0;

            labelPageTitle.AutoSize = false;
            labelPageTitle.BackColor = Theme.PageBg;
            labelPageTitle.Dock = DockStyle.Fill;
            labelPageTitle.Font = Theme.PageTitleFont;
            labelPageTitle.ForeColor = Theme.TextPrimary;
            labelPageTitle.Margin = Padding.Empty;
            labelPageTitle.Name = "labelPageTitle";
            labelPageTitle.Text = "Customer Ledger";
            labelPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            tableCustomerTop.Controls.Add(labelPageTitle, 0, 0);

            panelSearchCustomer.BackColor = Theme.PageBg;
            panelSearchCustomer.Dock = DockStyle.Fill;
            panelSearchCustomer.Location = new Point(0, 48);
            panelSearchCustomer.Margin = Padding.Empty;
            panelSearchCustomer.Name = "panelSearchCustomer";
            panelSearchCustomer.Size = new Size(720, 60);
            panelSearchCustomer.Controls.Add(textBox1Host);
            panelSearchCustomer.Controls.Add(iconButton2);
            panelSearchCustomer.Controls.Add(iconButton1);
            panelSearchCustomer.Controls.Add(label1);
            tableCustomerTop.Controls.Add(panelSearchCustomer, 0, 1);

            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Name = "label1";
            label1.Text = "Search by Name";
            label1.Visible = false;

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

            iconSearchCustomer.BackColor = Color.White;
            iconSearchCustomer.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconSearchCustomer.IconColor = Theme.TextSecondary;
            iconSearchCustomer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconSearchCustomer.IconSize = 14;
            iconSearchCustomer.Location = new Point(10, 8);
            iconSearchCustomer.Name = "iconSearchCustomer";
            iconSearchCustomer.Size = new Size(20, 20);
            iconSearchCustomer.SizeMode = PictureBoxSizeMode.CenterImage;
            iconSearchCustomer.TabIndex = 0;
            iconSearchCustomer.TabStop = false;

            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Location = new Point(0, 12);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.Size = new Size(380, 36);
            textBox1Host.TabIndex = 0;
            textBox1Host.LeftAccessory = iconSearchCustomer;

            // iconButton1 - old Search button with no handler (BUG-030): hidden, kept present
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = Theme.ButtonFont;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconButton1.IconColor = Theme.TextSecondary;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 16;
            iconButton1.Location = new Point(392, 12);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(36, 36);
            iconButton1.Text = "";
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Visible = false;

            iconButton2.Cursor = Cursors.Hand;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = Theme.ButtonFont;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton2.IconColor = Theme.TextPrimary;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 18;
            iconButton2.Location = new Point(392, 12);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(36, 36);
            iconButton2.TabIndex = 4;
            iconButton2.Text = "";
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;

            // Two total cards on the right (same textboxes, restyled as card values)
            panel2.Anchor = AnchorStyles.Right;
            panel2.BackColor = Theme.PageBg;
            panel2.Location = new Point(732, 24);
            panel2.Margin = Padding.Empty;
            panel2.Name = "panel2";
            panel2.Size = new Size(420, 60);
            panel2.TabIndex = 11;
            panel2.Controls.Add(tableTotals);
            tableCustomerTop.Controls.Add(panel2, 1, 0);
            tableCustomerTop.SetRowSpan(panel2, 2);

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
            cardTotalReceived.Body.Controls.Add(textBox3Host);
            cardTotalReceived.Body.Controls.Add(label3);

            label3.AutoSize = false;
            label3.BackColor = Theme.CardBg;
            label3.Dock = DockStyle.Top;
            label3.Font = Theme.SmallFont;
            label3.ForeColor = Theme.TextSecondary;
            label3.Height = 16;
            label3.Name = "label3";
            label3.Text = "Total Received";
            label3.TextAlign = ContentAlignment.MiddleLeft;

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

            cardTotalCredit.Dock = DockStyle.Fill;
            cardTotalCredit.Margin = Padding.Empty;
            cardTotalCredit.Name = "cardTotalCredit";
            cardTotalCredit.Padding = new Padding(12, 8, 12, 8);
            cardTotalCredit.Size = new Size(198, 60);
            cardTotalCredit.TabIndex = 1;
            cardTotalCredit.Title = "";
            cardTotalCredit.Body.Controls.Add(textBox2Host);
            cardTotalCredit.Body.Controls.Add(label2);

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Dock = DockStyle.Top;
            label2.Font = Theme.SmallFont;
            label2.ForeColor = Theme.TextSecondary;
            label2.Height = 16;
            label2.Name = "label2";
            label2.Text = "Total Credit";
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

            // ── Grid card ──────────────────────────────────────────────────
            panel3.BackColor = Theme.PageBg;
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 116);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(0, 8, 0, 0);
            panel3.Size = new Size(1152, 724);
            panel3.TabIndex = 12;
            panel3.Controls.Add(cardCustomerGrid);

            cardCustomerGrid.Dock = DockStyle.Fill;
            cardCustomerGrid.Location = new Point(0, 8);
            cardCustomerGrid.Name = "cardCustomerGrid";
            cardCustomerGrid.Padding = new Padding(8);
            cardCustomerGrid.Size = new Size(1152, 716);
            cardCustomerGrid.TabIndex = 0;
            cardCustomerGrid.Title = "";
            cardCustomerGrid.Body.Controls.Add(emptyStateCustomers);
            cardCustomerGrid.Body.Controls.Add(dataGridView1);

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Theme.CardBg;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                Column2, Column3, Column4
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
            dataGridView1.TabIndex = 7;

            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 40F;
            Column2.HeaderText = "Customer";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;

            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 30F;
            Column3.HeaderText = "Credit";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;

            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 30F;
            Column4.HeaderText = "Received";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;

            emptyStateCustomers.Dock = DockStyle.Fill;
            emptyStateCustomers.Icon = FontAwesome.Sharp.IconChar.Users;
            emptyStateCustomers.Location = new Point(0, 0);
            emptyStateCustomers.Name = "emptyStateCustomers";
            emptyStateCustomers.Size = new Size(1136, 700);
            emptyStateCustomers.TabIndex = 1;
            emptyStateCustomers.Text = "No customers yet";
            emptyStateCustomers.Visible = false;

            // ── overall ────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(panel3);
            Controls.Add(panel1);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "overall";
            Padding = new Padding(24);
            Size = new Size(1200, 888);

            panel1.ResumeLayout(false);
            tableCustomerTop.ResumeLayout(false);
            panelSearchCustomer.ResumeLayout(false);
            panelSearchCustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconSearchCustomer).EndInit();
            panel2.ResumeLayout(false);
            tableTotals.ResumeLayout(false);
            cardTotalReceived.ResumeLayout(false);
            cardTotalReceived.Body.ResumeLayout(false);
            cardTotalReceived.Body.PerformLayout();
            cardTotalCredit.ResumeLayout(false);
            cardTotalCredit.Body.ResumeLayout(false);
            cardTotalCredit.Body.PerformLayout();
            panel3.ResumeLayout(false);
            cardCustomerGrid.ResumeLayout(false);
            cardCustomerGrid.Body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private DataGridView dataGridView1;
        private TextBox textBox3;
        private InputHost textBox3Host;
        private Label label3;
        private TextBox textBox2;
        private InputHost textBox2Host;
        private Label label2;
        private Panel panel2;
        private FontAwesome.Sharp.IconButton iconButton2;
        private Panel panel1;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private FontAwesome.Sharp.IconButton iconButton1;
        private Label label1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private TableLayoutPanel tableCustomerTop;
        private Label labelPageTitle;
        private Panel panelSearchCustomer;
        private FontAwesome.Sharp.IconPictureBox iconSearchCustomer;
        private TableLayoutPanel tableTotals;
        private CardPanel cardTotalReceived;
        private CardPanel cardTotalCredit;
        private CardPanel cardCustomerGrid;
        private EmptyState emptyStateCustomers;
    }
}
