using System;
using System.Drawing;
using System.Windows.Forms;
using FontAwesome.Sharp;
using WinFormsApp2.Config;
using WinFormsApp2.UI;

namespace WinFormsApp2
{
    public partial class Form3 : Form
    {
        private IconButton? currentBtn;
        private Panel leftBorderBtn;
        private System.Windows.Forms.Timer? _clockTimer;
        private string _currentPage = "Dashboard";
        private bool _loggingOut;
        // Test seam: the off-screen harness replaces this to answer the exit prompt without a modal dialog.
        internal static Func<DialogResult> ConfirmExitPrompt = () => Dialogs.Show(
            "Are you sure you want to exit?",
            "Exit Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);
        // currentChildForm removed — navigation uses BringToFront() instead

        public Form3()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.ControlBox = true;
            this.MinimizeBox = true;
            this.MaximizeBox = true;

            leftBorderBtn = new Panel
            {
                Size = new Size(4, 44),
                BackColor = Color.White,
                Visible = false
            };
            panel1.Controls.Add(leftBorderBtn);
            leftBorderBtn.BringToFront();

            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.KeyDown += Form3_KeyDown;

#if DEBUG
            if (Environment.GetEnvironmentVariable("PCE_UI_AUDIT") == "1")
            {
                var auditTimer = new System.Windows.Forms.Timer { Interval = 250 };
                auditTimer.Tick += (_, _) => WinFormsApp2.UI.UiAudit.Poll(this);
                auditTimer.Start();
            }
#endif
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;

            // BUG-020: confirm on the shell only. Logout closes without the prompt.
            this.FormClosing += Form3_FormClosing;
            ApplyDesign();

            // Settings button (generic store profile)
            var settingsButton = new Button
            {
                Text = "Settings",
                Dock = DockStyle.Right,
                Width = 90,
                FlatStyle = FlatStyle.Flat,
                AccessibleName = "Settings"
            };
            Theme.StyleSecondaryButton(settingsButton);
            settingsButton.Margin = new Padding(0, 8, 8, 8);
            settingsButton.Click += (_, _) =>
            {
                using var form = new SettingsForm();
                FormHost.ShowDialog(form, this);
                labelBrand.Text = ConfigService.Load().StoreName;
            };
            panelTop.Controls.Add(settingsButton);
            settingsButton.BringToFront();

            // Rounded username chip in the top bar
            panelUserChip.Resize += (s, e) => Theme.ApplyRoundedRegion(panelUserChip, 17);
            Theme.ApplyRoundedRegion(panelUserChip, 17);

            ActivateButton(iconButton1, RGBColors.color1);
            userControl11.BringToFront();

            panel1.Resize += (s, e) => PositionLeftBar();
            panelNavWrap.Resize += (s, e) => PositionLeftBar();
            panelNavWrap.Scroll += (s, e) => PositionLeftBar();
        }

