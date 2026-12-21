using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class stock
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
            cardStock = new CardPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            labelStockCaption = new Label();
            label2 = new Label();
            comboBox1 = new ComboBox();
            comboBox1Host = new InputHost(comboBox1);
            labelCurrentValues = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            label4 = new Label();
            textBox3 = new TextBox();
            textBox3Host = new InputHost(textBox3);
            label5 = new Label();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            iconButton1 = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            cardStock.SuspendLayout();
            cardStock.Body.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();

            // ── Page container ─────────────────────────────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1152, 840);
            panel1.TabIndex = 2;
            panel1.Controls.Add(cardStock);

            // ── Centered form card (width 560) ─────────────────────────────
            cardStock.CornerRadius = Theme.CardRadius;
            cardStock.Location = new Point(296, 200);
            cardStock.Name = "cardStock";
            cardStock.Padding = new Padding(28);
            cardStock.Size = new Size(560, 438);
            cardStock.TabIndex = 0;
            cardStock.Title = "";
            cardStock.Body.Controls.Add(tableLayoutPanel1);

            tableLayoutPanel1.BackColor = Theme.CardBg;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = Padding.Empty;
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 12;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // heading
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // caption
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // product label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // product combo
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // current values
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // new qty label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // new qty input
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // new pprice label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // new pprice input
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // new retail label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // new retail input
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); // update button
            tableLayoutPanel1.Size = new Size(504, 382);
            tableLayoutPanel1.TabIndex = 0;

            label1.AutoSize = false;
            label1.BackColor = Theme.CardBg;
            label1.Dock = DockStyle.Fill;
            label1.Font = Theme.PageTitleFont;
            label1.ForeColor = Theme.TextPrimary;
            label1.Margin = Padding.Empty;
            label1.Name = "label1";
            label1.Text = "Update Stock";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label1, 0, 0);

            labelStockCaption.AutoSize = false;
            labelStockCaption.BackColor = Theme.CardBg;
            labelStockCaption.Dock = DockStyle.Fill;
            labelStockCaption.Font = Theme.SmallFont;
            labelStockCaption.ForeColor = Theme.TextSecondary;
            labelStockCaption.Margin = Padding.Empty;
            labelStockCaption.Name = "labelStockCaption";
            labelStockCaption.Text = "Overwrite quantity and prices for a product.";
            labelStockCaption.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(labelStockCaption, 0, 1);

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Theme.TextPrimary;
            label2.Margin = Padding.Empty;
            label2.Name = "label2";
            label2.Text = "Select Product";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label2, 0, 2);

            comboBox1.BackColor = Color.White;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = Theme.BodyFont;
            comboBox1.ForeColor = Theme.TextPrimary;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(10, 6);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(484, 25);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1.Click += comboBox1_Click;
            comboBox1Host.BackColor = Theme.InputBg;
            comboBox1Host.BorderColor = Theme.InputBorder;
            comboBox1Host.CornerRadius = Theme.CardRadius;
            comboBox1Host.Dock = DockStyle.Fill;
            comboBox1Host.FocusColor = Theme.Accent;
            comboBox1Host.Margin = new Padding(0, 2, 0, 2);
            comboBox1Host.Name = "comboBox1Host";
            comboBox1Host.ShowFocusRing = true;
            comboBox1Host.TabIndex = 0;
            tableLayoutPanel1.Controls.Add(comboBox1Host, 0, 3);

            labelCurrentValues.AutoSize = false;
            labelCurrentValues.BackColor = Theme.CardBg;
            labelCurrentValues.Dock = DockStyle.Fill;
            labelCurrentValues.Font = Theme.SmallFont;
            labelCurrentValues.ForeColor = Theme.TextSecondary;
            labelCurrentValues.Margin = Padding.Empty;
            labelCurrentValues.Name = "labelCurrentValues";
            labelCurrentValues.Text = "Current values appear here after you pick a product.";
            labelCurrentValues.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(labelCurrentValues, 0, 4);

            label3.AutoSize = false;
            label3.BackColor = Theme.CardBg;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Theme.TextPrimary;
            label3.Margin = Padding.Empty;
            label3.Name = "label3";
            label3.Text = "New Quantity";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label3, 0, 5);

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = Theme.BodyFont;
            textBox2.ForeColor = Theme.TextPrimary;
            textBox2.Location = new Point(10, 8);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "New Quantity";
            textBox2.Size = new Size(484, 23);
            textBox2.TabIndex = 2;
            textBox2Host.BackColor = Theme.InputBg;
            textBox2Host.BorderColor = Theme.InputBorder;
            textBox2Host.CornerRadius = Theme.CardRadius;
            textBox2Host.Dock = DockStyle.Fill;
            textBox2Host.FocusColor = Theme.Accent;
            textBox2Host.Margin = new Padding(0, 2, 0, 2);
            textBox2Host.Name = "textBox2Host";
            textBox2Host.ShowFocusRing = true;
            textBox2Host.TabIndex = 1;
            tableLayoutPanel1.Controls.Add(textBox2Host, 0, 6);

            label4.AutoSize = false;
            label4.BackColor = Theme.CardBg;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Theme.TextPrimary;
            label4.Margin = Padding.Empty;
            label4.Name = "label4";
            label4.Text = "New Purchase Price";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label4, 0, 7);

            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = Theme.BodyFont;
            textBox3.ForeColor = Theme.TextPrimary;
            textBox3.Location = new Point(10, 8);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "New Purchase Price";
            textBox3.Size = new Size(484, 23);
            textBox3.TabIndex = 3;
            textBox3Host.BackColor = Theme.InputBg;
            textBox3Host.BorderColor = Theme.InputBorder;
            textBox3Host.CornerRadius = Theme.CardRadius;
            textBox3Host.Dock = DockStyle.Fill;
            textBox3Host.FocusColor = Theme.Accent;
            textBox3Host.Margin = new Padding(0, 2, 0, 2);
            textBox3Host.Name = "textBox3Host";
            textBox3Host.ShowFocusRing = true;
            textBox3Host.TabIndex = 2;
            tableLayoutPanel1.Controls.Add(textBox3Host, 0, 8);

            label5.AutoSize = false;
            label5.BackColor = Theme.CardBg;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Theme.TextPrimary;
            label5.Margin = Padding.Empty;
            label5.Name = "label5";
            label5.Text = "New Retail Price";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label5, 0, 9);

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = Theme.BodyFont;
            textBox1.ForeColor = Theme.TextPrimary;
            textBox1.Location = new Point(10, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "New Retail Price";
            textBox1.Size = new Size(484, 23);
            textBox1.TabIndex = 4;
            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.Dock = DockStyle.Fill;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Margin = new Padding(0, 2, 0, 2);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.TabIndex = 3;
            tableLayoutPanel1.Controls.Add(textBox1Host, 0, 10);

            iconButton1.Cursor = Cursors.Hand;
            iconButton1.Dock = DockStyle.Fill;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = Theme.ButtonFont;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Archive;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 18;
            iconButton1.ImageAlign = ContentAlignment.MiddleCenter;
            iconButton1.Margin = new Padding(0, 8, 0, 2);
            iconButton1.Name = "iconButton1";
            iconButton1.TabIndex = 5;
            iconButton1.Text = "Update Stock";
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            tableLayoutPanel1.Controls.Add(iconButton1, 0, 11);

            // ── stock ──────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(panel1);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "stock";
            Padding = new Padding(24);
            Size = new Size(1200, 888);

            panel1.ResumeLayout(false);
            cardStock.ResumeLayout(false);
            cardStock.Body.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private CardPanel cardStock;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox comboBox1;
        private InputHost comboBox1Host;
        private Label labelCurrentValues;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TextBox textBox3;
        private TextBox textBox2;
        private InputHost textBox2Host;
        private InputHost textBox3Host;
        private InputHost textBox1Host;
        private Label label3;
        private Label label2;
        private TextBox textBox1;
        private Label label4;
        private Label label5;
        private Label labelStockCaption;
    }
}
