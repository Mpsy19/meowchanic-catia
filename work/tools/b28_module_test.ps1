param(
  [Parameter(Mandatory=$true)][string]$Prefix,
  [Parameter(Mandatory=$true)][string]$LauncherButton,
  [int]$OuterTabIndex = -1,
  [int]$NestedTabIndex = -1,
  [int]$InnermostTabIndex = -1,
  [string]$RadioButtonText = "",
  [string]$ActionButton = "Ok",
  [string[]]$SetEditValues = @(),
  [int]$WaitSec = 120,
  [switch]$FreshCatia,
  [switch]$NoProbes,
  [switch]$KeepPluginOpen,
  [switch]$SkipScreenshots,
  [int]$CatiaTimeoutSec = 150,
  [int]$PluginTimeoutSec = 35
)
# B28-only module test driver. New file; does not modify active scripts or source.
# Launches a fresh plugin process with a per-run MEOWCHANIC_COMPAT_LOG, drives the
# WinForms UI, captures .NET/dialog evidence, and runs the late-bound probes.
$ErrorActionPreference = 'Continue'
$root = 'C:\Users\Lenovo\Desktop\meowchanic-catia\work'
$tools = Join-Path $root 'tools'
$shots = Join-Path $root 'shots'
$analysis = Join-Path $root 'analysis'
if (-not (Test-Path -LiteralPath $analysis)) { New-Item -ItemType Directory -Path $analysis -Force | Out-Null }
$exe = Join-Path $root 'dev\meowchanic-catia\bin\meowchanic-catia.exe'
$cnextExe = 'C:\Program Files\Dassault Systemes\B28\win_b64\code\bin\CNEXT.exe'
$cnextDir = Split-Path $cnextExe

$runLog = Join-Path $analysis ("b28_live_{0}-run.log" -f $Prefix)
$compatLog = Join-Path $analysis ("b28_live_{0}-compat.log" -f $Prefix)
$winFile = Join-Path $analysis ("b28_live_{0}-windows.txt" -f $Prefix)
$treeFile = Join-Path $analysis ("b28_live_{0}-tree.txt" -f $Prefix)
$geomFile = Join-Path $analysis ("b28_live_{0}-geometry.txt" -f $Prefix)
$stpFile = Join-Path $analysis ("b28_live_{0}.stp" -f $Prefix)

foreach ($f in @($runLog, $compatLog, $winFile, $treeFile, $geomFile, $stpFile)) {
  if (Test-Path -LiteralPath $f) { Remove-Item -LiteralPath $f -Force -ErrorAction SilentlyContinue }
}

