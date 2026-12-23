using System.Windows.Forms;

namespace WinFormsApp2
{
    public static class FormHost
    {
        public enum ModeType { Real, Silent }
        public static ModeType Mode = ModeType.Real;
        public static DialogResult SilentDialogResult = DialogResult.OK;
        public static readonly List<Form> SilentlyShown = new();

        public static void Show(Form form)
        {
            if (Mode == ModeType.Real)
            {
                form.Show();
                return;
            }
            if (!form.IsHandleCreated) _ = form.Handle;
            form.PerformLayout();
            SilentlyShown.Add(form);
        }

        public static DialogResult ShowDialog(Form form, IWin32Window? owner = null)
        {
            if (Mode == ModeType.Real)
            {
                return owner is null ? form.ShowDialog() : form.ShowDialog(owner);
            }
            if (!form.IsHandleCreated) _ = form.Handle;
            form.PerformLayout();
            SilentlyShown.Add(form);
            return SilentDialogResult;
        }

        public static void Hide(Form form)
        {
            form.Hide();
        }

        public static void Close(Form form)
        {
            form.Close();
        }
    }
}