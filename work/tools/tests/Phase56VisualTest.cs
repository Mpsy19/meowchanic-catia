using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class Phase56VisualTest
{
    private static int Pass = 0, Fail = 0;

    private static void Check(bool cond, string label, string detail = "")
    {
        if (cond) { Pass++; Console.WriteLine("PASS | " + label + (detail.Length > 0 ? " | " + detail : "")); }
        else { Fail++; Console.WriteLine("FAIL | " + label + (detail.Length > 0 ? " | " + detail : "")); }
    }

    private static void Capture(Form f, string outPath)
    {
        f.PerformLayout();
        Application.DoEvents();
        using (Bitmap bmp = new Bitmap(f.Width, f.Height))
        {
            f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
            bmp.Save(outPath, ImageFormat.Png);
        }
        Console.WriteLine("SHOT | " + outPath + " (" + f.Width + "x" + f.Height + ")");
    }

    private static Control FindControl(Control root, string name)
    {
        if (root.Name == name) return root;
        foreach (Control c in root.Controls)
        {
            Control hit = FindControl(c, name);
            if (hit != null) return hit;
        }
        return null;
    }

    private static string FindWorkRoot()
    {
        string dir = AppDomain.CurrentDomain.BaseDirectory;
        while (!string.IsNullOrEmpty(dir))
        {
            if (File.Exists(Path.Combine(dir, "Meowchanic.csproj"))) return dir;
            string sub = Path.Combine(dir, "work");
            if (File.Exists(Path.Combine(sub, "Meowchanic.csproj"))) return sub;
            DirectoryInfo parent = Directory.GetParent(dir);
            dir = parent != null ? parent.FullName : null;
        }
        return Directory.GetCurrentDirectory();
    }

    [STAThread]
    private static int Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += delegate(object s, System.Threading.ThreadExceptionEventArgs te)
        {
            Console.WriteLine("THREAD_EX: " + te.Exception.ToString());
        };

        string workRoot = FindWorkRoot();
        string exe = Path.Combine(workRoot, @"dev\meowchanic-catia\bin\meowchanic-catia.exe");
        string shotDir = Path.Combine(workRoot, "shots");
        if (!Directory.Exists(shotDir)) Directory.CreateDirectory(shotDir);

        Assembly asm = Assembly.LoadFrom(exe);
        BindingFlags bfS = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        BindingFlags bfI = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        object forms = asm.GetType("SPCATIAV4.My.MyProject").GetProperty("Forms", bfS).GetValue(null, null);
        Form spf1 = (Form)forms.GetType().GetProperty("SPF1", bfI).GetValue(forms, null);

        // Trigger handle + explicit callDB + layout so any exception prints immediately
        try
        {
            IntPtr _ = spf1.Handle;
            asm.GetType("SPCATIAV4.callDB").GetMethod("calldatabase", bfS).Invoke(null, null);
            Console.WriteLine("callDB OK");
            asm.GetType("SPCATIAV4.MeowLayout").GetMethod("ApplySpf1Layout", bfS).Invoke(null, new object[] { spf1 });
            Console.WriteLine("ApplySpf1Layout OK");
        }
        catch (Exception ex)
        {
            Console.WriteLine("INIT_EX: " + (ex.InnerException ?? ex).ToString());
            return 2;
        }
        spf1.Show();
        Application.DoEvents();

        // 1. Phase 5 window docking checks
        Rectangle wa = Screen.FromControl(spf1).WorkingArea;
        Check(spf1.FormBorderStyle == FormBorderStyle.Sizable, "SPF1 is resizable");
        Check(spf1.MaximizeBox, "SPF1 is maximizable");
        Check(spf1.AutoScaleMode == AutoScaleMode.Dpi, "SPF1 AutoScaleMode is Dpi");
        Check(Math.Abs(spf1.Right - wa.Right) <= 4 && spf1.Height >= wa.Height - 4,
            "SPF1 docked to right half full height",
            "bounds=" + spf1.Bounds + " wa=" + wa);
        Check(spf1.Controls["MeowShell"] != null, "Outer TableLayoutPanel MeowShell created");

        // 2. Phase 6 catalog table checks (all 10 bearings + Sprocket + 2 springs)
        string[] dgvs = {
            "DataGridViewDeepGrooveBallBearing","DataGridViewACBB","DataGridViewThBB",
            "DataGridViewDDTBB","DataGridViewDRACBB","DataGridViewSABB",
            "DataGridViewCRB","DataGridViewCRTB","DataGridViewTRB","DataGridViewSTRB",
            "DataGridViewSprocketTypeA","DataGridViewcompressionspring","DataGridViewMoldSpring"
        };
        MethodInfo textOnMethod = asm.GetType("SPCATIAV4.MeowCatalogTable").GetMethod("TextOn", bfS);
        foreach (string name in dgvs)
        {
            DataGridView g = FindControl(spf1, name) as DataGridView;
            Panel wrap = FindControl(spf1, "CatalogPanel_" + name) as Panel;
            TextBox search = FindControl(spf1, "Search_" + name) as TextBox;
            Label summary = FindControl(spf1, "Summary_" + name) as Label;
            bool ok = g != null && wrap != null && search != null && summary != null
                && g.RowTemplate.Height >= 28
                && g.DefaultCellStyle.Font.Size >= 9.9f
                && g.SelectionMode == DataGridViewSelectionMode.FullRowSelect
                && g.Columns.Count > 0 && g.Columns[0].Frozen;
            Check(ok, "CatalogTable " + name,
                g == null ? "null" : ("rows=" + g.Rows.Count + " cols=" + g.Columns.Count + " rowH=" + g.RowTemplate.Height + " font=" + g.DefaultCellStyle.Font.Size));
        }

        // 3. Mold Spring contrast + Load Class + no skipped line 1 / no blank last row
        DataGridView mold = (DataGridView)FindControl(spf1, "DataGridViewMoldSpring");
        Check(mold.Columns.Contains("MeowLoadClass"), "MoldSpring has Load Class column");
        Check(mold.Rows.Count >= 530, "MoldSpring loaded all non-blank lines", "count=" + mold.Rows.Count);
        string firstDesig = Convert.ToString(mold.Rows[0].Cells[0].Value ?? "");
        string lastDesig = Convert.ToString(mold.Rows[mold.Rows.Count - 1].Cells[0].Value ?? "");
        Check(firstDesig.StartsWith("VL 20-25"), "MoldSpring row 0 is VL 20-25 (not skipped)", "got='" + firstDesig + "'");
        Check(!string.IsNullOrWhiteSpace(lastDesig), "MoldSpring last row is non-blank", "got='" + lastDesig + "'");

        int badContrast = 0;
        foreach (DataGridViewRow r in mold.Rows)
        {
            Color bg = r.DefaultCellStyle.BackColor;
            Color expectedFg = (Color)textOnMethod.Invoke(null, new object[] { bg });
            if (r.DefaultCellStyle.ForeColor.ToArgb() != expectedFg.ToArgb() ||
                r.DefaultCellStyle.SelectionForeColor.ToArgb() != expectedFg.ToArgb() ||
                r.DefaultCellStyle.SelectionBackColor.ToArgb() != bg.ToArgb())
            {
                badContrast++;
            }
        }
        Check(badContrast == 0, "MoldSpring TextOn(bg) exact on normal & selected states", "bad=" + badContrast);

        // 4. Search & selection preservation test on DGBB
        DataGridView dgbb = (DataGridView)FindControl(spf1, "DataGridViewDeepGrooveBallBearing");
        TextBox dgbbSearch = (TextBox)FindControl(spf1, "Search_DataGridViewDeepGrooveBallBearing");
        int totalDgbb = dgbb.Rows.Count;
        dgbbSearch.Text = "6205";
        Application.DoEvents();
        int visAfterFilter = 0;
        string foundKey = "";
        foreach (DataGridViewRow r in dgbb.Rows) { if (r.Visible) { visAfterFilter++; foundKey = Convert.ToString(r.Cells[0].Value); } }
        Check(visAfterFilter > 0 && visAfterFilter < totalDgbb, "DGBB search '6205' filters rows", visAfterFilter + "/" + totalDgbb);
        dgbbSearch.Text = "";
        Application.DoEvents();
        // Sort by column 1 (Inside Diameter) and check selection preserved
        if (dgbb.Columns.Count > 1 && foundKey.Length > 0)
        {
            dgbb.Sort(dgbb.Columns[1], System.ComponentModel.ListSortDirection.Descending);
            Application.DoEvents();
            string curKey = dgbb.CurrentRow != null ? Convert.ToString(dgbb.CurrentRow.Cells[0].Value) : "";
            Check(string.Equals(curKey.Trim(), foundKey.Trim(), StringComparison.OrdinalIgnoreCase),
                "DGBB selection preserved across numeric sort", "expected='" + foundKey + "' got='" + curKey + "'");
        }

        // 5. Capture screenshots across sizes & tabs
        TabControl tcMain = (TabControl)FindControl(spf1, "TabControlSPV2");
        TabControl tcGear = (TabControl)FindControl(spf1, "TabControlGear");
        TabControl tcBear = (TabControl)FindControl(spf1, "TabControlBearing");
        TabControl tcSpring = (TabControl)FindControl(spf1, "TabControl3");

        // Half 1366x768 (683x728)
        spf1.Size = new Size(683, 728);
        tcMain.SelectedIndex = 0; tcGear.SelectedIndex = 0;
        Capture(spf1, Path.Combine(shotDir, "phase56_gear_half1366.png"));
        tcMain.SelectedIndex = 1; tcBear.SelectedIndex = 0;
        Capture(spf1, Path.Combine(shotDir, "phase56_dgbb_half1366.png"));
        tcMain.SelectedIndex = 4; tcSpring.SelectedIndex = 1;
        Capture(spf1, Path.Combine(shotDir, "phase56_moldspring_half1366.png"));

        // Wide (1100x760)
        spf1.Size = new Size(1100, 760);
        tcMain.SelectedIndex = 0; tcGear.SelectedIndex = 0;
        Capture(spf1, Path.Combine(shotDir, "phase56_gear_wide.png"));
        tcMain.SelectedIndex = 4; tcSpring.SelectedIndex = 1;
        Capture(spf1, Path.Combine(shotDir, "phase56_moldspring_wide.png"));

        spf1.Hide();
        Console.WriteLine("SUMMARY: PASS=" + Pass + " FAIL=" + Fail);
        return Fail == 0 ? 0 : 1;
    }
}