function Log([string]$msg) {
  $line = "[{0:HH:mm:ss.fff}] {1}" -f (Get-Date), $msg
  Write-Host $line
  Add-Content -LiteralPath $runLog -Value $line -Encoding UTF8
}

Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
public static class B28Win {
  public delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc cb, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumChildWindows(IntPtr p, EnumProc cb, IntPtr l);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder sb, int max);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder sb, int max);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll")] public static extern bool IsWindowEnabled(IntPtr h);
  [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
  [DllImport("user32.dll", CharSet=CharSet.Unicode, EntryPoint="SendMessageW")] public static extern IntPtr SendMessageText(IntPtr h, uint msg, IntPtr w, string l);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr SendMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int cmd);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
  [DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(uint access, bool inherit, uint pid);
  [DllImport("kernel32.dll")] public static extern IntPtr VirtualAllocEx(IntPtr proc, IntPtr addr, uint size, uint type, uint prot);
  [DllImport("kernel32.dll")] public static extern bool VirtualFreeEx(IntPtr proc, IntPtr addr, uint size, uint type);
  [DllImport("kernel32.dll")] public static extern bool ReadProcessMemory(IntPtr proc, IntPtr addr, out RECT buf, int size, out int read);
  [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left, Top, Right, Bottom; }
  public class WinInfo { public long Hwnd; public uint Pid; public string Title; public string Cls; public bool Vis; public bool Enabled; public int L, T, R, B; }
  public class ChildInfo { public long Hwnd; public string Text; public string Cls; public bool Vis; public bool Enabled; public int L, T, R, B; }
  static string TextOf(IntPtr h) { var sb = new StringBuilder(1024); GetWindowText(h, sb, 1024); return sb.ToString(); }
  static string ClassOf(IntPtr h) { var sb = new StringBuilder(256); GetClassName(h, sb, 256); return sb.ToString(); }
  public static List<WinInfo> TopWindows() {
    var list = new List<WinInfo>();
    EnumWindows((h, l) => {
      uint pid; GetWindowThreadProcessId(h, out pid);
      RECT r; GetWindowRect(h, out r);
      list.Add(new WinInfo { Hwnd = h.ToInt64(), Pid = pid, Title = TextOf(h), Cls = ClassOf(h), Vis = IsWindowVisible(h), Enabled = IsWindowEnabled(h), L = r.Left, T = r.Top, R = r.Right, B = r.Bottom });
      return true;
    }, IntPtr.Zero);
    return list;
  }
  public static List<ChildInfo> Children(long parent) {
    var list = new List<ChildInfo>();
    EnumChildWindows(new IntPtr(parent), (h, l) => {
      RECT r; GetWindowRect(h, out r);
      list.Add(new ChildInfo { Hwnd = h.ToInt64(), Text = TextOf(h), Cls = ClassOf(h), Vis = IsWindowVisible(h), Enabled = IsWindowEnabled(h), L = r.Left, T = r.Top, R = r.Right, B = r.Bottom });
      return true;
    }, IntPtr.Zero);
    return list;
  }
  public static bool ClickTabByIndex(long tabHwnd, int index) {
    IntPtr h = new IntPtr(tabHwnd);
    int count = SendMessage(h, 0x1304, IntPtr.Zero, IntPtr.Zero).ToInt32();
    if (index < 0 || index >= count) return false;
    uint pid; GetWindowThreadProcessId(h, out pid);
    IntPtr proc = OpenProcess(0x0038, false, pid);
    if (proc == IntPtr.Zero) return false;
    IntPtr remote = IntPtr.Zero;
    try {
      remote = VirtualAllocEx(proc, IntPtr.Zero, 16, 0x1000, 0x04);
      if (remote == IntPtr.Zero) return false;
      IntPtr ok = SendMessage(h, 0x130A, new IntPtr(index), remote);
      if (ok == IntPtr.Zero) return false;
      RECT r; int read;
      if (!ReadProcessMemory(proc, remote, out r, 16, out read) || read < 16) return false;
      int x = (r.Left + r.Right) / 2;
      int y = (r.Top + r.Bottom) / 2;
      IntPtr lparam = new IntPtr((y << 16) | (x & 0xFFFF));
      SendMessage(h, 0x0201, new IntPtr(1), lparam);
      SendMessage(h, 0x0202, IntPtr.Zero, lparam);
      return true;
    } finally {
      if (remote != IntPtr.Zero) VirtualFreeEx(proc, remote, 0, 0x8000);
      CloseHandle(proc);
    }
  }
  public static bool ClickChild(long parent, string text) {
    var kids = Children(parent);
    ChildInfo hit = null;
    foreach (var k in kids) {
      if (!k.Vis) continue;
      if (k.Cls.IndexOf("BUTTON", StringComparison.OrdinalIgnoreCase) < 0) continue;
      if (k.Text == text || (text.Length > 0 && k.Text != null && k.Text.StartsWith(text, StringComparison.OrdinalIgnoreCase))) { hit = k; break; }
    }
    if (hit == null) return false;
    return PostMessage(new IntPtr(hit.Hwnd), 0x00F5, IntPtr.Zero, IntPtr.Zero);
  }
  public static string Capture(long hwnd, string path) {
    try {
      IntPtr h = new IntPtr(hwnd);
      if (!IsWindow(h)) return "not-a-window";
      ShowWindow(h, 9);
      SetForegroundWindow(h);
      System.Threading.Thread.Sleep(350);
      RECT r; if (!GetWindowRect(h, out r)) return "GetWindowRect failed";
      int w = r.Right - r.Left; int ht = r.Bottom - r.Top;
      if (w <= 0 || ht <= 0) return "bad rect " + w + "x" + ht;
      using (var bmp = new System.Drawing.Bitmap(w, ht)) {
        using (var g = System.Drawing.Graphics.FromImage(bmp)) {
          g.CopyFromScreen(r.Left, r.Top, 0, 0, new System.Drawing.Size(w, ht));
        }
        bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
      }
      return "saved " + w + "x" + ht;
    } catch (Exception ex) { return "ERR " + ex.Message; }
  }
}
"@

