namespace WinFormsApp2
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            button1 = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            button2 = new Button();
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            panelCenter = new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            panelCenter.SuspendLayout();
            SuspendLayout();
            // 
            // panelCenter - centered container for all register controls
            // 
            panelCenter.Anchor = AnchorStyles.None;
            panelCenter.BackColor = Color.Transparent;
            panelCenter.Size = new Size(480, 680);
            panelCenter.Location = new Point((570 - 480) / 2, 15);
            panelCenter.Controls.Add(pictureBox1);
            panelCenter.Controls.Add(label1);
            panelCenter.Controls.Add(label2);
            panelCenter.Controls.Add(textBox1);
            panelCenter.Controls.Add(label3);
            panelCenter.Controls.Add(textBox2);
            panelCenter.Controls.Add(iconPictureBox1);
            panelCenter.Controls.Add(label4);
            panelCenter.Controls.Add(button1);
            panelCenter.Controls.Add(button2);
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(480, 240);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1 - "Register" heading
            // 
            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 250);
            label1.Name = "label1";
            label1.Size = new Size(480, 50);
            label1.TabIndex = 9;
            label1.Text = "Register";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // label2 - "Username" field label
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label2.ForeColor = Color.FromArgb(200, 190, 240);
            label2.Location = new Point(0, 312);
            label2.Name = "label2";
            label2.TabIndex = 13;
            label2.Text = "Username";
            label2.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox1 - username input
            // 
            textBox1.BackColor = Color.FromArgb(50, 45, 100);
            textBox1.ForeColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Location = new Point(0, 338);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(480, 28);
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            textBox1.TabIndex = 1;
            // 
            // label3 - "Password" field label
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label3.ForeColor = Color.FromArgb(200, 190, 240);
            label3.Location = new Point(0, 378);
            label3.Name = "label3";
            label3.TabIndex = 12;
            label3.Text = "Password";
            label3.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // textBox2 - password input
            // 
            textBox2.BackColor = Color.FromArgb(50, 45, 100);
            textBox2.ForeColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Location = new Point(0, 404);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(434, 28);
            textBox2.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            textBox2.TabIndex = 2;
            // 
            // iconPictureBox1 - eye icon for password toggle
            // 
            iconPictureBox1.BackColor = Color.FromArgb(50, 45, 100);
            iconPictureBox1.ForeColor = SystemColors.ControlLight;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Eye;
            iconPictureBox1.IconColor = SystemColors.ControlLight;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 28;
            iconPictureBox1.Location = new Point(440, 404);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(40, 28);
            iconPictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPictureBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            iconPictureBox1.TabIndex = 18;
            iconPictureBox1.TabStop = false;
            iconPictureBox1.Click += iconPictureBox1_Click;
            // 
            // label4 - "Login if you already have an account"
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.ForeColor = Color.FromArgb(172, 126, 241);
            label4.Location = new Point(0, 448);
            label4.Name = "label4";
            label4.TabIndex = 14;
            label4.Text = "Login if you already have an account";
            label4.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // 
            // button1 - Login button
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            button1.FlatAppearance.BorderSize = 1;
            button1.BackColor = Color.FromArgb(50, 45, 100);
            button1.ForeColor = Color.White;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.Cursor = Cursors.Hand;
            button1.Location = new Point(0, 490);
            button1.Name = "button1";
            button1.Size = new Size(230, 50);
            button1.TabIndex = 4;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            button1.Click += button1_Click;
            // 
            // button2 - Register button
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderColor = Color.FromArgb(172, 126, 241);
            button2.FlatAppearance.BorderSize = 1;
            button2.BackColor = Color.FromArgb(172, 126, 241);
            button2.ForeColor = Color.White;
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button2.Cursor = Cursors.Hand;
            button2.Location = new Point(248, 490);
            button2.Name = "button2";
            button2.Size = new Size(232, 50);
            button2.TabIndex = 3;
            button2.Text = "Register";
            button2.UseVisualStyleBackColor = false;
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button2.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 30, 68);
            ClientSize = new Size(570, 732);
            MinimumSize = new Size(520, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(panelCenter);
            ForeColor = SystemColors.ControlLight;
            Name = "Form2";
            Text = "PC Emporium — Register";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            panelCenter.ResumeLayout(false);
            panelCenter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button button1;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label1;
        private PictureBox pictureBox1;
        private Button button2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private Panel panelCenter;
    }
}