using System.Diagnostics;

namespace CodexProviderSwitcher;

public sealed class MainForm : Form
{
    private readonly ProviderService _providers;
    private readonly OpenCodeUsageService _usage;
    private readonly PluginBridgeService _pluginBridge;
    private readonly DiagnosticService _diagnostics;

    private readonly ComboBox _providerCombo = UiTheme.ComboBox();
    private readonly ComboBox _modelCombo = UiTheme.ComboBox();
    private readonly Label _activeStatus = UiTheme.WrappedLabel("加载中…", 13);
    private readonly Label _configStatus = UiTheme.WrappedLabel(string.Empty, 9, true);
    private readonly Label _notice = UiTheme.WrappedLabel(string.Empty, 9, true);
    private readonly Label _usageState = UiTheme.Label("尚未刷新", 10, true);
    private readonly Label _rollingValue = UiTheme.Label("—", 12);
    private readonly Label _weeklyValue = UiTheme.Label("—", 12);
    private readonly Label _monthlyValue = UiTheme.Label("—", 12);
    private readonly Label _usageAccount = UiTheme.WrappedLabel(string.Empty, 9, true);
    private readonly Label _usageDetail = UiTheme.WrappedLabel(string.Empty, 9, true);
    private readonly Button _switchButton = UiTheme.Button("切换到所选 Provider", true);
    private readonly Button _refreshButton = UiTheme.Button("刷新");
    private List<ProviderProfile> _profiles = new();
    private bool _loading;
    private readonly CancellationTokenSource _usagePollingCts = new();
    private Task? _usagePollingTask;

    public MainForm(ProviderService providers, OpenCodeUsageService usage, PluginBridgeService pluginBridge, DiagnosticService diagnostics)
    {
        _providers = providers;
        _usage = usage;
        _pluginBridge = pluginBridge;
        _diagnostics = diagnostics;
        UiTheme.StyleForm(this);
        Text = "Codex Provider Switcher";
        UiTheme.SetResponsiveWindowSize(this, new Size(1040, 720), new Size(760, 520));
        BuildLayout();
        Load += async (_, _) =>
        {
            await RefreshAsync();
            _usagePollingTask = RunUsagePollingAsync(_usagePollingCts.Token);
        };
        FormClosed += (_, _) => _usagePollingCts.Cancel();
    }