function Get-TopWindows { return [B28Win]::TopWindows() }
function Find-PluginWindow([uint32]$procId, [string]$titlePattern) {
  return (Get-TopWindows | Where-Object { $_.Pid -eq $procId -and $_.Vis -and $_.Title -match $titlePattern } | Select-Object -First 1)
}

function Save-FullText([long]$hwnd, [string]$outFile) {
  & (Join-Path $tools 'fulltext.ps1') -Hwnd $hwnd -Out $outFile | Out-Null
}

function Run-ExeCapture([string]$exePath, [string]$argLine, [string]$outFile, [int]$timeoutMs) {
  $psi = New-Object System.Diagnostics.ProcessStartInfo
  $psi.FileName = $exePath
  if ($argLine) { $psi.Arguments = $argLine }
  $psi.UseShellExecute = $false
  $psi.RedirectStandardOutput = $true
  $psi.RedirectStandardError = $true
  $psi.CreateNoWindow = $true
  $p = New-Object System.Diagnostics.Process
  $p.StartInfo = $psi
  try {
    [void]$p.Start()
    $outTask = $p.StandardOutput.ReadToEndAsync()
    $errTask = $p.StandardError.ReadToEndAsync()
    if (-not $p.WaitForExit($timeoutMs)) {
      try { $p.Kill() } catch {}
      $txt = "[TIMEOUT after ${timeoutMs}ms]`r`n"
      try { $txt += $outTask.GetAwaiter().GetResult() } catch {}
      try { $txt += $errTask.GetAwaiter().GetResult() } catch {}
      [IO.File]::WriteAllText($outFile, $txt, [Text.Encoding]::UTF8)
      return $false
    }
    $txt = ""
    try { $txt += $outTask.GetAwaiter().GetResult() } catch {}
    try { $txt += $errTask.GetAwaiter().GetResult() } catch {}
    [IO.File]::WriteAllText($outFile, $txt, [Text.Encoding]::UTF8)
    return $true
  } catch {
    [IO.File]::WriteAllText($outFile, ("[LAUNCH ERROR] " + $_.Exception.Message), [Text.Encoding]::UTF8)
    return $false
  }
}

Log "=== B28 module test starting: Prefix=$Prefix Launcher='$LauncherButton' Outer=$OuterTabIndex Nested=$NestedTabIndex Inner=$InnermostTabIndex Radio='$RadioButtonText' Action='$ActionButton' WaitSec=$WaitSec FreshCatia=$FreshCatia ==="
Log ("PowerShell 64-bit=" + [Environment]::Is64BitProcess + " session=" + (Get-Process -Id $PID).SessionId + " user=" + [Environment]::UserName)

