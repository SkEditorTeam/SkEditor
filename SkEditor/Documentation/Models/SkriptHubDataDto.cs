using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SkEditor.Documentation.Models;

public record SkriptHubDataDto
{
    [JsonPropertyName("title")]
    public required string Title { get; init; }
    
    [JsonPropertyName("syntax_type")]
    public required string Type { get; init; }
    
    [JsonPropertyName("description")]
    public required string Description { get; init; }
    
    [JsonPropertyName("addon")]
    public required SkriptHubAddonDto Addon { get; init; }
    
    [JsonPropertyName("compatible_addon_version")]
    public required string Since { get; init; }
    
    [JsonPropertyName("syntax_pattern")]
    public required string Syntax { get; init; }
}

public record SkriptHubAddonDto
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

[JsonSerializable(typeof(SkriptHubDataDto))]
[JsonSerializable(typeof(List<SkriptHubDataDto>))]
public partial class SkriptHubResponseContext : JsonSerializerContext;