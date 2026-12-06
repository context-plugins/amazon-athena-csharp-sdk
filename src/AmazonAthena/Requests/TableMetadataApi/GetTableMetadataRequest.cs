using AmazonAthena.Models.Enums;

namespace AmazonAthena.Requests.TableMetadataApi;

/// <summary>
/// The inputs of the GetTableMetadata operation.
/// </summary>
public sealed record GetTableMetadataRequest
{
    public required XAmzTargetAmazonAthenaTableMetadataApi XAmzTarget { get; init; }
}
