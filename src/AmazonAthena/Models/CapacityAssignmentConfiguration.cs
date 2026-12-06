using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record CapacityAssignmentConfiguration
{
    /// <summary>
    /// The name of the reservation that the capacity assignment configuration is for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationName")]
    public string? CapacityReservationName { get; init; }

    /// <summary>
    /// The list of assignments that make up the capacity assignment configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityAssignments")]
    public IReadOnlyList<CapacityAssignment>? CapacityAssignments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityAssignmentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationName.ValueEquals(other.CapacityReservationName)
            && CapacityAssignments.ValueEquals(other.CapacityAssignments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationName);
        hash.AddValue(CapacityAssignments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