# ---------- 1. CATIA ----------
$cn = Get-Process CNEXT -ErrorAction SilentlyContinue | Select-Object -First 1
$needStart = $true
if (-not $FreshCatia -and $cn) {
  $path = $null
  try { $path = $cn.Path } catch {}
  if ($path -and $path -like '*\B28\*') { $needStart = $false }
}
if ($FreshCatia) {
  Log "FreshCatia requested: stopping plugin and CNEXT"
  Get-Process meowchanic-catia -ErrorAction SilentlyContinue | ForEach-Object { try { $_.Kill() } catch {} }
  Get-Process CNEXT -ErrorAction SilentlyContinue | ForEach-Object { try { $_.Kill() } catch {} }
  Start-Sleep -Seconds 2
  $needStart = $true
}
if ($needStart) {
  Log "Starting B28 CNEXT: $cnextExe"
  Start-Process -FilePath $cnextExe -WorkingDirectory $cnextDir | Out-Null
  $deadline = (Get-Date).AddSeconds($CatiaTimeoutSec)
  $ready = $false
  $dismissed = 0
  $sawAnyWindow = $false
  while ((Get-Date) -lt $deadline) {
    Start-Sleep -Milliseconds 1500
    $cn = Get-Process CNEXT -ErrorAction SilentlyContinue | Select-Object -First 1
    if (-not $cn) { continue }
    $tw = Get-TopWindows
    $cnWins = @($tw | Where-Object { $_.Pid -eq $cn.Id -and $_.Vis -and $_.Title })
    if ($cnWins.Count -gt 0) { $sawAnyWindow = $true }
    $restore = $tw | Where-Object { $_.Pid -eq $cn.Id -and $_.Vis -and $_.Title -match 'Restauration d.environnement' } | Select-Object -First 1
    if ($restore) {
      $clicked = $false
      foreach ($btnText in @('&No', 'No', 'Non')) {
        if ([B28Win]::ClickChild($restore.Hwnd, $btnText)) { $clicked = $true; break }
      }
      Log ("Dismiss restore dialog hwnd={0} title='{1}' clicked={2}" -f $restore.Hwnd, $restore.Title, $clicked)
      $dismissed++
      Start-Sleep -Seconds 2
      continue
    }
    $main = $tw | Where-Object { $_.Pid -eq $cn.Id -and $_.Vis -and $_.Title -match '^CATIA V5' -and $_.Cls -notmatch '#32770' } | Select-Object -First 1
    if ($main) {
      Log ("CATIA ready pid={0} hwnd={1} title='{2}' class='{3}' dismissed={4}" -f $cn.Id, $main.Hwnd, $main.Title, $main.Cls, $dismissed)
      $ready = $true
      break
    }
  }
  if (-not $ready) {
    Log "CATIA startup timeout after ${CatiaTimeoutSec}s"
    $cn = Get-Process CNEXT -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($cn) {
      Get-TopWindows | Where-Object { $_.Pid -eq $cn.Id -and $_.Title } | ForEach-Object {
        Log ("  CNEXT window hwnd={0} vis={1} cls='{2}' title='{3}'" -f $_.Hwnd, $_.Vis, $_.Cls, $_.Title)
      }
    }
    exit 1
  }
} else {
  $cn = Get-Process CNEXT -ErrorAction SilentlyContinue | Select-Object -First 1
  $main = Get-TopWindows | Where-Object { $_.Pid -eq $cn.Id -and $_.Vis -and $_.Title -match '^CATIA V5' -and $_.Cls -notmatch '#32770' } | Select-Object -First 1
  Log ("Reusing CATIA pid={0} hwnd={1} title='{2}' path='{3}'" -f $cn.Id, $(if ($main) { $main.Hwnd } else { '?' }), $(if ($main) { $main.Title } else { '?' }), $cn.Path)
}
$cnPid = [uint32](Get-Process CNEXT -ErrorAction SilentlyContinue | Select-Object -First 1).Id

# ---------- 2. Fresh plugin ----------
Get-Process meowchanic-catia -ErrorAction SilentlyContinue | ForEach-Object { try { $_.Kill() } catch {} }
Start-Sleep -Milliseconds 700
Log "Launching plugin with MEOWCHANIC_COMPAT_LOG=$compatLog"
$env:MEOWCHANIC_COMPAT_LOG = $compatLog
$proc = Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) -PassThru
Remove-Item Env:MEOWCHANIC_COMPAT_LOG -ErrorAction SilentlyContinue
Log "Plugin pid=$($proc.Id)"

$deadline = (Get-Date).AddSeconds($PluginTimeoutSec)
$toolbar = $null
while ((Get-Date) -lt $deadline) {
  Start-Sleep -Milliseconds 700
  if (-not (Get-Process -Id $proc.Id -ErrorAction SilentlyContinue)) { break }
  $toolbar = Find-PluginWindow ([uint32]$proc.Id) 'Meowchanic Toolbar'
  if ($toolbar) { break }
}
if (-not $toolbar) {
  Log "Toolbar not found (plugin exited or timeout)"
  Get-TopWindows | Where-Object { $_.Pid -eq $proc.Id -and $_.Title } | ForEach-Object { Log ("  plugin window hwnd={0} vis={1} cls='{2}' title='{3}'" -f $_.Hwnd, $_.Vis, $_.Cls, $_.Title) }
  exit 2
}
Log ("Toolbar hwnd={0} title='{1}'" -f $toolbar.Hwnd, $toolbar.Title)

