using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.DataCatalogs;

/// <summary>
/// The inputs of the ListDataCatalogs operation.
/// </summary>
public sealed record ListDataCatalogsRequest
{
    public required XAmzTargetListDataCatalogs XAmzTarget { get; init; }
}
