using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Services;

namespace WinFormsApp2
{
    public partial class Form2 : Form
    {
        bool isPasswordVisible = false;

        public Form2()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';
            textBox1.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit the application?",
                "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                Application.Exit();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e) { }

        /// <summary>
        /// Register: validates input, hashes the password with BCrypt, then saves via EF.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
                {
                    MessageBox.Show("Please fill all the fields");
                    return;
                }
                else if (!Regex.IsMatch(textBox1.Text, @"^[a-zA-Z]+$"))
                {
                    MessageBox.Show("Username must be in alphabets");
                    return;
                }
                else if (!Regex.IsMatch(textBox2.Text.Trim(), @"^(?=[a-zA-Z])(?=.*\d)(?=.*[@#$%^&*]).{6,}$"))
                {
                    MessageBox.Show(
                        "Password must start with an alphabet, include at least one number and one special character, and be at least 6 characters long.",
                        "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var ctx = DatabaseService.CreateContext();

                // Check for duplicate username before attempting insert
                if (ctx.Accounts.Any(a => a.Username == textBox1.Text.Trim()))
                {
                    MessageBox.Show("Username already exists");
                    return;
                }

                // Hash the password before storing
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(textBox2.Text);

                ctx.Accounts.Add(new Account
                {
                    Username = textBox1.Text.Trim(),
                    Password = hashedPassword
                });
                ctx.SaveChanges();

                MessageBox.Show("Register successfully");
                this.Hide();
                Form1 form1 = new Form1();
                form1.Show();
            }
            catch (Exception ex)
            {
                string errorId = AppLog.Error("Registration failed", ex);
                MessageBox.Show($"Registration could not be completed.\n\nError ID: {errorId}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show(
                    $"Cannot connect to database. Please check your connection settings.\n\nError ID: {errorId}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
