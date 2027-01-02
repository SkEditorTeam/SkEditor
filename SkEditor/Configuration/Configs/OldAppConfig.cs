using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SkEditor.Configuration.Configs;

/// <summary>
///     Represents the old application configuration structure for migration purposes.
/// </summary>
public class OldAppConfig
{
    public bool CheckForChanges { get; set; }
    public bool CheckForUpdates { get; set; }
    public string? CodeSkriptPlApiKey { get; set; }
    public string? CurrentTheme { get; set; }
    public double CustomUiScale { get; set; } = 1;
    public bool EnableAutoCompletionExperiment { get; set; }
    public bool EnableBetterPairing { get; set; }
    public bool EnableCodeParser { get; set; }
    public bool EnableFolding { get; set; }
    public bool EnableHexPreview { get; set; }
    public bool EnableProjectsExperiment { get; set; }
    public bool EnableRealtimeCodeParser { get; set; }
    public bool EnableSessionRestoring { get; set; }
    public string? Font { get; set; }
    public bool HighlightCurrentLine { get; set; }
    public bool IsAutoIndentEnabled { get; set; }
    public bool IsAutoPairingEnabled { get; set; }
    public bool IsAutoSaveEnabled { get; set; }
    public bool IsDevModeEnabled { get; set; }
    public bool IsDiscordRpcEnabled { get; set; }
    public bool IsPasteIndentationEnabled { get; set; }
    public bool IsProjectSingleClickEnabled { get; set; }
    public bool IsSidebarAnimationEnabled { get; set; }
    public bool IsWrappingEnabled { get; set; }
    public bool IsZoomSyncEnabled { get; set; }
    public string? Language { get; set; }
    public string? LastUsedPublishService { get; set; }
    public string? PastebinApiKey { get; set; }
    public Dictionary<string, int>? SidebarPanelSizes { get; set; }
    public string? SkriptMcApiKey { get; set; }

    public string? SkUnityApiKey { get; set; }

    public int TabSize { get; set; }
    public bool UseSkriptGui { get; set; }
    public bool UseSpacesInsteadOfTabs { get; set; }
    public string? Version { get; set; }
}

[JsonSerializable(typeof(OldAppConfig))]
[JsonSourceGenerationOptions(WriteIndented = true)]
public partial class OldAppJsonContext : JsonSerializerContext;