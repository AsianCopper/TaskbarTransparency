namespace TaskbarTransparency;

public class SettingsForm : Form
{
    private Settings settings;
    private Action<Settings> onSettingsChanged;

    private static readonly AccentState[] StyleMap =
    {
        AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT, // "Fully Transparent"
        AccentState.ACCENT_ENABLE_GRADIENT,             // "Gradient"
        AccentState.ACCENT_ENABLE_BLURBEHIND,           // "Blur Behind"
        AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND,    // "Acrylic Blur"
    };
    
    private CheckBox chkEnabled = null!;
    private ComboBox cmbStyle = null!;
    private TrackBar trkOpacity = null!;
    private Label lblOpacityValue = null!;
    private Button btnApply = null!;
    private Button btnReset = null!;
    private Button btnClose = null!;

    private Label lblStyle = null!;
    private Label lblOpacity = null!;
    private GroupBox grpPreview = null!;
    private Panel pnlPreview = null!;

    public SettingsForm(Settings currentSettings, Action<Settings> callback)
    {
        settings = new Settings
        {
            Enabled = currentSettings.Enabled,
            AccentState = currentSettings.AccentState,
            AccentFlags = currentSettings.AccentFlags,
            GradientColor = currentSettings.GradientColor,
            CheckInterval = currentSettings.CheckInterval,
            Opacity = currentSettings.Opacity
        };
        onSettingsChanged = callback;
        
        InitializeComponent();
        LoadSettings();
    }

