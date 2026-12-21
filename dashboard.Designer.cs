namespace WinFormsApp2
{
    partial class dashboard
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
            panelCenter = new Panel();
            panelCenter.SuspendLayout();
            SuspendLayout();
            // 
            // label1 - dashboard title label
            // 
            label1.AutoSize = false;
            label1.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLight;
            label1.Name = "label1";
            label1.Dock = DockStyle.Fill;
            label1.TabIndex = 0;
            label1.Text = "";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelCenter - centered container that fills the control
            // 
            panelCenter.Anchor = AnchorStyles.None;
            panelCenter.BackColor = Color.Transparent;
            panelCenter.Size = new Size(700, 200);
            panelCenter.Location = new Point(150, 200);
            panelCenter.Name = "panelCenter";
            panelCenter.TabIndex = 1;
            panelCenter.Controls.Add(label1);
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(31, 30, 68);
            Controls.Add(panelCenter);
            Name = "dashboard";
            Load += dashboard_Load;
            panelCenter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panelCenter;
    }
}
