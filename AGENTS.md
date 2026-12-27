# AGENTS.md — Meowchanic (`meowchanic-catia`) Engineering Guide

Authoritative reference for future AI coding agents and maintainers working in this repository.

## 1. Project Summary
- **App:** Standalone C# WinForms plugin for **CATIA V5** (`SPCATIAV4` namespace, `meowchanic-catia.exe`).
- **Toolchain:** `.NET Framework 4.8.1 Developer Pack`, `MSBuild` (`ToolsVersion="4.0"`), `AnyCPU`, zero third-party DLLs.
- **Primary project file:** `work\Meowchanic.csproj` (legacy `.rsp` files were removed in v1.1.0 cleanup).
- **Target CATIA versions:**
  - **CATIA P3 V5-6R2018 (B28 SP6, x64):** Active development & verified target (Auto EN + multi-language runtime normalization).
  - **CATIA V5 R21 (B21, x86):** Dual-version compatibility preserved in code; **untested in v1.1** until retested on a B21 host.

## 2. Repository Map
| Path | Purpose |
|---|---|
| `work\Meowchanic.csproj` | Canonical MSBuild project (`Release\|AnyCPU`, `v4.8.1`, embeds `work\app.manifest`) |
| `work\app.manifest` | `PerMonitorV2` / `PerMonitor` / `System` DPI awareness manifest |
| `work\decompiled\src\SPCATIAV4\` | All plugin source files, forms (`SPF1`, `SPF2`, `FormChainSelection`, `InProcess`), and engineering modules |
| `work\decompiled\src\SPCATIAV4\SPCATIAV4.CatiaCompat.cs` | **Dual-version B21/B28 COM interop** (`IDispatch` helpers, multi-language feature/parameter normalization, path resolution) |
| `work\decompiled\src\SPCATIAV4\SPCATIAV4.MeowFoundations.cs` | Locale-safe parsing (`TryParseNumber`, `ParseDouble`, `ParseDecimal`, `ParseInt`, `FormatInvariant`), `ValidationResult`, `RunModule`, unique naming, input persistence (`%LOCALAPPDATA%\meowchanic-catia\last_inputs.tsv`) |
| `work\decompiled\src\SPCATIAV4\SPCATIAV4.MechanicalMath.cs` | Pure CATIA-free gear & thread math + validation rules (unit-tested independently) |
| `work\decompiled\src\SPCATIAV4\SPCATIAV4.MeowValidation.cs` | Form-level validators wired into `SPF1.cs` `RunModule` calls |
| `work\decompiled\src\SPCATIAV4\SPCATIAV4.MeowTheme.cs` | Dark CAD theme (`#13161E` base, `#38BDF8` accent); skips overriding Mold Spring colors |
| `work\decompiled\src\SPCATIAV4\SPCATIAV4.MeowLayout.cs` | Right-half docking, `AutoScaleMode.Dpi`, outer `TableLayoutPanel` (`MeowShell`), responsive narrow/wide split, fixed bottom action bar, `Single`/`Pair` button toggles |
| `work\decompiled\src\SPCATIAV4\SPCATIAV4.MeowCatalogTable.cs` | Reusable searchable/sortable table wrapper for all 10 bearings + Sprocket + 2 springs, plus `TextOn(Color bg)` luminance helper |
| `work\tools\b28com\IlAudit.exe` | Compiled IL scanner — **must report `0` typed call sites** on the 10 B21/B28 drifted COM interfaces |
| `work\tools\tests\MechanicalMathTests.cs` | CATIA-free unit test suite (39+ checks) |
| `work\tools\tests\Phase34B28Runner.cs` | Live fresh-B28 runner (9 gear pairs/edge cases, 10 seeded random Bolt & Nut cases, 3 Thread on Part guards) |
| `work\tools\tests\Phase56VisualTest.cs` | Automated layout, docking, catalog table, Mold Spring contrast, search/sort preservation, and screenshot harness |
| `work\tools\b28_module_test.ps1` | End-to-end WinForms UI driver against fresh CATIA B28 |
| `work\dev\meowchanic-catia\DB\` | Engineering catalog `.txt` files (bearings, sprockets, compression & mold springs) |
| `work\packaging\meowchanic.iss` | Inno Setup 6 installer script (when `ISCC.exe` is available) |

## 3. Active vs Removed Modules
- **Active (6 `SPF2` toolbar buttons):**
  1. **Gear:** Spur, Helical, Internal, Bevel, Spiral Bevel, Rack & Pinion (Single & Pair), Worm & Wheel.
  2. **Sprocket:** Sprocket Type A & Chain Mechanism.
  3. **Bearing:** 10 bearing families (6 Ball + 4 Roller).
  4. **Thread/Tap:** Bolt & Nut assembly + Thread on Part (3D helical groove with Preview / Reverse / OK).
  5. **Spring:** Compression Spring & Mold Spring (with Rectangular button).
  6. **Text to Sketch:** Uses `DRAFTINGITF.DrawingText` and `SelectDraftingPolylines` — **DO NOT delete `DRAFTINGITF.DrawingText`!**
- **Removed in v1.1 (do NOT reintroduce):**
  - Automatic Drafting (`ModuleDrawingFromPart`, `SPF2.Button4`, 10 unused `DRAFTINGITF` interfaces).
  - Activation, trial, licensing, payment, and database code (`activation.cs`, `KeyGenerator.cs`, `ModuleBuyActivationCode*`, `ModuleConnectMySQL.cs`, `ModuleGetSerial.cs`, `ModuleTrialTime.cs`, `ModuleWebDisk.cs`, `serialcheck.cs`, `SPF3`).
  - All 3 external DLLs (`MySql.Data.dll`, `RestSharp.dll`, `Newtonsoft.Json.dll`).
  - `Farsi Tools`, `Airfoil`, `3D Spline by Equation`, `Save As Assistant`, and orphaned `TabPageAutomaticDrafting` controls.

## 4. Non-Negotiable Invariants
1. **COM Interop (B21 + B28):** 10 embedded `[ComImport]` interfaces reuse identical GUIDs across B21 and B28 with shifted vtable/`DispId` slots. Never emit direct typed calls on those interfaces; route through `CatiaCompat` name-based `IDispatch` helpers. Always run `IlAudit.exe` after changes and verify **`0` typed drifted call sites**.
2. **Locale Safety:** Development machines may run French/European Windows (decimal comma `,`).
   - Always parse user text via `MeowFoundations.ParseDouble` / `ParseDecimal` / `ParseInt` / `TryParseNumber` — **never** `Conversions.ToDouble(textBox.Text)`.
   - Always format numbers injected into CATIA Knowledgeware formulas using `MeowFoundations.FormatInvariant(...)` (`.` decimal point).
3. **SPF1 Lifecycle:**
   - Every action button goes through `MeowFoundations.RunModule(form, stepName, action, validate, closeOnSuccess)`.
   - On success, `SPF1` closes automatically and returns to the `SPF2` toolbar (`SPF1_FormClosed`). Exception: multi-step flows (`ButtonPreveiw_Click` / `ButtonReverse_Click` in Thread on Part) pass `closeOnSuccess: false`.
   - On validation or runtime error, `SPF1` stays open / restores with all user inputs intact.
4. **Known Module Specifics (Do Not Regress):**
   - `ModuleHelicalGearSingle` / `Pair` use transverse module `m` (`rp = m * Z / 2`) and read `psiHelicalTextBox`, `TextBoxHelicalTick`, `TextBoxHelicalBoreDia` (NOT `TextBoxHelixAngle`, `thickSpureTextBox`, `borediameterSpureTextBox`).
   - `ModuleInternalGearPair` reads `aSpureTextBox` (was hardcoded to `20.0`).
   - `ModuleThreadTap`: `TextBoxNutDiameter` is the **nut minor diameter (D1 ≤ bolt nominal d)**; `TextBoxAngle` is the **shank taper angle (0° for straight bolt)**. Cutting triangle uses ISO `P/8` crest flat (`halfGrooveWidth = 0.4375 * P`, `0.01 * P` radial clearance) so helical turns never self-intersect. Validation blocks tapered bolts whose tip radius collapses below thread depth.
   - `MoldSpringDB`: fixed reader loop (reads line 1, skips blank lines → `533` rows). `MeowCatalogTable.TextOn(bg)` derives foreground color for both normal & selected states; `MeowTheme` must NOT override Mold Spring row colors.
5. **Protected Environment Artifacts:** Never modify the CATIA installation, `C:\Windows\Temp\acct.catvbs`, or Recycle Bin items.
6. **Git History Policy:** This repository was published from a **clean orphan commit** with zero legacy secrets or binaries. Never push old pre-v1.1 baseline commits, secrets, or compiled build outputs.

## 5. Standard Verification Commands
```powershell
# 1. Build Release|AnyCPU (.NET 4.8.1)
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" `
  work\Meowchanic.csproj /p:Configuration=Release /p:Platform=AnyCPU /t:Rebuild /nologo /v:minimal

