@echo off
echo Building Taskbar Transparency...
echo.

REM Clean previous builds
if exist "bin" rmdir /s /q "bin"
if exist "obj" rmdir /s /q "obj"

REM Restore packages
dotnet restore

REM Build Release version
dotnet build -c Release

REM Publish as single file
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:PublishReadyToRun=true

echo.
echo Build complete!
echo Executable location: bin\Release\net8.0-windows\win-x64\publish\TaskbarTransparency.exe
pause
