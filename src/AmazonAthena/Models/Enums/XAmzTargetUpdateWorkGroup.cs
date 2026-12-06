using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateWorkGroup>))]
public sealed class XAmzTargetUpdateWorkGroup : OpenStringEnum<XAmzTargetUpdateWorkGroup>
{
    private XAmzTargetUpdateWorkGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateWorkGroup AmazonAthenaUpdateWorkGroup = new("AmazonAthena.UpdateWorkGroup");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaUpdateWorkGroup, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaUpdateWorkGroup => onAmazonAthenaUpdateWorkGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaUpdateWorkGroup, Action<string> otherwise)
    {
        if (this == AmazonAthenaUpdateWorkGroup) onAmazonAthenaUpdateWorkGroup();
        else otherwise(Value);
    }
}
