using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.DataCatalogs;

/// <summary>
/// The inputs of the CreateDataCatalog operation.
/// </summary>
public sealed record CreateDataCatalogRequest
{
    public required XAmzTargetAmazonAthenaDataCatalogsApi XAmzTarget { get; init; }
}
