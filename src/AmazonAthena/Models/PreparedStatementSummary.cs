using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record PreparedStatementSummary
{
    /// <summary>
    /// The name of the prepared statement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatementName")]
    public string? StatementName { get; init; }

    /// <summary>
    /// The last modified time of the prepared statement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
