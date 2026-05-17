using System.Runtime.InteropServices;
using System.Text.Json;

namespace TaskbarTransparency;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        // Ensure only one instance runs
        using var mutex = new Mutex(true, "TaskbarTransparency_SingleInstance", out bool createdNew);
        if (!createdNew)
        {
            MessageBox.Show("Taskbar Transparency is already running!\nCheck the system tray icon.", 
                "Already Running", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        
        Application.Run(new MainForm());
    }
}

public class MainForm : Form
{
    private NotifyIcon trayIcon = null!;
    private ContextMenuStrip trayMenu = null!;
    private System.Windows.Forms.Timer checkTimer = null!;
    private Settings settings = new();
    private SettingsForm? settingsForm;
    
    private IntPtr mainTaskbarHandle = IntPtr.Zero;
    private List<IntPtr> secondaryTaskbarHandles = new();

    // Windows API
    [DllImport("user32.dll")]
    private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string? windowTitle);

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    public MainForm()
    {
        WindowState = FormWindowState.Minimized;
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        Size = new Size(1, 1);
        
        LoadSettings();
        InitializeTrayIcon();
        InitializeTimer();
        
        if (settings.Enabled)
        {
            ApplyTransparency();
        }
    }

    private void LoadSettings()
    {
        string configPath = GetConfigPath();
        if (File.Exists(configPath))
        {
            try
            {
                string json = File.ReadAllText(configPath);
                settings = JsonSerializer.Deserialize<Settings>(json) ?? new Settings();
            }
            catch
            {
                settings = new Settings();
            }
        }
        else
        {
            settings = new Settings();
        }
    }

    private void SaveSettings()
    {
        try
        {
            string configPath = GetConfigPath();
            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(configPath, json);
        }
        catch { }
    }

    private string GetConfigPath()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string appFolder = Path.Combine(appData, "TaskbarTransparency");
        Directory.CreateDirectory(appFolder);
        return Path.Combine(appFolder, "settings.json");
    }

    private void InitializeTrayIcon()
    {
        trayMenu = new ContextMenuStrip();
        
        // Toggle item
        var toggleItem = new ToolStripMenuItem("Enable Transparency", null, ToggleTransparency)
        {
            Checked = settings.Enabled
        };
        trayMenu.Items.Add(toggleItem);
        
        trayMenu.Items.Add(new ToolStripSeparator());
        
        // Settings
        trayMenu.Items.Add("Settings...", null, OpenSettings);
        
        trayMenu.Items.Add(new ToolStripSeparator());
        
        // Startup
        var startupItem = new ToolStripMenuItem("Run on Startup", null, ToggleStartup)
        {
            Checked = IsStartupEnabled()
        };
        trayMenu.Items.Add(startupItem);
        
        trayMenu.Items.Add(new ToolStripSeparator());
        
        // About
        trayMenu.Items.Add("About", null, ShowAbout);
        
        // Exit
        trayMenu.Items.Add("Exit", null, OnExit);

        // Create icon from resources or use default
        Icon appIcon;
        try
        {
            // Try to load embedded icon
            appIcon = SystemIcons.Application;
        }
        catch
        {
            appIcon = SystemIcons.Application;
        }

        trayIcon = new NotifyIcon
        {
            Text = "Taskbar Transparency",
            Icon = appIcon,
            ContextMenuStrip = trayMenu,
            Visible = true
        };

        trayIcon.DoubleClick += OpenSettings;
    }

    private void InitializeTimer()
    {
        checkTimer = new System.Windows.Forms.Timer
        {
            Interval = settings.CheckInterval
        };
        checkTimer.Tick += (s, e) =>
        {
            if (settings.Enabled)
            {
                // Check if taskbar handles need refreshing
                if (!IsWindow(mainTaskbarHandle) || !IsWindowVisible(mainTaskbarHandle))
                {
                    RefreshTaskbarHandles();
                }
                ApplyTransparency();
            }
        };
        checkTimer.Start();
    }

    private void RefreshTaskbarHandles()
    {
        mainTaskbarHandle = FindWindow("Shell_TrayWnd", null);
        secondaryTaskbarHandles.Clear();
        
        IntPtr secondaryTaskbar = IntPtr.Zero;
        while ((secondaryTaskbar = FindWindowEx(IntPtr.Zero, secondaryTaskbar, "Shell_SecondaryTrayWnd", null)) != IntPtr.Zero)
        {
            secondaryTaskbarHandles.Add(secondaryTaskbar);
        }
    }

    private void ApplyTransparency()
    {
        if (mainTaskbarHandle == IntPtr.Zero)
        {
            RefreshTaskbarHandles();
        }

        if (mainTaskbarHandle != IntPtr.Zero && IsWindow(mainTaskbarHandle))
        {
            EnableTransparency(mainTaskbarHandle);
        }

        foreach (var handle in secondaryTaskbarHandles)
        {
            if (IsWindow(handle))
            {
                EnableTransparency(handle);
            }
        }
    }

    private void EnableTransparency(IntPtr hwnd)
    {
        try
        {
            var accent = new AccentPolicy
            {
                AccentState = settings.AccentState,
                AccentFlags = settings.AccentFlags,
                GradientColor = settings.GradientColor,
                AnimationId = 0
            };

            int accentStructSize = Marshal.SizeOf(accent);
            IntPtr accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);

            var data = new WindowCompositionAttributeData
            {
                Attribute = 19, // WCA_ACCENT_POLICY
                SizeOfData = accentStructSize,
                Data = accentPtr
            };

            SetWindowCompositionAttribute(hwnd, ref data);
            Marshal.FreeHGlobal(accentPtr);
        }
        catch { }
    }

    private void DisableTransparency()
    {
        try
        {
            if (mainTaskbarHandle != IntPtr.Zero && IsWindow(mainTaskbarHandle))
            {
                var accent = new AccentPolicy
                {
                    AccentState = AccentState.ACCENT_DISABLED,
                    AccentFlags = 0,
                    GradientColor = 0,
                    AnimationId = 0
                };

                int accentStructSize = Marshal.SizeOf(accent);
                IntPtr accentPtr = Marshal.AllocHGlobal(accentStructSize);
                Marshal.StructureToPtr(accent, accentPtr, false);

                var data = new WindowCompositionAttributeData
                {
                    Attribute = 19,
                    SizeOfData = accentStructSize,
                    Data = accentPtr
                };

                SetWindowCompositionAttribute(mainTaskbarHandle, ref data);
                Marshal.FreeHGlobal(accentPtr);
            }

            foreach (var handle in secondaryTaskbarHandles)
            {
                if (IsWindow(handle))
                {
                    var accent = new AccentPolicy
                    {
                        AccentState = AccentState.ACCENT_DISABLED,
                        AccentFlags = 0,
                        GradientColor = 0,
                        AnimationId = 0
                    };

                    int accentStructSize = Marshal.SizeOf(accent);
                    IntPtr accentPtr = Marshal.AllocHGlobal(accentStructSize);
                    Marshal.StructureToPtr(accent, accentPtr, false);

                    var data = new WindowCompositionAttributeData
                    {
                        Attribute = 19,
                        SizeOfData = accentStructSize,
                        Data = accentPtr
                    };

                    SetWindowCompositionAttribute(handle, ref data);
                    Marshal.FreeHGlobal(accentPtr);
                }
            }
        }
        catch { }
    }

    private void ToggleTransparency(object? sender, EventArgs e)
    {
        settings.Enabled = !settings.Enabled;
        SaveSettings();

        var item = (ToolStripMenuItem)trayMenu.Items[0]!;
        item.Checked = settings.Enabled;
        item.Text = settings.Enabled ? "Disable Transparency" : "Enable Transparency";

        if (settings.Enabled)
        {
            ApplyTransparency();
        }
        else
        {
            DisableTransparency();
        }
    }

    private void OpenSettings(object? sender, EventArgs e)
    {
        if (settingsForm == null || settingsForm.IsDisposed)
        {
            settingsForm = new SettingsForm(settings, OnSettingsChanged);
            settingsForm.Show();
        }
        else
        {
            settingsForm.BringToFront();
            settingsForm.WindowState = FormWindowState.Normal;
        }
    }

    private void OnSettingsChanged(Settings newSettings)
    {
        settings = newSettings;
        SaveSettings();
        
        checkTimer.Interval = settings.CheckInterval;
        
        var toggleItem = (ToolStripMenuItem)trayMenu.Items[0]!;
        toggleItem.Checked = settings.Enabled;
        toggleItem.Text = settings.Enabled ? "Disable Transparency" : "Enable Transparency";

        if (settings.Enabled)
        {
            ApplyTransparency();
        }
        else
        {
            DisableTransparency();
        }
    }

    private void ToggleStartup(object? sender, EventArgs e)
    {
        string startupPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            "TaskbarTransparency.lnk"
        );

        var item = (ToolStripMenuItem)sender!;

        if (item.Checked)
        {
            if (File.Exists(startupPath))
            {
                File.Delete(startupPath);
            }
            item.Checked = false;
        }
        else
        {
            CreateShortcut(startupPath);
            item.Checked = true;
        }
    }

    private bool IsStartupEnabled()
    {
        string startupPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            "TaskbarTransparency.lnk"
        );
        return File.Exists(startupPath);
    }

    private void CreateShortcut(string shortcutPath)
    {
        try
        {
            dynamic? shell = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8"))!);
            if (shell != null)
            {
                dynamic? shortcut = shell.CreateShortcut(shortcutPath);
                if (shortcut != null)
                {
                    shortcut.TargetPath = Application.ExecutablePath;
                    shortcut.WorkingDirectory = Application.StartupPath;
                    shortcut.Description = "Taskbar Transparency";
                    shortcut.Save();
                }
            }
        }
        catch { }
    }

    private void ShowAbout(object? sender, EventArgs e)
    {
        MessageBox.Show(
            "Taskbar Transparency v1.1\n\n" +
            "A lightweight Windows utility that makes your taskbar fully transparent.\n\n" +
            "GitHub: https://github.com/AsianCopper/TaskbarTransparency\n\n" +
            "MIT License",
            "About Taskbar Transparency",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void OnExit(object? sender, EventArgs e)
    {
        DisableTransparency();
        trayIcon.Visible = false;
        Application.Exit();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
        }
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            trayIcon?.Dispose();
            trayMenu?.Dispose();
            checkTimer?.Dispose();
            settingsForm?.Dispose();
        }
        base.Dispose(disposing);
    }
}

// Settings class
public class Settings
{
    public bool Enabled { get; set; } = true;
    public AccentState AccentState { get; set; } = AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT;
    public uint AccentFlags { get; set; } = 2;
    public uint GradientColor { get; set; } = 0x00FFFFFF;
    public int CheckInterval { get; set; } = 1000;
    public int Opacity { get; set; } = 0;
}

// Accent State enum
public enum AccentState
{
    ACCENT_DISABLED = 0,
    ACCENT_ENABLE_GRADIENT = 1,
    ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
    ACCENT_ENABLE_BLURBEHIND = 3,
    ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
    ACCENT_INVALID_STATE = 5
}

// Windows API structures
[StructLayout(LayoutKind.Sequential)]
public struct AccentPolicy
{
    public AccentState AccentState;
    public uint AccentFlags;
    public uint GradientColor;
    public uint AnimationId;
}

[StructLayout(LayoutKind.Sequential)]
public struct WindowCompositionAttributeData
{
    public int Attribute;
    public IntPtr Data;
    public int SizeOfData;
}
