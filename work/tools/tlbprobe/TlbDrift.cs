using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using ComTypes = System.Runtime.InteropServices.ComTypes;

static class TlbDrift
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
        public string ReturnType;
        public ComTypes.ELEMDESC[] ParamDescs;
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
        public string[] ParamTypes;
        public string ReturnType;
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
                // On 64-bit, the HREFTYPE union sits in the low 32 bits; the upper half may be garbage.
                int href = unchecked((int)(td.lpValue.ToInt64() & 0xFFFFFFFFL));
                ComTypes.ITypeInfo refTi;
                ti.GetRefTypeInfo(href, out refTi);
                string rname, rdoc, rhelp; int rctx;
                refTi.GetDocumentation(-1, out rname, out rdoc, out rctx, out rhelp);
                return rname;
            }
            catch (Exception ex)
            {
                if (Environment.GetEnvironmentVariable("TLBDRIFT_DEBUG") == "1")
                    Console.Error.WriteLine("USERDEF fail vt=0x" + td.vt.ToString("X") + " raw=" + td.lpValue.ToInt64() + " err=" + ex.Message);
                return "USERDEF";
            }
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
                    string retType = "";
                    try { retType = FormatVarType(fd.elemdescFunc.tdesc, ti); } catch { retType = "?"; }
                    info.Funcs.Add(new TlbFunc
                    {
                        Index = f,
                        MemId = fd.memid,
                        InvKind = fd.invkind,
                        Name = fname ?? "",
                        CParams = fd.cParams,
                        ParamByRef = pByRef,
                        ParamTypes = pTypes,
                        ReturnType = retType
                    });
                    ti.ReleaseFuncDesc(pFunc);
                }
                map[attr.guid] = info;
            }
        }
        return map;
    }

    class CsParam
    {
        public bool ByRef;
        public string Type;
    }

    static List<CsParam> ParseCsParams(string rawParams)
    {
        var result = new List<CsParam>();
        if (string.IsNullOrWhiteSpace(rawParams)) return result;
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
        foreach (var rawPart in parts)
        {
            if (rawPart.Length == 0) continue;
            string cleaned = Regex.Replace(rawPart, @"\[[^\]]*\]", " ").Trim();
            cleaned = Regex.Replace(cleaned, @"\s+", " ");
            bool byRef = Regex.IsMatch(cleaned, @"^(ref|out)\s+");
            cleaned = Regex.Replace(cleaned, @"^(ref|out)\s+", "");
            cleaned = Regex.Replace(cleaned, @"^params\s+", "");
            int sp = cleaned.LastIndexOf(' ');
            string type = sp > 0 ? cleaned.Substring(0, sp).Trim() : cleaned;
            result.Add(new CsParam { ByRef = byRef, Type = type });
        }
        return result;
    }

    static string CleanCsType(string type)
    {
        if (type == null) return "";
        type = type.Trim();
        type = Regex.Replace(type, @"\s+", "");
        return type;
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
                string propType = null;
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
                                ParamTypes = new string[0],
                                ReturnType = CleanCsType(propType),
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
                                ParamTypes = new string[] { CleanCsType(propType) },
                                ReturnType = "void",
                                Line = i + 1
                            });
                            pendingDispId = null;
                        }
                        if (ln.Contains("}"))
                        {
                            inProp = false;
                            propName = null;
                            propType = null;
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
                    var mMeth = Regex.Match(ln, @"^(?:new\s+)?(.+?)\s+([A-Za-z0-9_]+)\s*\((.*)\)\s*;");
                    if (mMeth.Success)
                    {
                        string mret = CleanCsType(mMeth.Groups[1].Value);
                        string mname = mMeth.Groups[2].Value;
                        string rawp = mMeth.Groups[3].Value;
                        var cps = ParseCsParams(rawp);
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
                            ParamByRef = cps.Select(p => p.ByRef).ToArray(),
                            ParamTypes = cps.Select(p => CleanCsType(p.Type)).ToArray(),
                            ReturnType = mret,
                            Line = i + 1
                        });
                        pendingDispId = null;
                        continue;
                    }

                    // Property header (no semicolon, no parens)
                    var mProp = Regex.Match(ln, @"^(?:new\s+)?(.+?)\s+([A-Za-z0-9_]+)$");
                    if (mProp.Success)
                    {
                        propType = mProp.Groups[1].Value;
                        propName = mProp.Groups[2].Value;
                        propDispId = pendingDispId;
                        propLine = i + 1;
                        pendingDispId = null;
                        continue;
                    }
                    // Indexer property: e.g. string this[int x]
                    var mIdx = Regex.Match(ln, @"^(?:new\s+)?(.+?)\s+this\s*\[(.*)\]$");
                    if (mIdx.Success)
                    {
                        propType = mIdx.Groups[1].Value;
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

    static string DescribeFunc(TlbFunc f)
    {
        string kind = f.InvKind == ComTypes.INVOKEKIND.INVOKE_PROPERTYGET ? "GET" :
                      (f.InvKind == ComTypes.INVOKEKIND.INVOKE_PROPERTYPUT || f.InvKind == ComTypes.INVOKEKIND.INVOKE_PROPERTYPUTREF) ? "SET" : "FUNC";
        return string.Format("{0} {1}({2}) -> {3} disp={4}", kind, f.Name, string.Join(", ", f.ParamTypes), f.ReturnType, f.MemId);
    }

    static string CsParamSig(CsSlot ms)
    {
        var parts = new List<string>();
        for (int i = 0; i < ms.ParamTypes.Length; i++)
            parts.Add((ms.ParamByRef[i] ? "ref " : "") + ms.ParamTypes[i]);
        return string.Join(", ", parts);
    }

    static string CsReturnForTlb(CsSlot ms)
    {
        if (ms.Kind == "set") return "void";
        return ms.ReturnType ?? "";
    }

    static string StripPtrs(string tlbType, out int depth)
    {
        depth = 0;
        string t = tlbType;
        while (t.StartsWith("PTR(") && t.EndsWith(")"))
        {
            // only strip if matching outer paren wraps the whole string
            int d = 0; bool wraps = true; bool seenOpen = false;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == '(') { d++; seenOpen = true; }
                else if (t[i] == ')') d--;
                if (seenOpen && d == 0 && i < t.Length - 1) { wraps = false; break; }
            }
            if (!wraps) break;
            t = t.Substring(4, t.Length - 5);
            depth++;
        }
        return t;
    }

    static string CsScalarVt(string csType)
    {
        switch (csType)
        {
            case "int": return "VT_I4";
            case "short": return "VT_I2";
            case "long": return "VT_I8";
            case "double": return "VT_R8";
            case "float": return "VT_R4";
            case "bool": return "VT_BOOL";
            case "string": return "VT_BSTR";
            case "object": return "VT_VARIANT";
            case "byte": return "VT_UI1";
            case "char": return "VT_UI2";
            case "uint": return "VT_UI4";
            case "ulong": return "VT_UI8";
            case "ushort": return "VT_UI2";
            case "sbyte": return "VT_I1";
            case "decimal": return "VT_DECIMAL";
            case "DateTime": return "VT_DATE";
            default: return null;
        }
    }

    static bool IsVt(string s) { return s != null && s.StartsWith("VT_"); }

    static bool IsVariantLike(string vt) { return vt == "VT_VARIANT" || vt == "VT_DISPATCH" || vt == "VT_UNKNOWN"; }

    // Returns null if compatible, else a short issue string. Used on members already matched by slot/name/kind.
    static string CompareParamType(CsSlot ms, int p, TlbFunc tf)
    {
        string csType = ms.ParamTypes[p];
        bool csRef = ms.ParamByRef[p];
        string tlbType = tf.ParamTypes[p];
        int depth;
        string core = StripPtrs(tlbType, out depth);
        string csVt = CsScalarVt(csType);

        if (csVt != null)
        {
            bool tlbScalar = IsVt(core);
            bool tlbSafearray = core.StartsWith("SAFEARRAY(");
            string desc = string.Format("param[{0}] CS {1}{2} vs TLB {3}", p, csRef ? "ref " : "", csType, tlbType);
            if (!tlbScalar)
            {
                if (csVt == "VT_VARIANT" && (tlbSafearray || core == "USERDEF")) return null; // tolerate object-typed interface/variant params
                if (tlbSafearray && csType == "object") return null;
                return desc + " (TLB not scalar)";
            }
            if (csVt == "VT_VARIANT")
            {
                if (!IsVariantLike(core)) return desc + " (scalar vt mismatch)";
            }
            else if (core != csVt)
            {
                return desc + " (scalar vt mismatch)";
            }
            bool tlbIsRef = depth >= 1;
            if (tlbIsRef != csRef) return desc + " (byref mismatch)";
            return null;
        }

        if (csType == "Array" || csType.EndsWith("[]"))
        {
            if (core.StartsWith("SAFEARRAY(") || IsVariantLike(core)) return null;
            return string.Format("param[{0}] CS {1}{2} vs TLB {3} (array mismatch)", p, csRef ? "ref " : "", csType, tlbType);
        }

        // Interface or enum identifier
        if (csType == "void") return null;
        if (IsVt(core) || core.StartsWith("SAFEARRAY("))
        {
            // object-typed CS param handled above; anything else is a genuine mismatch
            return string.Format("param[{0}] CS {1}{2} vs TLB {3} (CS non-scalar vs TLB scalar/array)", p, csRef ? "ref " : "", csType, tlbType);
        }
        if (core == "USERDEF") return null; // unresolved referenced type name; cannot compare by name here
        bool tlbByName = string.Equals(core, csType, StringComparison.OrdinalIgnoreCase)
            || string.Equals(core.TrimStart('_'), csType, StringComparison.OrdinalIgnoreCase);
        if (!tlbByName) return string.Format("param[{0}] CS {1}{2} vs TLB {3} (type-name mismatch core='{4}' cs='{5}' depth={6})", p, csRef ? "ref " : "", csType, tlbType, core, csType, depth);
        // interface value = 1 ptr, ref interface = 2 ptrs; enum value = 0 ptrs, ref enum = 1 ptr.
        // Heuristic: primitives/enums are not reference-typed, interfaces are; accept 0/1 for enum-like or 1/2 for interface-like by checking CS ref flag only when depth >= 2 is unambiguous.
        if (csRef && depth < 1) return string.Format("param[{0}] CS ref {1} vs TLB {2} (byref mismatch)", p, csType, tlbType);
        if (!csRef && depth >= 2) return string.Format("param[{0}] CS {1} vs TLB {2} (byref mismatch)", p, csType, tlbType);
        return null;
    }

    static string CompareReturnType(CsSlot ms, TlbFunc tf)
    {
        string csRet = CsReturnForTlb(ms);
        string tlbRet = tf.ReturnType ?? "";
        int depth;
        string core = StripPtrs(tlbRet, out depth);
        if (csRet == "void" || csRet == "")
        {
            if (core == "VT_VOID" || core == "VT_HRESULT" || core == "VT_EMPTY" || tlbRet == "?") return null;
            return string.Format("return CS void vs TLB {0}", tlbRet);
        }
        string csVt = CsScalarVt(csRet);
        if (csVt != null)
        {
            if (!IsVt(core)) return string.Format("return CS {0} vs TLB {1} (TLB non-scalar)", csRet, tlbRet);
            if (csVt == "VT_VARIANT") { if (!IsVariantLike(core)) return string.Format("return CS object vs TLB {0}", tlbRet); return null; }
            if (core != csVt) return string.Format("return CS {0} vs TLB {1} (scalar mismatch)", csRet, tlbRet);
            if (depth > 0) return string.Format("return CS {0} vs TLB {1} (unexpected pointer)", csRet, tlbRet);
            return null;
        }
        if (IsVt(core) || core.StartsWith("SAFEARRAY(")) return string.Format("return CS {0} vs TLB {1} (type kind mismatch)", csRet, tlbRet);
        if (core == "USERDEF") return null; // unresolved by-name reference
        string tcore = core.TrimStart('_');
        if (!string.Equals(tcore, csRet.TrimStart('_'), StringComparison.OrdinalIgnoreCase))
            return string.Format("return CS {0} vs TLB {1} (type-name mismatch)", csRet, tlbRet);
        if (depth > 1) return string.Format("return CS {0} vs TLB {1} (unexpected pointer depth)", csRet, tlbRet);
        return null;
    }

    static void Main(string[] args)
    {
        string tlbDir = args.Length > 0 ? args[0] : @"C:\Program Files (x86)\Dassault Systemes\B21\intel_a\code\bin";
        string srcRoot = args.Length > 1 ? args[1] : Path.Combine(Environment.CurrentDirectory, "work", "decompiled", "src");
        string label = args.Length > 2 ? args[2] : "TLB";

        Console.WriteLine("Loading " + label + " TLBs from: " + tlbDir);
        var tlbs = LoadAllTlbs(tlbDir);
        Console.WriteLine("Loaded " + tlbs.Count + " unique interface GUIDs from " + label + " TLBs.");

        var csList = ParseEmbeddedInterfaces(srcRoot);
        Console.WriteLine("Parsed " + csList.Count + " embedded C# COM interfaces from: " + srcRoot);
        Console.WriteLine();

        int okCount = 0, mismatchCount = 0, missingGuidCount = 0, notInTlbCount = 0, byRefIssueCount = 0;
        int matchedMemberCount = 0, paramCountIssueCount = 0, paramCountMemberCount = 0, paramTypeIssueCount = 0, paramTypeMemberCount = 0, returnIssueCount = 0;
        var mismatched = new List<string>();
        var mismatchedInterfaces = new List<KeyValuePair<CsInterface, TlbInterface>>();
        var byRefIssues = new List<string>();
        var missing = new List<string>();
        var paramCountIssues = new List<string>();
        var paramTypeIssues = new List<string>();
        var returnIssues = new List<string>();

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
            var pcIssues = new List<string>();
            var ptIssues = new List<string>();
            var rtIssues = new List<string>();

            foreach (var ms in memberSlots)
            {
                if (ms.Slot >= ti.CFuncs)
                {
                    issues.Add(string.Format("  OOB slot={0} >= {1} cFuncs={2}: {3} {4} (cs DispId={5})", ms.Slot, label, ti.CFuncs, ms.Kind, ms.Name, ms.DispId));
                    continue;
                }
                var tf = ti.Funcs[ms.Slot];
                bool dispOk = !ms.DispId.HasValue || ms.DispId.Value == tf.MemId;
                bool nameOk = MatchesName(ms, tf);
                bool kindOk = MatchesInvKind(ms, tf);
                if (!dispOk || !nameOk || !kindOk)
                {
                    issues.Add(string.Format("  SLOT {0}: CS({1} {2} disp={3}) != {4}({5} {6} disp={7})",
                        ms.Slot, ms.Kind, ms.Name, ms.DispId, label, tf.InvKind, tf.Name, tf.MemId));
                    continue;
                }
                matchedMemberCount++;

                // Parameter count comparison
                int csCount = ms.ParamTypes.Length;
                int tlbCount = tf.CParams;
                if (csCount != tlbCount)
                {
                    pcIssues.Add(string.Format("  PARAM-COUNT slot={0} {1} {2}: CS {3} ({4}) vs {5} {6} ({7})",
                        ms.Slot, ms.Kind, ms.Name, csCount, CsParamSig(ms), label, tlbCount, string.Join(", ", tf.ParamTypes)));
                }
                else
                {
                    for (int p = 0; p < tlbCount; p++)
                    {
                        string issue = CompareParamType(ms, p, tf);
                        if (issue != null) ptIssues.Add(string.Format("  PARAM-TYPE slot={0} {1}: {2}", ms.Slot, ms.Name, issue));
                        // Existing BYREF detection (keep baseline-compatible logic)
                        if (ms.Kind == "method" || ms.Name.StartsWith("set_") || ms.Name.StartsWith("get_"))
                        {
                            bool tlbPtr = tf.ParamByRef[p];
                            string pt = tf.ParamTypes[p];
                            bool tlbIsByRef = false;
                            if (tlbPtr)
                            {
                                if (pt.StartsWith("PTR(PTR(")) tlbIsByRef = true;
                                else if (pt == "PTR(VT_BSTR)" || pt == "PTR(VT_I4)" || pt == "PTR(VT_R8)" || pt == "PTR(VT_BOOL)" || pt == "PTR(VT_VARIANT)" || pt == "PTR(VT_I2)" || pt == "PTR(VT_R4)") tlbIsByRef = true;
                            }
                            if (tlbIsByRef != ms.ParamByRef[p])
                            {
                                refIssues.Add(string.Format("  BYREF slot={0} {1} param[{2}]: CS ref={3}, {4}={5}",
                                    ms.Slot, ms.Name, p, ms.ParamByRef[p], label, pt));
                            }
                        }
                    }
                }
                // Property setters with BYREF expectation (existing baseline behavior)
                if (ms.Kind == "set" && !ms.Name.StartsWith("set_") && tf.CParams >= 1)
                {
                    string pt = tf.ParamTypes[0];
                    if (pt == "PTR(VT_BSTR)" || pt == "PTR(VT_I4)" || pt == "PTR(VT_R8)" || pt == "PTR(VT_BOOL)" || pt == "PTR(VT_VARIANT)" || pt.StartsWith("PTR(PTR("))
                    {
                        refIssues.Add(string.Format("  PROP-SET BYREF slot={0} {1}: C# prop setter passes by value, {2}={3}",
                            ms.Slot, ms.Name, label, pt));
                    }
                }
                // Return type comparison (properties + methods)
                string rtIssue = CompareReturnType(ms, tf);
                if (rtIssue != null) rtIssues.Add(string.Format("  RETURN slot={0} {1} {2}: {3}", ms.Slot, ms.Kind, ms.Name, rtIssue));
            }

            if (issues.Count > 0)
            {
                mismatchCount++;
                mismatchedInterfaces.Add(new KeyValuePair<CsInterface, TlbInterface>(cs, ti));
                mismatched.Add(string.Format("MISMATCH {0}.{1} (TLB={2}, guid={3}, {4} cFuncs={5}, declared={6}, issues={7})\n{8}",
                    cs.Namespace, cs.Name, ti.TlbFile, cs.Guid, label, ti.CFuncs, memberSlots.Count, issues.Count, string.Join("\n", issues)));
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
            if (pcIssues.Count > 0)
            {
                paramCountMemberCount += pcIssues.Count;
                paramCountIssues.Add(string.Format("PARAM-COUNT {0}.{1} (TLB={2})\n{3}", cs.Namespace, cs.Name, ti.TlbFile, string.Join("\n", pcIssues)));
            }
            if (ptIssues.Count > 0)
            {
                paramTypeMemberCount += ptIssues.Count;
                paramTypeIssues.Add(string.Format("PARAM-TYPE {0}.{1} (TLB={2})\n{3}", cs.Namespace, cs.Name, ti.TlbFile, string.Join("\n", ptIssues)));
            }
            if (rtIssues.Count > 0)
            {
                returnIssueCount += rtIssues.Count;
                returnIssues.Add(string.Format("RETURN {0}.{1} (TLB={2})\n{3}", cs.Namespace, cs.Name, ti.TlbFile, string.Join("\n", rtIssues)));
            }
        }
        paramCountIssueCount = paramCountMemberCount;
        paramTypeIssueCount = paramTypeMemberCount;

        Console.WriteLine("SUMMARY (" + label + "):");
        Console.WriteLine("  Interfaces OK (slot+dispId+name+kind match): " + okCount);
        Console.WriteLine("  Interfaces MISMATCHED (vtable/DispId/OOB):   " + mismatchCount);
        Console.WriteLine("  Matched members checked:                      " + matchedMemberCount);
        Console.WriteLine("  PARAM-COUNT issues (on matched members):      " + paramCountIssueCount);
        Console.WriteLine("  PARAM-TYPE issues (on matched members):       " + paramTypeIssueCount);
        Console.WriteLine("  RETURN-TYPE issues (on matched members):      " + returnIssueCount);
        Console.WriteLine("  BYREF mismatches (on matched):                " + byRefIssueCount);
        Console.WriteLine("  Not in " + label + " TLBs:                             " + notInTlbCount);
        Console.WriteLine("  No GUID / non-ComImport:                      " + missingGuidCount);
        Console.WriteLine();

        if (mismatched.Count > 0)
        {
            Console.WriteLine("=== VTABLE / DISPID MISMATCHES ===");
            foreach (var m in mismatched) Console.WriteLine(m);
            Console.WriteLine();
        }
        if (paramCountIssues.Count > 0)
        {
            Console.WriteLine("=== PARAMETER COUNT MISMATCHES ON MATCHED MEMBERS ===");
            foreach (var x in paramCountIssues) Console.WriteLine(x);
            Console.WriteLine();
        }
        if (paramTypeIssues.Count > 0)
        {
            Console.WriteLine("=== PARAMETER TYPE MISMATCHES ON MATCHED MEMBERS ===");
            foreach (var x in paramTypeIssues) Console.WriteLine(x);
            Console.WriteLine();
        }
        if (returnIssues.Count > 0)
        {
            Console.WriteLine("=== RETURN TYPE ISSUES ON MATCHED MEMBERS ===");
            foreach (var x in returnIssues) Console.WriteLine(x);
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
            Console.WriteLine("=== NOT FOUND IN " + label + " TLBs ===");
            foreach (var x in missing) Console.WriteLine("  " + x);
            Console.WriteLine();
        }

        Console.WriteLine("=== DETAILED LAYOUT FOR MISMATCHED INTERFACES ===");
        foreach (var kv in mismatchedInterfaces)
        {
            var cs = kv.Key;
            var ti = kv.Value;
            Console.WriteLine("## " + cs.Namespace + "." + cs.Name + "  guid=" + cs.Guid + "  tlb=" + ti.TlbFile + "  " + label + " cFuncs=" + ti.CFuncs);
            var memberSlots = cs.Slots.Where(s => !s.IsGap).ToList();

            Console.WriteLine("  -- Declared members vs " + label + " at declared slot --");
            foreach (var ms in memberSlots)
            {
                string b28 = ms.Slot < ti.CFuncs
                    ? (MatchesName(ms, ti.Funcs[ms.Slot]) && MatchesInvKind(ms, ti.Funcs[ms.Slot]) && (!ms.DispId.HasValue || ms.DispId.Value == ti.Funcs[ms.Slot].MemId)
                        ? "MATCH" : "DRIFT -> " + DescribeFunc(ti.Funcs[ms.Slot]))
                    : "OOB (slot >= cFuncs)";
                Console.WriteLine("    slot {0}: CS {1} {2}({3}) -> {4} disp={5} | {6}",
                    ms.Slot, ms.Kind, ms.Name, CsParamSig(ms), CsReturnForTlb(ms), ms.DispId, b28);
            }

            // Slots of interest: declared non-gap slots and +/- 1 neighbour
            var wanted = new SortedSet<int>();
            foreach (var ms in memberSlots)
            {
                if (ms.Slot < ti.CFuncs) wanted.Add(ms.Slot);
                for (int d = -1; d <= 1; d++)
                {
                    int s = ms.Slot + d;
                    if (s >= 7 && s < ti.CFuncs) wanted.Add(s);
                }
            }
            Console.WriteLine("  -- " + label + " layout at declared slots and neighbours --");
            foreach (int s in wanted)
            {
                Console.WriteLine("    slot {0}: {1}", s, DescribeFunc(ti.Funcs[s]));
            }

            Console.WriteLine("  -- Where each declared member name lives in " + label + " --");
            var names = memberSlots.Select(m =>
            {
                string n = m.Name;
                if (n.StartsWith("get_")) n = n.Substring(4);
                if (n.StartsWith("set_")) n = n.Substring(4);
                return n;
            }).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var n in names)
            {
                var matches = new List<string>();
                foreach (var f in ti.Funcs)
                {
                    if (string.Equals(f.Name, n, StringComparison.OrdinalIgnoreCase))
                        matches.Add("slot " + f.Index + ": " + DescribeFunc(f));
                }
                Console.WriteLine("    {0}: {1}", n, matches.Count == 0 ? "NOT FOUND" : string.Join(" ; ", matches));
            }
            Console.WriteLine();
        }
    }
}