# 2. IL audit (must exit 0 with 0 drifted calls)
.\work\tools\b28com\IlAudit.exe work\dev\meowchanic-catia\bin\meowchanic-catia.exe work\analysis\il_audit.txt

# 3. Pure math & validation unit tests (no CATIA needed)
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:exe /out:work\tools\tests\MechanicalMathTests.exe /r:System.Windows.Forms.dll `
  work\tools\tests\MechanicalMathTests.cs `
  work\decompiled\src\SPCATIAV4\SPCATIAV4.MeowFoundations.cs `
  work\decompiled\src\SPCATIAV4\SPCATIAV4.MechanicalMath.cs
.\work\tools\tests\MechanicalMathTests.exe

# 4. Layout, docking, catalog tables & Mold Spring contrast (run from bin dir so DB\ resolves)
& $csc /nologo /target:exe /platform:anycpu /out:work\tools\tests\Phase56VisualTest.exe `
  /r:System.Windows.Forms.dll /r:System.Drawing.dll work\tools\tests\Phase56VisualTest.cs
Copy-Item work\tools\tests\Phase56VisualTest.exe work\dev\meowchanic-catia\bin\ -Force
Push-Location work\dev\meowchanic-catia\bin; .\Phase56VisualTest.exe; Pop-Location
Remove-Item work\dev\meowchanic-catia\bin\Phase56VisualTest.exe -Force

# 5. Live fresh-CATIA B28 gear & thread matrix (22 checks, replayable seed)
& $csc /nologo /target:exe /platform:anycpu /out:work\tools\tests\Phase34B28Runner.exe `
  /r:Microsoft.VisualBasic.dll /r:System.Windows.Forms.dll work\tools\tests\Phase34B28Runner.cs
.\work\tools\tests\Phase34B28Runner.exe --seed 20261227
```

## 6. Workflow Tips for Future Agents
- Always test CATIA automation against a **fresh** `CNEXT.exe` instance and close stray `CNEXT` / `meowchanic-catia` processes afterward.
- When changing WinForms layout, run `Phase56VisualTest.exe` and visually inspect the PNGs in `work\shots\` — automated bounds checks alone miss text clipping and duplicate buttons.
- Do not call `b28_module_test.ps1` with `-SetEditValues` blindly when `last_inputs.tsv` exists; clear or back up `%LOCALAPPDATA%\meowchanic-catia\last_inputs.tsv` when testing default state.
