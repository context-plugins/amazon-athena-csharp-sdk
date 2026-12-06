using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record ResultReuseByAgeConfiguration
{
    /// <summary>
    /// True if previous query results can be reused when the query is run; otherwise, false. The default is false.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// Specifies, in minutes, the maximum age of a previous query result that Athena should consider for reuse. The default is 60.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAgeInMinutes")]
    public int? MaxAgeInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
