using System;
using System.Reflection;
using System.Runtime.InteropServices;

class GeoProbe {
  static BindingFlags G = BindingFlags.GetProperty;
  static BindingFlags I = BindingFlags.InvokeMethod;
  static Exception Root(Exception e) { while (e.InnerException != null) e = e.InnerException; return e; }
  static object Get(object o, string name, params object[] a) { return o.GetType().InvokeMember(name, G, null, o, a); }
  static object Call(object o, string name, params object[] a) { return o.GetType().InvokeMember(name, I, null, o, a); }
  static string N(object o) { try { return Convert.ToString(Get(o, "Name")); } catch { return "?"; } }
  static string Fmt(object v) {
    if (v == null) return "null";
    if (v is double) return ((double)v).ToString("G17", System.Globalization.CultureInfo.InvariantCulture);
    if (v is float) return ((float)v).ToString("G9", System.Globalization.CultureInfo.InvariantCulture);
    return Convert.ToString(v);
  }
  static void ShowMeasure(object wb, object target, string label) {
    try {
      object mes = Call(wb, "GetMeasurable", target);
      string[] props = new string[] { "GeometryName", "Volume", "Area", "Perimeter", "Length", "Radius", "Angle" };
      Console.Write(label + ":");
      foreach (string p in props) {
        try { Console.Write(" " + p + "=" + Fmt(Get(mes, p))); }
        catch (Exception e) { Console.Write(" " + p + "=ERR"); }
      }
      try {
        object cog = Array.CreateInstance(typeof(double), 3);
        Call(mes, "GetCOG", cog);
        double[] c = (double[])cog;
        Console.Write(" COG=(" + Fmt(c[0]) + "," + Fmt(c[1]) + "," + Fmt(c[2]) + ")");
      } catch (Exception e) { Console.Write(" COG=ERR(" + Root(e).Message + ")"); }
      Console.WriteLine();
    } catch (Exception e) {
      Console.WriteLine(label + ": GetMeasurable ERR " + Root(e).Message);
    }
  }
  static void Main(string[] args) {
    try {
      object app = Marshal.GetActiveObject("CATIA.Application");
      object doc = Get(app, "ActiveDocument");
      Console.WriteLine("ActiveDoc=" + N(doc));
      Console.WriteLine("DocFullName=" + Get(doc, "FullName"));
      object part = Get(doc, "Part");
      Console.WriteLine("Part=" + N(part));
      try { Call(part, "Update"); Console.WriteLine("Part.Update OK"); }
      catch (Exception e) { Console.WriteLine("Part.Update ERR: " + Root(e).Message); }

      string[] wbNames = new string[] { "SPAWorkbench", "PartDesignWorkbench" };
      object wb = null;
      foreach (string wn in wbNames) {
        try {
          object w = Call(doc, "GetWorkbench", wn);
          Console.WriteLine("GetWorkbench(" + wn + ")=" + (w == null ? "null" : "OK"));
          if (w != null && wn == "SPAWorkbench") wb = w;
        } catch (Exception e) { Console.WriteLine("GetWorkbench(" + wn + ") ERR: " + Root(e).Message); }
      }
      if (wb == null) { Console.WriteLine("No SPAWorkbench"); return; }

      object main = Get(part, "MainBody");
      Console.WriteLine("MainBody=" + N(main));
      ShowMeasure(wb, main, "MainBody");
      ShowMeasure(wb, part, "Part");

      object shapes = Get(main, "Shapes");
      int sc = Convert.ToInt32(Get(shapes, "Count"));
      Console.WriteLine("Shapes.Count=" + sc);
      for (int i = 1; i <= sc; i++) {
        object sh = Call(shapes, "Item", i);
        ShowMeasure(wb, sh, "Shape[" + i + "] " + N(sh));
      }
      object hs = Get(main, "HybridShapes");
      int hc = Convert.ToInt32(Get(hs, "Count"));
      Console.WriteLine("HybridShapes.Count=" + hc);
      for (int i = 1; i <= hc; i++) {
        object sh = Call(hs, "Item", i);
        ShowMeasure(wb, sh, "HShape[" + i + "] " + N(sh));
      }

      // Export STEP for external validation
      string stepPath = args.Length > 0 ? args[0] : System.IO.Path.Combine(Environment.CurrentDirectory, "output.stp");
      string format = "stp";
      try {
        Call(doc, "ExportData", stepPath, format);
        Console.WriteLine("ExportData OK -> " + stepPath);
      } catch (Exception e) { Console.WriteLine("ExportData ERR: " + Root(e).Message); }
    } catch (Exception e) { Console.WriteLine("ERR: " + Root(e)); }
  }
}
