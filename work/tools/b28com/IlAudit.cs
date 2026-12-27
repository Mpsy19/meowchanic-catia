using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;

class IlAudit
{
    static Dictionary<ushort, OpCode> _ops;
    static Dictionary<string, HashSet<string>> _targets;

    static void InitOps()
    {
        _ops = new Dictionary<ushort, OpCode>();
        foreach (FieldInfo f in typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (f.FieldType != typeof(OpCode)) continue;
            OpCode op = (OpCode)f.GetValue(null);
            _ops[(ushort)op.Value] = op;
        }
    }

    static void InitTargets()
    {
        _targets = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        _targets["INFITF.Application"] = new HashSet<string> { "get_SystemConfiguration", "get_RefreshDisplay", "set_RefreshDisplay", "get_HSOSynchronized", "set_HSOSynchronized" };
        _targets["DRAFTINGITF.DrawingText"] = new HashSet<string> { "SetFontSize", "SetFontName" };
        _targets["DRAFTINGITF.DrawingView"] = new HashSet<string> {
            "get_x", "set_x", "get_y", "set_y", "get_Scale", "set_Scale",
            "get_GenerativeBehavior", "get_GenerativeLinks", "Activate" };
        _targets["HybridShapeTypeLib.HybridShapeCircle2PointsRad"] = new HashSet<string> { "SetLimitation" };
        _targets["HybridShapeTypeLib.HybridShapeCircleCtrPt"] = new HashSet<string> { "SetLimitation", "get_StartAngle", "get_EndAngle" };
        _targets["HybridShapeTypeLib.HybridShapeCircleCtrRad"] = new HashSet<string> { "SetLimitation" };
        _targets["HybridShapeTypeLib.HybridShapeCircleBitangentRadius"] = new HashSet<string> {
            "SetLimitation", "get_DiscriminationIndex", "set_DiscriminationIndex", "get_BeginOfCircle", "set_BeginOfCircle",
            "get_TangentOrientation1", "set_TangentOrientation1", "get_TangentOrientation2", "set_TangentOrientation2",
            "get_TrimMode", "set_TrimMode" };
        _targets["HybridShapeTypeLib.HybridShapeExtrapol"] = new HashSet<string> {
            "get_Length", "get_LimitType", "set_LimitType", "get_ContinuityType", "set_ContinuityType",
            "get_BorderType", "set_BorderType", "SetAssemble", "get_PropagationMode", "set_PropagationMode",
            "get_ExtendEdgesMode", "set_ExtendEdgesMode", "get_ConstantLengthMode", "set_ConstantLengthMode" };
        _targets["HybridShapeTypeLib.HybridShapeFill"] = new HashSet<string> { "get_Continuity", "set_Continuity", "AddBound" };
        _targets["HybridShapeTypeLib.HybridShapeFactory"] = new HashSet<string> { "GSMVisibility" };
    }

    class Ins
    {
        public int Offset;
        public OpCode Op;
        public int Token;
        public string Operand;
        public MethodBase ResolvedMethod;
        public int LocalIndex = -1;
    }

    static int LocalIndexOf(Ins i)
    {
        string n = i.Op.Name;
        if (!n.StartsWith("ldloc") && !n.StartsWith("stloc")) return -1;
        if (n == "ldloc.0" || n == "stloc.0") return 0;
        if (n == "ldloc.1" || n == "stloc.1") return 1;
        if (n == "ldloc.2" || n == "stloc.2") return 2;
        if (n == "ldloc.3" || n == "stloc.3") return 3;
        int v;
        if (int.TryParse(i.Operand, out v)) return v;
        return -1;
    }

    static string LocalTypeName(MethodBody body, int idx)
    {
        if (body == null || idx < 0 || idx >= body.LocalVariables.Count) return "?";
        return body.LocalVariables[idx].LocalType.FullName;
    }

    static string FormatIns(Ins i, Module module, Type[] targs, Type[] margs, MethodBody body)
    {
        string opnd = i.Operand ?? "";
        if (i.ResolvedMethod != null)
        {
            opnd = i.ResolvedMethod.DeclaringType.FullName + "::" + i.ResolvedMethod.Name;
        }
        int li = LocalIndexOf(i);
        if (li >= 0) opnd = string.Format("{0} [{1}]", li, LocalTypeName(body, li));
        return string.Format("IL_{0:X4}: {1} {2}", i.Offset, i.Op.Name, opnd).TrimEnd();
    }

