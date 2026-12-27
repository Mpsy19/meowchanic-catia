# Contributing to Meowchanic

Thank you for contributing to **Meowchanic for CATIA V5**!

## Development Setup
1. Windows 10/11 with **Microsoft .NET Framework 4.8.1 Developer Pack**.
2. Clone the repository and build `work\Meowchanic.csproj`:
   ```powershell
   & "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" `
     work\Meowchanic.csproj /p:Configuration=Release /p:Platform=AnyCPU /t:Rebuild
   ```
3. Run the CATIA-free unit tests (`MechanicalMathTests.cs`) and the IL audit (`IlAudit.exe`).

## Critical Engineering Rules
1. **Never introduce typed COM calls on B21/B28 drifted interfaces.** Route them through `CatiaCompat` name-based `IDispatch` helpers and confirm `IlAudit.exe` reports `0` typed call sites.
2. **Keep number parsing and formula generation locale-safe.** Use `MeowFoundations.ParseDouble` / `ParseDecimal` / `ParseInt` / `TryParseNumber` for user inputs and `MeowFoundations.FormatInvariant(...)` whenever embedding numbers into CATIA Knowledgeware formulas.
3. **Wrap new module actions in `MeowFoundations.RunModule(...)`** with a `MeowValidation` validator so invalid inputs block before creating CATIA documents and successful runs close `SPF1` back to the `SPF2` toolbar (pass `closeOnSuccess: false` only for multi-step preview flows like Thread on Part).
4. **Preserve Mold Spring accessibility.** Do not override row colors in `MeowTheme`; always compute foreground color using `MeowCatalogTable.TextOn(bg)` and keep the `Load Class` text column.
5. **Keep the repo standalone and secret-free.** Do not add third-party DLLs, credentials, activation/trial logic, personal paths, or generated binaries.

## Verification Checklist for PRs
- [ ] `MSBuild Release|AnyCPU` succeeds with `0` errors.
- [ ] `IlAudit.exe` reports `0` typed drifted call sites.
- [ ] `MechanicalMathTests.exe` passes 100%.
- [ ] Any UI changes pass `Phase56VisualTest.cs` and are visually checked at half-screen and wide widths.
- [ ] Any CATIA geometry changes are tested against a fresh CATIA instance (state the CATIA release tested, e.g., B28 SP6).
