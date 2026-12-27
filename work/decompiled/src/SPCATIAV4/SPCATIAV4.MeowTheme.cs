using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SPCATIAV4
{
    /// <summary>
    /// In-place dark CAD theme &amp; visual quality helper for Meowchanic (meowchanic-catia).
    /// - Crisp ClearType Segoe UI typography (English UI preserved).
    /// - High-quality anti-aliased owner drawing + double buffering to eliminate flicker/seams.
    /// - Clean diagram cards with rounded subtle borders on white background for readability.
    /// - Compact SPF1 header bar showing live CATIA arch/release/language badge + CATIA object language selector.
    /// </summary>
    internal static class MeowTheme
    {
        public static readonly Color BgBase = Color.FromArgb(19, 22, 30);         // #13161E
        public static readonly Color BgHeader = Color.FromArgb(15, 18, 25);       // #0F1219
        public static readonly Color BgSurface = Color.FromArgb(27, 32, 44);      // #1B202C
        public static readonly Color BgInput = Color.FromArgb(35, 42, 57);        // #232A39
        public static readonly Color BgRowAlt = Color.FromArgb(31, 37, 51);       // #1F2533
        public static readonly Color BgButton = Color.FromArgb(40, 48, 66);       // #283042
        public static readonly Color BgButtonHover = Color.FromArgb(52, 62, 84);  // #343E54
        public static readonly Color BgButtonDown = Color.FromArgb(29, 35, 49);   // #1D2331
        public static readonly Color Border = Color.FromArgb(54, 65, 86);         // #364156
        public static readonly Color BorderSubtle = Color.FromArgb(42, 51, 69);   // #2A3345
        public static readonly Color Accent = Color.FromArgb(56, 189, 248);       // #38BDF8
        public static readonly Color AccentHover = Color.FromArgb(125, 211, 252); // #7DD3FC
        public static readonly Color AccentSoft = Color.FromArgb(24, 56, 189, 248);
        public static readonly Color Primary = Color.FromArgb(2, 132, 199);       // #0284C7
        public static readonly Color PrimaryHover = Color.FromArgb(14, 165, 233); // #0EA5E9
        public static readonly Color PrimaryDown = Color.FromArgb(3, 105, 161);   // #0369A1
        public static readonly Color TextPrimary = Color.FromArgb(236, 241, 247); // #ECF1F7
        public static readonly Color TextMuted = Color.FromArgb(152, 166, 186);   // #98A6BA

        private static readonly HashSet<int> StyledHandles = new HashSet<int>();
        private static readonly List<NativeWindow> Subclasses = new List<NativeWindow>();
        private static readonly PropertyInfo DoubleBufferedProp =
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        private static Image _cachedBadgeLogo;

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private static void EnableDoubleBuffer(Control c)
        {
            if (c == null || DoubleBufferedProp == null) return;
            try { DoubleBufferedProp.SetValue(c, true, null); } catch { }
        }

        private static Font UpgradeFont(Font original, float? overrideSize = null, FontStyle? overrideStyle = null)
        {
            try
            {
                float size = overrideSize.HasValue ? overrideSize.Value : (original != null ? original.Size : 8.5f);
                // Keep UI scale faithful so existing designer positions never clip.
                if (original != null && !overrideSize.HasValue && size > 8.5f && size <= 9.0f) size = 8.5f;
                FontStyle style = overrideStyle.HasValue ? overrideStyle.Value : (original != null ? original.Style : FontStyle.Regular);
                return new Font("Segoe UI", size, style, GraphicsUnit.Point);
            }
            catch
            {
                return original;
            }
        }

        private static Image GetHeaderLogo()
        {
            if (_cachedBadgeLogo != null) return _cachedBadgeLogo;
            try
            {
                string icoPath = Path.Combine(CatiaCompat.GetAppRootDir(), "assets", "meowchanic_logo_512.png");
                if (File.Exists(icoPath))
                {
                    using (Image raw = Image.FromFile(icoPath))
                    {
                        Bitmap bmp = new Bitmap(24, 24);
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.SmoothingMode = SmoothingMode.HighQuality;
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            g.DrawImage(raw, 0, 0, 24, 24);
                        }
                        _cachedBadgeLogo = bmp;
                        return _cachedBadgeLogo;
                    }
                }
            }
            catch { }
            return null;
        }

        public static void Apply(Form form, bool isSplash = false)
        {
            if (form == null) return;
            form.SuspendLayout();
            try
            {
                form.BackColor = BgBase;
                form.ForeColor = TextPrimary;
                form.Font = UpgradeFont(form.Font, 8.25f);
                EnableDoubleBuffer(form);

                if (isSplash)
                {
                    form.Paint += Splash_Paint;
                }

                form.HandleCreated += delegate
                {
                    TryEnableDarkTitleBar(form.Handle);
                };
                if (form.IsHandleCreated)
                {
                    TryEnableDarkTitleBar(form.Handle);
                }

                ApplyRecursive(form, isSplash, BgBase);

                if (string.Equals(form.Name, "SPF1", StringComparison.OrdinalIgnoreCase))
                {
                    SetupSpf1Chrome(form);
                }
            }
            finally
            {
                form.ResumeLayout(true);
            }
        }

        private static void SetupSpf1Chrome(Form form)
        {
            // Subtle dark header strip behind logo / badge / language dropdown
            Panel header = form.Controls["MeowHeaderBar"] as Panel;
            if (header == null)
            {
                header = new Panel();
                header.Name = "MeowHeaderBar";
                header.BackColor = BgHeader;
                header.Location = new Point(0, 0);
                header.Size = new Size(form.ClientSize.Width, 38);
                header.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                EnableDoubleBuffer(header);
                header.Paint += delegate(object s, PaintEventArgs e)
                {
                    Panel p = (Panel)s;
                    using (Pen line = new Pen(BorderSubtle, 1f))
                    {
                        e.Graphics.DrawLine(line, 0, p.Height - 1, p.Width, p.Height - 1);
                    }
                };
                form.Controls.Add(header);
                header.SendToBack();

                // Left brand mark
                Image logo = GetHeaderLogo();
                int textX = 12;
                if (logo != null)
                {
                    PictureBox pbLogo = new PictureBox();
                    pbLogo.Name = "MeowHeaderLogo";
                    pbLogo.Image = logo;
                    pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
                    pbLogo.BackColor = Color.Transparent;
                    pbLogo.Location = new Point(12, 7);
                    pbLogo.Size = new Size(22, 22);
                    header.Controls.Add(pbLogo);
                    textX = 40;
                }

                Label lblBrand = new Label();
                lblBrand.Name = "MeowHeaderBrand";
                lblBrand.Text = "Meowchanic";
                lblBrand.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
                lblBrand.ForeColor = TextPrimary;
                lblBrand.BackColor = Color.Transparent;
                lblBrand.AutoSize = true;
                lblBrand.Location = new Point(textX, 9);
                header.Controls.Add(lblBrand);

                Label lblVer = new Label();
                lblVer.Name = "MeowHeaderVer";
                lblVer.Text = "v1.0.0";
                lblVer.Font = new Font("Segoe UI", 7.75f, FontStyle.Bold, GraphicsUnit.Point);
                lblVer.ForeColor = Accent;
                lblVer.BackColor = Color.FromArgb(24, 52, 74);
                lblVer.Padding = new Padding(5, 2, 5, 2);
                lblVer.AutoSize = true;
                lblVer.Location = new Point(textX + lblBrand.PreferredSize.Width + 10, 11);
                header.Controls.Add(lblVer);

                // Live CATIA environment badge (release + x86/x64 + detected language)
                Label lblEnv = new Label();
                lblEnv.Name = "MeowEnvBadge";
                lblEnv.Text = CatiaCompat.GetEnvironmentBadge();
                lblEnv.Font = new Font("Segoe UI", 8.0f, FontStyle.Regular, GraphicsUnit.Point);
                lblEnv.ForeColor = TextMuted;
                lblEnv.BackColor = BgSurface;
                lblEnv.Padding = new Padding(7, 3, 7, 3);
                lblEnv.AutoSize = true;
                lblEnv.Location = new Point(226, 9);
                lblEnv.Paint += delegate(object s, PaintEventArgs e)
                {
                    Label l = (Label)s;
                    using (Pen pen = new Pen(BorderSubtle, 1f))
                    {
                        e.Graphics.DrawRectangle(pen, 0, 0, l.Width - 1, l.Height - 1);
                    }
                };
                header.Controls.Add(lblEnv);

                // English-only CATIA object language selector
                Label lblLang = new Label();
                lblLang.Name = "MeowCatiaLangLabel";
                lblLang.Text = "CATIA Lang:";
                lblLang.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point);
                lblLang.ForeColor = TextMuted;
                lblLang.BackColor = Color.Transparent;
                lblLang.AutoSize = true;
                lblLang.Location = new Point(410, 11);
                header.Controls.Add(lblLang);

                ComboBox cmbLang = new ComboBox();
                cmbLang.Name = "MeowCatiaLangCombo";
                cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbLang.FlatStyle = FlatStyle.Flat;
                cmbLang.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point);
                cmbLang.BackColor = BgInput;
                cmbLang.ForeColor = TextPrimary;
                cmbLang.Items.AddRange(new object[] { "Auto", "English", "French" });
                cmbLang.SelectedItem = CatiaCompat.LanguageMode;
                if (cmbLang.SelectedIndex < 0) cmbLang.SelectedIndex = 0;
                cmbLang.Location = new Point(480, 7);
                cmbLang.Size = new Size(88, 23);
                StyleComboBox(cmbLang);
                cmbLang.SelectedIndexChanged += delegate
                {
                    string sel = cmbLang.SelectedItem as string;
                    if (!string.IsNullOrEmpty(sel))
                    {
                        CatiaCompat.SaveLanguageMode(sel);
                        lblEnv.Text = CatiaCompat.GetEnvironmentBadge();
                    }
                };
                header.Controls.Add(cmbLang);

                // Keep version, env badge, and language controls synced when SPF1 opens or gets shown
                Action refreshHeader = delegate
                {
                    lblVer.Left = lblBrand.Right + 10;
                    lblEnv.Text = CatiaCompat.GetEnvironmentBadge();
                    lblEnv.Left = Math.Max(lblVer.Right + 18, 224);
                    // Dynamically place Lang controls after env badge with zero overlap
                    lblLang.Left = Math.Max(390, lblEnv.Right + 18);
                    cmbLang.Left = lblLang.Right + 6;
                };

                form.Load += delegate { refreshHeader(); };
                form.Activated += delegate { refreshHeader(); };
                form.Resize += delegate { refreshHeader(); };
                form.VisibleChanged += delegate { if (form.Visible) refreshHeader(); };
                if (form.IsHandleCreated) refreshHeader();
            }

            // Keep SPF1 footer credit and LinkedIn link cleanly centered (skipped once MeowLayout owns MeowShell).
            Action layoutFooter = delegate
            {
                if (form.Controls["MeowShell"] != null) return;
                Control madeBy = form.Controls["LabelMadeby"];
                Control link = form.Controls["LinkLabel1"];
                if (madeBy != null && link != null)
                {
                    madeBy.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point);
                    link.Font = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point);
                    int gap = 10;
                    int totalW = madeBy.PreferredSize.Width + gap + link.PreferredSize.Width;
                    int startX = Math.Max(8, (form.ClientSize.Width - totalW) / 2);
                    int y = form.ClientSize.Height - 23;
                    madeBy.Location = new Point(startX, y);
                    link.Location = new Point(startX + madeBy.PreferredSize.Width + gap, y);
                    madeBy.BringToFront();
                    link.BringToFront();
                }
            };
            form.Load += delegate { layoutFooter(); };
            form.Resize += delegate { layoutFooter(); };
            if (form.IsHandleCreated) layoutFooter();
        }

        private static void Splash_Paint(object sender, PaintEventArgs e)
        {
            Form f = sender as Form;
            if (f == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(Accent, 2f))
            {
                e.Graphics.DrawRectangle(pen, 1, 1, f.ClientSize.Width - 2, f.ClientSize.Height - 2);
            }
        }

        private static void TryEnableDarkTitleBar(IntPtr hwnd)
        {
            try
            {
                int useDark = 1;
                if (DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDark, sizeof(int)) != 0)
                {
                    DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref useDark, sizeof(int));
                }
            }
            catch
            {
                // Non-fatal on older Windows builds.
            }
        }

        private static void ApplyRecursive(Control parent, bool isSplash, Color currentBg)
        {
            foreach (Control c in parent.Controls)
            {
                if (string.Equals(c.Name, "MeowHeaderBar", StringComparison.Ordinal)) continue;
                Color childBg = currentBg;

                TabControl tc = c as TabControl;
                if (tc != null)
                {
                    tc.Font = UpgradeFont(tc.Font, 8.5f);
                    EnableDoubleBuffer(tc);
                    StyleTabControl(tc);
                    childBg = BgSurface;
                    ApplyRecursive(c, isSplash, childBg);
                    continue;
                }

                TabPage tp = c as TabPage;
                if (tp != null)
                {
                    tp.UseVisualStyleBackColor = false;
                    tp.BackColor = BgSurface;
                    tp.ForeColor = TextPrimary;
                    tp.Font = UpgradeFont(tp.Font, 8.25f);
                    EnableDoubleBuffer(tp);
                    childBg = BgSurface;
                    ApplyRecursive(c, isSplash, childBg);
                    continue;
                }

                GroupBox gb = c as GroupBox;
                if (gb != null)
                {
                    gb.Font = UpgradeFont(gb.Font, 8.25f, FontStyle.Bold);
                    EnableDoubleBuffer(gb);
                    StyleGroupBox(gb, currentBg);
                    childBg = currentBg;
                    ApplyRecursive(c, isSplash, childBg);
                    continue;
                }

                Button btn = c as Button;
                if (btn != null)
                {
                    btn.Font = UpgradeFont(btn.Font, 8.5f, IsPrimaryActionButton(btn) ? FontStyle.Bold : FontStyle.Regular);
                    StyleButton(btn);
                    continue;
                }

                LinkLabel ll = c as LinkLabel;
                if (ll != null)
                {
                    ll.Font = UpgradeFont(ll.Font, 8.25f);
                    ll.BackColor = Color.Transparent;
                    ll.LinkColor = Accent;
                    ll.ActiveLinkColor = AccentHover;
                    ll.VisitedLinkColor = Accent;
                    ll.ForeColor = Accent;
                    ll.LinkBehavior = LinkBehavior.HoverUnderline;
                    continue;
                }

                Label lbl = c as Label;
                if (lbl != null)
                {
                    lbl.BackColor = Color.Transparent;
                    if (string.Equals(lbl.Name, "LabelMadeby", StringComparison.OrdinalIgnoreCase))
                    {
                        lbl.Font = UpgradeFont(lbl.Font, 8.25f);
                        lbl.ForeColor = TextMuted;
                    }
                    else if (isSplash)
                    {
                        lbl.Font = UpgradeFont(lbl.Font, 9.5f, FontStyle.Bold);
                        lbl.ForeColor = TextPrimary;
                    }
                    else
                    {
                        lbl.Font = UpgradeFont(lbl.Font, 8.25f);
                        lbl.ForeColor = TextPrimary;
                    }
                    continue;
                }

                TextBox tb = c as TextBox;
                if (tb != null)
                {
                    tb.Font = UpgradeFont(tb.Font, 8.5f);
                    tb.BackColor = tb.ReadOnly ? Color.FromArgb(24, 29, 40) : BgInput;
                    tb.ForeColor = tb.ReadOnly ? TextMuted : TextPrimary;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                    continue;
                }

                ComboBox cb = c as ComboBox;
                if (cb != null)
                {
                    cb.Font = UpgradeFont(cb.Font, 8.5f);
                    StyleComboBox(cb);
                    continue;
                }

                NumericUpDown nud = c as NumericUpDown;
                if (nud != null)
                {
                    nud.Font = UpgradeFont(nud.Font, 8.5f);
                    nud.BackColor = BgInput;
                    nud.ForeColor = TextPrimary;
                    nud.BorderStyle = BorderStyle.FixedSingle;
                    continue;
                }

                ListBox lb = c as ListBox;
                if (lb != null)
                {
                    lb.Font = UpgradeFont(lb.Font, 8.5f);
                    lb.BackColor = BgInput;
                    lb.ForeColor = TextPrimary;
                    lb.BorderStyle = BorderStyle.FixedSingle;
                    continue;
                }

                RadioButton rb = c as RadioButton;
                if (rb != null)
                {
                    rb.Font = UpgradeFont(rb.Font, 8.5f);
                    rb.BackColor = Color.Transparent;
                    rb.ForeColor = TextPrimary;
                    rb.UseVisualStyleBackColor = false;
                    continue;
                }

                CheckBox chk = c as CheckBox;
                if (chk != null)
                {
                    chk.Font = UpgradeFont(chk.Font, 8.25f);
                    chk.BackColor = Color.Transparent;
                    chk.ForeColor = TextPrimary;
                    chk.UseVisualStyleBackColor = false;
                    continue;
                }

                DataGridView dgv = c as DataGridView;
                if (dgv != null)
                {
                    EnableDoubleBuffer(dgv);
                    StyleDataGridView(dgv);
                    continue;
                }

                PictureBox pb = c as PictureBox;
                if (pb != null)
                {
                    StylePictureBox(pb, isSplash);
                    continue;
                }

                Panel pnl = c as Panel;
                if (pnl != null)
                {
                    pnl.BackColor = BgSurface;
                    pnl.ForeColor = TextPrimary;
                    EnableDoubleBuffer(pnl);
                    childBg = BgSurface;
                    ApplyRecursive(c, isSplash, childBg);
                    continue;
                }

                if (c.HasChildren)
                {
                    ApplyRecursive(c, isSplash, childBg);
                }
            }
        }

        private static void StylePictureBox(PictureBox pb, bool isSplash)
        {
            if (isSplash)
            {
                pb.BackColor = Color.Transparent;
                pb.BorderStyle = BorderStyle.None;
                return;
            }
            // Render technical reference diagrams on crisp white cards with subtle slate border.
            pb.BackColor = Color.White;
            pb.BorderStyle = BorderStyle.None;
            int id = pb.GetHashCode();
            if (!StyledHandles.Add(id)) return;
            pb.Paint += delegate(object sender, PaintEventArgs e)
            {
                PictureBox box = (PictureBox)sender;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Border, 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
                }
            };
        }

        private static void StyleComboBox(ComboBox cb)
        {
            cb.BackColor = BgInput;
            cb.ForeColor = TextPrimary;
            cb.FlatStyle = FlatStyle.Flat;
            if (cb.DropDownStyle == ComboBoxStyle.DropDownList)
            {
                cb.DrawMode = DrawMode.OwnerDrawFixed;
                int id = cb.GetHashCode();
                if (!StyledHandles.Add(id)) return;
                cb.DrawItem += delegate(object sender, DrawItemEventArgs e)
                {
                    ComboBox box = (ComboBox)sender;
                    Graphics g = e.Graphics;
                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                    bool sel = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                    Color bg = sel ? PrimaryDown : BgInput;
                    using (SolidBrush br = new SolidBrush(bg))
                    {
                        g.FillRectangle(br, e.Bounds);
                    }
                    if (e.Index >= 0 && e.Index < box.Items.Count)
                    {
                        string text = box.GetItemText(box.Items[e.Index]);
                        using (SolidBrush fg = new SolidBrush(sel ? Color.White : TextPrimary))
                        using (StringFormat sf = new StringFormat(StringFormatFlags.NoWrap))
                        {
                            sf.LineAlignment = StringAlignment.Center;
                            RectangleF rect = new RectangleF(e.Bounds.X + 6, e.Bounds.Y, Math.Max(1, e.Bounds.Width - 8), e.Bounds.Height);
                            g.DrawString(text, box.Font, fg, rect, sf);
                        }
                    }
                };
            }
        }

        private static bool IsPrimaryActionButton(Button btn)
        {
            string t = (btn.Text ?? "").Trim().ToLowerInvariant();
            return t == "ok"
                || t == "create"
                || t == "craete"
                || t == "create chain"
                || t == "activate"
                || t == "verify"
                || t == "apply"
                || t == "run"
                || t == "start"
                || t == "create sketch";
        }

        private static void StyleButton(Button btn)
        {
            bool isPrimary = IsPrimaryActionButton(btn);
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.Cursor = Cursors.Hand;

            if (isPrimary)
            {
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Accent;
                btn.FlatAppearance.MouseOverBackColor = PrimaryHover;
                btn.FlatAppearance.MouseDownBackColor = PrimaryDown;
            }
            else
            {
                btn.BackColor = BgButton;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderColor = Border;
                btn.FlatAppearance.MouseOverBackColor = BgButtonHover;
                btn.FlatAppearance.MouseDownBackColor = BgButtonDown;
            }
        }

        private static void StyleGroupBox(GroupBox gb, Color bg)
        {
            gb.BackColor = bg;
            gb.ForeColor = TextPrimary;
            int id = gb.GetHashCode();
            if (!StyledHandles.Add(id)) return;

            gb.Paint += delegate(object sender, PaintEventArgs e)
            {
                GroupBox box = (GroupBox)sender;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
                g.Clear(bg);

                string text = box.Text ?? "";
                SizeF textSize = g.MeasureString(text, box.Font);
                int topY = (int)Math.Ceiling(textSize.Height / 2f);
                Rectangle rect = new Rectangle(0, topY, box.Width - 1, box.Height - topY - 1);

                using (Pen pen = new Pen(Border, 1f))
                using (GraphicsPath path = CreateRoundedRect(rect, 4))
                {
                    g.DrawPath(pen, path);
                }

                if (text.Length > 0)
                {
                    RectangleF textRect = new RectangleF(10, 0, textSize.Width + 6, textSize.Height);
                    using (SolidBrush bgBrush = new SolidBrush(bg))
                    using (SolidBrush fgBrush = new SolidBrush(Accent))
                    {
                        g.FillRectangle(bgBrush, textRect);
                        g.DrawString(text, box.Font, fgBrush, 12f, 0f);
                    }
                }
            };
        }

        private static void StyleDataGridView(DataGridView dgv)
        {
            if (string.Equals(dgv.Tag as string, "MeowCatalogMoldSpring", StringComparison.Ordinal) ||
                string.Equals(dgv.Name, "DataGridViewMoldSpring", StringComparison.Ordinal))
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.BackgroundColor = BgBase;
                dgv.GridColor = BorderSubtle;
                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                dgv.ColumnHeadersHeight = 40;
                dgv.RowTemplate.Height = 30;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
                dgv.ColumnHeadersDefaultCellStyle.BackColor = BgInput;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Accent;
                dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = BgInput;
                dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Accent;
                return;
            }
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = BgBase;
            dgv.GridColor = BorderSubtle;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;
            dgv.RowTemplate.Height = 23;

            Font hdrFont = new Font("Segoe UI", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
            Font cellFont = new Font("Segoe UI", 8.25f, FontStyle.Regular, GraphicsUnit.Point);

            dgv.ColumnHeadersDefaultCellStyle.Font = hdrFont;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = BgInput;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Accent;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = BgInput;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Accent;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgv.RowHeadersDefaultCellStyle.Font = cellFont;
            dgv.RowHeadersDefaultCellStyle.BackColor = BgInput;
            dgv.RowHeadersDefaultCellStyle.ForeColor = TextMuted;
            dgv.RowHeadersDefaultCellStyle.SelectionBackColor = PrimaryDown;
            dgv.RowHeadersDefaultCellStyle.SelectionForeColor = Color.White;

            dgv.DefaultCellStyle.Font = cellFont;
            dgv.DefaultCellStyle.BackColor = BgSurface;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = PrimaryDown;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.AlternatingRowsDefaultCellStyle.Font = cellFont;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = BgRowAlt;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = PrimaryDown;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;
        }

        private static void StyleTabControl(TabControl tc)
        {
            tc.DrawMode = TabDrawMode.OwnerDrawFixed;
            tc.Padding = new Point(Math.Max(tc.Padding.X, 10), Math.Max(tc.Padding.Y, 4));
            tc.BackColor = BgBase;
            tc.ForeColor = TextPrimary;

            int id = tc.GetHashCode();
            if (!StyledHandles.Add(id)) return;

            string nm = tc.Name ?? "";
            if (nm != "TabControlGear" && nm != "TabControlBallBearing" && nm != "TabControlRollerBearing")
            {
                tc.DrawItem += DrawTabItem;
            }

            tc.HandleCreated += delegate
            {
                AttachTabBackgroundFix(tc);
            };
            if (tc.IsHandleCreated)
            {
                AttachTabBackgroundFix(tc);
            }
        }

        private static void AttachTabBackgroundFix(TabControl tc)
        {
            try
            {
                Subclasses.Add(new DarkTabNativeWindow(tc));
            }
            catch
            {
                // Ignore if subclass cannot attach.
            }
        }

        public static void DrawTabItem(object sender, DrawItemEventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null || e.Index < 0 || e.Index >= tc.TabPages.Count) return;

            Graphics g = e.Graphics;
            g.ResetTransform();
            DrawSingleTab(g, tc, e.Index, e.Bounds, (e.State & DrawItemState.Selected) == DrawItemState.Selected);
        }

        private static void DrawSingleTab(Graphics g, TabControl tc, int index, Rectangle bounds, bool selected)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color fill = selected ? BgSurface : BgBase;
            using (SolidBrush bgBrush = new SolidBrush(fill))
            {
                g.FillRectangle(bgBrush, bounds);
            }

            if (selected)
            {
                using (SolidBrush accentBrush = new SolidBrush(Accent))
                {
                    if (tc.Alignment == TabAlignment.Left)
                    {
                        g.FillRectangle(accentBrush, bounds.Left, bounds.Top, 3, bounds.Height);
                    }
                    else if (tc.Alignment == TabAlignment.Right)
                    {
                        g.FillRectangle(accentBrush, bounds.Right - 3, bounds.Top, 3, bounds.Height);
                    }
                    else if (tc.Alignment == TabAlignment.Bottom)
                    {
                        g.FillRectangle(accentBrush, bounds.Left, bounds.Bottom - 3, bounds.Width, 3);
                    }
                    else
                    {
                        g.FillRectangle(accentBrush, bounds.Left, bounds.Bottom - 2, bounds.Width, 2);
                    }
                }
            }
            else
            {
                using (Pen borderPen = new Pen(BorderSubtle, 1f))
                {
                    g.DrawRectangle(borderPen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
                }
            }

            string text = (tc.TabPages[index].Text ?? "").Trim();
            Color textColor = selected ? TextPrimary : TextMuted;
            Font font = selected
                ? new Font(tc.Font.FontFamily, tc.Font.Size, FontStyle.Bold, tc.Font.Unit)
                : tc.Font;

            try
            {
                using (SolidBrush textBrush = new SolidBrush(textColor))
                using (StringFormat sf = new StringFormat(StringFormatFlags.NoWrap))
                {
                    sf.LineAlignment = StringAlignment.Center;
                    sf.Trimming = StringTrimming.EllipsisCharacter;
                    sf.Alignment = (tc.Alignment == TabAlignment.Left || tc.Alignment == TabAlignment.Right)
                        ? StringAlignment.Near
                        : StringAlignment.Center;
                    int leftPad = (tc.Alignment == TabAlignment.Left) ? 10 : 6;
                    RectangleF textRect = new RectangleF(bounds.X + leftPad, bounds.Y, Math.Max(1, bounds.Width - leftPad - 4), bounds.Height);
                    g.DrawString(text, font, textBrush, textRect, sf);
                }
            }
            finally
            {
                if (selected && !object.ReferenceEquals(font, tc.Font))
                {
                    font.Dispose();
                }
            }
        }

        private static GraphicsPath CreateRoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed class DarkTabNativeWindow : NativeWindow
        {
            private const int WM_PAINT = 0x000F;
            private const int WM_ERASEBKGND = 0x0014;
            private readonly TabControl _tc;

            public DarkTabNativeWindow(TabControl tc)
            {
                _tc = tc;
                AssignHandle(tc.Handle);
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == WM_ERASEBKGND)
                {
                    using (Graphics g = Graphics.FromHdc(m.WParam))
                    using (SolidBrush br = new SolidBrush(BgBase))
                    {
                        g.FillRectangle(br, _tc.ClientRectangle);
                    }
                    m.Result = (IntPtr)1;
                    return;
                }

                base.WndProc(ref m);

                if (m.Msg == WM_PAINT && _tc.IsHandleCreated && !_tc.IsDisposed && _tc.Visible)
                {
                    using (Graphics g = Graphics.FromHwnd(_tc.Handle))
                    {
                        Rectangle full = _tc.ClientRectangle;
                        Rectangle disp = _tc.DisplayRectangle;
                        Region gutter = new Region(full);
                        gutter.Exclude(new Rectangle(disp.X, disp.Y, disp.Width, disp.Height));
                        using (SolidBrush br = new SolidBrush(BgBase))
                        {
                            g.FillRegion(br, gutter);
                        }
                        gutter.Dispose();

                        using (Pen borderPen = new Pen(Border, 1f))
                        {
                            g.DrawRectangle(borderPen, disp.X - 1, disp.Y - 1, disp.Width + 1, disp.Height + 1);
                        }

                        for (int i = 0; i < _tc.TabCount; i++)
                        {
                            try
                            {
                                Rectangle r = _tc.GetTabRect(i);
                                DrawSingleTab(g, _tc, i, r, i == _tc.SelectedIndex);
                            }
                            catch
                            {
                            }
                        }
                    }
                }
            }
        }
    }
}
