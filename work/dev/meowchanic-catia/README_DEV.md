# Meowchanic (`meowchanic-catia`) — Developer Notes (v1.1.0)

This directory holds the runtime layout used during local development (`DB\`, `assets\`, `temp\`, `tools\`, and build output `bin\`).
For the full project overview, see the root [README.md](../../../README.md).
For architecture invariants and verification commands, see [AGENTS.md](../../../AGENTS.md).

## Runtime Folder Layout
- `bin\meowchanic-catia.exe` — Standalone `AnyCPU` (`.NET Framework 4.8.1`) executable with **zero third-party DLL dependencies** (gitignored; built by `work\Meowchanic.csproj`).
- `DB\` — Standard gear, bearing, sprocket, compression spring, and mold spring catalog `.txt` files.
- `assets\` — `meowchanic.ico`, `meowchanic_logo_512.png`, and `cat_paw_light.png`.
- `temp\` — Scratch directory for generated temporary files and `OpenMeowchanicFromCatia.catvbs`.
- `tools\verify_catia_env.ps1` — Standalone script to inspect CATIA version, bitness, and language.

## Rebuilding
```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" `
  work\Meowchanic.csproj /p:Configuration=Release /p:Platform=AnyCPU /t:Rebuild /nologo /v:minimal
```

## Logs
- Compatibility log: `bin\catia_compat_log.txt` (falls back to `%LOCALAPPDATA%\meowchanic-catia\catia_compat_log.txt` if `bin\` is read-only).
- Override log path via the `MEOWCHANIC_COMPAT_LOG` environment variable.
- Saved module inputs: `%LOCALAPPDATA%\meowchanic-catia\last_inputs.tsv`.
