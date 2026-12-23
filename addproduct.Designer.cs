using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    partial class addproduct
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
            cardAddProduct = new CardPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            labelAddCaption = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            label4 = new Label();
            label5 = new Label();
            textBox3 = new TextBox();
            textBox3Host = new InputHost(textBox3);
            textBox4 = new TextBox();
            textBox4Host = new InputHost(textBox4);
            label3 = new Label();
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            iconButton1 = new FontAwesome.Sharp.IconButton();
            btnClear = new Button();
            panel1.SuspendLayout();
            cardAddProduct.SuspendLayout();
            cardAddProduct.Body.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();

            // ── Page container ─────────────────────────────────────────────
            panel1.BackColor = Theme.PageBg;
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1152, 840);
            panel1.TabIndex = 1;
            panel1.Controls.Add(cardAddProduct);

            // ── Centered form card (width 560) ─────────────────────────────
            cardAddProduct.CornerRadius = Theme.CardRadius;
            cardAddProduct.Location = new Point(296, 200);
            cardAddProduct.Name = "cardAddProduct";
            cardAddProduct.Padding = new Padding(28);
            cardAddProduct.Size = new Size(560, 400);
            cardAddProduct.TabIndex = 0;
            cardAddProduct.Title = "";
            cardAddProduct.Body.Controls.Add(tableLayoutPanel1);

            tableLayoutPanel1.BackColor = Theme.CardBg;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = Padding.Empty;
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 10;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // heading
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // caption
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // Product Name label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // Product Name input
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // price labels
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // price inputs
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F)); // Quantity label
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // Quantity input
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); // Add button
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // Clear button
            tableLayoutPanel1.Size = new Size(504, 344);
            tableLayoutPanel1.TabIndex = 0;

            label1.AutoSize = false;
            label1.BackColor = Theme.CardBg;
            label1.Dock = DockStyle.Fill;
            label1.Font = Theme.PageTitleFont;
            label1.ForeColor = Theme.TextPrimary;
            label1.Margin = Padding.Empty;
            label1.Name = "label1";
            label1.Text = "Add Product";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.SetColumnSpan(label1, 2);

            labelAddCaption.AutoSize = false;
            labelAddCaption.BackColor = Theme.CardBg;
            labelAddCaption.Dock = DockStyle.Fill;
            labelAddCaption.Font = Theme.SmallFont;
            labelAddCaption.ForeColor = Theme.TextSecondary;
            labelAddCaption.Margin = Padding.Empty;
            labelAddCaption.Name = "labelAddCaption";
            labelAddCaption.Text = "Add a new product to the inventory.";
            labelAddCaption.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(labelAddCaption, 0, 1);
            tableLayoutPanel1.SetColumnSpan(labelAddCaption, 2);

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Theme.TextPrimary;
            label2.Margin = Padding.Empty;
            label2.Name = "label2";
            label2.Text = "Product Name";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label2, 0, 2);
            tableLayoutPanel1.SetColumnSpan(label2, 2);

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = Theme.BodyFont;
            textBox1.ForeColor = Theme.TextPrimary;
            textBox1.Location = new Point(10, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Product Name";
            textBox1.Size = new Size(484, 23);
            textBox1.TabIndex = 1;
            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.Dock = DockStyle.Fill;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Margin = new Padding(0, 2, 0, 2);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.TabIndex = 0;
            tableLayoutPanel1.Controls.Add(textBox1Host, 0, 3);
            tableLayoutPanel1.SetColumnSpan(textBox1Host, 2);

            label4.AutoSize = false;
            label4.BackColor = Theme.CardBg;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = Theme.TextPrimary;
            label4.Margin = new Padding(0, 0, 8, 0);
            label4.Name = "label4";
            label4.Text = "Purchase Price";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label4, 0, 4);

            label5.AutoSize = false;
            label5.BackColor = Theme.CardBg;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = Theme.TextPrimary;
            label5.Margin = new Padding(8, 0, 0, 0);
            label5.Name = "label5";
            label5.Text = "Retail Price";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label5, 1, 4);

            textBox3.BackColor = Color.White;
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = Theme.BodyFont;
            textBox3.ForeColor = Theme.TextPrimary;
            textBox3.Location = new Point(10, 8);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Purchase Price";
            textBox3.Size = new Size(224, 23);
            textBox3.TabIndex = 3;
            textBox3Host.BackColor = Theme.InputBg;
            textBox3Host.BorderColor = Theme.InputBorder;
            textBox3Host.CornerRadius = Theme.CardRadius;
            textBox3Host.Dock = DockStyle.Fill;
            textBox3Host.FocusColor = Theme.Accent;
            textBox3Host.Margin = new Padding(0, 2, 8, 2);
            textBox3Host.Name = "textBox3Host";
            textBox3Host.ShowFocusRing = true;
            textBox3Host.TabIndex = 2;
            tableLayoutPanel1.Controls.Add(textBox3Host, 0, 5);

            textBox4.BackColor = Color.White;
            textBox4.BorderStyle = BorderStyle.None;
            textBox4.Font = Theme.BodyFont;
            textBox4.ForeColor = Theme.TextPrimary;
            textBox4.Location = new Point(10, 8);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Retail Price";
            textBox4.Size = new Size(224, 23);
            textBox4.TabIndex = 4;
            textBox4Host.BackColor = Theme.InputBg;
            textBox4Host.BorderColor = Theme.InputBorder;
            textBox4Host.CornerRadius = Theme.CardRadius;
            textBox4Host.Dock = DockStyle.Fill;
            textBox4Host.FocusColor = Theme.Accent;
            textBox4Host.Margin = new Padding(8, 2, 0, 2);
            textBox4Host.Name = "textBox4Host";
            textBox4Host.ShowFocusRing = true;
            textBox4Host.TabIndex = 3;
            tableLayoutPanel1.Controls.Add(textBox4Host, 1, 5);

            label3.AutoSize = false;
            label3.BackColor = Theme.CardBg;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Theme.TextPrimary;
            label3.Margin = Padding.Empty;
            label3.Name = "label3";
            label3.Text = "Quantity";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            tableLayoutPanel1.Controls.Add(label3, 0, 6);
            tableLayoutPanel1.SetColumnSpan(label3, 2);

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = Theme.BodyFont;
            textBox2.ForeColor = Theme.TextPrimary;
            textBox2.Location = new Point(10, 8);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Quantity";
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
            textBox2Host.TabIndex = 4;
            tableLayoutPanel1.Controls.Add(textBox2Host, 0, 7);
            tableLayoutPanel1.SetColumnSpan(textBox2Host, 2);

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
            iconButton1.Text = "Add Product";
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            tableLayoutPanel1.Controls.Add(iconButton1, 0, 8);
            tableLayoutPanel1.SetColumnSpan(iconButton1, 2);

            btnClear.Cursor = Cursors.Hand;
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = Theme.ButtonFont;
            btnClear.ForeColor = Theme.TextPrimary;
            btnClear.Margin = new Padding(0, 6, 0, 4);
            btnClear.Name = "btnClear";
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            tableLayoutPanel1.Controls.Add(btnClear, 0, 9);
            tableLayoutPanel1.SetColumnSpan(btnClear, 2);

            // ── addproduct ─────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.PageBg;
            Controls.Add(panel1);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            Name = "addproduct";
            Padding = new Padding(24);
            Size = new Size(1200, 888);

            panel1.ResumeLayout(false);
            cardAddProduct.ResumeLayout(false);
            cardAddProduct.Body.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private CardPanel cardAddProduct;
        private TableLayoutPanel tableLayoutPanel1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private InputHost textBox2Host;
        private InputHost textBox3Host;
        private InputHost textBox4Host;
        private Label label3;
        private Label label2;
        private TextBox textBox4;
        private Label label4;
        private Label label5;
        private Label labelAddCaption;
        private Button btnClear;
    }
}
