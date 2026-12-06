using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetQueryExecutionOutput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryExecution")]
    public QueryExecution? QueryExecution { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
