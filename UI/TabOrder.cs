using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp2.UI
{
    public static class TabOrder
    {
        public static void Apply(Control root)
        {
            if (root is null) return;
            foreach (Control child in root.Controls)
            {
                Apply(child);
            }
            var ordered = root.Controls.Cast<Control>()
                .Where(c => c.Visible)
                .OrderBy(c => c.Top)
                .ThenBy(c => c.Left)
                .ToList();
            for (int i = 0; i < ordered.Count; i++)
            {
                ordered[i].TabIndex = i;
            }
        }
    }
}