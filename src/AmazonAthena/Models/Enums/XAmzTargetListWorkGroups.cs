using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWorkGroups>))]
public sealed class XAmzTargetListWorkGroups : OpenStringEnum<XAmzTargetListWorkGroups>
{
    private XAmzTargetListWorkGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWorkGroups AmazonAthenaListWorkGroups = new("AmazonAthena.ListWorkGroups");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaListWorkGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaListWorkGroups => onAmazonAthenaListWorkGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaListWorkGroups, Action<string> otherwise)
    {
        if (this == AmazonAthenaListWorkGroups) onAmazonAthenaListWorkGroups();
        else otherwise(Value);
    }
}
