using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record ResultReuseInformation
{
    /// <summary>
    /// True if a previous query result was reused; false if the result was generated from a new run of the query.
    /// </summary>
    [JsonPropertyName("ReusedPreviousResult")]
    public required bool ReusedPreviousResult { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
