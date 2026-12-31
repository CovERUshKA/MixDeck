@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%VSWHERE%" goto :missing
set "MSBUILD_EXE="
for /f "usebackq tokens=*" %%I in (`"%VSWHERE%" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -find MSBuild\Current\Bin\amd64\MSBuild.exe`) do set "MSBUILD_EXE=%%I"
if not defined MSBUILD_EXE goto :missing
echo [1/2] Building MixDeck Mic APO ...
"%MSBUILD_EXE%" "native\MixDeckMic.vcxproj" /t:Rebuild /p:Platform=x64 /p:Configuration=Release /m:1 /nr:false /v:minimal /nologo
if errorlevel 1 goto :failed
echo [2/2] Publishing MixDeck ...
set "SOURCE_OPTION="
if defined MIXDECK_NUGET_SOURCE set SOURCE_OPTION=--source "%MIXDECK_NUGET_SOURCE%"
dotnet publish "MixDeck\MixDeck.csproj" -c Release -o "publish" --disable-build-servers -m:1 -p:UseSharedCompilation=false %SOURCE_OPTION%
if errorlevel 1 goto :failed
echo Built "%CD%\publish\MixDeck.exe"
popd
exit /b 0

:missing
echo Visual Studio 2026 with MSVC v145 x64 and the Windows 11 SDK 10.0.26100.0 is required.
:failed
popd
exit /b 1
