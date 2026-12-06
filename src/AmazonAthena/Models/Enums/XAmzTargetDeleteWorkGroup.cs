using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteWorkGroup>))]
public sealed class XAmzTargetDeleteWorkGroup : OpenStringEnum<XAmzTargetDeleteWorkGroup>
{
    private XAmzTargetDeleteWorkGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteWorkGroup AmazonAthenaDeleteWorkGroup = new("AmazonAthena.DeleteWorkGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaDeleteWorkGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaDeleteWorkGroup => onAmazonAthenaDeleteWorkGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaDeleteWorkGroup, Action<string> otherwise)
    {
        if (this == AmazonAthenaDeleteWorkGroup) onAmazonAthenaDeleteWorkGroup();
        else otherwise(Value);
    }
}
