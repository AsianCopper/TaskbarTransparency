# Taskbar Transparency

A lightweight Windows utility that makes your taskbar fully transparent instead of the default solid color or blur effect.

![Windows 10/11](https://img.shields.io/badge/Windows-10%2F11-blue?logo=windows)
![.NET 8](https://img.shields.io/badge/.NET-8.0-purple?logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-green)

## Features

- **Full Transparency**: Makes the taskbar completely transparent
- **System Tray Control**: Easy access via system tray icon
- **Multi-Monitor Support**: Works with multiple displays
- **Auto-Start**: Optional startup with Windows
- **Lightweight**: Minimal resource usage
- **No Installation**: Single executable file

## Requirements

- Windows 10 or Windows 11
- [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (if not using self-contained build)

## Download

Download the latest release from the [Releases](../../releases) page.

## Usage

1. Run `TaskbarTransparency.exe`
2. The taskbar will become transparent immediately
3. Access settings via the system tray icon:
   - **Toggle Transparency**: Enable/disable the effect
   - **Run on Startup**: Automatically start with Windows
   - **Exit**: Close the application

## Building from Source

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build

```bash
# Clone the repository
git clone https://github.com/ASIACOPPER/TaskbarTransparency.git
cd TaskbarTransparency

# Build the project
dotnet build -c Release

# Or publish as a single executable
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

The executable will be in `bin/Release/net8.0-windows/win-x64/publish/`

## How It Works

This tool uses the Windows API `SetWindowCompositionAttribute` to modify the taskbar's composition attributes, enabling true transparency. It works by:

1. Finding the taskbar window handle (`Shell_TrayWnd`)
2. Setting the accent policy to `ACCENT_ENABLE_TRANSPARENTGRADIENT`
3. Continuously monitoring to maintain the effect

## Compatibility

- ✅ Windows 10 (all versions)
- ✅ Windows 11 (all versions)
- ⚠️ May conflict with other taskbar customization tools

## Known Issues

- Windows updates may reset the transparency effect - just restart the app
- Some antivirus software may flag the app due to its use of Windows API hooks

## License

MIT License - See [LICENSE](LICENSE) for details

## Contributing

Contributions are welcome! Feel free to open issues or submit pull requests.

## Acknowledgments

- Inspired by various taskbar customization tools in the Windows community
- Uses undocumented Windows APIs for composition effects
