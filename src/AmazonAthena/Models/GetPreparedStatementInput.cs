using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetPreparedStatementInput
{
    /// <summary>
    /// The name of the prepared statement to retrieve.
    /// </summary>
    [JsonPropertyName("StatementName")]
    public required string StatementName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The workgroup to which the statement to be retrieved belongs.
    /// </summary>
    [JsonPropertyName("WorkGroup")]
    public required string WorkGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
