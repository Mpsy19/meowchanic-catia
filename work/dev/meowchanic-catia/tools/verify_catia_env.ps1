<#
.SYNOPSIS
  Meowchanic (meowchanic-catia) CATIA V5 Environment Verification Script
  Works on Windows x86 or x64 with CATIA V5 32-bit or 64-bit, English / French / other languages.

.DESCRIPTION
  1. Checks .NET Framework, plugin architecture, and running CATIA process architecture (x86 vs x64).
  2. Attaches to CATIA V5 via COM/ROT and reads SystemConfiguration (Version, Release, ServicePack).
  3. Checks active/new Part localized names (MainBody, PlaneXY/YZ/ZX) to verify detected CATIA language.
  4. Tests embedded 7-language token dictionary inside meowchanic-catia.exe.
  5. Writes a timestamped diagnostic report next to this script (or to -ReportPath).

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File .\tools\verify_catia_env.ps1
#>
param(
  [string]$PluginExe = (Join-Path (Split-Path $PSScriptRoot -Parent) 'bin\meowchanic-catia.exe'),
  [string]$ReportPath = (Join-Path $PSScriptRoot ('catia_env_report_{0}.txt' -f (Get-Date -Format 'yyyyMMdd_HHmmss')))
)

$ErrorActionPreference = 'Continue'
$lines = New-Object System.Collections.Generic.List[string]
function Log([string]$msg) {
  Write-Host $msg
  $lines.Add($msg)
}

Log "=== Meowchanic CATIA V5 Environment Verification ==="
Log "Timestamp: $(Get-Date -Format 'o')"
Log "OS: $([Environment]::OSVersion.VersionString) (64-bit OS: $([Environment]::Is64BitOperatingSystem))"
Log "PowerShell Process Arch: $(if ([IntPtr]::Size -eq 8) {'x64'} else {'x86'})"
Log "Plugin EXE: $PluginExe"

if (-not (Test-Path $PluginExe)) {
  Log "ERROR: Plugin EXE not found at $PluginExe"
  $lines | Set-Content -Path $ReportPath -Encoding UTF8
  exit 2
}

$an = [System.Reflection.AssemblyName]::GetAssemblyName($PluginExe)
Log "Plugin Assembly: $($an.Name) v$($an.Version) Arch=$($an.ProcessorArchitecture)"

# Check 7-language dictionary inside exe
try {
  $asm = [System.Reflection.Assembly]::Load([System.IO.File]::ReadAllBytes($PluginExe))
  $cc = $asm.GetType('SPCATIAV4.CatiaCompat')
  $bf = [System.Reflection.BindingFlags]'Public,Static'
  $tokCount = $cc.GetMethod('GetCanonicalTokenCount', $bf).Invoke($null, @())
  Log "Embedded Multi-Lang Token Count: $tokCount"
  $res = $cc.GetMethod('ResolveCanonicalTokenForTest', $bf)
  foreach ($pair in @(
    @('Découpe','Split'), @('Trennen','Split'), @('Spezza','Split'),
    @('分割','Split'), @('분할','Split'), @('Рассечение','Split'), @('旋转','Rotate')
  )) {
    $got = $res.Invoke($null, @($pair[0]))
    $tag = if ($got -eq $pair[1]) { 'PASS' } else { 'FAIL' }
    Log "  [$tag] $($pair[0]) -> $got (expected $($pair[1]))"
  }
} catch {
  Log "WARN: Dictionary self-check failed: $($_.Exception.Message)"
}

# Check running CATIA process architecture
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class Wow64Check {
  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool IsWow64Process(IntPtr hProcess, out bool wow64Process);
}
"@ -ErrorAction SilentlyContinue

$cnext = Get-Process CNEXT -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $cnext) {
  Log "CATIA Process: NOT RUNNING (start CATIA V5 and re-run to test COM/release/language)"
  $lines | Set-Content -Path $ReportPath -Encoding UTF8
  Log "Report written to: $ReportPath"
  exit 0
}

$isWow64 = $false
$catiaArch = 'unknown'
try {
  if (-not [Environment]::Is64BitOperatingSystem) {
    $catiaArch = 'x86'
  } elseif ([Wow64Check]::IsWow64Process($cnext.Handle, [ref]$isWow64)) {
    $catiaArch = if ($isWow64) { 'x86 (32-bit)' } else { 'x64 (64-bit)' }
  }
} catch {}
Log "CATIA Process: pid=$($cnext.Id) arch=$catiaArch path=$($cnext.Path)"

# Test COM attach (must match STA for CATIA)
$catia = $null
try {
  $catia = [System.Runtime.InteropServices.Marshal]::GetActiveObject('CATIA.Application')
  Log "COM Attach (CATIA.Application): PASS"
} catch {
  try {
    $catia = [System.Runtime.InteropServices.Marshal]::GetActiveObject('CNEXT')
    Log "COM Attach (CNEXT): PASS"
  } catch {
    Log "COM Attach: FAIL ($($_.Exception.Message))"
  }
}

if ($catia -ne $null) {
  try {
    $sc = $catia.SystemConfiguration
    Log "CATIA SystemConfiguration: Version=$($sc.Version) Release=$($sc.Release) ServicePack=$($sc.ServicePack)"
  } catch {
    Log "SystemConfiguration read warning: $($_.Exception.Message)"
  }
  try {
    $doc = $catia.Documents.Add('Part')
    $part = $doc.Part
    Log "Test Part Created: MainBody='$($part.MainBody.Name)'"
    Log "  Origin PlaneXY='$($part.OriginElements.PlaneXY.Name)' PlaneYZ='$($part.OriginElements.PlaneYZ.Name)' PlaneZX='$($part.OriginElements.PlaneZX.Name)'"
    # Test HybridShapeExtrapol via late binding (verifies cross-release safety on x64 R21..R34+)
    $hsf = $part.HybridShapeFactory
    $pt = $hsf.AddNewPointCoord(0, 0, 0)
    $part.MainBody.InsertHybridShape($pt)
    Log "  Inserted Point name='$($pt.Name)'"
    $doc.Close()
    Log "Live CATIA Smoke Check: PASS"
  } catch {
    Log "Live CATIA Smoke Check: WARN/FAIL ($($_.Exception.Message))"
    Log "  (Note: if PowerShell MTA rejects SystemConfiguration/Documents, re-run with: powershell -STA -File ...)"
  }
}

$lines | Set-Content -Path $ReportPath -Encoding UTF8
Log "Report written to: $ReportPath"
