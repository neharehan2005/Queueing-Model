@echo off
title Queueing Model - Setup
echo ================================================
echo  Queueing Model - Setup and Run
echo ================================================
echo.

where dotnet >nul 2>nul
if %errorlevel%==0 (
    echo [OK] .NET SDK found:
    dotnet --version
) else (
    echo [!] .NET SDK not found. Installing .NET 8 SDK using winget...
    winget install --id Microsoft.DotNet.SDK.8 -e --accept-package-agreements --accept-source-agreements
    if errorlevel 1 (
        echo.
        echo Automatic install failed. Please install manually from:
        echo https://dotnet.microsoft.com/download/dotnet/8.0
        echo Then run this file again.
        pause
        exit /b 1
    )
    echo.
    echo [OK] Installed. Please CLOSE this window and run setup_and_run.bat again
    echo      so Windows can refresh the PATH.
    pause
    exit /b 0
)

echo.
echo Restoring packages...
dotnet restore
if errorlevel 1 ( echo Restore failed. & pause & exit /b 1 )

echo Building...
dotnet build -c Release
if errorlevel 1 ( echo Build failed. & pause & exit /b 1 )

echo Starting application...
dotnet run -c Release --no-build
pause
