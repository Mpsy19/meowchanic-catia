using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using ComTypes = System.Runtime.InteropServices.ComTypes;

static class TlbAudit
{
    [DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    static extern void LoadTypeLibEx(string file, int regKind, out ComTypes.ITypeLib lib);

    class TlbFunc
    {
        public int Index;
        public int MemId;
        public ComTypes.INVOKEKIND InvKind;
        public string Name;
        public int CParams;
        public bool[] ParamByRef;
        public string[] ParamTypes;
    }

    class TlbInterface
    {
        public string TlbFile;
        public string Name;
        public Guid Guid;
        public ComTypes.TYPEKIND Kind;
        public int CFuncs;
        public List<TlbFunc> Funcs = new List<TlbFunc>();
    }

    class CsSlot
    {
        public int Slot; // vtable slot index starting at 7 (after IDispatch)
        public bool IsGap;
        public int GapSize;
        public int? DispId;
        public string Kind; // get, set, method
        public string Name;
        public string RawParams;
        public bool[] ParamByRef;
        public int Line;
    }

    class CsInterface
    {
        public string File;
        public string Namespace;
        public string Name;
        public Guid Guid;
        public bool HasGuid;
        public bool IsComImport;
        public List<CsSlot> Slots = new List<CsSlot>();
    }

    static string FormatVarType(ComTypes.TYPEDESC td, ComTypes.ITypeInfo ti)
    {
        VarEnum vt = (VarEnum)td.vt;
        if (vt == VarEnum.VT_PTR)
        {
            var inner = (ComTypes.TYPEDESC)Marshal.PtrToStructure(td.lpValue, typeof(ComTypes.TYPEDESC));
            return "PTR(" + FormatVarType(inner, ti) + ")";
        }
        if (vt == VarEnum.VT_USERDEFINED)
        {
            try
            {
                int href = td.lpValue.ToInt32();
                ComTypes.ITypeInfo refTi;
                ti.GetRefTypeInfo(href, out refTi);
                string rname, rdoc, rhelp; int rctx;
                refTi.GetDocumentation(-1, out rname, out rdoc, out rctx, out rhelp);
                return rname;
            }
            catch { return "USERDEF"; }
        }
        if (vt == VarEnum.VT_SAFEARRAY)
        {
            var inner = (ComTypes.TYPEDESC)Marshal.PtrToStructure(td.lpValue, typeof(ComTypes.TYPEDESC));
            return "SAFEARRAY(" + FormatVarType(inner, ti) + ")";
        }
        return vt.ToString();
    }

    static Dictionary<Guid, TlbInterface> LoadAllTlbs(string tlbDir)
    {
        var map = new Dictionary<Guid, TlbInterface>();
        var files = Directory.GetFiles(tlbDir, "*.tlb").OrderBy(f => f).ToList();
        // Put the primary CATIA TLBs first so if duplicated they win cleanly
        foreach (var file in files)
        {
            ComTypes.ITypeLib lib;
            try
            {
                LoadTypeLibEx(file, 2, out lib);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("WARN failed to load " + Path.GetFileName(file) + ": " + ex.Message);
                continue;
            }
            int count = lib.GetTypeInfoCount();
            for (int i = 0; i < count; i++)
            {
                ComTypes.TYPEKIND kind;
                lib.GetTypeInfoType(i, out kind);
                if (kind != ComTypes.TYPEKIND.TKIND_DISPATCH && kind != ComTypes.TYPEKIND.TKIND_INTERFACE)
                    continue;
                ComTypes.ITypeInfo ti;
                lib.GetTypeInfo(i, out ti);
                IntPtr pAttr;
                ti.GetTypeAttr(out pAttr);
                var attr = (ComTypes.TYPEATTR)Marshal.PtrToStructure(pAttr, typeof(ComTypes.TYPEATTR));
                ti.ReleaseTypeAttr(pAttr);
                if (attr.guid == Guid.Empty) continue;
                string name, doc, help; int ctx;
                lib.GetDocumentation(i, out name, out doc, out ctx, out help);

                // Prefer dual interface with more funcs or TKIND_DISPATCH if already seen
                if (map.ContainsKey(attr.guid))
                {
                    if (map[attr.guid].CFuncs >= attr.cFuncs) continue;
                }

                var info = new TlbInterface
                {
                    TlbFile = Path.GetFileName(file),
                    Name = name,
                    Guid = attr.guid,
                    Kind = kind,
                    CFuncs = attr.cFuncs
                };

                int elemDescSize = Marshal.SizeOf(typeof(ComTypes.ELEMDESC));
                for (int f = 0; f < attr.cFuncs; f++)
                {
                    IntPtr pFunc;
                    ti.GetFuncDesc(f, out pFunc);
                    var fd = (ComTypes.FUNCDESC)Marshal.PtrToStructure(pFunc, typeof(ComTypes.FUNCDESC));
                    string fname, fdoc, fhelp; int fctx;
                    ti.GetDocumentation(fd.memid, out fname, out fdoc, out fctx, out fhelp);

                    var pByRef = new bool[fd.cParams];
                    var pTypes = new string[fd.cParams];
                    for (int p = 0; p < fd.cParams; p++)
                    {
                        var ed = (ComTypes.ELEMDESC)Marshal.PtrToStructure(
                            IntPtr.Add(fd.lprgelemdescParam, p * elemDescSize),
                            typeof(ComTypes.ELEMDESC));
                        VarEnum vt = (VarEnum)ed.tdesc.vt;
                        pByRef[p] = (vt == VarEnum.VT_PTR);
                        pTypes[p] = FormatVarType(ed.tdesc, ti);
                    }
                    info.Funcs.Add(new TlbFunc
                    {
                        Index = f,
                        MemId = fd.memid,
                        InvKind = fd.invkind,
                        Name = fname ?? "",
                        CParams = fd.cParams,
                        ParamByRef = pByRef,
                        ParamTypes = pTypes
                    });
                    ti.ReleaseFuncDesc(pFunc);
                }
                map[attr.guid] = info;
            }
        }
        return map;
    }

    static bool[] ParseParamByRef(string rawParams)
    {
        if (string.IsNullOrWhiteSpace(rawParams)) return new bool[0];
        var parts = new List<string>();
        int depth = 0, start = 0;
        for (int i = 0; i < rawParams.Length; i++)
        {
            char c = rawParams[i];
            if (c == '[' || c == '(' || c == '<') depth++;
            else if (c == ']' || c == ')' || c == '>') depth--;
            else if (c == ',' && depth == 0)
            {
                parts.Add(rawParams.Substring(start, i - start).Trim());
                start = i + 1;
            }
        }
        parts.Add(rawParams.Substring(start).Trim());
        return parts.Where(p => p.Length > 0).Select(p =>
            Regex.IsMatch(p, @"(^|[\s\]])(ref|out)\s+")).ToArray();
    }

    static List<CsInterface> ParseEmbeddedInterfaces(string srcRoot)
    {
        var skip = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "SPCATIAV4", "SPCATIAV4.My", "SPCATIAV4.My.Resources", "_global"
        };
        var results = new List<CsInterface>();
        foreach (var dir in Directory.GetDirectories(srcRoot).OrderBy(d => d))
        {
            string ns = Path.GetFileName(dir);
            if (skip.Contains(ns)) continue;
            foreach (var file in Directory.GetFiles(dir, "*.cs").OrderBy(f => f))
            {
                var lines = File.ReadAllLines(file);
                var text = string.Join("\n", lines);
                var mGuid = Regex.Match(text, @"\[Guid\(""([0-9A-Fa-f\-]+)""\)\]");
                var mIf = Regex.Match(text, @"public\s+interface\s+([A-Za-z0-9_]+)");
                if (!mIf.Success) continue; // skip enums/classes

                var cs = new CsInterface
                {
                    File = file,
                    Namespace = ns,
                    Name = mIf.Groups[1].Value,
                    HasGuid = mGuid.Success,
                    Guid = mGuid.Success ? new Guid(mGuid.Groups[1].Value) : Guid.Empty,
                    IsComImport = text.Contains("[ComImport]")
                };

                // Simple line-by-line state machine inside interface body
                int slot = 7; // after IUnknown(3) + IDispatch(4)
                bool inBody = false;
                int braceDepth = 0;
                int? pendingDispId = null;
                bool inProp = false;
                string propName = null;
                int propLine = 0;
                int? propDispId = null;

                for (int i = 0; i < lines.Length; i++)
                {
                    string ln = lines[i].Trim();
                    if (!inBody)
                    {
                        if (Regex.IsMatch(ln, @"public\s+interface\s+" + Regex.Escape(cs.Name) + @"\b"))
                        {
                            inBody = true;
                            if (ln.Contains("{")) braceDepth += ln.Count(c => c == '{') - ln.Count(c => c == '}');
                        }
                        continue;
                    }
                    if (braceDepth == 0 && ln.StartsWith("{"))
                    {
                        braceDepth = 1;
                        continue;
                    }
                    if (inProp)
                    {
                        var mDisp = Regex.Match(ln, @"\[DispId\((\d+)\)\]");
                        if (mDisp.Success) pendingDispId = int.Parse(mDisp.Groups[1].Value);
                        if (Regex.IsMatch(ln, @"\bget\s*;"))
                        {
                            cs.Slots.Add(new CsSlot
                            {
                                Slot = slot++,
                                DispId = pendingDispId ?? propDispId,
                                Kind = "get",
                                Name = propName,
                                ParamByRef = new bool[0],
                                Line = i + 1
                            });
                            pendingDispId = null;
                        }
                        else if (Regex.IsMatch(ln, @"\bset\s*;"))
                        {
                            cs.Slots.Add(new CsSlot
                            {
                                Slot = slot++,
                                DispId = pendingDispId ?? propDispId,
                                Kind = "set",
                                Name = propName,
                                ParamByRef = new bool[] { false },
                                Line = i + 1
                            });
                            pendingDispId = null;
                        }
                        if (ln.Contains("}"))
                        {
                            inProp = false;
                            propName = null;
                            propDispId = null;
                            pendingDispId = null;
                        }
                        continue;
                    }

                    // At interface member level (braceDepth == 1)
                    if (ln.StartsWith("}"))
                    {
                        braceDepth--;
                        if (braceDepth <= 0) break;
                        continue;
                    }

                    var mD = Regex.Match(ln, @"\[DispId\((\d+)\)\]");
                    if (mD.Success)
                    {
                        pendingDispId = int.Parse(mD.Groups[1].Value);
                        continue;
                    }
                    if (ln.StartsWith("[")) continue; // other attributes

                    var mGap = Regex.Match(ln, @"(?:new\s+)?void\s+_VtblGap\d+_(\d+)\s*\(\s*\)\s*;");
                    if (mGap.Success)
                    {
                        int g = int.Parse(mGap.Groups[1].Value);
                        cs.Slots.Add(new CsSlot { Slot = slot, IsGap = true, GapSize = g, Name = "_VtblGap_" + g, Line = i + 1 });
                        slot += g;
                        pendingDispId = null;
                        continue;
                    }

                    // Method declaration
                    var mMeth = Regex.Match(ln, @"^(?:new\s+)?(?:[\w\.<>\[\]]+\s+)+([A-Za-z0-9_]+)\s*\((.*)\)\s*;");
                    if (mMeth.Success)
                    {
                        string mname = mMeth.Groups[1].Value;
                        string rawp = mMeth.Groups[2].Value;
                        string kind = "method";
                        if (mname.StartsWith("get_")) kind = "get";
                        else if (mname.StartsWith("set_")) kind = "set";
                        cs.Slots.Add(new CsSlot
                        {
                            Slot = slot++,
                            DispId = pendingDispId,
                            Kind = kind,
                            Name = mname,
                            RawParams = rawp,
                            ParamByRef = ParseParamByRef(rawp),
                            Line = i + 1
                        });
                        pendingDispId = null;
                        continue;
                    }

                    // Property header (no semicolon, no parens)
                    var mProp = Regex.Match(ln, @"^(?:new\s+)?(?:[\w\.<>\[\]]+\s+)+([A-Za-z0-9_]+)$");
                    if (mProp.Success)
                    {
                        propName = mProp.Groups[1].Value;
                        propDispId = pendingDispId;
                        propLine = i + 1;
                        pendingDispId = null;
                        continue;
                    }
                    // Indexer property: e.g. string this[int x]
                    var mIdx = Regex.Match(ln, @"^(?:new\s+)?(?:[\w\.<>\[\]]+\s+)+this\s*\[(.*)\]$");
                    if (mIdx.Success)
                    {
                        propName = "this[]";
                        propDispId = pendingDispId;
                        propLine = i + 1;
                        pendingDispId = null;
                        continue;
                    }
                    if (ln == "{" && propName != null)
                    {
                        inProp = true;
                        continue;
                    }
                }
                results.Add(cs);
            }
        }
        return results;
    }

