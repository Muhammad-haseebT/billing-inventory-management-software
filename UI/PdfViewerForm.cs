using System.IO;
using PdfiumViewer;

namespace WinFormsApp2.UI
{
    public class PdfViewerForm : Form
    {
        private readonly PdfViewer _viewer;
        private readonly PdfDocument _document;
        private readonly string _filePath;

        public PdfViewerForm(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("PDF file not found.", filePath);

            _filePath = filePath;

            Text = "PDF Preview - " + Path.GetFileName(filePath);
            AutoScaleMode = AutoScaleMode.Font;
            MinimumSize = new Size(700, 500);
            StartPosition = FormStartPosition.CenterParent;
            Width = 900;
            Height = 700;

            _viewer = new PdfViewer
            {
                Dock = DockStyle.Fill,
                ShowToolbar = true
            };
            _document = PdfDocument.Load(filePath);
            _viewer.Document = _document;

            var saveButton = new Button
            {
                Text = "Save Copy",
                Dock = DockStyle.Bottom,
                Height = 32
            };
            saveButton.Click += SaveButton_Click;

            Controls.Add(_viewer);
            Controls.Add(saveButton);
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Save PDF Copy",
                Filter = "PDF Files (*.pdf)|*.pdf",
                FileName = Path.GetFileName(_filePath)
            };

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    File.Copy(_filePath, dlg.FileName, overwrite: true);
                    MessageBox.Show("PDF copy saved.", "Save Copy",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not save the copy.\n\n{ex.Message}", "Save Copy",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _viewer.Document = null;
            _document.Dispose();
            base.OnFormClosed(e);
        }
    }
}