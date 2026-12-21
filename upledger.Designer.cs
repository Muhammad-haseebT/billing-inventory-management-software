using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class upledger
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
            cardPayment = new CardPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            labelPaymentCaption = new Label();
            labelCustomer = new Label();
            tableCustomerRow = new TableLayoutPanel();
            comboBox1 = new ComboBox();
            comboBox1Host = new InputHost(comboBox1);
            iconButton2 = new FontAwesome.Sharp.IconButton();
            panelOutstanding = new Panel();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            label3 = new Label();
            label2 = new Label();
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            iconButton1 = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            cardPayment.SuspendLayout();
            cardPayment.Body.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableCustomerRow.SuspendLayout();
            panelOutstanding.SuspendLayout();
            SuspendLayout();

            // ── Page container ─────────────────────────────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1152, 840);
            panel1.TabIndex = 3;
            panel1.Controls.Add(cardPayment);

            // ── Centered form card (width 560) ─────────────────────────────
            cardPayment.CornerRadius = Theme.CardRadius;
            cardPayment.Location = new Point(296, 220);
            cardPayment.Name = "cardPayment";
            cardPayment.Padding = new Padding(28);
            cardPayment.Size = new Size(560, 360);
            cardPayment.TabIndex = 0;
            cardPayment.Title = "";
            cardPayment.Body.Controls.Add(tableLayoutPanel1);

            tableLayoutPanel1.BackColor = Theme.CardBg;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = Padding.Empty;
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 10;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // heading
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // caption
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // customer label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // customer dropdown + refresh
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F)); // outstanding display
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // amount label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // amount input
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); // save button
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F)); // spacer
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // filler
            tableLayoutPanel1.Size = new Size(504, 304);
            tableLayoutPanel1.TabIndex = 0;

            label1.AutoSize = false;
            label1.BackColor = Theme.CardBg;
            label1.Dock = DockStyle.Fill;
            label1.Font = Theme.PageTitleFont;
            label1.ForeColor = Theme.TextPrimary;
            label1.Margin = Padding.Empty;
            label1.Name = "label1";
            label1.Text = "Update Customer Payment";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label1, 0, 0);

            labelPaymentCaption.AutoSize = false;
            labelPaymentCaption.BackColor = Theme.CardBg;
            labelPaymentCaption.Dock = DockStyle.Fill;
            labelPaymentCaption.Font = Theme.SmallFont;
            labelPaymentCaption.ForeColor = Theme.TextSecondary;
            labelPaymentCaption.Margin = Padding.Empty;
            labelPaymentCaption.Name = "labelPaymentCaption";
            labelPaymentCaption.Text = "Record a payment against a customer's outstanding credit.";
            labelPaymentCaption.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(labelPaymentCaption, 0, 1);

            labelCustomer.AutoSize = false;
            labelCustomer.BackColor = Theme.CardBg;
            labelCustomer.Dock = DockStyle.Fill;
            labelCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCustomer.ForeColor = Theme.TextPrimary;
            labelCustomer.Margin = Padding.Empty;
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Text = "Select Customer";
            labelCustomer.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(labelCustomer, 0, 2);

            tableCustomerRow.BackColor = Theme.CardBg;
            tableCustomerRow.ColumnCount = 2;
            tableCustomerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableCustomerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 44F));
            tableCustomerRow.Dock = DockStyle.Fill;
            tableCustomerRow.Location = new Point(0, 84);
            tableCustomerRow.Margin = Padding.Empty;
            tableCustomerRow.Name = "tableCustomerRow";
            tableCustomerRow.RowCount = 1;
            tableCustomerRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableCustomerRow.Size = new Size(504, 40);
            tableCustomerRow.TabIndex = 1;
            tableLayoutPanel1.Controls.Add(tableCustomerRow, 0, 3);

            comboBox1.BackColor = Color.White;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = Theme.BodyFont;
            comboBox1.ForeColor = Theme.TextPrimary;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(10, 6);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(440, 25);
            comboBox1.TabIndex = 4;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1Host.BackColor = Theme.InputBg;
            comboBox1Host.BorderColor = Theme.InputBorder;
            comboBox1Host.CornerRadius = Theme.CardRadius;
            comboBox1Host.Dock = DockStyle.Fill;
            comboBox1Host.FocusColor = Theme.Accent;
            comboBox1Host.Margin = new Padding(0, 2, 8, 2);
            comboBox1Host.Name = "comboBox1Host";
            comboBox1Host.ShowFocusRing = true;
            comboBox1Host.TabIndex = 0;
            tableCustomerRow.Controls.Add(comboBox1Host, 0, 0);

            iconButton2.Cursor = Cursors.Hand;
            iconButton2.Dock = DockStyle.Fill;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton2.IconColor = Theme.TextPrimary;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 18;
            iconButton2.Margin = new Padding(0, 2, 0, 2);
            iconButton2.Name = "iconButton2";
            iconButton2.TabIndex = 5;
            iconButton2.Text = "";
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            tableCustomerRow.Controls.Add(iconButton2, 1, 0);

            // Outstanding display: large, read-only
            panelOutstanding.BackColor = Theme.SubtleBg;
            panelOutstanding.Dock = DockStyle.Fill;
            panelOutstanding.Location = new Point(0, 130);
            panelOutstanding.Margin = new Padding(0, 6, 0, 0);
            panelOutstanding.Name = "panelOutstanding";
            panelOutstanding.Padding = new Padding(14, 0, 10, 0);
            panelOutstanding.Size = new Size(504, 46);
            panelOutstanding.TabIndex = 2;
            panelOutstanding.Controls.Add(textBox1Host);
            panelOutstanding.Controls.Add(label3);

            label3.AutoSize = false;
            label3.BackColor = Theme.SubtleBg;
            label3.Dock = DockStyle.Left;
            label3.Font = Theme.BodyFont;
            label3.ForeColor = Theme.TextSecondary;
            label3.Name = "label3";
            label3.Size = new Size(140, 46);
            label3.Text = "Outstanding Credit";
            label3.TextAlign = ContentAlignment.MiddleLeft;

            textBox1.BackColor = Theme.SubtleBg;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            textBox1.ForeColor = Theme.TextSecondary;
            textBox1.Location = new Point(0, 4);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.TabStop = false;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1Host.BackColor = Theme.SubtleBg;
            textBox1Host.Bordered = false;
            textBox1Host.Dock = DockStyle.Fill;
            textBox1Host.Location = new Point(140, 0);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.Padding = new Padding(4, 0, 4, 0);
            textBox1Host.ShowFocusRing = false;
            textBox1Host.Size = new Size(354, 46);
            textBox1Host.TabIndex = 0;

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Theme.TextPrimary;
            label2.Margin = Padding.Empty;
            label2.Name = "label2";
            label2.Text = "Amount Received";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label2, 0, 5);

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = Theme.BodyFont;
            textBox2.ForeColor = Theme.TextPrimary;
            textBox2.Location = new Point(10, 8);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Enter amount received";
            textBox2.Size = new Size(480, 23);
            textBox2.TabIndex = 2;
            textBox2Host.BackColor = Theme.InputBg;
            textBox2Host.BorderColor = Theme.InputBorder;
            textBox2Host.CornerRadius = Theme.CardRadius;
            textBox2Host.Dock = DockStyle.Fill;
            textBox2Host.FocusColor = Theme.Accent;
            textBox2Host.Margin = new Padding(0, 2, 0, 2);
            textBox2Host.Name = "textBox2Host";
            textBox2Host.ShowFocusRing = true;
            textBox2Host.TabIndex = 4;
            tableLayoutPanel1.Controls.Add(textBox2Host, 0, 6);

            iconButton1.Cursor = Cursors.Hand;
            iconButton1.Dock = DockStyle.Fill;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = Theme.ButtonFont;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Save;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 18;
            iconButton1.ImageAlign = ContentAlignment.MiddleCenter;
            iconButton1.Margin = new Padding(0, 8, 0, 2);
            iconButton1.Name = "iconButton1";
            iconButton1.TabIndex = 3;
            iconButton1.Text = "Save Payment";
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            tableLayoutPanel1.Controls.Add(iconButton1, 0, 7);

            // ── upledger ───────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(panel1);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "upledger";
            Padding = new Padding(24);
            Size = new Size(1200, 888);

            panel1.ResumeLayout(false);
            cardPayment.ResumeLayout(false);
            cardPayment.Body.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableCustomerRow.ResumeLayout(false);
            panelOutstanding.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CardPanel cardPayment;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox comboBox1;
        private InputHost comboBox1Host;
        private Label labelCustomer;
        private Label labelPaymentCaption;
        private TableLayoutPanel tableCustomerRow;
        private Panel panelOutstanding;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TextBox textBox2;
        private InputHost textBox2Host;
        private Label label2;
        private Label label1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private Label label3;
    }
}
