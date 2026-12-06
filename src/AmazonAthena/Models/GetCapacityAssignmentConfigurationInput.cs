using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record GetCapacityAssignmentConfigurationInput
{
    /// <summary>
    /// The name of the capacity reservation to retrieve the capacity assignment configuration for.
    /// </summary>
    [JsonPropertyName("CapacityReservationName")]
    public required string CapacityReservationName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
