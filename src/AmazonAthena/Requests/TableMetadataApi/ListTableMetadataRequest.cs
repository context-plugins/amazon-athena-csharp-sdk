using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.TableMetadataApi;

/// <summary>
/// The inputs of the ListTableMetadata operation.
/// </summary>
public sealed record ListTableMetadataRequest
{
    public required XAmzTargetListTableMetadata XAmzTarget { get; init; }
}
