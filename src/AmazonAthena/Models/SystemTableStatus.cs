using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record SystemTableStatus
{
    /// <summary>
    /// The name of the system table, such as QUERY_EXECUTIONS.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("TableName")]
    public string TableName { get; private init; } = "QUERY_EXECUTIONS";

    /// <summary>
    /// Indicates whether the system table is enabled for the account.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
