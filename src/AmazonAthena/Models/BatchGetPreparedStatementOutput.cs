using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record BatchGetPreparedStatementOutput
{
    /// <summary>
    /// The list of prepared statements returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreparedStatements")]
    public IReadOnlyList<PreparedStatement>? PreparedStatements { get; init; }

    /// <summary>
    /// A list of one or more prepared statements that were requested but could not be returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedPreparedStatementNames")]
    public IReadOnlyList<UnprocessedPreparedStatementName>? UnprocessedPreparedStatementNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetPreparedStatementOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PreparedStatements.ValueEquals(other.PreparedStatements)
            && UnprocessedPreparedStatementNames.ValueEquals(other.UnprocessedPreparedStatementNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PreparedStatements);
        hash.AddValue(UnprocessedPreparedStatementNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
