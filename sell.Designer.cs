namespace WinFormsApp2
{
    partial class sell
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
        private void label9_Click(object sender, EventArgs e)
        {
            // Handle the click event here
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sell));
            panel1 = new Panel();
            comboBox2 = new ComboBox();
            label11 = new Label();
            textBox6 = new TextBox();
            label7 = new Label();
            textBox5 = new TextBox();
            label6 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox2 = new TextBox();
            iconButton3 = new FontAwesome.Sharp.IconButton();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            comboBox1 = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            textBox10 = new TextBox();
            textBox1 = new TextBox();
            label1 = new Label();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            textBox9 = new TextBox();
            label10 = new Label();
            btnSell = new FontAwesome.Sharp.IconButton();
            Column7 = new DataGridViewButtonColumn();
            Column1 = new DataGridViewButtonColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            dataGridView1 = new DataGridView();
            label8 = new Label();
            panel2 = new Panel();
            label9 = new Label();
            iconButton6 = new FontAwesome.Sharp.IconButton();
            textBox8 = new TextBox();
            panel3 = new Panel();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            toolTip1 = new ToolTip(components);
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1 - top input area
            // 
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(textBox6);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(textBox5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox4);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(iconButton3);
            panel1.Controls.Add(iconButton2);
            panel1.Controls.Add(iconButton4);
            panel1.Controls.Add(iconButton1);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox10);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Height = 200;
            panel1.Padding = new Padding(15);
            panel1.BackColor = Color.FromArgb(31, 30, 68);
            panel1.Name = "panel1";
            panel1.TabIndex = 5;
            // 
            // label1 - "Customer Name" label
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label1.ForeColor = Color.FromArgb(200, 190, 240);
            label1.Location = new Point(15, 18);
            label1.Name = "label1";
            label1.Size = new Size(133, 21);
            label1.TabIndex = 1;
            label1.Text = "Customer Name";
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox1 - customer name input
            // 
            textBox1.BackColor = Color.FromArgb(50, 45, 100);
            textBox1.ForeColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Location = new Point(155, 15);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(220, 28);
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            textBox1.TabIndex = 1;
            // 
            // label11 - "by inv id" label
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label11.ForeColor = Color.FromArgb(200, 190, 240);
            label11.Location = new Point(400, 18);
            label11.Name = "label11";
            label11.Size = new Size(76, 21);
            label11.TabIndex = 10;
            label11.Text = "by inv id";
            label11.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // comboBox2 - invoice type combo
            // 
            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.BackColor = Color.FromArgb(50, 45, 100);
            comboBox2.ForeColor = Color.White;
            comboBox2.Font = new Font("Segoe UI", 11F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(490, 15);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(220, 28);
            comboBox2.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            comboBox2.TabIndex = 70;
            // 
            // textBox10 - invoice ID input
            // 
            textBox10.BackColor = Color.FromArgb(50, 45, 100);
            textBox10.ForeColor = Color.White;
            textBox10.BorderStyle = BorderStyle.FixedSingle;
            textBox10.Font = new Font("Segoe UI", 11F);
            textBox10.Location = new Point(730, 15);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(135, 28);
            textBox10.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            textBox10.TabIndex = 1;
            // 
            // label2 - "Product Name" label
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label2.ForeColor = Color.FromArgb(200, 190, 240);
            label2.Location = new Point(15, 58);
            label2.Name = "label2";
            label2.Size = new Size(120, 21);
            label2.TabIndex = 4;
            label2.Text = "Product Name";
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // comboBox1 - product selector
            // 
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.BackColor = Color.FromArgb(50, 45, 100);
            comboBox1.ForeColor = Color.White;
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(14, 102);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(187, 27);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3 - "Quantity" label
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label3.ForeColor = Color.FromArgb(200, 190, 240);
            label3.Location = new Point(210, 78);
            label3.Name = "label3";
            label3.Size = new Size(77, 21);
            label3.TabIndex = 4;
            label3.Text = "Quantity";
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox2 - quantity input
            // 
            textBox2.BackColor = Color.FromArgb(50, 45, 100);
            textBox2.ForeColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Location = new Point(210, 102);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(80, 28);
            textBox2.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            textBox2.TabIndex = 3;
            textBox2.TextChanged += textBox2_TextChanged_1;
            // 
            // label4 - "Retail" label
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label4.ForeColor = Color.FromArgb(200, 190, 240);
            label4.Location = new Point(300, 78);
            label4.Name = "label4";
            label4.Size = new Size(54, 21);
            label4.TabIndex = 4;
            label4.Text = "Retail";
            label4.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox3 - retail price input
            // 
            textBox3.BackColor = Color.FromArgb(50, 45, 100);
            textBox3.ForeColor = Color.White;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Location = new Point(300, 102);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 28);
            textBox3.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            textBox3.TabIndex = 69;
            // 
            // label5 - "Discount(%)" label
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label5.ForeColor = Color.FromArgb(200, 190, 240);
            label5.Location = new Point(410, 78);
            label5.Name = "label5";
            label5.Size = new Size(97, 21);
            label5.TabIndex = 4;
            label5.Text = "Dicount(%)";
            label5.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox4 - discount input
            // 
            textBox4.BackColor = Color.FromArgb(50, 45, 100);
            textBox4.ForeColor = Color.White;
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            textBox4.Font = new Font("Segoe UI", 11F);
            textBox4.Location = new Point(410, 102);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(70, 28);
            textBox4.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            textBox4.TabIndex = 4;
            textBox4.Text = "0";
            // 
            // label6 - "Stock" label
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label6.ForeColor = Color.FromArgb(200, 190, 240);
            label6.Location = new Point(15, 140);
            label6.Name = "label6";
            label6.Size = new Size(52, 21);
            label6.TabIndex = 8;
            label6.Text = "Stock";
            label6.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox5 - stock display (read-only)
            // 
            textBox5.BackColor = Color.FromArgb(50, 45, 100);
            textBox5.ForeColor = Color.White;
            textBox5.BorderStyle = BorderStyle.FixedSingle;
            textBox5.Font = new Font("Segoe UI", 11F);
            textBox5.Enabled = false;
            textBox5.Location = new Point(80, 137);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(120, 28);
            textBox5.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            textBox5.TabIndex = 9;
            // 
            // label7 - "PPrice" label
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label7.ForeColor = Color.FromArgb(200, 190, 240);
            label7.Location = new Point(215, 140);
            label7.Name = "label7";
            label7.Size = new Size(58, 21);
            label7.TabIndex = 8;
            label7.Text = "PPrice";
            label7.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox6 - purchase price display (read-only)
            // 
            textBox6.BackColor = Color.FromArgb(50, 45, 100);
            textBox6.ForeColor = Color.White;
            textBox6.BorderStyle = BorderStyle.FixedSingle;
            textBox6.Font = new Font("Segoe UI", 11F);
            textBox6.Enabled = false;
            textBox6.Location = new Point(280, 137);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(120, 28);
            textBox6.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            textBox6.TabIndex = 9;
            // 
            // iconButton1 - refresh / clear button
            // 
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton1.FlatAppearance.BorderSize = 1;
            iconButton1.BackColor = Color.FromArgb(50, 45, 100);
            iconButton1.ForeColor = Color.White;
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Refresh;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 22;
            iconButton1.Location = new Point(420, 135);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(56, 34);
            iconButton1.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            iconButton1.TabIndex = 10;
            iconButton1.TabStop = false;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click_1;
            // 
            // iconButton2 - add to cart button
            // 
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton2.FlatAppearance.BorderSize = 1;
            iconButton2.BackColor = Color.FromArgb(50, 45, 100);
            iconButton2.ForeColor = Color.White;
            iconButton2.Cursor = Cursors.Hand;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.ArrowCircleDown;
            iconButton2.IconColor = Color.White;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 22;
            iconButton2.Location = new Point(482, 135);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(56, 34);
            iconButton2.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            iconButton2.TabIndex = 4;
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click;
            // 
            // iconButton3 - edit button
            // 
            iconButton3.FlatStyle = FlatStyle.Flat;
            iconButton3.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton3.FlatAppearance.BorderSize = 1;
            iconButton3.BackColor = Color.FromArgb(50, 45, 100);
            iconButton3.ForeColor = Color.White;
            iconButton3.Cursor = Cursors.Hand;
            iconButton3.IconChar = FontAwesome.Sharp.IconChar.Edit;
            iconButton3.IconColor = Color.White;
            iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton3.IconSize = 22;
            iconButton3.Location = new Point(544, 135);
            iconButton3.Name = "iconButton3";
            iconButton3.Size = new Size(56, 34);
            iconButton3.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            iconButton3.TabIndex = 11;
            iconButton3.TabStop = false;
            iconButton3.UseVisualStyleBackColor = false;
            iconButton3.Click += iconButton3_Click;
            // 
            // iconButton4 - search/load by inv button
            // 
            iconButton4.FlatStyle = FlatStyle.Flat;
            iconButton4.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton4.FlatAppearance.BorderSize = 1;
            iconButton4.BackColor = Color.FromArgb(50, 45, 100);
            iconButton4.ForeColor = Color.White;
            iconButton4.Cursor = Cursors.Hand;
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconButton4.IconColor = Color.White;
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.IconSize = 22;
            iconButton4.Location = new Point(875, 14);
            iconButton4.Name = "iconButton4";
            iconButton4.Size = new Size(56, 34);
            iconButton4.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            iconButton4.TabIndex = 12;
            iconButton4.TabStop = false;
            iconButton4.UseVisualStyleBackColor = false;
            iconButton4.Click += iconButton4_Click;
            // 
            // Column7 - Edit column
            // 
            Column7.HeaderText = "Edit";
            Column7.Name = "Column7";
            Column7.Text = "Edit";
            Column7.Width = 55;
            // 
            // Column1 - Delete column
            // 
            Column1.HeaderText = "delete";
            Column1.Name = "Column1";
            Column1.Text = "Delete";
            Column1.Width = 77;
            // 
            // Column5 - TotalPrice column
            // 
            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column5.HeaderText = "TotalPrice";
            Column5.Name = "Column5";
            // 
            // Column6 - Discount column
            // 
            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.HeaderText = "discount";
            Column6.Name = "Column6";
            // 
            // Column4 - Retail column
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 116.084206F;
            Column4.HeaderText = "Retail";
            Column4.Name = "Column4";
            // 
            // Column3 - Qty column
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 120.1744F;
            Column3.HeaderText = "qty";
            Column3.Name = "Column3";
            // 
            // Column2 - Name column
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 124.158089F;
            Column2.HeaderText = "Name";
            Column2.Name = "Column2";
            // 
            // dataGridView1 - cart items grid
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.FromArgb(38, 32, 80);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(60, 55, 110);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(45, 40, 90);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ButtonShadow;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 50;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column4, Column6, Column5, Column1, Column7 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(38, 32, 80);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(172, 126, 241);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(45, 40, 90);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 25;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(44, 38, 88);
            dataGridViewCellStyle4.Padding = new Padding(5);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(172, 126, 241);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.FromArgb(38, 32, 80);
            dataGridView1.RowsDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.RowTemplate.Height = 40;
            dataGridView1.RowTemplate.Resizable = DataGridViewTriState.False;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            // 
            // label8 - "Profit" label
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Left;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(10, 10);
            label8.Name = "label8";
            label8.TabIndex = 4;
            label8.Text = "Profit";
            label8.UseWaitCursor = true;
            label8.Enter += label8_Enter;
            // 
            // label9 - "Total" label
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Right;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(738, 10);
            label9.Name = "label9";
            label9.TabIndex = 8;
            label9.Text = "Total";
            label9.Click += label9_Click;
            // 
            // textBox8 - grand total (read-only)
            // 
            textBox8.BackColor = Color.FromArgb(50, 45, 100);
            textBox8.ForeColor = Color.White;
            textBox8.BorderStyle = BorderStyle.FixedSingle;
            textBox8.Font = new Font("Segoe UI", 11F);
            textBox8.Dock = DockStyle.Right;
            textBox8.Enabled = false;
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(200, 28);
            textBox8.TabIndex = 7;
            textBox8.TextChanged += textBox8_TextChanged;
            // 
            // label10 - "Received" label
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label10.ForeColor = Color.FromArgb(200, 190, 240);
            label10.Location = new Point(110, 18);
            label10.Name = "label10";
            label10.Size = new Size(79, 21);
            label10.TabIndex = 4;
            label10.Text = "Recieved";
            label10.Click += label10_Click;
            // 
            // textBox9 - received amount
            // 
            textBox9.BackColor = Color.FromArgb(50, 45, 100);
            textBox9.ForeColor = Color.White;
            textBox9.BorderStyle = BorderStyle.FixedSingle;
            textBox9.Font = new Font("Segoe UI", 11F);
            textBox9.Location = new Point(200, 14);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(117, 28);
            textBox9.TabIndex = 7;
            textBox9.Text = "0";
            textBox9.TextChanged += textBox9_TextChanged;
            // 
            // iconButton5 - save button
            // 
            iconButton5.FlatStyle = FlatStyle.Flat;
            iconButton5.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton5.FlatAppearance.BorderSize = 1;
            iconButton5.BackColor = Color.FromArgb(50, 45, 100);
            iconButton5.ForeColor = Color.White;
            iconButton5.Cursor = Cursors.Hand;
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.Save;
            iconButton5.IconColor = Color.White;
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.IconSize = 28;
            iconButton5.Location = new Point(340, 10);
            iconButton5.Name = "iconButton5";
            iconButton5.Size = new Size(47, 40);
            iconButton5.TabIndex = 11;
            iconButton5.UseVisualStyleBackColor = false;
            iconButton5.Click += iconButton5_Click;
            // 
            // iconButton6 - preview button
            // 
            iconButton6.FlatStyle = FlatStyle.Flat;
            iconButton6.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton6.FlatAppearance.BorderSize = 1;
            iconButton6.BackColor = Color.FromArgb(50, 45, 100);
            iconButton6.ForeColor = Color.White;
            iconButton6.Cursor = Cursors.Hand;
            iconButton6.IconChar = FontAwesome.Sharp.IconChar.Eye;
            iconButton6.IconColor = Color.White;
            iconButton6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton6.IconSize = 28;
            iconButton6.Location = new Point(395, 10);
            iconButton6.Name = "iconButton6";
            iconButton6.Size = new Size(47, 40);
            iconButton6.TabIndex = 11;
            iconButton6.UseVisualStyleBackColor = false;
            iconButton6.Click += iconButton6_Click;
            // 
            // btnSell - print/sell button
            // 
            btnSell.FlatStyle = FlatStyle.Flat;
            btnSell.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            btnSell.FlatAppearance.BorderSize = 1;
            btnSell.BackColor = Color.FromArgb(172, 126, 241);
            btnSell.ForeColor = Color.White;
            btnSell.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSell.Cursor = Cursors.Hand;
            btnSell.IconChar = FontAwesome.Sharp.IconChar.Print;
            btnSell.IconColor = Color.White;
            btnSell.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnSell.IconSize = 28;
            btnSell.ImageAlign = ContentAlignment.MiddleLeft;
            btnSell.Location = new Point(450, 8);
            btnSell.Name = "btnSell";
            btnSell.Padding = new Padding(5);
            btnSell.Size = new Size(100, 44);
            btnSell.TabIndex = 69;
            btnSell.Text = "Sell";
            btnSell.UseVisualStyleBackColor = false;
            btnSell.Click += btnSell_Click_1;
            // 
            // panel2 - bottom payment/totals bar
            // 
            panel2.Controls.Add(label9);
            panel2.Controls.Add(iconButton6);
            panel2.Controls.Add(iconButton5);
            panel2.Controls.Add(textBox8);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(btnSell);
            panel2.Controls.Add(textBox9);
            panel2.Controls.Add(label10);
            panel2.Dock = DockStyle.Bottom;
            panel2.Height = 60;
            panel2.BackColor = Color.FromArgb(31, 30, 68);
            panel2.Padding = new Padding(10);
            panel2.Name = "panel2";
            panel2.TabIndex = 8;
            panel2.Paint += panel2_Paint;
            // 
            // panel3 - DataGridView container
            // 
            panel3.Controls.Add(dataGridView1);
            panel3.Dock = DockStyle.Fill;
            panel3.Padding = new Padding(15, 10, 15, 0);
            panel3.Name = "panel3";
            panel3.TabIndex = 9;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // sell
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 32, 80);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "sell";
            Padding = new Padding(0);
            Load += sell_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox textBox1;
        private FontAwesome.Sharp.IconButton btnSell;
        private Label label1;
        private Label label2;
        private ComboBox comboBox1;
        private Label label4;
        private Label label3;
        private FontAwesome.Sharp.IconButton iconButton1;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox2;
        private Label label5;
        private FontAwesome.Sharp.IconButton iconButton2;
        private TextBox textBox5;
        private Label label6;
        private TextBox textBox6;
        private Label label7;
        private FontAwesome.Sharp.IconButton iconButton3;
        private DataGridViewButtonColumn Column7;
        private DataGridViewButtonColumn Column1;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column2;
        private DataGridView dataGridView1;
        private Label label8;
        private Panel panel2;
        private TextBox textBox8;
        private Panel panel3;
        private Label label9;
        private TextBox textBox9;
        private Label label10;
        private Label label11;
        private FontAwesome.Sharp.IconButton iconButton4;
        private TextBox textBox10;
        private FontAwesome.Sharp.IconButton iconButton5;
        private ComboBox comboBox2;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private ToolTip toolTip1;
        private FontAwesome.Sharp.IconButton iconButton6;
    }
}
