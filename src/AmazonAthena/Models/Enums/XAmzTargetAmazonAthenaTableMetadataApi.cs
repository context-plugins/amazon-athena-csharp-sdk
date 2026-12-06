using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaTableMetadataApi>))]
public sealed class XAmzTargetAmazonAthenaTableMetadataApi : OpenStringEnum<XAmzTargetAmazonAthenaTableMetadataApi>
{
    private XAmzTargetAmazonAthenaTableMetadataApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaTableMetadataApi AmazonAthenaGetTableMetadata = new(
        "AmazonAthena.GetTableMetadata");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetTableMetadata, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetTableMetadata => onAmazonAthenaGetTableMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetTableMetadata, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetTableMetadata) onAmazonAthenaGetTableMetadata();
        else otherwise(Value);
    }
}
