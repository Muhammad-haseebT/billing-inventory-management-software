using WinFormsApp2.UI.Controls;

namespace WinFormsApp2.UI
{
    /// <summary>
    /// Single exit path for secondary windows (register window, shell).
    /// NEW-001: exits only when no other real form stays visible, so a hidden form
    /// can never keep the process running without a visible window. Toast is a
    /// short-lived notification and must not keep the app alive.
    /// </summary>
    internal static class AppExit
    {
        public static void IfNoVisibleForm(Form closingForm)
        {
            bool anyVisible = Application.OpenForms.Cast<Form>()
                .Any(f => !ReferenceEquals(f, closingForm)
                          && f.Visible
                          && !f.IsDisposed
                          && f is not Toast);

            if (anyVisible) return;
            Exit();
        }

        public static void Exit() => Application.Exit();
    }
}
