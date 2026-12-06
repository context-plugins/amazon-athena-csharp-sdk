using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSessionEndpoint>))]
public sealed class XAmzTargetGetSessionEndpoint : OpenStringEnum<XAmzTargetGetSessionEndpoint>
{
    private XAmzTargetGetSessionEndpoint(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSessionEndpoint AmazonAthenaGetSessionEndpoint = new(
        "AmazonAthena.GetSessionEndpoint");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetSessionEndpoint, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetSessionEndpoint => onAmazonAthenaGetSessionEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetSessionEndpoint, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetSessionEndpoint) onAmazonAthenaGetSessionEndpoint();
        else otherwise(Value);
    }
}
