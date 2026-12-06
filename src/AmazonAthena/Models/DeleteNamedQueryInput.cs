using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record DeleteNamedQueryInput
{
    /// <summary>
    /// The unique ID of the query to delete.
    /// </summary>
    [JsonPropertyName("NamedQueryId")]
    public required string NamedQueryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
