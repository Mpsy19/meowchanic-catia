# Meowchanic for CATIA V5

Open-source mechanical design plugin for **CATIA V5** providing parametric generators for gears, sprockets & chains, bearings, threads/taps, springs, and text-to-sketch—built as a standalone **.NET Framework 4.8.1** (`AnyCPU`) WinForms application with **zero third-party DLL dependencies**.

> **Disclaimer:** Meowchanic is an independent open-source project and is **not affiliated with, endorsed by, or sponsored by Dassault Systèmes**, SKF, FAG, or any other bearing/spring manufacturer. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Active Modules (v1.1)

| Toolbar Button | Included Generators |
|---|---|
| **Gear** | Spur (Single/Pair), Helical (Single/Pair), Internal (Single/Pair), Bevel (Single/Pair), Spiral Bevel (Single/Pair), Rack & Pinion, Worm & Wheel |
| **Sprocket** | Sprocket (Type A catalog, 804 sizes) & Chain Mechanism |
| **Bearing** | 10 standard families (Deep Groove, Angular Contact, Thrust, Double Direction Thrust, Double Row Angular Contact, Self-Aligning, Cylindrical Roller, Cylindrical Roller Thrust, Tapered Roller, Spherical Roller Thrust) |
| **Thread/Tap** | Bolt & Nut assembly generator (ISO Metric coarse/fine + custom, taper-collapse guard) & Thread on Part (3D helical groove with Reverse/OK workflow) |
| **Spring** | Compression Spring & Mold Spring (533 entries with luminance-derived contrast & Load Class text column) |
| **Text to Sketch** | Converts text strings and Windows fonts into CATIA drafting polylines / sketches |

## CATIA Compatibility

| CATIA Version | Architecture | Status |
|---|---|---|
| **CATIA P3 V5-6R2018 (B28 SP6)** | 64-bit (`x64`) | **Verified** (Auto EN & multi-language runtime normalization) |
| **CATIA V5 R21 (B21)** | 32-bit (`x86`) | **Untested in v1.1** (dual-version late-dispatch layer retained; retest on a B21 host before production use) |

### Key v1.1 Improvements
- **Dual-version COM compatibility:** All 575 typed call sites on the 10 B21/B28 drifted COM interfaces routed through name-based `IDispatch` helpers (`IlAudit`: 0 drifted calls).
- **Zero external dependencies:** Removed legacy activation/trial/payment/MySQL code, Automatic Drafting, and all 3 third-party DLLs.
- **Locale-safe math & validation:** Accepts both `.` and `,` decimals regardless of Windows regional settings (fixing a 10× scaling bug on French Windows); invariant Knowledgeware formulas; unified `MeowFoundations.RunModule` error handling and input persistence (`%LOCALAPPDATA%\meowchanic-catia\last_inputs.tsv`).
- **Gear & thread engineering fixes:** Fixed Helical Gear reading wrong tab controls (`psi`, thickness, bore), Internal Gear Pair hardcoded 20° angle, Bolt & Nut self-intersecting helical `Slot` width (`0.875·P` with ISO `P/8` crest flat), collapsing tapered-bolt detection, and `Thread on Part` guards.
- **Responsive DPI-aware UI:** Docks `SPF1` to the right half of the working area (full height, resizable/maximizable), PerMonitorV2 DPI manifest, narrow-stacked / wide-two-column layout, fixed bottom action bar, and mutual-exclusive `Single`/`Pair` buttons.
- **Reusable catalog tables:** Search (`Ctrl+F` / `/`), numeric sort, frozen header & designation column, `30 px` rows, `10 pt` font, selection summary, keyboard-only Generate (`Arrows` + `Enter`), and Mold Spring `TextOn(bg)` luminance contrast with cyan focus border and `Load Class` text column.

## Build & Run

### Prerequisites
- Windows 10/11
- **Microsoft .NET Framework 4.8.1 Developer Pack**
- CATIA V5 installed and running when generating geometry

### Build with MSBuild
```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" `
  work\Meowchanic.csproj /p:Configuration=Release /p:Platform=AnyCPU /t:Rebuild
```
Output executable: `work\dev\meowchanic-catia\bin\meowchanic-catia.exe` (keep the `DB\` and `assets\` folders beside it).

### Unit Tests & IL Audit
```powershell
# Pure mechanical math & validation unit tests (no CATIA required)
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:exe /out:work\tools\tests\MechanicalMathTests.exe /r:System.Windows.Forms.dll `
  work\tools\tests\MechanicalMathTests.cs `
  work\decompiled\src\SPCATIAV4\SPCATIAV4.MeowFoundations.cs `
  work\decompiled\src\SPCATIAV4\SPCATIAV4.MechanicalMath.cs
.\work\tools\tests\MechanicalMathTests.exe

# Verify zero typed call sites on the 10 B21/B28 drifted COM interfaces
.\work\tools\b28com\IlAudit.exe work\dev\meowchanic-catia\bin\meowchanic-catia.exe work\analysis\il_audit.txt
```

### Packaging / Installer
- A portable release archive script/package is provided under `work\release\`.
- An Inno Setup installer definition is provided at [work/packaging/meowchanic.iss](work/packaging/meowchanic.iss) (compile with Inno Setup 6 `ISCC.exe` to generate a Windows installer/uninstaller).

## Documentation
- [CONTRIBUTING.md](CONTRIBUTING.md) — Developer & pull-request guidelines
- [AGENTS.md](AGENTS.md) — Repository guide and invariants for AI coding agents
- [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) — Catalog data, interop, and trademark notices
- [LICENSE](LICENSE) — MIT License
