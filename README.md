# Taskbar Transparency

A lightweight Windows utility that makes your taskbar fully transparent instead of the default solid color or blur effect.

![Windows 10/11](https://img.shields.io/badge/Windows-10%2F11-blue?logo=windows)
![.NET 8](https://img.shields.io/badge/.NET-8.0-purple?logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-green)

## Features

- **Full Transparency**: Makes the taskbar completely transparent
- **Multiple Styles**: Choose from Transparent, Gradient, Blur, or Acrylic effects
- **Opacity Control**: Adjust transparency level with a slider
- **Settings Window**: Easy-to-use GUI for configuration
- **System Tray Control**: Quick access via system tray icon
- **Multi-Monitor Support**: Works with multiple displays
- **Auto-Start**: Optional startup with Windows
- **Lightweight**: Minimal resource usage
- **No Installation**: Single executable file

## Screenshots

*Coming soon - showing different transparency styles*

## Requirements

- Windows 10 or Windows 11
- [.NET 8.0 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (if not using self-contained build)

## Download

Download the latest release from the [Releases](../../releases) page.

## Usage

1. Run `TaskbarTransparency.exe`
2. The taskbar will become transparent immediately (default settings)
3. Access settings via the system tray icon:
   - **Enable/Disable Transparency**: Toggle the effect on/off
   - **Settings...**: Open the settings window to customize
   - **Run on Startup**: Automatically start with Windows
   - **About**: Show application information
   - **Exit**: Close the application

### Settings Options

- **Transparency Style**:
  - *Fully Transparent*: Complete transparency
  - *Transparent Gradient*: Gradient transparency effect
  - *Blur Behind*: Blurred background (Windows 10 style)
  - *Acrylic Blur*: Acrylic blur effect (Windows 11 style)

- **Opacity Level**: Adjust how transparent the taskbar appears (0-100%)

## Building from Source

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Build

```bash
# Clone the repository
git clone https://github.com/AsianCopper/TaskbarTransparency.git
cd TaskbarTransparency

# Build the project
dotnet build -c Release

# Or publish as a single executable
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

The executable will be in `bin/Release/net8.0-windows/win-x64/publish/`

## How It Works

This tool uses the Windows API `SetWindowCompositionAttribute` to modify the taskbar's composition attributes. It works by:

1. Finding the taskbar window handle (`Shell_TrayWnd`)
2. Setting the accent policy to the desired transparency style
3. Continuously monitoring to maintain the effect

## Compatibility

- ✅ Windows 10 (all versions)
- ✅ Windows 11 (all versions)
- ⚠️ May conflict with other taskbar customization tools

## Known Issues

- Windows updates may reset the transparency effect - just restart the app
- Some antivirus software may flag the app due to its use of Windows API hooks
- The effect is temporary and only lasts while the app is running

## Changelog

### v1.2.0
- Fixed style mapping: "Fully Transparent" now correctly uses transparent gradient effect
- Fixed opacity slider: left = fully transparent (0%), right = fully opaque (100%)
- Added Windows 11 compatibility declaration in manifest
- Removed vulnerable System.Text.Json dependency (included in .NET 8 runtime)
- Fixed Settings model consistency (Opacity default aligns with GradientColor)
- Fixed nullable reference warnings

### v1.1.0
- Added settings window with GUI
- Multiple transparency styles (Transparent, Gradient, Blur, Acrylic)
- Opacity level control
- Settings persistence (saved to JSON)
- Single instance enforcement
- Improved multi-monitor support

### v1.0.0
- Initial release
- Basic transparency functionality
- System tray control
- Auto-start option

## License

MIT License - See [LICENSE](LICENSE) for details

## Contributing

Contributions are welcome! Feel free to open issues or submit pull requests.

## Acknowledgments

- Inspired by various taskbar customization tools in the Windows community
- Uses undocumented Windows APIs for composition effects

## Support

If you encounter any issues or have suggestions, please [open an issue](../../issues).
