using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SPCATIAV4.My;

namespace SPCATIAV4
{
    /// <summary>
    /// Phase 5 responsive docking layout for SPF1:
    /// - Docks SPF1 to the right half of the active screen working area, full height, resizable &amp; maximizable.
    /// - Outer TableLayoutPanel shell (Header / TabControlSPV2 / Footer).
    /// - Catalog tabs (10 bearings, Sprocket Type A, Compression Spring, Mold Spring) use MeowCatalogTable
    ///   with lazy per-tab DB loading, responsive preview diagram card, and fixed bottom Generate bar.
    /// - Form tabs (7 Gear tabs, Chain Mechanism, Bolt &amp; Nut, Thread on Part, Text to Sketch) use a
    ///   scrollable container with narrow (stacked) vs wide (2-col) preview switching, units on labels,
    ///   and a fixed bottom Generate action bar.
    /// - Mode-cached split layout + double buffering + WM_SETREDRAW eliminate open lag and flicker.
    /// - Enables DPI scaling (AutoScaleMode.Dpi).
    /// </summary>
    internal static class MeowLayout
    {
        private const int WM_SETREDRAW = 0x000B;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private static readonly PropertyInfo DoubleBufferedProp =
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly HashSet<Form> AppliedForms = new HashSet<Form>();

        private static void EnableDoubleBuffer(Control c)
        {
            if (c == null || DoubleBufferedProp == null) return;
            try { DoubleBufferedProp.SetValue(c, true, null); } catch { }
        }

        public static void SetRedraw(Control c, bool allow)
        {
            if (c == null || !c.IsHandleCreated) return;
            try
            {
                SendMessage(c.Handle, WM_SETREDRAW, allow ? (IntPtr)1 : IntPtr.Zero, IntPtr.Zero);
                if (allow) c.Invalidate(true);
            }
            catch { }
        }

        public static void DockToRightHalf(Form form)
        {
            if (form == null) return;
            Rectangle wa = Screen.FromControl(form).WorkingArea;
            int halfW = Math.Max(560, wa.Width / 2);
            int targetW = Math.Min(halfW, wa.Width);
            int targetH = wa.Height;
            form.MinimumSize = new Size(Math.Min(560, wa.Width), Math.Min(520, wa.Height));
            form.Bounds = new Rectangle(wa.Right - targetW, wa.Top, targetW, targetH);
        }

