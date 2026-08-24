using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace CodexProviderSwitcher;

internal static class UiTheme
{
    public const int DesignDpi = 96;

    public static readonly Color Background = Color.FromArgb(15, 20, 17);
    public static readonly Color Panel = Color.FromArgb(25, 31, 26);
    public static readonly Color PanelAlt = Color.FromArgb(31, 38, 31);
    public static readonly Color Text = Color.FromArgb(235, 239, 233);
    public static readonly Color Muted = Color.FromArgb(158, 169, 158);
    public static readonly Color Accent = Color.FromArgb(181, 219, 93);
    public static readonly Color AccentDark = Color.FromArgb(82, 111, 45);
    public static readonly Color Danger = Color.FromArgb(233, 116, 92);
    public static readonly Color Border = Color.FromArgb(67, 80, 66);
    public static readonly Color BorderSoft = Color.FromArgb(45, 56, 45);

    private static readonly ConditionalWeakTable<Control, ToolTip> FullTextToolTips = new();

    public static void StyleForm(Form form)
    {
        // Runtime-built forms have no designer scaling metadata. Supplying a
        // 96-DPI baseline lets WinForms scale minimums on PerMonitorV2 displays.
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.AutoScaleDimensions = new SizeF(DesignDpi, DesignDpi);
        form.BackColor = Background;
        form.ForeColor = Text;
        form.Font = new Font("Segoe UI", 10F);
        form.StartPosition = FormStartPosition.CenterScreen;
    }

    public static void SetResponsiveWindowSize(Form form, Size desiredClientSize, Size minimumClientSize)
    {
        var workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
        var chromeWidth = Math.Max(0, form.Width - form.ClientSize.Width);
        var chromeHeight = Math.Max(0, form.Height - form.ClientSize.Height);
        var maximumClient = new Size(
            Math.Max(480, workingArea.Width - chromeWidth - Scale(form, 24)),
            Math.Max(360, workingArea.Height - chromeHeight - Scale(form, 24)));

        form.ClientSize = new Size(
            Math.Min(desiredClientSize.Width, maximumClient.Width),
            Math.Min(desiredClientSize.Height, maximumClient.Height));
        form.MinimumSize = new Size(
            Math.Min(minimumClientSize.Width + chromeWidth, workingArea.Width),
            Math.Min(minimumClientSize.Height + chromeHeight, workingArea.Height));
    }

    public static int Scale(Control control, int logicalPixels) => ScaleForDpi(logicalPixels, control.DeviceDpi);

    public static int ScaleForDpi(int logicalPixels, int dpi) =>
        (int)Math.Round(logicalPixels * Math.Max(DesignDpi, dpi) / (double)DesignDpi, MidpointRounding.AwayFromZero);

