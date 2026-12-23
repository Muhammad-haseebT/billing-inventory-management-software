using System.Windows.Forms;

namespace WinFormsApp2.UI
{
    /// <summary>
    /// Shared setup for inline ErrorProvider validation.
    /// The provider draws the red icon at the field; the message is its tooltip.
    /// </summary>
    public static class ValidationUi
    {
        /// <summary>Creates a steady ErrorProvider attached to the host form.</summary>
        public static ErrorProvider CreateProvider(Control host)
        {
            var provider = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

            void Attach()
            {
                if (provider.ContainerControl is not null) return;
                if (host is Form form)
                    provider.ContainerControl = form;
                else if (host.FindForm() is Form owner)
                    provider.ContainerControl = owner;
            }

            // Forms are their own container; user controls find the form once their handle exists.
            if (host is Form)
                Attach();
            else
                host.HandleCreated += (s, e) => Attach();

            return provider;
        }

        /// <summary>Clears the field error as soon as the user edits the input.</summary>
        public static void ClearOnEdit(ErrorProvider provider, Control field, TextBoxBase box)
        {
            box.TextChanged += (s, e) => provider.SetError(field, string.Empty);
        }

        /// <summary>Clears the field error as soon as the user picks another item.</summary>
        public static void ClearOnSelect(ErrorProvider provider, Control field, ComboBox combo)
        {
            combo.SelectedIndexChanged += (s, e) => provider.SetError(field, string.Empty);
        }
    }
}
