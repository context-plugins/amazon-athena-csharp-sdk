using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the DeleteCapacityReservation operation.
/// </summary>
public sealed record DeleteCapacityReservationRequest
{
    public required XAmzTargetDeleteCapacityReservation XAmzTarget { get; init; }
}
