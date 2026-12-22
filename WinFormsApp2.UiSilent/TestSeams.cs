using System;
using System.Windows.Forms;
using WinFormsApp2;

namespace WinFormsApp2.UiSilent
{
    public static class TestSeams
    {
        public static readonly List<(string Text, string Caption)> Recorded = new();
        public static DialogResult NextDialogResult = DialogResult.OK;

        public static void InitializeDatabase()
        {
            var conn = Environment.GetEnvironmentVariable("AP_TEST_CONNECTION");
            WinFormsApp2.Testing.TestGuard.RequireTestDatabase(conn!);
            WinFormsApp2.Data.DatabaseService.Initialize(conn!);
        }

        public static void Begin()
        {
            InitializeDatabase();
            var conn = Environment.GetEnvironmentVariable("AP_TEST_CONNECTION");
            WinFormsApp2.Testing.TestGuard.RequireTestDatabase(conn!);
            WinFormsApp2.Data.DatabaseService.Initialize(conn!);
            FormHost.Mode = FormHost.ModeType.Silent;
            FormHost.SilentlyShown.Clear();
            FormHost.SilentDialogResult = NextDialogResult;
            Recorded.Clear();
            WinFormsApp2.Dialogs.Handler = (owner, text, caption, buttons, icon) =>
            {
                Recorded.Add((text, caption));
                return NextDialogResult;
            };
        }

        public static void End()
        {
            WinFormsApp2.Dialogs.Handler = (owner, text, caption, buttons, icon) =>
                MessageBox.Show(owner!, text, caption, buttons, icon);
        }
    }
}