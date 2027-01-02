using System;
using System.IO;
using System.IO.Abstractions;
using System.Text.Json;
using System.Threading.Tasks;
using SkEditor.Configuration.Configs;
using SkEditor.Core.Logging;

namespace SkEditor.Configuration;

public class LegacyConfigMigrator(IConfigService config, IFileSystem fileSystem, ILogService logs)
{
    /// <summary>
    ///     Check and migrate old configuration files to the new format asynchronously.
    /// </summary>
    public async Task MigrateConfigsAsync()
    {
        string newPath = config.GetAppDataPath();
        string? oldPath = fileSystem.Directory.GetParent(newPath)?.FullName;

        if (string.IsNullOrEmpty(oldPath))
        {
            return;
        }

        string oldSettings = fileSystem.Path.Combine(oldPath, "settings.json");

        if (!fileSystem.Directory.Exists(oldPath) || fileSystem.Directory.Exists(newPath) ||
            !fileSystem.File.Exists(oldSettings))
        {
            return;
        }
        
        try
        {
            string json = await fileSystem.File.ReadAllTextAsync(oldSettings);

            OldAppConfig? oldAppConfig =
                JsonSerializer.Deserialize<OldAppConfig>(json, OldAppJsonContext.Default.OldAppConfig);

            AppSettings? appSettings = config.GetConfig<AppSettings>();
            StateConfig? stateConfig = config.GetConfig<StateConfig>();
            ExperimentsConfig? experimentsConfig = config.GetConfig<ExperimentsConfig>();
            SecretsConfig? secretsConfig = config.GetConfig<SecretsConfig>();

            if (appSettings == null || stateConfig == null || experimentsConfig == null || secretsConfig == null)
            {
                return;
            }

            if (oldAppConfig != null)
            {
                appSettings.CustomUiScale = oldAppConfig.CustomUiScale;
                appSettings.EditorFontFamily = oldAppConfig.Font is null or "Default"
                    ? null
                    : oldAppConfig.Font;
                appSettings.HighlightCurrentLine = oldAppConfig.HighlightCurrentLine;
                appSettings.IsAutoIndentEnabled = oldAppConfig.IsAutoIndentEnabled;
                appSettings.IsAutoPairingEnabled = oldAppConfig.IsAutoPairingEnabled;
                appSettings.IsAutoSaveEnabled = oldAppConfig.IsAutoSaveEnabled;
                appSettings.IsDevModeEnabled = oldAppConfig.IsDevModeEnabled;
                appSettings.IsDiscordRichPresenceEnabled = oldAppConfig.IsDiscordRpcEnabled;
                appSettings.IsExplorerSingleClickOpenEnabled = oldAppConfig.IsProjectSingleClickEnabled;
                appSettings.IsWordWrapEnabled = oldAppConfig.IsWrappingEnabled;
                appSettings.IsEditorZoomLevelSyncEnabled = oldAppConfig.IsZoomSyncEnabled;
                appSettings.EditorTabSize = oldAppConfig.TabSize;
                appSettings.UseEditorTabsForIndentation = !oldAppConfig.UseSpacesInsteadOfTabs;
                appSettings.ColorPreviewEnabled = oldAppConfig.EnableHexPreview;
                stateConfig.GuiGeneratorSkriptGuiAddonUsed = oldAppConfig.UseSkriptGui;

                if (oldAppConfig.Language != null)
                {
                    appSettings.Language = oldAppConfig.Language;
                }

                if (oldAppConfig.LastUsedPublishService != null)
                {
                    stateConfig.LastUsedPublishService = oldAppConfig.LastUsedPublishService;
                }

                if (oldAppConfig.SkUnityApiKey != null)
                {
                    secretsConfig.SkUnityApiKey = oldAppConfig.SkUnityApiKey;
                }

                if (oldAppConfig.PastebinApiKey != null)
                {
                    secretsConfig.PastebinApiKey = oldAppConfig.PastebinApiKey;
                }

                await config.SaveAllConfigsImmediateAsync();
            }
        }
        catch (Exception e)
        {
            logs.Error(e, "Failed to migrate old configuration to the new format.");
            
            try
            {
                File.Move(oldSettings, oldSettings + ".bak");
            }
            catch (Exception ex)
            {
                logs.Error(ex, "Failed to backup old configuration file.");
            }
        }
    }
}