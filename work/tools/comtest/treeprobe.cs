using System;
using System.Reflection;
using System.Runtime.InteropServices;
class P {
  static BindingFlags G = BindingFlags.GetProperty;
  static BindingFlags I = BindingFlags.InvokeMethod;
  static object Get(object o, string name, params object[] a) { try { return o.GetType().InvokeMember(name, G, null, o, a); } catch (Exception e) { throw new Exception(name + ": " + (e.InnerException != null ? e.InnerException.Message : e.Message)); } }
  static object Call(object o, string name, params object[] a) { return o.GetType().InvokeMember(name, I, null, o, a); }
  static string N(object o) { try { return Convert.ToString(Get(o, "Name")); } catch { return "?"; } }
  static void DumpCollection(object coll, string label, int max) {
    if (coll == null) return;
    int n = 0; try { n = Convert.ToInt32(Get(coll, "Count")); } catch {}
    Console.WriteLine(label + " (" + n + "):");
    for (int i = 1; i <= Math.Min(n, max); i++) {
      try { object x = Call(coll, "Item", i); Console.WriteLine("  [" + i + "] " + N(x)); } catch (Exception e) { Console.WriteLine("  [" + i + "] ERR " + e.Message); }
    }
  }
  static void Main(string[] args) {
    try {
      object app = Marshal.GetActiveObject("CATIA.Application");
      object docs = Get(app, "Documents");
      int n = Convert.ToInt32(Get(docs, "Count"));
      Console.WriteLine("Docs.Count=" + n);
      for (int i = 1; i <= n; i++) { object d = Call(docs, "Item", i); Console.WriteLine("  doc[" + i + "] " + N(d)); }
      object doc = Get(app, "ActiveDocument");
      Console.WriteLine("ActiveDoc=" + N(doc));
      object part = null; try { part = Get(doc, "Part"); } catch { Console.WriteLine("No Part on active doc"); return; }
      object main = Get(part, "MainBody");
      Console.WriteLine("MainBody=" + N(main));
      DumpCollection(Get(main, "HybridShapes"), "MainBody.HybridShapes", 80);
      DumpCollection(Get(main, "Shapes"), "MainBody.Shapes", 40);
      DumpCollection(Get(part, "HybridBodies"), "Part.HybridBodies", 40);
      int hbCount = 0; try { hbCount = Convert.ToInt32(Get(Get(part, "HybridBodies"), "Count")); } catch {}
      object hbs = Get(part, "HybridBodies");
      for (int i = 1; i <= hbCount; i++) {
        try {
          object hb = Call(hbs, "Item", i);
          Console.WriteLine(" HybridBody[" + i + "] = " + N(hb));
          DumpCollection(Get(hb, "HybridShapes"), "  .HybridShapes", 80);
        } catch (Exception e) { Console.WriteLine("  err " + e.Message); }
      }
      object parms = Get(part, "Parameters"); int pc = Convert.ToInt32(Get(parms, "Count"));
      Console.WriteLine("Parameters (" + pc + "):");
      for (int i = 1; i <= Math.Min(pc, 120); i++) { try { Console.WriteLine("  p[" + i + "] " + N(Call(parms, "Item", i))); } catch {} }
      try { object rels = Get(part, "Relations"); int rc = Convert.ToInt32(Get(rels, "Count")); Console.WriteLine("Relations (" + rc + "):"); for (int i = 1; i <= Math.Min(rc, 80); i++) { try { Console.WriteLine("  r[" + i + "] " + N(Call(rels, "Item", i))); } catch {} } } catch {}
    } catch (Exception e) { Console.WriteLine("ERR: " + e); }
  }
}
