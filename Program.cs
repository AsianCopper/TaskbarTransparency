using System.Runtime.InteropServices;

namespace TaskbarTransparency;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

public class MainForm : Form
{
    private NotifyIcon trayIcon;
    private ContextMenuStrip trayMenu;
    private bool isTransparent = false;
    private System.Windows.Forms.Timer checkTimer;

    // Windows API constants
    private const int GWL_EXSTYLE = -20;
    private const uint WS_EX_LAYERED = 0x80000;
    private const uint LWA_ALPHA = 0x2;
    private const uint LWA_COLORKEY = 0x1;

    // Accent State for SetWindowCompositionAttribute
    private enum AccentState
    {
        ACCENT_DISABLED = 0,
        ACCENT_ENABLE_GRADIENT = 1,
        ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
        ACCENT_ENABLE_BLURBEHIND = 3,
        ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
        ACCENT_INVALID_STATE = 5
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AccentPolicy
    {
        public AccentState AccentState;
        public uint AccentFlags;
        public uint GradientColor;
        public uint AnimationId;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowCompositionAttributeData
    {
        public int Attribute;
        public IntPtr Data;
        public int SizeOfData;
    }

    [DllImport("user32.dll")]
    private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);

    public MainForm()
    {
        // Hide the main form window
        this.WindowState = FormWindowState.Minimized;
        this.ShowInTaskbar = false;
        this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
        this.Size = new Size(1, 1);

        InitializeTrayIcon();
        InitializeTimer();

        // Apply transparency on startup
        ApplyTransparency();
    }

    private void InitializeTrayIcon()
    {
        trayMenu = new ContextMenuStrip();
        
        var toggleItem = new ToolStripMenuItem("Toggle Transparency", null, ToggleTransparency);
        toggleItem.Checked = true;
        trayMenu.Items.Add(toggleItem);
        
        trayMenu.Items.Add(new ToolStripSeparator());
        
        var startupItem = new ToolStripMenuItem("Run on Startup", null, ToggleStartup);
        startupItem.Checked = IsStartupEnabled();
        trayMenu.Items.Add(startupItem);
        
        trayMenu.Items.Add(new ToolStripSeparator());
        
        trayMenu.Items.Add("Exit", null, OnExit);

        trayIcon = new NotifyIcon
        {
            Text = "Taskbar Transparency",
            Icon = SystemIcons.Application,
            ContextMenuStrip = trayMenu,
            Visible = true
        };

        trayIcon.DoubleClick += ToggleTransparency;
    }

    private void InitializeTimer()
    {
        checkTimer = new System.Windows.Forms.Timer();
        checkTimer.Interval = 1000; // Check every second
        checkTimer.Tick += (s, e) => 
        {
            if (isTransparent)
            {
                ApplyTransparency();
            }
        };
        checkTimer.Start();
    }

    private void ApplyTransparency()
    {
        try
        {
            // Find the main taskbar
            IntPtr taskbarHandle = FindWindow("Shell_TrayWnd", null);
            if (taskbarHandle != IntPtr.Zero)
            {
                EnableTransparency(taskbarHandle);
            }

            // Find secondary taskbars (for multi-monitor setups)
            IntPtr secondaryTaskbar = IntPtr.Zero;
            while ((secondaryTaskbar = FindWindowEx(IntPtr.Zero, secondaryTaskbar, "Shell_SecondaryTrayWnd", null)) != IntPtr.Zero)
            {
                EnableTransparency(secondaryTaskbar);
            }

            isTransparent = true;
        }
        catch (Exception ex)
        {
            // Silently fail - taskbar might not be accessible
        }
    }

    private void EnableTransparency(IntPtr hwnd)
    {
        var accent = new AccentPolicy
        {
            AccentState = AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT,
            AccentFlags = 2,
            GradientColor = 0x00FFFFFF, // Fully transparent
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

    private void DisableTransparency()
    {
        try
        {
            // Find the main taskbar
            IntPtr taskbarHandle = FindWindow("Shell_TrayWnd", null);
            if (taskbarHandle != IntPtr.Zero)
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

                SetWindowCompositionAttribute(taskbarHandle, ref data);
                Marshal.FreeHGlobal(accentPtr);
            }

            isTransparent = false;
        }
        catch (Exception ex)
        {
            // Silently fail
        }
    }

    private void ToggleTransparency(object? sender, EventArgs e)
    {
        if (isTransparent)
        {
            DisableTransparency();
            trayMenu.Items[0].Text = "Enable Transparency";
            ((ToolStripMenuItem)trayMenu.Items[0]).Checked = false;
        }
        else
        {
            ApplyTransparency();
            trayMenu.Items[0].Text = "Disable Transparency";
            ((ToolStripMenuItem)trayMenu.Items[0]).Checked = true;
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
            // Disable startup
            if (File.Exists(startupPath))
            {
                File.Delete(startupPath);
            }
            item.Checked = false;
        }
        else
        {
            // Enable startup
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
        // Use WScript.Shell to create shortcut
        dynamic? shell = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")));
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
            this.Hide();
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
        }
        base.Dispose(disposing);
    }
}
