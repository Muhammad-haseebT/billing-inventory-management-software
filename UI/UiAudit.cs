#if DEBUG
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace WinFormsApp2.UI
{
    public static class UiAudit
    {
        private static DateTime _lastProcessed = DateTime.MinValue;

        public static void Poll(Form3 shell)
        {
            if (Environment.GetEnvironmentVariable("PCE_UI_AUDIT") != "1") return;
            try
            {
                string root = ProjectRoot();
                string auditDir = Path.Combine(root, "ui-audit");
                Directory.CreateDirectory(auditDir);
                string cmdPath = Path.Combine(auditDir, "cmd.txt");
                if (!File.Exists(cmdPath)) return;

                string cmd = string.Empty;
                for (int attempt = 0; attempt < 5; attempt++)
                {
                    try { cmd = File.ReadAllText(cmdPath).Trim(); File.Delete(cmdPath); break; }
                    catch (IOException) { System.Threading.Thread.Sleep(50); }
                }
                if (string.IsNullOrWhiteSpace(cmd)) return;

                string[] parts = cmd.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 3 || !parts[0].Equals("audit", StringComparison.OrdinalIgnoreCase))
                    return;

                string screen = parts[1];
                string[] size = parts[2].Split('x');
                if (size.Length != 2) return;
                if (!int.TryParse(size[0], out int w) || !int.TryParse(size[1], out int h)) return;

                try { Run(shell, screen, w, h); }
                catch (Exception ex) { try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "audit_error.txt"), ex.ToString()); } catch { } throw; }
            }
            catch (Exception ex) { try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "audit_error.txt"), ex.ToString()); } catch { } }
        }

        private static void Run(Form3 shell, string screen, int w, int h)
        {
            string root = ProjectRoot();
            string auditDir = Path.Combine(root, "ui-audit");
            Directory.CreateDirectory(Path.Combine(auditDir, "maps"));

            shell.Invoke(new Action(() => { shell.ClientSize = new Size(w, h); }));
            shell.Invoke(new Action(() => { ActivateScreen(shell, screen); }));

            // Wait for async loads / layout.
            System.Threading.Thread.Sleep(900);

            var findings = new List<Finding>();
            Control? target = null;
            shell.Invoke(new Action(() =>
            {
                target = GetScreenControl(shell, screen);
                if (target != null)
                {
                    AuditControl(target, target, findings);
                    CheckHScroll(target, findings);
                    CheckEmptyGrids(target, findings);
                    CheckGridColumnClipped(target, findings);
                }
            }));

            string mapPath = Path.Combine(auditDir, "maps", $"{screen}_{w}x{h}.txt");
            if (target != null)
                File.WriteAllText(mapPath, BuildMap(target));

            var result = new
            {
                screen,
                width = w,
                height = h,
                findings = findings.Select(f => new { f.Type, f.Control, f.Details }).ToList(),
                counts = findings.GroupBy(f => f.Type).ToDictionary(g => g.Key, g => g.Count())
            };

            Directory.CreateDirectory(Path.Combine(auditDir, "results"));
            File.WriteAllText(Path.Combine(auditDir, "result.json"),
                JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
            File.WriteAllText(Path.Combine(auditDir, "results", $"{screen}_{w}x{h}.json"),
                JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
        }

        private static void ActivateScreen(Form3 shell, string screen)
        {
            if (screen.Equals("stock", StringComparison.OrdinalIgnoreCase))
            {
                var sc = shell.Controls.Find("stock1", true).FirstOrDefault();
                sc?.BringToFront();
                return;
            }
            Button? btn = screen.ToLowerInvariant() switch
            {
                "dashboard" => shell.Controls.Find("iconButton1", true).FirstOrDefault() as Button,
                "sell" => shell.Controls.Find("iconButton4", true).FirstOrDefault() as Button,
                "invoices" => shell.Controls.Find("iconButton3", true).FirstOrDefault() as Button,
                "products" => shell.Controls.Find("iconButton2", true).FirstOrDefault() as Button,
                "addproduct" => shell.Controls.Find("iconButton5", true).FirstOrDefault() as Button,
                "stock" => shell.Controls.Find("iconButton6", true).FirstOrDefault() as Button,
                "ledger" => shell.Controls.Find("iconButton7", true).FirstOrDefault() as Button,
                "customerledger" => shell.Controls.Find("iconButton9", true).FirstOrDefault() as Button,
                "updateledger" => shell.Controls.Find("iconButton8", true).FirstOrDefault() as Button,
                _ => null
            };
            btn?.PerformClick();
        }

        private static Control? GetScreenControl(Form3 shell, string screen)
        {
            string name = screen.ToLowerInvariant() switch
            {
                "dashboard" => "userControl11",
                "sell" => "sell1",
                "invoices" => "invoice1",
                "products" => "userControl21",
                "addproduct" => "addproduct1",
                "stock" => "stock1",
                "ledger" => "ledger1",
                "customerledger" => "overall1",
                "updateledger" => "upledger1",
                _ => null
            };
            if (name is null) return null;
            return shell.Controls.Find(name, true).FirstOrDefault();
        }

        private static void AuditControl(Control root, Control parent, List<Finding> findings)
        {
            foreach (Control c in parent.Controls)
            {
                if (!c.Visible) continue;

                // Out of bounds
                if (c.Parent != null)
                {
                    var client = c.Parent.ClientRectangle;
                    if (c.Left < -1 || c.Top < -1 || c.Right > client.Width + 1 || c.Bottom > client.Height + 1)
                        findings.Add(new Finding("OUT_OF_BOUNDS", NamePath(c), $"Bounds {c.Bounds} outside parent {client}"));
                }

                // Too small interactive
                if (IsInteractive(c) && (c.Width < 24 || c.Height < 24))
                    findings.Add(new Finding("TOO_SMALL", NamePath(c), $"{c.Width}x{c.Height}"));

                // Font
                if (c is Label || c is Button || c is TextBox || c is ComboBox)
                {
                    if (!string.Equals(c.Font.FontFamily.Name, "Segoe UI", StringComparison.OrdinalIgnoreCase))
                        findings.Add(new Finding("FONT", NamePath(c), c.Font.FontFamily.Name));
                }

                // Low contrast
                if (c is Label || c is Button || c is TextBox || c is ComboBox || c is CheckBox || c is RadioButton)
                {
                    Color bg = EffectiveBackColor(c);
                    Color fg = c.ForeColor;
                    if (bg != Color.Transparent && fg != Color.Transparent)
                    {
                        double ratio = ContrastRatio(fg, bg);
                        bool large = c.Font.SizeInPoints >= 14 && c.Font.Bold;
                        double threshold = large ? 3.0 : 4.5;
                        if (ratio < threshold)
                            findings.Add(new Finding("LOW_CONTRAST", NamePath(c), $"{ratio:0.00} < {threshold}"));
                    }
                }

                // Clipped text
                if (c is Label lbl && !lbl.AutoSize)
                {
                    Size measured = TextRenderer.MeasureText(lbl.Text ?? string.Empty, lbl.Font,
                        new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                    if (!string.IsNullOrEmpty(lbl.Text) && (measured.Width > lbl.ClientSize.Width + 2 || measured.Height > lbl.ClientSize.Height + 2))
                    {
                        // Allow wrapping if height fits with given width
                        Size wrapped = TextRenderer.MeasureText(lbl.Text, lbl.Font,
                            new Size(Math.Max(1, lbl.ClientSize.Width), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                        if (wrapped.Height > lbl.ClientSize.Height + 2 || wrapped.Width > lbl.ClientSize.Width + 2)
                            findings.Add(new Finding("CLIPPED_TEXT", NamePath(c), $"text {measured.Width}x{measured.Height} in {lbl.ClientSize.Width}x{lbl.ClientSize.Height}"));
                    }
                }
                if (c is Button btn && !btn.AutoSize)
                {
                    Size measured = TextRenderer.MeasureText(btn.Text ?? string.Empty, btn.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                    if (!string.IsNullOrEmpty(btn.Text) && (measured.Width > btn.ClientSize.Width + 2 || measured.Height > btn.ClientSize.Height + 2))
                        findings.Add(new Finding("CLIPPED_TEXT", NamePath(c), $"text {measured.Width}x{measured.Height} in {btn.ClientSize.Width}x{btn.ClientSize.Height}"));
                }
                if (c is TextBox tb && !tb.Multiline)
                {
                    Size measured = TextRenderer.MeasureText(tb.Text ?? string.Empty, tb.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                    if (!string.IsNullOrEmpty(tb.Text) && measured.Width > tb.ClientSize.Width + 2)
                        findings.Add(new Finding("CLIPPED_TEXT", NamePath(c), $"text {measured.Width} in {tb.ClientSize.Width}"));
                }

                // Accessible name
                if (IsInteractive(c))
                {
                    if (string.IsNullOrWhiteSpace(c.AccessibleName) && string.IsNullOrWhiteSpace(c.Text))
                        findings.Add(new Finding("NO_ACCESSIBLE_NAME", NamePath(c), "missing"));
                }

                // Tab order duplicates
                if (c.Parent != null)
                {
                    var siblings = c.Parent.Controls.Cast<Control>().Where(x => x.Visible).ToList();
                    var dupes = siblings.GroupBy(x => x.TabIndex).Where(g => g.Count() > 1).Select(g => g.Key);
                    foreach (int t in dupes.Distinct())
                        findings.Add(new Finding("TAB_ORDER", NamePath(c.Parent), $"duplicate TabIndex {t}"));
                }

                AuditControl(root, c, findings);
            }

            // Overlap siblings
            if (parent != root || true)
            {
                var visible = parent.Controls.Cast<Control>().Where(c => c.Visible && !IsContainer(c) && c.Dock == DockStyle.None).ToList();
                for (int i = 0; i < visible.Count; i++)
                    for (int j = i + 1; j < visible.Count; j++)
                    {
                        var a = visible[i].Bounds;
                        var b = visible[j].Bounds;
                        int ix = Math.Max(0, Math.Min(a.Right, b.Right) - Math.Max(a.Left, b.Left));
                        int iy = Math.Max(0, Math.Min(a.Bottom, b.Bottom) - Math.Max(a.Top, b.Top));
                        if (ix > 2 && iy > 2)
                            findings.Add(new Finding("OVERLAP", $"{NamePath(visible[i])} vs {NamePath(visible[j])}", $"{ix}x{iy}"));
                    }
            }

            // Tab order visual backwards
            if (parent.Controls.Count > 1)
            {
                var ordered = parent.Controls.Cast<Control>().Where(c => c.Visible).OrderBy(c => c.TabIndex).ToList();
                for (int i = 1; i < ordered.Count; i++)
                {
                    if (ordered[i].Top + 40 < ordered[i - 1].Top)
                        findings.Add(new Finding("TAB_ORDER", NamePath(parent), $"{ordered[i].Name} is above {ordered[i - 1].Name}"));
                }
            }
        }

        private static void CheckHScroll(Control screen, List<Finding> findings)
        {
            int maxRight = 0;
            void Walk(Control c)
            {
                if (!c.Visible) return;
                maxRight = Math.Max(maxRight, c.Right);
                foreach (Control child in c.Controls) Walk(child);
            }
            Walk(screen);
            if (maxRight > screen.ClientSize.Width + 2)
                findings.Add(new Finding("HSCROLL", screen.Name ?? "screen", $"content right {maxRight} > {screen.ClientSize.Width}"));
        }

        private static void CheckEmptyGrids(Control screen, List<Finding> findings)
        {
            foreach (var grid in AllControls(screen).OfType<DataGridView>())
            {
                if (grid.Rows.Count == 0)
                {
                    bool hasEmptyState = AllControls(screen).Any(c => c.Visible && c.GetType().Name.Contains("EmptyState", StringComparison.OrdinalIgnoreCase));
                    if (!hasEmptyState)
                        findings.Add(new Finding("EMPTY_GRID_NO_STATE", NamePath(grid), "grid has 0 rows"));
                }
            }
        }

        private static void CheckGridColumnClipped(Control screen, List<Finding> findings)
        {
            foreach (var grid in AllControls(screen).OfType<DataGridView>())
            {
                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (col.DefaultCellStyle.WrapMode == DataGridViewTriState.True) continue;
                    int maxWidth = col.Width;
                    int sample = 0;
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow) continue;
                        if (sample++ >= 50) break;
                        string text = Convert.ToString(row.Cells[col.Index].Value) ?? string.Empty;
                        Size m = TextRenderer.MeasureText(text, col.HeaderCell.Style.Font ?? grid.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
                        if (m.Width > maxWidth + 2)
                        {
                            findings.Add(new Finding("GRID_COLUMN_CLIPPED", $"{NamePath(grid)}.{col.Name}", $"{m.Width} > {maxWidth}"));
                            break;
                        }
                    }
                }
            }
        }

        private static IEnumerable<Control> AllControls(Control root)
        {
            yield return root;
            foreach (Control c in root.Controls)
                foreach (var x in AllControls(c)) yield return x;
        }

        private static bool IsInteractive(Control c) =>
            c is Button || c is TextBox || c is ComboBox || c is CheckBox || c is RadioButton || c is DataGridView || c is ListBox;

        private static bool IsContainer(Control c) =>
            c is Panel || c is TableLayoutPanel || c is FlowLayoutPanel || c is GroupBox || c is TabControl || c is SplitContainer;

        private static Color EffectiveBackColor(Control c)
        {
            Control? cur = c;
            while (cur != null)
            {
                if (cur.BackColor != Color.Transparent) return cur.BackColor;
                cur = cur.Parent;
            }
            return Color.White;
        }

        private static double ContrastRatio(Color fg, Color bg)
        {
            double l1 = RelativeLuminance(fg);
            double l2 = RelativeLuminance(bg);
            double lighter = Math.Max(l1, l2);
            double darker = Math.Min(l1, l2);
            return (lighter + 0.05) / (darker + 0.05);
        }

        private static double RelativeLuminance(Color c)
        {
            double r = Channel(c.R / 255.0);
            double g = Channel(c.G / 255.0);
            double b = Channel(c.B / 255.0);
            return 0.2126 * r + 0.7152 * g + 0.0722 * b;
        }

        private static double Channel(double v)
        {
            return v <= 0.03928 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
        }

        private static string NamePath(Control c)
        {
            if (c.Name is not null && c.Name.Length > 0) return c.Name;
            return c.GetType().Name;
        }

        private static string BuildMap(Control root)
        {
            var sb = new System.Text.StringBuilder();
            void Walk(Control c, int depth)
            {
                if (!c.Visible) return;
                sb.Append(new string(' ', depth * 2));
                sb.Append($"{c.Name ?? c.GetType().Name} [{c.GetType().Name}] Text=\"{c.Text}\" Bounds={c.Bounds} Visible={c.Visible} Enabled={c.Enabled} TabIndex={c.TabIndex}");
                sb.AppendLine();
                foreach (Control child in c.Controls) Walk(child, depth + 1);
            }
            Walk(root, 0);

            // ErrorProvider messages
            sb.AppendLine();
            sb.AppendLine("ErrorProvider messages:");
            var providers = new List<ErrorProvider>();
            var form = root.FindForm();
            if (form != null)
            {
                foreach (var f in form.GetType().GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public))
                {
                    if (typeof(ErrorProvider).IsAssignableFrom(f.FieldType))
                    {
                        if (f.GetValue(form) is ErrorProvider ep) providers.Add(ep);
                    }
                }
            }
            foreach (var ucField in root.GetType().GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public))
            {
                if (typeof(ErrorProvider).IsAssignableFrom(ucField.FieldType))
                {
                    if (ucField.GetValue(root) is ErrorProvider ep) providers.Add(ep);
                }
            }
            foreach (var ep in providers.Distinct())
            {
                foreach (Control c in AllControls(root))
                {
                    string msg = ep.GetError(c);
                    if (!string.IsNullOrWhiteSpace(msg))
                        sb.AppendLine($"  {NamePath(c)}: {msg}");
                }
            }
            return sb.ToString();
        }

        private static string ProjectRoot()
        {
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 8; i++)
            {
                if (File.Exists(Path.Combine(dir, "WinFormsApp2.csproj"))) return dir;
                dir = Path.GetDirectoryName(dir)!;
            }
            return Directory.GetCurrentDirectory();
        }

        private sealed class Finding
        {
            public string Type { get; }
            public string Control { get; }
            public string Details { get; }
            public Finding(string type, string control, string details)
            {
                Type = type; Control = control; Details = details;
            }
        }
    }
}
#endif