    private void BuildLayout()
    {
        var viewport = new Panel { Name = "MainViewport", Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiTheme.Background };
        var root = UiTheme.AutoTable();
        root.Name = "MainContent";
        root.RowCount = 3;
        root.Padding = new Padding(18, 16, 18, 18);
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        viewport.Controls.Add(root);
        Controls.Add(viewport);

        var header = UiTheme.AutoTable();
        header.Dock = DockStyle.Top;
        header.RowCount = 3;
        header.Padding = new Padding(0, 4, 0, 2);
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var title = UiTheme.Label("Codex Provider Switcher", 20);
        title.Name = "MainTitle";
        title.Dock = DockStyle.Top;
        title.Margin = new Padding(0);
        title.Font = new Font("Segoe UI Semibold", 20F);
        var subtitle = UiTheme.WrappedLabel("独立应用 · Provider 管理 · OpenCode Go 用量", 9, true);
        subtitle.Margin = new Padding(0);
        subtitle.Padding = new Padding(2, 0, 0, 0);
        header.Controls.Add(title, 0, 0);
        header.Controls.Add(subtitle, 0, 1);

        var headerButtons = UiTheme.AutoFlow();
        headerButtons.Name = "HeaderActions";
        headerButtons.Padding = new Padding(0, 4, 0, 0);
        var manageButton = UiTheme.Button("管理 Provider");
        manageButton.MinimumSize = new Size(136, 38);
        manageButton.Click += (_, _) => OpenManager();
        var pluginButton = UiTheme.Button("安装 Codex 集成");
        pluginButton.MinimumSize = new Size(146, 38);
        pluginButton.Click += async (_, _) => await InstallPluginAsync(pluginButton);
        var configButton = UiTheme.Button("配置目录");
        configButton.MinimumSize = new Size(100, 38);
        configButton.Click += (_, _) => OpenConfigDirectory();
        var backupButton = UiTheme.Button("备份/恢复");
        backupButton.MinimumSize = new Size(100, 38);
        backupButton.Click += (_, _) => OpenBackupDialog();
        headerButtons.Controls.Add(manageButton);
        headerButtons.Controls.Add(pluginButton);
        headerButtons.Controls.Add(backupButton);
        headerButtons.Controls.Add(configButton);
        header.Controls.Add(headerButtons, 0, 2);
        root.Controls.Add(header, 0, 0);

        var status = UiTheme.Group("当前配置");
        status.Name = "CurrentConfigurationGroup";
        var statusLayout = UiTheme.AutoTable(2);
        statusLayout.Dock = DockStyle.Fill;
        statusLayout.RowCount = 2;
        statusLayout.Padding = new Padding(4, 0, 4, 0);
        statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75));
        statusLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        statusLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        statusLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _activeStatus.Name = "ActiveProviderStatus";
        statusLayout.Controls.Add(_activeStatus, 0, 0);
        _usageState.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _usageState.Margin = new Padding(8, 4, 0, 4);
        _usageState.TextAlign = ContentAlignment.MiddleRight;
        statusLayout.Controls.Add(_usageState, 1, 0);
        _configStatus.Name = "ConfigPathStatus";
        statusLayout.Controls.Add(_configStatus, 0, 1);
        statusLayout.SetColumnSpan(_configStatus, 2);
        status.Controls.Add(statusLayout);
        root.Controls.Add(status, 0, 1);

        var body = UiTheme.AutoTable(2);
        body.Name = "ResponsiveMainBody";
        body.Dock = DockStyle.Top;
        var providerPanel = BuildProviderPanel();
        var usagePanel = BuildUsagePanel();
        root.Controls.Add(body, 0, 2);

        var compactBody = false;
        var bodyInitialized = false;
        void ApplyBodyLayout()
        {
            if (root.ClientSize.Width <= 0) return;
            var useCompactLayout = root.ClientSize.Width < UiTheme.Scale(this, 1100);
            if (!bodyInitialized || compactBody != useCompactLayout)
            {
                bodyInitialized = true;
                compactBody = useCompactLayout;
                body.SuspendLayout();
                body.Controls.Clear();
                body.ColumnStyles.Clear();
                body.RowStyles.Clear();
                if (useCompactLayout)
                {
                    body.ColumnCount = 1;
                    body.RowCount = 2;
                    body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                    body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    body.Controls.Add(providerPanel, 0, 0);
                    body.Controls.Add(usagePanel, 0, 1);
                }
                else
                {
                    body.ColumnCount = 2;
                    body.RowCount = 1;
                    body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                    body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                    body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    body.Controls.Add(providerPanel, 0, 0);
                    body.Controls.Add(usagePanel, 1, 0);
                }
                body.ResumeLayout(true);
            }
        }
        void ResizeContent()
        {
            var width = Math.Max(1, viewport.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
            if (root.Width != width) root.Width = width;
            ApplyBodyLayout();
        }
        viewport.Resize += (_, _) => ResizeContent();
        DpiChanged += (_, _) => BeginInvoke(ResizeContent);
        ResizeContent();
    }

    private Control BuildProviderPanel()
    {
        var group = UiTheme.Group("Provider 快速切换");
        group.Name = "ProviderQuickSwitchGroup";
        var layout = UiTheme.AutoTable();
        layout.Dock = DockStyle.Fill;
        layout.RowCount = 7;
        layout.Padding = new Padding(2, 0, 2, 0);
        for (var i = 0; i < layout.RowCount; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(UiTheme.WrappedLabel("选择 Provider", 9, true), 0, 0);
        layout.Controls.Add(_providerCombo, 0, 1);
        layout.Controls.Add(UiTheme.WrappedLabel("主力模型（仅 OpenCode Go 生效）", 9, true), 0, 2);
        _modelCombo.Name = "PrimaryModelCombo";
        layout.Controls.Add(_modelCombo, 0, 3);
        var protocolNote = UiTheme.WrappedLabel("Responses API 是当前 Codex 支持的协议。其他 Provider 激活时保留当前模型。", 9, true);
        layout.Controls.Add(protocolNote, 0, 4);
        var buttons = UiTheme.AutoFlow();
        buttons.Padding = new Padding(0, 3, 0, 0);
        _switchButton.MinimumSize = new Size(190, 38);
        _switchButton.Click += async (_, _) => await ActivateSelectedAsync();
        _refreshButton.MinimumSize = new Size(86, 38);
        _refreshButton.Click += async (_, _) => await RefreshAsync();
        buttons.Controls.Add(_switchButton);
        buttons.Controls.Add(_refreshButton);
        layout.Controls.Add(buttons, 0, 5);
        _notice.Text = "提示：修改 Provider 后请重新启动 Codex 并创建新对话。";
        _notice.TextAlign = ContentAlignment.TopLeft;
        _notice.Padding = new Padding(0, 4, 0, 0);
        layout.Controls.Add(_notice, 0, 6);
        group.Controls.Add(layout);

        _providerCombo.DisplayMember = nameof(ProviderProfile.DisplayName);
        _providerCombo.SelectedIndexChanged += async (_, _) => await ProviderSelectionChangedAsync();
        return group;
    }

    private Control BuildUsagePanel()
    {
        var group = UiTheme.Group("OpenCode Go 用量");
        group.Name = "OpenCodeUsageGroup";
        var layout = UiTheme.AutoTable();
        layout.Dock = DockStyle.Fill;
        layout.RowCount = 7;
        layout.Padding = new Padding(2, 0, 2, 0);
        for (var i = 0; i < layout.RowCount; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(UiTheme.WrappedLabel("用量仅在当前 Provider 为 OpenCode Go 时显示。", 9, true), 0, 0);

        var cards = UiTheme.AutoTable(3);
        cards.Name = "QuotaCards";
        cards.Dock = DockStyle.Fill;
        var quotaCards = new[] { CreateQuotaCard("5-HOUR", _rollingValue), CreateQuotaCard("WEEKLY", _weeklyValue), CreateQuotaCard("MONTHLY", _monthlyValue) };
        var stackedCards = false;
        var cardsInitialized = false;
        var updatingCards = false;
        void ApplyCardLayout()
        {
            if (updatingCards) return;
            var stack = cards.ClientSize.Width > 0 && cards.ClientSize.Width < UiTheme.Scale(cards, 620);
            if (cardsInitialized && stackedCards == stack) return;
            cardsInitialized = true;
            stackedCards = stack;
            updatingCards = true;
            try
            {
                cards.SuspendLayout();
                cards.Controls.Clear();
                cards.ColumnStyles.Clear();
                cards.RowStyles.Clear();
                if (stack)
                {
                    cards.ColumnCount = 1;
                    cards.RowCount = quotaCards.Length;
                    cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                    for (var i = 0; i < quotaCards.Length; i++)
                    {
                        cards.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                        cards.Controls.Add(quotaCards[i], 0, i);
                    }
                }
                else
                {
                    cards.ColumnCount = quotaCards.Length;
                    cards.RowCount = 1;
                    for (var i = 0; i < quotaCards.Length; i++)
                    {
                        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / quotaCards.Length));
                        cards.Controls.Add(quotaCards[i], i, 0);
                    }
                    cards.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                }
                cards.ResumeLayout(true);
            }
            finally
            {
                updatingCards = false;
            }
        }
        cards.SizeChanged += (_, _) => ApplyCardLayout();
        ApplyCardLayout();
        layout.Controls.Add(cards, 0, 1);

        _usageAccount.Name = "UsageAccountSummary";
        _usageAccount.TextAlign = ContentAlignment.MiddleLeft;
        _usageAccount.Padding = new Padding(2, 4, 0, 0);
        layout.Controls.Add(_usageAccount, 0, 2);

        var usageButtons = UiTheme.AutoFlow();
        usageButtons.Padding = new Padding(0, 3, 0, 0);
        var refreshUsage = UiTheme.Button("刷新用量", true);
        refreshUsage.MinimumSize = new Size(120, 38);
        refreshUsage.Click += async (_, _) => await RefreshUsageAsync();
        var consoleButton = UiTheme.Button("打开 OpenCode 控制台");
        consoleButton.MinimumSize = new Size(170, 38);
        consoleButton.Click += (_, _) => OpenOpenCodeConsole();
        usageButtons.Controls.Add(refreshUsage);
        usageButtons.Controls.Add(consoleButton);
        layout.Controls.Add(usageButtons, 0, 3);
        _usageDetail.TextAlign = ContentAlignment.TopLeft;
        _usageDetail.Padding = new Padding(0, 4, 0, 0);
        layout.Controls.Add(_usageDetail, 0, 4);
        layout.Controls.Add(UiTheme.WrappedLabel("状态说明", 9, true), 0, 5);
        var help = UiTheme.WrappedLabel("网络错误、认证错误和接口格式变化会明确显示，不会把缺失数据伪装成 0%。官方未提供公开用量接口时，请使用“打开 OpenCode 控制台”。", 9, true);
        layout.Controls.Add(help, 0, 6);
        group.Controls.Add(layout);
        return group;
    }

    private static Control CreateQuotaCard(string title, Label value)
    {
        var panel = UiTheme.AutoTable();
        panel.Dock = DockStyle.Fill;
        panel.BackColor = UiTheme.PanelAlt;
        panel.Margin = new Padding(5);
        panel.Padding = new Padding(10);
        panel.MinimumSize = new Size(140, 96);
        panel.RowCount = 2;
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var label = UiTheme.Label(title, 8, true);
        label.Dock = DockStyle.Fill;
        value.Dock = DockStyle.Fill;
        value.Font = new Font("Segoe UI Semibold", 17F);
        value.ForeColor = UiTheme.Accent;
        panel.Controls.Add(label, 0, 0);
        panel.Controls.Add(value, 0, 1);
        return panel;
    }

    private async Task RefreshAsync()
    {
        try
        {
            _loading = true;
            var snapshot = _providers.Load();
            if (!File.Exists(snapshot.Path))
            {
                var created = new ConfigService(_diagnostics).EnsureDefaultConfig();
                if (!created.Success) { ShowResult(created); return; }
                snapshot = _providers.Load();
            }
            _profiles = _providers.GetProfiles().ToList();
            _providerCombo.DataSource = null;
            _providerCombo.DataSource = _profiles;
            var selected = _profiles.FindIndex(p => p.Id.Equals(snapshot.ActiveProvider, StringComparison.OrdinalIgnoreCase));
            _providerCombo.SelectedIndex = selected >= 0 ? selected : 0;
            _activeStatus.Text = $"{GetProviderName(snapshot.ActiveProvider)}  ·  {snapshot.ActiveModel}";
            _configStatus.Text = $"配置：{snapshot.Path}    推理强度：{snapshot.ReasoningEffort.ToUpperInvariant()}";
            _loading = false;
            await ProviderSelectionChangedAsync();
            await RefreshUsageAsync();
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Main refresh failed.", ex);
            ShowResult(OperationResult.Fail("读取当前配置失败。", ex.Message));
        }
        finally
        {
            _loading = false;
        }
    }

    private async Task ProviderSelectionChangedAsync()
    {
        if (_loading || _providerCombo.SelectedItem is not ProviderProfile profile) return;
        var isGo = profile.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase);
        _modelCombo.Enabled = isGo;
        _switchButton.Enabled = true;
        _modelCombo.Items.Clear();
        if (!isGo)
        {
            _modelCombo.Items.Add("仅 OpenCode Go 可切换模型");
            _modelCombo.SelectedIndex = 0;
            return;
        }

        var models = await _usage.GetModelsAsync(profile.Definition.EnvironmentKey);
        foreach (var model in models) _modelCombo.Items.Add(model);
        var selected = !string.IsNullOrWhiteSpace(profile.PrimaryModel) ? profile.PrimaryModel : _providers.Load().ActiveModel;
        if (string.IsNullOrWhiteSpace(selected) || !_modelCombo.Items.Contains(selected)) selected = models.FirstOrDefault() ?? "gpt-5.6-luna";
        if (!_modelCombo.Items.Contains(selected)) _modelCombo.Items.Add(selected);
        _modelCombo.SelectedItem = selected;
    }

    private async Task ActivateSelectedAsync()
    {
        if (_providerCombo.SelectedItem is not ProviderProfile profile) return;
        _switchButton.Enabled = false;
        try
        {
            var model = profile.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase) ? (_modelCombo.SelectedItem?.ToString() ?? string.Empty).Trim() : null;
            if (profile.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(model))
            {
                ShowResult(OperationResult.Fail("请先从模型下拉列表中选择一个模型。"));
                return;
            }
            var result = _providers.Activate(profile.Id, model);
            ShowResult(result);
            if (result.Success) await RefreshAsync();
        }
        finally { _switchButton.Enabled = true; }
    }

    private async Task RefreshUsageAsync()
    {
        _refreshButton.Enabled = false;
        try
        {
            var snapshot = await _usage.GetUsageSnapshotAsync();
            _usageState.Text = snapshot.State switch
            {
                "ready" => $"Live · {snapshot.UpdatedAt:HH:mm:ss}",
                "stale" => $"Stale · {snapshot.UpdatedAt:HH:mm:ss}",
                "inactive" => "Inactive",
                "auth_required" => "Auth required",
                "endpoint_unavailable" => "仅官方控制台",
                "schema_error" => "Schema changed",
                _ => snapshot.State
            };
            _usageState.ForeColor = snapshot.State == "ready" ? UiTheme.Accent : UiTheme.Muted;
            _rollingValue.Text = FormatQuota(snapshot.Rolling);
            _weeklyValue.Text = FormatQuota(snapshot.Weekly);
            _monthlyValue.Text = FormatQuota(snapshot.Monthly);
            _usageAccount.Text = $"余额 {FormatMoney(snapshot.Balance)} · 本月 {FormatMoney(snapshot.TotalCost)} · Token {FormatTokens(snapshot.TotalTokens)}";
            _usageDetail.Text = $"{snapshot.Message} {snapshot.Detail}";
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Usage refresh failed.", ex);
            _usageState.Text = "Error";
            _usageDetail.Text = "读取用量失败。";
        }
        finally { _refreshButton.Enabled = true; }
    }

    private async Task RunUsagePollingAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        try
        {
            while (await timer.WaitForNextTickAsync(cancellationToken)) await RefreshUsageAsync();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
    }

    private void OpenManager()
    {
        using var manager = new ProviderManagerForm(_providers, _usage, _diagnostics);
        manager.ShowDialog(this);
        _ = RefreshAsync();
    }

    private async Task InstallPluginAsync(Button button)
    {
        button.Enabled = false;
        try
        {
            var result = await _pluginBridge.InstallAsync();
            ShowResult(result);
        }
        finally { button.Enabled = true; }
    }

    private void OpenConfigDirectory()
    {
        try
        {
            var path = _providers.ConfigPath;
            var directory = Path.GetDirectoryName(path)!;
            Directory.CreateDirectory(directory);
            Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = $"/select,\"{path}\"", UseShellExecute = true });
        }
        catch (Exception ex) { ShowResult(OperationResult.Fail("无法打开配置目录。", ex.Message)); }
    }

    private void OpenOpenCodeConsole()
    {
        try
        {
            Process.Start(new ProcessStartInfo { FileName = "https://opencode.ai/zen", UseShellExecute = true });
        }
        catch (Exception ex) { ShowResult(OperationResult.Fail("无法打开 OpenCode 控制台。", ex.Message)); }
    }

    private void OpenBackupDialog()
    {
        var backups = _providers.Backups();
        if (backups.Count == 0)
        {
            MessageBox.Show(this, "当前还没有应用创建的配置备份。每次保存或切换 Provider 前会自动创建备份。", "备份/恢复", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        using var dialog = new OpenFileDialog
        {
            Title = "选择 Codex 配置备份",
            Filter = "Codex/database backups (*.bak;*.db.backup-*)|*.bak;*.db.backup-*|All files (*.*)|*.*",
            InitialDirectory = Path.GetDirectoryName(backups[0])
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (MessageBox.Show(this, "恢复前会再次备份当前配置，确定继续吗？", "恢复配置", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        var result = _providers.Restore(dialog.FileName);
        ShowResult(result);
        if (result.Success) _ = RefreshAsync();
    }

    private string GetProviderName(string id) => _profiles.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase))?.DisplayName ?? id;

    private static string FormatQuota(QuotaStatus quota) => quota.Available && quota.UsagePercent.HasValue ? $"{quota.UsagePercent:0.##}%" : "—";

    private static string FormatMoney(decimal? value) => value.HasValue ? $"${value.Value:0.00}" : "—";

    private static string FormatTokens(long? value) => value.HasValue ? value.Value.ToString("N0") : "—";

    private void ShowResult(OperationResult result)
    {
        _notice.Text = string.IsNullOrWhiteSpace(result.Detail) ? result.Message : $"{result.Message} {result.Detail}";
        _notice.ForeColor = result.Success ? UiTheme.Accent : UiTheme.Danger;
        if (!result.Success) MessageBox.Show(this, _notice.Text, "Codex Provider Switcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
