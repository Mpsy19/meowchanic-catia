using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SPCATIAV4
{
    /// <summary>
    /// Reusable catalog table wrapper for all 10 bearing families, Sprocket Type A,
    /// Compression Spring, and Mold Spring (Phase 6).
    /// - Search by designation or diameter (Ctrl+F / '/' to focus, Enter to generate).
    /// - Numeric sorting, frozen header &amp; designation column, units in headers.
    /// - Rows >= 28 px (30 px), 10 pt Segoe UI font, full-row selection + summary bar.
    /// - Preserves selected designation across resize and sort.
    /// - Special Mold Spring mode: luminance-derived TextOn(bg) for normal &amp; selected states,
    ///   accent border around selected row so load color stays visible, plus Load Class text column.
    /// </summary>
    internal static class MeowCatalogTable
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static Color TextOn(Color bg)
        {
            Func<int, double> lin = v =>
            {
                double s = v / 255.0;
                return s <= 0.04045 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
            };
            double l = 0.2126 * lin(bg.R) + 0.7152 * lin(bg.G) + 0.0722 * lin(bg.B);
            return l > 0.179 ? Color.Black : Color.White;
        }

        public static string MoldSpringLoadClassName(string code)
        {
            switch ((code ?? "").Trim().ToUpperInvariant())
            {
                case "VL": return "Very Light (Green)";
                case "V":  return "Light (Dark Green)";
                case "B":  return "Medium (Blue)";
                case "R":  return "Heavy (Red)";
                case "G":  return "Extra Heavy (Yellow)";
                case "A":  return "Ultra Heavy (Gray)";
                default:   return "";
            }
        }

        public static Color MoldSpringLoadColor(string code)
        {
            switch ((code ?? "").Trim().ToUpperInvariant())
            {
                case "VL": return Color.LawnGreen;
                case "V":  return Color.ForestGreen;
                case "B":  return Color.Blue;
                case "R":  return Color.Red;
                case "G":  return Color.Yellow;
                case "A":  return Color.Gray;
                default:   return MeowTheme.BgSurface;
            }
        }

        public static void ApplyRowColorsToMoldGrid(DataGridView dgv)
        {
            if (dgv == null) return;
            dgv.Tag = "MeowCatalogMoldSpring";
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                string first = Convert.ToString(row.Cells[0].Value ?? "").Trim();
                string code = first.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length > 0
                    ? first.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)[0]
                    : "";
                Color bg = MoldSpringLoadColor(code);
                Color fg = TextOn(bg);
                row.DefaultCellStyle.BackColor = bg;
                row.DefaultCellStyle.ForeColor = fg;
                // Keep load color visible when selected; focus border marks selection.
                row.DefaultCellStyle.SelectionBackColor = bg;
                row.DefaultCellStyle.SelectionForeColor = fg;
            }
        }

        public static void EnsureMoldLoadClassColumn(DataGridView dgv)
        {
            if (dgv == null) return;
            if (!dgv.Columns.Contains("MeowLoadClass"))
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.Name = "MeowLoadClass";
                col.HeaderText = "Load Class";
                col.ReadOnly = true;
                col.MinimumWidth = 140;
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                dgv.Columns.Add(col);
            }
            int idx = dgv.Columns["MeowLoadClass"].Index;
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;
                string first = Convert.ToString(row.Cells[0].Value ?? "").Trim();
                string code = first.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length > 0
                    ? first.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)[0]
                    : "";
                row.Cells[idx].Value = MoldSpringLoadClassName(code);
            }
        }

        private static string EnsureUnit(string header)
        {
            string h = (header ?? "").Trim();
            if (h.Length == 0 || h.Contains("(") || h.Contains(")")) return h;
            string hl = h.ToLowerInvariant();
            if (hl == "type" || hl == "designation" || hl == "part number" || hl == "load class" || hl == "name" || hl == "code" || hl == "z" || hl == "teeth" || hl == "no") return h;
            if (hl.Contains("angle")) return h + " (deg)";
            if (hl.Contains("spring rate") || hl.Contains("rate") || hl.Contains("stiffness")) return h + " (N/mm)";
            if (hl.Contains("load") || hl.Contains("force")) return h + " (N)";
            if (hl.Contains("diameter") || hl.Contains("width") || hl.Contains("fillet") || hl.Contains("height") ||
                hl.Contains("length") || hl.Contains("pitch") || hl.Contains("radius") || hl.Contains("thick") ||
                hl == "d" || hl == "d1" || hl == "d2" || hl == "dh" || hl == "dd" || hl == "l0" || hl == "b" || hl == "h" || hl == "t" || hl == "c")
            {
                return h + " (mm)";
            }
            return h;
        }

        /// <summary>
        /// Ensures row heights, units, and Mold Spring colors/load-class are applied after lazy loading.
        /// </summary>
        public static void ApplyLoadedRowsFormatting(DataGridView dgv, bool isMoldSpring)
        {
            if (dgv == null) return;
            if (isMoldSpring)
            {
                EnsureMoldLoadClassColumn(dgv);
                ApplyRowColorsToMoldGrid(dgv);
            }
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow && row.Height != 30) row.Height = 30;
            }
            Action refresh = dgv.Tag as Action;
            if (refresh != null) refresh();
        }

        /// <summary>
        /// Wraps an existing DataGridView inside a reusable searchable/sortable catalog panel
        /// with selection summary bar and Enter-to-generate keyboard support.
        /// Returns the wrapper Panel to be placed inside the tab's layout.
        /// </summary>
        public static Panel CreateCatalogPanel(DataGridView dgv, Button generateButton, bool isMoldSpring)
        {
            if (dgv == null) return null;
            if (isMoldSpring)
            {
                dgv.Tag = "MeowCatalogMoldSpring";
                EnsureMoldLoadClassColumn(dgv);
                ApplyRowColorsToMoldGrid(dgv);
            }

            // Configure grid typography, row height, selection, and frozen designation column
            Font hdrFont = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
            Font cellFont = new Font("Segoe UI", 10.0f, FontStyle.Regular, GraphicsUnit.Point);

            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = MeowTheme.BgBase;
            dgv.GridColor = MeowTheme.BorderSubtle;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = isMoldSpring ? DataGridViewCellBorderStyle.Single : DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;
            dgv.RowTemplate.Height = 30;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgv.ColumnHeadersDefaultCellStyle.Font = hdrFont;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = MeowTheme.BgInput;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = MeowTheme.Accent;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = MeowTheme.BgInput;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = MeowTheme.Accent;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;

            if (!isMoldSpring)
            {
                dgv.DefaultCellStyle.Font = cellFont;
                dgv.DefaultCellStyle.BackColor = MeowTheme.BgSurface;
                dgv.DefaultCellStyle.ForeColor = MeowTheme.TextPrimary;
                dgv.DefaultCellStyle.SelectionBackColor = MeowTheme.Primary;
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                dgv.AlternatingRowsDefaultCellStyle.Font = cellFont;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = MeowTheme.BgRowAlt;
                dgv.AlternatingRowsDefaultCellStyle.ForeColor = MeowTheme.TextPrimary;
                dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = MeowTheme.Primary;
                dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
            }
            else
            {
                dgv.DefaultCellStyle.Font = cellFont;
                dgv.AlternatingRowsDefaultCellStyle.Font = cellFont;
            }

            // Units in headers, sortable mode, minimum widths, and frozen designation column
            for (int c = 0; c < dgv.Columns.Count; c++)
            {
                DataGridViewColumn col = dgv.Columns[c];
                col.HeaderText = EnsureUnit(col.HeaderText);
                col.SortMode = DataGridViewColumnSortMode.Automatic;
                col.MinimumWidth = (c == 0) ? 115 : 80;
                col.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            }
            if (dgv.Columns.Count > 0)
            {
                dgv.Columns[0].Frozen = true;
            }
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow) row.Height = 30;
            }

            // Numeric-aware sorting
            dgv.SortCompare += delegate(object s, DataGridViewSortCompareEventArgs e)
            {
                string sa = Convert.ToString(e.CellValue1 ?? "").Trim();
                string sb = Convert.ToString(e.CellValue2 ?? "").Trim();
                double da, db;
                if (MeowFoundations.TryParseNumber(sa, out da) && MeowFoundations.TryParseNumber(sb, out db))
                {
                    e.SortResult = da.CompareTo(db);
                }
                else
                {
                    e.SortResult = string.Compare(sa, sb, StringComparison.OrdinalIgnoreCase);
                }
                e.Handled = true;
            };

            // Mold Spring: draw crisp accent border around selected row so load color stays visible
            if (isMoldSpring)
            {
                dgv.RowPostPaint += delegate(object s, DataGridViewRowPostPaintEventArgs e)
                {
                    DataGridView g = (DataGridView)s;
                    if (e.RowIndex < 0 || e.RowIndex >= g.Rows.Count) return;
                    if (!g.Rows[e.RowIndex].Selected && (g.CurrentRow == null || g.CurrentRow.Index != e.RowIndex)) return;
                    Rectangle r = new Rectangle(e.RowBounds.Left + 1, e.RowBounds.Top + 1, e.RowBounds.Width - 3, e.RowBounds.Height - 3);
                    using (Pen pen = new Pen(MeowTheme.Accent, 2.5f))
                    {
                        e.Graphics.DrawRectangle(pen, r);
                    }
                };
            }

            // Build outer wrapper panel
            Panel wrapper = new Panel();
            wrapper.Name = "CatalogPanel_" + dgv.Name;
            wrapper.Dock = DockStyle.Fill;
            wrapper.BackColor = MeowTheme.BgSurface;
            wrapper.Padding = new Padding(0);

            // Search bar strip
            Panel searchBar = new Panel();
            searchBar.Dock = DockStyle.Top;
            searchBar.Height = 36;
            searchBar.BackColor = MeowTheme.BgSurface;
            searchBar.Padding = new Padding(0, 4, 0, 4);

            TextBox txtSearch = new TextBox();
            txtSearch.Name = "Search_" + dgv.Name;
            txtSearch.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.BackColor = MeowTheme.BgInput;
            txtSearch.ForeColor = MeowTheme.TextPrimary;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Fill;
            txtSearch.HandleCreated += delegate
            {
                try { SendMessage(txtSearch.Handle, EM_SETCUEBANNER, (IntPtr)1, "Search designation or diameter...  (Ctrl+F)"); } catch { }
            };

            Label lblCount = new Label();
            lblCount.AutoSize = false;
            lblCount.Width = 110;
            lblCount.Dock = DockStyle.Right;
            lblCount.TextAlign = ContentAlignment.MiddleRight;
            lblCount.Font = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
            lblCount.ForeColor = MeowTheme.TextMuted;
            lblCount.BackColor = Color.Transparent;

            Button btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Width = 56;
            btnClear.Dock = DockStyle.Right;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 1;
            btnClear.FlatAppearance.BorderColor = MeowTheme.Border;
            btnClear.BackColor = MeowTheme.BgButton;
            btnClear.ForeColor = MeowTheme.TextPrimary;
            btnClear.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point);
            btnClear.Cursor = Cursors.Hand;
            btnClear.Click += delegate { txtSearch.Text = ""; txtSearch.Focus(); };

            searchBar.Controls.Add(txtSearch);
            searchBar.Controls.Add(btnClear);
            searchBar.Controls.Add(lblCount);

            // Bottom selection summary bar
            Label lblSummary = new Label();
            lblSummary.Name = "Summary_" + dgv.Name;
            lblSummary.Dock = DockStyle.Bottom;
            lblSummary.Height = 28;
            lblSummary.Padding = new Padding(8, 0, 8, 0);
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            lblSummary.Font = new Font("Segoe UI", 9.0f, FontStyle.Bold, GraphicsUnit.Point);
            lblSummary.ForeColor = MeowTheme.Accent;
            lblSummary.BackColor = MeowTheme.BgHeader;
            lblSummary.AutoEllipsis = true;
            lblSummary.Text = "Select a row to view dimensions";

            string selectedKey = null;
            bool restoringSelection = false;

            Action updateSummary = delegate
            {
                if (dgv.CurrentRow == null || dgv.CurrentRow.Index < 0 || dgv.CurrentRow.IsNewRow || !dgv.CurrentRow.Visible)
                {
                    lblSummary.Text = "No item selected";
                    return;
                }
                DataGridViewRow row = dgv.CurrentRow;
                List<string> parts = new List<string>();
                int limit = Math.Min(dgv.Columns.Count, 5);
                for (int c = 0; c < limit; c++)
                {
                    string v = Convert.ToString(row.Cells[c].Value ?? "").Trim();
                    if (v.Length == 0) continue;
                    string hdr = (dgv.Columns[c].HeaderText ?? "").Trim();
                    parts.Add(c == 0 ? v : (hdr + ": " + v));
                }
                if (isMoldSpring && dgv.Columns.Contains("MeowLoadClass"))
                {
                    string lc = Convert.ToString(row.Cells["MeowLoadClass"].Value ?? "").Trim();
                    if (lc.Length > 0) parts.Add(lc);
                }
                lblSummary.Text = "Selected: " + string.Join("  |  ", parts);
                if (!restoringSelection)
                {
                    selectedKey = Convert.ToString(row.Cells[0].Value ?? "").Trim();
                }
            };

            Action restoreByKey = delegate
            {
                if (string.IsNullOrEmpty(selectedKey)) return;
                restoringSelection = true;
                try
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow || !row.Visible) continue;
                        if (string.Equals(Convert.ToString(row.Cells[0].Value ?? "").Trim(), selectedKey, StringComparison.OrdinalIgnoreCase))
                        {
                            dgv.ClearSelection();
                            row.Selected = true;
                            if (dgv.Columns.Count > 0) dgv.CurrentCell = row.Cells[0];
                            try { if (row.Index >= 0 && row.Displayed == false) dgv.FirstDisplayedScrollingRowIndex = row.Index; } catch { }
                            break;
                        }
                    }
                }
                finally
                {
                    restoringSelection = false;
                }
                updateSummary();
            };

            Action updateCount = delegate
            {
                int total = 0, vis = 0;
                foreach (DataGridViewRow r in dgv.Rows)
                {
                    if (r.IsNewRow) continue;
                    total++;
                    if (r.Visible) vis++;
                }
                lblCount.Text = vis + " / " + total + " rows";
            };

            Action applyFilter = delegate
            {
                string q = (txtSearch.Text ?? "").Trim();
                CurrencyManager cm = null;
                try { cm = dgv.BindingContext != null ? (CurrencyManager)dgv.BindingContext[dgv.DataSource] : null; } catch { }
                if (cm != null) { try { cm.SuspendBinding(); } catch { } }
                dgv.SuspendLayout();
                DataGridViewRow firstVisible = null;
                bool currentVisible = false;
                try
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        bool match = q.Length == 0;
                        if (!match)
                        {
                            int checkCols = Math.Min(row.Cells.Count, isMoldSpring ? row.Cells.Count : 4);
                            for (int c = 0; c < checkCols; c++)
                            {
                                string cellText = Convert.ToString(row.Cells[c].Value ?? "");
                                if (cellText.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) { match = true; break; }
                            }
                        }
                        row.Visible = match;
                        if (match && firstVisible == null) firstVisible = row;
                        if (match && !string.IsNullOrEmpty(selectedKey) &&
                            string.Equals(Convert.ToString(row.Cells[0].Value ?? "").Trim(), selectedKey, StringComparison.OrdinalIgnoreCase))
                        {
                            currentVisible = true;
                        }
                    }
                }
                finally
                {
                    dgv.ResumeLayout();
                    if (cm != null) { try { cm.ResumeBinding(); } catch { } }
                }
                if (currentVisible)
                {
                    restoreByKey();
                }
                else if (firstVisible != null)
                {
                    dgv.ClearSelection();
                    firstVisible.Selected = true;
                    if (dgv.Columns.Count > 0) dgv.CurrentCell = firstVisible.Cells[0];
                    updateSummary();
                }
                else
                {
                    dgv.ClearSelection();
                    lblSummary.Text = "No matching items";
                }
                updateCount();
            };

            txtSearch.TextChanged += delegate { applyFilter(); };
            txtSearch.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Down)
                {
                    dgv.Focus();
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    if (dgv.CurrentRow != null && dgv.CurrentRow.Visible && generateButton != null && generateButton.Enabled)
                    {
                        generateButton.PerformClick();
                    }
                    else
                    {
                        dgv.Focus();
                    }
                }
            };

            dgv.SelectionChanged += delegate { updateSummary(); };
            dgv.Sorted += delegate { if (isMoldSpring) ApplyRowColorsToMoldGrid(dgv); restoreByKey(); };
            dgv.Resize += delegate { restoreByKey(); };
            dgv.DataBindingComplete += delegate
            {
                if (isMoldSpring) { EnsureMoldLoadClassColumn(dgv); ApplyRowColorsToMoldGrid(dgv); }
                foreach (DataGridViewRow row in dgv.Rows) { if (!row.IsNewRow) row.Height = 30; }
                updateCount();
                updateSummary();
            };
            dgv.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    if (dgv.CurrentRow != null && dgv.CurrentRow.Visible && generateButton != null && generateButton.Enabled)
                    {
                        generateButton.PerformClick();
                    }
                }
                else if ((e.Control && e.KeyCode == Keys.F) || e.KeyCode == Keys.OemQuestion)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    txtSearch.Focus();
                    txtSearch.SelectAll();
                }
            };
            dgv.CellDoubleClick += delegate(object s, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0 && generateButton != null && generateButton.Enabled)
                {
                    generateButton.PerformClick();
                }
            };

            // Reparent DataGridView into wrapper
            dgv.Dock = DockStyle.Fill;
            wrapper.Controls.Add(dgv);
            wrapper.Controls.Add(searchBar);
            wrapper.Controls.Add(lblSummary);

            Action onRowsLoaded = delegate
            {
                updateCount();
                updateSummary();
            };
            // Store refresh hook safely without clobbering the Mold Spring marker Tag
            if (!isMoldSpring)
            {
                dgv.Tag = onRowsLoaded;
            }
            dgv.RowsAdded += delegate
            {
                if (dgv.Visible) { updateCount(); }
            };
            wrapper.VisibleChanged += delegate
            {
                if (wrapper.Visible) { updateCount(); updateSummary(); }
            };

            updateCount();
            updateSummary();
            return wrapper;
        }
    }
}
