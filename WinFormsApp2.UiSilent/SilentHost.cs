using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinFormsApp2.UiSilent
{
    public static class SilentHost
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        public static IntPtr ForegroundBefore() => GetForegroundWindow();

        public static bool ForegroundUnchanged(IntPtr before) => GetForegroundWindow() == before;

        public static void RunSta(Action action)
        {
            Exception? ex = null;
            var t = new Thread(() => { try { action(); } catch (Exception e) { ex = e; } });
            t.SetApartmentState(ApartmentState.STA);
            t.Start();
            t.Join();
            if (ex != null) throw ex;
        }

        public static Bitmap Render(Control control, int width, int height)
        {
            control.Size = new Size(width, height);
            if (!control.IsHandleCreated) { _ = control.Handle; }
            control.PerformLayout();
            var bmp = new Bitmap(width, height);
            control.DrawToBitmap(bmp, new Rectangle(0, 0, width, height));
            return bmp;
        }
    }
}