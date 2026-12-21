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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            label1 = new Label();
            textBox1 = new TextBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            ledger1 = new Ledger();
            panel3 = new Panel();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label1 - "Search by Name" label
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label1.ForeColor = Color.FromArgb(200, 190, 240);
            label1.Dock = DockStyle.Left;
            label1.Width = 180;
            label1.Name = "label1";
            label1.TabIndex = 1;
            label1.Text = "Search Products";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Padding = new Padding(0, 0, 5, 0);
            // 
            // textBox1 - search input
            // 
            textBox1.BackColor = Color.FromArgb(50, 45, 100);
            textBox1.ForeColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Dock = DockStyle.Left;
            textBox1.Width = 280;
            textBox1.Name = "textBox1";
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // iconButton1 - search button
            // 
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            iconButton1.FlatAppearance.BorderSize = 1;
            iconButton1.BackColor = Color.FromArgb(172, 126, 241);
            iconButton1.ForeColor = Color.White;
            iconButton1.Font = new Font("Segoe UI", 11F);
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 28;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Dock = DockStyle.Left;
            iconButton1.Width = 120;
            iconButton1.Name = "iconButton1";
            iconButton1.Padding = new Padding(5);
            iconButton1.TabIndex = 3;
            iconButton1.Text = "Search";
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.TextChanged += iconButton1_TextChanged;
            iconButton1.Click += iconButton1_Click;
            // 
            // iconButton2 - refresh button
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
            iconButton2.Dock = DockStyle.Right;
            iconButton2.Width = 50;
            iconButton2.Name = "iconButton2";
            iconButton2.TabIndex = 4;
            iconButton2.UseVisualStyleBackColor = false;
            iconButton2.Click += iconButton2_Click_1;
            // 
            // panel1 - top search bar
            // 
            panel1.Controls.Add(iconButton1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(iconButton2);
            panel1.Dock = DockStyle.Top;
            panel1.Height = 65;
            panel1.Padding = new Padding(15, 10, 15, 10);
            panel1.BackColor = Color.FromArgb(31, 30, 68);
            panel1.Name = "panel1";
            panel1.TabIndex = 4;
            // 
            // dataGridView1 - products grid
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.FromArgb(38, 32, 80);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(60, 55, 110);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(45, 40, 90);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.ButtonShadow;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dataGridView1.ColumnHeadersHeight = 50;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6 });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(38, 32, 80);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(172, 126, 241);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle6;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(45, 40, 90);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = Color.White;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 25;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridViewCellStyle8.ForeColor = Color.White;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(44, 38, 88);
            dataGridViewCellStyle8.Padding = new Padding(5);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(172, 126, 241);
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.FromArgb(38, 32, 80);
            dataGridView1.RowsDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.RowTemplate.Height = 40;
            dataGridView1.RowTemplate.Resizable = DataGridViewTriState.False;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.TabIndex = 7;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label2 - "Retail stock" label
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Dock = DockStyle.Left;
            label2.Width = 160;
            label2.Name = "label2";
            label2.TabIndex = 2;
            label2.Text = "Retail stock";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2 - retail total
            // 
            textBox2.BackColor = Color.FromArgb(50, 45, 100);
            textBox2.ForeColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Dock = DockStyle.Left;
            textBox2.Width = 160;
            textBox2.Name = "textBox2";
            textBox2.TabIndex = 3;
            textBox2.ReadOnly = true;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label3 - "P stock" label
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.White;
            label3.Dock = DockStyle.Right;
            label3.Width = 130;
            label3.Name = "label3";
            label3.TabIndex = 2;
            label3.Text = "P stock";
            label3.TextAlign = ContentAlignment.MiddleRight;
            label3.Click += label3_Click;
            // 
            // textBox3 - purchase total
            // 
            textBox3.BackColor = Color.FromArgb(50, 45, 100);
            textBox3.ForeColor = Color.White;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Dock = DockStyle.Right;
            textBox3.Width = 160;
            textBox3.Name = "textBox3";
            textBox3.TabIndex = 3;
            textBox3.ReadOnly = true;
            textBox3.TextChanged += textBox2_TextChanged;
            // 
            // ledger1 - ghost control kept to preserve references
            // 
            ledger1.BackColor = Color.FromArgb(38, 32, 90);
            ledger1.Location = new Point(0, 0);
            ledger1.Name = "ledger1";
            ledger1.Size = new Size(8, 8);
            ledger1.Visible = false;
            ledger1.TabIndex = 0;
            // 
            // panel2 - bottom summary bar
            // 
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(ledger1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Height = 60;
            panel2.BackColor = Color.FromArgb(31, 30, 68);
            panel2.Padding = new Padding(15, 10, 15, 10);
            panel2.Name = "panel2";
            panel2.TabIndex = 8;
            // 
            // panel3 - DataGridView container
            // 
            panel3.Controls.Add(dataGridView1);
            panel3.Dock = DockStyle.Fill;
            panel3.Padding = new Padding(15, 10, 15, 0);
            panel3.Name = "panel3";
            panel3.TabIndex = 9;
            // 
            // Column1
            // 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column1.FillWeight = 39.5833321F;
            Column1.HeaderText = "ID";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 124.158089F;
            Column2.HeaderText = "NAME";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 120.1744F;
            Column3.HeaderText = "QTY";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 116.084206F;
            Column4.HeaderText = "SPORT";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column5.HeaderText = "ISSUED TO";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.HeaderText = "ISSUE DATE";
            Column6.Name = "Column6";
            // 
            // UserControl2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 32, 80);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "UserControl2";
            Padding = new Padding(0);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private TextBox textBox1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Panel panel3;
        private TextBox textBox2;
        private Label label2;
        private Ledger ledger1;
        private TextBox textBox3;
        private Label label3;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private FontAwesome.Sharp.IconButton iconButton2;
    }
}