        public static void ApplySpf1Layout(SPF1 form)
        {
            if (form == null || AppliedForms.Contains(form)) return;
            AppliedForms.Add(form);

            form.SuspendLayout();
            try
            {
                // 1. DPI scaling + resizable/maximizable right-half docking
                form.AutoScaleMode = AutoScaleMode.Dpi;
                form.FormBorderStyle = FormBorderStyle.Sizable;
                form.MaximizeBox = true;
                form.MinimizeBox = true;
                form.StartPosition = FormStartPosition.Manual;
                EnableDoubleBuffer(form);
                DockToRightHalf(form);

                // 2. Outer shell: Header / Main Tabs / Footer
                Control header = form.Controls["MeowHeaderBar"];
                Control tabMain = form.TabControlSPV2;
                Control madeBy = form.LabelMadeby;
                Control link = form.LinkLabel1;

                TableLayoutPanel shell = new TableLayoutPanel();
                shell.Name = "MeowShell";
                shell.Dock = DockStyle.Fill;
                shell.ColumnCount = 1;
                shell.RowCount = 3;
                shell.BackColor = MeowTheme.BgBase;
                shell.Margin = new Padding(0);
                shell.Padding = new Padding(0);
                EnableDoubleBuffer(shell);
                shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 42f));
                shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 28f));

                if (header != null)
                {
                    header.Parent = null;
                    header.Dock = DockStyle.Fill;
                    header.Margin = new Padding(0);
                    shell.Controls.Add(header, 0, 0);
                }

                if (tabMain != null)
                {
                    tabMain.Parent = null;
                    tabMain.Dock = DockStyle.Fill;
                    tabMain.Margin = new Padding(4, 2, 4, 2);
                    shell.Controls.Add(tabMain, 0, 1);
                }

                Panel footer = new Panel();
                footer.Name = "MeowFooterBar";
                footer.Dock = DockStyle.Fill;
                footer.BackColor = MeowTheme.BgHeader;
                footer.Margin = new Padding(0);
                if (madeBy != null)
                {
                    madeBy.Parent = null;
                    madeBy.AutoSize = true;
                    footer.Controls.Add(madeBy);
                }
                if (link != null)
                {
                    link.Parent = null;
                    link.AutoSize = true;
                    footer.Controls.Add(link);
                }
                Action centerFooter = delegate
                {
                    if (madeBy == null || link == null) return;
                    int gap = 10;
                    int totalW = madeBy.PreferredSize.Width + gap + link.PreferredSize.Width;
                    int x = Math.Max(8, (footer.ClientSize.Width - totalW) / 2);
                    int y = Math.Max(2, (footer.ClientSize.Height - madeBy.PreferredSize.Height) / 2);
                    madeBy.Location = new Point(x, y);
                    link.Location = new Point(x + madeBy.PreferredSize.Width + gap, y);
                };
                footer.Resize += delegate { centerFooter(); };
                shell.Controls.Add(footer, 0, 2);

                form.Controls.Add(shell);
                shell.BringToFront();
                centerFooter();

                // 3. Nested TabControls fill their parent pages cleanly
                FillControl(form.TabControlGear);
                FillControl(form.TabControlBearing);
                FillControl(form.TabControlBallBearing);
                FillControl(form.TabControlRollerBearing);
                FillControl(form.TabControlChainAndSprocket);
                FillControl(form.TabControl1);
                FillControl(form.TabControl3);

                // 4. Phase 6: Wrap all 10 bearing families + Sprocket + 2 springs in MeowCatalogTable (lazy-loaded per tab)
                LayoutCatalogTab(form.TabPageDGBB, form.DataGridViewDeepGrooveBallBearing, form.ButtonDGBB, form.PictureBox11, false, null, "DGBB");
                LayoutCatalogTab(form.TabPageACBB, form.DataGridViewACBB, form.ButtonACBB, form.PictureBox12, false, null, "ACBB");
                LayoutCatalogTab(form.TabPageThBB, form.DataGridViewThBB, form.ButtonThBB, form.PictureBox13, false, null, "ThBB");
                LayoutCatalogTab(form.TabPageDDTBB, form.DataGridViewDDTBB, form.ButtonDDTBB, form.PictureBox14, false, null, "DDTBB");
                LayoutCatalogTab(form.TabPageDRACBB, form.DataGridViewDRACBB, form.ButtonDRACBB, form.PictureBox15, false, null, "DRACBB");
                LayoutCatalogTab(form.TabPageSABB, form.DataGridViewSABB, form.ButtonSABB, form.PictureBox16, false, null, "SABB");
                LayoutCatalogTab(form.TabPageCRB, form.DataGridViewCRB, form.ButtonCRB, form.PictureBox1, false, null, "CRB");
                LayoutCatalogTab(form.TabPageCRTB, form.DataGridViewCRTB, form.ButtonCRTB, form.PictureBox8, false, null, "CRTB");
                LayoutCatalogTab(form.TabPageTRB, form.DataGridViewTRB, form.ButtonTRB, form.PictureBox9, false, null, "TRB");
                LayoutCatalogTab(form.TabPageSTRB, form.DataGridViewSTRB, form.ButtonSTRB, form.PictureBox10, false, null, "STRB");
                LayoutCatalogTab(form.TabPageSprocket, form.DataGridViewSprocketTypeA, form.ButtonSprocketTypeA, form.PictureBox19, false, null, "Sprocket");
                LayoutCatalogTab(form.CompressionSpring, form.DataGridViewcompressionspring, form.ButtoncompressionSpring, form.PictureBox20, false, new Control[] { form.Button4 }, "CompressionSpring");
                LayoutCatalogTab(form.MoldSpring, form.DataGridViewMoldSpring, form.Buttonmoldspring, form.PictureBox21, true, new Control[] { form.ButtonRS }, "MoldSpring");

                // 5. Phase 5: Responsive scrollable layout + fixed bottom Generate bar for all form tabs
                LayoutFormTab(form.TabSpureGear,
                    new Control[] { form.ButtonSpure, form.ButtonSpureGearPairCreation },
                    new Control[] { form.PictureBox17, form.PictureBoxSpureGearPair });
                LayoutFormTab(form.TabPageHelicalGear,
                    new Control[] { form.ButtonHelical, form.ButtonHelicalPairCreation, form.ButtonHelicalRefresh },
                    new Control[] { form.PictureBox2, form.PictureBoxHelicalPair });
                LayoutFormTab(form.TabPageInternalGear,
                    new Control[] { form.ButtonInternal, form.ButtonInternalGearPair, form.ButtonInternalGearPairRefresh },
                    new Control[] { form.PictureBox4, form.PictureBoxInternalGearPair });
                LayoutFormTab(form.TabPageBevelGear,
                    new Control[] { form.ButtonBevel, form.ButtonBevelGearPair },
                    new Control[] { form.PictureBox3, form.PictureBoxBevelGearPair });
                LayoutFormTab(form.TabPageSpiralBevelGear,
                    new Control[] { form.ButtonSpiralBevel, form.ButtonSpiralBevelGearPair },
                    new Control[] { form.PictureBox18, form.PictureBoxSpiralBevelGearPair });
                LayoutFormTab(form.TabPageRack,
                    new Control[] { form.ButtonRack, form.ButtonRackAndPinion },
                    new Control[] { form.PictureBox5, form.PictureBoxRackAndPinion });
                LayoutFormTab(form.TabPageWormGear,
                    new Control[] { form.ButtonWorm },
                    new Control[] { form.PictureBox6 });
                LayoutFormTab(form.TabPageChainMechanism,
                    new Control[] { form.ButtonCreateChain },
                    new Control[] { form.PictureBox7 });
                LayoutFormTab(form.TabPage1,
                    new Control[] { form.ButtonBoltNut },
                    new Control[0]);
                LayoutFormTab(form.TabPage2,
                    new Control[] { form.ButtonPreveiw, form.ButtonReverse, form.ButtonOk },
                    new Control[] { form.PictureBoxThread, form.PictureBoxTap });
                LayoutFormTab(form.TabPageTexttoSketch,
                    new Control[] { form.CreateSketch },
                    new Control[0]);

                // 6. Ensure labels show concise units and never overlap adjacent inputs
                EnsureInputUnits(form);
                WireGearSinglePairButtons(form);
            }
            finally
            {
                form.ResumeLayout(true);
            }
        }

        private static void WireGearSinglePairButtons(SPF1 form)
        {
            WirePairToggle(form.RadioButtonSingleSpureGear, form.RadioButtonPairSpureGear, form.ButtonSpure, form.ButtonSpureGearPairCreation, "Create Single", "Create Pair");
            WirePairToggle(form.RadioButtonHelicalGearSingle, form.RadioButtonHelicalGearPair, form.ButtonHelical, form.ButtonHelicalPairCreation, "Create Single", "Create Pair");
            WirePairToggle(form.RadioButtonInternalSingle, form.RadioButtonInternalPair, form.ButtonInternal, form.ButtonInternalGearPair, "Create Single", "Create Pair");
            WirePairToggle(form.RadioButtonBevelGearSingle, form.RadioButtonBevelGearPair, form.ButtonBevel, form.ButtonBevelGearPair, "Create Single", "Create Pair");
            WirePairToggle(form.RadioButton2, form.RadioButton1, form.ButtonSpiralBevel, form.ButtonSpiralBevelGearPair, "Create Single", "Create Pair");
            WirePairToggle(form.RadioButtonRack, form.RadioButtonRackAndPinion, form.ButtonRack, form.ButtonRackAndPinion, "Create Rack", "Create Pair");
            if (form.ButtonRS != null) form.ButtonRS.Text = "Rectangular";
        }

        private static void WirePairToggle(RadioButton rbSingle, RadioButton rbPair, Button btnSingle, Button btnPair, string singleText, string pairText)
        {
            if (btnSingle != null) btnSingle.Text = singleText;
            if (btnPair != null) btnPair.Text = pairText;
            if (rbSingle == null || rbPair == null || btnSingle == null || btnPair == null) return;
            Action sync = delegate
            {
                bool isPair = rbPair.Checked;
                btnSingle.Visible = !isPair;
                btnPair.Visible = isPair;
            };
            rbSingle.CheckedChanged += delegate { sync(); };
            rbPair.CheckedChanged += delegate { sync(); };
            sync();
        }

        private static void FillControl(Control c)
        {
            if (c != null)
            {
                c.Dock = DockStyle.Fill;
                c.Margin = new Padding(2);
            }
        }

        private static void LayoutCatalogTab(TabPage page, DataGridView dgv, Button generateBtn, PictureBox preview, bool isMoldSpring, Control[] extraButtons, string dbKey)
        {
            if (page == null || dgv == null) return;
            page.SuspendLayout();
            try
            {
                // Collect any leftover parameter/input controls (e.g., Spring textboxes/labels)
                List<Control> sideInputs = new List<Control>();
                foreach (Control c in page.Controls)
                {
                    if (c == dgv || c == generateBtn || c == preview) continue;
                    if (extraButtons != null && Array.IndexOf(extraButtons, c) >= 0) continue;
                    sideInputs.Add(c);
                }

                page.Controls.Clear();
                page.Padding = new Padding(6);

                // Fixed bottom action bar
                Panel bottomBar = CreateBottomActionBar();
                if (generateBtn != null)
                {
                    generateBtn.MinimumSize = new Size(120, 32);
                    generateBtn.Height = 32;
                    generateBtn.Anchor = AnchorStyles.None;
                    bottomBar.Controls.Add(generateBtn);
                }
                if (extraButtons != null)
                {
                    foreach (Control eb in extraButtons)
                    {
                        if (eb == null) continue;
                        eb.MinimumSize = new Size(96, 32);
                        eb.Height = 32;
                        bottomBar.Controls.Add(eb);
                    }
                }
                ArrangeBottomBar(bottomBar);

                // Reusable searchable catalog panel
                Panel catalogPanel = MeowCatalogTable.CreateCatalogPanel(dgv, generateBtn, isMoldSpring);

                // Preview + optional spring inputs side panel
                Panel sidePanel = new Panel();
                sidePanel.BackColor = MeowTheme.BgSurface;
                sidePanel.AutoScroll = (sideInputs.Count > 0);
                sidePanel.Dock = DockStyle.Fill;
                sidePanel.Padding = new Padding(4);

                if (preview != null)
                {
                    preview.SizeMode = PictureBoxSizeMode.Zoom;
                    preview.MinimumSize = new Size(100, 84);
                    preview.Dock = DockStyle.Top;
                    preview.Height = (sideInputs.Count > 0) ? 120 : 108;
                    sidePanel.Controls.Add(preview);
                }
                if (sideInputs.Count > 0)
                {
                    // Clean vertical Label | TextBox table so side inputs never clip horizontally.
                    TableLayoutPanel inputsTbl = new TableLayoutPanel();
                    inputsTbl.BackColor = MeowTheme.BgSurface;
                    inputsTbl.Dock = DockStyle.Top;
                    inputsTbl.AutoSize = true;
                    inputsTbl.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                    inputsTbl.ColumnCount = 2;
                    inputsTbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
                    inputsTbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
                    inputsTbl.Padding = new Padding(2, 6, 2, 4);

                    // Pair labels with their nearest TextBox/ComboBox in original layout order
                    List<Label> labels = new List<Label>();
                    List<Control> editors = new List<Control>();
                    foreach (Control sc in sideInputs)
                    {
                        if (sc is Label) labels.Add((Label)sc);
                        else editors.Add(sc);
                    }
                    editors.Sort((a, b) => a.Top != b.Top ? a.Top.CompareTo(b.Top) : a.Left.CompareTo(b.Left));
                    int rowIdx = 0;
                    foreach (Control ed in editors)
                    {
                        Label best = null;
                        int bestDist = int.MaxValue;
                        foreach (Label lb in labels)
                        {
                            int dy = Math.Abs((lb.Top + lb.Height / 2) - (ed.Top + ed.Height / 2));
                            int dx = ed.Left - lb.Right;
                            if (dy <= 18 && dx >= -8 && dx < bestDist)
                            {
                                bestDist = dx;
                                best = lb;
                            }
                        }
                        if (best == null)
                        {
                            foreach (Label lb in labels)
                            {
                                int dy = Math.Abs((lb.Top + lb.Height / 2) - (ed.Top + ed.Height / 2)) + Math.Abs(lb.Left - ed.Left) / 4;
                                if (dy < bestDist) { bestDist = dy; best = lb; }
                            }
                        }
                        inputsTbl.RowCount = rowIdx + 1;
                        inputsTbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                        if (best != null)
                        {
                            labels.Remove(best);
                            best.AutoSize = true;
                            best.Anchor = AnchorStyles.Left;
                            best.Margin = new Padding(2, 5, 4, 5);
                            inputsTbl.Controls.Add(best, 0, rowIdx);
                        }
                        ed.Dock = DockStyle.Fill;
                        ed.Margin = new Padding(2, 3, 2, 3);
                        inputsTbl.Controls.Add(ed, 1, rowIdx);
                        rowIdx++;
                    }
                    sidePanel.Controls.Add(inputsTbl);
                    inputsTbl.BringToFront();
                    if (preview != null) preview.SendToBack();
                }

                // Responsive TableLayoutPanel: Wide = Table | Side (2 cols); Narrow = Side above Table
                TableLayoutPanel split = new TableLayoutPanel();
                split.Dock = DockStyle.Fill;
                split.BackColor = MeowTheme.BgSurface;
                split.Margin = new Padding(0);
                split.Padding = new Padding(0);
                EnableDoubleBuffer(split);
                EnableDoubleBuffer(sidePanel);

                int lastMode = -1; // 0=noSide, 1=wide, 2=narrow
                int lastSideW = -1;
                Action applySplitMode = delegate
                {
                    bool hasSide = (preview != null || sideInputs.Count > 0);
                    bool wide = hasSide && (split.ClientSize.Width >= 700 || (sideInputs.Count > 0 && split.ClientSize.Width >= 560));
                    int mode = !hasSide ? 0 : (wide ? 1 : 2);
                    int sideW = mode == 1
                        ? (sideInputs.Count > 0 ? Math.Min(330, Math.Max(240, split.ClientSize.Width / 3)) : 190)
                        : 0;
                    if (mode == lastMode && (mode != 1 || Math.Abs(sideW - lastSideW) < 24)) return;
                    lastMode = mode;
                    lastSideW = sideW;

                    split.SuspendLayout();
                    split.Controls.Clear();
                    split.ColumnStyles.Clear();
                    split.RowStyles.Clear();
                    if (mode == 0)
                    {
                        split.ColumnCount = 1;
                        split.RowCount = 1;
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                        split.Controls.Add(catalogPanel, 0, 0);
                    }
                    else if (mode == 1)
                    {
                        split.ColumnCount = 2;
                        split.RowCount = 1;
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, sideW));
                        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                        split.Controls.Add(catalogPanel, 0, 0);
                        split.Controls.Add(sidePanel, 1, 0);
                    }
                    else
                    {
                        int topH = sideInputs.Count > 0 ? 220 : 120;
                        split.ColumnCount = 1;
                        split.RowCount = 2;
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                        split.RowStyles.Add(new RowStyle(SizeType.Absolute, topH));
                        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                        split.Controls.Add(sidePanel, 0, 0);
                        split.Controls.Add(catalogPanel, 0, 1);
                    }
                    split.ResumeLayout(true);
                };

                Action ensureLoaded = delegate
                {
                    SPF1 owner = page.FindForm() as SPF1;
                    if (owner == null || !owner.Visible) return;
                    if (!string.IsNullOrEmpty(dbKey) && !callDB.IsLoaded(dbKey, owner))
                    {
                        callDB.EnsureLoaded(dbKey, owner);
                    }
                };

                page.Controls.Add(split);
                page.Controls.Add(bottomBar);
                split.BringToFront();
                page.Resize += delegate { applySplitMode(); };
                page.Enter += delegate { ensureLoaded(); };
                page.VisibleChanged += delegate
                {
                    if (page.Visible)
                    {
                        ensureLoaded();
                        applySplitMode();
                    }
                };
                applySplitMode();
            }
            finally
            {
                page.ResumeLayout(true);
            }
        }

        private static void LayoutFormTab(TabPage page, Control[] bottomButtons, Control[] previews)
        {
            if (page == null) return;
            page.SuspendLayout();
            try
            {
                HashSet<Control> moveBottom = new HashSet<Control>();
                if (bottomButtons != null) foreach (Control b in bottomButtons) if (b != null) moveBottom.Add(b);
                HashSet<Control> movePreview = new HashSet<Control>();
                if (previews != null) foreach (Control p in previews) if (p != null) movePreview.Add(p);

                List<Control> inputs = new List<Control>();
                foreach (Control c in page.Controls)
                {
                    if (moveBottom.Contains(c) || movePreview.Contains(c)) continue;
                    inputs.Add(c);
                }

                page.Controls.Clear();
                page.Padding = new Padding(6);

                // Fixed bottom action bar
                Panel bottomBar = CreateBottomActionBar();
                if (bottomButtons != null)
                {
                    foreach (Control btn in bottomButtons)
                    {
                        if (btn == null) continue;
                        btn.MinimumSize = new Size(105, 32);
                        btn.Height = 32;
                        bottomBar.Controls.Add(btn);
                    }
                }
                ArrangeBottomBar(bottomBar);
                bottomBar.ControlAdded += delegate { ArrangeBottomBar(bottomBar); };
                bottomBar.Resize += delegate { ArrangeBottomBar(bottomBar); };

                // Scrollable input canvas preserving relative positions & tab order
                Panel inputScroll = new Panel();
                inputScroll.Dock = DockStyle.Fill;
                inputScroll.AutoScroll = true;
                inputScroll.BackColor = MeowTheme.BgSurface;
                inputScroll.Padding = new Padding(4);

                int minX = int.MaxValue, minY = int.MaxValue, maxX = 0, maxY = 0;
                foreach (Control c in inputs)
                {
                    if (c.Left < minX) minX = c.Left;
                    if (c.Top < minY) minY = c.Top;
                }
                if (minX == int.MaxValue) { minX = 0; minY = 0; }

                Panel inner = new Panel();
                inner.BackColor = MeowTheme.BgSurface;
                foreach (Control c in inputs)
                {
                    c.Location = new Point(Math.Max(6, c.Left - minX + 8), Math.Max(6, c.Top - minY + 8));
                    c.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    if (c.Right > maxX) maxX = c.Right;
                    if (c.Bottom > maxY) maxY = c.Bottom;
                    inner.Controls.Add(c);
                }
                inner.Size = new Size(maxX + 16, maxY + 16);
                inputScroll.Controls.Add(inner);

                // Preview card host (holds overlapping Single/Pair PictureBoxes toggled by RadioButtons)
                Panel previewHost = null;
                if (movePreview.Count > 0)
                {
                    previewHost = new Panel();
                    previewHost.Dock = DockStyle.Fill;
                    previewHost.BackColor = MeowTheme.BgSurface;
                    previewHost.Padding = new Padding(8);
                    foreach (Control p in movePreview)
                    {
                        PictureBox pb = p as PictureBox;
                        if (pb != null) pb.SizeMode = PictureBoxSizeMode.Zoom;
                        p.Dock = DockStyle.Fill;
                        previewHost.Controls.Add(p);
                    }
                }

                // Responsive 2-column (wide) vs stacked (narrow) container
                TableLayoutPanel split = new TableLayoutPanel();
                split.Dock = DockStyle.Fill;
                split.BackColor = MeowTheme.BgSurface;
                split.Margin = new Padding(0);
                split.Padding = new Padding(0);
                EnableDoubleBuffer(split);
                EnableDoubleBuffer(inputScroll);
                EnableDoubleBuffer(inner);
                if (previewHost != null) EnableDoubleBuffer(previewHost);

                int lastMode = -1; // 0=noPreview, 1=wide, 2=narrow
                Action applySplitMode = delegate
                {
                    bool wide = previewHost != null && split.ClientSize.Width >= 680;
                    int mode = previewHost == null ? 0 : (wide ? 1 : 2);
                    if (mode == lastMode) return;
                    lastMode = mode;

                    split.SuspendLayout();
                    split.Controls.Clear();
                    split.ColumnStyles.Clear();
                    split.RowStyles.Clear();
                    if (mode == 0)
                    {
                        split.ColumnCount = 1;
                        split.RowCount = 1;
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                        split.Controls.Add(inputScroll, 0, 0);
                    }
                    else if (mode == 1)
                    {
                        split.ColumnCount = 2;
                        split.RowCount = 1;
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
                        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                        split.Controls.Add(inputScroll, 0, 0);
                        split.Controls.Add(previewHost, 1, 0);
                    }
                    else
                    {
                        int inputH = Math.Min(Math.Max(220, inner.Height + 12), Math.Max(220, split.ClientSize.Height - 170));
                        split.ColumnCount = 1;
                        split.RowCount = 2;
                        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                        split.RowStyles.Add(new RowStyle(SizeType.Absolute, inputH));
                        split.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                        split.Controls.Add(inputScroll, 0, 0);
                        split.Controls.Add(previewHost, 0, 1);
                    }
                    split.ResumeLayout(true);
                };

                page.Controls.Add(split);
                page.Controls.Add(bottomBar);
                split.BringToFront();
                page.Resize += delegate { applySplitMode(); };
                page.VisibleChanged += delegate { if (page.Visible) applySplitMode(); };
                applySplitMode();
            }
            finally
            {
                page.ResumeLayout(true);
            }
        }

        private static Panel CreateBottomActionBar()
        {
            FlowLayoutPanel bar = new FlowLayoutPanel();
            bar.Dock = DockStyle.Bottom;
            bar.Height = 46;
            bar.FlowDirection = FlowDirection.RightToLeft;
            bar.WrapContents = false;
            bar.Padding = new Padding(8, 7, 8, 7);
            bar.BackColor = MeowTheme.BgHeader;
            bar.Paint += delegate(object s, PaintEventArgs e)
            {
                Control c = (Control)s;
                using (Pen p = new Pen(MeowTheme.BorderSubtle, 1f))
                {
                    e.Graphics.DrawLine(p, 0, 0, c.Width, 0);
                }
            };
            return bar;
        }

        private static void ArrangeBottomBar(Control bar)
        {
            foreach (Control c in bar.Controls)
            {
                c.Margin = new Padding(6, 0, 0, 0);
            }
        }

        private static void EnsureInputUnits(SPF1 form)
        {
            SetLabelText(form.LabelmSpure, "Module m (mm)");
            SetLabelText(form.ZSpure, "Teeth Z");
            SetLabelText(form.Z2SpureGear, "Driven teeth Z2");
            SetLabelText(form.ThickSpure, "Thickness (mm)");
            SetLabelText(form.aSpure, "Pressure α (deg)");
            SetLabelText(form.borediaSpure, "Bore dia (mm)");
            SetLabelText(form.LableCenterDistanceSpureGear, "Center dist. (mm)");

            SetLabelText(form.LabelHelicalTick, "Thickness (mm)");
            SetLabelText(form.LabelHelicalBoreDia, "Bore dia (mm)");
            SetLabelText(form.LabelHelicalPressureAngle, "Pressure α (deg)");
            SetLabelText(form.LabelHelicalCenterDistance, "Center dist. (mm)");

            SetLabelText(form.outerInternal, "Outer rim (mm)");
            SetLabelText(form.LabelInternalThick, "Thickness (mm)");
            SetLabelText(form.LabelInternalGearPairCD, "Center dist. (mm)");

            SetLabelText(form.LabelBevelPressureAngle, "Pressure α (deg)");
            SetLabelText(form.LabelBevelBoreDia, "Bore dia (mm)");

            SetLabelText(form.LabelRackThick, "Thickness (mm)");
        }

        private static void SetLabelText(Label lbl, string text)
        {
            if (lbl != null) lbl.Text = text;
        }
    }
}
