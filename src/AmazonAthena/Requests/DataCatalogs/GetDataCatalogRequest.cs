using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.DataCatalogs;

/// <summary>
/// The inputs of the GetDataCatalog operation.
/// </summary>
public sealed record GetDataCatalogRequest
{
    public required XAmzTargetGetDataCatalog XAmzTarget { get; init; }
}
