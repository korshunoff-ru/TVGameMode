param(
    [Parameter(Mandatory = $true)][string]$SourceConfig,
    [string[]]$Languages = @("en", "ru"),
    [string]$Executable = "",
    [string]$OutputDirectory = "docs/images"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
if (-not $Executable) { $Executable = Join-Path $root "artifacts/latest/portable/TvGameMode.App.exe" }

Add-Type -AssemblyName System.Drawing, System.Security, UIAutomationClient, UIAutomationTypes
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class Win {
  [StructLayout(LayoutKind.Sequential)] public struct Point { public int X, Y; }
  [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left, Top, Right, Bottom; }
  [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out Rect r);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint flags);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
  [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(Point p);
  [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint flags);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extra);
}
"@

[Win]::SetProcessDPIAware() | Out-Null

$HwndTopmost = [IntPtr](-1)
$NoMoveNoSizeFlags = 0x0003
$AncestorRoot = 2
$LogicalWindowWidth = 880
$DemoTvIp = "192.168.1.50"

function Protect-DemoPairing {
    $json = "{`"android@$DemoTvIp`":`"demo`"}"
    $bytes = [System.Security.Cryptography.ProtectedData]::Protect([Text.Encoding]::UTF8.GetBytes($json), $null, "CurrentUser")
    [Convert]::ToBase64String($bytes)
}

function New-DemoConfig([string]$language, [string]$directory, [bool]$isConfigured) {
    $config = Get-Content -Raw -Encoding UTF8 $SourceConfig | ConvertFrom-Json
    $config.smartTv.name = "Living Room TV"
    $config.smartTv.ip = $DemoTvIp
    $config.smartTv.mac = "AA:BB:CC:DD:EE:FF"
    $config.smartTv.uuid = "00000000-0000-0000-0000-000000000000"
    $config.app.autostart = $false
    $config.app.startMinimized = $false
    $config.app | Add-Member -NotePropertyName autoUpdate -NotePropertyValue $false -Force
    $config.app | Add-Member -NotePropertyName language -NotePropertyValue $language -Force
    $config.smartTv.steamLink = $false
    $config | Add-Member -NotePropertyName secrets -NotePropertyValue (Protect-DemoPairing) -Force
    if ($language -eq "en") { $config.profiles.pc.audio.name = "Headphones" }
    if (-not $isConfigured) {
        $config.displays.pc = $null
        $config.displays.tv = $null
        $config.profiles.pc.audio = $null
        $config.profiles.tv.audio = $null
    }
    New-Item -ItemType Directory -Force (Join-Path $directory "data"), (Join-Path $directory "logs") | Out-Null
    $config | ConvertTo-Json -Depth 20 | Set-Content -Encoding UTF8 (Join-Path $directory "data/config.json")
}

function Read-Label([string]$language, [string]$key) {
    $file = if ($language -eq "en") { "Strings.resx" } else { "Strings.$language.resx" }
    $resources = [xml](Get-Content -Raw -Encoding UTF8 (Join-Path $root "src/TvGameMode.App/Resources/$file"))
    ($resources.root.data | Where-Object { $_.name -eq $key }).value
}

function Save-Window([IntPtr]$handle, [string]$path) {
    $rect = New-Object Win+Rect
    [Win]::GetWindowRect($handle, [ref]$rect) | Out-Null
    $bitmap = New-Object System.Drawing.Bitmap ($rect.Right - $rect.Left), ($rect.Bottom - $rect.Top)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $context = $graphics.GetHdc()
    [Win]::PrintWindow($handle, $context, 2) | Out-Null
    $graphics.ReleaseHdc($context)
    $bitmap.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $graphics.Dispose(); $bitmap.Dispose()
}

function Click-InWindow([IntPtr]$handle, [int]$x, [int]$y) {
    $point = New-Object Win+Point
    $point.X = $x; $point.Y = $y
    $owner = [Win]::GetAncestor([Win]::WindowFromPoint($point), $AncestorRoot)
    if ($owner -ne $handle) { throw "The point ($x, $y) does not belong to the application window, the click was skipped" }
    [Win]::SetCursorPos($x, $y) | Out-Null
    Start-Sleep -Milliseconds 250
    [Win]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 100
    [Win]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 1500
}

function Click-Text([IntPtr]$handle, [string]$text) {
    $window = [System.Windows.Automation.AutomationElement]::FromHandle($handle)
    $name = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $text)
    $element = $window.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $name)
    if ($null -eq $element) { throw "No element with the text '$text' was found" }
    $box = $element.Current.BoundingRectangle
    Click-InWindow $handle ([int]($box.X + $box.Width / 2)) ([int]($box.Y + $box.Height / 2))
}

function Invoke-Application([string]$language, [bool]$isConfigured, [scriptblock]$capture) {
    $workDirectory = Join-Path ([IO.Path]::GetTempPath()) "tvgm-shots-$language"
    if (Test-Path $workDirectory) { Remove-Item $workDirectory -Recurse -Force }
    New-DemoConfig $language $workDirectory $isConfigured
    $env:DataDirectory = Join-Path $workDirectory "data"
    $env:LogDirectory = Join-Path $workDirectory "logs"
    $process = Start-Process -FilePath $Executable -PassThru
    try {
        $deadline = (Get-Date).AddSeconds(30)
        while ($process.MainWindowHandle -eq 0 -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 300; $process.Refresh() }
        if ($process.MainWindowHandle -eq 0) { throw "The application window did not appear" }
        Start-Sleep -Seconds 2
        $handle = $process.MainWindowHandle
        [Win]::SetWindowPos($handle, $HwndTopmost, 0, 0, 0, 0, $NoMoveNoSizeFlags) | Out-Null
        [Win]::SetForegroundWindow($handle) | Out-Null
        Start-Sleep -Milliseconds 800
        & $capture $handle
    }
    finally {
        if (-not $process.HasExited) { Stop-Process -Id $process.Id -Force; $process.WaitForExit() }
        Remove-Item $workDirectory -Recurse -Force -ErrorAction SilentlyContinue
    }
}

function Save-Settings([IntPtr]$handle, [string]$language, [string]$target) {
    Save-Window $handle (Join-Path $target "dashboard.png")
    $rect = New-Object Win+Rect
    [Win]::GetWindowRect($handle, [ref]$rect) | Out-Null
    $scale = ($rect.Right - $rect.Left) / $LogicalWindowWidth
    Click-InWindow $handle ([int]($rect.Right - 100 * $scale)) ([int]($rect.Top + 26 * $scale))
    Save-Window $handle (Join-Path $target "settings-play-on-tv.png")
    Click-Text $handle (Read-Label $language "PageTvConnection")
    Save-Window $handle (Join-Path $target "settings-tv-connection.png")
}

function Save-Wizard([IntPtr]$handle, [string]$target) {
    Save-Window $handle (Join-Path $target "welcome.png")
}

foreach ($language in $Languages) {
    $target = Join-Path $root "$OutputDirectory/$language"
    New-Item -ItemType Directory -Force $target | Out-Null
    Invoke-Application $language $true { param($handle) Save-Settings $handle $language $target }
    Invoke-Application $language $false { param($handle) Save-Wizard $handle $target }
    Write-Host "Captured $language into $target"
}
