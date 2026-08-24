namespace CodexProviderSwitcher;

public sealed class ProviderManagerForm : Form
{
    private sealed class ProviderListItem
    {
        public bool IsNew { get; init; }
        public ProviderProfile? Profile { get; init; }
        public string Id => IsNew ? string.Empty : Profile?.Id ?? string.Empty;
        public override string ToString() => IsNew ? "+ 新增 Provider" : $"{Profile?.DisplayName}  ·  {Profile?.Id}";
    }

    private readonly ProviderService _providers;
    private readonly OpenCodeUsageService _usage;
    private readonly DiagnosticService _diagnostics;
    private readonly ListBox _providerList = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle, BackColor = UiTheme.PanelAlt, ForeColor = UiTheme.Text, IntegralHeight = false, HorizontalScrollbar = true };
    private readonly TextBox _idBox = UiTheme.TextBox();
    private readonly TextBox _nameBox = UiTheme.TextBox();
    private readonly ComboBox _typeBox = UiTheme.ComboBox();
    private readonly TextBox _baseUrlBox = UiTheme.TextBox();
    private readonly TextBox _envKeyBox = UiTheme.TextBox();
    private readonly TextBox _instructionsBox = UiTheme.TextBox(multiline: true);
    private readonly ComboBox _modelBox = UiTheme.ComboBox();
    private readonly TextBox _secretBox = UiTheme.TextBox(password: true);
    private readonly ComboBox _backupBox = UiTheme.ComboBox();
    private readonly Label _credentialStatus = UiTheme.Label("未配置凭据", 9, true);
    private readonly Label _message = UiTheme.Label(string.Empty, 9, true);
    private readonly Button _saveButton = UiTheme.Button("保存 Provider", true);
    private readonly Button _activateButton = UiTheme.Button("设为当前");
    private readonly Button _deleteButton = UiTheme.Button("删除");
    private readonly ToolTip _toolTip = new() { AutoPopDelay = 12000, InitialDelay = 350, ReshowDelay = 100, ShowAlways = true };
    private readonly SplitContainer _providerSplit = new() { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, BackColor = UiTheme.Background, SplitterWidth = 8 };
    private readonly Panel _detailsViewport = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiTheme.Background };
    private readonly TableLayoutPanel _detailsContent = new() { Name = "ProviderDetailsContent", Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, BackColor = UiTheme.Background, Margin = new Padding(0) };
    private bool _editingNew;
    private bool _loading;
    private bool _modelLoading;
    private bool _resizingSplit;
    private int _modelLoadVersion;
    private string _modelPreference = string.Empty;

    public ProviderManagerForm(ProviderService providers, OpenCodeUsageService usage, DiagnosticService diagnostics)
    {
        _providers = providers;
        _usage = usage;
        _diagnostics = diagnostics;
        UiTheme.StyleForm(this);
        Text = "管理 Provider";
        UiTheme.SetResponsiveWindowSize(this, new Size(1080, 760), new Size(760, 520));
        BuildLayout();
        Load += (_, _) => RefreshList();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Name = "ProviderManagerRoot", Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(16), BackColor = UiTheme.Background, Margin = new Padding(0) };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(root);

        var title = UiTheme.Label("Provider 管理", 18);
        title.Name = "ProviderManagerTitle";
        title.Font = new Font("Segoe UI Semibold", 18F);
        title.Dock = DockStyle.Top;
        title.Margin = new Padding(0);
        root.Controls.Add(title, 0, 0);

        _providerSplit.FixedPanel = FixedPanel.None;
        root.Controls.Add(_providerSplit, 0, 1);

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = UiTheme.Background, Padding = new Padding(0, 0, 10, 0), Margin = new Padding(0) };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var listTitle = UiTheme.Label("Provider 列表", 9, true);
        listTitle.Dock = DockStyle.Top;
        left.Controls.Add(listTitle, 0, 0);
        left.Controls.Add(_providerList, 0, 1);
        var listButtons = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 1, BackColor = Color.Transparent, Margin = new Padding(0), Padding = new Padding(0, 4, 0, 0) };
        listButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        listButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var newButton = UiTheme.Button("新增", true); ConfigureButton(newButton, 100); newButton.Dock = DockStyle.Fill; newButton.Click += (_, _) => BeginNew();
        var copyButton = UiTheme.Button("复制当前"); ConfigureButton(copyButton, 112); copyButton.Dock = DockStyle.Fill; copyButton.Click += (_, _) => DuplicateCurrent();
        listButtons.Controls.Add(newButton, 0, 0); listButtons.Controls.Add(copyButton, 1, 0);
        left.Controls.Add(listButtons, 0, 2);
        _providerSplit.Panel1.Controls.Add(left);

        _providerSplit.Panel2.Controls.Add(BuildDetails());

        var footer = UiTheme.AutoFlow(FlowDirection.RightToLeft);
        footer.Name = "ProviderManagerActions";
        footer.Padding = new Padding(0, 4, 0, 0);
        var close = UiTheme.Button("关闭"); ConfigureButton(close, 92); close.Click += (_, _) => Close();
        ConfigureButton(_deleteButton, 100); _deleteButton.Click += (_, _) => DeleteCurrent();
        ConfigureButton(_activateButton, 112); _activateButton.Click += (_, _) => ActivateCurrentAsync();
        ConfigureButton(_saveButton, 136); _saveButton.Click += (_, _) => SaveCurrent();
        footer.Controls.Add(close); footer.Controls.Add(_deleteButton); footer.Controls.Add(_activateButton); footer.Controls.Add(_saveButton);
        root.Controls.Add(footer, 0, 2);

        _providerList.SelectedIndexChanged += (_, _) => LoadSelected();
        _providerList.MouseMove += (_, args) => UpdateListToolTip(args.Location);
        _providerList.MouseLeave += (_, _) => _toolTip.SetToolTip(_providerList, string.Empty);
        _typeBox.SelectedIndexChanged += async (_, _) => await TypeChangedAsync();
        _modelBox.SelectedIndexChanged += (_, _) =>
        {
            if (!_modelLoading && _typeBox.SelectedIndex == 0 && _modelBox.SelectedItem is not null)
            {
                _modelPreference = _modelBox.SelectedItem.ToString()?.Trim() ?? string.Empty;
            }
        };
        _envKeyBox.TextChanged += (_, _) => UpdateCredentialStatus();

        Resize += (_, _) => ConfigureSplit();
        DpiChanged += (_, _) => BeginInvoke(ConfigureSplit);
        Shown += (_, _) =>
        {
            ConfigureSplit();
            UpdateDetailsContentWidth();
        };
        ConfigureSplit();
        UpdateDetailsContentWidth();
    }

    private Control BuildDetails()
    {
        _detailsViewport.Padding = new Padding(0);
        _detailsContent.ColumnStyles.Clear();
        _detailsContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _detailsContent.RowStyles.Clear();
        _detailsContent.RowCount = 3;
        _detailsContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _detailsContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _detailsContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _detailsContent.Controls.Add(BuildConnectionGroup(), 0, 0);
        _detailsContent.Controls.Add(BuildCredentialGroup(), 0, 1);
        _detailsContent.Controls.Add(BuildBackupGroup(), 0, 2);
        _detailsViewport.Controls.Add(_detailsContent);
        _detailsViewport.Resize += (_, _) => UpdateDetailsContentWidth();
        return _detailsViewport;
    }

    private Control BuildConnectionGroup()
    {
        var group = PrepareGroup(UiTheme.Group("Provider 连接信息"));
        var grid = new TableLayoutPanel { Name = "ProviderConnectionFields", Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2, RowCount = 8, BackColor = Color.Transparent, Margin = new Padding(0) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 8; i++) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AddRow(grid, "Provider ID", _idBox, 0);
        AddRow(grid, "显示名称", _nameBox, 1);
        _typeBox.Items.Add("OpenCode Go (Responses)");
        _typeBox.Items.Add("Responses-compatible Provider");
        AddRow(grid, "Provider 类型", _typeBox, 2);
        AddRow(grid, "Base URL", _baseUrlBox, 3);
        AddRow(grid, "凭据环境变量", _envKeyBox, 4);
        AddRow(grid, "环境变量说明", _instructionsBox, 5);
        AddRow(grid, "OpenCode Go 主力模型", _modelBox, 6);
        var hint = UiTheme.WrappedLabel("当前 Codex 版本只生成 wire_api = \"responses\"；非 OpenCode Go Provider 不会切换模型。", 9, true);
        hint.Padding = new Padding(0, 4, 0, 4);
        grid.Controls.Add(hint, 0, 7);
        grid.SetColumnSpan(hint, 2);
        PrepareEditor(_instructionsBox, 72);
        PrepareEditor(_idBox);
        PrepareEditor(_nameBox);
        PrepareEditor(_typeBox);
        PrepareEditor(_baseUrlBox);
        PrepareEditor(_envKeyBox);
        PrepareEditor(_modelBox);
        BindTextTooltip(_idBox);
        BindTextTooltip(_nameBox);
        BindTextTooltip(_baseUrlBox);
        BindTextTooltip(_envKeyBox);
        BindTextTooltip(_instructionsBox);
        group.Controls.Add(grid);
        return group;
    }

    private Control BuildCredentialGroup()
    {
        var group = PrepareGroup(UiTheme.Group("凭据（不会写入 config.toml、日志或命令行）"));
        var grid = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, RowCount = 4, BackColor = Color.Transparent, Margin = new Padding(0) };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 4; i++) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        PrepareEditor(_secretBox);
        grid.Controls.Add(_secretBox, 0, 0);

        var actions = UiTheme.AutoFlow();
        actions.Name = "CredentialActions";
        var save = UiTheme.Button("保存系统凭据"); ConfigureButton(save, 108); save.Click += (_, _) => SaveCredential();
        var import = UiTheme.Button("导入环境变量"); ConfigureButton(import, 108); import.Click += (_, _) => ImportCredential();
        var write = UiTheme.Button("写入用户环境"); ConfigureButton(write, 108); write.Click += (_, _) => WriteEnvironment();
        var clearCredential = UiTheme.Button("清除系统凭据"); ConfigureButton(clearCredential, 108); clearCredential.Click += (_, _) => ClearCredential();
        var clearEnvironment = UiTheme.Button("清除用户环境"); ConfigureButton(clearEnvironment, 108); clearEnvironment.Click += (_, _) => ClearEnvironment();
        actions.Controls.Add(save); actions.Controls.Add(import); actions.Controls.Add(write); actions.Controls.Add(clearCredential); actions.Controls.Add(clearEnvironment);
        grid.Controls.Add(actions, 0, 1);

        ConfigureWrappedLabel(_credentialStatus, 40);
        grid.Controls.Add(_credentialStatus, 0, 2);
        var help = UiTheme.WrappedLabel("Codex 实际通过 env_key 读取用户/进程环境变量；仅保存到 Credential Manager 不会自动注入 Codex。", 8, true);
        grid.Controls.Add(help, 0, 3);
        group.Controls.Add(grid);
        return group;
    }

    private Control BuildBackupGroup()
    {
        var group = PrepareGroup(UiTheme.Group("配置备份与恢复"));
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, RowCount = 3, BackColor = Color.Transparent, Margin = new Padding(0) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < 3; i++) layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        PrepareEditor(_backupBox);
        layout.Controls.Add(_backupBox, 0, 0);
        var actions = UiTheme.AutoFlow();
        var refresh = UiTheme.Button("刷新备份"); ConfigureButton(refresh, 112); refresh.Click += (_, _) => RefreshBackups();
        var restore = UiTheme.Button("恢复选中"); ConfigureButton(restore, 112); restore.Click += (_, _) => RestoreBackup();
        actions.Controls.Add(refresh); actions.Controls.Add(restore);
        layout.Controls.Add(actions, 0, 1);
        ConfigureWrappedLabel(_message, 40);
        layout.Controls.Add(_message, 0, 2);
        group.Controls.Add(layout);
        return group;
    }

    private static void AddRow(TableLayoutPanel grid, string label, Control editor, int row)
    {
        grid.RowCount = Math.Max(grid.RowCount, row + 1);
        while (grid.RowStyles.Count <= row) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var labelControl = UiTheme.WrappedLabel(label);
        labelControl.Dock = DockStyle.Fill;
        labelControl.TextAlign = ContentAlignment.MiddleLeft;
        labelControl.Margin = new Padding(0, 2, 8, 2);
        grid.Controls.Add(labelControl, 0, row);
        grid.Controls.Add(editor, 1, row);
    }

    private void ConfigureSplit()
    {
        if (_resizingSplit || !_providerSplit.IsHandleCreated || _providerSplit.ClientSize.Width <= 0) return;
        try
        {
            _resizingSplit = true;
            var compact = ClientSize.Width < UiTheme.Scale(this, 900);
            var orientation = compact ? Orientation.Horizontal : Orientation.Vertical;
            if (_providerSplit.Orientation != orientation)
            {
                _providerSplit.Panel1MinSize = 0;
                _providerSplit.Panel2MinSize = 0;
                _providerSplit.Orientation = orientation;
            }

            var available = (compact ? _providerSplit.ClientSize.Height : _providerSplit.ClientSize.Width) - _providerSplit.SplitterWidth;
            if (available <= 0) return;

            int firstMinimum;
            int secondMinimum;
            int target;
            if (compact)
            {
                firstMinimum = Math.Min(UiTheme.Scale(this, 140), Math.Max(0, available / 2));
                secondMinimum = Math.Min(UiTheme.Scale(this, 220), Math.Max(0, available - firstMinimum));
                target = Math.Clamp(UiTheme.Scale(this, 190), firstMinimum, Math.Max(firstMinimum, available - secondMinimum));
                _providerSplit.FixedPanel = FixedPanel.Panel1;
            }
            else
            {
                secondMinimum = Math.Min(UiTheme.Scale(this, 520), Math.Max(0, available - UiTheme.Scale(this, 280)));
                firstMinimum = Math.Min(UiTheme.Scale(this, 300), Math.Max(0, available - secondMinimum));
                target = (int)Math.Round(available * 0.36F);
                target = Math.Clamp(target, firstMinimum, Math.Max(firstMinimum, available - secondMinimum));
                _providerSplit.FixedPanel = FixedPanel.None;
            }

            _providerSplit.Panel1MinSize = firstMinimum;
            _providerSplit.Panel2MinSize = secondMinimum;
            _providerSplit.SplitterDistance = target;
        }
        finally
        {
            _resizingSplit = false;
        }
        UpdateDetailsContentWidth();
    }

    private void UpdateDetailsContentWidth()
    {
        if (_detailsViewport.ClientSize.Width <= 0) return;
        var width = Math.Max(1, _detailsViewport.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
        _detailsContent.Width = width;
        _detailsContent.MinimumSize = new Size(width, 0);
    }

    private static GroupBox PrepareGroup(GroupBox group)
    {
        group.AutoSize = true;
        group.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        group.Margin = new Padding(0, 4, 0, 4);
        return group;
    }

    private static void PrepareEditor(Control control, int minimumHeight = 0)
    {
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 2, 0, 4);
        if (minimumHeight <= 0) return;
        control.MinimumSize = new Size(0, minimumHeight);
    }

    private static void ConfigureButton(Button button, int width)
    {
        button.AutoSize = true;
        button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        button.MinimumSize = new Size(width, 38);
        button.Margin = new Padding(4, 3, 4, 3);
    }

    private static void ConfigureWrappedLabel(Label label, int minimumHeight)
    {
        label.AutoSize = true;
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.TopLeft;
        label.Padding = new Padding(0, 3, 0, 3);
        label.Margin = new Padding(0, 2, 0, 2);
        label.AutoEllipsis = false;
        label.UseCompatibleTextRendering = false;
        label.MinimumSize = new Size(0, 0);
    }

    private void BindTextTooltip(Control control)
    {
        void UpdateTooltip(object? _, EventArgs __) => _toolTip.SetToolTip(control, control.Text);
        UpdateTooltip(control, EventArgs.Empty);
        control.TextChanged += UpdateTooltip;
    }

    private void UpdateListToolTip(Point location)
    {
        var index = _providerList.IndexFromPoint(location);
        var text = index >= 0 && index < _providerList.Items.Count ? _providerList.Items[index]?.ToString() ?? string.Empty : string.Empty;
        _toolTip.SetToolTip(_providerList, text);
    }

    private void RefreshList(string? selectId = null)
    {
        _loading = true;
        try
        {
            var snapshot = _providers.Load();
            _providerList.Items.Clear();
            _providerList.Items.Add(new ProviderListItem { IsNew = true });
            foreach (var profile in _providers.GetProfiles()) _providerList.Items.Add(new ProviderListItem { Profile = profile });
            var target = selectId ?? snapshot.ActiveProvider;
            var index = 0;
            for (var i = 1; i < _providerList.Items.Count; i++)
            {
                if (((ProviderListItem)_providerList.Items[i]).Id.Equals(target, StringComparison.OrdinalIgnoreCase)) { index = i; break; }
            }
            _providerList.SelectedIndex = index;
        }
        finally
        {
            _loading = false;
        }
        LoadSelected();
        RefreshBackups();
    }

    private void LoadSelected()
    {
        if (_loading || _providerList.SelectedItem is not ProviderListItem item) return;
        _editingNew = item.IsNew;
        if (item.IsNew)
        {
            _modelPreference = string.Empty;
            _idBox.Text = string.Empty; _nameBox.Text = string.Empty; _baseUrlBox.Text = string.Empty; _envKeyBox.Text = string.Empty; _instructionsBox.Text = string.Empty; _modelBox.SelectedIndex = -1; _modelBox.Text = string.Empty; _typeBox.SelectedIndex = 1;
        }
        else if (item.Profile is not null)
        {
            var def = item.Profile.Definition;
            _modelPreference = item.Profile.PrimaryModel.Trim();
            _idBox.Text = def.Id; _nameBox.Text = def.DisplayName; _baseUrlBox.Text = def.BaseUrl; _envKeyBox.Text = def.EnvironmentKey ?? string.Empty; _instructionsBox.Text = def.EnvironmentInstructions ?? string.Empty; _modelBox.SelectedIndex = -1; _modelBox.Text = _modelPreference;
            _typeBox.SelectedIndex = def.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
        }
        UpdateFieldState();
        _ = TypeChangedAsync();
        UpdateCredentialStatus();
    }

    private void BeginNew()
    {
        _providerList.SelectedIndex = 0;
        LoadSelected();
    }

    private void DuplicateCurrent()
    {
        if (_providerList.SelectedItem is not ProviderListItem item || item.Profile is null) return;
        var profile = item.Profile;
        _editingNew = true;
        _idBox.Text = profile.Id + "_copy";
        _nameBox.Text = profile.DisplayName + " (副本)";
        _baseUrlBox.Text = profile.Definition.BaseUrl;
        _envKeyBox.Text = profile.Definition.EnvironmentKey ?? string.Empty;
        _instructionsBox.Text = profile.Definition.EnvironmentInstructions ?? string.Empty;
        _typeBox.SelectedIndex = profile.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
        _modelPreference = profile.PrimaryModel.Trim();
        _modelBox.SelectedIndex = -1;
        _modelBox.Text = _modelPreference;
        UpdateFieldState();
        SetMessage("正在编辑副本，点击“保存 Provider”后才会写入配置。", true);
    }

    private ProviderDefinition? ReadDefinition()
    {
        var isGo = _typeBox.SelectedIndex == 0;
        var id = isGo ? "opencode_go" : _idBox.Text.Trim();
        var name = _nameBox.Text.Trim();
        var baseUrl = _baseUrlBox.Text.Trim();
        if (isGo)
        {
            if (string.IsNullOrWhiteSpace(name)) name = "OpenCode Go";
            if (string.IsNullOrWhiteSpace(baseUrl)) baseUrl = "https://opencode.ai/zen/go/v1";
        }
        return new ProviderDefinition
        {
            Id = id,
            DisplayName = name,
            ProviderType = isGo ? "opencode_go" : "responses",
            BaseUrl = baseUrl,
            WireApi = "responses",
            EnvironmentKey = string.IsNullOrWhiteSpace(_envKeyBox.Text) ? null : _envKeyBox.Text.Trim(),
            EnvironmentInstructions = string.IsNullOrWhiteSpace(_instructionsBox.Text) ? null : _instructionsBox.Text.Trim()
        };
    }

    private void SaveCurrent()
    {
        var definition = ReadDefinition();
        if (definition is null) return;
        var result = _providers.SaveProvider(definition, GetSelectedModel());
        SetMessage(result.Success ? $"{result.Message} {result.Detail}" : $"{result.Message} {result.Detail}", result.Success);
        if (result.Success) RefreshList(definition.Id);
    }

    private async void ActivateCurrentAsync()
    {
        try
        {
            var definition = ReadDefinition();
            if (definition is null) return;
            // Activation is also a save action: edits made in the form must not be
            // lost when the user clicks “激活” directly instead of “保存修改”.
            if (!definition.Id.Equals("openai", StringComparison.OrdinalIgnoreCase))
            {
                var save = _providers.SaveProvider(definition, GetSelectedModel());
                if (!save.Success) { SetMessage(save.Message, false); return; }
            }
            var model = definition.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase) ? GetSelectedModel() : null;
            var result = _providers.Activate(definition.Id, model);
            SetMessage(result.Message + " " + result.Detail, result.Success);
            if (result.Success) RefreshList(definition.Id);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Provider activation failed.", ex);
            SetMessage("激活 Provider 失败。", false);
        }
    }

    private void DeleteCurrent()
    {
        if (_providerList.SelectedItem is not ProviderListItem item || item.IsNew || item.Profile is null || item.Profile.Definition.BuiltIn) return;
        if (MessageBox.Show(this, $"确定删除 Provider“{item.Id}”吗？删除前会自动创建备份。", "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        var result = _providers.RemoveProvider(item.Id);
        SetMessage(result.Message + " " + result.Detail, result.Success);
        if (result.Success) RefreshList();
    }

    private async Task TypeChangedAsync()
    {
        if (_loading) return;
        var isGo = _typeBox.SelectedIndex == 0;
        var requestVersion = ++_modelLoadVersion;
        _modelLoading = isGo;
        UpdateFieldState();
        try
        {
            if (isGo)
            {
                if (string.IsNullOrWhiteSpace(_idBox.Text)) _idBox.Text = "opencode_go";
                if (string.IsNullOrWhiteSpace(_nameBox.Text)) _nameBox.Text = "OpenCode Go";
                if (string.IsNullOrWhiteSpace(_baseUrlBox.Text)) _baseUrlBox.Text = "https://opencode.ai/zen/go/v1";
                if (string.IsNullOrWhiteSpace(_envKeyBox.Text)) _envKeyBox.Text = "OPENCODE_GO_API_KEY";
                if (string.IsNullOrWhiteSpace(_instructionsBox.Text)) _instructionsBox.Text = "OpenCode Go API Key；建议写入用户环境变量。";
                _modelBox.Enabled = true;
                var models = await _usage.GetModelsAsync(_envKeyBox.Text.Trim());
                if (requestVersion != _modelLoadVersion) return;
                var selected = GetSelectedModel();
                _modelBox.Items.Clear();
                foreach (var model in models) _modelBox.Items.Add(model);
                if (string.IsNullOrWhiteSpace(selected) || !_modelBox.Items.Contains(selected)) selected = models.FirstOrDefault() ?? "gpt-5.6-luna";
                if (!_modelBox.Items.Contains(selected)) _modelBox.Items.Add(selected);
                _modelBox.SelectedItem = selected;
                _modelPreference = selected;
            }
            else
            {
                _modelBox.Enabled = false;
                _modelBox.Text = string.Empty;
            }
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Provider model loading failed.", ex);
            if (requestVersion == _modelLoadVersion && isGo)
            {
                var selected = GetSelectedModel();
                _modelBox.Items.Clear();
                if (!string.IsNullOrWhiteSpace(selected))
                {
                    _modelBox.Items.Add(selected);
                    _modelBox.SelectedItem = selected;
                }
            }
        }
        finally
        {
            if (requestVersion == _modelLoadVersion)
            {
                _modelLoading = false;
                UpdateFieldState();
            }
        }
    }

    private void UpdateFieldState()
    {
        var selected = _providerList.SelectedItem as ProviderListItem;
        var builtIn = !_editingNew && selected?.Profile?.Definition.BuiltIn == true;
        _idBox.ReadOnly = builtIn || (!_editingNew && selected is not null);
        _nameBox.ReadOnly = builtIn;
        _baseUrlBox.ReadOnly = builtIn;
        _envKeyBox.ReadOnly = builtIn;
        _instructionsBox.ReadOnly = builtIn;
        _typeBox.Enabled = !builtIn;
        _saveButton.Enabled = !builtIn && !_modelLoading;
        _deleteButton.Enabled = !builtIn && selected is not null && !selected.IsNew;
        _activateButton.Enabled = selected is not null && !_modelLoading;
    }

    private void UpdateCredentialStatus()
    {
        if (string.IsNullOrWhiteSpace(_envKeyBox.Text)) { _credentialStatus.Text = "未配置凭据环境变量"; return; }
        var status = _providers.GetCredentialStatus(_envKeyBox.Text.Trim());
        _credentialStatus.Text = $"环境变量：{(status.EnvironmentAvailable ? "可用" : "缺失")}   |   系统凭据：{(status.WindowsCredentialAvailable ? "已保存" : "未保存")}";
        _credentialStatus.ForeColor = status.EnvironmentAvailable ? UiTheme.Accent : UiTheme.Muted;
    }

    private string GetSelectedModel()
    {
        return (_modelBox.SelectedItem?.ToString() ?? _modelPreference ?? _modelBox.Text).Trim();
    }

    private void SaveCredential()
    {
        var result = _providers.SaveCredential(_envKeyBox.Text.Trim(), _secretBox.Text);
        _secretBox.Clear(); SetMessage(result.Message, result.Success); UpdateCredentialStatus();
    }

    private void ImportCredential()
    {
        var key = _envKeyBox.Text.Trim();
        var value = ConfigService.GetEnvironmentValue(key);
        var result = string.IsNullOrWhiteSpace(value) ? OperationResult.Fail($"环境变量“{key}”当前不可用。") : _providers.SaveCredential(key, value);
        SetMessage(result.Message, result.Success); UpdateCredentialStatus();
    }

    private void WriteEnvironment()
    {
        var result = _providers.WriteEnvironment(_envKeyBox.Text.Trim(), _secretBox.Text);
        _secretBox.Clear(); SetMessage(result.Message, result.Success); UpdateCredentialStatus();
    }

    private void ClearCredential()
    {
        var result = _providers.ClearCredential(_envKeyBox.Text.Trim()); SetMessage(result.Message, result.Success); UpdateCredentialStatus();
    }

    private void ClearEnvironment()
    {
        var result = _providers.ClearEnvironment(_envKeyBox.Text.Trim()); SetMessage(result.Message, result.Success); UpdateCredentialStatus();
    }

    private void RefreshBackups()
    {
        _backupBox.Items.Clear();
        foreach (var backup in _providers.Backups()) _backupBox.Items.Add(backup);
        if (_backupBox.Items.Count > 0) _backupBox.SelectedIndex = 0;
    }

    private void RestoreBackup()
    {
        if (_backupBox.SelectedItem is not string path) return;
        if (MessageBox.Show(this, "恢复前会备份当前配置，确定继续吗？", "恢复配置", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        var result = _providers.Restore(path); SetMessage(result.Message + " " + result.Detail, result.Success); if (result.Success) RefreshList();
    }

    private void SetMessage(string text, bool success)
    {
        _message.Text = text;
        _message.ForeColor = success ? UiTheme.Accent : UiTheme.Danger;
        if (!success) MessageBox.Show(this, text, "Provider 管理", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