# ---------- 3. Click launcher ----------
if (-not [B28Win]::ClickChild($toolbar.Hwnd, $LauncherButton)) {
  Log "Launcher button '$LauncherButton' not found. Visible buttons:"
  [B28Win]::Children($toolbar.Hwnd) | Where-Object { $_.Vis -and $_.Cls -match 'BUTTON' } | ForEach-Object { Log ("  h={0} text='{1}' enabled={2}" -f $_.Hwnd, $_.Text, $_.Enabled) }
  try { $proc.Kill() } catch {}
  exit 2
}
Log "Posted BM_CLICK to launcher '$LauncherButton'"

$deadline = (Get-Date).AddSeconds(25)
$spf1 = $null
while ((Get-Date) -lt $deadline) {
  Start-Sleep -Milliseconds 700
  if (-not (Get-Process -Id $proc.Id -ErrorAction SilentlyContinue)) { break }
  $cand = Find-PluginWindow ([uint32]$proc.Id) 'Meowchanic . CATIA V5 Plugin'
  if ($cand) {
    $kids = [B28Win]::Children($cand.Hwnd)
    if ($kids | Where-Object { $_.Cls -match 'SysTabControl32' }) { $spf1 = $cand; break }
  }
}
if (-not $spf1) {
  Log "SPF1 window not found"
  Get-TopWindows | Where-Object { $_.Pid -eq $proc.Id -and $_.Title } | ForEach-Object { Log ("  plugin window hwnd={0} vis={1} cls='{2}' title='{3}'" -f $_.Hwnd, $_.Vis, $_.Cls, $_.Title) }
  try { $proc.Kill() } catch {}
  exit 3
}
Start-Sleep -Milliseconds 500
Log ("SPF1 hwnd={0} title='{1}'" -f $spf1.Hwnd, $spf1.Title)

function Get-VisibleTabControls([long]$winHwnd) {
  return @([B28Win]::Children($winHwnd) | Where-Object { $_.Vis -and $_.Cls -match 'SysTabControl32' })
}

# ---------- 4. Tabs ----------
if ($OuterTabIndex -ge 0) {
  $tabs = Get-VisibleTabControls $spf1.Hwnd
  if ($tabs.Count -lt 1) { Log "No visible outer tab control"; try { $proc.Kill() } catch {}; exit 4 }
  $ok = [B28Win]::ClickTabByIndex($tabs[0].Hwnd, $OuterTabIndex)
  Log ("Outer tab: h={0} index={1} ok={2} (visible tabs count={3})" -f $tabs[0].Hwnd, $OuterTabIndex, $ok, $tabs.Count)
  Start-Sleep -Milliseconds 700
}
if ($NestedTabIndex -ge 0) {
  $tabs = Get-VisibleTabControls $spf1.Hwnd
  if ($tabs.Count -lt 2) { Log ("Nested tab requested but visible tab controls={0}" -f $tabs.Count); try { $proc.Kill() } catch {}; exit 4 }
  $ok = [B28Win]::ClickTabByIndex($tabs[1].Hwnd, $NestedTabIndex)
  Log ("Nested tab: h={0} index={1} ok={2} (visible tabs count={3})" -f $tabs[1].Hwnd, $NestedTabIndex, $ok, $tabs.Count)
  Start-Sleep -Milliseconds 700
}
if ($InnermostTabIndex -ge 0) {
  $tabs = Get-VisibleTabControls $spf1.Hwnd
  if ($tabs.Count -lt 1) { Log "Innermost tab requested but no visible tab control"; try { $proc.Kill() } catch {}; exit 4 }
  $target = $tabs[$tabs.Count - 1]
  $ok = [B28Win]::ClickTabByIndex($target.Hwnd, $InnermostTabIndex)
  Log ("Innermost tab: h={0} index={1} ok={2} (visible tabs count={3})" -f $target.Hwnd, $InnermostTabIndex, $ok, $tabs.Count)
  Start-Sleep -Milliseconds 700
}

