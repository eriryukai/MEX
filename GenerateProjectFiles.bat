@echo off
setlocal EnableExtensions EnableDelayedExpansion

set "ROOT=%~dp0"
if "%ROOT:~-1%"=="\" set "ROOT=%ROOT:~0,-1%"

set "SHARPMAKE_DIR=%ROOT%\Engine\ThirdParty\Sharpmake"
set "SHARPMAKE_EXE=%SHARPMAKE_DIR%\Sharpmake.Application\bin\Release\net8.0\Sharpmake.Application.exe"
set "MAIN_SCRIPT=%ROOT%\MEX.sharpmake.cs"
set "RC=0"

if not exist "%SHARPMAKE_EXE%" (
    echo [MortarEngine] Building Sharpmake...
    where dotnet >nul 2>nul
    if errorlevel 1 (
        echo.
        echo [ERROR] 'dotnet' was not found on PATH.
        echo Sharpmake targets .NET 8 and the Yotsuba shader compiler targets .NET 10.
        echo A .NET SDK 10 or newer builds both. Install one of:
        echo   winget install Microsoft.DotNet.SDK.10
        echo   winget install Microsoft.DotNet.SDK.11
        echo or add a .NET SDK component via the Visual Studio Installer.
        echo.
        set "RC=1"
        goto :end
    )

    pushd "%SHARPMAKE_DIR%" >nul
    dotnet build Sharpmake.sln -c Release -nologo -v m
    set "BUILD_RC=!errorlevel!"
    popd >nul
    if not "!BUILD_RC!"=="0" (
        echo [ERROR] Sharpmake build failed.
        set "RC=!BUILD_RC!"
        goto :end
    )
)

echo [MortarEngine] Generating project files...
set "MAIN_SCRIPT_FWD=%MAIN_SCRIPT:\=/%"
"%SHARPMAKE_EXE%" "/sources('%MAIN_SCRIPT_FWD%')" /verbose %*
if errorlevel 1 (
    echo [ERROR] Sharpmake generation failed.
    set "RC=1"
    goto :end
)

rem Yotsuba shader compiler: built once from the YotsubaShader submodule into
rem Engine\Binaries\Tools\Yotsuba. Does nothing while the tool is up to date.
call "%ROOT%\Engine\Shaders\SetupYotsuba.bat" nopause
if errorlevel 1 (
    echo [ERROR] Yotsuba shader compiler setup failed. Project files were generated,
    echo         but the shader pre-build step will fail until this is fixed.
    set "RC=1"
    goto :end
)

echo.
echo [MortarEngine] Done. Open MEX.slnx to build.

:end
echo.
pause
endlocal & exit /b %RC%
