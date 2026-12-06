using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetNotebookMetadataInput
{
    /// <summary>
    /// The ID of the notebook whose metadata is to be retrieved.
    /// </summary>
    [JsonPropertyName("NotebookId")]
    public required string NotebookId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
