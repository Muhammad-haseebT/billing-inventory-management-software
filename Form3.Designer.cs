namespace WinFormsApp2
{
    partial class Form3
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            iconButton1 = new FontAwesome.Sharp.IconButton();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            iconButton3 = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            panel1 = new Panel();
            iconButton10 = new FontAwesome.Sharp.IconButton();
            iconButton9 = new FontAwesome.Sharp.IconButton();
            iconButton8 = new FontAwesome.Sharp.IconButton();
            iconButton7 = new FontAwesome.Sharp.IconButton();
            iconButton6 = new FontAwesome.Sharp.IconButton();
            userControl11 = new UserControl1();
            userControl21 = new UserControl2();
            sell1 = new sell();
            invoice1 = new Invoice();
            addproduct1 = new addproduct();
            stock1 = new stock();
            ledger1 = new Ledger();
            upledger1 = new upledger();
            overall1 = new overall();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // iconButton1 - Dashboard
            // 
            iconButton1.Dock = DockStyle.Top;
            iconButton1.FlatAppearance.BorderSize = 0;
            iconButton1.FlatStyle = FlatStyle.Flat;
            iconButton1.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton1.ForeColor = SystemColors.HighlightText;
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            iconButton1.IconColor = Color.White;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.IconSize = 26;
            iconButton1.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton1.Location = new Point(0, 0);
            iconButton1.Margin = new Padding(0);
            iconButton1.Name = "iconButton1";
            iconButton1.Padding = new Padding(15, 0, 10, 0);
            iconButton1.Size = new Size(260, 62);
            iconButton1.TabIndex = 1;
            iconButton1.Text = "Dashboard";
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = true;
            iconButton1.Click += iconButton1_Click;
            // 
            // iconButton2 - Products
            // 
            iconButton2.Dock = DockStyle.Top;
            iconButton2.FlatAppearance.BorderSize = 0;
            iconButton2.FlatStyle = FlatStyle.Flat;
            iconButton2.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton2.ForeColor = SystemColors.HighlightText;
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.CartShopping;
            iconButton2.IconColor = Color.White;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.IconSize = 26;
            iconButton2.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton2.Margin = new Padding(0);
            iconButton2.Name = "iconButton2";
            iconButton2.Padding = new Padding(15, 0, 10, 0);
            iconButton2.Size = new Size(260, 62);
            iconButton2.TabIndex = 2;
            iconButton2.Text = "Products";
            iconButton2.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton2.UseVisualStyleBackColor = true;
            iconButton2.Click += iconButton2_Click;
            // 
            // iconButton3 - Orders
            // 
            iconButton3.Dock = DockStyle.Top;
            iconButton3.FlatAppearance.BorderSize = 0;
            iconButton3.FlatStyle = FlatStyle.Flat;
            iconButton3.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton3.ForeColor = SystemColors.HighlightText;
            iconButton3.IconChar = FontAwesome.Sharp.IconChar.Tag;
            iconButton3.IconColor = Color.White;
            iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton3.IconSize = 26;
            iconButton3.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton3.Margin = new Padding(0);
            iconButton3.Name = "iconButton3";
            iconButton3.Padding = new Padding(15, 0, 10, 0);
            iconButton3.Size = new Size(260, 62);
            iconButton3.TabIndex = 3;
            iconButton3.Text = "Orders";
            iconButton3.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton3.UseVisualStyleBackColor = true;
            iconButton3.Click += iconButton3_Click;
            // 
            // iconButton4 - Sell
            // 
            iconButton4.Dock = DockStyle.Top;
            iconButton4.FlatAppearance.BorderSize = 0;
            iconButton4.FlatStyle = FlatStyle.Flat;
            iconButton4.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton4.ForeColor = SystemColors.HighlightText;
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.SackDollar;
            iconButton4.IconColor = Color.White;
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.IconSize = 26;
            iconButton4.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton4.Margin = new Padding(0);
            iconButton4.Name = "iconButton4";
            iconButton4.Padding = new Padding(15, 0, 10, 0);
            iconButton4.Size = new Size(260, 62);
            iconButton4.TabIndex = 4;
            iconButton4.Text = "Sell";
            iconButton4.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton4.UseVisualStyleBackColor = true;
            iconButton4.Click += iconButton4_Click;
            // 
            // iconButton5 - Add Product
            // 
            iconButton5.Dock = DockStyle.Top;
            iconButton5.FlatAppearance.BorderSize = 0;
            iconButton5.FlatStyle = FlatStyle.Flat;
            iconButton5.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton5.ForeColor = SystemColors.HighlightText;
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.Archive;
            iconButton5.IconColor = Color.White;
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.IconSize = 26;
            iconButton5.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton5.Margin = new Padding(0);
            iconButton5.Name = "iconButton5";
            iconButton5.Padding = new Padding(15, 0, 10, 0);
            iconButton5.Size = new Size(260, 62);
            iconButton5.TabIndex = 5;
            iconButton5.Text = "Add Product";
            iconButton5.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton5.UseVisualStyleBackColor = true;
            iconButton5.Click += iconButton5_Click;
            // 
            // panel1 - sidebar
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = Color.FromArgb(31, 30, 68);
            panel1.Controls.Add(iconButton10);
            panel1.Controls.Add(iconButton9);
            panel1.Controls.Add(iconButton8);
            panel1.Controls.Add(iconButton7);
            panel1.Controls.Add(iconButton6);
            panel1.Controls.Add(iconButton5);
            panel1.Controls.Add(iconButton4);
            panel1.Controls.Add(iconButton3);
            panel1.Controls.Add(iconButton2);
            panel1.Controls.Add(iconButton1);
            panel1.Dock = DockStyle.Left;
            panel1.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Width = 260;
            panel1.TabIndex = 0;
            // 
            // iconButton10 - Logout
            // 
            iconButton10.Dock = DockStyle.Top;
            iconButton10.FlatAppearance.BorderSize = 0;
            iconButton10.FlatStyle = FlatStyle.Flat;
            iconButton10.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton10.ForeColor = SystemColors.HighlightText;
            iconButton10.IconChar = FontAwesome.Sharp.IconChar.PowerOff;
            iconButton10.IconColor = Color.White;
            iconButton10.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton10.IconSize = 26;
            iconButton10.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton10.Margin = new Padding(0);
            iconButton10.Name = "iconButton10";
            iconButton10.Padding = new Padding(15, 0, 10, 0);
            iconButton10.Size = new Size(260, 62);
            iconButton10.TabIndex = 9;
            iconButton10.Text = "Logout";
            iconButton10.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton10.UseVisualStyleBackColor = true;
            iconButton10.Click += iconButton10_Click;
            // 
            // iconButton9 - Customer Ledger
            // 
            iconButton9.Dock = DockStyle.Top;
            iconButton9.FlatAppearance.BorderSize = 0;
            iconButton9.FlatStyle = FlatStyle.Flat;
            iconButton9.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton9.ForeColor = SystemColors.HighlightText;
            iconButton9.IconChar = FontAwesome.Sharp.IconChar.DollyBox;
            iconButton9.IconColor = Color.White;
            iconButton9.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton9.IconSize = 26;
            iconButton9.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton9.Margin = new Padding(0);
            iconButton9.Name = "iconButton9";
            iconButton9.Padding = new Padding(15, 0, 10, 0);
            iconButton9.Size = new Size(260, 62);
            iconButton9.TabIndex = 8;
            iconButton9.Text = "Customer Ledger";
            iconButton9.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton9.UseVisualStyleBackColor = true;
            iconButton9.Click += iconButton9_Click;
            // 
            // iconButton8 - Update Ledger
            // 
            iconButton8.Dock = DockStyle.Top;
            iconButton8.FlatAppearance.BorderSize = 0;
            iconButton8.FlatStyle = FlatStyle.Flat;
            iconButton8.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton8.ForeColor = SystemColors.HighlightText;
            iconButton8.IconChar = FontAwesome.Sharp.IconChar.CartFlatbed;
            iconButton8.IconColor = Color.White;
            iconButton8.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton8.IconSize = 26;
            iconButton8.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton8.Margin = new Padding(0);
            iconButton8.Name = "iconButton8";
            iconButton8.Padding = new Padding(15, 0, 10, 0);
            iconButton8.Size = new Size(260, 62);
            iconButton8.TabIndex = 7;
            iconButton8.Text = "Update Ledger";
            iconButton8.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton8.UseVisualStyleBackColor = true;
            iconButton8.Click += iconButton8_Click;
            // 
            // iconButton7 - Ledger
            // 
            iconButton7.Dock = DockStyle.Top;
            iconButton7.FlatAppearance.BorderSize = 0;
            iconButton7.FlatStyle = FlatStyle.Flat;
            iconButton7.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton7.ForeColor = SystemColors.HighlightText;
            iconButton7.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlassDollar;
            iconButton7.IconColor = Color.White;
            iconButton7.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton7.IconSize = 26;
            iconButton7.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton7.Margin = new Padding(0);
            iconButton7.Name = "iconButton7";
            iconButton7.Padding = new Padding(15, 0, 10, 0);
            iconButton7.Size = new Size(260, 62);
            iconButton7.TabIndex = 7;
            iconButton7.Text = "Ledger";
            iconButton7.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton7.UseVisualStyleBackColor = true;
            iconButton7.Click += iconButton7_Click_2;
            // 
            // iconButton6 - Stock
            // 
            iconButton6.Dock = DockStyle.Top;
            iconButton6.FlatAppearance.BorderSize = 0;
            iconButton6.FlatStyle = FlatStyle.Flat;
            iconButton6.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            iconButton6.ForeColor = SystemColors.HighlightText;
            iconButton6.IconChar = FontAwesome.Sharp.IconChar.BoxOpen;
            iconButton6.IconColor = Color.White;
            iconButton6.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton6.IconSize = 26;
            iconButton6.ImageAlign = ContentAlignment.MiddleLeft;
            iconButton6.Margin = new Padding(0);
            iconButton6.Name = "iconButton6";
            iconButton6.Padding = new Padding(15, 0, 10, 0);
            iconButton6.Size = new Size(260, 62);
            iconButton6.TabIndex = 6;
            iconButton6.Text = "Stock";
            iconButton6.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton6.UseVisualStyleBackColor = true;
            iconButton6.Click += iconButton6_Click_3;
            // 
            // userControl11 - Dashboard content
            // 
            userControl11.BackColor = Color.FromArgb(31, 30, 80);
            userControl11.Dock = DockStyle.Fill;
            userControl11.Location = new Point(260, 0);
            userControl11.Name = "userControl11";
            userControl11.Padding = new Padding(0);
            userControl11.TabIndex = 1;
            // 
            // invoice1
            // 
            invoice1.BackColor = Color.FromArgb(38, 32, 80);
            invoice1.Dock = DockStyle.Fill;
            invoice1.Location = new Point(260, 0);
            invoice1.Name = "invoice1";
            invoice1.Padding = new Padding(0);
            invoice1.TabIndex = 8;
            // 
            // addproduct1
            // 
            addproduct1.BackColor = Color.FromArgb(38, 32, 80);
            addproduct1.Dock = DockStyle.Fill;
            addproduct1.Location = new Point(260, 0);
            addproduct1.Name = "addproduct1";
            addproduct1.Padding = new Padding(0);
            addproduct1.TabIndex = 9;
            // 
            // userControl21
            // 
            userControl21.BackColor = Color.FromArgb(38, 32, 80);
            userControl21.Dock = DockStyle.Fill;
            userControl21.Location = new Point(260, 0);
            userControl21.Name = "userControl21";
            userControl21.Padding = new Padding(0);
            userControl21.TabIndex = 10;
            // 
            // sell1
            // 
            sell1.BackColor = Color.FromArgb(38, 32, 80);
            sell1.Dock = DockStyle.Fill;
            sell1.Location = new Point(260, 0);
            sell1.Name = "sell1";
            sell1.Padding = new Padding(0);
            sell1.TabIndex = 11;
            // 
            // stock1
            // 
            stock1.BackColor = Color.FromArgb(38, 32, 80);
            stock1.Dock = DockStyle.Fill;
            stock1.Location = new Point(260, 0);
            stock1.Name = "stock1";
            stock1.Padding = new Padding(0);
            stock1.TabIndex = 12;
            // 
            // ledger1
            // 
            ledger1.BackColor = Color.FromArgb(38, 32, 80);
            ledger1.Dock = DockStyle.Fill;
            ledger1.Location = new Point(260, 0);
            ledger1.Name = "ledger1";
            ledger1.Padding = new Padding(0);
            ledger1.TabIndex = 13;
            // 
            // upledger1
            // 
            upledger1.BackColor = Color.FromArgb(38, 32, 80);
            upledger1.Dock = DockStyle.Fill;
            upledger1.Location = new Point(260, 0);
            upledger1.Name = "upledger1";
            upledger1.Padding = new Padding(0);
            upledger1.TabIndex = 14;
            // 
            // overall1
            // 
            overall1.BackColor = Color.FromArgb(38, 32, 80);
            overall1.Dock = DockStyle.Fill;
            overall1.Location = new Point(260, 0);
            overall1.Name = "overall1";
            overall1.Padding = new Padding(0);
            overall1.TabIndex = 15;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1352, 855);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Controls.Add(overall1);
            Controls.Add(upledger1);
            Controls.Add(ledger1);
            Controls.Add(stock1);
            Controls.Add(sell1);
            Controls.Add(userControl21);
            Controls.Add(addproduct1);
            Controls.Add(invoice1);
            Controls.Add(userControl11);
            Controls.Add(panel1);
            Name = "Form3";
            Text = "PC Emporium — Inventory & Billing";
            Load += Form3_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton2;
        private FontAwesome.Sharp.IconButton iconButton3;
        private FontAwesome.Sharp.IconButton iconButton4;
        private FontAwesome.Sharp.IconButton iconButton5;
        private Panel panel1;
        private UserControl1 userControl11;
        private UserControl2 userControl21;
        private sell sell1;
        private Invoice invoice1;
        private FontAwesome.Sharp.IconButton iconButton7;
        private FontAwesome.Sharp.IconButton iconButton6;
        private addproduct addproduct1;
        private stock stock1;
        private FontAwesome.Sharp.IconButton iconButton8;
        private Ledger ledger1;
        private FontAwesome.Sharp.IconButton iconButton9;
        private upledger upledger1;
        private FontAwesome.Sharp.IconButton iconButton10;
        private overall overall1;
    }
}