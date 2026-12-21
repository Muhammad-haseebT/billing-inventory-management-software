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
            label1 = new Label();
            textBox1 = new TextBox();
            panel2 = new Panel();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            panel3 = new Panel();
            dataGridView1 = new DataGridView();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1 - search label
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label1.ForeColor = Color.FromArgb(200, 190, 240);
            label1.Dock = DockStyle.Left;
            label1.Width = 100;
            label1.Name = "label1";
            label1.TabIndex = 1;
            label1.Text = "Search:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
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
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // iconButton1 - refresh button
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
            iconButton1.IconSize = 28;
            iconButton1.Dock = DockStyle.Right;
            iconButton1.Width = 50;
            iconButton1.Name = "iconButton1";
            iconButton1.TabIndex = 2;
            iconButton1.UseVisualStyleBackColor = false;
            iconButton1.Click += iconButton1_Click;
            // 
            // panel1 - top search bar
            // 
            panel1.Controls.Add(iconButton1);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Height = 60;
            panel1.Padding = new Padding(15, 12, 15, 12);
            panel1.BackColor = Color.FromArgb(31, 30, 68);
            panel1.Name = "panel1";
            panel1.TabIndex = 0;
            // 
            // label2 - "Receive" label
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label2.ForeColor = Color.FromArgb(200, 190, 240);
            label2.Dock = DockStyle.Left;
            label2.Width = 100;
            label2.Name = "label2";
            label2.TabIndex = 2;
            label2.Text = "Received:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2 - received total (read-only)
            // 
            textBox2.BackColor = Color.FromArgb(50, 45, 100);
            textBox2.ForeColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Dock = DockStyle.Left;
            textBox2.Width = 180;
            textBox2.ReadOnly = true;
            textBox2.Name = "textBox2";
            textBox2.TabIndex = 3;
            // 
            // label3 - "Credit" label
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label3.ForeColor = Color.FromArgb(200, 190, 240);
            label3.Dock = DockStyle.Right;
            label3.Width = 90;
            label3.Name = "label3";
            label3.TabIndex = 2;
            label3.Text = "Credit:";
            label3.TextAlign = ContentAlignment.MiddleRight;
            label3.Click += label3_Click;
            // 
            // textBox3 - credit total (read-only)
            // 
            textBox3.BackColor = Color.FromArgb(50, 45, 100);
            textBox3.ForeColor = Color.White;
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Dock = DockStyle.Right;
            textBox3.Width = 180;
            textBox3.ReadOnly = true;
            textBox3.Name = "textBox3";
            textBox3.TabIndex = 3;
            // 
            // panel2 - bottom totals bar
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
            panel2.TabIndex = 1;
            // 
            // dataGridView1 - ledger grid
            // 
            dataGridView1.BackgroundColor = Color.FromArgb(38, 32, 80);
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.GridColor = Color.FromArgb(60, 55, 110);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 40, 90);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(38, 32, 80);
            dataGridView1.DefaultCellStyle.ForeColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(172, 126, 241);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(44, 38, 88);
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column2, Column3, Column4, Column5, Column6 });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.TabIndex = 0;
            // 
            // panel3 - DataGridView container
            // 
            panel3.Controls.Add(dataGridView1);
            panel3.Dock = DockStyle.Fill;
            panel3.Padding = new Padding(15, 5, 15, 5);
            panel3.Name = "panel3";
            panel3.TabIndex = 2;
            // 
            // Column2
            // 
            Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column2.HeaderText = "Cname";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.HeaderText = "INV_id";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column4.HeaderText = "Sale";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column5.HeaderText = "Recieved";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column6.HeaderText = "Credit";
            Column6.Name = "Column6";
            // 
            // Ledger
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(38, 32, 90);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Ledger";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox textBox1;
        private Panel panel2;
        private Panel panel3;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}
