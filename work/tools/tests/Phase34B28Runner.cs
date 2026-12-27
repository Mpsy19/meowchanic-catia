using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

internal static class Phase34B28Runner
{
    private static int Pass = 0, Fail = 0;
    private static StreamWriter LogWriter;
    private static object Spf1;
    private static Assembly Asm;
    private static readonly BindingFlags StaticFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private static readonly BindingFlags InstFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private static void Log(string msg)
    {
        string line = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + msg;
        Console.WriteLine(line);
        if (LogWriter != null) { LogWriter.WriteLine(line); LogWriter.Flush(); }
    }

    private static void Record(string label, bool ok, string detail)
    {
        if (ok) { Pass++; Log("PASS | " + label + " | " + detail); }
        else { Fail++; Log("FAIL | " + label + " | " + detail); }
    }

    private static object Get(object o, string name, params object[] args)
    {
        return NewLateBinding.LateGet(o, null, name, args ?? new object[0], null, null, null);
    }

    private static void Call(object o, string name, params object[] args)
    {
        NewLateBinding.LateCall(o, null, name, args ?? new object[0], null, null, null, true);
    }

    private static void SetCtrl(string name, string val)
    {
        PropertyInfo p = Spf1.GetType().GetProperty(name, InstFlags);
        if (p == null) throw new Exception("Missing control: " + name);
        Control c = (Control)p.GetValue(Spf1, null);
        c.Text = val;
    }

    private static object CallStatic(string typeName, string methodName, params object[] args)
    {
        Type t = Asm.GetType("SPCATIAV4." + typeName);
        if (t == null) throw new Exception("Missing type: " + typeName);
        MethodInfo m = t.GetMethod(methodName, StaticFlags);
        if (m == null) throw new Exception("Missing method: " + typeName + "." + methodName);
        return m.Invoke(null, args);
    }

    private static void CloseAllDocs(object catia)
    {
        object docs = Get(catia, "Documents");
        for (int g = 0; g < 60; g++)
        {
            int cnt = Convert.ToInt32(Get(docs, "Count"));
            if (cnt <= 0) break;
            object d = Get(docs, "Item", 1);
            Call(d, "Close");
        }
    }

    private static double? GetParam(object part, string name)
    {
        try
        {
            object ps = Get(part, "Parameters");
            object p = Get(ps, "Item", name);
            return Convert.ToDouble(Get(p, "Value"));
        }
        catch { return null; }
    }

    private static object FindFirstGearPart(object catia)
    {
        object docs = Get(catia, "Documents");
        int cnt = Convert.ToInt32(Get(docs, "Count"));
        for (int i = 1; i <= cnt; i++)
        {
            object di = Get(docs, "Item", i);
            string nm = Convert.ToString(Get(di, "Name"));
            if (nm.EndsWith(".CATPart", StringComparison.OrdinalIgnoreCase) &&
                nm.IndexOf("Center Distance", StringComparison.OrdinalIgnoreCase) < 0 &&
                nm.IndexOf("Axises", StringComparison.OrdinalIgnoreCase) < 0)
            {
                return Get(di, "Part");
            }
        }
        return null;
    }

