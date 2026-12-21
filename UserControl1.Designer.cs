namespace WinFormsApp2
{
    partial class UserControl1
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
            label1 = new Label();
            labelSub = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1 - welcome heading
            // 
            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Name = "label1";
            label1.Size = new Size(700, 120);
            label1.Location = new Point(0, 0);
            label1.TabIndex = 0;
            label1.Text = "Welcome";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // labelSub - subtitle
            // 
            labelSub.AutoSize = false;
            labelSub.Font = new Font("Segoe UI", 14F, FontStyle.Regular);
            labelSub.ForeColor = Color.FromArgb(172, 126, 241);
            labelSub.Name = "labelSub";
            labelSub.Size = new Size(700, 40);
            labelSub.Location = new Point(0, 130);
            labelSub.TabIndex = 1;
            labelSub.Text = "Welcome to PC Emporium Inventory System";
            labelSub.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1 - container centered on screen
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.Transparent;
            panel1.Size = new Size(700, 200);
            panel1.Location = new Point(200, 200);
            panel1.Name = "panel1";
            panel1.TabIndex = 2;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(labelSub);
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 30, 90);
            Controls.Add(panel1);
            Name = "UserControl1";
            Load += UserControl1_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label labelSub;
        private Panel panel1;
    }
}