    private void InitializeComponent()
    {
        Text = "Taskbar Transparency Settings";
        Size = new Size(450, 400);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Icon = SystemIcons.Application;

        // Main enable checkbox
        chkEnabled = new CheckBox
        {
            Text = "Enable Taskbar Transparency",
            Location = new Point(20, 20),
            Size = new Size(400, 25),
            Font = new Font(Font.FontFamily, 10, FontStyle.Bold)
        };
        chkEnabled.CheckedChanged += (s, e) => 
        {
            settings.Enabled = chkEnabled.Checked;
            UpdateControls();
        };

        // Style selection
        lblStyle = new Label
        {
            Text = "Transparency Style:",
            Location = new Point(20, 60),
            Size = new Size(150, 25),
            TextAlign = ContentAlignment.MiddleLeft
        };

        cmbStyle = new ComboBox
        {
            Location = new Point(180, 60),
            Size = new Size(230, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbStyle.Items.AddRange(new object[]
        {
            "Fully Transparent",
            "Gradient",
            "Blur Behind",
            "Acrylic Blur"
        });
        cmbStyle.SelectedIndexChanged += (s, e) =>
        {
            int idx = cmbStyle.SelectedIndex;
            if (idx >= 0 && idx < StyleMap.Length)
                settings.AccentState = StyleMap[idx];
            UpdatePreview();
        };

        // Opacity slider
        lblOpacity = new Label
        {
            Text = "Opacity:",
            Location = new Point(20, 100),
            Size = new Size(150, 25),
            TextAlign = ContentAlignment.MiddleLeft
        };

        trkOpacity = new TrackBar
        {
            Location = new Point(180, 95),
            Size = new Size(180, 45),
            Minimum = 0,
            Maximum = 255,
            TickFrequency = 25
        };
        trkOpacity.ValueChanged += (s, e) =>
        {
            settings.Opacity = trkOpacity.Value;
            settings.GradientColor = (uint)(trkOpacity.Value << 24 | 0xFFFFFF);
            lblOpacityValue.Text = $"{(trkOpacity.Value * 100 / 255)}%";
            UpdatePreview();
        };

        lblOpacityValue = new Label
        {
            Location = new Point(370, 100),
            Size = new Size(50, 25),
            TextAlign = ContentAlignment.MiddleLeft,
            Text = "100%"
        };

        // Preview group
        grpPreview = new GroupBox
        {
            Text = "Preview",
            Location = new Point(20, 150),
            Size = new Size(390, 120)
        };

        pnlPreview = new Panel
        {
            Location = new Point(20, 25),
            Size = new Size(350, 80),
            BackColor = Color.FromArgb(100, 0, 120, 215),
            BorderStyle = BorderStyle.FixedSingle
        };
        grpPreview.Controls.Add(pnlPreview);

        // Buttons
        btnApply = new Button
        {
            Text = "Apply",
            Location = new Point(150, 290),
            Size = new Size(80, 30),
            DialogResult = DialogResult.OK
        };
        btnApply.Click += (s, e) =>
        {
            onSettingsChanged(settings);
        };

        btnReset = new Button
        {
            Text = "Reset to Default",
            Location = new Point(240, 290),
            Size = new Size(100, 30)
        };
        btnReset.Click += (s, e) =>
        {
            settings = new Settings();
            LoadSettings();
            onSettingsChanged(settings);
        };

        btnClose = new Button
        {
            Text = "Close",
            Location = new Point(350, 290),
            Size = new Size(80, 30),
            DialogResult = DialogResult.Cancel
        };
        btnClose.Click += (s, e) => Close();

        // Info label
        var lblInfo = new Label
        {
            Text = "Changes are applied immediately. The taskbar will remain transparent\n" +
                   "until you disable it or exit the application.",
            Location = new Point(20, 330),
            Size = new Size(400, 40),
            Font = new Font(Font.FontFamily, 8),
            ForeColor = Color.Gray
        };

        // Add controls
        Controls.Add(chkEnabled);
        Controls.Add(lblStyle);
        Controls.Add(cmbStyle);
        Controls.Add(lblOpacity);
        Controls.Add(trkOpacity);
        Controls.Add(lblOpacityValue);
        Controls.Add(grpPreview);
        Controls.Add(btnApply);
        Controls.Add(btnReset);
        Controls.Add(btnClose);
        Controls.Add(lblInfo);

        AcceptButton = btnApply;
        CancelButton = btnClose;
    }

    private void LoadSettings()
    {
        chkEnabled.Checked = settings.Enabled;

        // Map AccentState to combo box index
        int styleIndex = Array.IndexOf(StyleMap, settings.AccentState);
        cmbStyle.SelectedIndex = styleIndex < 0 ? 0 : styleIndex;

        // Calculate opacity from gradient color alpha
        int alpha = (int)((settings.GradientColor >> 24) & 0xFF);
        trkOpacity.Value = alpha;
        lblOpacityValue.Text = $"{(alpha * 100 / 255)}%";

        UpdateControls();
        UpdatePreview();
    }

    private void UpdateControls()
    {
        bool enabled = chkEnabled.Checked;
        cmbStyle.Enabled = enabled;
        trkOpacity.Enabled = enabled;
        lblStyle.Enabled = enabled;
        lblOpacity.Enabled = enabled;
        lblOpacityValue.Enabled = enabled;
        grpPreview.Enabled = enabled;
    }

    private void UpdatePreview()
    {
        if (!chkEnabled.Checked)
        {
            pnlPreview.BackColor = SystemColors.Control;
            return;
        }

        int alpha = trkOpacity.Value;
        Color previewColor;

        switch (cmbStyle.SelectedIndex)
        {
            case 0: // Fully Transparent
                previewColor = Color.FromArgb(alpha, 0, 120, 215);
                break;
            case 1: // Gradient
                previewColor = Color.FromArgb(Math.Min(alpha + 50, 255), 0, 120, 215);
                break;
            case 2: // Blur
                previewColor = Color.FromArgb(Math.Max(alpha, 100), 200, 200, 200);
                break;
            case 3: // Acrylic
                previewColor = Color.FromArgb(Math.Max(alpha, 150), 240, 240, 240);
                break;
            default:
                previewColor = Color.FromArgb(alpha, 0, 120, 215);
                break;
        }

        pnlPreview.BackColor = previewColor;
    }
}