    private static string Unwrap(Exception ex)
    {
        while (ex.InnerException != null) ex = ex.InnerException;
        string st = ex.StackTrace ?? "";
        string firstFrame = "";
        foreach (string line in st.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Contains("SPCATIAV4")) { firstFrame = " @ " + line.Trim(); break; }
        }
        return ex.GetType().Name + ": " + ex.Message + firstFrame;
    }

    private static bool CheckHasErrors(string valMethod, params object[] args)
    {
        object vr = CallStatic("MeowValidation", valMethod, args);
        return (bool)vr.GetType().GetProperty("HasErrors").GetValue(vr, null);
    }

    private static void RunGear(object catia, string name, Action setup, string moduleType, string method,
        double? expRp = null, double? expThick = null, double? expBore = null, double? expPsi = null, double? expA = null)
    {
        CloseAllDocs(catia);
        Thread.Sleep(250);
        try
        {
            setup();
            Stopwatch sw = Stopwatch.StartNew();
            CallStatic(moduleType, method);
            sw.Stop();
            object doc = Get(catia, "ActiveDocument");
            string docName = Convert.ToString(Get(doc, "Name"));
            object prod = Get(doc, "Product");
            int nSub = Convert.ToInt32(Get(Get(prod, "Products"), "Count"));
            bool ok = nSub >= 2;
            string detail = "t=" + sw.Elapsed.TotalSeconds.ToString("0.0") + "s sub=" + nSub + " doc=" + docName;
            object g1 = FindFirstGearPart(catia);
            if (g1 != null)
            {
                if (expRp.HasValue)
                {
                    double? v = GetParam(g1, "rp");
                    detail += " rp=" + (v.HasValue ? v.Value.ToString("0.###") : "null");
                    if (!v.HasValue || Math.Abs(v.Value - expRp.Value) > 0.05) { ok = false; detail += "(EXP " + expRp + ")"; }
                }
                if (expThick.HasValue)
                {
                    double? v = GetParam(g1, "thick");
                    detail += " thick=" + (v.HasValue ? v.Value.ToString("0.###") : "null");
                    if (!v.HasValue || Math.Abs(v.Value - expThick.Value) > 0.05) { ok = false; detail += "(EXP " + expThick + ")"; }
                }
                if (expBore.HasValue)
                {
                    double? v = GetParam(g1, "Bore Diameter") ?? GetParam(g1, "bore diameter");
                    detail += " bore=" + (v.HasValue ? v.Value.ToString("0.###") : "null");
                    if (!v.HasValue || Math.Abs(v.Value - expBore.Value) > 0.05) { ok = false; detail += "(EXP " + expBore + ")"; }
                }
                if (expPsi.HasValue)
                {
                    double? v = GetParam(g1, "psi");
                    detail += " psi=" + (v.HasValue ? v.Value.ToString("0.###") : "null");
                    if (!v.HasValue || Math.Abs(Math.Abs(v.Value) - expPsi.Value) > 0.05) { ok = false; detail += "(EXP " + expPsi + ")"; }
                }
                if (expA.HasValue)
                {
                    double? v = GetParam(g1, "a");
                    detail += " a=" + (v.HasValue ? v.Value.ToString("0.###") : "null");
                    if (!v.HasValue || Math.Abs(v.Value - expA.Value) > 0.05) { ok = false; detail += "(EXP " + expA + ")"; }
                }
            }
            Record("GEAR: " + name, ok, detail);
        }
        catch (Exception ex)
        {
            Record("GEAR: " + name, false, Unwrap(ex));
        }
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
    private static int Main(string[] args)
    {
        int seed = 20261227;
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "--seed") int.TryParse(args[i + 1], out seed);

        string root = FindWorkRoot();
        string exe = Path.Combine(root, @"dev\meowchanic-catia\bin\meowchanic-catia.exe");
        string cnext = @"C:\Program Files\Dassault Systemes\B28\win_b64\code\bin\CNEXT.exe";
        string logPath = Path.Combine(root, @"analysis\phase34_runner_seed" + seed + ".log");
        string compatPath = Path.Combine(root, @"analysis\phase34_runner_compat.log");
        if (File.Exists(compatPath)) File.Delete(compatPath);
        Environment.SetEnvironmentVariable("MEOWCHANIC_COMPAT_LOG", compatPath);

        LogWriter = new StreamWriter(logPath, false);
        foreach (var p in Process.GetProcessesByName("CNEXT")) { try { p.Kill(); } catch { } }
        foreach (var p in Process.GetProcessesByName("meowchanic-catia")) { try { p.Kill(); } catch { } }
        Thread.Sleep(1500);

        Asm = Assembly.LoadFrom(exe);
        Type myProj = Asm.GetType("SPCATIAV4.My.MyProject");
        object forms = myProj.GetProperty("Forms", StaticFlags).GetValue(null, null);
        Spf1 = forms.GetType().GetProperty("SPF1", InstFlags).GetValue(forms, null);
        IntPtr _ = ((Control)Spf1).Handle;

        Log("Launching fresh CATIA B28...");
        Process cn = Process.Start(new ProcessStartInfo(cnext) { WorkingDirectory = Path.GetDirectoryName(cnext) });
        object catia = null;
        DateTime dl = DateTime.UtcNow.AddSeconds(120);
        while (DateTime.UtcNow < dl)
        {
            Thread.Sleep(2000);
            try { catia = Marshal.GetActiveObject("CATIA.Application"); if (catia != null) break; } catch { }
        }
        if (catia == null) { Log("FATAL: CATIA did not start"); return 2; }
        Thread.Sleep(4000);
        object sc = Get(catia, "SystemConfiguration");
        Log("Connected to CATIA V" + Get(sc, "Version") + " R" + Get(sc, "Release") + " (PID=" + cn.Id + ")");
        CallStatic("CatiaCompat", "DetectCatiaEnvironment", catia);

        Log("=== PHASE 3 GEAR MATRIX (FRESH B28) ===");
        RunGear(catia, "SpurPair m=2 z=13/20 a=20 b=15 bore=10", () => {
            SetCtrl("moduleSpureTextBox", "2"); SetCtrl("ZSpureTextBox", "13"); SetCtrl("TextBoxZ2SpureGear", "20");
            SetCtrl("aSpureTextBox", "20"); SetCtrl("thickSpureTextBox", "15"); SetCtrl("borediameterSpureTextBox", "10");
            CallStatic("SpureGearPairRadioModule", "spuregearpairRadio");
        }, "ModuleSpureGearPair", "SpureGearPair", 13.0, 15.0, 10.0);

        RunGear(catia, "SpurPair m=0.5 z=20/40 a=14.5 b=5 bore=3", () => {
            SetCtrl("moduleSpureTextBox", "0.5"); SetCtrl("ZSpureTextBox", "20"); SetCtrl("TextBoxZ2SpureGear", "40");
            SetCtrl("aSpureTextBox", "14.5"); SetCtrl("thickSpureTextBox", "5"); SetCtrl("borediameterSpureTextBox", "3");
            CallStatic("SpureGearPairRadioModule", "spuregearpairRadio");
        }, "ModuleSpureGearPair", "SpureGearPair", 5.0, 5.0, 3.0);

        RunGear(catia, "HelicalPair m=2.5 z=13/20 psi=15 thick=12 bore=6 (fixed controls!)", () => {
            SetCtrl("TextBoxHelicalModule", "2.5"); SetCtrl("TextBoxHelicalZ", "13"); SetCtrl("TextBoxHelicalGearZ2", "20");
            SetCtrl("TextBoxHelicalPressureAngle", "20"); SetCtrl("psiHelicalTextBox", "15");
            SetCtrl("TextBoxHelicalTick", "12"); SetCtrl("TextBoxHelicalBoreDia", "6");
            SetCtrl("TextBoxHelixAngle", "33"); SetCtrl("thickSpureTextBox", "99"); SetCtrl("borediameterSpureTextBox", "99");
            SetCtrl("ComboBoxHelicalDirection", "Right Hand");
            CallStatic("HelicalGearpairRadioModule", "HelicalGearpairRadio");
        }, "ModuleHelicalGearPair", "HelicalGearPair", 16.25, 12.0, 6.0, 15.0);

        RunGear(catia, "HelicalPair psi=0 (straight tooth)", () => {
            SetCtrl("TextBoxHelicalModule", "2"); SetCtrl("TextBoxHelicalZ", "20"); SetCtrl("TextBoxHelicalGearZ2", "40");
            SetCtrl("TextBoxHelicalPressureAngle", "20"); SetCtrl("psiHelicalTextBox", "0");
            SetCtrl("TextBoxHelicalTick", "10"); SetCtrl("TextBoxHelicalBoreDia", "8");
            SetCtrl("ComboBoxHelicalDirection", "Right Hand");
            CallStatic("HelicalGearpairRadioModule", "HelicalGearpairRadio");
        }, "ModuleHelicalGearPair", "HelicalGearPair", 20.0, 10.0, 8.0, 0.0);

        RunGear(catia, "InternalPair m=1.5 z=41/20 a=25 thick=15 rim=10 (fixed a!)", () => {
            SetCtrl("TextBoxInternalm", "1.5"); SetCtrl("TextBoxInternalZ", "41"); SetCtrl("TextBoxInternalGearPairZ2", "20");
            SetCtrl("aSpureTextBox", "25"); SetCtrl("TextBoxInternalThick", "15"); SetCtrl("outerInternalTextBox", "10");
            CallStatic("InternalGearPairRadioModule", "InternalGearPairRadio");
        }, "ModuleInternalGearPair", "InternalGearPair", 30.75, 15.0, null, null, 25.0);

        RunGear(catia, "BevelPair m=2 z=13/20 a=20 id=10 bore=3", () => {
            SetCtrl("TextBoxBevelm", "2"); SetCtrl("Z1BevelTextBox", "13"); SetCtrl("Z2BevelTextBox", "20");
            SetCtrl("TextBoxBevelPressureAngle", "20"); SetCtrl("idTextBox", "10"); SetCtrl("dzTextBox", "0"); SetCtrl("TextBoxBevelBoreDia", "3");
        }, "ModuleBevelGearPair", "BevelGearPair");

        RunGear(catia, "SpiralBevelPair m=5 z=21/15 beta=20 LT=20", () => {
            SetCtrl("TextBoxSpiralBevelm", "5"); SetCtrl("TextBoxBoxSpiralBevelZ1", "21"); SetCtrl("TextBoxBoxSpiralBevelZ2", "15");
            SetCtrl("TextBoxSpiralBevelPA", "20"); SetCtrl("TextBoxHelixAngle", "20"); SetCtrl("TextBoxSpiralBevelLT", "20");
            SetCtrl("ComboBoxSpiralBevelDirection", "Right Hand");
        }, "ModuleSprialBevelGearPair", "SprialBevelGearPair");

        RunGear(catia, "RackAndPinion m=3 N=20 thick=15 Z1=15", () => {
            SetCtrl("TextBoxRackm", "3"); SetCtrl("TextBoxRackN", "20"); SetCtrl("TextBoxRackThick", "15"); SetCtrl("TextBoxRackZ1", "15");
            SetCtrl("borediameterSpureTextBox", "10");
        }, "ModuleRackAndPinion", "RackAndPinionPair");

        RunGear(catia, "WormGear m=1.25 D=25 N=6.5 NW=1 Z=20 thick=8.3", () => {
            SetCtrl("TextBoxWormm", "1.25"); SetCtrl("TextBoxWormD", "25"); SetCtrl("TextBoxWormN", "6.5");
            SetCtrl("TextBoxWormNW", "1"); SetCtrl("TextBoxWheelZ", "20"); SetCtrl("TextBoxWheelThick", "8.3");
        }, "ModuleWormGear", "WormGearCreation");

        Log("=== PHASE 4: 10 SEEDED RANDOM BOLT & NUT CASES (SEED=" + seed + ") ===");
        Random rng = new Random(seed);
        var presets = new[] {
            new { Type="Metric Thick Pitch", Name="M3",      D=3.0,  P=0.5,  NutD=2.459 },
            new { Type="Metric Thick Pitch", Name="M6",      D=6.0,  P=1.0,  NutD=4.917 },
            new { Type="Metric Thick Pitch", Name="M8",      D=8.0,  P=1.25, NutD=6.647 },
            new { Type="Metric Thick Pitch", Name="M10",     D=10.0, P=1.5,  NutD=8.376 },
            new { Type="Metric Thick Pitch", Name="M12",     D=12.0, P=1.75, NutD=10.106 },
            new { Type="Metric Thick Pitch", Name="M16",     D=16.0, P=2.0,  NutD=13.835 },
            new { Type="Metric Thick Pitch", Name="M24",     D=24.0, P=3.0,  NutD=20.752 },
            new { Type="Metric Thin Pitch",  Name="M10x1",   D=10.0, P=1.0,  NutD=8.917 },
            new { Type="Metric Thin Pitch",  Name="M20x1.5", D=20.0, P=1.5,  NutD=18.376 },
            new { Type="Metric Thick Pitch", Name="M48",     D=48.0, P=5.0,  NutD=42.587 }
        };
        for (int k = 0; k < 10; k++)
        {
            CloseAllDocs(catia);
            Thread.Sleep(250);
            var pr = (k == 0) ? presets[0] : (k == 9) ? presets[9] : presets[rng.Next(1, presets.Length - 1)];
            double boltH = Math.Round(pr.D * (2.0 + rng.NextDouble() * 4.0), 1);
            double nutH = Math.Round(pr.D * (0.7 + rng.NextDouble() * 0.4), 1);
            double ang = (k % 3 == 0) ? 0.0 : Math.Round(rng.NextDouble() * 5.0, 1);
            // Clamp taper angle to physically valid cone geometry (matches ValidateBoltNutModule)
            double hIso = (Math.Sqrt(3.0) / 2.0) * pr.P;
            double minTip = (pr.D - pr.NutD) / 2.0 + hIso / 4.0 + 0.25 * pr.P;
            double maxAngDeg = (pr.D / 2.0 > minTip)
                ? Math.Floor((Math.Atan(((pr.D / 2.0) - minTip) / boltH) * 180.0 / Math.PI) * 10.0) / 10.0
                : 0.0;
            if (ang > maxAngDeg) ang = Math.Max(0.0, maxAngDeg);
            string desc = pr.Name + " D=" + pr.D + " P=" + pr.P + " NutD=" + pr.NutD + " H=" + boltH + " NutH=" + nutH + " Ang=" + ang;
            try
            {
                SetCtrl("ComboBoxBultNutType", pr.Type);
                SetCtrl("TextBoxBoltDiameter", pr.D.ToString(System.Globalization.CultureInfo.InvariantCulture));
                SetCtrl("TextBoxBoltPitch", pr.P.ToString(System.Globalization.CultureInfo.InvariantCulture));
                SetCtrl("TextBoxNutDiameter", pr.NutD.ToString(System.Globalization.CultureInfo.InvariantCulture));
                SetCtrl("TextBoxBoltHeight", boltH.ToString(System.Globalization.CultureInfo.InvariantCulture));
                SetCtrl("TextBoxNutHeight", nutH.ToString(System.Globalization.CultureInfo.InvariantCulture));
                SetCtrl("TextBoxAngle", ang.ToString(System.Globalization.CultureInfo.InvariantCulture));
                if (CheckHasErrors("ValidateBoltNut")) { Record("BOLT#" + (k + 1) + ": " + desc, false, "Unexpected validation error"); continue; }
                Stopwatch sw = Stopwatch.StartNew();
                CallStatic("ModuleThreadTap", "BoltNutCreation");
                sw.Stop();
                object doc = Get(catia, "ActiveDocument");
                int nSub = Convert.ToInt32(Get(Get(Get(doc, "Product"), "Products"), "Count"));
                Record("BOLT#" + (k + 1) + ": " + desc, nSub >= 2, "t=" + sw.Elapsed.TotalSeconds.ToString("0.0") + "s sub=" + nSub + " doc=" + Get(doc, "Name"));
            }
            catch (Exception ex)
            {
                Record("BOLT#" + (k + 1) + ": " + desc, false, Unwrap(ex));
            }
        }

        Log("=== PHASE 4 THREAD ON PART GUARDS ===");
        CloseAllDocs(catia);
        SetCtrl("TextBoxPitch", "1.5"); SetCtrl("TextBoxThreadDepth", "10");
        try { CallStatic("ModuleThreadOnPart", "ThreadOnPart"); Record("TOP Guard: No open doc", false, "Did not throw"); }
        catch (Exception ex) { string m = Unwrap(ex); Record("TOP Guard: No open doc", m.Contains("No document is open"), m); }

        Get(Get(catia, "Documents"), "Add", "Product");
        try { CallStatic("ModuleThreadOnPart", "ThreadOnPart"); Record("TOP Guard: Product view", false, "Did not throw"); }
        catch (Exception ex) { string m = Unwrap(ex); Record("TOP Guard: Product view", m.Contains("Product view") && m.Contains("New -> Part"), m); }
        CloseAllDocs(catia);

        Get(Get(catia, "Documents"), "Add", "Part");
        SetCtrl("TextBoxRo1", "");
        try { CallStatic("ModuleThreadOnPart", "ThreadOnPartReverse"); Record("TOP Guard: Reverse without Preview", false, "Did not throw"); }
        catch (Exception ex) { string m = Unwrap(ex); Record("TOP Guard: Reverse without Preview", m.Contains("Preview first"), m); }
        CloseAllDocs(catia);

        try { Call(catia, "Quit"); } catch { }
        Thread.Sleep(1500);
        foreach (var p in Process.GetProcessesByName("CNEXT")) { try { p.Kill(); } catch { } }

        Log("SUMMARY: PASS=" + Pass + " FAIL=" + Fail);
        LogWriter.Close();
        return Fail == 0 ? 0 : 1;
    }
}
