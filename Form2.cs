using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class Form2 : Form
    {
        bool isPasswordVisible = false;
        private bool _isSaving = false;
        private readonly ErrorProvider _errors;

        public Form2()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';
            textBox1.MaxLength = 100;
            textBox2.MaxLength = 200;
            textBox1.Focus();
            this.KeyPreview = true;
            this.FormClosed += Form2_FormClosed;

            Theme.StylePrimaryButton(button2);
            Theme.StyleLinkButton(button1);

            _errors = ValidationUi.CreateProvider(this);
            _errors.ContainerControl = this;
            ValidationUi.ClearOnEdit(_errors, textBox1Host, textBox1);
            ValidationUi.ClearOnEdit(_errors, textBox2Host, textBox2);
            ApplyDesign();

            panelRight.Resize += (s, e) => CenterCard();
            panelLeft.Resize += (s, e) => CenterBrand();
            CenterCard();
            CenterBrand();
        }

        private void ApplyDesign()
        {
            textBox1.AccessibleName = "Username";
            textBox2.AccessibleName = "Password";
            iconPictureBox1.AccessibleName = "Show or hide password";
            button2.AccessibleName = "Create account";
            button1.AccessibleName = "Back to sign in";

            // Tab order: username, password, create account, back to sign in
            textBox1Host.TabIndex = 0;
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

        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            // NEW-001: show the existing login form and close this window.
            if (ShowExistingLogin() is null)
            {
                AppExit.Exit();
                return;
            }
            this.Close();
        }

        /// <summary>
        /// NEW-001: returns the single application login form (Form1.f), shown and active.
        /// Never creates a second Form1.
        /// </summary>
        private static Form1? ShowExistingLogin()
        {
            Form1? login = Form1.f;
            if (login is null || login.IsDisposed) return null;

            FormHost.Show(login);
            login.Activate();
            return login;
        }

        private void Form2_FormClosed(object? sender, FormClosedEventArgs e)
        {
            AppExit.IfNoVisibleForm(this);
        }

        /// <summary>
        /// Register: validates input, hashes the password with BCrypt, then saves via EF.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            if (_isSaving) return;

            try
            {
                _errors.Clear();
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    _errors.SetError(textBox1Host, "Username is required.");
                    textBox1.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    _errors.SetError(textBox2Host, "Password is required.");
                    textBox2.Focus();
                    return;
                }
                if (!Regex.IsMatch(textBox1.Text, @"^[a-zA-Z]+$"))
                {
                    _errors.SetError(textBox1Host, "Username must be in alphabets");
                    textBox1.Focus();
                    return;
                }
                if (!Regex.IsMatch(textBox2.Text.Trim(), @"^(?=[a-zA-Z])(?=.*\d)(?=.*[@#$%^&*]).{6,}$"))
                {
                    _errors.SetError(textBox2Host,
                        "Password must start with an alphabet, include at least one number and one special character, and be at least 6 characters long.");
                    textBox2.Focus();
                    return;
                }

                _isSaving = true;
                button2.Enabled = false;

                // Duplicate check, password hashing and save live in AccountService.
                AccountService.Register(textBox1.Text.Trim(), textBox2.Text);

                Form1? login = ShowExistingLogin();
                if (login is null)
                {
                    AppExit.Exit();
                    return;
                }
                this.Close();
                Toast.Show("Register successfully", login);
            }
            catch (ValidationException ex)
            {
                Dialogs.Show(ex.Message);
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Registration failed", ex);
                Dialogs.Show($"Registration could not be completed.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                if (!IsDisposed && !button2.IsDisposed)
                    button2.Enabled = true;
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

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox1.Focus();

            // Verify DB connectivity on startup so the user gets a clear message
            try
            {
                using var ctx = DatabaseService.CreateContext();
                ctx.Database.OpenConnection();
                ctx.Database.CloseConnection();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Register screen database check failed", ex);
                Dialogs.Show(
                    $"Cannot connect to database. Please check your connection settings.\n\nError ID: {errorId}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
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
