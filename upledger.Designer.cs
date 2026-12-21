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
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            comboBox1 = new ComboBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1 - full fill container
            // 
            panel1.BackColor = Color.FromArgb(37, 32, 75);
            panel1.Controls.Add(iconButton2);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Fill;
            panel1.Name = "panel1";
            panel1.TabIndex = 3;
            // 
            // iconButton2 - refresh button (top-right of panel)
            // 
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton2.FlatAppearance.BorderSize = 1;
            iconButton2.BackColor = Color.FromArgb(50, 45, 100);
            iconButton2.ForeColor = Color.White;
            iconButton2.Cursor = Cursors.Hand;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton2.IconColor = Color.White;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 28;
            iconButton2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            iconButton2.Location = new Point(990, 15);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(50, 50);
            iconButton2.TabIndex = 5;
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            // 
            // tableLayoutPanel1 - centered layout grid
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.None;
            tableLayoutPanel1.Size = new Size(650, 480);
            tableLayoutPanel1.Location = new Point(200, 80);
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 0: heading
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 1: customer
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 2: amount received
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 3: outstanding credit
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));  // Row 4: spacer
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));  // Row 5: button
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(new Label() { Text = "Select Customer", Font = new Font("Segoe UI", 11F), ForeColor = Color.FromArgb(200, 190, 240), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, 1);
            tableLayoutPanel1.Controls.Add(comboBox1, 1, 1);
            tableLayoutPanel1.Controls.Add(label2, 0, 2);
            tableLayoutPanel1.Controls.Add(textBox2, 1, 2);
            tableLayoutPanel1.Controls.Add(label3, 0, 3);
            tableLayoutPanel1.Controls.Add(textBox1, 1, 3);
            tableLayoutPanel1.Controls.Add(iconButton1, 0, 5);
            tableLayoutPanel1.SetColumnSpan(label1, 2);
            tableLayoutPanel1.SetColumnSpan(iconButton1, 2);
            // 
            // label1 - "Update Customer Payment" heading (spans both columns)
            // 
            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Name = "label1";
            label1.Dock = DockStyle.Fill;
            label1.TabIndex = 0;
            label1.Text = "Update Customer Payment";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBox1 - customer selector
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
            // 
            // label2 - "Amount Received"
            // 
            label2.AutoSize = false;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label2.ForeColor = Color.FromArgb(200, 190, 240);
            label2.Name = "label2";
            label2.Dock = DockStyle.Fill;
            label2.TabIndex = 1;
            label2.Text = "Amount Received";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2 - received amount input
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
            // label3 - "Outstanding Credit"
            // 
            label3.AutoSize = false;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label3.ForeColor = Color.FromArgb(200, 190, 240);
            label3.Name = "label3";
            label3.Dock = DockStyle.Fill;
            label3.TabIndex = 1;
            label3.Text = "Outstanding Credit";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox1 - outstanding credit (read-only)
            // 
            textBox1.BackColor = Color.FromArgb(50, 45, 100);
            textBox1.ForeColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Enabled = false;
            textBox1.Name = "textBox1";
            textBox1.Dock = DockStyle.Fill;
            textBox1.Margin = new Padding(0, 15, 0, 15);
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            textBox1.TabIndex = 2;
            // 
            // iconButton1 - Save Payment button (spans both columns)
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
            iconButton1.Text = "Save Payment";
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            // 
            // upledger
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 32, 80);
            Controls.Add(panel1);
            Name = "upledger";
            Padding = new Padding(0);
            panel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private ComboBox comboBox1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TextBox textBox2;
        private Label label2;
        private Label label1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private TextBox textBox1;
        private Label label3;
    }
}
