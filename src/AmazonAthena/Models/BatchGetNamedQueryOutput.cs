using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record BatchGetNamedQueryOutput
{
    /// <summary>
    /// Information about the named query IDs submitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NamedQueries")]
    public IReadOnlyList<NamedQuery>? NamedQueries { get; init; }

    /// <summary>
    /// Information about provided query IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedNamedQueryIds")]
    public IReadOnlyList<UnprocessedNamedQueryId>? UnprocessedNamedQueryIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchGetNamedQueryOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NamedQueries.ValueEquals(other.NamedQueries)
            && UnprocessedNamedQueryIds.ValueEquals(other.UnprocessedNamedQueryIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NamedQueries);
        hash.AddValue(UnprocessedNamedQueryIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
