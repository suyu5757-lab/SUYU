namespace CodexProviderSwitcher;

public sealed class ProviderService
{
    private readonly ConfigService _config;
    private readonly CredentialService _credentials;
    private readonly DiagnosticService _diagnostics;

    public ProviderService(ConfigService config, CredentialService credentials, DiagnosticService diagnostics)
    {
        _config = config;
        _credentials = credentials;
        _diagnostics = diagnostics;
    }

    public CodexConfigSnapshot Load() => _config.Load();

    public IReadOnlyList<ProviderProfile> GetProfiles()
    {
        var map = _config.LoadModelMap();
        return _config.Load().Providers.Select(def => new ProviderProfile
        {
            Definition = def,
            PrimaryModel = map.TryGetValue(def.Id, out var model) ? model : string.Empty
        }).ToArray();
    }

    public CredentialStatus GetCredentialStatus(string? environmentKey) => _credentials.GetStatus(environmentKey);

    public OperationResult SaveProvider(ProviderDefinition provider, string primaryModel)
    {
        var result = _config.SaveProvider(provider);
        if (!result.Success) return result;

        var map = new Dictionary<string, string>(_config.LoadModelMap(), StringComparer.OrdinalIgnoreCase);
        if (provider.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(primaryModel)) map[provider.Id] = primaryModel.Trim();
        else map.Remove(provider.Id);
        _config.SaveModelMap(map);
        return result;
    }

    public OperationResult RemoveProvider(string providerId)
    {
        var result = _config.RemoveProvider(providerId);
        if (result.Success)
        {
            var map = new Dictionary<string, string>(_config.LoadModelMap(), StringComparer.OrdinalIgnoreCase);
            map.Remove(providerId);
            _config.SaveModelMap(map);
        }
        return result;
    }

    public OperationResult Activate(string providerId, string? model, string reasoning = "max") => _config.SwitchProvider(providerId, model, reasoning);

    public IReadOnlyList<string> Backups() => _config.GetBackupFiles();

    public OperationResult Restore(string path) => _config.RestoreBackup(path);

    public OperationResult SaveCredential(string envKey, string secret) => _credentials.SaveWindowsCredential(envKey, secret);

    public OperationResult ClearCredential(string envKey) => _credentials.RemoveWindowsCredential(envKey);

    public OperationResult WriteEnvironment(string envKey, string secret) => _credentials.WriteUserEnvironment(envKey, secret);

    public OperationResult ClearEnvironment(string envKey) => _credentials.RemoveUserEnvironment(envKey);

    public string ConfigPath => _config.ConfigPath;
}