        private void ApplyDesign()
        {
            iconButton1.AccessibleName = "Dashboard";
            iconButton4.AccessibleName = "Sell";
            iconButton3.AccessibleName = "Invoices";
            iconButton2.AccessibleName = "Products";
            iconButton5.AccessibleName = "Add Product";
            iconButton6.AccessibleName = "Stock";
            iconButton7.AccessibleName = "Ledger";
            iconButton9.AccessibleName = "Customer Ledger";
            iconButton8.AccessibleName = "Update Ledger";
            iconButton10.AccessibleName = "Logout";
        }

        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(172, 126, 241);
            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
            public static Color color6 = Color.FromArgb(24, 161, 251);
        }

        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn is IconButton btn)
            {
                DisableButton();
                currentBtn = btn;
                currentBtn.BackColor = Theme.SidebarActive;
                currentBtn.ForeColor = Color.White;
                currentBtn.IconColor = Color.White;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;

                _currentPage = currentBtn.Text;
                labelPageTitle.Text = _currentPage;

                PositionLeftBar();
            }
        }

        private void PositionLeftBar()
        {
            if (currentBtn == null || !panel1.IsHandleCreated || !currentBtn.IsHandleCreated) return;

            Point p = panel1.PointToClient(currentBtn.PointToScreen(Point.Empty));
            int maxY = Math.Max(0, panel1.ClientSize.Height - currentBtn.Height);
            int y = Math.Max(0, Math.Min(maxY, p.Y));
            leftBorderBtn.Location = new Point(0, y);
            leftBorderBtn.Size = new Size(4, currentBtn.Height);
            leftBorderBtn.BackColor = Color.White;
            leftBorderBtn.Visible = currentBtn.Visible;
            leftBorderBtn.BringToFront();
        }

        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Theme.SidebarBg;
                currentBtn.ForeColor = Theme.SidebarText;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Theme.SidebarText;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void iconButton4_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color4);
            sell1.BringToFront();
            sell1.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            userControl11.BringToFront();
            userControl11.NotifyShown();
            userControl11.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color2);
            userControl21.BringToFront();
            userControl21.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color3);
            invoice1.BringToFront();
            invoice1.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton5_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color6);
            addproduct1.BringToFront();
            addproduct1.SelectNextControl(null, true, true, true, true);
        }

        private void Form3_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_loggingOut) return; // logout closes the shell without the exit prompt

            // NEW-001: allow the close only on Yes. Form3_FormClosed then exits
            // through AppExit only when no other form (login) stays visible.
            if (ConfirmExitPrompt() != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Top bar: logged-in username + live clock (same data source as before)
            labelUser.Text = Form1.f?.tb?.Text ?? "User";
            labelBrand.Text = ConfigService.Load().StoreName;
            labelClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy   HH:mm:ss");

            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (s, _) =>
                labelClock.Text = DateTime.Now.ToString("ddd, dd MMM yyyy   HH:mm:ss");
            _clockTimer.Start();

            PositionLeftBar();
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_clockTimer != null)
            {
                _clockTimer.Stop();
                _clockTimer.Dispose();
                _clockTimer = null;
            }

            AppExit.IfNoVisibleForm(this);
        }

        private void Form3_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && !e.Alt && !e.Shift)
            {
                switch (e.KeyCode)
                {
                    case Keys.D1: case Keys.NumPad1: iconButton1_Click(iconButton1, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D2: case Keys.NumPad2: iconButton4_Click(iconButton4, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D3: case Keys.NumPad3: iconButton3_Click(iconButton3, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D4: case Keys.NumPad4: iconButton2_Click(iconButton2, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D5: case Keys.NumPad5: iconButton5_Click(iconButton5, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D6: case Keys.NumPad6: iconButton6_Click_3(iconButton6, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D7: case Keys.NumPad7: iconButton7_Click_2(iconButton7, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D8: case Keys.NumPad8: iconButton9_Click(iconButton9, EventArgs.Empty); e.Handled = true; break;
                    case Keys.D9: case Keys.NumPad9: iconButton8_Click(iconButton8, EventArgs.Empty); e.Handled = true; break;
                }
            }
            else if (e.KeyCode == Keys.F9)
            {
                if (_currentPage == "Sell")
                {
                    sell1.TriggerCompleteSale();
                    e.Handled = true;
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (_currentPage == "Sell")
                {
                    sell1.ClearInputRow();
                    e.Handled = true;
                }
            }
        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {
            using var pen = new Pen(Theme.CardBorder, 1f);
            e.Graphics.DrawLine(pen, 0, panelTop.Height - 1, panelTop.Width, panelTop.Height - 1);
        }

        private void iconButton7_Click_2(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color4);
            ledger1.BringToFront();
            ledger1.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton6_Click_3(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color2);
            stock1.BringToFront();
            stock1.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton8_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color1);
            upledger1.BringToFront();
            upledger1.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton9_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color3);
            overall1.BringToFront();
            overall1.SelectNextControl(null, true, true, true, true);
        }

        private void iconButton10_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, RGBColors.color5);

            // BUG-011 / NEW-001: show the single existing login form and close this shell.
            // Never create a second Form1.
            _loggingOut = true;
            Form1? login = Form1.f;
            if (login is null || login.IsDisposed)
            {
                AppExit.Exit();
                return;
            }
            FormHost.Show(login);
            login.Activate();
            this.Close();
        }
    }
}
