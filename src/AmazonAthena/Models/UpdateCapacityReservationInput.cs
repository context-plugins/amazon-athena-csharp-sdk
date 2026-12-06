using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;

namespace AmazonAthena.Models;

public record UpdateCapacityReservationInput
{
    /// <summary>
    /// The new number of requested data processing units.
    /// </summary>
    [JsonPropertyName("TargetDpus")]
    public required int TargetDpus { get; init; }

    /// <summary>
    /// The name of the capacity reservation.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
