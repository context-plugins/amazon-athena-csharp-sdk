using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetNamedQueryInput
{
    /// <summary>
    /// The unique ID of the query. Use ListNamedQueries to get query IDs.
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
