using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaDataCatalogsApi>))]
public sealed class XAmzTargetAmazonAthenaDataCatalogsApi : OpenStringEnum<XAmzTargetAmazonAthenaDataCatalogsApi>
{
    private XAmzTargetAmazonAthenaDataCatalogsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaDataCatalogsApi AmazonAthenaCreateDataCatalog = new(
        "AmazonAthena.CreateDataCatalog");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaCreateDataCatalog, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaCreateDataCatalog => onAmazonAthenaCreateDataCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaCreateDataCatalog, Action<string> otherwise)
    {
        if (this == AmazonAthenaCreateDataCatalog) onAmazonAthenaCreateDataCatalog();
        else otherwise(Value);
    }
}
