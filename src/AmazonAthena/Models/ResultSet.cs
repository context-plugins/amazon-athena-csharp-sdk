using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record ResultSet
{
    /// <summary>
    /// The rows in the table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rows")]
    public IReadOnlyList<Row>? Rows { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultSetMetadata")]
    public ResultSetMetadata? ResultSetMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResultSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rows.ValueEquals(other.Rows)
            && ResultSetMetadata.ValueEquals(other.ResultSetMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rows);
        hash.AddValue(ResultSetMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
