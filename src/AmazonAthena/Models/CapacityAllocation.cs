using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;
using AmazonAthena.Models.Enums;

namespace AmazonAthena.Models;

public record CapacityAllocation
{
    /// <summary>
    /// The status of the capacity allocation.
    /// </summary>
    [JsonPropertyName("Status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status message of the capacity allocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The time when the capacity allocation was requested.
    /// </summary>
    [JsonPropertyName("RequestTime")]
    public required DateTimeOffset RequestTime { get; init; }

    /// <summary>
    /// The time when the capacity allocation request was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestCompletionTime")]
    public DateTimeOffset? RequestCompletionTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
