using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using INFITF;
using KnowledgewareTypeLib;
using MECMOD;
using Microsoft.VisualBasic.CompilerServices;

namespace SPCATIAV4
{
    /// <summary>
    /// Compatibility helpers for running the plugin on non-English CATIA V5 B21 installations.
    /// - Normalizes freshly created features, bodies, and geometrical sets back to the English
    ///   default names expected by the plugin while preserving numeric suffixes.
    /// - Resolves collection lookups and parameter paths via B21 catalog-derived French/English
    ///   aliases (accent- and case-insensitive).
    /// - Safely late-binds properties absent on B21 (e.g. ExtrapolationType, Detection,
    ///   AdvancedTolerantMode) so IDispatch fails gracefully instead of corrupting vtable slots.
    /// - Resolves DB/temp/DATA paths relative to the application directory with a user-writable
    ///   fallback (never altering the trial file C:\Windows\Temp\acct.catvbs).
    /// </summary>
    internal static class CatiaCompat
    {
        private static readonly object LogLock = new object();
        private static readonly string LogPath = ResolveLogPath();
        private static readonly string[] PlaneBaseAliases = new string[] { "Plane", "Plan", "Ebene", "Piano", "平面", "평면", "Плоскость" };
        private static readonly string[] GeomSetBaseAliases = new string[] { "Geometrical Set", "Set géométrique", "Geometrisches Set", "Gruppo geometrico", "形状セット", "지오메트리 세트", "Геометрический набор", "几何图形集" };
        private static readonly string[] MechanismBaseAliases = new string[] { "Mechanism", "Mécanisme", "Mechanismus", "Meccanismo", "メカニズム", "메커니즘", "Механизм", "机构" };
        private static readonly Dictionary<string, string> MultiLangOriginXY = BuildOriginPlaneNames("xy");
        private static readonly Dictionary<string, string> MultiLangOriginYZ = BuildOriginPlaneNames("yz");
        private static readonly Dictionary<string, string> MultiLangOriginZX = BuildOriginPlaneNames("zx");
        private static readonly Dictionary<string, string> CanonicalTokens = BuildCanonicalTokens();
        private static readonly Regex FormulaOriginPlaneRegex = new Regex(
            @"`(xy|yz|zx)\s+plane`",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex FormulaGeomSetRegex = new Regex(
            @"Geometrical Set\.(\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        // Runtime settings & detected CATIA environment
        public static string LanguageMode = LoadLanguageMode(); // "Auto", "English", "French"
        public static int DetectedRelease = 0;
        public static int DetectedVersion = 0;
        public static string DetectedCatiaArch = "unknown";
        public static string DetectedLanguage = "auto";
        public static string PluginArch { get { return IntPtr.Size == 8 ? "x64" : "x86"; } }
        public static bool ShouldUseLateDispatch { get { return DetectedRelease > 0 && DetectedRelease != 21; } }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWow64Process(IntPtr hProcess, out bool wow64Process);

        public static string GetSettingsPath()
        {
            string local = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "meowchanic-catia");
            try { if (!Directory.Exists(local)) Directory.CreateDirectory(local); } catch { }
            return Path.Combine(local, "settings.json");
        }

        public static string LoadLanguageMode()
        {
            try
            {
                string path = GetSettingsPath();
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path, Encoding.UTF8);
                    Match m = Regex.Match(json, @"""catiaLanguageMode""\s*:\s*""(Auto|English|French)""", RegexOptions.IgnoreCase);
                    if (m.Success)
                    {
                        string v = m.Groups[1].Value;
                        if (string.Equals(v, "english", StringComparison.OrdinalIgnoreCase)) return "English";
                        if (string.Equals(v, "french", StringComparison.OrdinalIgnoreCase)) return "French";
                        return "Auto";
                    }
                }
            }
            catch { }
            return "Auto";
        }

        public static void SaveLanguageMode(string mode)
        {
            if (string.Equals(mode, "English", StringComparison.OrdinalIgnoreCase)) LanguageMode = "English";
            else if (string.Equals(mode, "French", StringComparison.OrdinalIgnoreCase)) LanguageMode = "French";
            else LanguageMode = "Auto";
            try
            {
                string path = GetSettingsPath();
                File.WriteAllText(path, "{\r\n  \"catiaLanguageMode\": \"" + LanguageMode + "\"\r\n}\r\n", Encoding.UTF8);
                Log("Saved catiaLanguageMode=" + LanguageMode);
            }
            catch (Exception ex)
            {
                Log("SaveLanguageMode failed: " + ex.Message);
            }
        }

        private static string DetectProcessArch(string processName)
        {
            try
            {
                System.Diagnostics.Process[] procs = System.Diagnostics.Process.GetProcessesByName(processName);
                if (procs == null || procs.Length == 0) return "not-running";
                if (!Environment.Is64BitOperatingSystem) return "x86";
                bool isWow64;
                if (IsWow64Process(procs[0].Handle, out isWow64))
                {
                    return isWow64 ? "x86" : "x64";
                }
            }
            catch { }
            return "unknown";
        }

        public static string DetectCatiaEnvironment(object catiaApp)
        {
            try
            {
                DetectedCatiaArch = DetectProcessArch("CNEXT");
                if (DetectedCatiaArch == "not-running")
                {
                    DetectedCatiaArch = DetectProcessArch("CATIA");
                }
                if (catiaApp != null)
                {
                    try
                    {
                        object sysCfg = NewLateBinding.LateGet(catiaApp, null, "SystemConfiguration", new object[0], null, null, null);
                        if (sysCfg != null)
                        {
                            try { DetectedVersion = Convert.ToInt32(NewLateBinding.LateGet(sysCfg, null, "Version", new object[0], null, null, null)); } catch { }
                            try { DetectedRelease = Convert.ToInt32(NewLateBinding.LateGet(sysCfg, null, "Release", new object[0], null, null, null)); } catch { }
                        }
                    }
                    catch { }

                    // Detect live session language from active Part document if available
                    try
                    {
                        object doc = NewLateBinding.LateGet(catiaApp, null, "ActiveDocument", new object[0], null, null, null);
                        if (doc != null)
                        {
                            object part = null;
                            try { part = NewLateBinding.LateGet(doc, null, "Part", new object[0], null, null, null); } catch { }
                            if (part != null) DetectLanguageFromPart(part);
                        }
                    }
                    catch { }
                }
                string summary = GetEnvironmentBadge();
                Log("DetectCatiaEnvironment: " + summary + " | Plugin=" + PluginArch + " | LangMode=" + LanguageMode + " | MultiLangTokens=" + CanonicalTokens.Count + " | LateDispatch=" + ShouldUseLateDispatch);
                return summary;
            }
            catch (Exception ex)
            {
                Log("DetectCatiaEnvironment failed: " + ex.Message);
                return "CATIA unavailable";
            }
        }

        private static void DetectLanguageFromPart(object part)
        {
            try
            {
                object oe = NewLateBinding.LateGet(part, null, "OriginElements", new object[0], null, null, null);
                object pxy = NewLateBinding.LateGet(oe, null, "PlaneXY", new object[0], null, null, null);
                string xyName = (GetObjectName(pxy) ?? "").Trim();
                if (xyName.Length > 0)
                {
                    string detected = GuessLanguageFromOriginXY(xyName);
                    if (!string.IsNullOrEmpty(detected))
                    {
                        DetectedLanguage = detected;
                        return;
                    }
                }
                object mb = NewLateBinding.LateGet(part, null, "MainBody", new object[0], null, null, null);
                string mbName = (GetObjectName(mb) ?? "").Trim();
                if (mbName.Equals("PartBody", StringComparison.OrdinalIgnoreCase)) DetectedLanguage = "EN";
                else if (mbName.IndexOf("Corps principal", StringComparison.OrdinalIgnoreCase) >= 0) DetectedLanguage = "FR";
                else if (mbName.IndexOf("Hauptkörper", StringComparison.OrdinalIgnoreCase) >= 0) DetectedLanguage = "DE";
                else if (mbName.IndexOf("Corpo principale", StringComparison.OrdinalIgnoreCase) >= 0) DetectedLanguage = "IT";
            }
            catch { }
        }

