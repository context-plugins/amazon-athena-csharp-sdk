using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaSessionApi>))]
public sealed class XAmzTargetAmazonAthenaSessionApi : OpenStringEnum<XAmzTargetAmazonAthenaSessionApi>
{
    private XAmzTargetAmazonAthenaSessionApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaSessionApi AmazonAthenaGetSession = new("AmazonAthena.GetSession");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaGetSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaGetSession => onAmazonAthenaGetSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaGetSession, Action<string> otherwise)
    {
        if (this == AmazonAthenaGetSession) onAmazonAthenaGetSession();
        else otherwise(Value);
    }
}
