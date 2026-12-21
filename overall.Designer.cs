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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            panel2 = new Panel();
            // Note: ledger1 ghost control removed as instructed
            iconButton2 = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            textBox1 = new TextBox();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            label1 = new Label();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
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
            label1.Text = "Search by Name";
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
            iconButton1.Cursor = Cursors.Hand;
            iconButton1.Font = new Font("Segoe UI", 11F);
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Search;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 28;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Dock = DockStyle.Left;
            iconButton1.Width = 110;
            iconButton1.Name = "iconButton1";
            iconButton1.Padding = new Padding(5);
            iconButton1.TabIndex = 3;
            iconButton1.Text = "Search";
            iconButton1.UseVisualStyleBackColor = false;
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
            iconButton2.Click += iconButton2_Click;
            // 
            // panel1 - top search bar
            // 
            panel1.Controls.Add(iconButton1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(iconButton2);
            panel1.Dock = DockStyle.Top;
            panel1.Height = 65;
            panel1.Padding = new Padding(15, 12, 15, 12);
            panel1.BackColor = Color.FromArgb(31, 30, 68);
            panel1.Name = "panel1";
            panel1.TabIndex = 10;
            // 
            // label2 - "Credit" label
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label2.ForeColor = Color.FromArgb(200, 190, 240);
            label2.Dock = DockStyle.Left;
            label2.Width = 130;
            label2.Name = "label2";
            label2.TabIndex = 2;
            label2.Text = "Total Credit:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2 - credit total (read-only)
            // 
            textBox2.BackColor = Color.FromArgb(50, 45, 100);
            textBox2.ForeColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Enabled = false;
            textBox2.Dock = DockStyle.Left;
            textBox2.Width = 200;
            textBox2.Name = "textBox2";
            textBox2.TabIndex = 3;
            // 
            // label3 - "Recieve" label
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label3.ForeColor = Color.FromArgb(200, 190, 240);
            label3.Dock = DockStyle.Right;
            label3.Width = 145;
            label3.Name = "label3";
            label3.TabIndex = 2;
            label3.Text = "Total Received:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // textBox3 - received total (read-only)
            // 
            textBox3.BackColor = Color.FromArgb(50, 45, 100);
            textBox3.ForeColor = Color.White;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Enabled = false;
            textBox3.Dock = DockStyle.Right;
            textBox3.Width = 200;
            textBox3.Name = "textBox3";
            textBox3.TabIndex = 3;
            // 
            // panel2 - bottom totals bar (ghost ledger1 removed)
            // 
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Bottom;
            panel2.Height = 60;
            panel2.BackColor = Color.FromArgb(31, 30, 68);
            panel2.Padding = new Padding(15, 10, 15, 10);
            panel2.Name = "panel2";
            panel2.TabIndex = 11;
            // 
            // dataGridView1 - customer credit overview grid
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column4 });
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
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.TabIndex = 7;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.FillWeight = 124.158089F;
            Column2.HeaderText = "name";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.FillWeight = 120.1744F;
            Column3.HeaderText = "credit";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.FillWeight = 116.084206F;
            Column4.HeaderText = "Recieve";
            Column4.Name = "Column4";
            // 
            // panel3 - DataGridView container
            // 
            panel3.Controls.Add(dataGridView1);
            panel3.Dock = DockStyle.Fill;
            panel3.Padding = new Padding(15, 5, 15, 5);
            panel3.Name = "panel3";
            panel3.TabIndex = 12;
            // 
            // overall
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 32, 80);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "overall";
            Padding = new Padding(0);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private DataGridView dataGridView1;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private Label label2;
        private Panel panel2;
        private FontAwesome.Sharp.IconButton iconButton2;
        private Panel panel1;
        private TextBox textBox1;
        private FontAwesome.Sharp.IconButton iconButton1;
        private Label label1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}