# ---------- 5. Radio button ----------
if ($RadioButtonText -ne "") {
  $kids = [B28Win]::Children($spf1.Hwnd)
  $hit = $kids | Where-Object { $_.Vis -and $_.Cls -match 'BUTTON' -and $_.Text -eq $RadioButtonText } | Select-Object -First 1
  if (-not $hit) { $hit = $kids | Where-Object { $_.Vis -and $_.Cls -match 'BUTTON' -and $_.Text -like $RadioButtonText } | Select-Object -First 1 }
  if (-not $hit) {
    Log "Radio/button '$RadioButtonText' not found. Visible buttons:"
    $kids | Where-Object { $_.Vis -and $_.Cls -match 'BUTTON' } | ForEach-Object { Log ("  h={0} text='{1}'" -f $_.Hwnd, $_.Text) }
    try { $proc.Kill() } catch {}
    exit 4
  }
  [void][B28Win]::PostMessage([IntPtr]$hit.Hwnd, 0x00F5, [IntPtr]::Zero, [IntPtr]::Zero)
  Log ("Clicked radio/button h={0} text='{1}'" -f $hit.Hwnd, $hit.Text)
  Start-Sleep -Milliseconds 600
}

# ---------- 6. Edit values ----------
if ($SetEditValues.Count -gt 0) {
  $kids = [B28Win]::Children($spf1.Hwnd)
  $edits = @($kids | Where-Object { $_.Vis -and $_.Cls -match 'EDIT' } | Sort-Object T, L)
  Log ("Visible EDIT controls={0}; values to set={1}" -f $edits.Count, $SetEditValues.Count)
  if ($edits.Count -lt $SetEditValues.Count) {
    foreach ($e in $edits) { Log ("  edit h={0} ({1},{2}) text='{3}'" -f $e.Hwnd, $e.L, $e.T, $e.Text) }
    try { $proc.Kill() } catch {}
    exit 6
  }
  for ($i = 0; $i -lt $SetEditValues.Count; $i++) {
    $e = $edits[$i]
    [void][B28Win]::SendMessageText([IntPtr]$e.Hwnd, 0x000C, [IntPtr]::Zero, [string]$SetEditValues[$i])
    Log ("Set edit h={0} at ({1},{2}) old='{3}' new='{4}'" -f $e.Hwnd, $e.L, $e.T, $e.Text, $SetEditValues[$i])
    Start-Sleep -Milliseconds 200
  }
}

# ---------- 7. Action button ----------
$kids = [B28Win]::Children($spf1.Hwnd)
$action = $kids | Where-Object { $_.Vis -and $_.Cls -match 'BUTTON' -and ($_.Text -eq $ActionButton -or $_.Text -like $ActionButton) } | Select-Object -First 1
if (-not $action) {
  Log "Action button '$ActionButton' not found. Visible buttons:"
  $kids | Where-Object { $_.Vis -and $_.Cls -match 'BUTTON' } | ForEach-Object { Log ("  h={0} text='{1}' enabled={2}" -f $_.Hwnd, $_.Text, $_.Enabled) }
  try { $proc.Kill() } catch {}
  exit 5
}
if (-not $action.Enabled) {
  Log ("WARN action button h={0} text='{1}' is disabled; clicking anyway" -f $action.Hwnd, $action.Text)
}
$clickedAt = Get-Date
[void][B28Win]::PostMessage([IntPtr]$action.Hwnd, 0x00F5, [IntPtr]::Zero, [IntPtr]::Zero)
Log ("Clicked action button h={0} text='{1}' enabled={2}; waiting up to {3}s" -f $action.Hwnd, $action.Text, $action.Enabled, $WaitSec)

