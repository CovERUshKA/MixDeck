#Requires -Version 7.0
# Run only on a fresh, disposable GitHub-hosted Windows runner.
$ErrorActionPreference = 'Stop'
if (!$IsWindows -or $env:GITHUB_ACTIONS -cne 'true' -or $env:RUNNER_OS -ne 'Windows' -or
    $env:INSTALLER_RUNNER -ne 'github-hosted' -or $env:GITHUB_RUN_ID -notmatch '^\d+$' -or
    !$env:RUNNER_TEMP -or ![IO.Path]::IsPathFullyQualified($env:RUNNER_TEMP) -or
    !(Test-Path -LiteralPath $env:RUNNER_TEMP -PathType Container)) {
    throw 'This installation test requires a GitHub-hosted Windows runner.'
}

$downloads = Join-Path $PSScriptRoot '../packages/download'
$setup = (Get-Item -LiteralPath "$downloads/MixDeck-Setup.exe").FullName
$expected = (Get-FileHash -LiteralPath "$downloads/MixDeck-Standalone.exe" -Algorithm SHA256).Hash
$folder = Join-Path $env:RUNNER_TEMP "Проверка MixDeck $([guid]::NewGuid().ToString('N'))"
$player = Join-Path $folder 'MixDeck.exe'
$uninstall = Join-Path $folder 'unins000.exe'
$link = Join-Path ([Environment]::GetFolderPath('Programs')) 'MixDeck.lnk'
$desktop = Join-Path ([Environment]::GetFolderPath('DesktopDirectory')) 'MixDeck.lnk'
$key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{DA6BE72A-DF90-4907-BDE4-25D51BE84360}_is1'
if (Test-Path -LiteralPath $folder,$link,$desktop,$key | Where-Object { $_ }) {
    throw 'A previous installation or test path already exists.'
}

function Invoke-InnoTest([string]$File, [string]$Options) {
    $process = Start-Process -FilePath $File -ArgumentList $Options -WindowStyle Hidden -PassThru -Wait
    if ($process.ExitCode -ne 0) { throw "$File exited with code $($process.ExitCode)." }
}

$quiet = '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART'
Invoke-InnoTest $setup ($quiet + ' /NOCLOSEAPPLICATIONS /DIR="' + $folder + '"')
try {
    if ((Get-FileHash -LiteralPath $player -Algorithm SHA256).Hash -ne $expected) {
        throw 'Installed MixDeck.exe differs from the standalone build.'
    }
    if (Test-Path -LiteralPath $desktop) { throw 'The optional desktop shortcut was created by default.' }
    $registered = Get-ItemPropertyValue -LiteralPath $key -Name InstallLocation
    if ([IO.Path]::TrimEndingDirectorySeparator($registered) -ne $folder) { throw 'Incorrect InstallLocation.' }
    if (!(Test-Path -LiteralPath $link -PathType Leaf)) { throw 'Missing user Start menu shortcut.' }
    # Read the Unicode target through Explorer. WScript.Shell can return an
    # ANSI rendering of a link on hosts with a different system code page.
    $shell = New-Object -ComObject Shell.Application
    $programs = $shell.NameSpace([IO.Path]::GetDirectoryName($link))
    $entry = $programs.ParseName([IO.Path]::GetFileName($link))
    $target = $entry.GetLink.Path
    Write-Host "Start menu target [$target], expected [$player]"
    if (!$target -or [IO.Path]::GetFullPath($target) -ne [IO.Path]::GetFullPath($player)) {
        throw 'Incorrect shortcut target.'
    }
    if ((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $expected) {
        throw 'Shortcut does not resolve to the installed application.'
    }
    # A second install should reuse this directory and honor the optional desktop task.
    Invoke-InnoTest $setup ($quiet + ' /NOCLOSEAPPLICATIONS /TASKS="desktopicon"')
    if (!(Test-Path -LiteralPath $desktop -PathType Leaf)) { throw 'Desktop shortcut missing on request.' }
    $desktopFolder = $shell.NameSpace([IO.Path]::GetDirectoryName($desktop))
    $desktopEntry = $desktopFolder.ParseName([IO.Path]::GetFileName($desktop))
    if ($desktopEntry.GetLink.Path -ne $player) { throw 'Incorrect desktop shortcut target.' }
} finally {
    Invoke-InnoTest $uninstall $quiet
}

# Inno's temporary uninstaller can finish removing its own files asynchronously.
for ($i = 0; $i -lt 30 -and (Test-Path -LiteralPath $folder); $i++) { Start-Sleep -Milliseconds 200 }
if (Test-Path -LiteralPath $folder,$link,$desktop,$key | Where-Object { $_ }) {
    throw 'Uninstall left the installation folder, shortcut or uninstall registration behind.'
}
'MixDeck setup, custom path, executable hash, Start menu shortcut and uninstall passed.'
