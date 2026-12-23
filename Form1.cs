using WinFormsApp2.Data;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        bool isPasswordVisible = false;
        private readonly ErrorProvider _errors;
        public TextBox tb;
        public static Form1 f = null!;

        public Form1()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';
            textBox12.MaxLength = 100;
            textBox2.MaxLength = 200;
            f = this;
            tb = textBox12;
            textBox12.Focus();
            this.KeyPreview = true;

            Theme.StylePrimaryButton(button2);
            Theme.StyleLinkButton(button1);

            _errors = ValidationUi.CreateProvider(this);
            _errors.ContainerControl = this;
            ValidationUi.ClearOnEdit(_errors, textBox12Host, textBox12);
            ValidationUi.ClearOnEdit(_errors, textBox2Host, textBox2);
            ApplyDesign();

            panelRight.Resize += (s, e) => CenterCard();
            panelLeft.Resize += (s, e) => CenterBrand();
            CenterCard();
            CenterBrand();
        }

        private void ApplyDesign()
        {
            textBox12.AccessibleName = "Username";
            textBox2.AccessibleName = "Password";
            iconPictureBox1.AccessibleName = "Show or hide password";
            button2.AccessibleName = "Sign in";
            button1.AccessibleName = "Create an account";
            // Tab order: username, password, sign in, create account
            textBox12Host.TabIndex = 0;
            textBox2Host.TabIndex = 1;
            button2.TabIndex = 2;
            button1.TabIndex = 3;
        }

        private void CenterCard()
        {
            if (panelCenter == null || panelRight == null) return;
            int x = Math.Max(0, (panelRight.ClientSize.Width - panelCenter.Width) / 2);
            int y = Math.Max(0, (panelRight.ClientSize.Height - panelCenter.Height) / 2);
            panelCenter.Location = new Point(x, y);
        }

        private void CenterBrand()
        {
            if (panelLeft == null || labelAppName == null || labelTagline == null || pictureBox1 == null) return;
            int gap1 = 12;
            int gap2 = 4;
            int total = pictureBox1.Height + gap1 + labelAppName.Height + gap2 + labelTagline.Height;
            int top = Math.Max(16, (panelLeft.ClientSize.Height - total) / 2);
            pictureBox1.Left = Math.Max(0, (panelLeft.ClientSize.Width - pictureBox1.Width) / 2);
            pictureBox1.Top = top;
            labelAppName.Left = 20;
            labelAppName.Top = pictureBox1.Bottom + gap1;
            labelTagline.Left = 20;
            labelTagline.Top = labelAppName.Bottom + gap2;
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            // NEW-001: Form1 is the only login form. Form2 shows it again when it closes.
            Form2 form2 = new Form2();
            FormHost.Show(form2);
            FormHost.Hide(this);
        }

        /// <summary>
        /// Login: looks up the account by username, then BCrypt-verifies the password.
        /// Fixes the original SQL injection vulnerability.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                _errors.Clear();
                bool missingUsername = string.IsNullOrWhiteSpace(textBox12.Text);
                bool missingPassword = string.IsNullOrWhiteSpace(textBox2.Text);
                if (missingUsername) _errors.SetError(textBox12Host, "Username is required.");
                if (missingPassword) _errors.SetError(textBox2Host, "Password is required.");
                if (missingUsername || missingPassword)
                {
                    (missingUsername ? textBox12 : textBox2).Focus();
                    return;
                }

                using var ctx = DatabaseService.CreateContext();

                var account = ctx.Accounts.AsNoTracking()
                    .FirstOrDefault(a => a.Username == textBox12.Text.Trim());

                bool loginOk = account is not null
                               && BCrypt.Net.BCrypt.Verify(textBox2.Text, account.Password);

                if (loginOk)
                {
                    tb = textBox12;
                    textBox2.Text = string.Empty;
                    Form3 form3 = new Form3();
                    FormHost.Show(form3);
                    FormHost.Hide(this);
                    Toast.Show("Login Successful", form3);
                }
                else
                {
                    Dialogs.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Login failed", ex);
                Dialogs.Show($"Could not sign in.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Verify DB connectivity on startup so the user gets a clear message
            try
            {
                using var ctx = DatabaseService.CreateContext();
                ctx.Database.OpenConnection();
                ctx.Database.CloseConnection();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Login screen database check failed", ex);
                Dialogs.Show(
                    $"Cannot connect to database. Please check your connection settings.\n\nError ID: {errorId}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void iconPictureBox1_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {
                textBox2.PasswordChar = '*';
                iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.Eye;
                isPasswordVisible = false;
            }
            else
            {
                textBox2.PasswordChar = '\0';
                iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.EyeSlash;
                isPasswordVisible = true;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!button1.Focused)
                {
                    button2.PerformClick();
                    e.SuppressKeyPress = true;
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                textBox2.Text = string.Empty;
                e.SuppressKeyPress = true;
            }
        }
    }
}