# ---------- 8. Wait loop ----------
$deadline = (Get-Date).AddSeconds($WaitSec)
$outcome = 'timeout'
$errHwnd = 0
$stable = 0
$dialogSeen = @{}
while ((Get-Date) -lt $deadline) {
  Start-Sleep -Milliseconds 1500
  if (-not (Get-Process -Id $proc.Id -ErrorAction SilentlyContinue)) { $outcome = 'exited'; break }
  $tw = Get-TopWindows
  $pWins = @($tw | Where-Object { $_.Pid -eq $proc.Id -and $_.Vis -and $_.Title })
  $exc = $pWins | Where-Object { $_.Title -match 'Microsoft \.NET Framework' } | Select-Object -First 1
  if ($exc) {
    $outcome = 'exception'; $errHwnd = $exc.Hwnd
    Log ("Detected .NET exception dialog hwnd={0} title='{1}' class='{2}' elapsed={3:n1}s" -f $exc.Hwnd, $exc.Title, $exc.Cls, ((Get-Date) - $clickedAt).TotalSeconds)
    if (-not $SkipScreenshots) {
      Log ("Exception screenshot: " + [B28Win]::Capture($exc.Hwnd, (Join-Path $shots ("b28_live_{0}-exception.png" -f $Prefix))))
    }
    $exeDir = Join-Path $tools 'clickmsg.ps1'
    & $exeDir -Hwnd $exc.Hwnd -Text '&Details' 2>&1 | Out-File -Encoding UTF8 (Join-Path $analysis ("b28_live_{0}-exception-click.txt" -f $Prefix))
    Start-Sleep -Milliseconds 900
    Save-FullText $exc.Hwnd (Join-Path $analysis ("b28_live_{0}-exception.txt" -f $Prefix))
    Log ("Saved exception details to b28_live_{0}-exception.txt" -f $Prefix)
    if (-not $SkipScreenshots) {
      Log ("Exception screenshot after Details: " + [B28Win]::Capture($exc.Hwnd, (Join-Path $shots ("b28_live_{0}-exception-details.png" -f $Prefix))))
    }
    break
  }
  $dlg = $pWins | Where-Object { $_.Hwnd -ne $spf1.Hwnd -and $_.Title -notmatch 'Meowchanic Toolbar' -and $_.Cls -match '#32770' } | Select-Object -First 1
  if ($dlg) {
    $outcome = 'dialog'; $errHwnd = $dlg.Hwnd
    Log ("Detected plugin dialog hwnd={0} title='{1}' class='{2}' elapsed={3:n1}s" -f $dlg.Hwnd, $dlg.Title, $dlg.Cls, ((Get-Date) - $clickedAt).TotalSeconds)
    if (-not $SkipScreenshots) {
      Log ("Dialog screenshot: " + [B28Win]::Capture($dlg.Hwnd, (Join-Path $shots ("b28_live_{0}-dialog.png" -f $Prefix))))
    }
    Save-FullText $dlg.Hwnd (Join-Path $analysis ("b28_live_{0}-dialog.txt" -f $Prefix))
    break
  }
  $returnedWin = $pWins | Where-Object { $_.Title -match 'Meowchanic Toolbar|Meowchanic . CATIA V5 Plugin' } | Select-Object -First 1
  if ($returnedWin) {
    $stable++
    if ($stable -ge 2) {
      $outcome = if ($returnedWin.Title -match 'Meowchanic Toolbar') { 'returned-toolbar' } else { 'returned' }
      break
    }
  } else {
    $stable = 0
  }
}
$elapsed = ((Get-Date) - $clickedAt).TotalSeconds
Log ("Wait loop ended: outcome=$outcome elapsed={0:n1}s" -f $elapsed)

# Also look for any unexpected visible CNEXT dialogs (INFO only)
try {
  $tw = Get-TopWindows
  $cnDialogs = @($tw | Where-Object { $_.Pid -eq $cnPid -and $_.Vis -and $_.Title -match 'Erreur|Error|Exception|Avertissement|Warning' })
  foreach ($d in $cnDialogs) { Log ("CNEXT dialog hwnd={0} class='{1}' title='{2}'" -f $d.Hwnd, $d.Cls, $d.Title) }
} catch {}

# ---------- 9. Evidence ----------
Log "Capturing window list, tree, geometry"
# full window list (external helper kept for consistency with prior evidence)
try { & (Join-Path $tools 'winlist.ps1') '' | Out-File -Encoding UTF8 $winFile } catch { Log ("winlist failed: " + $_.Exception.Message) }
# include visible plugin and CNEXT windows (plus plugin hidden windows) in run log
try {
  Get-TopWindows | Where-Object { ($_.Pid -eq $proc.Id -or $_.Pid -eq $cnPid) -and $_.Title -and ($_.Vis -or $_.Pid -eq $proc.Id) } | ForEach-Object {
    Log ("  win hwnd={0} pid={1} vis={2} en={3} cls='{4}' rect=({5},{6})-({7},{8}) title='{9}'" -f $_.Hwnd, $_.Pid, $_.Vis, $_.Enabled, $_.Cls, $_.L, $_.T, $_.R, $_.B, $_.Title)
  }
} catch {}