    public static Label Label(string text, float size = 10F, bool muted = false)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = muted ? Muted : Text,
            Font = new Font("Segoe UI", size, FontStyle.Regular),
            Margin = new Padding(0, 4, 0, 4),
            UseCompatibleTextRendering = false
        };
    }

    public static Label WrappedLabel(string text, float size = 10F, bool muted = false)
    {
        return new WrappingLabel
        {
            Text = text,
            AutoSize = true,
            Dock = DockStyle.Fill,
            ForeColor = muted ? Muted : Text,
            Font = new Font("Segoe UI", size, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(0, 2, 0, 2),
            AutoEllipsis = false,
            UseCompatibleTextRendering = false,
            Margin = new Padding(0, 2, 0, 2)
        };
    }

    public static Button Button(string text, bool primary = false)
    {
        var button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(76, 38),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Accent : PanelAlt,
            ForeColor = primary ? Color.FromArgb(22, 28, 17) : Text,
            FlatAppearance = { BorderSize = 1, BorderColor = primary ? Accent : Border },
            Font = new Font("Segoe UI Semibold", 9.5F),
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(12, 5, 12, 5),
            Margin = new Padding(4)
        };
        button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(204, 231, 128) : Color.FromArgb(42, 52, 42);
        BindFullTextToolTip(button);
        return button;
    }

    public static TextBox TextBox(bool password = false, bool multiline = false)
    {
        var box = new TextBox
        {
            BackColor = PanelAlt,
            ForeColor = Text,
            BorderStyle = BorderStyle.FixedSingle,
            UseSystemPasswordChar = password,
            Multiline = multiline,
            MinimumSize = new Size(0, multiline ? 72 : 0),
            Font = new Font("Segoe UI", 10F),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 3, 0, 8),
            ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None
        };
        BindFullTextToolTip(box, password);
        return box;
    }

    public static ComboBox ComboBox(bool editable = false)
    {
        var combo = new ComboBox
        {
            BackColor = PanelAlt,
            ForeColor = Text,
            FlatStyle = FlatStyle.Flat,
            DropDownStyle = editable ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList,
            IntegralHeight = true,
            Font = new Font("Segoe UI", 10F),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 3, 0, 8)
        };
        combo.DropDown += (_, _) => FitDropDownWidth(combo);
        combo.SelectedIndexChanged += (_, _) => UpdateFullTextToolTip(combo);
        combo.TextChanged += (_, _) => UpdateFullTextToolTip(combo);
        BindFullTextToolTip(combo);
        return combo;
    }

    public static GroupBox Group(string title)
    {
        return new ThemedGroupBox
        {
            Text = title,
            ForeColor = Text,
            BackColor = Panel,
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(8)
        };
    }

    public static TableLayoutPanel AutoTable(int columns = 1)
    {
        return new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Size = Size.Empty,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = columns,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
    }

    public static FlowLayoutPanel AutoFlow(FlowDirection direction = FlowDirection.LeftToRight)
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Size = Size.Empty,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = direction,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
    }

    public static void BindFullTextToolTip(Control control, bool suppressText = false)
    {
        var toolTip = FullTextToolTips.GetValue(control, _ => new ToolTip
        {
            AutoPopDelay = 15000,
            InitialDelay = 350,
            ReshowDelay = 100,
            ShowAlways = true
        });

        void Update(object? _, EventArgs __) => toolTip.SetToolTip(control, suppressText ? string.Empty : control.Text);
        Update(control, EventArgs.Empty);
        control.TextChanged += Update;
    }

    public static void UpdateFullTextToolTip(Control control)
    {
        if (FullTextToolTips.TryGetValue(control, out var toolTip)) toolTip.SetToolTip(control, control.Text);
    }

    public static void FitDropDownWidth(ComboBox combo)
    {
        if (combo.Items.Count == 0) return;
        var widest = combo.Width;
        foreach (var item in combo.Items)
        {
            var text = combo.GetItemText(item);
            widest = Math.Max(widest, TextRenderer.MeasureText(text, combo.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width);
        }

        var screenWidth = Screen.FromControl(combo).WorkingArea.Width;
        combo.DropDownWidth = Math.Min(screenWidth - Scale(combo, 32), widest + SystemInformation.VerticalScrollBarWidth + Scale(combo, 20));
    }

    private sealed class WrappingLabel : Label
    {
        public override Size GetPreferredSize(Size proposedSize)
        {
            var width = proposedSize.Width;
            if (width <= 1 || width == int.MaxValue) width = Parent?.ClientSize.Width ?? 480;
            width = Math.Max(1, width - Margin.Horizontal);
            var textArea = new Size(Math.Max(1, width - Padding.Horizontal), int.MaxValue);
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding;
            var measured = TextRenderer.MeasureText(string.IsNullOrEmpty(Text) ? " " : Text, Font, textArea, flags);
            return new Size(Math.Min(width, measured.Width + Padding.Horizontal), measured.Height + Padding.Vertical);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            flags |= TextAlign switch
            {
                ContentAlignment.TopCenter or ContentAlignment.MiddleCenter or ContentAlignment.BottomCenter => TextFormatFlags.HorizontalCenter,
                ContentAlignment.TopRight or ContentAlignment.MiddleRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
                _ => TextFormatFlags.Left
            };
            flags |= TextAlign switch
            {
                ContentAlignment.MiddleLeft or ContentAlignment.MiddleCenter or ContentAlignment.MiddleRight => TextFormatFlags.VerticalCenter,
                ContentAlignment.BottomLeft or ContentAlignment.BottomCenter or ContentAlignment.BottomRight => TextFormatFlags.Bottom,
                _ => TextFormatFlags.Top
            };
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, Enabled ? ForeColor : SystemColors.GrayText, flags);
        }
    }

    private sealed class ThemedGroupBox : GroupBox
    {
        public ThemedGroupBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            UpdateCaptionPadding();
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            // A Fill-docked autosized table is constrained to the group's old
            // height and can place later rows outside its own client area.
            // Top docking lets the table publish its full content height first.
            if (e.Control is not null) e.Control.Dock = DockStyle.Top;
            base.OnControlAdded(e);
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var width = proposedSize.Width;
            if (width <= 1 || width == int.MaxValue) width = Width > 1 ? Width : Parent?.ClientSize.Width ?? 480;
            var contentHeight = 0;
            foreach (Control child in Controls)
            {
                if (!child.Visible) continue;
                var laidOutBottom = child.Controls.Cast<Control>().Where(control => control.Visible).Select(control => control.Bottom + control.Margin.Bottom).DefaultIfEmpty(0).Max();
                contentHeight = Math.Max(contentHeight, Math.Max(child.Height, laidOutBottom) + child.Margin.Vertical);
            }
            var contentTop = Math.Max(Padding.Top, DisplayRectangle.Top);
            var contentBottom = Math.Max(Padding.Bottom, ClientSize.Height - DisplayRectangle.Bottom);
            return new Size(width, contentTop + contentHeight + contentBottom);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            UpdateCaptionPadding();
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            UpdateCaptionPadding();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.None;
            using var background = new SolidBrush(BackColor);
            e.Graphics.FillRectangle(background, ClientRectangle);

            var titleSize = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            var titleLeft = UiTheme.Scale(this, 12);
            var titleGap = UiTheme.Scale(this, 7);
            var borderTop = Math.Max(1, titleSize.Height / 2);
            using var border = new Pen(Border, 1F);
            e.Graphics.DrawLine(border, 0, borderTop, Math.Max(0, titleLeft - titleGap), borderTop);
            e.Graphics.DrawLine(border, Math.Min(Width - 1, titleLeft + titleSize.Width + titleGap), borderTop, Width - 1, borderTop);
            e.Graphics.DrawLine(border, 0, borderTop, 0, Height - 1);
            e.Graphics.DrawLine(border, Width - 1, borderTop, Width - 1, Height - 1);
            e.Graphics.DrawLine(border, 0, Height - 1, Width - 1, Height - 1);

            TextRenderer.DrawText(e.Graphics, Text, Font, new Point(titleLeft, 0), ForeColor, BackColor, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        private void UpdateCaptionPadding()
        {
            Padding = new Padding(UiTheme.Scale(this, 14), UiTheme.Scale(this, 8), UiTheme.Scale(this, 14), UiTheme.Scale(this, 12));
            Invalidate();
        }

    }
}
