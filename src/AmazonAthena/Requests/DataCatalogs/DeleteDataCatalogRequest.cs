using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.DataCatalogs;

/// <summary>
/// The inputs of the DeleteDataCatalog operation.
/// </summary>
public sealed record DeleteDataCatalogRequest
{
    public required XAmzTargetDeleteDataCatalog XAmzTarget { get; init; }
}
