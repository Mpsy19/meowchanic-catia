using System;
using System.Runtime.InteropServices;
using ComTypes = System.Runtime.InteropServices.ComTypes;

static class TlbProbe
{
    [DllImport("oleaut32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
    static extern void LoadTypeLibEx(string file, int regKind, out ComTypes.ITypeLib lib);

    static void Main(string[] args)
    {
        string file = args[0];
        string target = args[1];
        ComTypes.ITypeLib lib;
        LoadTypeLibEx(file, 2, out lib);
        int n = lib.GetTypeInfoCount();
        for (int i = 0; i < n; i++)
        {
            ComTypes.TYPEKIND kind;
            lib.GetTypeInfoType(i, out kind);
            if (kind != ComTypes.TYPEKIND.TKIND_DISPATCH && kind != ComTypes.TYPEKIND.TKIND_INTERFACE) continue;
            string name, doc, help; int ctx;
            lib.GetDocumentation(i, out name, out doc, out ctx, out help);
            if (!String.Equals(name, target, StringComparison.OrdinalIgnoreCase)) continue;
            ComTypes.ITypeInfo ti;
            lib.GetTypeInfo(i, out ti);
            IntPtr pAttr;
            ti.GetTypeAttr(out pAttr);
            ComTypes.TYPEATTR attr = (ComTypes.TYPEATTR)Marshal.PtrToStructure(pAttr, typeof(ComTypes.TYPEATTR));
            ti.ReleaseTypeAttr(pAttr);
            Console.WriteLine("TYPE " + name + " kind=" + kind + " guid=" + attr.guid + " cFuncs=" + attr.cFuncs + " cVars=" + attr.cVars + " typekind=" + attr.typekind + " cbSizeVft=" + attr.cbSizeVft);
            for (int f = 0; f < attr.cFuncs; f++)
            {
                IntPtr pFunc;
                ti.GetFuncDesc(f, out pFunc);
                ComTypes.FUNCDESC fd = (ComTypes.FUNCDESC)Marshal.PtrToStructure(pFunc, typeof(ComTypes.FUNCDESC));
                string fname, fdoc, fhelp; int fctx;
                ti.GetDocumentation(fd.memid, out fname, out fdoc, out fctx, out fhelp);
                Console.WriteLine(String.Format("  [{0,2}] memid={1} inv={2} name={3} cParams={4} cScodes={5} callconv={6}", f, fd.memid, fd.invkind, fname, fd.cParams, fd.cScodes, fd.callconv));
                ti.ReleaseFuncDesc(pFunc);
            }
            return;
        }
        Console.WriteLine("NOT FOUND " + target + " (types=" + n + ")");
    }
}
