using System;
using System.Text.Json.Serialization;
using AmazonAthena.Core.Enum;

namespace AmazonAthena.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonAthenaOperationsApi>))]
public sealed class XAmzTargetAmazonAthenaOperationsApi : OpenStringEnum<XAmzTargetAmazonAthenaOperationsApi>
{
    private XAmzTargetAmazonAthenaOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonAthenaOperationsApi AmazonAthenaTerminateSession = new(
        "AmazonAthena.TerminateSession");

    public TResult Match<TResult>(Func<TResult> onAmazonAthenaTerminateSession, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AmazonAthenaTerminateSession => onAmazonAthenaTerminateSession(),
            _ => otherwise(Value)
        };

    public void Match(Action onAmazonAthenaTerminateSession, Action<string> otherwise)
    {
        if (this == AmazonAthenaTerminateSession) onAmazonAthenaTerminateSession();
        else otherwise(Value);
    }
}
