using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record SystemTableStatus
{
    /// <summary>
    /// The name of the system table, such as QUERY_EXECUTIONS.
    /// </summary>
    [JsonPropertyName("TableName")]
    public string TableName { get; } = "QUERY_EXECUTIONS";

    /// <summary>
    /// Indicates whether the system table is enabled for the account.
    /// </summary>
    [JsonPropertyName("Enabled")]
    public required bool Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
