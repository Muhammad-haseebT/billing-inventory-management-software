using WinFormsApp2.Data;
using WinFormsApp2.Services;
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
                    MessageBox.Show("Login Successful");
                    tb = textBox12;
                    Form3 form3 = new Form3();
                    form3.Show();
                    this.Hide();
                    form3.FormClosed += (s, args) => Application.Exit();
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
                button2.PerformClick();
            }
        }
    }
}
