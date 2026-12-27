using System;
using System.Runtime.InteropServices;
class P {
  static void Main() {
    dynamic app = Marshal.GetActiveObject("CATIA.Application");
    Console.WriteLine("Caption: " + app.Caption);
    Console.WriteLine("Docs.Count: " + app.Documents.Count);
    for (int i = 1; i <= app.Documents.Count; i++) {
      dynamic d = app.Documents.Item(i);
      Console.WriteLine("  doc[{0}] Name={1} FullName={2} Type={3}", i, d.Name, d.FullName, d.Type);
    }
    dynamic doc = app.ActiveDocument;
    Console.WriteLine("ActiveDoc: " + doc.Name + " / " + doc.FullName);
    try {
      dynamic part = doc.Part;
      Console.WriteLine("Part OK: " + part.Name);
      dynamic bodies = part.Bodies;
      Console.WriteLine("Bodies Count: " + bodies.Count);
      for (int i = 1; i <= bodies.Count; i++) { dynamic b = bodies.Item(i); Console.WriteLine("  body[{0}] = {1}", i, b.Name); }
      try { dynamic b2 = bodies.Item("PartBody"); Console.WriteLine("Item('PartBody') OK: " + b2.Name); } catch (Exception e) { Console.WriteLine("Item('PartBody') ERR: " + e.Message); }
      try { object b3 = bodies.Item(ref (new object[]{1})[0]); Console.WriteLine("Item((object)1) OK"); } catch (Exception e) { Console.WriteLine("Item(object 1) ERR: " + e.Message); }
      Console.WriteLine("Parameters count: " + part.Parameters.Count);
      for (int i = 1; i <= Math.Min(part.Parameters.Count, 30); i++) { try { dynamic p = part.Parameters.Item(i); Console.WriteLine("  param[{0}] = {1}", i, p.Name); } catch (Exception e) { Console.WriteLine("  param err " + e.Message); } }
      Console.WriteLine("HybridBodies count: " + part.HybridBodies.Count);
    } catch (Exception e) { Console.WriteLine("Part ERR: " + e); }
  }
}
