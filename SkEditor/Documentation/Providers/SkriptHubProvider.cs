using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SkEditor.Documentation.Models;

namespace SkEditor.Documentation.Providers;

public class SkriptHubProvider : IDocumentationProvider
{
    public string Name => "Skript Hub";
    public string FileName => "skripthub.json";

    public string GetDownloadUrl()
    {
        return "https://skripthub.net/api/v1/addonsyntaxlist/";
    }

    public async Task<IReadOnlyList<DocumentationEntry>> GetDocumentationEntriesAsync(Stream jsonStream,
        CancellationToken ct)
    {
        List<SkriptHubDataDto>? serializedResponse =
            await JsonSerializer.DeserializeAsync<List<SkriptHubDataDto>>(jsonStream,
                SkriptHubResponseContext.Default.ListSkriptHubDataDto, ct);

        if (serializedResponse is null)
        {
            return [];
        }

        List<DocumentationEntry> entries = serializedResponse.Select(doc => new DocumentationEntry
        {
            Name = WebUtility.HtmlDecode(doc.Title),
            Type = StringToCategory(doc.Type),
            Description = WebUtility.HtmlDecode(doc.Description).Replace("\\n", Environment.NewLine),
            Addon = WebUtility.HtmlDecode(doc.Addon.Name),
            Version = WebUtility.HtmlDecode(doc.Since),
            Patterns = WebUtility.HtmlDecode(doc.Syntax)
        }).ToList();

        return entries;
    }

    private static DocumentationSyntaxType StringToCategory(string type)
    {
        return type.ToLowerInvariant() switch
        {
            "event" => DocumentationSyntaxType.Event,
            "effect" => DocumentationSyntaxType.Effect,
            "expression" => DocumentationSyntaxType.Expression,
            "condition" => DocumentationSyntaxType.Condition,
            "type" => DocumentationSyntaxType.Type,
            "structure" => DocumentationSyntaxType.Structure,
            "section" => DocumentationSyntaxType.Section,
            "function" => DocumentationSyntaxType.Function,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }
}