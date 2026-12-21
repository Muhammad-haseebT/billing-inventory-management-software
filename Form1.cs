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
        public TextBox tb;
        public static Form1 f = null!;

        public Form1()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';
            f = this;
            tb = textBox12;
            textBox12.Focus();
            this.KeyPreview = true;

            Theme.StylePrimaryButton(button2);
            Theme.StyleLinkButton(button1);

            panelRight.Resize += (s, e) => CenterCard();
            panelLeft.Resize += (s, e) => CenterBrand();
            CenterCard();
            CenterBrand();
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

        private void pictureBox2_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
            form2.FormClosed += (s, args) => Application.Exit();
        }

        /// <summary>
        /// Login: looks up the account by username, then BCrypt-verifies the password.
        /// Fixes the original SQL injection vulnerability.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox12.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Please fill all the fields");
                    return;
                }

                using var ctx = DatabaseService.CreateContext();

                var account = ctx.Accounts
                    .FirstOrDefault(a => a.Username == textBox12.Text.Trim());

                bool loginOk = account is not null
                               && BCrypt.Net.BCrypt.Verify(textBox2.Text, account.Password);

                if (loginOk)
                {
                    tb = textBox12;
                    Form3 form3 = new Form3();
                    form3.Show();
                    this.Hide();
                    form3.FormClosed += (s, args) => Application.Exit();
                    Toast.Show("Login Successful", form3);
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Login failed", ex);
                MessageBox.Show($"Could not sign in.\n\nError ID: {errorId}", "Error",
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
                MessageBox.Show(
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
            }
        }
    }
}