    static bool MatchesName(CsSlot cs, TlbFunc tf)
    {
        string cname = cs.Name;
        if (cname.StartsWith("get_") && cs.Kind == "get") cname = cname.Substring(4);
        if (cname.StartsWith("set_") && cs.Kind == "set") cname = cname.Substring(4);
        if (cname == "this[]") return true;
        return string.Equals(cname, tf.Name, StringComparison.OrdinalIgnoreCase);
    }

    static bool MatchesInvKind(CsSlot cs, TlbFunc tf)
    {
        if (cs.Kind == "get") return tf.InvKind == ComTypes.INVOKEKIND.INVOKE_PROPERTYGET;
        if (cs.Kind == "set") return tf.InvKind == ComTypes.INVOKEKIND.INVOKE_PROPERTYPUT || tf.InvKind == ComTypes.INVOKEKIND.INVOKE_PROPERTYPUTREF;
        return tf.InvKind == ComTypes.INVOKEKIND.INVOKE_FUNC;
    }

    static void Main(string[] args)
    {
        string tlbDir = args.Length > 0 ? args[0] : @"C:\Program Files (x86)\Dassault Systemes\B21\intel_a\code\bin";
        string srcRoot = args.Length > 1 ? args[1] : Path.Combine(Environment.CurrentDirectory, "work", "decompiled", "src");

        Console.WriteLine("Loading B21 TLBs from: " + tlbDir);
        var tlbs = LoadAllTlbs(tlbDir);
        Console.WriteLine("Loaded " + tlbs.Count + " unique interface GUIDs from B21 TLBs.");

        var csList = ParseEmbeddedInterfaces(srcRoot);
        Console.WriteLine("Parsed " + csList.Count + " embedded C# COM interfaces from: " + srcRoot);
        Console.WriteLine();

        int okCount = 0, mismatchCount = 0, missingGuidCount = 0, notInTlbCount = 0, byRefIssueCount = 0;
        var mismatched = new List<string>();
        var byRefIssues = new List<string>();
        var missing = new List<string>();

        foreach (var cs in csList)
        {
            if (!cs.IsComImport || !cs.HasGuid)
            {
                missingGuidCount++;
                continue;
            }
            if (!tlbs.ContainsKey(cs.Guid))
            {
                notInTlbCount++;
                missing.Add(cs.Namespace + "." + cs.Name + " (" + cs.Guid + ")");
                continue;
            }
            var ti = tlbs[cs.Guid];
            var memberSlots = cs.Slots.Where(s => !s.IsGap).ToList();
            var issues = new List<string>();
            var refIssues = new List<string>();

            foreach (var ms in memberSlots)
            {
                if (ms.Slot >= ti.CFuncs)
                {
                    issues.Add(string.Format("  OOB slot={0} >= B21 cFuncs={1}: {2} {3} (cs DispId={4})", ms.Slot, ti.CFuncs, ms.Kind, ms.Name, ms.DispId));
                    continue;
                }
                var tf = ti.Funcs[ms.Slot];
                bool dispOk = !ms.DispId.HasValue || ms.DispId.Value == tf.MemId;
                bool nameOk = MatchesName(ms, tf);
                bool kindOk = MatchesInvKind(ms, tf);
                if (!dispOk || !nameOk || !kindOk)
                {
                    issues.Add(string.Format("  SLOT {0}: CS({1} {2} disp={3}) != B21({4} {5} disp={6})",
                        ms.Slot, ms.Kind, ms.Name, ms.DispId, tf.InvKind, tf.Name, tf.MemId));
                }
                else
                {
                    // Check ByRef parameter differences on declared methods (setters as props don't show ref in C# prop syntax)
                    if (ms.Kind == "method" || ms.Name.StartsWith("set_") || ms.Name.StartsWith("get_"))
                    {
                        if (ms.ParamByRef.Length == tf.CParams)
                        {
                            for (int p = 0; p < tf.CParams; p++)
                            {
                                bool tlbPtr = tf.ParamByRef[p];
                                // Note: interface pointers (VT_PTR to USERDEFINED), BSTR* (VT_PTR to VT_BSTR)
                                string pt = tf.ParamTypes[p];
                                // A parameter of type PTR(IFoo) is a COM interface passed by value (1 ptr). PTR(PTR(IFoo)) is ByRef.
                                // A parameter of type PTR(VT_BSTR) is ByRef BSTR!
                                bool tlbIsByRef = false;
                                if (tlbPtr)
                                {
                                    if (pt.StartsWith("PTR(PTR(")) tlbIsByRef = true;
                                    else if (pt == "PTR(VT_BSTR)" || pt == "PTR(VT_I4)" || pt == "PTR(VT_R8)" || pt == "PTR(VT_BOOL)" || pt == "PTR(VT_VARIANT)" || pt == "PTR(VT_I2)" || pt == "PTR(VT_R4)") tlbIsByRef = true;
                                }
                                if (tlbIsByRef != ms.ParamByRef[p])
                                {
                                    refIssues.Add(string.Format("  BYREF slot={0} {1} param[{2}]: CS ref={3}, B21={4}",
                                        ms.Slot, ms.Name, p, ms.ParamByRef[p], pt));
                                }
                            }
                        }
                    }
                    // Also flag property setters where B21 expects PTR(VT_BSTR) etc.
                    if (ms.Kind == "set" && !ms.Name.StartsWith("set_") && tf.CParams >= 1)
                    {
                        string pt = tf.ParamTypes[0];
                        if (pt == "PTR(VT_BSTR)" || pt == "PTR(VT_I4)" || pt == "PTR(VT_R8)" || pt == "PTR(VT_BOOL)" || pt == "PTR(VT_VARIANT)" || pt.StartsWith("PTR(PTR("))
                        {
                            refIssues.Add(string.Format("  PROP-SET BYREF slot={0} {1}: C# prop setter passes by value, B21={2}",
                                ms.Slot, ms.Name, pt));
                        }
                    }
                }
            }

            if (issues.Count > 0)
            {
                mismatchCount++;
                mismatched.Add(string.Format("MISMATCH {0}.{1} (TLB={2}, guid={3}, B21 cFuncs={4}, declared={5}, issues={6})\n{7}",
                    cs.Namespace, cs.Name, ti.TlbFile, cs.Guid, ti.CFuncs, memberSlots.Count, issues.Count, string.Join("\n", issues)));
            }
            else
            {
                okCount++;
            }
            if (refIssues.Count > 0)
            {
                byRefIssueCount++;
                byRefIssues.Add(string.Format("BYREF {0}.{1} (TLB={2}, guid={3})\n{4}",
                    cs.Namespace, cs.Name, ti.TlbFile, cs.Guid, string.Join("\n", refIssues)));
            }
        }

        Console.WriteLine("SUMMARY:");
        Console.WriteLine("  OK (slot+dispId+name+kind match): " + okCount);
        Console.WriteLine("  MISMATCHED (vtable/DispId/OOB):   " + mismatchCount);
        Console.WriteLine("  BYREF mismatches (on matched):    " + byRefIssueCount);
        Console.WriteLine("  Not in B21 TLBs:                  " + notInTlbCount);
        Console.WriteLine("  No GUID / non-ComImport:          " + missingGuidCount);
        Console.WriteLine();
        if (mismatched.Count > 0)
        {
            Console.WriteLine("=== VTABLE / DISPID MISMATCHES ===");
            foreach (var m in mismatched) Console.WriteLine(m);
            Console.WriteLine();
        }
        if (byRefIssues.Count > 0)
        {
            Console.WriteLine("=== BYREF SIGNATURE MISMATCHES ===");
            foreach (var b in byRefIssues) Console.WriteLine(b);
            Console.WriteLine();
        }
        if (missing.Count > 0)
        {
            Console.WriteLine("=== NOT FOUND IN B21 TLBs ===");
            foreach (var x in missing) Console.WriteLine("  " + x);
        }
    }
}
