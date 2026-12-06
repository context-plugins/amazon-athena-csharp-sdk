using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDataCatalog>))]
public sealed class XAmzTargetGetDataCatalog : OpenStringEnum<XAmzTargetGetDataCatalog>
{
    private XAmzTargetGetDataCatalog(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDataCatalog AmazonAthenaGetDataCatalog = new("AmazonAthena.GetDataCatalog");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetDataCatalog, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetDataCatalog => onAmazonAthenaGetDataCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetDataCatalog, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetDataCatalog) onAmazonAthenaGetDataCatalog();
        else otherwise(Value);
    }
}
