using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record DeleteNotebookInput
{
    /// <summary>
    /// The ID of the notebook to delete.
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
