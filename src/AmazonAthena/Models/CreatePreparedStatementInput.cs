using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record CreatePreparedStatementInput
{
    /// <summary>
    /// The name of the prepared statement.
    /// </summary>
    [JsonPropertyName("StatementName")]
    public required string StatementName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workgroup to which the prepared statement belongs.
    /// </summary>
    [JsonPropertyName("WorkGroup")]
    public required string WorkGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The query string for the prepared statement.
    /// </summary>
    [JsonPropertyName("QueryStatement")]
    public required string QueryStatement
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the prepared statement.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
