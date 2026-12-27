using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SPCATIAV4
{
    /// <summary>
    /// Phase 2 shared foundations:
    /// - Locale-safe number parsing (accepts 2.5 and 2,5; rejects thousands separators and non-numbers).
    /// - Structured validation result (errors block Generate; warnings allow with notice).
    /// - Safe RunModule wrapper (Hide -> action -> Close on success; restore window + keep inputs on failure).
    /// - Parameterized part/product naming with collision suffix helper.
    /// - Input persistence per module tab in %LOCALAPPDATA%\meowchanic-catia\last_inputs.json.
    /// </summary>
    internal static class MeowFoundations
    {
        private static readonly Regex ValidDecimalRegex = new Regex(
            @"^[+-]?(?:\d+(?:[.,]\d+)?|[.,]\d+)$",
            RegexOptions.Compiled);

        public sealed class ValidationResult
        {
            public readonly List<string> Errors = new List<string>();
            public readonly List<string> Warnings = new List<string>();

            public bool HasErrors { get { return Errors.Count > 0; } }
            public bool HasWarnings { get { return Warnings.Count > 0; } }

            public void Error(string message)
            {
                if (!string.IsNullOrWhiteSpace(message)) Errors.Add(message);
            }

            public void Warn(string message)
            {
                if (!string.IsNullOrWhiteSpace(message)) Warnings.Add(message);
            }

            public string FormatErrors()
            {
                return string.Join(Environment.NewLine, Errors);
            }

            public string FormatWarnings()
            {
                return string.Join(Environment.NewLine, Warnings);
            }
        }

        /// <summary>
        /// Parses a user-entered floating-point number strictly:
        /// accepts "2.5" or "2,5" (single decimal separator), rejects thousands separators
        /// (e.g. "1,234.5" or "1.234,5" or "1 000") and non-numeric strings.
        /// </summary>
        public static bool TryParseNumber(string raw, out double value)
        {
            value = 0.0;
            if (string.IsNullOrWhiteSpace(raw)) return false;
            string s = raw.Trim();
            if (!ValidDecimalRegex.IsMatch(s)) return false;
            string normalized = s.Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out value);
        }

        public static bool TryParseInt(string raw, out int value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(raw)) return false;
            string s = raw.Trim();
            if (!Regex.IsMatch(s, @"^[+-]?\d+$")) return false;
            return int.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// Locale-independent double parser for module code: accepts both "2.5" and "2,5"
        /// regardless of Windows regional settings (fixes 10x scaling on French Windows).
        /// </summary>
        public static double ParseDouble(string raw)
        {
            double val;
            if (TryParseNumber(raw, out val)) return val;
            throw new FormatException("Invalid number: '" + (raw ?? "").Trim() + "'");
        }

        public static decimal ParseDecimal(string raw)
        {
            return Convert.ToDecimal(ParseDouble(raw));
        }

        public static int ParseInt(string raw)
        {
            int val;
            if (TryParseInt(raw, out val)) return val;
            throw new FormatException("Invalid integer: '" + (raw ?? "").Trim() + "'");
        }

        public static long ParseLong(string raw)
        {
            return ParseInt(raw);
        }

        public static string FormatInvariant(double value)
        {
            return value.ToString("G", CultureInfo.InvariantCulture);
        }

        public static string FormatInvariant(decimal value)
        {
            return value.ToString("G", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Executes a CATIA generation action with unified error handling:
        /// hides the dialog while building, closes on success (returning to SPF2 toolbar),
        /// and on failure restores the dialog with all user inputs intact and reports the failing step.
        /// </summary>
        public static void RunModule(Form form, string stepName, Action action, Func<ValidationResult> validate = null, bool closeOnSuccess = true)
        {
            if (validate != null)
            {
                ValidationResult vr = validate();
                if (vr != null)
                {
                    if (vr.HasErrors)
                    {
                        MessageBox.Show(
                            form,
                            "Please fix the following input error(s) before generating:" + Environment.NewLine + Environment.NewLine + vr.FormatErrors(),
                            "Meowchanic — Input Validation",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }
                    if (vr.HasWarnings)
                    {
                        DialogResult dr = MessageBox.Show(
                            form,
                            "Warnings:" + Environment.NewLine + Environment.NewLine + vr.FormatWarnings() + Environment.NewLine + Environment.NewLine + "Continue anyway?",
                            "Meowchanic — Input Warning",
                            MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Warning);
                        if (dr != DialogResult.OK) return;
                    }
                }
            }

            if (form != null)
            {
                SaveFormInputs(form);
                form.Hide();
            }

            bool succeeded = false;
            try
            {
                action();
                succeeded = true;
            }
            catch (Exception ex)
            {
                string detail = ex.Message;
                MessageBox.Show(
                    "Operation failed during: " + stepName + Environment.NewLine + Environment.NewLine + detail,
                    "Meowchanic — Generation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (form != null)
                {
                    if (succeeded && closeOnSuccess)
                    {
                        form.Close();
                    }
                    else
                    {
                        form.Show();
                        form.BringToFront();
                    }
                }
            }
        }

        /// <summary>
        /// Builds a clean parameter-encoded document name, e.g. "SpurGear_m2_z20_a20",
        /// appending _2, _3, ... if the name is already present in existingNames.
        /// </summary>
        public static string BuildUniqueName(string baseName, ICollection<string> existingNames)
        {
            string clean = SanitizeName(baseName);
            if (existingNames == null || !ContainsIgnoreCase(existingNames, clean))
            {
                return clean;
            }
            int suffix = 2;
            while (ContainsIgnoreCase(existingNames, clean + "_" + suffix))
            {
                suffix++;
            }
            return clean + "_" + suffix;
        }

        public static string SanitizeName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "Part";
            string s = Regex.Replace(raw.Trim(), @"[\\/:*?""<>|\s]+", "_");
            return s.Trim('_');
        }

        private static bool ContainsIgnoreCase(ICollection<string> items, string target)
        {
            foreach (string item in items)
            {
                if (string.Equals(item, target, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        // ---------------------------------------------------------------------
        // Last-input persistence (restores user values when SPF1 reopens)
        // ---------------------------------------------------------------------

        private static string InputsPath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "meowchanic-catia");
                try { if (!Directory.Exists(dir)) Directory.CreateDirectory(dir); } catch { }
                return Path.Combine(dir, "last_inputs.tsv");
            }
        }

        public static void SaveFormInputs(Form form)
        {
            if (form == null) return;
            try
            {
                Dictionary<string, string> kv = LoadInputMap();
                CollectInputs(form, kv);
                List<string> lines = new List<string>(kv.Count);
                foreach (KeyValuePair<string, string> pair in kv)
                {
                    string safeVal = (pair.Value ?? "").Replace("\r", "").Replace("\n", "\\n").Replace("\t", " ");
                    lines.Add(pair.Key + "\t" + safeVal);
                }
                File.WriteAllLines(InputsPath, lines, Encoding.UTF8);
            }
            catch
            {
            }
        }

        public static void RestoreFormInputs(Form form)
        {
            if (form == null) return;
            try
            {
                Dictionary<string, string> kv = LoadInputMap();
                if (kv.Count == 0) return;
                ApplyInputs(form, kv);
            }
            catch
            {
            }
        }

        private static Dictionary<string, string> LoadInputMap()
        {
            Dictionary<string, string> kv = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                string path = InputsPath;
                if (!File.Exists(path)) return kv;
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    int tab = line.IndexOf('\t');
                    if (tab <= 0) continue;
                    string k = line.Substring(0, tab);
                    string v = line.Substring(tab + 1).Replace("\\n", "\n");
                    kv[k] = v;
                }
            }
            catch { }
            return kv;
        }

        private static void CollectInputs(Control parent, Dictionary<string, string> kv)
        {
            foreach (Control c in parent.Controls)
            {
                if (!string.IsNullOrEmpty(c.Name))
                {
                    TextBox tb = c as TextBox;
                    if (tb != null && !tb.ReadOnly)
                    {
                        kv["T:" + tb.Name] = tb.Text;
                    }
                    else
                    {
                        ComboBox cb = c as ComboBox;
                        if (cb != null && cb.Enabled && cb.Name != "ComboBoxCatiaLang")
                        {
                            kv["C:" + cb.Name] = cb.Text;
                        }
                        else
                        {
                            RadioButton rb = c as RadioButton;
                            if (rb != null && rb.Enabled)
                            {
                                kv["R:" + rb.Name] = rb.Checked ? "1" : "0";
                            }
                        }
                    }
                }
                if (c.HasChildren) CollectInputs(c, kv);
            }
        }

        private static void ApplyInputs(Control parent, Dictionary<string, string> kv)
        {
            foreach (Control c in parent.Controls)
            {
                if (!string.IsNullOrEmpty(c.Name))
                {
                    string v;
                    TextBox tb = c as TextBox;
                    if (tb != null && !tb.ReadOnly && kv.TryGetValue("T:" + tb.Name, out v))
                    {
                        tb.Text = v;
                    }
                    else
                    {
                        ComboBox cb = c as ComboBox;
                        if (cb != null && cb.Enabled && cb.Name != "ComboBoxCatiaLang" && kv.TryGetValue("C:" + cb.Name, out v))
                        {
                            if (cb.DropDownStyle == ComboBoxStyle.DropDownList)
                            {
                                int idx = cb.FindStringExact(v);
                                if (idx >= 0) cb.SelectedIndex = idx;
                            }
                            else
                            {
                                cb.Text = v;
                            }
                        }
                        else
                        {
                            RadioButton rb = c as RadioButton;
                            if (rb != null && rb.Enabled && kv.TryGetValue("R:" + rb.Name, out v))
                            {
                                if (v == "1") rb.Checked = true;
                            }
                        }
                    }
                }
                if (c.HasChildren) ApplyInputs(c, kv);
            }
        }
    }
}
