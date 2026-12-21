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
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            comboBox1 = new ComboBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            textBox1 = new TextBox();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1 - full fill container
            // 
            panel1.BackColor = Color.FromArgb(37, 32, 75);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Fill;
            panel1.Name = "panel1";
            panel1.TabIndex = 2;
            // 
            // tableLayoutPanel1 - centered layout grid
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.None;
            tableLayoutPanel1.Size = new Size(650, 520);
            tableLayoutPanel1.Location = new Point(200, 80);
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 0: heading
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 1: Select Product
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 2: New QTY
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 3: New PPrice
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 4: New Retail
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));  // Row 5: spacer
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 6: button
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(comboBox1, 1, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(textBox2, 1, 2);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(textBox3, 1, 3);
            tableLayoutPanel1.Controls.Add(new Label() { Text = "New Retail", Font = new Font("Segoe UI", 11F), ForeColor = Color.FromArgb(200, 190, 240), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 4);
            tableLayoutPanel1.Controls.Add(textBox1, 1, 4);
            tableLayoutPanel1.Controls.Add(iconButton1, 0, 6);
            tableLayoutPanel1.SetColumnSpan(label1, 2);
            tableLayoutPanel1.SetColumnSpan(iconButton1, 2);
            // 
            // label1 - "Update Stock" heading (spans both columns)
            // 
            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Name = "label1";
            label1.Dock = DockStyle.Fill;
            label1.TabIndex = 0;
            label1.Text = "Update Stock";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2 - "Select Product"
            // 
            label2.AutoSize = false;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label2.ForeColor = Color.FromArgb(200, 190, 240);
            label2.Name = "label2";
            label2.Dock = DockStyle.Fill;
            label2.TabIndex = 1;
            label2.Text = "Select Product";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // comboBox1 - product selector
            // 
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.BackColor = Color.FromArgb(50, 45, 100);
            comboBox1.ForeColor = Color.White;
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Name = "comboBox1";
            comboBox1.Dock = DockStyle.Fill;
            comboBox1.Margin = new Padding(0, 15, 0, 15);
            comboBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBox1.TabIndex = 4;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox1.Click += comboBox1_Click;
            // 
            // label3 - "New QTY"
            // 
            label3.AutoSize = false;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label3.ForeColor = Color.FromArgb(200, 190, 240);
            label3.Name = "label3";
            label3.Dock = DockStyle.Fill;
            label3.TabIndex = 1;
            label3.Text = "New QTY";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2 - new quantity input
            // 
            textBox2.BackColor = Color.FromArgb(50, 45, 100);
            textBox2.ForeColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Name = "textBox2";
            textBox2.Dock = DockStyle.Fill;
            textBox2.Margin = new Padding(0, 15, 0, 15);
            textBox2.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            textBox2.TabIndex = 2;
            // 
            // label4 - "New PPrice"
            // 
            label4.AutoSize = false;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label4.ForeColor = Color.FromArgb(200, 190, 240);
            label4.Name = "label4";
            label4.Dock = DockStyle.Fill;
            label4.TabIndex = 1;
            label4.Text = "New PPrice";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox3 - new purchase price input
            // 
            textBox3.BackColor = Color.FromArgb(50, 45, 100);
            textBox3.ForeColor = Color.White;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Name = "textBox3";
            textBox3.Dock = DockStyle.Fill;
            textBox3.Margin = new Padding(0, 15, 0, 15);
            textBox3.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            textBox3.TabIndex = 2;
            // 
            // textBox1 - new retail price input
            // 
            textBox1.BackColor = Color.FromArgb(50, 45, 100);
            textBox1.ForeColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Name = "textBox1";
            textBox1.Dock = DockStyle.Fill;
            textBox1.Margin = new Padding(0, 15, 0, 15);
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            textBox1.TabIndex = 2;
            // 
            // iconButton1 - Update Stock button (spans both columns)
            // 
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton1.FlatAppearance.BorderSize = 1;
            iconButton1.BackColor = Color.FromArgb(172, 126, 241);
            iconButton1.ForeColor = Color.White;
            iconButton1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Archive;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Anchor = AnchorStyles.None;
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(220, 52);
            iconButton1.TabIndex = 3;
            iconButton1.Text = "Update";
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            // 
            // stock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 32, 82);
            Controls.Add(panel1);
            Name = "stock";
            Padding = new Padding(0);
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox comboBox1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label3;
        private Label label2;
        private TextBox textBox1;
        private Label label4;
    }
}