# Capture .NET Runtime / Application Error / WER crash events for this click window
try {
  $eventFile = Join-Path $analysis ("b28_live_{0}-events.txt" -f $Prefix)
  if (Test-Path -LiteralPath $eventFile) { Remove-Item -LiteralPath $eventFile -Force -ErrorAction SilentlyContinue }
  $evStart = $clickedAt.AddSeconds(-3)
  $events = @(Get-WinEvent -FilterHashtable @{LogName='Application'; StartTime=$evStart} -ErrorAction SilentlyContinue |
    Where-Object { $_.Message -match 'meowchanic-catia\.exe' -and $_.ProviderName -match '^\.NET Runtime$|^Application Error$|^Windows Error Reporting$' } |
    Sort-Object TimeCreated)
  if ($events.Count -gt 0) {
    $evText = New-Object System.Text.StringBuilder
    foreach ($ev in $events) {
      [void]$evText.AppendLine("=== " + $ev.TimeCreated.ToString('yyyy-MM-dd HH:mm:ss.fff') + " | " + $ev.ProviderName + " | EventId=" + $ev.Id + " | " + $ev.LevelDisplayName + " ===")
      [void]$evText.AppendLine($ev.Message)
      [void]$evText.AppendLine()
    }
    [IO.File]::WriteAllText($eventFile, $evText.ToString(), [Text.Encoding]::UTF8)
    Log ("Saved {0} crash event(s) to b28_live_{1}-events.txt" -f $events.Count, $Prefix)
    $netEv = $events | Where-Object { $_.ProviderName -eq '.NET Runtime' } | Select-Object -First 1
    if ($netEv) {
      $lines = @($netEv.Message -split "`r?`n" | Where-Object { $_ -match 'Exception Info:| at ' })
      foreach ($ln in ($lines | Select-Object -First 9)) { Log ("  " + $ln.Trim()) }
    }
  }
} catch { Log ("Event capture failed: " + $_.Exception.Message) }

if (-not $SkipScreenshots) {
  $cnMain = Get-TopWindows | Where-Object { $_.Pid -eq $cnPid -and $_.Vis -and $_.Title -match '^CATIA V5' -and $_.Cls -notmatch '#32770' } | Select-Object -First 1
  if ($cnMain) {
    Log ("CATIA screenshot: " + [B28Win]::Capture($cnMain.Hwnd, (Join-Path $shots ("b28_live_{0}-catia.png" -f $Prefix))))
  }
  $spfAfter = Find-PluginWindow ([uint32]$proc.Id) 'Meowchanic . CATIA V5 Plugin'
  if ($spfAfter) {
    Log ("SPF1 screenshot: " + [B28Win]::Capture($spfAfter.Hwnd, (Join-Path $shots ("b28_live_{0}-spf1.png" -f $Prefix))))
  }
}

if (-not $NoProbes) {
  $treeOk = Run-ExeCapture (Join-Path $tools 'comtest\treeprobe.exe') '' $treeFile 45000
  Log "treeprobe completed=$treeOk"
  $geomOk = Run-ExeCapture (Join-Path $tools 'comtest\geometryprobe.exe') ('"' + $stpFile + '"') $geomFile 90000
  Log "geometryprobe completed=$geomOk"
}

if (Test-Path -LiteralPath $compatLog) {
  Log ("Compat log size=" + (Get-Item -LiteralPath $compatLog).Length + " lines=" + (Get-Content -LiteralPath $compatLog | Measure-Object -Line).Lines)
} else {
  Log "Compat log was not created!"
}

# ---------- 10. Cleanup plugin (leave CATIA) ----------
if (-not $KeepPluginOpen) {
  try { if (Get-Process -Id $proc.Id -ErrorAction SilentlyContinue) { $proc.Kill(); Log "Killed plugin pid=$($proc.Id)" } } catch { Log ("Kill plugin failed: " + $_.Exception.Message) }
} else {
  Log "KeepPluginOpen: leaving plugin pid=$($proc.Id) alive"
}

switch ($outcome) {
  'returned' { exit 0 }
  'returned-toolbar' { exit 0 }
  'exception' { exit 10 }
  'dialog' { exit 11 }
  'exited' { exit 12 }
  default { exit 13 }
}
