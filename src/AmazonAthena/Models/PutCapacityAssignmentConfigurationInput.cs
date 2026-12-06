using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Extensions;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record PutCapacityAssignmentConfigurationInput
{
    /// <summary>
    /// The name of the capacity reservation to put a capacity assignment configuration for.
    /// </summary>
    [JsonPropertyName("CapacityReservationName")]
    public required string CapacityReservationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of assignments for the capacity assignment configuration.
    /// </summary>
    [JsonPropertyName("CapacityAssignments")]
    public required IReadOnlyList<CapacityAssignment> CapacityAssignments
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutCapacityAssignmentConfigurationInput? other)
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
