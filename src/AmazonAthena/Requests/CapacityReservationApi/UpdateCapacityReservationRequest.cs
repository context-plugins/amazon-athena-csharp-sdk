using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the UpdateCapacityReservation operation.
/// </summary>
public sealed record UpdateCapacityReservationRequest
{
    public required XAmzTargetUpdateCapacityReservation XAmzTarget { get; init; }
}
