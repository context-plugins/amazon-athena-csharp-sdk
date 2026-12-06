using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDataCatalog>))]
public sealed class XAmzTargetDeleteDataCatalog : OpenStringEnum<XAmzTargetDeleteDataCatalog>
{
    private XAmzTargetDeleteDataCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDataCatalog AmazonAthenaDeleteDataCatalog = new(
        "AmazonAthena.DeleteDataCatalog");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaDeleteDataCatalog, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaDeleteDataCatalog => onAmazonAthenaDeleteDataCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaDeleteDataCatalog, Action<string> otherwise)
    {
        if (this == AmazonAthenaDeleteDataCatalog) onAmazonAthenaDeleteDataCatalog();
        else otherwise(Value);
    }
}
