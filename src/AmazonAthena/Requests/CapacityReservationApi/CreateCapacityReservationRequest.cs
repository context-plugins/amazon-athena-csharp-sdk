using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the CreateCapacityReservation operation.
/// </summary>
public sealed record CreateCapacityReservationRequest
{
    public required XAmzTargetCreateCapacityReservation XAmzTarget { get; init; }
}