    static List<Ins> Decode(byte[] il, Module module, Type[] targs, Type[] margs)
    {
        var list = new List<Ins>();
        int p = 0;
        while (p < il.Length)
        {
            int off = p;
            ushort v = il[p++];
            if (v == 0xFE) v = (ushort)(0xFE00 | il[p++]);
            OpCode op;
            if (!_ops.TryGetValue(v, out op)) { list.Add(new Ins { Offset = off, Op = OpCodes.Nop, Operand = "??" }); break; }
            var ins = new Ins { Offset = off, Op = op };
            switch (op.OperandType)
            {
                case OperandType.InlineNone: break;
                case OperandType.ShortInlineBrTarget: ins.Operand = ((sbyte)il[p]).ToString(); p += 1; break;
                case OperandType.InlineBrTarget: ins.Operand = BitConverter.ToInt32(il, p).ToString(); p += 4; break;
                case OperandType.ShortInlineI: ins.Operand = ((sbyte)il[p]).ToString(); p += 1; break;
                case OperandType.InlineI: ins.Operand = BitConverter.ToInt32(il, p).ToString(); p += 4; break;
                case OperandType.InlineI8: ins.Operand = BitConverter.ToInt64(il, p).ToString(); p += 8; break;
                case OperandType.ShortInlineR: ins.Operand = BitConverter.ToSingle(il, p).ToString(); p += 4; break;
                case OperandType.InlineR: ins.Operand = BitConverter.ToDouble(il, p).ToString(); p += 8; break;
                case OperandType.ShortInlineVar: ins.Operand = il[p].ToString(); p += 1; break;
                case OperandType.InlineVar: ins.Operand = BitConverter.ToUInt16(il, p).ToString(); p += 2; break;
                case OperandType.InlineString:
                    {
                        int tok = BitConverter.ToInt32(il, p); p += 4; ins.Token = tok;
                        try { ins.Operand = "\"" + module.ResolveString(tok) + "\""; } catch { ins.Operand = "str(0x" + tok.ToString("X8") + ")"; }
                        break;
                    }
                case OperandType.InlineSig:
                    { int tok = BitConverter.ToInt32(il, p); p += 4; ins.Token = tok; break; }
                case OperandType.InlineMethod:
                case OperandType.InlineField:
                case OperandType.InlineType:
                case OperandType.InlineTok:
                    {
                        int tok = BitConverter.ToInt32(il, p); p += 4; ins.Token = tok;
                        try
                        {
                            MemberInfo mi = module.ResolveMember(tok, targs, margs);
                            if (mi != null)
                            {
                                if (mi is MethodBase) { ins.ResolvedMethod = (MethodBase)mi; ins.Operand = mi.DeclaringType.FullName + "::" + mi.Name; }
                                else ins.Operand = mi.DeclaringType.FullName + "::" + mi.Name;
                            }
                            else ins.Operand = "tok(0x" + tok.ToString("X8") + ")";
                        }
                        catch (Exception ex) { ins.Operand = "tok(0x" + tok.ToString("X8") + "):" + ex.GetType().Name; }
                        break;
                    }
                case OperandType.InlineSwitch:
                    {
                        int n = BitConverter.ToInt32(il, p); p += 4 + 4 * n; ins.Operand = "switch[" + n + "]"; break;
                    }
                default:
                    ins.Operand = "?"; break;
            }
            ins.LocalIndex = LocalIndexOf(ins);
            list.Add(ins);
        }
        return list;
    }

