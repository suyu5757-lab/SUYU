using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CodexProviderSwitcher;

public sealed class ConfigService
{
    private static readonly Regex ProviderIdRegex = new("^[A-Za-z0-9_-]{1,64}$", RegexOptions.Compiled);
    private readonly DiagnosticService _diagnostics;

    public string ConfigPath { get; }
    public string DataDirectory => _diagnostics.DataDirectory;

    public ConfigService(DiagnosticService diagnostics)
    {
        _diagnostics = diagnostics;
        ConfigPath = ResolveConfigPath();
    }

    public CodexConfigSnapshot Load()
    {
        var raw = File.Exists(ConfigPath) ? File.ReadAllText(ConfigPath) : string.Empty;
        var providers = ParseProviders(raw);
        return new CodexConfigSnapshot
        {
            Path = ConfigPath,
            RawText = raw,
            ActiveProvider = GetTopLevelValue(raw, "model_provider") ?? "openai",
            ActiveModel = GetTopLevelValue(raw, "model") ?? "gpt-5.6-sol",
            ReasoningEffort = GetTopLevelValue(raw, "model_reasoning_effort") ?? "max",
            Providers = providers
        };
    }

    public IReadOnlyDictionary<string, string> LoadModelMap()
    {
        var path = Path.Combine(DataDirectory, "provider-models.json");
        if (!File.Exists(path)) return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            var map = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
            return map ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception ex)
        {
            _diagnostics.Warning($"Unable to read provider model preferences: {ex.Message}");
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }

    public void SaveModelMap(IReadOnlyDictionary<string, string> values)
    {
        Directory.CreateDirectory(DataDirectory);
        var path = Path.Combine(DataDirectory, "provider-models.json");
        var json = JsonSerializer.Serialize(values, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json, new UTF8Encoding(false));
    }

    public OperationResult EnsureDefaultConfig()
    {
        if (File.Exists(ConfigPath)) return OperationResult.Ok("Codex 配置已存在。");
        var directory = Path.GetDirectoryName(ConfigPath)!;
        Directory.CreateDirectory(directory);
        var content = "model = \"gpt-5.6-sol\"\nmodel_provider = \"openai\"\nmodel_reasoning_effort = \"max\"\n";
        return WriteWithBackup(content, createBackup: false, "已创建新的 Codex 配置。");
    }

    public OperationResult SaveProvider(ProviderDefinition provider)
    {
        var validation = ValidateProvider(provider);
        if (!validation.Success) return validation;
        if (provider.BuiltIn || provider.Id.Equals("openai", StringComparison.OrdinalIgnoreCase))
        {
            return OperationResult.Fail("内置 openai Provider 不允许在此处修改。");
        }

        var current = Load();
        var updated = SetProviderBlock(current.RawText, provider);
        return WriteWithBackup(updated, true, $"已保存 Provider“{provider.DisplayName}”。");
    }

    public OperationResult RemoveProvider(string providerId)
    {
        if (!ProviderIdRegex.IsMatch(providerId) || providerId.Equals("openai", StringComparison.OrdinalIgnoreCase))
        {
            return OperationResult.Fail("内置 openai Provider 不能删除。");
        }

        var current = Load();
        if (current.ActiveProvider.Equals(providerId, StringComparison.OrdinalIgnoreCase))
        {
            return OperationResult.Fail("当前正在使用的 Provider 不能删除，请先切换到其他 Provider。");
        }

        var match = GetProviderBlock(current.RawText, providerId);
        if (!match.Success) return OperationResult.Fail("找不到要删除的 Provider。");
        var updated = current.RawText.Remove(match.Index, match.Length);
        return WriteWithBackup(updated, true, $"已删除 Provider“{providerId}”。");
    }

