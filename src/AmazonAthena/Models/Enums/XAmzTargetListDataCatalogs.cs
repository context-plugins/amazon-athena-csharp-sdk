using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDataCatalogs>))]
public sealed class XAmzTargetListDataCatalogs : OpenStringEnum<XAmzTargetListDataCatalogs>
{
    private XAmzTargetListDataCatalogs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDataCatalogs AmazonAthenaListDataCatalogs = new(
        "AmazonAthena.ListDataCatalogs");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListDataCatalogs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListDataCatalogs => onAmazonAthenaListDataCatalogs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListDataCatalogs, Action<string> otherwise)
    {
        if (this == AmazonAthenaListDataCatalogs) onAmazonAthenaListDataCatalogs();
        else otherwise(Value);
    }
}
