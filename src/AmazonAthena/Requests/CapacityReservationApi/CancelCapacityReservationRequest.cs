using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the CancelCapacityReservation operation.
/// </summary>
public sealed record CancelCapacityReservationRequest
{
    public required XAmzTargetAmazonAthenaCapacityReservationApi XAmzTarget { get; init; }
}