    static int Main(string[] args)
    {
        if (args.Length < 2) { Console.Error.WriteLine("usage: IlAudit <assembly.exe> <out.txt>"); return 2; }
        InitOps();
        InitTargets();
        var sbDetail = new StringBuilder();
        Assembly asm = Assembly.LoadFrom(Path.GetFullPath(args[0]));
        Type[] types;
        try { types = asm.GetTypes(); }
        catch (ReflectionTypeLoadException ex) { types = ex.Types.Where(t => t != null).ToArray(); }
        int scannedMethods = 0, totalHits = 0;
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var files = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
        var gsmDetails = new List<string>();
        var gsmReceiverTypes = new Dictionary<string, int>(StringComparer.Ordinal);
        var allLoc = new List<string>();

        foreach (Type t in types)
        {
            if (t == null || t.IsInterface) continue;
            MethodBase[] methods;
            try { methods = t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly).Cast<MethodBase>().Concat(t.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)).ToArray(); }
            catch { continue; }
            foreach (MethodBase m in methods)
            {
                MethodBody body;
                byte[] il;
                try { body = m.GetMethodBody(); if (body == null) continue; il = body.GetILAsByteArray(); if (il == null) continue; } catch { continue; }
                scannedMethods++;
                Type[] targs = t.IsGenericType ? t.GetGenericArguments() : new Type[0];
                Type[] margs = m.IsGenericMethod ? m.GetGenericArguments() : new Type[0];
                List<Ins> insList;
                try { insList = Decode(il, asm.ManifestModule, targs, margs); } catch { continue; }
                for (int i = 0; i < insList.Count; i++)
                {
                    Ins ins = insList[i];
                    if (ins.Op != OpCodes.Call && ins.Op != OpCodes.Callvirt) continue;
                    MethodBase target = ins.ResolvedMethod;
                    if (target == null || target.DeclaringType == null) continue;
                    string decl = target.DeclaringType.FullName;
                    HashSet<string> names;
                    if (!_targets.TryGetValue(decl, out names)) continue;
                    if (!names.Contains(target.Name)) continue;
                    totalHits++;
                    string key = decl.Replace("HybridShapeTypeLib.", "") + "." + target.Name;
                    int c; counts.TryGetValue(key, out c); counts[key] = c + 1;
                    HashSet<string> fs; if (!files.TryGetValue(key, out fs)) { fs = new HashSet<string>(); files[key] = fs; }
                    string loc = m.DeclaringType.FullName + "." + m.Name;
                    fs.Add(loc);
                    sbDetail.AppendLine(string.Format("LOC {0} @ IL_{1:X4} token=0x{2:X8} {3} {4}::{5}", loc, ins.Offset, ins.Token, ins.Op.Name, decl, target.Name));
                    allLoc.Add(string.Format("{0} :: {1} :: {2} :: IL_{3:X4} :: token=0x{4:X8} :: {5}", key, loc, ins.Op.Name, ins.Offset, ins.Token, decl + "::" + target.Name));
                    if (decl == "HybridShapeTypeLib.HybridShapeFactory" && target.Name == "GSMVisibility")
                    {
                        // inspect receiver: scan backwards for the first ldloc/ldfld/ldarg that produces this arg (first of 2 args)
                        // IL: receiver; arg1 Reference; arg2 int; callvirt. Reconstruct backwards by simple last-three stack producers is complex;
                        // record local/field of the last ldloc/ldfld before a 'ldc.i4' or 'ldnull' or 'ldloc'(Reference) arg.
                        string receiverDesc = "<unresolved>";
                        // Walk backward: find instructions that write stack slots. For these call sites the pattern is:
                        //   ldloc/ldfld/ldarg (receiver) ; ldloc/ldfld/ldnull (Reference arg) ; ldc.i4* (int arg) ; callvirt
                        var argsDesc = new List<string>();
                        int j = i - 1;
                        while (j >= 0 && argsDesc.Count < 3)
                        {
                            Ins p = insList[j];
                            string pn = p.Op.Name;
                            if (pn.StartsWith("ldc.i4") || pn == "ldnull" || pn.StartsWith("ldloc") || pn.StartsWith("ldfld") || pn.StartsWith("ldarg") || pn.StartsWith("ldsfld"))
                            {
                                string d = FormatIns(p, asm.ManifestModule, targs, margs, body);
                                if (pn.StartsWith("ldfld") && p.ResolvedMethod == null && p.Operand != null) d += " [field]";
                                argsDesc.Add(d);
                                j--;
                                // one producer per arg; skip non-stack-affecting ops like nop/ldc for arg values
                                if (pn.StartsWith("ldc.i4") || pn == "ldnull") break; // int arg found, keep scanning up to receiver
                            }
                            else j--;
                        }
                        // receiver is the 3rd producer from top: top is int arg, then Reference arg, then receiver.
                        // argsDesc currently holds int arg then Reference arg (then maybe receiver if 3 items collected)
                        var topProducers = new List<string>();
                        for (int k = i - 1; k >= Math.Max(0, i - 12) && topProducers.Count < 3; k--)
                        {
                            Ins p = insList[k];
                            string pn = p.Op.Name;
                            if (pn.StartsWith("ldc.i4") || pn == "ldnull" || pn.StartsWith("ldloc") || pn.StartsWith("ldfld") || pn.StartsWith("ldarg") || pn.StartsWith("ldsfld"))
                                topProducers.Add(FormatIns(p, asm.ManifestModule, targs, margs, body));
                            else if (pn.StartsWith("castclass") || pn == "nop") continue;
                            else if (pn == "dup" || pn.StartsWith("stloc") || pn.StartsWith("br") || pn.StartsWith("ble") || pn.StartsWith("bge") || pn.StartsWith("bne") || pn.StartsWith("beq") || pn == "ret") break;
                        }
                        if (topProducers.Count >= 3) receiverDesc = topProducers[2];
                        string rtype = "unknown";
                        int lb = receiverDesc.IndexOf('[');
                        int rb = receiverDesc.IndexOf(']');
                        if (receiverDesc.StartsWith("IL_") && lb > 0 && rb > lb) rtype = receiverDesc.Substring(lb + 1, rb - lb - 1);
                        else if (receiverDesc.IndexOf("::") > 0 && receiverDesc.Contains("ldfld")) rtype = receiverDesc.Substring(0, receiverDesc.IndexOf("::"));
                        int rc; gsmReceiverTypes.TryGetValue(rtype, out rc); gsmReceiverTypes[rtype] = rc + 1;

                        var ctx = new StringBuilder();
                        ctx.AppendLine(string.Format("--- GSMVisibility call in {0} at IL_{1:X4} token=0x{2:X8} receiver={3} ---", loc, ins.Offset, ins.Token, receiverDesc));
                        int from = Math.Max(0, i - 7);
                        for (int k = from; k < i; k++) ctx.AppendLine("  " + FormatIns(insList[k], asm.ManifestModule, targs, margs, body));
                        ctx.AppendLine("> " + FormatIns(ins, asm.ManifestModule, targs, margs, body));
                        for (int k = i + 1; k < Math.Min(insList.Count, i + 2); k++) ctx.AppendLine("  " + FormatIns(insList[k], asm.ManifestModule, targs, margs, body));
                        gsmDetails.Add(ctx.ToString());
                    }
                }
            }
        }

        sbDetail.Insert(0, string.Format("Assembly: {0}\nSHA256: {1}\nScanned methods with IL: {2}\nTyped drifted-member call sites: {3}\n\n",
            Path.GetFullPath(args[0]), Sha256(Path.GetFullPath(args[0])), scannedMethods, totalHits));
        sbDetail.AppendLine();
        sbDetail.AppendLine("=== GSMVisibility receiver local/field types ===");
        foreach (var kv in gsmReceiverTypes.OrderByDescending(k => k.Value)) sbDetail.AppendLine(kv.Value + "\t" + kv.Key);
        sbDetail.AppendLine();
        sbDetail.AppendLine("=== ALL HITS (machine-readable) ===");
        foreach (string s in allLoc) sbDetail.AppendLine(s);

        var sb = new StringBuilder();
        sb.AppendLine("COMPILED IL AUDIT - TYPED CALL SITES ON THE 10 B28-DRIFTED INTERFACES (+ GSMVisibility)");
        sb.AppendLine("Assembly: " + Path.GetFullPath(args[0]));
        sb.AppendLine("SHA256: " + Sha256(Path.GetFullPath(args[0])));
        sb.AppendLine("Scanned methods with IL: " + scannedMethods);
        sb.AppendLine("Total typed call-site instructions: " + totalHits);
        sb.AppendLine();
        foreach (var kv in counts.OrderByDescending(k => k.Value).ThenBy(k => k.Key))
        {
            sb.AppendLine(string.Format("{0} : {1} call-site instruction(s) in {2} method(s)", kv.Key, kv.Value, files[kv.Key].Count));
        }
        sb.AppendLine();
        sb.AppendLine("GSMVisibility typed call count: " + gsmDetails.Count);
        sb.AppendLine("GSMVisibility receiver types:");
        foreach (var kv in gsmReceiverTypes.OrderByDescending(k => k.Value)) sb.AppendLine("  " + kv.Value + "\t" + kv.Key);
        if (gsmDetails.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine("===== GSMVisibility IL CONTEXT (first 12 typed calls) =====");
            foreach (string s in gsmDetails.Take(12)) sb.AppendLine(s);
        }
        File.WriteAllText(args[1], sbDetail.ToString(), new UTF8Encoding(false));
        Console.Write(sb.ToString());
        return 0;
    }

    static string Sha256(string path)
    {
        using (var sha = System.Security.Cryptography.SHA256.Create())
        using (var fs = File.OpenRead(path))
            return BitConverter.ToString(sha.ComputeHash(fs)).Replace("-", "");
    }
}
