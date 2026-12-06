using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record StopQueryExecutionInput
{
    /// <summary>
    /// The unique ID of the query execution to stop.
    /// </summary>
    [JsonPropertyName("QueryExecutionId")]
    public required string QueryExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
