using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record QueryRuntimeStatisticsRows
{
    /// <summary>
    /// The number of rows read to execute the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputRows")]
    public int? InputRows { get; init; }

    /// <summary>
    /// The number of bytes read to execute the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InputBytes")]
    public int? InputBytes { get; init; }

    /// <summary>
    /// The number of bytes returned by the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputBytes")]
    public int? OutputBytes { get; init; }

    /// <summary>
    /// The number of rows returned by the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputRows")]
    public int? OutputRows { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