        private static string GuessLanguageFromOriginXY(string xyName)
        {
            foreach (KeyValuePair<string, string> kv in MultiLangOriginXY)
            {
                if (string.Equals(kv.Value, xyName, StringComparison.OrdinalIgnoreCase))
                {
                    return kv.Key.ToUpperInvariant();
                }
            }
            if (xyName.IndexOf("plan", StringComparison.OrdinalIgnoreCase) >= 0) return "FR";
            if (xyName.IndexOf("ebene", StringComparison.OrdinalIgnoreCase) >= 0) return "DE";
            if (xyName.IndexOf("piano", StringComparison.OrdinalIgnoreCase) >= 0) return "IT";
            if (xyName.IndexOf("plane", StringComparison.OrdinalIgnoreCase) >= 0) return "EN";
            if (xyName.IndexOf("平面", StringComparison.Ordinal) >= 0) return "JA/ZH";
            if (xyName.IndexOf("평면", StringComparison.Ordinal) >= 0) return "KO";
            if (xyName.IndexOf("плоскость", StringComparison.OrdinalIgnoreCase) >= 0) return "RU";
            return null;
        }

        public static string GetEnvironmentBadge()
        {
            if (DetectedCatiaArch == "not-running" && DetectedRelease == 0)
            {
                return "CATIA not running • " + LanguageMode;
            }
            string rel = DetectedRelease > 0 ? ("R" + DetectedRelease) : "V5";
            string arch = DetectedCatiaArch == "unknown" ? "?" : DetectedCatiaArch;
            string lang = string.Equals(LanguageMode, "Auto", StringComparison.OrdinalIgnoreCase)
                ? (DetectedLanguage == "auto" ? "AUTO" : DetectedLanguage)
                : LanguageMode.Substring(0, 2).ToUpperInvariant();
            return "CATIA " + rel + " " + arch + " • " + lang;
        }

        private static Dictionary<string, string> BuildOriginPlaneNames(string plane)
        {
            Dictionary<string, string> d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string p = plane.ToLowerInvariant();
            d["en"] = p + " plane";
            d["fr"] = "Plan " + p;
            d["de"] = p + "-Ebene";
            d["it"] = "Piano " + p;
            d["ja"] = p + " 平面";
            d["ko"] = p + " 평면";
            d["ru"] = "Плоскость " + p;
            d["zh"] = p + " 平面";
            return d;
        }

        public static object SafeLateGet(object target, string memberName, params object[] args)
        {
            return NewLateBinding.LateGet(target, null, memberName, args ?? new object[0], null, null, null);
        }

        public static void SafeLateSet(object target, string memberName, object value)
        {
            NewLateBinding.LateSet(target, null, memberName, new object[] { value }, null, null);
        }

        public static void SafeLateCall(object target, string memberName, params object[] args)
        {
            NewLateBinding.LateCall(target, null, memberName, args ?? new object[0], null, null, null, true);
        }

        // ---------------------------------------------------------------------
        // Version-independent IDispatch helpers for interfaces whose vtable
        // slots and DispIds drift between CATIA V5 releases (e.g. B21 vs B28)
        // while reusing the exact same COM interface GUIDs.
        // ---------------------------------------------------------------------

        public static void GSMVisibility(object factory, object elemRef, int show)
        {
            if (factory == null || elemRef == null) return;
            object[] args = new object[] { elemRef, show };
            NewLateBinding.LateCall(factory, null, "GSMVisibility", args, null, null, null, true);
        }

        public static void SetLimitation(object circle, int limitation)
        {
            if (circle == null) return;
            NewLateBinding.LateCall(circle, null, "SetLimitation", new object[] { limitation }, null, null, null, true);
        }

        public static Angle GetStartAngle(object circle)
        {
            return (Angle)NewLateBinding.LateGet(circle, null, "StartAngle", new object[0], null, null, null);
        }

        public static Angle GetEndAngle(object circle)
        {
            return (Angle)NewLateBinding.LateGet(circle, null, "EndAngle", new object[0], null, null, null);
        }

        public static void FillAddBound(object fill, object boundRef)
        {
            if (fill == null || boundRef == null) return;
            NewLateBinding.LateCall(fill, null, "AddBound", new object[] { boundRef }, null, null, null, true);
        }

        public static void SetFillContinuity(object fill, int continuity)
        {
            if (fill == null) return;
            NewLateBinding.LateSet(fill, null, "Continuity", new object[] { continuity }, null, null);
        }

        public static Length GetExtrapolLength(object extrapol)
        {
            return (Length)NewLateBinding.LateGet(extrapol, null, "Length", new object[0], null, null, null);
        }

        public static void SetExtrapolAssemble(object extrapol, bool assemble)
        {
            if (extrapol == null) return;
            NewLateBinding.LateCall(extrapol, null, "SetAssemble", new object[] { assemble }, null, null, null, true);
        }

        public static int GetCatiaRelease(object catiaApp)
        {
            if (catiaApp == null) return DetectedRelease;
            try
            {
                object sysCfg = NewLateBinding.LateGet(catiaApp, null, "SystemConfiguration", new object[0], null, null, null);
                if (sysCfg != null)
                {
                    int rel = Convert.ToInt32(NewLateBinding.LateGet(sysCfg, null, "Release", new object[0], null, null, null));
                    if (rel > 0) DetectedRelease = rel;
                    return rel;
                }
            }
            catch (Exception ex)
            {
                Log("GetCatiaRelease failed: " + ex.Message);
            }
            return DetectedRelease;
        }

        public static void SetRefreshDisplay(object catiaApp, bool value)
        {
            if (catiaApp == null) return;
            NewLateBinding.LateSet(catiaApp, null, "RefreshDisplay", new object[] { value }, null, null);
        }

        public static void SetHSOSynchronized(object catiaApp, bool value)
        {
            if (catiaApp == null) return;
            NewLateBinding.LateSet(catiaApp, null, "HSOSynchronized", new object[] { value }, null, null);
        }

        public static void DrawingTextSetFontSize(object drawingText, int iFirst, int iNbCharacter, double iFontSize)
        {
            if (drawingText == null) return;
            NewLateBinding.LateCall(drawingText, null, "SetFontSize", new object[] { iFirst, iNbCharacter, iFontSize }, null, null, null, true);
        }

        public static void DrawingTextSetFontName(object drawingText, int iFirst, int iNbCharacter, ref string iFontName)
        {
            if (drawingText == null) return;
            object[] args = new object[] { iFirst, iNbCharacter, iFontName };
            bool[] copyBack = new bool[] { false, false, true };
            NewLateBinding.LateCall(drawingText, null, "SetFontName", args, null, null, copyBack, true);
            if (copyBack[2] && args[2] is string) iFontName = (string)args[2];
        }

        public static int GetCanonicalTokenCount() { return CanonicalTokens.Count; }

        public static string ResolveCanonicalTokenForTest(string localized)
        {
            return CanonicalizeToken(localized);
        }

        // ---------------------------------------------------------------------
        // Runtime paths (Phase 4 ready; trial path C:\Windows\Temp\acct.catvbs untouched)
        // ---------------------------------------------------------------------

