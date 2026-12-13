@echo off
setlocal EnableExtensions DisableDelayedExpansion

rem ============================================================================
rem  BuildShaders.bat nopause "OUTPUT_DIR" "CONFIGURATION"
rem
rem    OUTPUT_DIR      for example the TargetDir of the C++ project plus Shaders
rem    CONFIGURATION   Debug, Release or Retail
rem
rem  The shader entry point of the C++ build, called by its pre-build event.
rem  Compiles the C# shaders of this folder with Yotsuba to HLSL, then with the
rem  Windows SDK dxc to OUTPUT_DIR\DXIL\Class_Entry.dxil. The work is done by the
rem  MexBuildShaders target of Shaders.targets, which is incremental.
rem  A failure ends the script with exit code 1.
rem
rem  Every variable of this script is prefixed mex_ on purpose. MSBuild turns each
rem  environment variable into a property of the same name, so a variable called
rem  configuration or platform would become the Configuration or Platform property
rem  of the C# shader project that dotnet evaluates below.
rem ============================================================================

set "mex_self=%~f0"
set "mex_pause=%~1"
set "mex_out=%~2"
set "mex_cfg=%~3"
set "mex_shader_dir=%~dp0"
for %%I in ("%~dp0..") do set "mex_engine_dir=%%~fI"

if "%mex_out%"=="" set "mex_out=%mex_engine_dir%\Binaries\Shaders"
if "%mex_cfg%"=="" set "mex_cfg=Debug"

rem A quoted argument that ends with a backslash would escape its closing quote.
if "%mex_out:~-1%"=="\" set "mex_out=%mex_out:~0,-1%"

set "mex_cfg_ok="
if /i "%mex_cfg%"=="Debug" set "mex_cfg_ok=1"
if /i "%mex_cfg%"=="Release" set "mex_cfg_ok=1"
if /i "%mex_cfg%"=="Retail" set "mex_cfg_ok=1"
if not defined mex_cfg_ok goto :bad_configuration

rem ---------------------------------------------------------------------------
rem Environment hygiene for the child dotnet processes. This script is started
rem by MSBuild (Visual Studio) or by a console that may carry build variables.
rem
rem   MSBuild...   A child dotnet honours an inherited MSBuildSDKsPath and
rem                MSBuildExtensionsPath, and MSBUILD_EXE_PATH redirects MSBuild
rem                itself. The Yotsuba CLI strips every variable that starts with
rem                MSBuild before it starts dotnet, for the same reason.
rem   Platform     Set to x64 by the x64 Native Tools prompt. As an MSBuild
rem   Configuration  property it would move obj and bin of the C# project.
rem ---------------------------------------------------------------------------
for /f "delims==" %%V in ('set MSBuild 2^>nul') do set "%%V="
set "Platform="
set "Configuration="
set "DOTNET_NOLOGO=1"
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"

rem The compiler is built from the YotsubaShader submodule by SetupYotsuba.bat.
rem Exit code 2 of its check: it was built from another commit of that submodule.
rem A missing compiler is reported by the MexBuildShaders target below.
call "%mex_shader_dir%SetupYotsuba.bat" check >nul 2>nul
if "%errorlevel%"=="2" echo %mex_self% : warning : The Yotsuba shader compiler was built from another YotsubaShader commit. Run GenerateProjectFiles.bat to rebuild it.

rem The Windows SDK dxc, never the first dxc on PATH (that is usually the Vulkan
rem SDK build, which cannot sign DXIL). An already set MexDxcExe is respected.
if not defined MexDxcExe call :find_windows_dxc

where dotnet.exe >nul 2>nul
if errorlevel 1 goto :no_dotnet

rem Arguments of the MexBuildShaders target. MSBuild reads them as properties.
set "MexShaderOutputDir=%mex_out%"
set "MexShaderConfiguration=%mex_cfg%"

rem Same working directory from Visual Studio and from a console, so that the
rem .NET SDK is resolved the same way in both.
pushd "%mex_shader_dir%"
dotnet.exe msbuild "%mex_shader_dir%Shaders.csproj" -nologo -tl:off -v:m -clp:NoSummary -nr:false -t:MexBuildShaders
set "mex_rc=%errorlevel%"
popd
if not "%mex_rc%"=="0" goto :failed_yotsuba

if /i not "%mex_pause%"=="nopause" pause
exit /b 0

:bad_configuration
echo %mex_self% : error : Unknown configuration "%mex_cfg%". Expected Debug, Release or Retail.
goto :failed

:no_dotnet
echo %mex_self% : error : dotnet.exe was not found on PATH. The Yotsuba shader step needs the .NET SDK; install it and run GenerateProjectFiles.bat.
goto :failed

:failed_yotsuba
echo %mex_self% : error : The shader build failed with exit code %mex_rc%. See the messages above.
goto :failed

:failed
echo Shader build failed.
if /i not "%mex_pause%"=="nopause" pause
exit /b 1

rem ---------------------------------------------------------------------------
rem :find_windows_dxc
rem Sets MexDxcExe to the newest Windows SDK dxc.exe that has dxil.dll beside it.
rem Search order: WindowsSdkVerBinPath (set inside a Visual Studio build), then
rem WindowsSdkDir, then the default install roots.
rem ---------------------------------------------------------------------------
:find_windows_dxc
if defined WindowsSdkVerBinPath if exist "%WindowsSdkVerBinPath%x64\dxc.exe" if exist "%WindowsSdkVerBinPath%x64\dxil.dll" set "MexDxcExe=%WindowsSdkVerBinPath%x64\dxc.exe"
if not defined MexDxcExe if defined WindowsSdkDir call :scan_kits_bin "%WindowsSdkDir%bin"
if not defined MexDxcExe call :scan_kits_bin "%ProgramFiles(x86)%\Windows Kits\10\bin"
if not defined MexDxcExe call :scan_kits_bin "%ProgramFiles%\Windows Kits\10\bin"
exit /b 0

rem ---------------------------------------------------------------------------
rem :scan_kits_bin "KITS_BIN_DIR"
rem Newest version folder first. Single-line for: the path contains parentheses.
rem ---------------------------------------------------------------------------
:scan_kits_bin
if not exist "%~1\" exit /b 0
for /f "delims=" %%D in ('dir /b /ad /o-n "%~1\10.*" 2^>nul') do if not defined MexDxcExe if exist "%~1\%%D\x64\dxc.exe" if exist "%~1\%%D\x64\dxil.dll" set "MexDxcExe=%~1\%%D\x64\dxc.exe"
exit /b 0
