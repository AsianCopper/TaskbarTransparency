namespace TaskbarTransparency;

public class SettingsForm : Form
{
    private Settings settings;
    private Action<Settings> onSettingsChanged;
    
    private CheckBox chkEnabled;
    private ComboBox cmbStyle;
    private TrackBar trkOpacity;
    private Label lblOpacityValue;
    private Button btnApply;
    private Button btnReset;
    private Button btnClose;
    
    private Label lblStyle;
    private Label lblOpacity;
    private GroupBox grpPreview;
    private Panel pnlPreview;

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
            "Transparent Gradient",
            "Blur Behind",
            "Acrylic Blur"
        });
        cmbStyle.SelectedIndexChanged += (s, e) =>
        {
            settings.AccentState = (AccentState)(cmbStyle.SelectedIndex + 1);
            UpdatePreview();
        };

        // Opacity slider
        lblOpacity = new Label
        {
            Text = "Opacity Level:",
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
            settings.GradientColor = (uint)((255 - trkOpacity.Value) << 24 | 0xFFFFFF);
            lblOpacityValue.Text = $"{((255 - trkOpacity.Value) * 100 / 255)}%";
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
        int styleIndex = settings.AccentState switch
        {
            AccentState.ACCENT_ENABLE_GRADIENT => 0,
            AccentState.ACCENT_ENABLE_TRANSPARENTGRADIENT => 1,
            AccentState.ACCENT_ENABLE_BLURBEHIND => 2,
            AccentState.ACCENT_ENABLE_ACRYLICBLURBEHIND => 3,
            _ => 1
        };
        cmbStyle.SelectedIndex = styleIndex;

        // Calculate opacity from gradient color
        int alpha = (int)((settings.GradientColor >> 24) & 0xFF);
        trkOpacity.Value = 255 - alpha;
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

        int alpha = 255 - trkOpacity.Value;
        Color previewColor;

        switch (cmbStyle.SelectedIndex)
        {
            case 0: // Gradient - solid color with transparency
                previewColor = Color.FromArgb(alpha, 0, 120, 215);
                break;
            case 1: // Transparent gradient
                previewColor = Color.FromArgb(alpha / 2, 0, 120, 215);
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
