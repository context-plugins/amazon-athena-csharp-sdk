using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record CapacityAssignment
{
    /// <summary>
    /// The list of workgroup names for the capacity assignment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkGroupNames")]
    public IReadOnlyList<string>? WorkGroupNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityAssignment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkGroupNames.ValueEquals(other.WorkGroupNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkGroupNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
