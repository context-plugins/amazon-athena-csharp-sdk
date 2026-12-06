using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSessionStatus>))]
public sealed class XAmzTargetGetSessionStatus : OpenStringEnum<XAmzTargetGetSessionStatus>
{
    private XAmzTargetGetSessionStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSessionStatus AmazonAthenaGetSessionStatus = new(
        "AmazonAthena.GetSessionStatus");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetSessionStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetSessionStatus => onAmazonAthenaGetSessionStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetSessionStatus, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetSessionStatus) onAmazonAthenaGetSessionStatus();
        else otherwise(Value);
    }
}
