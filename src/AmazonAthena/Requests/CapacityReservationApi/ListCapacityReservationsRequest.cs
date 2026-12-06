using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.CapacityReservationApi;

/// <summary>
/// The inputs of the ListCapacityReservations operation.
/// </summary>
public sealed record ListCapacityReservationsRequest
{
    public required XAmzTargetListCapacityReservations XAmzTarget { get; init; }
}
