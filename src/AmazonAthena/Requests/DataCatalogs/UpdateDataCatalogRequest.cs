using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.DataCatalogs;

/// <summary>
/// The inputs of the UpdateDataCatalog operation.
/// </summary>
public sealed record UpdateDataCatalogRequest
{
    public required XAmzTargetUpdateDataCatalog XAmzTarget { get; init; }
}
