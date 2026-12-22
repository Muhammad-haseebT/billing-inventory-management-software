using System.Windows.Forms;

namespace WinFormsApp2
{
    public static class Dialogs
    {
        public static Func<IWin32Window?, string, string, MessageBoxButtons, MessageBoxIcon, DialogResult> Handler =
            (owner, text, caption, buttons, icon) => MessageBox.Show(owner!, text, caption, buttons, icon);

        public static DialogResult Show(string text) => Show((IWin32Window?)null, text);
        public static DialogResult Show(string text, string caption) => Show((IWin32Window?)null, text, caption);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons) => Show((IWin32Window?)null, text, caption, buttons);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) => Show(null, text, caption, buttons, icon);
        public static DialogResult Show(IWin32Window? owner, string text) => Show(owner, text, "", MessageBoxButtons.OK, MessageBoxIcon.None);
        public static DialogResult Show(IWin32Window? owner, string text, string caption) => Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None);
        public static DialogResult Show(IWin32Window? owner, string text, string caption, MessageBoxButtons buttons) => Show(owner, text, caption, buttons, MessageBoxIcon.None);
        public static DialogResult Show(IWin32Window? owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) =>
            Handler(owner, text, caption, buttons, icon);
    }
}