using System.Text;
using System.Reflection;
using CodexProviderSwitcher;

var testHome = Path.Combine(Path.GetTempPath(), "CodexProviderSwitcher-AppSmoke-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(testHome);
var previousCodexHome = Environment.GetEnvironmentVariable("CODEX_HOME", EnvironmentVariableTarget.Process);
var previousLocalAppData = Environment.GetEnvironmentVariable("LOCALAPPDATA", EnvironmentVariableTarget.Process);
var previousOpenCodeKey = Environment.GetEnvironmentVariable("OPENCODE_GO_API_KEY", EnvironmentVariableTarget.Process);
const string smokeOpenCodeKey = "CODEX_PROVIDER_SWITCHER_SMOKE_OPENCODE_GO_KEY";
var previousSmokeOpenCodeKey = Environment.GetEnvironmentVariable(smokeOpenCodeKey, EnvironmentVariableTarget.Process);
try
{
    Environment.SetEnvironmentVariable("CODEX_HOME", testHome, EnvironmentVariableTarget.Process);
    Environment.SetEnvironmentVariable("LOCALAPPDATA", testHome, EnvironmentVariableTarget.Process);
    Environment.SetEnvironmentVariable("OPENCODE_GO_API_KEY", null, EnvironmentVariableTarget.Process);
    Environment.SetEnvironmentVariable(smokeOpenCodeKey, "smoke-test-value", EnvironmentVariableTarget.Process);
    var configText = "model = \"gpt-5.6-sol\"\nmodel_provider = \"openai\"\nmodel_reasoning_effort = \"max\"\nunknown = \"preserve\"\n\n[model_providers.local_responses]\nname = \"Local Responses\"\nbase_url = \"http://127.0.0.1:4096/v1\"\nwire_api = \"responses\"\n";
    File.WriteAllText(Path.Combine(testHome, "config.toml"), configText, new UTF8Encoding(false));

    var diagnostics = new DiagnosticService();
    var config = new ConfigService(diagnostics);
    var credentials = new CredentialService(diagnostics);
    var providers = new ProviderService(config, credentials, diagnostics);
    var credentialKey = "CODEX_PROVIDER_SWITCHER_SMOKE_KEY";
    var credentialSaved = credentials.SaveWindowsCredential(credentialKey, "smoke-test-value");
    Assert(credentialSaved.Success, "Windows credential save");
    Assert(credentials.GetStatus(credentialKey).WindowsCredentialAvailable, "Windows credential status");
    Assert(credentials.RemoveWindowsCredential(credentialKey).Success, "Windows credential cleanup");
    Assert(!credentials.GetStatus(credentialKey).WindowsCredentialAvailable, "Windows credential removed");
    var loaded = config.Load();
    Assert(loaded.Providers.Any(p => p.Id == "local_responses"), "existing provider parsed");

    var added = providers.SaveProvider(new ProviderDefinition
    {
        Id = "new_provider",
        DisplayName = "New Provider",
        BaseUrl = "https://example.test/v1",
        WireApi = "responses"
    }, "");
    Assert(added.Success, "provider save");
    var switched = providers.Activate("new_provider", null);
    Assert(switched.Success, "provider activation");
    var afterSwitch = File.ReadAllText(config.ConfigPath);
    Assert(afterSwitch.Contains("model_provider = \"new_provider\"", StringComparison.Ordinal), "active provider written");
    Assert(afterSwitch.Contains("unknown = \"preserve\"", StringComparison.Ordinal), "unknown field preserved");
    Assert(config.GetBackupFiles().Count > 0, "backup created");

    var goAdded = providers.SaveProvider(new ProviderDefinition
    {
        Id = "opencode_go",
        DisplayName = "OpenCode Go",
        ProviderType = "opencode_go",
        BaseUrl = "https://opencode.ai/zen/go/v1",
        WireApi = "responses",
        EnvironmentKey = smokeOpenCodeKey
    }, "gpt-5.6-luna");
    Assert(goAdded.Success, "OpenCode Go provider save");
    var goSwitched = providers.Activate("opencode_go", "grok-4.5");
    Assert(goSwitched.Success, "OpenCode Go model activation");
    var afterGoSwitch = File.ReadAllText(config.ConfigPath);
    Assert(afterGoSwitch.Contains("model_provider = \"opencode_go\"", StringComparison.Ordinal), "OpenCode Go provider written");
    Assert(afterGoSwitch.Contains("model = \"grok-4.5\"", StringComparison.Ordinal), "OpenCode Go model written");
    Assert(providers.GetProfiles().First(p => p.Id == "opencode_go").PrimaryModel == "grok-4.5", "OpenCode Go model map written");
    // UI verification must exercise the offline fallback and never call a real endpoint.
    Environment.SetEnvironmentVariable(smokeOpenCodeKey, null, EnvironmentVariableTarget.Process);

    ApplicationConfiguration.Initialize();
    Application.ThreadException += (_, args) =>
    {
        Console.Error.WriteLine("UI_SMOKE_EXCEPTION: " + args.Exception);
        Environment.Exit(2);
    };
    Console.WriteLine("UI_SMOKE_CREATING_MAIN");
    var mainForm = new MainForm(providers, new OpenCodeUsageService(config, diagnostics), new PluginBridgeService(diagnostics), diagnostics);
    Console.WriteLine("UI_SMOKE_CREATED_MAIN");
    RunAndClose(mainForm, form =>
    {
        var modelCombo = (ComboBox)typeof(MainForm).GetField("_modelCombo", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        Assert(modelCombo.DropDownStyle == ComboBoxStyle.DropDownList, "model selector is a dropdown list");
        Assert(modelCombo.Items.Count >= 20, "offline OpenCode Go model list available");
        Assert(modelCombo.Items.Contains("grok-4.5"), "selected OpenCode Go model is listed");
        GetPrivate<Label>(form, "_activeStatus").Text = "OpenCode Go 超长 Provider 名称 / gpt-5.6-luna-with-a-deliberately-long-model-identifier-for-layout-verification";
        GetPrivate<Label>(form, "_configStatus").Text = "配置路径：C:\\Users\\LayoutVerification\\一个很长的配置目录名称\\nested-folder\\nested-folder\\config.toml · Responses API · 中英文 mixed content";
        GetPrivate<Label>(form, "_usageDetail").Text = "认证状态、网络状态和接口格式说明必须完整换行显示，不能与下方的状态说明或分组边框发生重叠。";
        AssertMainLayout(form, new Size(1040, 720), "default");
        AssertMainLayout(form, new Size(760, 520), "compact");
        SimulateFontDpi(form, 200);
        AssertMainLayout(form, new Size(760, 520), "simulated-200dpi");
    });

    var managerForm = new ProviderManagerForm(providers, new OpenCodeUsageService(config, diagnostics), diagnostics);
    RunAndClose(managerForm, form =>
    {
        var modelCombo = (ComboBox)typeof(ProviderManagerForm).GetField("_modelBox", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(form)!;
        Assert(modelCombo.DropDownStyle == ComboBoxStyle.DropDownList, "manager model selector is a dropdown list");
        Assert(modelCombo.Items.Count >= 20, "manager offline OpenCode Go model list available");
        Assert(string.Equals(modelCombo.SelectedItem?.ToString(), "grok-4.5", StringComparison.OrdinalIgnoreCase), "manager selected OpenCode Go model is preserved");
        GetPrivate<Label>(managerForm, "_credentialStatus").Text = "环境变量：缺失 | 系统凭据：已保存；这是一段用于验证中英文 mixed content 能够完整换行显示的长状态信息。";
        GetPrivate<Label>(managerForm, "_message").Text = "保存、激活、备份和恢复操作产生的长消息必须完整可见，不能被底部边框截断。";
        AssertManagerLayout(managerForm, new Size(1080, 760), "default");
        AssertManagerLayout(managerForm, new Size(760, 520), "compact");
        SimulateFontDpi(managerForm, 200);
        AssertManagerLayout(managerForm, new Size(760, 520), "simulated-200dpi");
    });

    var invalid = providers.SaveProvider(new ProviderDefinition { Id = "bad.id", DisplayName = "Bad", BaseUrl = "https://example.test", WireApi = "responses" }, "");
    Assert(!invalid.Success, "invalid provider rejected");
    var backToOpenAi = providers.Activate("openai", null);
    Assert(backToOpenAi.Success, "switch back to built-in provider");
    var removed = providers.RemoveProvider("new_provider");
    Assert(removed.Success, "provider removed");
    Assert(!config.Load().Providers.Any(p => p.Id == "new_provider"), "provider removed from config");
    var removedGo = providers.RemoveProvider("opencode_go");
    Assert(removedGo.Success, "OpenCode Go provider removed");

    RunAndClose(new ProviderManagerForm(providers, new OpenCodeUsageService(config, diagnostics), diagnostics));
    Console.WriteLine("APP_SMOKE_OK");
}
finally
{
    Environment.SetEnvironmentVariable("CODEX_HOME", previousCodexHome, EnvironmentVariableTarget.Process);
    Environment.SetEnvironmentVariable("LOCALAPPDATA", previousLocalAppData, EnvironmentVariableTarget.Process);
    Environment.SetEnvironmentVariable("OPENCODE_GO_API_KEY", previousOpenCodeKey, EnvironmentVariableTarget.Process);
    Environment.SetEnvironmentVariable(smokeOpenCodeKey, previousSmokeOpenCodeKey, EnvironmentVariableTarget.Process);
}

static void Assert(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException("Smoke test failed: " + name);
}

static void AssertManagerLayout(Form form, Size clientSize, string name)
{
    SetLogicalClientSize(form, clientSize);
    form.PerformLayout();
    Application.DoEvents();

    var split = GetPrivate<SplitContainer>(form, "_providerSplit");
    var viewport = GetPrivate<Panel>(form, "_detailsViewport");
    var details = GetPrivate<TableLayoutPanel>(form, "_detailsContent");
    var secret = GetPrivate<TextBox>(form, "_secretBox");
    var backup = GetPrivate<ComboBox>(form, "_backupBox");
    var save = GetPrivate<Button>(form, "_saveButton");
    var activate = GetPrivate<Button>(form, "_activateButton");
    var delete = GetPrivate<Button>(form, "_deleteButton");

    if (split.Orientation == Orientation.Vertical)
    {
        Assert(split.Panel1.Width >= Scale(form, 280), $"manager {name} left panel remains usable");
        Assert(split.Panel2.Width >= Scale(form, 500), $"manager {name} details panel remains usable");
    }
    else
    {
        Assert(split.Panel1.Height >= Scale(form, 130), $"manager {name} stacked provider list remains usable");
        Assert(split.Panel2.Height >= Scale(form, 200), $"manager {name} stacked details remain usable");
    }
    Assert(viewport.ClientSize.Width > 0 && details.Width <= viewport.ClientSize.Width, $"manager {name} details content fits horizontally");
    Assert(!viewport.HorizontalScroll.Visible, $"manager {name} does not require horizontal scrolling");
    Assert(secret.Width >= Scale(form, 260), $"manager {name} credential editor remains readable");
    Assert(backup.Width >= Scale(form, 260), $"manager {name} backup selector remains readable");
    Assert(ButtonTextFits(save) && ButtonTextFits(activate) && ButtonTextFits(delete), $"manager {name} footer buttons retain readable widths");
    AssertTextIsNotClipped(form, $"manager {name}");
    CaptureLayout(form, $"manager-{name}");
}

static T GetPrivate<T>(object instance, string fieldName) where T : class
{
    return (T)(instance.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(instance)
        ?? throw new InvalidOperationException("Smoke test missing field: " + fieldName));
}

static void AssertMainLayout(Form form, Size clientSize, string name)
{
    SetLogicalClientSize(form, clientSize);
    form.PerformLayout();
    Application.DoEvents();

    var viewport = FindNamed<Panel>(form, "MainViewport");
    var body = FindNamed<TableLayoutPanel>(form, "ResponsiveMainBody");
    var modelCombo = GetPrivate<ComboBox>(form, "_modelCombo");
    Assert(!viewport.HorizontalScroll.Visible, $"main {name} does not require horizontal scrolling");
    Assert(modelCombo.Height >= modelCombo.PreferredHeight, $"main {name} model selector is tall enough");
    Assert(!Descendants(form).OfType<Button>().Any(button => button.Text == "▼"), $"main {name} has no duplicate model dropdown button");
    Assert(body.ColumnCount == (clientSize.Width < 1100 ? 1 : 2), $"main {name} responsive body mode");
    AssertTextIsNotClipped(form, $"main {name}");
    CaptureLayout(form, $"main-{name}");
}

static void AssertTextIsNotClipped(Control root, string context)
{
    foreach (var label in Descendants(root).OfType<Label>().Where(label => label.Visible && !string.IsNullOrWhiteSpace(label.Text)))
    {
        var isWrapping = label.GetType().Name.Contains("WrappingLabel", StringComparison.Ordinal);
        var available = new Size(Math.Max(1, label.ClientSize.Width - label.Padding.Horizontal), int.MaxValue);
        var flags = TextFormatFlags.NoPadding | (isWrapping ? TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl : TextFormatFlags.SingleLine);
        var required = TextRenderer.MeasureText(label.Text, label.Font, available, flags);
        Assert(label.ClientSize.Height - label.Padding.Vertical + 2 >= required.Height, $"{context} label text fits: {TrimForMessage(label.Text)}");
    }

    foreach (var group in Descendants(root).OfType<GroupBox>().Where(group => group.Visible))
    {
        var caption = TextRenderer.MeasureText(group.Text, group.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        Assert(group.DisplayRectangle.Top >= caption.Height, $"{context} group caption has reserved space: {group.Text}");
    }

    foreach (var parent in Descendants(root).Prepend(root).Where(parent => parent.Visible))
    {
        if (parent is SplitContainer) continue; // WinForms reports splitter panels beyond the border-adjusted client rectangle.
        var scrollsVertically = parent is ScrollableControl scrollable && scrollable.AutoScroll;
        foreach (Control child in parent.Controls)
        {
            if (!child.Visible) continue;
            Assert(child.Right <= parent.ClientSize.Width + 2, $"{context} child fits horizontally: {ControlName(child)}");
            if (!scrollsVertically) Assert(child.Bottom <= parent.ClientSize.Height + 2, $"{context} child fits vertically: {ControlName(child)} in {ControlName(parent)} child={child.Bounds} parent={parent.ClientSize}");
        }
    }
}

static IEnumerable<Control> Descendants(Control root)
{
    foreach (Control child in root.Controls)
    {
        yield return child;
        foreach (var descendant in Descendants(child)) yield return descendant;
    }
}

static T FindNamed<T>(Control root, string name) where T : Control
{
    return Descendants(root).OfType<T>().FirstOrDefault(control => control.Name == name)
        ?? throw new InvalidOperationException("Smoke test missing named control: " + name);
}

static void SetLogicalClientSize(Form form, Size logicalSize)
{
    form.ClientSize = new Size(Scale(form, logicalSize.Width), Scale(form, logicalSize.Height));
}

static int Scale(Control control, int logicalPixels) =>
    (int)Math.Round(logicalPixels * Math.Max(96, control.DeviceDpi) / 96D, MidpointRounding.AwayFromZero);

static bool ButtonTextFits(Button button)
{
    var text = TextRenderer.MeasureText(button.Text, button.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
    return button.ClientSize.Width >= text.Width + button.Padding.Horizontal + 4
        && button.ClientSize.Height >= text.Height + button.Padding.Vertical;
}

static void SimulateFontDpi(Control root, int targetDpi)
{
    var factor = targetDpi / (float)Math.Max(96, root.DeviceDpi);
    foreach (var control in Descendants(root).Prepend(root))
    {
        control.Font = new Font(control.Font.FontFamily, control.Font.Size * factor, control.Font.Style, GraphicsUnit.Point);
    }
    root.PerformLayout();
    Application.DoEvents();
}

static void CaptureLayout(Form form, string name)
{
    var directory = Environment.GetEnvironmentVariable("LAYOUT_SCREENSHOT_DIR");
    if (string.IsNullOrWhiteSpace(directory)) return;
    Directory.CreateDirectory(directory);
    using var bitmap = new Bitmap(Math.Max(1, form.Width), Math.Max(1, form.Height));
    form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
    bitmap.Save(Path.Combine(directory, name + $"-{form.DeviceDpi}dpi.png"));
}

static string TrimForMessage(string text) => text.Length <= 36 ? text : text[..36] + "…";

static string ControlName(Control control) => !string.IsNullOrWhiteSpace(control.Name)
    ? control.Name
    : control.GetType().Name + (string.IsNullOrWhiteSpace(control.Text) ? string.Empty : $"({TrimForMessage(control.Text)})");

static void RunAndClose(Form form, Action<Form>? verify = null)
{
    Console.WriteLine("UI_SMOKE_RUNNING_" + form.GetType().Name);
    using var timer = new System.Windows.Forms.Timer { Interval = 300 };
    timer.Tick += (_, _) =>
    {
        timer.Stop();
        try
        {
            verify?.Invoke(form);
            form.Close();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("UI_SMOKE_VERIFY_EXCEPTION: " + ex);
            form.Close();
            Environment.Exit(2);
        }
    };
    form.Shown += (_, _) =>
    {
        Console.WriteLine("UI_SMOKE_SHOWN_" + form.GetType().Name);
        timer.Start();
    };
    Application.Run(form);
}
