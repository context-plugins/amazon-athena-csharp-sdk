using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Models;
using AmazonAthena.Models.Enums;

namespace AmazonAthena.Models;

public record CapacityReservation
{
    /// <summary>
    /// The name of the capacity reservation.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the capacity reservation.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusCapacityReservation Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of data processing units requested.
    /// </summary>
    [JsonPropertyName("TargetDpus")]
    public required int TargetDpus { get; init; }

    /// <summary>
    /// The number of data processing units currently allocated.
    /// </summary>
    [JsonPropertyName("AllocatedDpus")]
    public required int AllocatedDpus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastAllocation")]
    public CapacityAllocation? LastAllocation { get; init; }

    /// <summary>
    /// The time of the most recent capacity allocation that succeeded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSuccessfulAllocationTime")]
    public DateTimeOffset? LastSuccessfulAllocationTime { get; init; }

    /// <summary>
    /// The time in UTC epoch millis when the capacity reservation was created.
    /// </summary>
    [JsonPropertyName("CreationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
