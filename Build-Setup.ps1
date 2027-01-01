#Requires -Version 7.4
[CmdletBinding()]
param(
    [string]$Exe = "$PSScriptRoot/packages/standalone/MixDeck.exe",
    [string]$OutFolder = "$PSScriptRoot/packages",
    [string]$Compiler = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
)

$ErrorActionPreference = 'Stop'
$source = Get-Item -LiteralPath $Exe
$info = $source.VersionInfo
$version = '{0}.{1}.{2}' -f $info.FileMajorPart, $info.FileMinorPart, $info.FileBuildPart
if ($source.Name -notin 'MixDeck.exe','MixDeck-Standalone.exe' -or $info.ProductName -ne 'MixDeck' -or $version -eq '0.0.0') {
    throw 'Expected a versioned MixDeck executable.'
}
# Both publish modes use the same filename. Only the self-contained single-file
# bundle lists the runtime's core library in its trailing bundle manifest.
$stream = $source.OpenRead()
try {
    $tail = [byte[]]::new([Math]::Min(1MB, $source.Length))
    [void]$stream.Seek(-$tail.Length, [IO.SeekOrigin]::End)
    $stream.ReadExactly($tail, 0, $tail.Length)
    if (![Text.Encoding]::ASCII.GetString($tail).Contains('System.Private.CoreLib.dll')) {
        throw 'Use the self-contained MixDeck build with the .NET runtime included.'
    }
} finally { $stream.Dispose() }
$folder = [IO.Directory]::CreateDirectory($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutFolder))
& $Compiler /Q "/DAppVersion=$version" "/DSourceExe=$($source.FullName)" "/O$($folder.FullName)" "$PSScriptRoot/installer/MixDeck.iss"
if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed ($LASTEXITCODE)." }
$setup = Get-Item -LiteralPath (Join-Path $folder.FullName 'MixDeck-Setup.exe')
if ($setup.VersionInfo.FileVersionRaw -ne [version]"$version.0") { throw 'Installer version mismatch.' }
Write-Host "Built $($setup.FullName) ($version)"
