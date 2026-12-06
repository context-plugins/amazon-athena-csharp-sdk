using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record BatchGetPreparedStatementInput
{
    /// <summary>
    /// A list of prepared statement names to return.
    /// </summary>
    [JsonPropertyName("PreparedStatementNames")]
    public required IReadOnlyList<string> PreparedStatementNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workgroup to which the prepared statements belong.
    /// </summary>
    [JsonPropertyName("WorkGroup")]
    public required string WorkGroup
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetPreparedStatementInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PreparedStatementNames.ValueEquals(other.PreparedStatementNames)
            && WorkGroup.ValueEquals(other.WorkGroup)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PreparedStatementNames);
        hash.AddValue(WorkGroup);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
