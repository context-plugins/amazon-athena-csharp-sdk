using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetWorkGroup>))]
public sealed class XAmzTargetGetWorkGroup : OpenStringEnum<XAmzTargetGetWorkGroup>
{
    private XAmzTargetGetWorkGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetWorkGroup AmazonAthenaGetWorkGroup = new("AmazonAthena.GetWorkGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetWorkGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetWorkGroup => onAmazonAthenaGetWorkGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetWorkGroup, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetWorkGroup) onAmazonAthenaGetWorkGroup();
        else otherwise(Value);
    }
}
