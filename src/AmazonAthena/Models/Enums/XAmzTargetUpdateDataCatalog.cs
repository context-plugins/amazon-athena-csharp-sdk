using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDataCatalog>))]
public sealed class XAmzTargetUpdateDataCatalog : OpenStringEnum<XAmzTargetUpdateDataCatalog>
{
    private XAmzTargetUpdateDataCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDataCatalog AmazonAthenaUpdateDataCatalog = new(
        "AmazonAthena.UpdateDataCatalog");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdateDataCatalog, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdateDataCatalog => onAmazonAthenaUpdateDataCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdateDataCatalog, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdateDataCatalog) onAmazonAthenaUpdateDataCatalog();
        else otherwise(Value);
    }
}
