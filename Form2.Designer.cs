using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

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
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            panelLeft = new GradientPanel();
            pictureBox1 = new PictureBox();
            labelAppName = new Label();
            labelTagline = new Label();
            panelRight = new Panel();
            panelCenter = new Panel();
            cardRegister = new CardPanel();
            label1 = new Label();
            labelCaption = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox1Host = new InputHost(textBox1);
            labelUsernameRule = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            textBox2Host = new InputHost(textBox2);
            iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            labelPasswordRule = new Label();
            button2 = new Button();
            label4 = new Label();
            button1 = new Button();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelRight.SuspendLayout();
            panelCenter.SuspendLayout();
            cardRegister.SuspendLayout();
            cardRegister.Body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).BeginInit();
            SuspendLayout();

            // ── Left brand panel ───────────────────────────────────────────
            panelLeft.Angle = 0F;
            panelLeft.Dock = DockStyle.Left;
            panelLeft.EndColor = Color.FromArgb(49, 46, 129);
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(420, 680);
            panelLeft.StartColor = Color.FromArgb(15, 23, 42);
            panelLeft.TabIndex = 1;
            panelLeft.Controls.Add(pictureBox1);
            panelLeft.Controls.Add(labelAppName);
            panelLeft.Controls.Add(labelTagline);

            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(110, 210);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(200, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;

            labelAppName.AutoSize = false;
            labelAppName.BackColor = Color.Transparent;
            labelAppName.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            labelAppName.ForeColor = Color.White;
            labelAppName.Location = new Point(20, 322);
            labelAppName.Name = "labelAppName";
            labelAppName.Size = new Size(380, 54);
            labelAppName.TabIndex = 1;
            labelAppName.Text = "PC Emporium";
            labelAppName.TextAlign = ContentAlignment.MiddleCenter;

            labelTagline.AutoSize = false;
            labelTagline.BackColor = Color.Transparent;
            labelTagline.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            labelTagline.ForeColor = Theme.SidebarText;
            labelTagline.Location = new Point(20, 380);
            labelTagline.Name = "labelTagline";
            labelTagline.Size = new Size(380, 54);
            labelTagline.TabIndex = 2;
            labelTagline.Text = "Billing & Inventory for your PC store";
            labelTagline.TextAlign = ContentAlignment.TopCenter;

            // ── Right side with centered card ──────────────────────────────
            panelRight.BackColor = Theme.CardBg;
            panelRight.Dock = DockStyle.Fill;
            panelRight.Location = new Point(420, 0);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(580, 680);
            panelRight.TabIndex = 0;
            panelRight.Controls.Add(panelCenter);

            panelCenter.BackColor = Theme.CardBg;
            panelCenter.Location = new Point(80, 90);
            panelCenter.Name = "panelCenter";
            panelCenter.Size = new Size(420, 500);
            panelCenter.TabIndex = 0;
            panelCenter.Controls.Add(cardRegister);

            cardRegister.CornerRadius = Theme.CardRadius;
            cardRegister.Dock = DockStyle.Fill;
            cardRegister.Location = new Point(0, 0);
            cardRegister.Name = "cardRegister";
            cardRegister.Padding = new Padding(28);
            cardRegister.Size = new Size(420, 500);
            cardRegister.TabIndex = 0;
            cardRegister.Title = "";

            // Card body controls
            label1.AutoSize = false;
            label1.BackColor = Theme.CardBg;
            label1.Font = Theme.PageTitleFont;
            label1.ForeColor = Theme.TextPrimary;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(364, 42);
            label1.TabIndex = 0;
            label1.Text = "Create account";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            cardRegister.Body.Controls.Add(label1);

            labelCaption.AutoSize = false;
            labelCaption.BackColor = Theme.CardBg;
            labelCaption.Font = Theme.SmallFont;
            labelCaption.ForeColor = Theme.TextSecondary;
            labelCaption.Location = new Point(0, 46);
            labelCaption.Name = "labelCaption";
            labelCaption.Size = new Size(364, 20);
            labelCaption.TabIndex = 1;
            labelCaption.Text = "Set up your PC Emporium account.";
            labelCaption.TextAlign = ContentAlignment.MiddleLeft;
            cardRegister.Body.Controls.Add(labelCaption);

            label2.AutoSize = false;
            label2.BackColor = Theme.CardBg;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.ForeColor = Theme.TextPrimary;
            label2.Location = new Point(0, 88);
            label2.Name = "label2";
            label2.Size = new Size(364, 18);
            label2.TabIndex = 2;
            label2.Text = "Username";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            cardRegister.Body.Controls.Add(label2);

            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = Theme.BodyFont;
            textBox1.ForeColor = Theme.TextPrimary;
            textBox1.Location = new Point(10, 8);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Letters only";
            textBox1.Size = new Size(344, 23);
            textBox1.TabIndex = 1;
            textBox1Host.BackColor = Theme.InputBg;
            textBox1Host.BorderColor = Theme.InputBorder;
            textBox1Host.CornerRadius = Theme.CardRadius;
            textBox1Host.FocusColor = Theme.Accent;
            textBox1Host.Location = new Point(0, 108);
            textBox1Host.Name = "textBox1Host";
            textBox1Host.ShowFocusRing = true;
            textBox1Host.Size = new Size(364, 36);
            textBox1Host.TabIndex = 0;
            cardRegister.Body.Controls.Add(textBox1Host);

            labelUsernameRule.AutoSize = false;
            labelUsernameRule.BackColor = Theme.CardBg;
            labelUsernameRule.Font = Theme.SmallFont;
            labelUsernameRule.ForeColor = Theme.TextSecondary;
            labelUsernameRule.Location = new Point(0, 146);
            labelUsernameRule.Name = "labelUsernameRule";
            labelUsernameRule.Size = new Size(364, 18);
            labelUsernameRule.TabIndex = 3;
            labelUsernameRule.Text = "Letters only, no spaces or numbers.";
            labelUsernameRule.TextAlign = ContentAlignment.MiddleLeft;
            cardRegister.Body.Controls.Add(labelUsernameRule);

            label3.AutoSize = false;
            label3.BackColor = Theme.CardBg;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = Theme.TextPrimary;
            label3.Location = new Point(0, 172);
            label3.Name = "label3";
            label3.Size = new Size(364, 18);
            label3.TabIndex = 5;
            label3.Text = "Password";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            cardRegister.Body.Controls.Add(label3);

            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = Theme.BodyFont;
            textBox2.ForeColor = Theme.TextPrimary;
            textBox2.Location = new Point(10, 8);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.PlaceholderText = "Create a password";
            textBox2.Size = new Size(320, 23);
            textBox2.TabIndex = 2;
            textBox2Host.BackColor = Theme.InputBg;
            textBox2Host.BorderColor = Theme.InputBorder;
            textBox2Host.CornerRadius = Theme.CardRadius;
            textBox2Host.FocusColor = Theme.Accent;
            textBox2Host.Location = new Point(0, 192);
            textBox2Host.Name = "textBox2Host";
            textBox2Host.ShowFocusRing = true;
            textBox2Host.Size = new Size(364, 36);
            textBox2Host.TabIndex = 4;

            iconPictureBox1.BackColor = Color.White;
            iconPictureBox1.Cursor = Cursors.Hand;
            iconPictureBox1.ForeColor = Theme.TextSecondary;
            iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Eye;
            iconPictureBox1.IconColor = Theme.TextSecondary;
            iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBox1.IconSize = 18;
            iconPictureBox1.Location = new Point(326, 6);
            iconPictureBox1.Name = "iconPictureBox1";
            iconPictureBox1.Size = new Size(28, 24);
            iconPictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            iconPictureBox1.TabIndex = 18;
            iconPictureBox1.TabStop = false;
            iconPictureBox1.Click += iconPictureBox1_Click;
            textBox2Host.RightAccessory = iconPictureBox1;
            cardRegister.Body.Controls.Add(textBox2Host);

            labelPasswordRule.AutoSize = false;
            labelPasswordRule.BackColor = Theme.CardBg;
            labelPasswordRule.Font = Theme.SmallFont;
            labelPasswordRule.ForeColor = Theme.TextSecondary;
            labelPasswordRule.Location = new Point(0, 232);
            labelPasswordRule.Name = "labelPasswordRule";
            labelPasswordRule.Size = new Size(364, 34);
            labelPasswordRule.TabIndex = 6;
            labelPasswordRule.Text = "At least 6 characters. Start with a letter and include at least one number and one special character.";
            labelPasswordRule.TextAlign = ContentAlignment.TopLeft;
            cardRegister.Body.Controls.Add(labelPasswordRule);

            button2.BackColor = Theme.Accent;
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = Theme.ButtonFont;
            button2.ForeColor = Color.White;
            button2.Location = new Point(0, 282);
            button2.Name = "button2";
            button2.Size = new Size(364, 40);
            button2.TabIndex = 3;
            button2.Text = "Create account";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            cardRegister.Body.Controls.Add(button2);

            label4.AutoSize = false;
            label4.BackColor = Theme.CardBg;
            label4.Font = Theme.SmallFont;
            label4.ForeColor = Theme.TextSecondary;
            label4.Location = new Point(0, 342);
            label4.Name = "label4";
            label4.Size = new Size(364, 20);
            label4.TabIndex = 7;
            label4.Text = "Already have an account?";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            cardRegister.Body.Controls.Add(label4);

            button1.BackColor = Theme.CardBg;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = Theme.LinkFont;
            button1.ForeColor = Theme.Accent;
            button1.Location = new Point(0, 366);
            button1.Name = "button1";
            button1.Size = new Size(364, 32);
            button1.TabIndex = 4;
            button1.Text = "Back to sign in";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            cardRegister.Body.Controls.Add(button1);

            // ── Form2 ──────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Theme.CardBg;
            ClientSize = new Size(1000, 680);
            Font = Theme.BodyFont;
            ForeColor = Theme.TextPrimary;
            MinimumSize = new Size(900, 640);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PC Emporium — Register";
            Controls.Add(panelRight);
            Controls.Add(panelLeft);
            Load += Form2_Load;
            KeyDown += Form2_KeyDown;

            panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelRight.ResumeLayout(false);
            panelCenter.ResumeLayout(false);
            cardRegister.ResumeLayout(false);
            cardRegister.Body.ResumeLayout(false);
            cardRegister.Body.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GradientPanel panelLeft;
        private Panel panelRight;
        private PictureBox pictureBox1;
        private Label labelAppName;
        private Label labelTagline;
        private Panel panelCenter;
        private CardPanel cardRegister;
        private Label label1;
        private Label labelCaption;
        private Label label2;
        private TextBox textBox1;
        private InputHost textBox1Host;
        private Label labelUsernameRule;
        private Label label3;
        private TextBox textBox2;
        private InputHost textBox2Host;
        private Label labelPasswordRule;
        private Label label4;
        private Button button1;
        private Button button2;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
    }
}
