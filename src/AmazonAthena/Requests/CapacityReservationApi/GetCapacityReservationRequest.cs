using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the GetCapacityReservation operation.
/// </summary>
public sealed record GetCapacityReservationRequest
{
    public required XAmzTargetGetCapacityReservation XAmzTarget { get; init; }
}