        private static string ResolveLogPath()
        {
            try
            {
                string env = Environment.GetEnvironmentVariable("MEOWCHANIC_COMPAT_LOG");
                if (!string.IsNullOrEmpty(env)) return env;
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string candidate = Path.Combine(baseDir, "catia_compat_log.txt");
                if (IsDirectoryWritable(baseDir)) return candidate;
                string local = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "meowchanic-catia");
                if (!Directory.Exists(local)) Directory.CreateDirectory(local);
                return Path.Combine(local, "catia_compat_log.txt");
            }
            catch
            {
                return Path.Combine(Path.GetTempPath(), "meowchanic_catia_compat_log.txt");
            }
        }

        private static bool IsDirectoryWritable(string dir)
        {
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return false;
            try
            {
                string probe = Path.Combine(dir, ".writeprobe_" + Guid.NewGuid().ToString("N"));
                File.WriteAllText(probe, "");
                File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static string GetAppRootDir()
        {
            string baseDir = (AppDomain.CurrentDomain.BaseDirectory ?? "").TrimEnd('\\', '/');
            // Typical layout: <root>\bin\meowchanic-catia.exe -> parent is <root>
            try
            {
                DirectoryInfo di = new DirectoryInfo(baseDir);
                if (di.Parent != null && string.Equals(di.Name, "bin", StringComparison.OrdinalIgnoreCase))
                {
                    return di.Parent.FullName;
                }
            }
            catch
            {
            }
            return baseDir;
        }

        public static string GetWritableRootDir()
        {
            string root = GetAppRootDir();
            if (IsDirectoryWritable(root)) return root;
            string local = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "meowchanic-catia");
            if (!Directory.Exists(local)) Directory.CreateDirectory(local);
            return local;
        }

        public static string ResolveRuntimePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;
            // Never alter the trial file path.
            if (path.IndexOf(@"Windows\Temp\acct.catvbs", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return path;
            }

            const string prefix = @"C:\Program Files\Spadantechnic";
            if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return path;
            }

            string rel = path.Substring(prefix.Length).TrimStart('\\', '/');
            // Prefer app-local folder when the file/dir exists there.
            string appCandidate = Path.Combine(GetAppRootDir(), rel);
            if (File.Exists(appCandidate) || Directory.Exists(appCandidate))
            {
                return appCandidate;
            }

            // For temp/generated outputs, prefer a user-writable directory.
            if (rel.StartsWith("temp", StringComparison.OrdinalIgnoreCase))
            {
                string writableCandidate = Path.Combine(GetWritableRootDir(), rel);
                string dir = Path.GetDirectoryName(writableCandidate);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    try { Directory.CreateDirectory(dir); } catch { }
                }
                return writableCandidate;
            }

            // For DB/DATA, if missing locally, fall back to app-relative (or legacy if present).
            if (File.Exists(path) || Directory.Exists(path))
            {
                return path;
            }
            return appCandidate;
        }

        // ---------------------------------------------------------------------
        // Document / Part / Late binding helpers
        // ---------------------------------------------------------------------

        public static Document AddDocument(Documents documents, ref string docType)
        {
            Document doc = documents.Add(ref docType);
            NormalizeDocument(doc);
            return doc;
        }

        public static void NormalizeDocument(Document doc)
        {
            try
            {
                if (doc == null) return;
                PartDocument pd = doc as PartDocument;
                if (pd == null) return;
                NormalizePart(pd.Part);
            }
            catch
            {
            }
        }

        public static void NormalizePart(Part part)
        {
            try
            {
                if (part == null) return;
                DetectLanguageFromPart(part);
                Body main = part.MainBody;
                if (main != null && !string.Equals(main.Name, "PartBody", StringComparison.Ordinal))
                {
                    string bodyName = "PartBody";
                    main.set_Name(ref bodyName);
                    Log("NormalizePart: MainBody -> 'PartBody'");
                }
            }
            catch
            {
            }
        }

        public static void TryLateSet(object target, string memberName, object value)
        {
            if (target == null) return;
            try
            {
                NewLateBinding.LateSet(
                    target, null, memberName, new object[] { value }, null, null);
            }
            catch (Exception ex)
            {
                Log("TryLateSet skipped '" + memberName + "': " + ex.Message);
            }
        }

        /// <summary>
        /// Language- and version-safe selection of polylines/geometry from a Drafting document
        /// (used by Text-to-Sketch after IG2 round-trip). Replaces Drafting.Polyline,all which
        /// throws E_FAIL on B21 French installations.
        /// </summary>
        public static int SelectDraftingPolylines(Selection selection, Document drawingDoc)
        {
            string[] queries = new string[]
            {
                "Drafting.Polyline,all",
                "CATDrwSearch.2DPolyline,all",
                "CATDrwSearch.2DGeometry,all",
                "Drafting.Geometry,all"
            };
            foreach (string q in queries)
            {
                try
                {
                    selection.Clear();
                    string tmp = q;
                    selection.Search(ref tmp);
                    int cnt = GetCount(selection);
                    if (cnt > 0)
                    {
                        Log("SelectDraftingPolylines matched '" + q + "' count=" + cnt);
                        return cnt;
                    }
                }
                catch
                {
                }
            }
            // Fallback: add all GeometricElements from every view (skipping Origin/Axis)
            try
            {
                selection.Clear();
                object sheets = NewLateBinding.LateGet(drawingDoc, null, "Sheets", new object[0], null, null, null);
                int shCount = GetCount(sheets);
                int added = 0;
                for (int s = 1; s <= shCount; s++)
                {
                    object sh = NewLateBinding.LateGet(sheets, null, "Item", new object[] { s }, null, null, null);
                    object views = NewLateBinding.LateGet(sh, null, "Views", new object[0], null, null, null);
                    int vCount = GetCount(views);
                    for (int v = 1; v <= vCount; v++)
                    {
                        object view = NewLateBinding.LateGet(views, null, "Item", new object[] { v }, null, null, null);
                        object ge = NewLateBinding.LateGet(view, null, "GeometricElements", new object[0], null, null, null);
                        int gCount = GetCount(ge);
                        for (int g = 1; g <= gCount; g++)
                        {
                            object item = NewLateBinding.LateGet(ge, null, "Item", new object[] { g }, null, null, null);
                            if (item == null) continue;
                            // Skip Axis2D/Origin (GeometricType == 1 or 4)
                            try
                            {
                                int gtype = Convert.ToInt32(NewLateBinding.LateGet(item, null, "GeometricType", new object[0], null, null, null));
                                if (gtype == 1 || gtype == 4) continue;
                            }
                            catch { }
                            try
                            {
                                selection.Add((AnyObject)item);
                                added++;
                            }
                            catch { }
                        }
                    }
                }
                Log("SelectDraftingPolylines enumerated GeometricElements added=" + added);
                return added;
            }
            catch (Exception ex)
            {
                Log("SelectDraftingPolylines enumeration failed: " + ex.Message);
                return 0;
            }
        }

        // ---------------------------------------------------------------------
        // Feature / HybridBody name normalization
        // ---------------------------------------------------------------------

        /// <summary>
        /// Renames a freshly inserted feature to the expected English CATIA default name while
        /// preserving its automatic numeric suffix (e.g. "Rotation.1" -> "Rotate.1").
        /// </summary>
        public static void NormalizeFeature(object feature, string englishBase)
        {
            try
            {
                if (feature == null || string.IsNullOrEmpty(englishBase)) return;
                string current = GetObjectName(feature);
                if (string.IsNullOrEmpty(current)) return;
                string suffix = ExtractNumericSuffix(current);
                string target = englishBase + suffix;
                if (string.Equals(current, target, StringComparison.Ordinal)) return;
                if (SetObjectName(feature, target))
                {
                    Log("NormalizeFeature: '" + current + "' -> '" + target + "'");
                }
                else
                {
                    Log("NormalizeFeature failed: '" + current + "' -> '" + target + "'");
                }
            }
            catch (Exception ex)
            {
                Log("NormalizeFeature(" + englishBase + ") exception: " + ex.Message);
            }
        }

        /// <summary>
        /// Renames a freshly inserted feature based on its current localized default name,
        /// preserving proper English display casing (e.g. "Cercle.1" -> "Circle.1").
        /// </summary>
        public static void NormalizeFeature(object feature)
        {
            try
            {
                string current = GetObjectName(feature);
                if (string.IsNullOrEmpty(current)) return;
                string suffix = ExtractNumericSuffix(current);
                string baseName = BaseNameWithoutSuffix(current);
                string canonical = CanonicalizeToken(baseName);
                if (string.IsNullOrEmpty(canonical)) return;
                if (string.Equals(NormalizeKey(baseName), NormalizeKey(canonical), StringComparison.Ordinal))
                {
                    return;
                }
                string target = canonical + suffix;
                if (SetObjectName(feature, target))
                {
                    Log("NormalizeFeature(auto): '" + current + "' -> '" + target + "'");
                }
            }
            catch (Exception ex)
            {
                Log("NormalizeFeature(auto) exception: " + ex.Message);
            }
        }

        public static void NormalizeHybridBody(object hybridBody, string englishBase)
        {
            NormalizeFeature(hybridBody, string.IsNullOrEmpty(englishBase) ? "Geometrical Set" : englishBase);
        }

        // ---------------------------------------------------------------------
        // Formula creation helper with French-origin-plane / Geometrical Set fallback
        // ---------------------------------------------------------------------

        public static Formula CreateFormula(
            Relations relations,
            ref string iName,
            ref string iComment,
            Parameter iOutputParameter,
            ref string iFormulaBody)
        {
            try
            {
                return relations.CreateFormula(ref iName, ref iComment, iOutputParameter, ref iFormulaBody);
            }
            catch (Exception firstEx)
            {
                // Try detected/preferred language first, then French, then all other CATIA language packs.
                List<string> candidates = new List<string>();
                if (string.Equals(LanguageMode, "French", StringComparison.OrdinalIgnoreCase))
                {
                    candidates.Add(ToFrenchFormulaBody(iFormulaBody));
                }
                else
                {
                    string det = (DetectedLanguage ?? "").ToLowerInvariant();
                    if (det == "de" || det == "it" || det == "ja" || det == "ko" || det == "ru" || det == "zh")
                    {
                        candidates.Add(ToLocalizedFormulaBody(iFormulaBody, det));
                    }
                    candidates.Add(ToFrenchFormulaBody(iFormulaBody));
                    foreach (string langCode in new string[] { "de", "it", "ja", "ko", "ru", "zh" })
                    {
                        if (!string.Equals(langCode, det, StringComparison.Ordinal))
                        {
                            candidates.Add(ToLocalizedFormulaBody(iFormulaBody, langCode));
                        }
                    }
                }
                string lastErr = "";
                foreach (string altBody in candidates)
                {
                    if (string.IsNullOrEmpty(altBody) || string.Equals(altBody, iFormulaBody, StringComparison.Ordinal)) continue;
                    try
                    {
                        string tmp = altBody;
                        Formula f = relations.CreateFormula(ref iName, ref iComment, iOutputParameter, ref tmp);
                        Log("CreateFormula fallback body: '" + iFormulaBody + "' -> '" + altBody + "'");
                        return f;
                    }
                    catch (Exception secondEx)
                    {
                        lastErr = secondEx.Message;
                    }
                }
                Log("CreateFormula fallback failed for '" + iFormulaBody + "' (orig: " + firstEx.Message + "; alt: " + lastErr + ")");
                throw;
            }
        }

        private static string ToLocalizedFormulaBody(string formulaBody, string langCode)
        {
            if (string.IsNullOrEmpty(formulaBody)) return formulaBody;
            string s = FormulaOriginPlaneRegex.Replace(formulaBody, m =>
            {
                string p = m.Groups[1].Value.ToLowerInvariant();
                Dictionary<string, string> tbl = p == "xy" ? MultiLangOriginXY : (p == "yz" ? MultiLangOriginYZ : MultiLangOriginZX);
                string val;
                if (tbl.TryGetValue(langCode, out val)) return "`" + val + "`";
                return m.Value;
            });
            int gsIdx = langCode == "fr" ? 1 : langCode == "de" ? 2 : langCode == "it" ? 3 : langCode == "ja" ? 4 : langCode == "ko" ? 5 : langCode == "ru" ? 6 : langCode == "zh" ? 7 : 0;
            if (gsIdx > 0 && gsIdx < GeomSetBaseAliases.Length)
            {
                string gsName = GeomSetBaseAliases[gsIdx];
                s = FormulaGeomSetRegex.Replace(s, m => gsName + "." + m.Groups[1].Value);
            }
            return s;
        }

        public static string ToFrenchFormulaBody(string formulaBody)
        {
            if (string.IsNullOrEmpty(formulaBody)) return formulaBody;
            string s = FormulaOriginPlaneRegex.Replace(formulaBody, m => "`Plan " + m.Groups[1].Value.ToLowerInvariant() + "`");
            s = FormulaGeomSetRegex.Replace(s, m => "Set géométrique." + m.Groups[1].Value);
            return s;
        }

        public static void NormalizeMechanism(object mechanism)
        {
            NormalizeFeature(mechanism, "Mechanism");
        }

        private static readonly Regex RefOriginPlaneEnRegex = new Regex(
            @"/!(xy|yz|zx)\s+plane$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex RefOriginPlaneFrRegex = new Regex(
            @"/!Plan\s+(xy|yz|zx)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex RefPlaneNumEnRegex = new Regex(
            @"/!Plane\.(\d+)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex RefPlaneNumFrRegex = new Regex(
            @"/!Plan\.(\d+)$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        /// <summary>
        /// Language-safe Product.CreateReferenceFromName that falls back between English and French
        /// origin planes ("xy plane" &lt;-&gt; "Plan xy") and auto-generated Pad/Pocket planes ("Plane.N" &lt;-&gt; "Plan.N").
        /// </summary>
        public static Reference CreateReferenceFromName(object target, ref string refName)
        {
            try
            {
                object[] args = new object[] { refName };
                bool[] copyBack = new bool[] { true };
                object res = NewLateBinding.LateGet(target, null, "CreateReferenceFromName", args, null, null, copyBack);
                if (copyBack[0] && args[0] is string) refName = (string)args[0];
                return (Reference)res;
            }
            catch (Exception firstEx)
            {
                List<string> candidates = new List<string>();
                string raw = refName ?? "";
                if (RefOriginPlaneEnRegex.IsMatch(raw))
                {
                    // Prefer French first, then all other CATIA language packs.
                    candidates.Add(RefOriginPlaneEnRegex.Replace(raw, m => "/!Plan " + m.Groups[1].Value.ToLowerInvariant()));
                    foreach (string langCode in new string[] { "de", "it", "ja", "ko", "ru", "zh" })
                    {
                        candidates.Add(RefOriginPlaneEnRegex.Replace(raw, m =>
                        {
                            string p = m.Groups[1].Value.ToLowerInvariant();
                            Dictionary<string, string> tbl = p == "xy" ? MultiLangOriginXY : (p == "yz" ? MultiLangOriginYZ : MultiLangOriginZX);
                            string val;
                            return tbl.TryGetValue(langCode, out val) ? "/!" + val : m.Value;
                        }));
                    }
                }
                else if (RefOriginPlaneFrRegex.IsMatch(raw))
                {
                    candidates.Add(RefOriginPlaneFrRegex.Replace(raw, m => "/!" + m.Groups[1].Value.ToLowerInvariant() + " plane"));
                }
                else if (RefPlaneNumEnRegex.IsMatch(raw))
                {
                    foreach (string alias in PlaneBaseAliases)
                    {
                        if (!string.Equals(alias, "Plane", StringComparison.OrdinalIgnoreCase))
                        {
                            candidates.Add(RefPlaneNumEnRegex.Replace(raw, m => "/!" + alias + "." + m.Groups[1].Value));
                        }
                    }
                }
                else if (RefPlaneNumFrRegex.IsMatch(raw))
                {
                    candidates.Add(RefPlaneNumFrRegex.Replace(raw, m => "/!Plane." + m.Groups[1].Value));
                }
                else
                {
                    // Generic /!<LocalizedPlane>.N -> /!Plane.N and back
                    Match genericNum = Regex.Match(raw, @"/!([^/!\\]+)\.(\d+)$");
                    if (genericNum.Success)
                    {
                        string baseTok = genericNum.Groups[1].Value;
                        string num = genericNum.Groups[2].Value;
                        string canon = CanonicalizeToken(baseTok);
                        if (!string.Equals(canon, baseTok, StringComparison.OrdinalIgnoreCase))
                        {
                            candidates.Add(raw.Substring(0, genericNum.Index) + "/!" + canon + "." + num);
                        }
                    }
                }

                string lastErr = "";
                foreach (string alt in candidates)
                {
                    if (string.IsNullOrEmpty(alt) || string.Equals(alt, raw, StringComparison.Ordinal)) continue;
                    try
                    {
                        object[] args = new object[] { alt };
                        bool[] copyBack = new bool[] { true };
                        object res = NewLateBinding.LateGet(target, null, "CreateReferenceFromName", args, null, null, copyBack);
                        Log("CreateReferenceFromName fallback: '" + refName + "' -> '" + alt + "'");
                        return (Reference)res;
                    }
                    catch (Exception secondEx)
                    {
                        lastErr = secondEx.Message;
                    }
                }
                Log("CreateReferenceFromName failed '" + refName + "': " + firstEx.Message + (lastErr.Length > 0 ? " (alt: " + lastErr + ")" : ""));
                throw;
            }
        }

        // ---------------------------------------------------------------------
        // Collection lookups with localized-name fallback
        // ---------------------------------------------------------------------

        public static HybridShape GetHybridShape(HybridShapes shapes, ref object iIndex)
        {
            string requested = iIndex as string;
            if (shapes == null || requested == null) return shapes.Item(ref iIndex);

            object exact = requested;
            try
            {
                HybridShape found = shapes.Item(ref exact);
                if (found != null) return found;
            }
            catch
            {
            }

            HybridShape match = null;
            string matchedName = null;
            try
            {
                int count = GetCount(shapes);
                string reqCanon = CanonicalizeSegmentLower(requested);
                for (int i = 1; i <= count; i++)
                {
                    object idx = i;
                    HybridShape candidate = null;
                    try { candidate = shapes.Item(ref idx); }
                    catch { }
                    if (candidate == null) continue;
                    string actual = GetObjectName(candidate);
                    if (actual == null) continue;
                    if (string.Equals(CanonicalizeSegmentLower(actual), reqCanon, StringComparison.Ordinal))
                    {
                        match = candidate;
                        matchedName = actual;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("GetHybridShape enumeration failed for '" + requested + "': " + ex.Message);
            }

            if (match != null)
            {
                Log("GetHybridShape resolved '" + requested + "' -> '" + matchedName + "'");
                if (!string.Equals(matchedName, requested, StringComparison.Ordinal))
                {
                    if (SetObjectName(match, requested))
                    {
                        Log("GetHybridShape renamed '" + matchedName + "' -> '" + requested + "'");
                    }
                }
                return match;
            }

            LogHybridShapeFailure(shapes, requested);
            exact = requested;
            return shapes.Item(ref exact);
        }

        public static Shape GetShape(Shapes shapes, ref object iIndex)
        {
            string requested = iIndex as string;
            if (shapes == null || requested == null) return shapes.Item(ref iIndex);

            object exact = requested;
            try
            {
                Shape found = shapes.Item(ref exact);
                if (found != null) return found;
            }
            catch
            {
            }

            Shape match = null;
            string matchedName = null;
            try
            {
                int count = GetCount(shapes);
                string reqCanon = CanonicalizeSegmentLower(requested);
                for (int i = 1; i <= count; i++)
                {
                    object idx = i;
                    Shape candidate = null;
                    try { candidate = shapes.Item(ref idx); }
                    catch { }
                    if (candidate == null) continue;
                    string actual = GetObjectName(candidate);
                    if (actual == null) continue;
                    if (string.Equals(CanonicalizeSegmentLower(actual), reqCanon, StringComparison.Ordinal))
                    {
                        match = candidate;
                        matchedName = actual;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("GetShape enumeration failed for '" + requested + "': " + ex.Message);
            }

            if (match != null)
            {
                Log("GetShape resolved '" + requested + "' -> '" + matchedName + "'");
                if (!string.Equals(matchedName, requested, StringComparison.Ordinal))
                {
                    if (SetObjectName(match, requested))
                    {
                        Log("GetShape renamed '" + matchedName + "' -> '" + requested + "'");
                    }
                }
                return match;
            }

            LogShapeFailure(shapes, requested);
            exact = requested;
            return shapes.Item(ref exact);
        }

        public static HybridBody GetHybridBody(HybridBodies hybridBodies, ref object iIndex)
        {
            string requested = iIndex as string;
            if (hybridBodies == null || requested == null) return hybridBodies.Item(ref iIndex);

            object exact = requested;
            try
            {
                HybridBody found = hybridBodies.Item(ref exact);
                if (found != null) return found;
            }
            catch
            {
            }

            HybridBody match = null;
            string matchedName = null;
            try
            {
                int count = GetCount(hybridBodies);
                string reqCanon = CanonicalizeSegmentLower(requested);
                for (int i = 1; i <= count; i++)
                {
                    object idx = i;
                    HybridBody candidate = null;
                    try { candidate = hybridBodies.Item(ref idx); }
                    catch { }
                    if (candidate == null) continue;
                    string actual = GetObjectName(candidate);
                    if (actual == null) continue;
                    if (string.Equals(CanonicalizeSegmentLower(actual), reqCanon, StringComparison.Ordinal))
                    {
                        match = candidate;
                        matchedName = actual;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("GetHybridBody enumeration failed for '" + requested + "': " + ex.Message);
            }

            if (match != null)
            {
                Log("GetHybridBody resolved '" + requested + "' -> '" + matchedName + "'");
                if (!string.Equals(matchedName, requested, StringComparison.Ordinal))
                {
                    if (SetObjectName(match, requested))
                    {
                        Log("GetHybridBody renamed '" + matchedName + "' -> '" + requested + "'");
                    }
                }
                return match;
            }

            LogHybridBodyFailure(hybridBodies, requested);
            exact = requested;
            return hybridBodies.Item(ref exact);
        }

        public static Parameter GetParameter(Parameters parameters, ref object iIndex)
        {
            string requested = iIndex as string;
            if (parameters == null || requested == null) return parameters.Item(ref iIndex);

            object exact = requested;
            try
            {
                Parameter found = parameters.Item(ref exact);
                if (found != null) return found;
            }
            catch
            {
            }

            try
            {
                int count = GetCount(parameters);
                string reqCanon = CanonicalizePathLower(requested);
                // Pass 1: exact canonical path match (preferred)
                for (int i = count; i >= 1; i--)
                {
                    object idx = i;
                    Parameter candidate = null;
                    try { candidate = parameters.Item(ref idx); }
                    catch { }
                    if (candidate == null) continue;
                    string actual = GetObjectName(candidate);
                    if (actual == null) continue;
                    if (string.Equals(CanonicalizePathLower(actual), reqCanon, StringComparison.Ordinal))
                    {
                        Log("GetParameter resolved(exact) '" + requested + "' -> '" + actual + "'");
                        return candidate;
                    }
                }
                // Pass 2: suffix match from newest to oldest (matches CATIA's unqualified Parameters.Item semantics)
                for (int i = count; i >= 1; i--)
                {
                    object idx = i;
                    Parameter candidate = null;
                    try { candidate = parameters.Item(ref idx); }
                    catch { }
                    if (candidate == null) continue;
                    string actual = GetObjectName(candidate);
                    if (actual == null) continue;
                    if (ParameterPathsMatch(reqCanon, actual))
                    {
                        Log("GetParameter resolved '" + requested + "' -> '" + actual + "'");
                        return candidate;
                    }
                }
                // Pass 3: Translate.N\X|Y|Z -> Translate.N\CoordX|CoordY|CoordZ on B21
                if (reqCanon.Contains("translate.") && (reqCanon.EndsWith("\\x") || reqCanon.EndsWith("\\y") || reqCanon.EndsWith("\\z")))
                {
                    string axis = reqCanon.Substring(reqCanon.Length - 1);
                    string altCanon = reqCanon.Substring(0, reqCanon.Length - 1) + "coord" + axis;
                    for (int i = count; i >= 1; i--)
                    {
                        object idx = i;
                        Parameter candidate = null;
                        try { candidate = parameters.Item(ref idx); }
                        catch { }
                        if (candidate == null) continue;
                        string actual = GetObjectName(candidate);
                        if (actual == null) continue;
                        if (ParameterPathsMatch(altCanon, actual))
                        {
                            Log("GetParameter resolved(translate) '" + requested + "' -> '" + actual + "'");
                            return candidate;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log("GetParameter enumeration failed for '" + requested + "': " + ex.Message);
            }

            LogParameterFailure(parameters, requested);
            exact = requested;
            return parameters.Item(ref exact);
        }

        public static Body GetBody(Bodies bodies, ref object iIndex)
        {
            string requested = iIndex as string;
            if (bodies == null || requested == null) return bodies.Item(ref iIndex);

            object exact = requested;
            try
            {
                Body found = bodies.Item(ref exact);
                if (found != null) return found;
            }
            catch
            {
            }

            try
            {
                int count = GetCount(bodies);
                string reqCanon = CanonicalizeSegmentLower(requested);
                for (int i = 1; i <= count; i++)
                {
                    object idx = i;
                    Body candidate = null;
                    try { candidate = bodies.Item(ref idx); }
                    catch { }
                    if (candidate == null) continue;
                    string actual = GetObjectName(candidate);
                    if (actual == null) continue;
                    if (string.Equals(CanonicalizeSegmentLower(actual), reqCanon, StringComparison.Ordinal))
                    {
                        Log("GetBody resolved '" + requested + "' -> '" + actual + "'");
                        if (!string.Equals(actual, requested, StringComparison.Ordinal))
                        {
                            SetObjectName(candidate, requested);
                        }
                        return candidate;
                    }
                }
            }
            catch (Exception ex)
            {
                Log("GetBody enumeration failed for '" + requested + "': " + ex.Message);
            }

            LogBodyFailure(bodies, requested);
            exact = requested;
            return bodies.Item(ref exact);
        }

        // ---------------------------------------------------------------------
        // B21 catalog-derived canonical feature & parameter token table
        // (verified against work\analysis\hybrid_pairs.txt and partdesign_pairs.txt)
        // ---------------------------------------------------------------------

        private static Dictionary<string, string> BuildCanonicalTokens()
        {
            Dictionary<string, string> m = new Dictionary<string, string>(StringComparer.Ordinal);

            // English canonical feature names (display casing preserved)
            string[] englishFeatures = new string[]
            {
                "Circle", "Line", "Plane", "Point", "Spline", "Rotate", "Extrapol", "Corner",
                "Symmetry", "Split", "Join", "CircPattern", "RectPattern", "Pad", "Pocket",
                "Shaft", "Groove", "Hole", "EdgeFillet", "Fillet", "Chamfer", "Draft", "Shell",
                "Rib", "Slot", "Sweep", "Fill", "Helix", "Translate", "Scaling", "Affinity",
                "Parallel", "Project", "Intersect", "Trim", "Extrude", "Loft", "Blend",
                "Revol", "Mirror", "Curve", "Extract", "Boundary", "Extremum", "Near",
                "Offset", "Connect", "Develop", "Healing", "Spiral", "Sphere", "Cylinder",
                "Conic", "Spine", "CloseSurface", "ThickSurface", "PartBody", "Geometrical Set",
                "Sketch", "Axis", "Law"
            };
            foreach (string f in englishFeatures)
            {
                AddToken(m, f, f);
            }
            AddToken(m, "intersection", "Intersect");
            AddToken(m, "revolute", "Revol");
            AddToken(m, "assemble", "Join");
            AddToken(m, "multi-sections surface", "Loft");
            AddToken(m, "multi-sections solid", "Loft");
            AddToken(m, "multi-sections volume", "Loft");

            // French GSM feature names (B21 hybrid_pairs.txt)
            AddToken(m, "cercle", "Circle");
            AddToken(m, "droite", "Line");
            AddToken(m, "ligne", "Line");
            AddToken(m, "plan", "Plane");
            AddToken(m, "point", "Point");
            AddToken(m, "spline", "Spline");
            AddToken(m, "rotation", "Rotate");
            AddToken(m, "extrapolation", "Extrapol");
            AddToken(m, "coin", "Corner");
            AddToken(m, "symetrie", "Symmetry");      // ambiguous with Mirror; PD uses 2-arg NormalizeFeature("Mirror")
            AddToken(m, "decoupe", "Split");          // B21 GSMSplit = Découpe
            AddToken(m, "relimitation", "Trim");      // B21 GSMTrim = Relimitation
            AddToken(m, "relimitation partielle", "Trim");
            AddToken(m, "coupe", "Split");            // B21 PartDesign Split = Coupe
            AddToken(m, "assembler", "Join");         // B21 GSMAssemble = Assembler
            AddToken(m, "assemblage", "Join");
            AddToken(m, "balayage", "Sweep");
            AddToken(m, "remplissage", "Fill");       // ambiguous with CloseSurface; PD uses 2-arg NormalizeFeature("CloseSurface")
            AddToken(m, "helice", "Helix");
            AddToken(m, "translation", "Translate");
            AddToken(m, "facteur d'echelle", "Scaling");
            AddToken(m, "affinite", "Affinity");
            AddToken(m, "parallele", "Parallel");
            AddToken(m, "projection", "Project");
            AddToken(m, "intersection", "Intersect");
            AddToken(m, "extraction", "Extract");
            AddToken(m, "extraction multiple", "Extract");
            AddToken(m, "frontiere", "Boundary");
            AddToken(m, "extremum", "Extremum");
            AddToken(m, "le plus pres de", "Near");
            AddToken(m, "surface de raccord", "Blend");
            AddToken(m, "raccord", "Connect");
            AddToken(m, "developpee", "Develop");
            AddToken(m, "ajustage", "Healing");
            AddToken(m, "spirale", "Spiral");
            AddToken(m, "sphere", "Sphere");
            AddToken(m, "cylindre", "Cylinder");
            AddToken(m, "conique", "Conic");
            AddToken(m, "armature", "Spine");
            AddToken(m, "decalage", "Offset");
            AddToken(m, "courbe", "Curve");
            AddToken(m, "axe", "Axis");
            AddToken(m, "loi", "Law");
            AddToken(m, "esquisse", "Sketch");
            AddToken(m, "element multi-sections", "Loft");
            AddToken(m, "surface multi-sections", "Loft");
            AddToken(m, "solide multi-sections", "Loft");
            AddToken(m, "volume multi-sections", "Loft");
            AddToken(m, "multi-sections", "Loft");
            AddToken(m, "multisections", "Loft");

            // French PartDesign feature names (B21 partdesign_pairs.txt)
            AddToken(m, "extrusion", "Pad");          // ambiguous with GSMExtrude; GSM uses 2-arg NormalizeFeature("Extrude")
            AddToken(m, "poche", "Pocket");
            AddToken(m, "revolution", "Shaft");       // ambiguous with GSMRevol; GSM uses 2-arg NormalizeFeature("Revol")
            AddToken(m, "gorge", "Groove");           // B21 Groove = Gorge
            AddToken(m, "rainure", "Slot");           // B21 Slot = Rainure
            AddToken(m, "trou", "Hole");              // B21 Hole = Trou
            AddToken(m, "conge arete", "EdgeFillet");
            AddToken(m, "conge d'arete", "EdgeFillet");
            AddToken(m, "conge constant", "EdgeFillet");
            AddToken(m, "conge", "Fillet");
            AddToken(m, "conges", "EdgeFillet");
            AddToken(m, "chanfrein", "Chamfer");
            AddToken(m, "depouille", "Draft");
            AddToken(m, "coque", "Shell");
            AddToken(m, "nervure", "Rib");
            AddToken(m, "surface epaisse", "ThickSurface");
            AddToken(m, "repetition circulaire", "CircPattern");
            AddToken(m, "circulaire", "CircPattern");
            AddToken(m, "repetition rectangulaire", "RectPattern");
            AddToken(m, "rectangulaire", "RectPattern");
            AddToken(m, "corps principal", "PartBody");
            AddToken(m, "corpsprincipal", "PartBody");
            AddToken(m, "set geometrique", "Geometrical Set");
            AddToken(m, "setgeometrique", "Geometrical Set");

            // Origin planes
            AddToken(m, "xy plane", "xy plane");
            AddToken(m, "plan xy", "xy plane");
            AddToken(m, "yz plane", "yz plane");
            AddToken(m, "plan yz", "yz plane");
            AddToken(m, "zx plane", "zx plane");
            AddToken(m, "plan zx", "zx plane");

            // Dimension / parameter sub-name aliases (B21 catalogs)
            AddToken(m, "radius", "Radius");
            AddToken(m, "rayon", "Radius");
            AddToken(m, "diameter", "Diameter");
            AddToken(m, "diametre", "Diameter");
            AddToken(m, "start", "Start");
            AddToken(m, "debut", "Start");
            AddToken(m, "end", "End");
            AddToken(m, "fin", "End");
            AddToken(m, "activity", "Activity");
            AddToken(m, "activite", "Activity");
            AddToken(m, "length", "Length");
            AddToken(m, "longueur", "Length");
            AddToken(m, "distance", "Length");
            AddToken(m, "depth", "Depth");
            AddToken(m, "profondeur", "Depth");
            AddToken(m, "pitch", "Pitch");
            AddToken(m, "pas", "Pitch");
            AddToken(m, "height", "Height");
            AddToken(m, "hauteur", "Height");
            AddToken(m, "width", "Width");
            AddToken(m, "largeur", "Width");
            AddToken(m, "thickness", "Thickness");
            AddToken(m, "epaisseur", "Thickness");
            AddToken(m, "angle", "Angle");
            AddToken(m, "ratio", "Ratio");
            AddToken(m, "fraction", "Ratio");
            AddToken(m, "deviation", "Deviation");
            AddToken(m, "thickthin1", "ThickThin1");
            AddToken(m, "epaisfin1", "ThickThin1");
            AddToken(m, "epais1", "ThickThin1");
            AddToken(m, "epaisseur1", "ThickThin1");
            AddToken(m, "thickthin2", "ThickThin2");
            AddToken(m, "epaisfin2", "ThickThin2");
            AddToken(m, "epais2", "ThickThin2");
            AddToken(m, "epaisseur2", "ThickThin2");
            AddToken(m, "firstlimit", "FirstLimit");
            AddToken(m, "premiere limite", "FirstLimit");
            AddToken(m, "secondlimit", "SecondLimit");
            AddToken(m, "seconde limite", "SecondLimit");
            AddToken(m, "merging distance", "Merging distance");
            AddToken(m, "distance de confusion", "Merging distance");
            AddToken(m, "angular threshold", "Angular threshold");
            AddToken(m, "seuil angulaire", "Angular threshold");
            AddToken(m, "circlenumber", "CircleNumber");
            AddToken(m, "nombre cercle", "CircleNumber");
            AddToken(m, "angularnumber", "AngularNumber");
            AddToken(m, "nombre angulaire", "AngularNumber");
            AddToken(m, "circlespacing", "CircleSpacing");
            AddToken(m, "espacement cercle", "CircleSpacing");
            AddToken(m, "angularspacing", "AngularSpacing");
            AddToken(m, "espacement angulaire", "AngularSpacing");
            AddToken(m, "rowinradialdir", "RowInRadialDir");
            AddToken(m, "rangee cercle", "RowInRadialDir");
            AddToken(m, "rowinangulardir", "RowInAngularDir");
            AddToken(m, "rangee angulaire", "RowInAngularDir");
            AddToken(m, "rotationangle", "RotationAngle");
            AddToken(m, "angle rotation", "RotationAngle");
            AddToken(m, "cstedgeribbon", "CstEdgeRibbon");
            AddToken(m, "ruban arete", "CstEdgeRibbon");
            AddToken(m, "angle1", "Angle1");
            AddToken(m, "angle 1", "Angle1");
            AddToken(m, "angle2", "Angle2");
            AddToken(m, "angle 2", "Angle2");
            AddToken(m, "rayon1", "Radius1");
            AddToken(m, "coordx", "CoordX");
            AddToken(m, "coordy", "CoordY");
            AddToken(m, "coordz", "CoordZ");
            // Kinematics (DMU) names
            AddToken(m, "mechanism", "Mechanism");
            AddToken(m, "mecanisme", "Mechanism");
            AddToken(m, "commands", "Commands");
            AddToken(m, "commandes", "Commands");
            AddToken(m, "command", "Command");
            AddToken(m, "commande", "Command");
            AddToken(m, "kintime", "KINTime");
            AddToken(m, "tempscin", "KINTime");
            AddToken(m, "temps", "KINTime");
            AddToken(m, "starting angle", "StartingAngle");
            AddToken(m, "startingangle", "StartingAngle");
            AddToken(m, "angle de depart", "StartingAngle");

            // Load embedded 7-language B21 .CATNls token catalog (FR, DE, IT, JA, KO, RU, ZH -> EN).
            // Existing hand-verified FR/EN entries take precedence so we never regress verified behavior.
            LoadMultiLangResource(m);
            // Ensure multi-language Mechanism & Geometrical Set aliases are always present.
            foreach (string alias in MechanismBaseAliases)
            {
                string key = NormalizeKey(alias);
                if (!m.ContainsKey(key)) m[key] = "Mechanism";
            }
            foreach (string alias in GeomSetBaseAliases)
            {
                string key = NormalizeKey(alias);
                if (!m.ContainsKey(key)) m[key] = "Geometrical Set";
            }
            foreach (string alias in PlaneBaseAliases)
            {
                string key = NormalizeKey(alias);
                if (!m.ContainsKey(key)) m[key] = "Plane";
            }
            AddToken(m, "hauptkorper", "PartBody");
            AddToken(m, "corpo principale", "PartBody");
            AddToken(m, "パーツボディ", "PartBody");
            AddToken(m, "파트 본체", "PartBody");
            AddToken(m, "основное тело", "PartBody");
            AddToken(m, "零件几何体", "PartBody");
            return m;
        }

        private static void LoadMultiLangResource(Dictionary<string, string> map)
        {
            try
            {
                System.Reflection.Assembly asm = System.Reflection.Assembly.GetExecutingAssembly();
                using (Stream stream = asm.GetManifestResourceStream("catia_tokens_multilang.tsv"))
                {
                    if (stream == null) return;
                    using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        string line;
                        int added = 0;
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line.Length == 0) continue;
                            string[] parts = line.Split('\t');
                            if (parts.Length < 3) continue;
                            string loc = parts[1].Trim();
                            string en = parts[2].Trim();
                            if (loc.Length == 0 || en.Length == 0) continue;
                            string key = NormalizeKey(loc);
                            if (key.Length == 0) continue;
                            if (!map.ContainsKey(key))
                            {
                                map[key] = en;
                                added++;
                            }
                        }
                        Log("Loaded multi-lang catalog resource: +" + added + " tokens (total=" + map.Count + ")");
                    }
                }
            }
            catch (Exception ex)
            {
                Log("LoadMultiLangResource failed: " + ex.Message);
            }
        }

        private static void AddToken(Dictionary<string, string> map, string alias, string canonical)
        {
            map[NormalizeKey(alias)] = canonical;
        }

        private static string NormalizeKey(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string decomposed = value.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(decomposed.Length);
            for (int i = 0; i < decomposed.Length; i++)
            {
                char c = decomposed[i];
                UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(c);
            }
            string result = sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant().Trim();
            while (result.IndexOf("  ", StringComparison.Ordinal) >= 0)
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        private static string CanonicalizeToken(string token)
        {
            string key = NormalizeKey(token);
            string canonical;
            if (CanonicalTokens.TryGetValue(key, out canonical)) return canonical;
            return token;
        }

        private static string CanonicalizeSegmentLower(string segment)
        {
            if (string.IsNullOrEmpty(segment)) return "";
            string key = NormalizeKey(segment);
            string baseName = key;
            string suffix = "";
            int dot = key.LastIndexOf('.');
            if (dot > 0 && dot < key.Length - 1 && IsAllDigits(key.Substring(dot + 1)))
            {
                baseName = key.Substring(0, dot);
                suffix = key.Substring(dot);
            }
            string canonical;
            if (CanonicalTokens.TryGetValue(baseName, out canonical))
            {
                return NormalizeKey(canonical) + suffix;
            }
            return baseName + suffix;
        }

        private static string CanonicalizePathLower(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            string[] parts = path.Split('\\');
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = CanonicalizeSegmentLower(parts[i]);
            }
            return string.Join("\\", parts);
        }

        private static bool ParameterPathsMatch(string requestedCanonical, string actualName)
        {
            if (string.IsNullOrEmpty(requestedCanonical) || string.IsNullOrEmpty(actualName)) return false;
            string actualCanonical = CanonicalizePathLower(actualName);
            if (string.Equals(actualCanonical, requestedCanonical, StringComparison.Ordinal)) return true;
            // CATIA's enumerated parameter names include the document prefix ("<Part>\\PartBody\\..."),
            // while the plugin uses paths relative to the document ("PartBody\\...").
            if (actualCanonical.EndsWith("\\" + requestedCanonical, StringComparison.Ordinal)) return true;
            if (requestedCanonical.EndsWith("\\" + actualCanonical, StringComparison.Ordinal)) return true;
            return false;
        }

        private static string ExtractNumericSuffix(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            int dot = name.LastIndexOf('.');
            if (dot >= 0 && dot < name.Length - 1 && IsAllDigits(name.Substring(dot + 1)))
            {
                return name.Substring(dot);
            }
            return "";
        }

        private static string BaseNameWithoutSuffix(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            string suffix = ExtractNumericSuffix(name);
            if (suffix.Length == 0) return name;
            return name.Substring(0, name.Length - suffix.Length);
        }

        private static bool IsAllDigits(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] < '0' || s[i] > '9') return false;
            }
            return true;
        }

        // ---------------------------------------------------------------------
        // COM name access and diagnostics
        // ---------------------------------------------------------------------

        private static string GetObjectName(object obj)
        {
            if (obj == null) return null;
            try
            {
                AnyObject any = obj as AnyObject;
                if (any != null) return any.Name;
            }
            catch
            {
            }
            try
            {
                object value = NewLateBinding.LateGet(obj, null, "Name", new object[0], null, null, null);
                return value as string;
            }
            catch
            {
                return null;
            }
        }

        private static bool SetObjectName(object obj, string newName)
        {
            if (obj == null || string.IsNullOrEmpty(newName)) return false;
            try
            {
                AnyObject any = obj as AnyObject;
                if (any != null)
                {
                    string name = newName;
                    any.set_Name(ref name);
                    return true;
                }
            }
            catch
            {
            }
            try
            {
                NewLateBinding.LateSet(obj, null, "Name", new object[] { newName }, null, null);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static int GetCount(object collection)
        {
            try
            {
                object value = NewLateBinding.LateGet(collection, null, "Count", new object[0], null, null, null);
                return Convert.ToInt32(value);
            }
            catch
            {
                int n = 0;
                IEnumerable enumerable = collection as IEnumerable;
                if (enumerable != null)
                {
                    foreach (object o in enumerable) n++;
                }
                return n;
            }
        }

        private static string DescribeCollection(object collection, int max)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                int count = GetCount(collection);
                int limit = Math.Min(count, max);
                for (int i = 1; i <= limit; i++)
                {
                    object item = null;
                    try
                    {
                        item = NewLateBinding.LateGet(collection, null, "Item", new object[] { i }, null, null, null);
                    }
                    catch { }
                    string n = GetObjectName(item);
                    if (sb.Length > 0) sb.Append(", ");
                    sb.Append("[" + i + "]=" + (n ?? "?"));
                }
                if (count > limit) sb.Append(", ... (+" + (count - limit) + ")");
            }
            catch (Exception ex)
            {
                sb.Append("(enumeration failed: " + ex.Message + ")");
            }
            return sb.ToString();
        }

        private static void LogHybridShapeFailure(HybridShapes shapes, string requested)
        {
            try { Log("GetHybridShape FAILED '" + requested + "'. Available: " + DescribeCollection(shapes, 200)); } catch { }
        }

        private static void LogShapeFailure(Shapes shapes, string requested)
        {
            try { Log("GetShape FAILED '" + requested + "'. Available: " + DescribeCollection(shapes, 100)); } catch { }
        }

        private static void LogHybridBodyFailure(HybridBodies hybridBodies, string requested)
        {
            try { Log("GetHybridBody FAILED '" + requested + "'. Available: " + DescribeCollection(hybridBodies, 50)); } catch { }
        }

        private static void LogParameterFailure(Parameters parameters, string requested)
        {
            try { Log("GetParameter FAILED '" + requested + "'. Available: " + DescribeCollection(parameters, 300)); } catch { }
        }

        private static void LogBodyFailure(Bodies bodies, string requested)
        {
            try { Log("GetBody FAILED '" + requested + "'. Available: " + DescribeCollection(bodies, 50)); } catch { }
        }

        private static void Log(string message)
        {
            try
            {
                lock (LogLock)
                {
                    string dir = Path.GetDirectoryName(LogPath);
                    if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                    File.AppendAllText(LogPath,
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + message + Environment.NewLine,
                        Encoding.UTF8);
                }
            }
            catch
            {
            }
        }
    }
}