    public OperationResult SwitchProvider(string providerId, string? requestedModel, string reasoning)
    {
        var current = Load();
        var provider = current.Providers.FirstOrDefault(p => p.Id.Equals(providerId, StringComparison.OrdinalIgnoreCase));
        if (provider is null) return OperationResult.Fail($"找不到 Provider“{providerId}”。");
        if (!provider.BuiltIn && provider.WireApi != "responses")
        {
            return OperationResult.Fail("当前 Codex 版本只支持 Responses API。");
        }

        if (!provider.BuiltIn && !string.IsNullOrWhiteSpace(provider.EnvironmentKey) &&
            string.IsNullOrWhiteSpace(GetEnvironmentValue(provider.EnvironmentKey)))
        {
            return OperationResult.Fail($"环境变量“{provider.EnvironmentKey}”尚未设置。");
        }

        var model = ResolveTargetModel(current, provider, requestedModel);
        var updated = SetTopLevelValue(current.RawText, "model", model);
        updated = SetTopLevelValue(updated, "model_provider", provider.Id);
        updated = SetTopLevelValue(updated, "model_reasoning_effort", reasoning);

        var result = WriteWithBackup(updated, true, $"已切换到“{provider.DisplayName}”。");
        if (result.Success && provider.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase))
        {
            var map = new Dictionary<string, string>(LoadModelMap(), StringComparer.OrdinalIgnoreCase)
            {
                [provider.Id] = model
            };
            SaveModelMap(map);
        }
        return result;
    }

    public IReadOnlyList<string> GetBackupFiles()
    {
        var directory = Path.GetDirectoryName(ConfigPath);
        var files = new List<string>();
        if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
        {
            files.AddRange(Directory.GetFiles(directory, Path.GetFileName(ConfigPath) + ".app-backup-*.bak"));
        }
        if (Directory.Exists(DataDirectory))
        {
            files.AddRange(Directory.GetFiles(DataDirectory, "CodexProviderSwitcher.db.backup-*"));
        }
        return files.OrderByDescending(File.GetLastWriteTimeUtc).ToArray();
    }

    public OperationResult RestoreBackup(string backupPath)
    {
        if (!File.Exists(backupPath)) return OperationResult.Fail("备份文件不存在。");
        try
        {
            if (Path.GetFileName(backupPath).StartsWith("CodexProviderSwitcher.db.backup-", StringComparison.OrdinalIgnoreCase))
            {
                var target = Path.Combine(DataDirectory, "CodexProviderSwitcher.db");
                if (File.Exists(target))
                {
                    var currentBackup = Path.Combine(DataDirectory, "CodexProviderSwitcher.db.backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
                    File.Copy(target, currentBackup);
                }
                File.Copy(backupPath, target, true);
                _diagnostics.Info("Usage database backup restored.");
                return OperationResult.Ok("已恢复用量数据库备份。", target);
            }
            var content = File.ReadAllText(backupPath);
            return WriteWithBackup(content, true, "已恢复配置备份。");
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Unable to restore a configuration backup.", ex);
            return OperationResult.Fail("恢复配置失败。", ex.Message);
        }
    }

    public static string? GetEnvironmentValue(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        foreach (var target in new[] { EnvironmentVariableTarget.Process, EnvironmentVariableTarget.User, EnvironmentVariableTarget.Machine })
        {
            var value = Environment.GetEnvironmentVariable(name, target);
            if (!string.IsNullOrWhiteSpace(value)) return value;
        }
        return null;
    }

    private OperationResult ValidateProvider(ProviderDefinition provider)
    {
        if (!ProviderIdRegex.IsMatch(provider.Id)) return OperationResult.Fail("Provider ID 只能包含字母、数字、下划线和短横线。");
        if (string.IsNullOrWhiteSpace(provider.DisplayName)) return OperationResult.Fail("显示名称不能为空。");
        if (!Uri.TryCreate(provider.BaseUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
        {
            return OperationResult.Fail("Base URL 必须是 http:// 或 https:// 绝对地址。");
        }
        if (!provider.WireApi.Equals("responses", StringComparison.OrdinalIgnoreCase))
        {
            return OperationResult.Fail("当前 Codex 版本只支持 Responses API。");
        }
        if (!string.IsNullOrWhiteSpace(provider.EnvironmentKey) &&
            !Regex.IsMatch(provider.EnvironmentKey, "^[A-Za-z_][A-Za-z0-9_]*$"))
        {
            return OperationResult.Fail("凭据环境变量名称无效。");
        }
        return OperationResult.Ok("验证通过。");
    }

    private string ResolveTargetModel(CodexConfigSnapshot current, ProviderDefinition provider, string? requestedModel)
    {
        if (provider.Id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase))
        {
            if (!string.IsNullOrWhiteSpace(requestedModel)) return requestedModel.Trim();
            var map = LoadModelMap();
            if (map.TryGetValue(provider.Id, out var saved) && !string.IsNullOrWhiteSpace(saved)) return saved;
            if (current.ActiveProvider.Equals(provider.Id, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(current.ActiveModel)) return current.ActiveModel;
            return "gpt-5.6-luna";
        }

        if (!string.IsNullOrWhiteSpace(current.ActiveModel)) return current.ActiveModel;
        return "gpt-5.6-sol";
    }

    private OperationResult WriteWithBackup(string content, bool createBackup, string successMessage)
    {
        try
        {
            var directory = Path.GetDirectoryName(ConfigPath)!;
            Directory.CreateDirectory(directory);
            var backup = createBackup && File.Exists(ConfigPath) ? CreateBackupPath() : null;
            if (backup is not null) File.Copy(ConfigPath, backup);

            var tempPath = ConfigPath + ".tmp-" + Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllText(tempPath, content, new UTF8Encoding(false));
                if (File.Exists(ConfigPath))
                {
                    try
                    {
                        File.Replace(tempPath, ConfigPath, null);
                    }
                    catch (IOException)
                    {
                        // Some managed or redirected user folders do not support File.Replace.
                        // The backup already exists, so overwrite the destination from the same-volume temp file.
                        File.Copy(tempPath, ConfigPath, true);
                        File.Delete(tempPath);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        File.Copy(tempPath, ConfigPath, true);
                        File.Delete(tempPath);
                    }
                }
                else File.Move(tempPath, ConfigPath);
            }
            finally
            {
                if (File.Exists(tempPath)) File.Delete(tempPath);
            }

            _diagnostics.Info(successMessage);
            return OperationResult.Ok(successMessage, backup is null ? string.Empty : $"备份：{backup}");
        }
        catch (Exception ex)
        {
            _diagnostics.Error("Configuration write failed.", ex);
            return OperationResult.Fail("写入 Codex 配置失败。", ex.Message);
        }
    }

    private string CreateBackupPath()
    {
        var basePath = ConfigPath + ".app-backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        var candidate = basePath + ".bak";
        var counter = 1;
        while (File.Exists(candidate)) candidate = $"{basePath}-{counter++}.bak";
        return candidate;
    }

    private static string ResolveConfigPath()
    {
        var codexHome = GetEnvironmentValue("CODEX_HOME");
        if (string.IsNullOrWhiteSpace(codexHome)) codexHome = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".codex");
        return Path.Combine(codexHome, "config.toml");
    }

    private static IReadOnlyList<ProviderDefinition> ParseProviders(string content)
    {
        var providers = new List<ProviderDefinition>
        {
            new()
            {
                Id = "openai",
                DisplayName = "OpenAI / ChatGPT",
                ProviderType = "openai",
                BaseUrl = "https://api.openai.com/v1",
                WireApi = "responses",
                EnvironmentKey = "OPENAI_API_KEY",
                EnvironmentInstructions = "使用 OPENAI_API_KEY 用户环境变量。",
                BuiltIn = true
            }
        };

        const string pattern = "(?ms)^[ \\t]*\\[model_providers\\.(?<id>[A-Za-z0-9_-]+)\\][ \\t]*(?:\\r?\\n|$)(?<body>.*?)(?=^[ \\t]*\\[|\\z)";
        foreach (Match match in Regex.Matches(content, pattern))
        {
            var body = match.Groups["body"].Value;
            var id = match.Groups["id"].Value;
            providers.Add(new ProviderDefinition
            {
                Id = id,
                DisplayName = GetTomlValue(body, "name") ?? id,
                ProviderType = id.Equals("opencode_go", StringComparison.OrdinalIgnoreCase) ? "opencode_go" : "responses",
                BaseUrl = GetTomlValue(body, "base_url") ?? string.Empty,
                WireApi = GetTomlValue(body, "wire_api") ?? "responses",
                EnvironmentKey = GetTomlValue(body, "env_key"),
                EnvironmentInstructions = GetTomlValue(body, "env_key_instructions")
            });
        }
        return providers;
    }

    private static Match GetProviderBlock(string content, string providerId)
    {
        if (!ProviderIdRegex.IsMatch(providerId)) return Match.Empty;
        var pattern = $"(?ms)^[ \\t]*\\[model_providers\\.{Regex.Escape(providerId)}\\][ \\t]*(?:\\r?\\n|$)(?<body>.*?)(?=^[ \\t]*\\[|\\z)";
        return Regex.Match(content, pattern);
    }

    private static string SetProviderBlock(string content, ProviderDefinition provider)
    {
        var lineEnding = content.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var match = GetProviderBlock(content, provider.Id);
        if (match.Success)
        {
            var body = match.Groups["body"].Value;
            body = SetTomlValue(body, "name", provider.DisplayName, lineEnding);
            body = SetTomlValue(body, "base_url", provider.BaseUrl, lineEnding);
            body = SetTomlValue(body, "wire_api", "responses", lineEnding);
            body = string.IsNullOrWhiteSpace(provider.EnvironmentKey)
                ? RemoveTomlValue(RemoveTomlValue(body, "env_key"), "env_key_instructions")
                : SetTomlValue(SetTomlValue(body, "env_key", provider.EnvironmentKey!, lineEnding), "env_key_instructions", provider.EnvironmentInstructions ?? string.Empty, lineEnding);
            var replacement = $"[model_providers.{provider.Id}]{lineEnding}" + body.Trim('\r', '\n') + lineEnding;
            return content[..match.Index] + replacement + content[(match.Index + match.Length)..];
        }

        var block = new List<string>
        {
            $"[model_providers.{provider.Id}]",
            $"name = {QuoteToml(provider.DisplayName)}",
            $"base_url = {QuoteToml(provider.BaseUrl)}",
            "wire_api = \"responses\""
        };
        if (!string.IsNullOrWhiteSpace(provider.EnvironmentKey))
        {
            block.Add($"env_key = {QuoteToml(provider.EnvironmentKey!)}");
            if (!string.IsNullOrWhiteSpace(provider.EnvironmentInstructions)) block.Add($"env_key_instructions = {QuoteToml(provider.EnvironmentInstructions!)}");
        }
        var trimmed = content.TrimEnd('\r', '\n');
        return string.IsNullOrWhiteSpace(trimmed) ? string.Join(lineEnding, block) + lineEnding : trimmed + lineEnding + lineEnding + string.Join(lineEnding, block) + lineEnding;
    }

    private static string? GetTopLevelValue(string content, string key)
    {
        var firstTable = Regex.Match(content, "(?m)^[ \\t]*\\[");
        var header = firstTable.Success ? content[..firstTable.Index] : content;
        return GetTomlValue(header, key);
    }

    private static string SetTopLevelValue(string content, string key, string value)
    {
        var lineEnding = content.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var firstTable = Regex.Match(content, "(?m)^[ \\t]*\\[");
        var header = firstTable.Success ? content[..firstTable.Index] : content;
        var tail = firstTable.Success ? content[firstTable.Index..] : string.Empty;
        var pattern = $"(?m)^[ \\t]*{Regex.Escape(key)}[ \\t]*=[ \\t]*\"(?:\\\\.|[^\"])*\"[ \\t]*$";
        var replacement = $"{key} = {QuoteToml(value)}";
        if (Regex.IsMatch(header, pattern)) header = Regex.Replace(header, pattern, replacement);
        else header = header.TrimEnd('\r', '\n') + lineEnding + replacement + lineEnding;
        return header + tail;
    }

    private static string? GetTomlValue(string content, string key)
    {
        var pattern = $"(?m)^[ \\t]*{Regex.Escape(key)}[ \\t]*=[ \\t]*\"((?:\\\\.|[^\"])*)\"";
        var match = Regex.Match(content, pattern);
        if (!match.Success) return null;
        return match.Groups[1].Value.Replace("\\\"", "\"").Replace("\\\\", "\\");
    }

    private static string SetTomlValue(string content, string key, string value, string lineEnding)
    {
        var pattern = $"(?m)^[ \\t]*{Regex.Escape(key)}[ \\t]*=[ \\t]*\"(?:\\\\.|[^\"])*\"[ \\t]*$";
        var replacement = $"{key} = {QuoteToml(value)}";
        if (Regex.IsMatch(content, pattern)) return Regex.Replace(content, pattern, replacement);
        return content.TrimEnd('\r', '\n') + lineEnding + replacement + lineEnding;
    }

    private static string RemoveTomlValue(string content, string key)
    {
        var pattern = $"(?m)^[ \\t]*{Regex.Escape(key)}[ \\t]*=[ \\t]*\"(?:\\\\.|[^\"])*\"[ \\t]*(?:\\r?\\n|$)";
        return Regex.Replace(content, pattern, string.Empty);
    }

    private static string QuoteToml(string value) => $"\"{value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", string.Empty).Replace("\n", string.Empty)}\"";
}
