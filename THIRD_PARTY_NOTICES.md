# Third-Party Notices & Disclaimers

## Trademark & Non-Affiliation Disclaimer
- **CATIA** and **Dassault Systèmes** are trademarks or registered trademarks of Dassault Systèmes SE.
- **Meowchanic (`meowchanic-catia`)** is an independent open-source project and is **not affiliated with, endorsed by, sponsored by, or certified by Dassault Systèmes** or any bearing, chain, or spring manufacturer (e.g., SKF, FAG, DIN/ISO standards bodies).

## Runtime Dependencies
- **None (third-party DLLs):** Meowchanic v1.1 ships as a standalone `.NET Framework 4.8.1` (`AnyCPU`) executable using only standard Microsoft .NET Framework assemblies (`System.*`, `Microsoft.VisualBasic`).
- Previous third-party DLLs (`MySql.Data.dll`, `RestSharp.dll`, `Newtonsoft.Json.dll`) were completely removed in v1.1.

## Engineering Catalog Data
- Bearing, sprocket, compression spring, and mold spring tables under `work\dev\meowchanic-catia\DB\` contain standardized dimensional reference values (e.g., DIN 625, ISO metric threads, standard mold spring sizes). Users should verify dimensions against official manufacturer datasheets before manufacturing.

## Fonts, Icons & Diagrams
- UI typography uses the system **Segoe UI** font family provided by Microsoft Windows (no font files are redistributed).
- The Meowchanic application icon and logo assets live under `work\assets\meowchanic\`.
- Technical reference preview images are embedded inside WinForms `.resources` files for UI illustration.

## COM Interop Declarations
- Minimal `[ComImport]` interface definitions under `work\decompiled\src\` represent public CATIA V5 Automation type library interfaces (`INFITF`, `MECMOD`, `PARTITF`, `HybridShapeTypeLib`, `KnowledgewareTypeLib`, `ProductStructureTypeLib`, `KinTypeLib`, `CATAssemblyTypeLib`, `DRAFTINGITF.DrawingText`) used strictly to automate a user's locally installed, licensed copy of CATIA V5. No Dassault Systèmes binaries, DLLs, or type libraries are redistributed.
